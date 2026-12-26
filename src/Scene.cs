using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Controls;
using System.Runtime.InteropServices;
using System.Runtime.CompilerServices;
using System.Linq;
using System.Collections.Generic;

partial class Studio {
    // Probe a triangle once. Some remote or locked Windows sessions accept a 3D
    // scene but composite a fully transparent viewport. Never ship a blank board.
    static bool? fallback;
    static bool Software(){
        if(fallback.HasValue)return fallback.Value;
        var view=new Viewport3D{Width=24,Height=24};
        view.Camera=new OrthographicCamera(new Point3D(0,0,4),new Vector3D(0,0,-1),YAxis,2);
        var mesh=new MeshGeometry3D{Positions=new Point3DCollection{new Point3D(-1,-1,0),new Point3D(1,-1,0),new Point3D(0,1,0)},TriangleIndices=new Int32Collection{0,1,2}};
        view.Children.Add(new ModelVisual3D{Content=Group(new AmbientLight(Colors.White),Shape(mesh,Brushes.White))});
        view.Measure(new Size(24,24));view.Arrange(new Rect(0,0,24,24));view.UpdateLayout();
        var bmp=new RenderTargetBitmap(24,24,96,96,PixelFormats.Pbgra32);bmp.Render(view);
        var pixels=new int[576];bmp.CopyPixels(pixels,96,0);
        fallback=pixels[300]==0||Environment.GetEnvironmentVariable("DDM_SOFTWARE")=="1";
        return fallback.Value;
    }
    // Materials drawn with real transparency instead of a cut-out.
    static readonly HashSet<Material> veils=new HashSet<Material>();
    // Plain colours that add light instead of covering what is behind them.
    static readonly HashSet<Material> trails=new HashSet<Material>();
    class Scene : Grid {
        public ProjectionCamera Camera;
        // Films render at half size in software so they stay fluid.
        public bool Cinema;
        readonly double[] lens=new double[4];
        Model3D scene;
        bool dirty;
        WriteableBitmap frame;
        int w,h;
        int[] pixels;
        float[] depth;
        [DllImport(Engine)]static extern void arena_render(int w,int h,[In,Out]int[] pixels,[In,Out]float[] depth,int n,Point3D[] pts,Point[] uv,int size,int[] indices,double[] matrix,int tw,int th,int[] texture,int ink,double[] lens,int blend);
        class Surface{
            public int[] tex;public int w,h,color,blend;public Point[] uv;public int[] index;PointCollection source;
            public void Update(MeshGeometry3D geo){
                if(source==geo.TextureCoordinates)return;
                source=geo.TextureCoordinates;uv=source.ToArray();index=geo.TriangleIndices.ToArray();
            }
            public Surface(GeometryModel3D obj){
                var geo=(MeshGeometry3D)obj.Geometry;
                Update(geo);
                bool shell=obj.Material==null;var m=obj.Material??obj.BackMaterial;blend=shell?4:veils.Contains(m)?2:m is EmissiveMaterial&&(((EmissiveMaterial)m).Brush is ImageBrush||trails.Contains(m))?1:0;
                if(drawn.Contains(m)&&blend==0)blend=3;
                if(m is MaterialGroup)m=((MaterialGroup)m).Children[0];
                var b=m is DiffuseMaterial?((DiffuseMaterial)m).Brush:((EmissiveMaterial)m).Brush;
                if(b is ImageBrush && uv.Length==geo.Positions.Count){
                    var data=new FormatConvertedBitmap((BitmapSource)((ImageBrush)b).ImageSource,PixelFormats.Bgra32,null,0);
                    w=data.PixelWidth;h=data.PixelHeight;tex=new int[w*h];data.CopyPixels(tex,w*4,0);
                }else {
                    Color c=b is SolidColorBrush?((SolidColorBrush)b).Color:Colors.Silver;
                    color=(c.R<<16)+(c.G<<8)+c.B;if(blend==1)color|=unchecked((int)0xFF000000);
                }
            }
        }
        static readonly ConditionalWeakTable<GeometryModel3D,Surface> surfaces=new ConditionalWeakTable<GeometryModel3D,Surface>();
        static readonly ConditionalWeakTable<Point3DCollection,Point3D[]> vertices=new ConditionalWeakTable<Point3DCollection,Point3D[]>();
        public void Set(Model3D model,bool animate=true){
            if(!Software()){
                var v=new Viewport3D{Camera=Camera,Width=Width,Height=Height};
                v.Children.Add(new ModelVisual3D{Content=model});Children.Add(v);return;
            }
            int part=Cinema?2:1;w=(int)Width/part;h=(int)Height/part;scene=model;
            frame=new WriteableBitmap(w,h,96,96,PixelFormats.Pbgra32,null);
            pixels=new int[w*h];depth=new float[w*h];
            Children.Add(new Image{Source=frame,Width=Width,Height=Height});
            dirty=true;
            if(animate){
                model.Changed+=(s,e)=>dirty=true;
                Loaded+=(s,e)=>CompositionTarget.Rendering+=Paint;
                Unloaded+=(s,e)=>CompositionTarget.Rendering-=Paint;
            }
            Paint(null,null);
        }
        void Paint(object sender,EventArgs args){
            if(!dirty||scene==null)return;
            dirty=false;
            Array.Clear(pixels,0,pixels.Length);
            for(int i=0;i<depth.Length;i++)depth[i]=float.MinValue;
            var z=-Camera.LookDirection;z.Normalize();
            var x=Vector3D.CrossProduct(Camera.UpDirection,z);x.Normalize();
            var y=Vector3D.CrossProduct(z,x);
            var view=new Matrix3D(x.X,y.X,z.X,0,x.Y,y.Y,z.Y,0,x.Z,y.Z,z.Z,0,0,0,0,1);
            view.TranslatePrepend(-(Vector3D)Camera.Position);
            var wide=Camera as PerspectiveCamera;lens[0]=0;
            if(wide!=null){
                lens[0]=w*.5/Math.Tan(wide.FieldOfView*Math.PI/360);lens[1]=w*.5;lens[2]=h*.5;lens[3]=Math.Max(.05,wide.NearPlaneDistance);
            }else{
                double scale=w/((OrthographicCamera)Camera).Width;
                view.Scale(new Vector3D(scale,-scale,scale));view.Translate(new Vector3D(w*.5,h*.5,0));
            }
            DrawModel(scene,view);
            frame.WritePixels(new Int32Rect(0,0,w,h),pixels,w*4,0);
        }
        void DrawModel(Model3D model,Matrix3D matrix){
            matrix.Prepend(model.Transform.Value);
            if(model is Model3DGroup){
                foreach(var child in ((Model3DGroup)model).Children)DrawModel(child,matrix);
                return;
            }
            var body=model as GeometryModel3D;
            if(body==null)return;
            var geo=(MeshGeometry3D)body.Geometry;
            var s=surfaces.GetValue(body,q=>new Surface(q));
            s.Update(geo);
            var pts=vertices.GetValue(geo.Positions,q=>q.ToArray());
            double[] a={matrix.M11,matrix.M12,matrix.M13,matrix.M21,matrix.M22,matrix.M23,matrix.M31,matrix.M32,matrix.M33,matrix.OffsetX,matrix.OffsetY,matrix.OffsetZ};
            arena_render(w,h,pixels,depth,pts.Length,pts,s.uv,s.index.Length,s.index,a,s.w,s.h,s.tex,s.color,lens,s.blend);
        }
        public static void Refresh(Panel panel){
            if(!Software())return;
            foreach(UIElement e in panel.Children){
                if(e is Scene)((Scene)e).Paint(null,null);
                else if(e is Panel)Refresh((Panel)e);
            }
        }
    }
}
