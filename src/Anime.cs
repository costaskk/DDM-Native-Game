using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

// The optional drawn look. Any mesh gets hard bands of light, an ink outline and flat, clear
// colour. Nothing is modelled twice: the same figures and boards are simply painted this way.
partial class Studio {
    static bool anime;
    // What a coat of paint was mixed from, so the drawn look can mix its own.
    static readonly Dictionary<Material,KeyValuePair<Color,char>> mixes=new Dictionary<Material,KeyValuePair<Color,char>>();
    static readonly Dictionary<string,Material> cels=new Dictionary<string,Material>();
    static readonly HashSet<Material> drawn=new HashSet<Material>();
    static readonly Dictionary<Brush,ImageBrush> plates=new Dictionary<Brush,ImageBrush>();
    static readonly Vector3D sun=Unit3(new Vector3D(-.42,.78,.58));
    const double Ink=.0115;
    // One pass per surface: deaf to every lamp, it takes only the steady light of the room, which
    // is white in this look. (Black with a glowing layer on top looks the same but draws twice.)
    static readonly Dictionary<Brush,Material> matte=new Dictionary<Brush,Material>();
    static Material Slab(Brush b){Material m;if(!matte.TryGetValue(b,out m))matte[b]=m=Unlit(b);return m;}
    static Material Unlit(Brush b){var m=new DiffuseMaterial(b){Color=Colors.Black,AmbientColor=Colors.White};m.Freeze();drawn.Add(m);return m;}
    static string Room{get{return anime?"#FFFFFF":"#5B6078";}}
    static Color Vivid(Color c,double gain,double lift){
        double hi=Math.Max(c.R,Math.Max(c.G,c.B)),lo=Math.Min(c.R,Math.Min(c.G,c.B));if(hi<1)return Color.FromRgb(22,22,30);
        double sat=(hi-lo)/hi,want=Math.Min(1,sat*(sat<.12?1:1.16)),v=Math.Min(255,hi*gain+lift*255);
        Func<double,byte> f=q=>(byte)Clamp8(v*(1-want*(hi-lo<1?0:(hi-q)/(hi-lo))));return Color.FromRgb(f(c.R),f(c.G),f(c.B));
    }
    static Color Dusk(Color c,double k){return Color.FromRgb((byte)Clamp8(c.R*k*.90+7),(byte)Clamp8(c.G*k*.86+5),(byte)Clamp8(c.B*k*1.08+20));}
    static Color Pale(Color c,double k){return Color.FromRgb((byte)Clamp8(c.R+(255-c.R)*k),(byte)Clamp8(c.G+(255-c.G)*k),(byte)Clamp8(c.B+(252-c.B)*k));}
    // U runs from full shadow to full light.
    static Material Cel(Color c,char finish){
        string key=c.ToString()+finish;Material m;if(cels.TryGetValue(key,out m))return m;
        var mid=Vivid(c,1.12,.05);if(finish=='g'){m=Unlit(new SolidColorBrush(Pale(mid,.12)));cels[key]=m;return m;}
        var dark=Dusk(mid,.60);var deep=Dusk(mid,.38);bool hard=finish=='m',wet=finish=='e';var top=Pale(mid,hard?.42:wet?.34:.20);
        m=Unlit(Pixels(128,4,(x,y)=>{
            double t=x/127.0;var q=t<.26?deep:t<.53?dark:t<(hard?.80:.90)?mid:top;
            if(hard){if(t>.615&&t<.655)q=top;if(t>.90&&t<.965)q=Pale(mid,.86);if(t>.31&&t<.345)q=Dusk(mid,.80);}else if(wet&&t>.955)q=Pale(mid,.90);
            return Argb(q.R,q.G,q.B);
        }));cels[key]=m;return m;
    }
    static Material inkLine;
    static Material InkLine(){if(inkLine==null){var b=new SolidColorBrush(Color.FromRgb(17,13,30));b.Freeze();inkLine=Unlit(b);}return inkLine;}
    static Material shadow2;
    // See-through shadow and shine for figures that carry a painted picture.
    static Material Shadow2(){
        if(shadow2==null){shadow2=new DiffuseMaterial(Pixels(128,4,(x,y)=>{double t=x/127.0;return t<.24?Argb(18,10,46,170):t<.50?Argb(24,14,60,112):0;}));shadow2.Freeze();veils.Add(shadow2);drawn.Add(shadow2);}
        return shadow2;
    }
    // Flat areas of clear colour with a drawn edge, from any picture.
    static ImageBrush Plate(ImageBrush source,int widest,double steps,double line,double gain=1.10){
        ImageBrush done;if(plates.TryGetValue(source,out done))return done;
        var bmp=new FormatConvertedBitmap((BitmapSource)source.ImageSource,PixelFormats.Bgra32,null,0);BitmapSource b=bmp;
        double k=Math.Min(1,widest/(double)Math.Max(b.PixelWidth,b.PixelHeight));if(k<1)b=new FormatConvertedBitmap(new TransformedBitmap(b,new ScaleTransform(k,k)),PixelFormats.Bgra32,null,0);
        int w=b.PixelWidth,h=b.PixelHeight;var px=new int[w*h];b.CopyPixels(px,w*4,0);bool tile=source.TileMode==TileMode.Tile;
        Func<int,int,int> at=(x,y)=>{if(tile){x=(x%w+w)%w;y=(y%h+h)%h;}else{x=x<0?0:x>=w?w-1:x;y=y<0?0:y>=h?h-1:y;}return y*w+x;};
        // Each pixel takes the calmest of its four corners, twice: grain goes, borders stay crisp.
        for(int pass=0;pass<2;pass++){
            var next=new int[px.Length];var src=px;
            System.Threading.Tasks.Parallel.For(0,h,y=>{
                for(int x=0;x<w;x++){
                    double best=1e18;int pick=0;
                    for(int c=0;c<4;c++){
                        int sx=c%2==0?-2:0,sy=c<2?-2:0;double r=0,g=0,q=0,s=0;
                        for(int j=0;j<3;j++)for(int i=0;i<3;i++){int p=src[at(x+sx+i,y+sy+j)];int R=p>>16&255,G=p>>8&255,B0=p&255;r+=R;g+=G;q+=B0;double l=R*.3+G*.59+B0*.11;s+=l*l;}
                        double m=(r*.3+g*.59+q*.11)/9,v=s/9-m*m;if(v<best){best=v;pick=Argb(r/9,g/9,q/9);}
                    }
                    next[y*w+x]=pick&0xFFFFFF|src[y*w+x]&unchecked((int)0xFF000000);
                }
            });px=next;
        }
        var flat=new int[px.Length];var from=px;
        Func<int,double> lum=p=>(p>>16&255)*.3+(p>>8&255)*.59+(p&255)*.11;
        System.Threading.Tasks.Parallel.For(0,h,y=>{
            for(int x=0;x<w;x++){
                int p=from[y*w+x];var c=Color.FromRgb((byte)(p>>16&255),(byte)(p>>8&255),(byte)(p&255));double l=Math.Max(1,lum(p))/255,f=l*steps,n=Math.Floor(f),e=f-n;
                double to=(n+.5+.5*Smooth((e-.86)/.14)-.5*(1-Smooth(e/.14)))/steps;c=Vivid(c,gain*Math.Min(2,to/l),.02);
                double gx=lum(from[at(x+1,y)])-lum(from[at(x-1,y)]),gy=lum(from[at(x,y+1)])-lum(from[at(x,y-1)]),edge=line*Smooth((Math.Sqrt(gx*gx+gy*gy)-26)/50);
                flat[y*w+x]=Argb(c.R*(1-edge)+17*edge,c.G*(1-edge)+13*edge,c.B*(1-edge)+30*edge,p>>24&255);
            }
        });
        var made=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,flat,w*4);made.Freeze();
        done=source.Clone();done.ImageSource=made;done.Freeze();plates[source]=done;return done;
    }
    static Brush BrushOf(Material m){
        var g=m as MaterialGroup;if(g!=null)return g.Children.Count==0?null:BrushOf(g.Children[0]);
        var d=m as DiffuseMaterial;if(d!=null)return d.Brush;var e=m as EmissiveMaterial;return e==null?null:e.Brush;
    }
    static Matrix3D Within(Model3D node,Matrix3D m){if(node.Transform!=null)m.Prepend(node.Transform.Value);return m;}
    // What one mesh becomes: its light, the line around it, and its triangles in two sets. Closed
    // shapes are turned outward and shown from outside only; loose sheets are shown from both sides.
    sealed class Drawing{public double[] tone;public Point3D[] rim;public List<int> line=new List<int>(),shut=new List<int>(),loose=new List<int>();}
    static readonly Dictionary<Material,Material> outside=new Dictionary<Material,Material>();
    // Its own copy of a paint, so that joining meshes by paint never mixes the two kinds.
    static Material Outside(Material m){Material q;if(outside.TryGetValue(m,out q))return q;q=m.Clone();q.Freeze();outside[m]=q;drawn.Add(q);if(veils.Contains(m))veils.Add(q);return q;}
    // Repaints a model in place. Joints keep working, because only the leaves change.
    static Model3DGroup Toon(Model3DGroup root,double ink=Ink,bool pictures=true){
        at3=null;Repaint(root,Matrix3D.Identity,ink,pictures);return root;
    }
    // The last forty figures keep their finished parts, group by group, for the next scene.
    static readonly Dictionary<string,List<Model3D[]>> finished=new Dictionary<string,List<Model3D[]>>();
    static List<Model3D[]> at3;static bool steady;
    static void ToonFigure(Model3DGroup root,string key){
        List<Model3D[]> known;
        if(finished.TryGetValue(key,out known)){int n=0;if(Reuse(root,known,ref n))return;}
        known=new List<Model3D[]>();steady=true;at3=known;var jobs=new List<Tracing>();Gather(root,Matrix3D.Identity,Ink,jobs);
        System.Threading.Tasks.Parallel.ForEach(jobs,j=>j.done=Trace3(j.p,j.ix,j.normals,j.box,j.width,j.world));foreach(var j in jobs)traced[j.of]=j;
        try{Repaint(root,Matrix3D.Identity,Ink,true);}finally{at3=null;traced.Clear();}
        if(steady){if(finished.Count>=40)finished.Clear();finished[key]=known;}
    }
    sealed class Tracing{public Model3D of;public Point3D[] p;public int[] ix;public Vector3D[] normals;public Rect3D box;public double width;public Matrix3D world;public Drawing done;}
    static readonly Dictionary<Model3D,Tracing> traced=new Dictionary<Model3D,Tracing>();
    static Tracing Job(GeometryModel3D body,MeshGeometry3D g,double width,Matrix3D world){return new Tracing{of=body,p=g.Positions.ToArray(),ix=g.TriangleIndices.ToArray(),normals=g.Normals.ToArray(),box=g.Bounds,width=width,world=world};}
    static void Gather(Model3DGroup set,Matrix3D m,double ink,List<Tracing> jobs){
        m=Within(set,m);foreach(var child in set.Children){
            var inner=child as Model3DGroup;if(inner!=null){Gather(inner,m,ink,jobs);continue;}
            var body=child as GeometryModel3D;var geo=body==null?null:body.Geometry as MeshGeometry3D;if(geo==null||geo.TriangleIndices.Count==0||body.Material==null||drawn.Contains(body.Material))continue;
            var full=Within(body,m);double unit=Math.Pow(Math.Abs(full.Determinant),1/3.0);if(unit>=1e-9)jobs.Add(Job(body,geo,ink/unit,full));
        }
    }
    static bool Reuse(Model3DGroup set,List<Model3D[]> known,ref int n){
        if(n>=known.Count)return false;var leaves=known[n++];var groups=set.Children.Where(q=>q is Model3DGroup).ToArray();
        for(int i=set.Children.Count-1;i>=0;i--)if(!(set.Children[i] is Model3DGroup))set.Children.RemoveAt(i);
        foreach(var q in leaves)set.Children.Add(q);
        foreach(Model3DGroup g in groups)if(!Reuse(g,known,ref n))return false;
        return true;
    }
    static void Repaint(Model3DGroup set,Matrix3D m,double ink,bool pictures){
        m=Within(set,m);var add=new List<Model3D>();var leaves=new List<Model3D>();int slot=-1;if(at3!=null){slot=at3.Count;at3.Add(null);}
        // Lines of parts that share a joint become one mesh.
        var rims=new List<Point3D>();var ids=new List<int>();var kids=set.Children.ToArray();set.Children.Clear();
        foreach(var child in kids){
            var inner=child as Model3DGroup;
            if(inner!=null){if(inner.IsFrozen)inner=Thaw(inner);set.Children.Add(inner);continue;}
            leaves.Add(child);var body=child as GeometryModel3D;if(body==null||body.Material==null||drawn.Contains(body.Material))continue;
            var geo=body.Geometry as MeshGeometry3D;if(geo==null||geo.TriangleIndices.Count==0)continue;
            var full=Within(body,m);double unit=Math.Pow(Math.Abs(full.Determinant),1/3.0);if(unit<1e-9)continue;
            bool still=body.Transform==null||body.Transform.Value.IsIdentity&&body.Transform.IsFrozen;if(!still&&!body.Transform.IsFrozen)steady=false;
            KeyValuePair<Color,char> mix;var brush=BrushOf(body.Material);var picture=brush as ImageBrush;var plain=brush as SolidColorBrush;Material skin;var uv=new PointCollection();bool wash=false;
            if(body.Material is EmissiveMaterial&&(plain==null||veils.Contains(body.Material)))continue;
            Tracing job;if(!traced.TryGetValue(body,out job)||job.world!=full){job=Job(body,geo,ink/unit,full);job.done=Trace3(job.p,job.ix,job.normals,job.box,job.width,job.world);}var d=job.done;
            if(body.Material is EmissiveMaterial)skin=Cel(plain.Color,'g');
            else if(mixes.TryGetValue(body.Material,out mix)||plain!=null){
                bool known=plain==null;var c=known?mix.Key:plain.Color;char f=known?mix.Value:'k';
                if(!known){var g=body.Material as MaterialGroup;if(g!=null&&g.Children.Any(q=>q is SpecularMaterial))f='m';else if(g!=null&&g.Children.Any(q=>q is EmissiveMaterial))f='e';}
                skin=Cel(c,f);var old=geo.TextureCoordinates;bool shade=known&&old.Count==geo.Positions.Count;var to=new Point[d.tone.Length];
                for(int k=0;k<to.Length;k++)to[k]=new Point(Math.Max(.004,Math.Min(.996,d.tone[k]+(shade?(old[k].Y-.60)*.62:0))),.5);uv=new PointCollection(to);
            }else if(picture!=null){skin=Slab(Plate(picture,1024,6,.55));uv=geo.TextureCoordinates;wash=pictures;}
            else continue;
            leaves.RemoveAt(leaves.Count-1);
            Action<PointCollection,Material,List<Model3D>> lay=(map,mat,into)=>{
                for(int k=0;k<2;k++){
                    var list=k==0?d.shut:d.loose;if(list.Count==0)continue;var g=new MeshGeometry3D{Positions=geo.Positions,Normals=geo.Normals,TextureCoordinates=map,TriangleIndices=new Int32Collection(list)};g.Freeze();
                    var paint=k==0?Outside(mat):mat;into.Add(new GeometryModel3D(g,paint){BackMaterial=k==0?null:paint,Transform=body.Transform});
                }
            };
            lay(uv,skin,leaves);
            if(wash)lay(new PointCollection(d.tone.Select(q=>new Point(Math.Max(.004,Math.Min(.996,q)),.5))),Shadow2(),add);
            if(d.line.Count==0)continue;
            if(still&&!wash){int start=rims.Count;rims.AddRange(d.rim);foreach(int k in d.line)ids.Add(start+k);}
            else{var g=new MeshGeometry3D{Positions=new Point3DCollection(d.rim),TriangleIndices=new Int32Collection(d.line)};g.Freeze();add.Add(new GeometryModel3D(g,null){BackMaterial=InkLine(),Transform=body.Transform});}
        }
        if(ids.Count>0){
            // Drop the points no line uses.
            var used=new int[rims.Count];var keep=new List<Point3D>();for(int i=0;i<ids.Count;i++){int k=ids[i];if(used[k]==0){keep.Add(rims[k]);used[k]=keep.Count;}ids[i]=used[k]-1;}
            var g=new MeshGeometry3D{Positions=new Point3DCollection(keep),TriangleIndices=new Int32Collection(ids)};g.Freeze();add.Add(new GeometryModel3D(g,null){BackMaterial=InkLine()});
        }
        leaves.AddRange(add);foreach(var q in leaves)set.Children.Add(q);
        if(slot>=0){foreach(var q in leaves)if(q.CanFreeze)q.Freeze();else steady=false;at3[slot]=leaves.ToArray();}
        foreach(var g in set.Children.OfType<Model3DGroup>().ToArray())Repaint(g,m,ink,pictures);
    }
    static long Edge(int a,int b){return a<b?(long)a<<32|(uint)b:(long)b<<32|(uint)a;}
    static Model3DGroup Thaw(Model3DGroup g){var copy=new Model3DGroup{Transform=g.Transform};foreach(var c in g.Children)copy.Children.Add(c);return copy;}
    // A slightly larger copy seen only from inside draws the line around a shape. Separate
    // pieces in one mesh are judged one by one: small ones get a finer line, specks get none, and
    // those wound the other way round are turned first. Vertex order is kept, so a bend can move both.
    static Drawing Trace3(Point3D[] p,int[] ix,Vector3D[] given,Rect3D box,double width,Matrix3D world){
        var d=new Drawing();int n=p.Length,T=ix.Length/3;
        var weld=new Dictionary<long,int>(n);var of=new int[n];var rep=new List<int>(n);double grid=Math.Max(box.SizeX,Math.Max(box.SizeY,box.SizeZ))/60000+1e-9;
        for(int i=0;i<n;i++){long key=((long)((p[i].X-box.X)/grid+.5)<<42)|((long)((p[i].Y-box.Y)/grid+.5)<<21)|(long)((p[i].Z-box.Z)/grid+.5);int j;if(!weld.TryGetValue(key,out j)){weld[key]=j=rep.Count;rep.Add(i);}of[i]=j;}
        int m=rep.Count;var up=new int[m];for(int i=0;i<m;i++)up[i]=i;Func<int,int> root=q=>{while(up[q]!=q){up[q]=up[up[q]];q=up[q];}return q;};
        for(int i=0;i<3*T;i+=3){int a=root(of[ix[i]]);for(int k=1;k<3;k++){int b=root(of[ix[i+k]]);if(a!=b)up[b]=a;}}
        var own=new int[m];for(int i=0;i<m;i++)own[i]=root(i);
        var volume=new double[m];var lo=new Point3D[m];var hi=new Point3D[m];var seen=new bool[m];var torn=new bool[m];
        for(int i=0;i<m;i++){int r=own[i];var q=p[rep[i]];if(!seen[r]){seen[r]=true;lo[r]=hi[r]=q;}else{lo[r]=new Point3D(Math.Min(lo[r].X,q.X),Math.Min(lo[r].Y,q.Y),Math.Min(lo[r].Z,q.Z));hi[r]=new Point3D(Math.Max(hi[r].X,q.X),Math.Max(hi[r].Y,q.Y),Math.Max(hi[r].Z,q.Z));}}
        var face=new Vector3D[T];var edges=new long[3*T];var way=new sbyte[3*T];int lines=0;
        for(int i=0;i<3*T;i+=3){
            int a=of[ix[i]],b=of[ix[i+1]],c=of[ix[i+2]];var A=p[rep[a]];var f=Vector3D.CrossProduct(p[rep[b]]-A,p[rep[c]]-A);face[i/3]=f;if(a==b||b==c||a==c)continue;
            int r=own[a];var mid=lo[r]+(hi[r]-lo[r])*.5;volume[r]+=Vector3D.DotProduct(f,A-mid);
            way[lines]=(sbyte)(a<b?1:-1);edges[lines++]=Edge(a,b);way[lines]=(sbyte)(b<c?1:-1);edges[lines++]=Edge(b,c);way[lines]=(sbyte)(c<a?1:-1);edges[lines++]=Edge(c,a);
        }
        // An edge used once is an open border. A closed, well wound shape crosses each edge both ways equally.
        Array.Sort(edges,way,0,lines);var open=new HashSet<long>();
        for(int i=0;i<lines;){int j=i,sum0=0;while(j<lines&&edges[j]==edges[i])sum0+=way[j++];if(sum0!=0){torn[own[(int)(edges[i]>>32)]]=true;if(j==i+1)open.Add(edges[i]);}i=j;}
        var sum=new Vector3D[m];var side=new Vector3D[m];
        for(int i=0;i<3*T;i+=3){
            int a=of[ix[i]],b=of[ix[i+1]],c=of[ix[i+2]],r=own[a];double s=volume[r]<0?-1:1;var f=face[i/3]*s;
            // Angle-free area weight is enough here; corners stay closed because they share one normal.
            sum[a]+=f;sum[b]+=f;sum[c]+=f;var size=hi[r]-lo[r];bool speck=size.Length<width*6;
            int i1=s>0?ix[i+1]:ix[i+2],i2=s>0?ix[i+2]:ix[i+1];var to=torn[r]||Math.Abs(volume[r])<1e-6*size.Length*size.Length*size.Length?d.loose:d.shut;to.Add(ix[i]);to.Add(i1);to.Add(i2);
            if(!speck){d.line.Add(ix[i]);d.line.Add(i1);d.line.Add(i2);}
            if(torn[r]&&open.Count>0)for(int k=0;k<3;k++){
                int from=k==0?a:k==1?b:c,next=k==0?b:k==1?c:a;if(!open.Contains(Edge(from,next)))continue;
                var e=Vector3D.CrossProduct(p[rep[next]]-p[rep[from]],face[i/3]);if(e.LengthSquared<1e-24)continue;e.Normalize();side[from]+=e;side[next]+=e;
            }
        }
        d.rim=new Point3D[n];d.tone=new double[n];var turn=world;turn.OffsetX=turn.OffsetY=turn.OffsetZ=0;
        for(int i=0;i<n;i++){
            int w=of[i],r=own[w];var v=sum[w];if(v.LengthSquared>1e-24)v.Normalize();else v=YAxis;double span=(hi[r]-lo[r]).Length,k=width*Math.Max(.30,Math.Min(1,span/(width*26)));
            var o=v;if(side[w].LengthSquared>1e-12){var e=side[w];e.Normalize();o=v*.35+e;}
            d.rim[i]=p[i]+o*k;
            var light=i<given.Length&&given[i].LengthSquared>1e-12?given[i]*(volume[r]<0&&given.Length==n&&Vector3D.DotProduct(given[i],sum[w])<0?-1:1):v;light=turn.Transform(light);if(light.LengthSquared>1e-24)light.Normalize();
            d.tone[i]=.5+.5*Vector3D.DotProduct(light,sun);
        }
        return d;
    }
    // Rocks, blades and other loose props, repainted once per shape and colour.
    static readonly Dictionary<Tuple<Geometry3D,Material>,Model3D> props=new Dictionary<Tuple<Geometry3D,Material>,Model3D>();
    static Model3D Prop(Model3D m){
        if(!anime)return m;var one=m as GeometryModel3D;if(one==null)return m is Model3DGroup?Drawn(m,.030):m;
        if(one.Material==null||one.Transform!=null&&!one.Transform.Value.IsIdentity)return m;
        var key=Tuple.Create(one.Geometry,one.Material);Model3D q;if(props.TryGetValue(key,out q))return q;
        q=Drawn(m,.045);q.Freeze();if(props.Count>300)props.Clear();props[key]=q;return q;
    }
    // A fresh, flattened and repainted copy of any still model.
    static Model3DGroup Drawn(Model3D source,double ink=Ink,bool pictures=true){return Toon(Flatten(source),ink,pictures);}
    // One square of the table: clear colour, a slanted shine and an inked rim.
    static ImageBrush Slate(Brush face){
        var source=face as ImageBrush;ImageBrush done;if(source==null){var c=((SolidColorBrush)face).Color;source=(ImageBrush)Pixels(8,8,(x,y)=>Argb(c.R,c.G,c.B));}
        else if(plates.TryGetValue(face,out done))return done;
        var flat=(BitmapSource)Plate(source,256,5,.30,1.26).ImageSource;int w=flat.PixelWidth,h=flat.PixelHeight;var px=new int[w*h];flat.CopyPixels(px,w*4,0);const int S=192;
        var slab=(ImageBrush)Pixels(S,S,(x,y)=>{
            double u=(x+.5)/S,v=(y+.5)/S,d=Math.Max(Math.Abs(u-.5),Math.Abs(v-.5))*2,k=1,up=.05;int p=px[(int)(v*h)*w+(int)(u*w)];double s=u+v*.55;
            if(s>.46&&s<.60||s>.645&&s<.675)up=.17;if(d>.80&&d<.845)up=.30;if(d>.955){up=0;k=.16;}else if(u+(1-v)<.34&&d<.8)k=.86;
            return Argb((p>>16&255)*k*(1-up)+255*up,(p>>8&255)*k*(1-up)+255*up,(p&255)*k*(1-up)+255*up+(k<.5?14:0));
        });
        plates[face]=slab;return slab;
    }
    // Hard steps for light effects.
    static double Step3(double q){return q>.62?1:q>.30?.58:q>.10?.24:0;}
    void SetAnime(bool on){
        if(on==anime)return;anime=on;
        sculpt.Clear();minis.Clear();cutouts.Clear();floorTiles.Clear();floorKey=null;floorMesh=null;trims.Clear();stages.Clear();diceMade.Clear();finished.Clear();props.Clear();SaveLook();
    }
}
