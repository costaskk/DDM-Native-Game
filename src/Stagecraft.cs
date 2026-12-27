using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Picture effects around the attack films: the close-up panel, inked lettering,
// speed lines, light changes and the ghosts a fast attacker leaves behind.
partial class Studio {
    static Geometry Letters(string words,string face,double size,bool slant){
        var text=new FormattedText(words,System.Globalization.CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface(new FontFamily(face),slant?FontStyles.Italic:FontStyles.Normal,FontWeights.Black,FontStretches.Normal),size,Brushes.White,1.0);
        var g=text.BuildGeometry(new Point());g.Freeze();return g;
    }
    // Lettering with a dark outline and a coloured edge, scaled to fit a width.
    static Canvas Inked(string words,double size,double width,string top,string bottom,string edge,string face="Georgia",bool slant=true){
        var g=Letters(words,face,size,slant);if(g.Bounds.Width>width){size*=width/g.Bounds.Width;g=Letters(words,face,size,slant);}
        var box=new Canvas{Width=g.Bounds.Right,Height=size*1.25,IsHitTestVisible=false};
        box.Children.Add(new System.Windows.Shapes.Path{Data=g,Stroke=B(edge),StrokeThickness=size*.20,StrokeLineJoin=PenLineJoin.Round});
        box.Children.Add(new System.Windows.Shapes.Path{Data=g,Stroke=B("#0A0F1C"),StrokeThickness=size*.12,StrokeLineJoin=PenLineJoin.Round});
        box.Children.Add(new System.Windows.Shapes.Path{Data=g,Fill=new LinearGradientBrush(Col(top),Col(bottom),90)});
        return box;
    }
    static string Shaded(string c,double k){var q=Col(c);return string.Format("#{0:X2}{1:X2}{2:X2}",Clamp8(q.R*k),Clamp8(q.G*k),Clamp8(q.B*k));}
    // The name of an attack sits between the health plates, clear of every figure.
    static void Banner(Shot s,string words,string[] ink,double t0,double t1){
        var plate=Put(s.c,new Canvas{Width=452,Height=60,IsHitTestVisible=false},414,66);
        plate.Children.Add(new System.Windows.Shapes.Polygon{Points=new PointCollection{new Point(26,8),new Point(452,8),new Point(426,52),new Point(0,52)},Fill=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Col("#E0060F1C"),0),new GradientStop(Color.FromArgb(230,(byte)(Col(ink[0]).R/3),(byte)(Col(ink[0]).G/3),(byte)(Col(ink[0]).B/3)),.5),new GradientStop(Col("#E0060F1C"),1)},0),Stroke=B(ink[0]),StrokeThickness=1.6});
        var name=Inked(words,30,392,"#FFFFFF",ink[1],Shaded(ink[0],.75));Put(plate,name,(452-name.Width)/2,30-name.Height*.52);
        var wipe=new RectangleGeometry(new Rect(0,-20,0,100));plate.Clip=wipe;
        s.parts.Add(t=>{double q=t-t0;bool on=q>=0&&t<t1+.3;plate.Visibility=on?Visibility.Visible:Visibility.Hidden;if(!on)return;plate.Opacity=1-Smooth((t-t1)/.3);wipe.Rect=new Rect(0,-20,460*Smooth(q/.20),100);});
    }
    static readonly Dictionary<string,Brush> streaks=new Dictionary<string,Brush>();
    static Brush Streaks(string tint,string core){
        Brush b;string key=tint+core+anime;if(streaks.TryGetValue(key,out b))return b;
        var r=new Random(12);var a=Tone(tint);var c=Tone(core);const int W=256,H=192;var line=new double[H];var phase=new double[H];var run=new double[H];
        for(int y=0;y<H;){int n=1+r.Next(r.Next(3)==0?9:3);double k=r.NextDouble();k=k<.45?0:k<.8?.35:1;double p=r.NextDouble(),q=.35+.6*r.NextDouble();for(int i=0;i<n&&y<H;i++,y++){line[y]=k;phase[y]=p;run[y]=q;}}
        b=Pixels(W,H,(x,y)=>{double v=y/(double)H,dark=.20+.32*Math.Sin(3.1416*v),u=(x/(double)W+phase[y])%1,k=u<run[y]?line[y]*Math.Min(1,Math.Min(u,run[y]-u)*14):0;var q=a*dark+(a*.65+c*.55)*k*(.35+.65*Math.Sin(3.1416*v));return Argb(Math.Min(255,q.X*255),Math.Min(255,q.Y*255),Math.Min(255,q.Z*255));});
        streaks[key]=b;return b;
    }
    // Where the face sits beside the point a figure fires from: right, up, forward, distance.
    static readonly Dictionary<int,double[]> faces=new Dictionary<int,double[]>{
        {1,new[]{0,0.1,-0.1,1.1}},{20,new[]{0,-0.09,-0.1,1.1}},{208,new[]{0,-0.09,-0.1,1.1}},{32,new[]{0.36,-0.13,-0.1,1.08}},{34,new[]{0,-0.11,-0.1,1}},{99,new[]{0,-0.11,-0.1,1}},{55,new[]{0,.0,0,3.04}},{124,new[]{0,-.044,-.1,1.39}},{125,new[]{0,-.021,-.08,1.38}},{126,new[]{0,.17,-.08,1.62}},{127,new[]{0,.014,-.10,2.13}},{138,new[]{0,-.017,-.182,1.24}},{352,new[]{0,-0.08,-0.1,1}},{213,new[]{0,-0.06,-0.1,1}},{316,new[]{0,-0.09,-0.1,1}},{118,new[]{-0.24,-0.06,-0.1,1.15}},{179,new[]{0,-0.12,-0.1,1}},{243,new[]{0,0.12,-0.1,1.1}},{244,new[]{0,0.005,-0.07,1.05}},{245,new[]{0,.07,-.09,1.1}},{344,new[]{0,0.05,-0.1,1.55}},{220,new[]{0,0.2,-0.1,1.35}},{225,new[]{0,-0.05,-0.1,1.05}},{35,new[]{0,0.06,-0.1,1.25}},{350,new[]{0,-0.1,-0.1,1}},{328,new[]{0,0.06,-0.1,1.05}},{276,new[]{0,.011,-0.1,1.34}},{289,new[]{0,-0.02,-0.1,1.1}},{229,new[]{0,0.05,-0.1,1.2}},{230,new[]{0,0.05,-0.1,1.2}},{168,new[]{0,-0.03,-0.1,1.05}},{180,new[]{0,0,-0.1,1}}
    };
    // A slanted panel cuts across the picture: the attacker's face, alive, beside the attack's name.
    void CutIn(Shot s,Actor self,int id,string words,string[] ink,double m,double t0,double t1){
        // Follow the face from rest into the wind-up.
        Point3D calm=self.mouth,tense=self.mouth;if(self.muzzle!=null){calm=self.muzzle(new Beat());tense=self.muzzle(new Beat{wind=1});self.pose(new Beat());}
        // Compose the trio around their heads instead of the foremost talon.
        if(id==55)calm=tense=new Point3D(0,.739,.018);
        double[] trim;if(!faces.TryGetValue(id,out trim))trim=new[]{0,.03,-.10,1.0};var shift=new Vector3D(trim[0]*m,trim[1],trim[2]);
        var c=Put(s.fx,new Canvas{Width=1280,Height=760,IsHitTestVisible=false},0,0);
        var veil=Put(c,new Canvas{Width=1280,Height=616,Background=B("#040810")},0,56);
        var band=Put(c,new Canvas{Width=1280,Height=760},0,0);Func<double,Geometry> shape=k=>{double y=372,h=176*k;var g=new StreamGeometry();using(var d=g.Open()){d.BeginFigure(new Point(-4,y+52-h),true,true);d.LineTo(new Point(1284,y-52-h),true,false);d.LineTo(new Point(1284,y-52+h),true,false);d.LineTo(new Point(-4,y+52+h),true,false);}g.Freeze();return g;};
        var back=Put(band,new Canvas{Width=2560,Height=760},0,0);var paint=Streaks(ink[0],ink[1]).Clone();((ImageBrush)paint).Viewport=new Rect(0,0,1280,560);paint.Freeze();back.Background=paint;var slide=new TranslateTransform();back.RenderTransform=slide;
        var glow=Put(band,new Canvas{Width=1280,Height=760},0,0);glow.Background=new RadialGradientBrush(new GradientStopCollection{new GradientStop(Color.FromArgb(210,Col(ink[1]).R,Col(ink[1]).G,Col(ink[1]).B),0),new GradientStop(Color.FromArgb(0,Col(ink[0]).R,Col(ink[0]).G,Col(ink[0]).B),1)}){Center=new Point(m>0?.27:.73,.49),GradientOrigin=new Point(m>0?.27:.73,.49),RadiusX=.30,RadiusY=.36};
        var view=Put(band,new Scene{Width=1280,Height=760,Cinema=true},0,0);var cam=new PerspectiveCamera{NearPlaneDistance=.1,FarPlaneDistance=40,FieldOfView=34};view.Camera=cam;
        var set=Lit();set.Children.Add(self.root);view.Set(set);
        double wide=700;var name=Inked(words,78,wide,"#FFFFFF",ink[1],ink[0]);double nx=m>0?1240-name.Width:40;
        var who=Inked(FigureName(id),27,wide,ink[1],ink[1],Shaded(ink[0],.55));
        Put(band,name,nx,392-name.Height*.62);Put(band,who,m>0?1236-who.Width:44,340-name.Height*.55);
        var top=new System.Windows.Shapes.Line{Stroke=B(ink[1]),StrokeThickness=5};var low=new System.Windows.Shapes.Line{Stroke=B(ink[1]),StrokeThickness=5};c.Children.Add(top);c.Children.Add(low);
        s.parts.Add(t=>{
            bool on=t>=t0&&t<=t1+.20;c.Visibility=on?Visibility.Visible:Visibility.Collapsed;if(!on)return;
            double q=t-t0,k=Smooth(q/.16)*(1-Smooth((t-t1)/.18));veil.Opacity=.55*k;band.Clip=shape(k);
            double h=176*k;foreach(var e in new[]{top,low}){double d=e==top?-h:h;e.X1=-4;e.X2=1284;e.Y1=424+d;e.Y2=320+d;e.Opacity=k;}
            slide.X=-((q*2100)%1280);double come=1-Math.Pow(1-Sat((q-.06)/.24),3);
            Canvas.SetLeft(name,nx+(1-come)*560*m-16*q*m);Canvas.SetLeft(who,(m>0?1236-who.Width:44)-(1-come)*380*m);
            // The lens drifts in on the face.
            var p=self.World(Mix(calm,tense,Smooth((t-.10)/1.0))+shift);double far=(2.15-.26*Smooth(q/1.1))*Math.Max(.8,self.size/1.5)*trim[3];var dir=new Vector3D((id==55||id==127?1.32:.80)*m,.06,1);dir.Normalize();var eye=p+dir*far;var look=p-eye;look.Normalize();
            var right=Vector3D.CrossProduct(look,YAxis);right.Normalize();double off=far*Math.Tan(17*Math.PI/180)*.46*m;double shake=.006*Math.Sin(q*71);
            cam.Position=eye+right*off+new Vector3D(0,shake,0);cam.LookDirection=look;cam.UpDirection=new Vector3D(-.10*m,1,0);
        });
        s.Cue(t0,()=>Cue(101));
    }
    static readonly Dictionary<string,Geometry[]> rushes=new Dictionary<string,Geometry[]>();
    static Geometry[] Rush(){
        Geometry[] g;if(rushes.TryGetValue("",out g))return g;g=new Geometry[4];
        for(int f=0;f<4;f++){var r=new Random(50+f);var path=new StreamGeometry();using(var d=path.Open())for(int i=0;i<64;i++){double a=i*6.2832/64+.09*r.NextDouble(),R=390+230*r.NextDouble(),w=.006+.012*r.NextDouble();d.BeginFigure(new Point(R*Math.Cos(a),R*Math.Sin(a)*.78),true,true);d.LineTo(new Point(1500*Math.Cos(a-w),1500*Math.Sin(a-w)),false,false);d.LineTo(new Point(1500*Math.Cos(a+w),1500*Math.Sin(a+w)),false,false);}path.Freeze();g[f]=path;}
        return rushes[""]=g;
    }
    // Lines that rush in on one point of the picture.
    static void Focus(Shot s,string ink,double t0,double t1,double strength,Func<Point3D> at){
        var frames=Rush();var p=new System.Windows.Shapes.Path{Fill=B(ink),IsHitTestVisible=false};var clip=Put(s.fx,new Canvas{Width=1280,Height=616,ClipToBounds=true,IsHitTestVisible=false},0,56);clip.Children.Add(p);
        s.parts.Add(t=>{bool on=t>=t0&&t<=t1;clip.Visibility=on?Visibility.Visible:Visibility.Collapsed;if(!on)return;p.Data=frames[(int)((t-t0)*20)%4];p.Opacity=strength*Smooth((t-t0)/.06)*(1-Smooth((t-t1+.12)/.12));var c=s.Project(at());Canvas.SetLeft(p,c.X);Canvas.SetTop(p,c.Y-56);});
    }
    static void Flash(Shot s,string ink,double t0,double strength,double life=.26){
        var b=Box(s.fx,0,56,1280,616,ink);b.IsHitTestVisible=false;
        s.parts.Add(t=>{double q=t-t0;bool on=q>=0&&q<life;b.Visibility=on?Visibility.Visible:Visibility.Collapsed;if(on)b.Opacity=strength*Math.Pow(1-q/life,1.6);});
    }
    // The set grows dark and takes on the colour of the coming attack.
    static void Mood(Shot s,string[] ink,double t0,double release,double hit,double end){
        var tone=Col(ink[0]);var sky=new Canvas{Width=1280,Height=760,IsHitTestVisible=false,Opacity=0};s.c.Children.Insert(s.c.Children.IndexOf(s.view),sky);
        sky.Background=new RadialGradientBrush(new GradientStopCollection{new GradientStop(Color.FromRgb((byte)(tone.R*.62),(byte)(tone.G*.62),(byte)(tone.B*.62)),0),new GradientStop(Color.FromRgb((byte)(tone.R*.20),(byte)(tone.G*.20),(byte)(tone.B*.22)),.5),new GradientStop(Col("#03060D"),1)}){Center=new Point(.5,.44),GradientOrigin=new Point(.5,.44),RadiusX=.75,RadiusY=.85};
        var rays=new System.Windows.Shapes.Path{Fill=new SolidColorBrush(Color.FromArgb(58,Col(ink[1]).R,Col(ink[1]).G,Col(ink[1]).B))};var g=new StreamGeometry();using(var d=g.Open())for(int i=0;i<18;i++){double a=i*6.2832/18,w=.060+.045*(i%3);d.BeginFigure(new Point(0,0),true,true);d.LineTo(new Point(1200*Math.Cos(a-w),1200*Math.Sin(a-w)),false,false);d.LineTo(new Point(1200*Math.Cos(a+w),1200*Math.Sin(a+w)),false,false);}g.Freeze();rays.Data=g;var turn=new RotateTransform();rays.RenderTransform=turn;var frame=Put(sky,new Canvas{Width=1280,Height=760,ClipToBounds=true},0,0);Put(frame,rays,640,330);
        s.parts.Add(t=>{double k=Smooth((t-t0)/.5)*(1-Smooth((t-end)/.6));sky.Opacity=k;turn.Angle=t*16;});
        s.light0=t=>{double k=Smooth((t-t0)/.5)*(1-Smooth((t-release)/.12)*.45)*(1-Smooth((t-end+.1)/.6));return 1-.62*k+.55*Pulse(t-hit,5);};
    }
    // Copies of a figure in one flat light. They share its joints, so they hold its pose.
    static readonly Dictionary<string,Material> spirits=new Dictionary<string,Material>();
    static Model3D Spirit(Model3D source,Material m){
        var body=source as GeometryModel3D;if(body!=null)return body.Material==null||body.Material is EmissiveMaterial||veils.Contains(body.Material)?null:new GeometryModel3D(body.Geometry,m){Transform=body.Transform};
        var group=source as Model3DGroup;if(group==null)return null;var copy=new Model3DGroup{Transform=group.Transform};foreach(var child in group.Children){var q=Spirit(child,m);if(q!=null)copy.Children.Add(q);}return copy;
    }
    static void Ghosts(Shot s,Actor self,string tint,double t0,double t1,Func<double,Transform3D> where){
        for(int k=0;k<3;k++){
            string key=tint+k;Material m;if(!spirits.TryGetValue(key,out m)){var c=Tone(tint)*(.30-.08*k);m=new EmissiveMaterial(new SolidColorBrush(Color.FromRgb((byte)(c.X*255),(byte)(c.Y*255),(byte)(c.Z*255))));m.Freeze();spirits[key]=m;trails.Add(m);}
            var copy=new Model3DGroup();foreach(var part in self.root.Children){var q=Spirit(part,m);if(q!=null)copy.Children.Add(q);}var holder=new Model3DGroup();s.back.Children.Add(holder);bool on=false;double lag=.040*(k+1);
            s.parts.Add(t=>{bool now=t>=t0&&t<=t1+lag;if(now!=on){on=now;if(on)holder.Children.Add(copy);else holder.Children.Clear();}if(on)copy.Transform=where(t-lag);});
        }
    }
}
