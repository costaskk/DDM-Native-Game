using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

// Live 3D figures in the dice lists. Each is the real figure with detail finer
// than a list tile can show merged away, so a whole page can turn at once.
partial class Studio {
    sealed class Mini{public Model3DGroup model;public Vector3D centre;public double wide,tall;}
    readonly Dictionary<int,Mini> minis=new Dictionary<int,Mini>();
    static readonly Vector3D miniLook=Unit3(new Vector3D(0,-.21,-1)),miniUp=Vector3D.CrossProduct(new Vector3D(1,0,0),miniLook);
    static Vector3D Unit3(Vector3D v){v.Normalize();return v;}
    static double Facing(int id){return id==35||id==351?20:id==9?-20:-30;}
    const double MiniSway=38;
    static MeshGeometry3D Merge(MeshGeometry3D geo,double grid,bool mapped,int skinned){
        var p=geo.Positions;var n=geo.Normals;var ix=geo.TriangleIndices;var uv=geo.TextureCoordinates;
        var cells=new Dictionary<long,int>();var at=new List<Point3D>();var sum=new List<Vector3D>();var count=new List<int>();var skin=new List<Point>();var to=new int[p.Count];
        for(int i=0;i<p.Count;i++){
            var v=p[i];var m=i<n.Count?n[i]:new Vector3D();if(m.LengthSquared>0)m.Normalize();
            // Opposite sides of a thin sheet stay apart.
            long face=Math.Abs(m.X)>Math.Abs(m.Y)?Math.Abs(m.X)>Math.Abs(m.Z)?m.X>0?0:1:m.Z>0?2:3:Math.Abs(m.Y)>Math.Abs(m.Z)?m.Y>0?4:5:m.Z>0?2:3;
            long key=((((long)Math.Floor(v.X/grid)&0xFFFF)*65536+((long)Math.Floor(v.Y/grid)&0xFFFF))*65536+((long)Math.Floor(v.Z/grid)&0xFFFF))*8+face;
            if(mapped)key=key*1031+(long)(uv[i].X*skinned)*37+(long)(uv[i].Y*skinned);
            int j;if(!cells.TryGetValue(key,out j)){j=at.Count;cells[key]=j;at.Add(new Point3D());sum.Add(new Vector3D());count.Add(0);if(mapped)skin.Add(uv[i]);}
            at[j]=(Point3D)((Vector3D)at[j]+(Vector3D)v);sum[j]+=m;count[j]++;to[i]=j;
        }
        var g=new MeshGeometry3D();
        for(int j=0;j<at.Count;j++){at[j]=(Point3D)((Vector3D)at[j]/count[j]);if(sum[j].LengthSquared>0){var q=sum[j];q.Normalize();sum[j]=q;}}
        var tris=new Int32Collection();var seen=new HashSet<long>();
        for(int i=0;i+2<ix.Count;i+=3){
            int a=to[ix[i]],b=to[ix[i+1]],c=to[ix[i+2]];if(a==b||b==c||a==c)continue;
            int lo=Math.Min(a,Math.Min(b,c)),hi=Math.Max(a,Math.Max(b,c)),mid=a+b+c-lo-hi;if(!seen.Add(((long)lo*2097152+mid)*2097152+hi))continue;
            tris.Add(a);tris.Add(b);tris.Add(c);
        }
        g.Positions=new Point3DCollection(at);g.Normals=new Vector3DCollection(sum);g.TriangleIndices=tris;if(mapped)g.TextureCoordinates=new PointCollection(skin);
        return g;
    }
    Mini Miniature(int id){
        Mini q;if(minis.TryGetValue(id,out q))return q;
        bool known=sculpt.ContainsKey(id);var full=Sculpture(id);
        var piles=new Dictionary<Material,Pile>();q=new Mini{model=new Model3DGroup()};
        double x0=9,x1=-9,y0=9,y1=-9;
        Action<Matrix3D,Point3DCollection> fit=(m,pts)=>{
            for(int k=-2;k<=2;k++){
                double a=(Facing(id)+k*MiniSway/2)*Math.PI/180,ca=Math.Cos(a),sa=Math.Sin(a);
                foreach(var e in pts){var v=m.Transform(e);double x=v.X*ca+v.Z*sa,z=v.Z*ca-v.X*sa,y=v.Y*miniUp.Y+z*miniUp.Z;x0=Math.Min(x0,x);x1=Math.Max(x1,x);y0=Math.Min(y0,y);y1=Math.Max(y1,y);}
            }
        };
        Action<Model3D,Matrix3D> walk=null;walk=(node,m)=>{
            if(node.Transform!=null)m.Prepend(node.Transform.Value);
            var set=node as Model3DGroup;if(set!=null){foreach(var child in set.Children)walk(child,m);return;}
            var body=node as GeometryModel3D;if(body==null)return;var geo=body.Geometry as MeshGeometry3D;if(geo==null||geo.Positions.Count==0)return;
            bool mapped=geo.TextureCoordinates.Count==geo.Positions.Count&&Painted(body.Material);double scale=Math.Pow(Math.Abs(m.Determinant),1/3.0);
            var small=Merge(geo,.025/Math.Max(1e-6,scale),mapped,FindCard(id).mesh?24:3);if(small.TriangleIndices.Count==0)return;fit(m,small.Positions);
            q.model.Children.Add(new GeometryModel3D(small,body.Material){BackMaterial=body.BackMaterial,Transform=new MatrixTransform3D(m)});
        };
        walk(full,Matrix3D.Identity);
        q.centre=new Vector3D((x0+x1)/2,0,0)+miniUp*((y0+y1)/2);q.wide=x1-x0;q.tall=y1-y0;q.model.Freeze();
        if(!known&&!FindCard(id).mesh)sculpt.Remove(id); // keep only the light copy while browsing
        minis[id]=q;return q;
    }
    // One slow turn shared by every tile, so redrawing a page never makes it jump.
    AxisAngleRotation3D sway;
    AxisAngleRotation3D Sway(){
        if(sway!=null)return sway;sway=new AxisAngleRotation3D(YAxis,0);
        if(!testing){
            var turn=new DoubleAnimation(-MiniSway,MiniSway,TimeSpan.FromSeconds(4.2)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever,EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut}};
            Timeline.SetDesiredFrameRate(turn,30);sway.BeginAnimation(AxisAngleRotation3D.AngleProperty,turn);
        }
        return sway;
    }
    readonly Dictionary<string,Scene> tiles=new Dictionary<string,Scene>();
    void MiniView(Panel panel,int id,double x,double y,double w,double h,int radius){
        var tone=Col(elements[MoveOf(id,false)[1]][0]);
        Func<double,double,Color> mix=(k,b)=>Color.FromRgb((byte)(tone.R*k+10*b),(byte)(tone.G*k+20*b),(byte)(tone.B*k+38*b));
        var back=Box(panel,x,y,w,h,Dark,null,radius);back.IsHitTestVisible=false;back.Background=new RadialGradientBrush(mix(.40,1),mix(.05,.6)){RadiusX=.68,RadiusY=.74};
        // Moving the cursor redraws the page. Its figures are handed over instead of built again.
        string key=id+":"+w+":"+h;Scene view;
        if(tiles.TryGetValue(key,out view)&&view.Children.Count>0&&!stage.IsAncestorOf(view)){var old=view.Parent as Border;if(old!=null)old.Child=null;back.Child=view;return;}
        if(tiles.Count>60)tiles.Clear();
        view=new Scene{Width=w,Height=h,ClipToBounds=true,IsHitTestVisible=false};back.Child=view;tiles[key]=view;
        Action show=()=>{
            var q=Miniature(id);double span=Math.Max(q.wide/.92,q.tall/.90*w/h);
            view.Camera=new OrthographicCamera((Point3D)(q.centre-miniLook*6),miniLook,YAxis,span);
            var body=Group(q.model);body.Transform=new Transform3DGroup{Children={Yaw(Facing(id)),new RotateTransform3D(Sway())}};
            var scene=Lit();scene.Children.Add(body);view.Set(scene);
        };
        if(testing||minis.ContainsKey(id)){show();return;}
        // Figures seen for the first time arrive one by one, so the list answers at once.
        if(minis.Count>150)minis.Clear();
        Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>{if(PresentationSource.FromVisual(view)!=null)show();}));
    }
    static bool Painted(Material m){
        var g=m as MaterialGroup;if(g!=null)return g.Children.Any(Painted);
        var d=m as DiffuseMaterial;if(d!=null)return !(d.Brush is SolidColorBrush);
        var e=m as EmissiveMaterial;return e!=null&&!(e.Brush is SolidColorBrush);
    }
    static int Triangles(Model3D m){var g=m as Model3DGroup;if(g!=null)return g.Children.Sum(c=>Triangles(c));var b=m as GeometryModel3D;return b==null?0:((MeshGeometry3D)b.Geometry).TriangleIndices.Count/3;}
    // Lab: load time and size of every miniature.
    void MiniAudit(){
        var rows=new List<string>();foreach(int id in libraryIDs){
            var w=System.Diagnostics.Stopwatch.StartNew();var full=Sculpture(id);double t0=w.Elapsed.TotalMilliseconds;int big=Triangles(full);w.Restart();var q=Miniature(id);rows.Add(id+"\t"+t0.ToString("0.0")+"\t"+w.Elapsed.TotalMilliseconds.ToString("0.0")+"\t"+big+"\t"+Triangles(q.model)+"\t"+q.model.Children.Count);sculpt.Remove(id);
        }
        File.WriteAllLines("../lab/minis.tsv",rows);
    }
}
