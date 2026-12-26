using System;
using Run=System.Windows.Documents.Run;
using System.Text.RegularExpressions;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Shapes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using Path=System.IO.Path;
using Brush=System.Windows.Media.Brush;

class Card {
    static readonly Dictionary<int,string[]> library=File.ReadAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Abilities.tsv")).Select(l=>l.Split('\t')).ToDictionary(v=>int.Parse(v[0]));
    public string timing, progress;
    public string NoteTitle { get {return progress=="Check stats"?"RESTORED   /   SOURCE STATISTICS":progress=="Partial"?"PARTIAL   /   REMAINING RULES":"PRINTED RULE   /   NOT YET PLAYABLE";} }
    public string[] r;
    public int id;
    public string name, art;
    public bool mesh,hd;
    public bool Illustration { get {return File.Exists(art+".art.jpg");} }
    public Card(string line){
        r=line.Split('\t');id=int.Parse(r[0]);name=r[1];art="Art/"+id;
        var entry=library[id];timing=entry[1];r[9]=entry[2];progress=entry[3];r[11]=entry[4];
        mesh=File.Exists(art+".mesh");hd=File.Exists(art+".hd.png");
    }
    public string Stats { get {return r[5]+" HP      "+r[6]+" ATK      "+r[7]+" DEF";} }
}
class Pad {
    const string lib="SDL2.dll";
    [DllImport(lib)]static extern int SDL_InitSubSystem(uint f);
    [DllImport(lib)]static extern void SDL_QuitSubSystem(uint f);
    [DllImport(lib)]static extern int SDL_NumJoysticks();
    [DllImport(lib)]static extern IntPtr SDL_GameControllerOpen(int i);
    [DllImport(lib)]static extern int SDL_GameControllerGetAttached(IntPtr p);
    [DllImport(lib)]static extern void SDL_GameControllerClose(IntPtr p);
    [DllImport(lib)]static extern void SDL_PumpEvents();
    [DllImport(lib)]static extern void SDL_FlushEvents(uint a,uint b);
    [DllImport(lib)]static extern void SDL_GameControllerUpdate();
    [DllImport(lib)]static extern byte SDL_GameControllerGetButton(IntPtr p,int b);
    [DllImport(lib)]static extern short SDL_GameControllerGetAxis(IntPtr p,int b);
    [DllImport(lib)]static extern int SDL_JoystickAttachVirtual(int type,int axes,int buttons,int hats);
    [DllImport(lib)]static extern IntPtr SDL_JoystickOpen(int i);
    [DllImport(lib)]static extern int SDL_JoystickSetVirtualButton(IntPtr j,int button,byte val);
    [DllImport(lib)]static extern int SDL_JoystickSetVirtualAxis(IntPtr j,int axis,short val);
    [DllImport(lib)]static extern void SDL_JoystickClose(IntPtr j);
    [DllImport(lib)]static extern int SDL_JoystickDetachVirtual(int i);
    public void Test(){
        if(SDL_InitSubSystem(0x2000)!=0)throw new Exception("SDL");
        init=true;
        int i=SDL_JoystickAttachVirtual(1,6,21,1);
        if(i<0)throw new Exception("Virtual controller");
        var joy=SDL_JoystickOpen(i);p=SDL_GameControllerOpen(i);
        if(joy==IntPtr.Zero||p==IntPtr.Zero)throw new Exception("Open controller");
        foreach(int b in new[]{0,1,2,3,4,6,7,8,9,10,11,12,13,14}){
            SDL_JoystickSetVirtualButton(joy,b,1);
            if((Read()&(1<<b))==0)throw new Exception("Controller button "+b);
            SDL_JoystickSetVirtualButton(joy,b,0);Read();
        }
        SDL_JoystickSetVirtualAxis(joy,0,24000);if((Read()&(1<<14))==0)throw new Exception("Stick");
        SDL_JoystickClose(joy);SDL_JoystickDetachVirtual(i);Stop();
    }
    IntPtr p; int last,repeat; bool init;
    public void Stop(){if(p!=IntPtr.Zero)SDL_GameControllerClose(p);p=IntPtr.Zero;if(init)SDL_QuitSubSystem(0x2000);init=false;last=0;}
    public int Read(){
        if(!init){if(SDL_InitSubSystem(0x2000)!=0)return 0;init=true;}
        SDL_PumpEvents();SDL_FlushEvents(0,65535);SDL_GameControllerUpdate();
        if(p!=IntPtr.Zero && SDL_GameControllerGetAttached(p)==0){Stop();return 0;}
        if(p==IntPtr.Zero){if(repeat-->0)return 0;repeat=25;for(int i=0;i<SDL_NumJoysticks()&&p==IntPtr.Zero;i++)p=SDL_GameControllerOpen(i);}
        if(p==IntPtr.Zero)return 0;
        int keys=0;for(int i=0;i<15;i++)if(i!=5&&SDL_GameControllerGetButton(p,i)>0)keys|=1<<i;
        if(SDL_GameControllerGetButton(p,20)>0)keys|=32; // touch pad, leave the system button alone
        int x=SDL_GameControllerGetAxis(p,0),y=SDL_GameControllerGetAxis(p,1);
        if(Math.Abs(x)>16000)keys|=1<<(x>0?14:13);
        if(Math.Abs(y)>16000)keys|=1<<(y>0?12:11);
        int pressed=keys&~last;
        if(keys!=last)repeat=13;else if(--repeat<=0){pressed|=keys&0x7800;repeat=4;}
        last=keys;return pressed;
    }
}
partial class Studio : Window {
    const string Gold="#F6CE81",White="#F2F1E9",Muted="#A4B5CB",Teal="#6CE5E0",Dark="#0A1426";
    public static Color Col(string s){return (Color)ColorConverter.ConvertFromString(s);}
    public static Brush B(string s){var b=new SolidColorBrush(Col(s));b.Freeze();return b;}
    public static T Put<T>(Panel c,T a,double x,double y) where T:UIElement{Canvas.SetLeft(a,x);Canvas.SetTop(a,y);c.Children.Add(a);return a;}
    public static TextBlock Text(Panel c,string s,double x,double y,double size,string color=White,double width=0,bool bold=false,string font="Segoe UI"){
        var t=new TextBlock{Text=s,FontFamily=new FontFamily(font),FontSize=size,Foreground=B(color),FontWeight=bold?FontWeights.Bold:FontWeights.Normal};
        if(width>0){t.Width=width;t.TextWrapping=TextWrapping.Wrap;}return Put(c,t,x,y);
    }
    public static Border Box(Panel c,double x,double y,double w,double h,string color,string border=null,int radius=0){
        return Put(c,new Border{Width=w,Height=h,Background=B(color),CornerRadius=new CornerRadius(radius),BorderBrush=border==null?null:B(border),BorderThickness=new Thickness(border==null?0:1)},x,y);
    }
    static void Line(Panel c,double x,double y,double a,double b,string color,double thick=1){
        c.Children.Add(new Line{X1=x,Y1=y,X2=a,Y2=b,Stroke=B(color),StrokeThickness=thick});
    }
    static void Ring(Panel c,double x,double y,double r,string color,double width=1){
        Put(c,new Ellipse{Width=r*2,Height=r*2,Stroke=B(color),StrokeThickness=width},x-r,y-r);
    }
    static void Glyph(Panel a,string key,double x,double y,string caption="",double scale=1){
        bool wide=key.Length>1;double w=wide?Math.Max(39,key.Length*8+9):27;
        var c=Put(a,new Canvas{IsHitTestVisible=false,Width=w,Height=27,RenderTransform=new ScaleTransform(scale,scale)},x,y);
        Box(c,0,0,w,27,"#182235","#8C9CB3",wide?7:16);
        if(key=="X"){Line(c,7,7,20,20,"#91BCFF",2.5);Line(c,20,7,7,20,"#91BCFF",2.5);}
        else if(key=="O") Ring(c,13.5,13.5,8,"#FF8D92",2.4);
        else if(key=="S")Box(c,6.5,6.5,14,14,"Transparent","#FFB3DE",1).BorderThickness=new Thickness(2);
        else if(key=="T"){Line(c,13.5,5,5,20,Teal,2);Line(c,13.5,5,22,20,Teal,2);Line(c,4,20,23,20,Teal,2);}
        else Text(c,key,0,4,12,White,w,true).TextAlignment=TextAlignment.Center;
        if(caption!="")Text(c,caption,w+10,3,14,Muted,0,true);
    }
    static Border Button(Panel c,string title,double x,double y,double w,double h,Action fn,bool active=false,bool primary=false){
        var b=Box(c,x,y,w,h,Dark,primary?"#FFE9BC":active?Teal:"#3B5570",8);b.Cursor=Cursors.Hand;b.Background=primary?goldFace:active?liveFace:plainFace;
        b.Child=new TextBlock{Text=title,FontFamily=new FontFamily("Segoe UI Semibold"),FontSize=h>48?18:h<30?12.5:15,FontWeight=FontWeights.SemiBold,Foreground=B(primary?Dark:active?Teal:White),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        var bg=b.Background; b.MouseEnter+=(s,e)=>b.Background=primary?goldLit:plainLit;b.MouseLeave+=(s,e)=>b.Background=bg;
        b.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;fn();};return b;
    }
    static Brush Fade(string a,string b){var g=new LinearGradientBrush(Col(a),Col(b),90);g.Freeze();return g;}
    static readonly Brush goldFace=Fade("#FFE0A2","#E9B25E"),goldLit=Fade("#FFF0CC","#FFCB7C"),liveFace=Fade("#2F6476","#1B3E4E"),plainFace=Fade("#D21D344F","#D2101E32"),plainLit=Fade("#3C6580","#264558");
    static void Backdrop(Canvas a,double x,double y){
        var bg=new RadialGradientBrush(Col("#173F54"),Col("#070D1C")){Center=new Point(x/1280,y/760),GradientOrigin=new Point(x/1280,y/760),RadiusX=.56,RadiusY=.82};
        a.Background=bg;var rand=new Random(31);
        double w=Double.IsNaN(a.Width)?1280:a.Width,h=Double.IsNaN(a.Height)?760:a.Height;
        // Faint compass rings behind the light, then dust, then a soft edge.
        for(int k=0;k<3;k++)Ring(a,x,y,250+k*92,k==1?"#1CF6CE81":"#1664D8D6",k==1?1.4:1);
        for(int i=0;i<24;i++){double t=i*Math.PI/12;Line(a,x+342*Math.Cos(t),y+342*Math.Sin(t),x+(i%3==0?434:358)*Math.Cos(t),y+(i%3==0?434:358)*Math.Sin(t),"#1664D8D6",1);}
        for(int i=0;i<110;i++){double px=rand.Next(1280),py=rand.Next(760);int d=rand.Next(1,4);Box(a,px,py,d,d,i%3==0?"#4CFFD392":"#405AC6C5",null,3);}
        var edge=Box(a,0,0,w,h,"#00000000");edge.IsHitTestVisible=false;edge.Background=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Col("#7A030812"),0),new GradientStop(Col("#00030812"),.22),new GradientStop(Col("#00030812"),.78),new GradientStop(Col("#8A030812"),1)},90);
    }
    void Snapshot(string file){
        Scene.Refresh(stage);
        stage.Measure(new Size(1280,760));stage.Arrange(new Rect(0,0,1280,760));stage.UpdateLayout();
        var bmp=new RenderTargetBitmap(1280,760,96,96,PixelFormats.Pbgra32);bmp.Render(stage);
        if(file=="arena-figures"){
            // Sample the continuous gold rim across a vertical cut through the board.
            int[] slice=new int[600];
            bmp.CopyPixels(new Int32Rect(440,75,1,600),slice,4,0);
            if(slice.Count(pixel=>((pixel>>16)&255)>170&&((pixel>>8)&255)>100&&(pixel&255)<120)<3)
                throw new Exception("3D table was not rendered in the test session.");
        }
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));using(var f=File.Create("../lab/"+file+".png"))png.Save(f);
        if(file=="overlay"){
            var enc=new BmpBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(new FormatConvertedBitmap(bmp,PixelFormats.Bgr24,null,0)));using(var b=File.Create("Guide.bmp"))enc.Save(b);
        }
    }
    static void AbilityText(Panel c,string body,double x,double y,double size,double w,double h,bool note=false){
        var t=Text(c,"",x,y,size,note?Muted:White,w);
        var tokens=Regex.Split(body,@"(\b\d+ (?:Magic|Movement|Attack|Defense|Trap)(?: Crests?)?|\+?\d+ (?:damage|HP|ATK|DEF|hearts?)\b|\b(?:Flying|Tunneling|Anti-air|level [1-4](?:–[1-4])?)\b)");
        for(int i=0;i<tokens.Length;i++){
            if(tokens[i].Length==0)continue;
            var r=new Run(tokens[i]);
            if(i%2==1){
                r.FontWeight=FontWeights.SemiBold;
                r.Foreground=B(note?"#C5CDDB":tokens[i].Contains("Crest")?Gold:Teal);
            }
            t.Inlines.Add(r);
        }
        do {
            t.Measure(new Size(w,double.PositiveInfinity));
            if(t.DesiredSize.Height<=h||t.FontSize<=12)break;
            t.FontSize-=.5;
        }while(true);
        t.MaxHeight=h;t.ToolTip=body;t.TextTrimming=TextTrimming.CharacterEllipsis;
    }

    static void Sigil(Panel c,double x,double y,double r){
        var a=new Canvas{Width=r*2,Height=r*2,IsHitTestVisible=false};
        Put(c,a,x-r,y-r);
        Ring(a,r,r,r,"#5964D8D6",1.3);Ring(a,r,r,r*.94,"#60EFC978");Ring(a,r,r,r*.76,"#3864D8D6",2);
        for(int i=0;i<120;i++){
            double t=i*Math.PI/60,u=Math.Cos(t),v=Math.Sin(t),q=i%5==0?.945:.974;
            Line(a,r+u*r,r+v*r,r+u*r*q,r+v*r*q,i%5==0?"#95F6CF84":"#5264D8D6",i%5==0?2:1);
            if(i%10==0){
                Line(a,r+u*r*.94,r+v*r*.94,r+Math.Cos(t+Math.PI*2/3)*r*.94,r+Math.Sin(t+Math.PI*2/3)*r*.94,"#2865E3DE");
                Ring(a,r+u*r*.87,r+v*r*.87,4,"#85F6CF84");
            }
        }
        var spin=new RotateTransform(0,r,r);a.RenderTransform=spin;
        spin.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(0,360,TimeSpan.FromSeconds(110)){RepeatBehavior=RepeatBehavior.Forever});
    }
    static BitmapImage Load(string path){
        var b=new BitmapImage();b.BeginInit();b.UriSource=new Uri(Path.GetFullPath(path));b.CacheOption=BitmapCacheOption.OnLoad;b.EndInit();b.Freeze();return b;
    }
    static Image Pic(Panel a,string path,double x,double y,double w,double h){
        var im=new Image{Source=Load(path),Width=w,Height=h,Stretch=Stretch.Uniform};
        RenderOptions.SetBitmapScalingMode(im,BitmapScalingMode.HighQuality);return Put(a,im,x,y);
    }
    static GeometryModel3D Shape(MeshGeometry3D geom,Brush brush){
        var mat=new MaterialGroup();mat.Children.Add(new DiffuseMaterial(brush));mat.Children.Add(new SpecularMaterial(B("#283F6177"),24));
        return new GeometryModel3D(geom,mat){BackMaterial=mat};
    }
    static Model3DGroup Figure(Card card){return FigureArt(card.art);}
    static Model3DGroup FigureArt(string art){
        var group=new Model3DGroup();var m=new MeshGeometry3D();
        using(var rd=new BinaryReader(File.OpenRead(art+".mesh"))){
            int n=rd.ReadInt32(),k=rd.ReadInt32();
            for(int i=0;i<n;i++){
                m.Positions.Add(new Point3D(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle()));
                m.TextureCoordinates.Add(new Point(rd.ReadSingle(),rd.ReadSingle()));
            }
            for(int i=0;i<k;i++)m.TriangleIndices.Add(rd.ReadInt32());
        }
        Smooth(m);m.Freeze();
        group.Children.Add(Shape(m,new ImageBrush(Load(art+".skin.png")){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile}));
        return group;
    }
    static string[] crests={"summon","attack","defense","move","trap","magic"};
    static string[] colors={"#DE8342","#D84C55","#449BD3","#34B596","#A679E1","#E1B450"};
    static string[] icons={"✦","⚔","⬟","➤","✧","☼"};
}
