using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

// Surface kernel for the native sculpts: smooth sweeps, sheets, painted
// materials and the pose channels shared by every articulated figure.
partial class Studio {
    // One frame of performance. Each channel runs from 0 to 1.
    sealed class Beat {
        public double clock,wind,strike,hit,fall,gape=-1,fold,impact;
        public double gateRise,howl,ritual;
        public double act; // progress through a sampled rig attack
    }
    // Stylised miniature paint. V holds baked shade from wash to highlight,
    // U carries a tiling surface pattern. Textures are shared per colour.
    static readonly Dictionary<string,Brush> paints=new Dictionary<string,Brush>();
    static Brush Paint(string color,char finish){
        string key=color+finish;Brush b;
        if(paints.TryGetValue(key,out b))return b;
        const int w=128,h=64;
        var c=Col(color);var px=new int[w*h];
        var rnd=new Random(color.GetHashCode()&0xffff);
        var streak=new double[w];
        for(int octave=1;octave<=3;octave++){
            int cells=finish=='f'?32<<octave:finish=='s'?6<<octave:4<<octave;
            var grid=new double[cells];for(int i=0;i<cells;i++)grid[i]=rnd.NextDouble()-.5;
            for(int x=0;x<w;x++){
                double p=x*cells/(double)w;int i=(int)p;double f=p-i;f=f*f*(3-2*f);
                streak[x]+=(grid[i%cells]*(1-f)+grid[(i+1)%cells]*f)/octave;
            }
        }
        double rough=finish=='f'?.045:finish=='s'?.34:finish=='h'?.17:finish=='c'?.12:finish=='m'?.09:.03;
        for(int y=0;y<h;y++)for(int x=0;x<w;x++){
            double v=y/(h-1.0);
            // Cool wash in recesses, warm dry brush on raised edges.
            double lum=v<.5?.36+1.28*v:1+(v-.5)*(finish=='m'?.95:.62);
            if(finish=='m')lum+=.13*Math.Sin(v*17)*(v>.3?1:.3);
            if(finish=='h')lum*=1-.13*Math.Max(0,Math.Cos(x*Math.PI*2*8/w));
            if(finish=='c')lum*=1-.05*Math.Max(0,Math.Cos(x*Math.PI*2*16/w));
            lum*=1+rough*streak[x];
            double cool=Math.Max(0,.5-v),warm=Math.Max(0,v-.5);
            double lift=finish=='m'?46*warm:26*warm;
            int r=Clamp8(c.R*lum*(1-.22*cool)+lift),g=Clamp8(c.G*lum*(1-.13*cool)+lift*.94),q=Clamp8(c.B*lum*(1+.17*cool)+lift*.78+9*cool);
            px[y*w+x]=unchecked((int)0xff000000)|r<<16|g<<8|q;
        }
        var bmp=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,px,w*4);bmp.Freeze();
        b=new ImageBrush(bmp){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile};
        b.Freeze();paints[key]=b;return b;
    }
    static int Clamp8(double v){return v<0?0:v>255?255:(int)v;}
    static readonly Dictionary<string,Material> lacquer=new Dictionary<string,Material>();
    static Material Coat(string color,char finish){
        string key=color+finish;Material done;
        if(lacquer.TryGetValue(key,out done))return done;
        var m=new MaterialGroup();
        m.Children.Add(new DiffuseMaterial(Paint(color,finish)));
        if(finish=='g'){
            var c=Col(color);var dim=new SolidColorBrush(Color.FromRgb((byte)(c.R*.62),(byte)(c.G*.62),(byte)(c.B*.62)));dim.Freeze();
            m.Children.Add(new EmissiveMaterial(dim));
        }else{
            string shine=finish=='m'?"#FF8995AC":finish=='e'?"#FF7D8694":finish=='h'?"#FF2B3338":finish=='s'?"#FF14161A":finish=='f'?"#FF101113":"#FF1B1D22";
            m.Children.Add(new SpecularMaterial(B(shine),finish=='m'?42:finish=='e'?70:finish=='h'?22:12));
        }
        m.Freeze();lacquer[key]=m;mixes[m]=new KeyValuePair<Color,char>(Col(color),finish);return m;
    }
    static MeshGeometry3D Smooth(MeshGeometry3D m){
        // Weld by position so texture seams do not leave a lighting crease.
        var sum=new Dictionary<long,Vector3D>();
        Func<Point3D,long> key=p=>((long)Math.Round(p.X*4096)&0x1fffff)<<42|((long)Math.Round(p.Y*4096)&0x1fffff)<<21|((long)Math.Round(p.Z*4096)&0x1fffff);
        var pts=new Point3D[m.Positions.Count];m.Positions.CopyTo(pts,0);
        var ids=new int[m.TriangleIndices.Count];m.TriangleIndices.CopyTo(ids,0);
        for(int i=0;i+2<ids.Length;i+=3){
            var n=Vector3D.CrossProduct(pts[ids[i+1]]-pts[ids[i]],pts[ids[i+2]]-pts[ids[i]]);
            for(int j=0;j<3;j++){long k=key(pts[ids[i+j]]);Vector3D old;sum.TryGetValue(k,out old);sum[k]=old+n;}
        }
        var normals=new Vector3DCollection(pts.Length);
        foreach(var p in pts){Vector3D n;sum.TryGetValue(key(p),out n);if(n.Length>1e-12)n.Normalize();else n=YAxis;normals.Add(n);}
        m.Normals=normals;return m;
    }

    // Plain lists while a sculpt is built. WPF collections are far slower to fill.
    sealed class Shell {
        public readonly List<Point3D> Positions=new List<Point3D>();
        public readonly List<Vector3D> Normals=new List<Vector3D>();
        public readonly List<int> TriangleIndices=new List<int>();
        public MeshGeometry3D Bake(PointCollection uv){
            var m=new MeshGeometry3D{Positions=new Point3DCollection(Positions),Normals=new Vector3DCollection(Normals),
                TriangleIndices=new Int32Collection(TriangleIndices),TextureCoordinates=uv};
            m.Freeze();return m;
        }
    }
    sealed partial class Carving {
        double pleat;
        // Smooth body through rings of (x, y, z, half width, half depth).
        // square=1 is round. Lower values give plated, boxy sections.
        void Tube(string color,double square,params double[] v){Sweep(color,square,16,v);}
        static double Spline(double a,double b,double c,double d,double t){
            return .5*(2*b+(c-a)*t+(2*a-5*b+4*c-d)*t*t+(3*b-a-3*c+d)*t*t*t);
        }
        static double Sq(double v,double e){return e==1?v:Math.Sign(v)*Math.Pow(Math.Abs(v),e);}
        void Sweep(string color,double square,int sides,double[] v){
            int n=v.Length/5,sub=n>9?2:3;
            var ring=new List<double[]>();
            for(int i=0;i+1<n;i++)for(int s=0;s<sub;s++){
                var q=new double[5];
                for(int k=0;k<5;k++)q[k]=Spline(v[5*Math.Max(0,i-1)+k],v[5*i+k],v[5*(i+1)+k],v[5*Math.Min(n-1,i+2)+k],s/(double)sub);
                ring.Add(q);
            }
            var end=new double[5];Array.Copy(v,5*(n-1),end,0,5);ring.Add(end);
            Func<int,Vector3D> tan=i=>{
                var a=ring[Math.Max(0,i-1)];var b=ring[Math.Min(ring.Count-1,i+1)];
                var d=new Vector3D(b[0]-a[0],b[1]-a[1],b[2]-a[2]);if(d.Length<1e-9)d=YAxis;d.Normalize();return d;
            };
            // Rounded ends.
            var axes=new List<Vector3D>();for(int i=0;i<ring.Count;i++)axes.Add(tan(i));
            for(int e=0;e<2;e++){
                var r=ring[e==0?0:ring.Count-1];var t=axes[e==0?0:axes.Count-1]*(e==0?-1:1);
                double cap=Math.Min(r[3],r[4])*.62;
                for(int k=1;k<=3;k++){
                    double phi=k*Math.PI/6,off=Math.Sin(phi)*cap,sc=Math.Max(.004,Math.Cos(phi));
                    var q=new[]{r[0]+t.X*off,r[1]+t.Y*off,r[2]+t.Z*off,r[3]*sc,r[4]*sc};
                    if(e==0){ring.Insert(0,q);axes.Insert(0,axes[0]);}else{ring.Add(q);axes.Add(axes[axes.Count-1]);}
                }
            }
            int rows=ring.Count;var p=new Point3D[rows,sides];
            var x=Math.Abs(axes[0].X)<.86?new Vector3D(1,0,0):new Vector3D(0,0,1);
            for(int i=0;i<rows;i++){
                x-=axes[i]*Vector3D.DotProduct(x,axes[i]);
                if(x.Length<1e-6)x=new Vector3D(0,0,1);x.Normalize();
                var z=Vector3D.CrossProduct(x,axes[i]);var q=ring[i];
                double drape=pleat==0?0:pleat*Math.Pow(1-i/(rows-1.0),1.5);
                for(int j=0;j<sides;j++){
                    double a=j*Math.PI*2/sides,g=1+drape*Math.Cos(a*7+.6);
                    p[i,j]=P(q[0],q[1],q[2])+x*(Math.Max(.0008,q[3])*g*Sq(Math.Cos(a),square))+z*(Math.Max(.0008,q[4])*g*Sq(Math.Sin(a),square));
                }
            }
            Grid(color,p,true,i=>P(ring[i][0],ring[i][1],ring[i][2]));
        }
        void Grid(string color,Point3D[,] p,bool loop,Func<int,Point3D> center){
            var m=Batch(color);int rows=p.GetLength(0),cols=p.GetLength(1),k=m.Positions.Count;
            for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){
                var du=p[i,loop?(j+1)%cols:Math.Min(cols-1,j+1)]-p[i,loop?(j+cols-1)%cols:Math.Max(0,j-1)];
                var dv=p[Math.Min(rows-1,i+1),j]-p[Math.Max(0,i-1),j];
                var n=Vector3D.CrossProduct(du,dv);
                if(n.Length<1e-14)n=center==null?YAxis:p[i,j]-center(i);
                if(n.Length<1e-14)n=YAxis;n.Normalize();
                if(center!=null&&Vector3D.DotProduct(n,p[i,j]-center(i))<0)n=-n;
                m.Positions.Add(p[i,j]);m.Normals.Add(n);
            }
            for(int i=0;i+1<rows;i++)for(int j=0;j<(loop?cols:cols-1);j++){
                int a=k+i*cols+j,b=k+i*cols+(j+1)%cols;
                Face3(m,a,b,a+cols);Face3(m,b,b+cols,a+cols);
            }
        }
        static void Face3(Shell m,int a,int b,int c){
            var n=Vector3D.CrossProduct(m.Positions[b]-m.Positions[a],m.Positions[c]-m.Positions[a]);
            if(Vector3D.DotProduct(n,m.Normals[a]+m.Normals[b]+m.Normals[c])<0)Tri(m,a,c,b);else Tri(m,a,b,c);
        }
        // Thin cloth, membranes and fins. Both sides get their own colour.
        void Sheet(string front,string back,int rows,int cols,Func<double,double,Point3D> f,double thick=.004){
            var p=new Point3D[rows+1,cols+1];var q=new Point3D[rows+1,cols+1];
            for(int i=0;i<=rows;i++)for(int j=0;j<=cols;j++)p[i,j]=f(j/(double)cols,i/(double)rows);
            for(int i=0;i<=rows;i++)for(int j=0;j<=cols;j++){
                var n=Vector3D.CrossProduct(p[i,Math.Min(cols,j+1)]-p[i,Math.Max(0,j-1)],p[Math.Min(rows,i+1),j]-p[Math.Max(0,i-1),j]);
                if(n.Length>1e-12)n.Normalize();q[i,j]=p[i,j]-n*thick;
            }
            Grid(front,p,false,null);
            // Reverse the columns so the second face points away from the first.
            var r=new Point3D[rows+1,cols+1];
            for(int i=0;i<=rows;i++)for(int j=0;j<=cols;j++)r[i,j]=q[i,cols-j];
            Grid(back,r,false,null);
        }
        void Quill(string color,string shade,Point3D a,Point3D b,double w,Vector3D up){
            var axis=b-a;var side=Vector3D.CrossProduct(axis,up);if(side.Length<1e-9)side=new Vector3D(1,0,0);side.Normalize();
            up=Vector3D.CrossProduct(side,axis);up.Normalize();double len=axis.Length;
            Sheet(color,shade,5,4,(u,v)=>{
                double g=w*Math.Pow(Math.Sin(Math.PI*Math.Min(1,.13+.80*v)),.62)*(v>.97?.25:1),k=(u-.5)*2;
                return a+axis*v+side*(k*g)+up*(len*.05*Math.Sin(v*Math.PI)-Math.Abs(k)*w*.22);
            },.003);
        }
        // Pivot with a pose per channel. Coordinates stay in the figure's rest space.
        Model3DGroup Bone(Model3DGroup parent,Point3D at,Vector3D axis,double idle,double wind,double strike,double hit,double fall,double lag=0){
            part=Group();parent.Children.Add(part);serial=joints.Count+1;
            var rot=new AxisAngleRotation3D(axis,0);part.Transform=new RotateTransform3D(rot,at);
            joints.Add(q=>rot.Angle=idle*Math.Sin(q.clock*2.15-lag)*(1-q.fall)+wind*q.wind+strike*q.strike+hit*q.hit+fall*q.fall);
            return part;
        }
        void In(Model3DGroup group,int id){part=group;serial=id;}
        static readonly HashSet<string> metals=new HashSet<string>{steel,gold,brass,sun,alloy,"#C1D0EE","#E6AD43"};
        char FinishOf(string color){
            if(color==glow)return 'g';
            if(fabric.Contains(color))return 'c';
            if(color==ink||color==bone||color==teeth||color=="#FFFFFF")return 'e';
            if(metals.Contains(color))return 'm';
            if(kind=="golem"&&color!=cloth)return serial==77||serial==127||serial==140?'m':'s';
            if(color==skin||color==flesh)return 'k';
            switch(kind){
            case "robot":case "machine":case "tank":return 'm';
            case "knight":case "hero":return color==cloth?'c':'m';
            case "golem":case "idol":return Has("rock")||Has("stone")||kind=="golem"?'s':'m';
            case "giant":return Has("rock")?'s':'k';
            case "drake":case "rex":case "wyrm":case "worm":case "fish":return 'h';
            case "beast":case "bird":return Has("reptile")?'h':'f';
            case "imp":return Has("fur")?'f':'h';
            case "insect":return 'e';
            case "fiend":case "undead":return color==cloth?'c':'h';
            case "priest":case "witch":case "wizard":case "monk":case "clown":case "girl":case "spirit":case "ninja":case "fighter":return 'c';
            }
            return coat;
        }
        char coat='h';string cloth="";
        // Ambient occlusion from a blurred occupancy grid, baked with top light
        // into the shade coordinate. Deterministic and independent of the GPU.
        void Finish(){
            var box=Rect3D.Empty;
            foreach(var m in batches.Values)foreach(var p in m.Positions)box.Union(p);
            if(box.IsEmpty)return;
            const int N=36;double span=Math.Max(box.SizeX,Math.Max(box.SizeY,box.SizeZ))*1.02,cell=span/(N-5);
            double ox=box.X-2*cell,oy=box.Y-2*cell,oz=box.Z-2*cell;
            var grid=new float[N*N*N];
            foreach(var m in batches.Values){
                var pts=m.Positions;var ids=m.TriangleIndices;
                for(int i=0;i+2<ids.Count;i+=3){
                    var a=pts[ids[i]];var b=pts[ids[i+1]];var c=pts[ids[i+2]];
                    int g=(int)((a.X+b.X+c.X)/3/cell-ox/cell),q=(int)((a.Y+b.Y+c.Y)/3/cell-oy/cell),r=(int)((a.Z+b.Z+c.Z)/3/cell-oz/cell);
                    if(g>=0&&q>=0&&r>=0&&g<N&&q<N&&r<N)grid[(r*N+q)*N+g]=1;
                }
            }
            for(int axis=0;axis<3;axis++){
                int step=axis==0?1:axis==1?N:N*N;var next=new float[grid.Length];
                for(int i=step;i<grid.Length-step;i++)next[i]=grid[i]*.5f+(grid[i-step]+grid[i+step])*.25f;
                grid=next;
            }
            Func<double,double,double,double> sample=(x,y,z)=>{
                double fx=(x-ox)/cell-.5,fy=(y-oy)/cell-.5,fz=(z-oz)/cell-.5;
                int i=(int)fx,j=(int)fy,k=(int)fz;if(i<0||j<0||k<0||i>=N-1||j>=N-1||k>=N-1)return 0;
                fx-=i;fy-=j;fz-=k;int o=(k*N+j)*N+i;
                double a=grid[o]*(1-fx)+grid[o+1]*fx,b=grid[o+N]*(1-fx)+grid[o+N+1]*fx;
                o+=N*N;double c=grid[o]*(1-fx)+grid[o+1]*fx,d=grid[o+N]*(1-fx)+grid[o+N+1]*fx;
                return (a*(1-fy)+b*fy)*(1-fz)+(c*(1-fy)+d*fy)*fz;
            };
            foreach(var entry in batches){
                var m=entry.Value;string color=entry.Key.Substring(entry.Key.IndexOf(':')+1);
                char f=FinishOf(color);int n=m.Positions.Count;
                var uv=new PointCollection(n);
                double rate=f=='h'?1.5:f=='f'?1.6:f=='s'?1.1:1.6;
                for(int i=0;i<n;i++){
                    var p=m.Positions[i];var v=m.Normals[i];
                    double dark=.55*sample(p.X+v.X*cell*2.1,p.Y+v.Y*cell*2.1,p.Z+v.Z*cell*2.1)
                        +.45*sample(p.X+v.X*cell*3.7,p.Y+v.Y*cell*3.7,p.Z+v.Z*cell*3.7)
                        +.25*sample(p.X+v.X*cell*2.4,p.Y+v.Y*cell*2.4+cell*2.4,p.Z+v.Z*cell*2.4);
                    double high=(p.Y-box.Y)/Math.Max(.01,box.SizeY);
                    double shade=.60+.17*v.Y+.11*(high-.5)-.62*Math.Min(1,dark);
                    if(f=='g'||color==bone&&m.Positions.Count<900)shade=Math.Max(.46,shade);
                    double u=f=='f'?(p.X+p.Z*.6)*rate+p.Y*rate*1.2:f=='h'?(p.Y*.86+p.Z*.7)*rate:(p.X+p.Y*.8+p.Z)*rate;
                    uv.Add(new Point(u,Math.Max(.02,Math.Min(.98,shade))));
                }
                var model=surfaces[entry.Key];model.Geometry=m.Bake(uv);model.Material=model.BackMaterial=Coat(color,f);
            }
        }
    }
}
