using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Props for the attack films: pictures of light with adjustable strength, and small
// solid shapes such as fists, blades, rocks and petals. All are drawn by code.
partial class Studio {
    // An additive picture or shape. Strength moves through six steps, so no brush changes while it plays.
    sealed class Gleam {
        const int Steps=6;
        static readonly Transform3D gone=Gone();
        static Transform3D Gone(){var q=new ScaleTransform3D(0,0,0);q.Freeze();return q;}
        static readonly Dictionary<string,Material[]> shades=new Dictionary<string,Material[]>();
        readonly GeometryModel3D[] step=new GeometryModel3D[Steps];int on=-1;
        public readonly Model3DGroup root=new Model3DGroup();
        // paint returns red, green and blue from 0 to 1 at (u, v).
        public Gleam(string key,int w,int h,MeshGeometry3D mesh,Func<double,double,Vector3D> paint){
            Material[] m;key+=anime;
            if(!shades.TryGetValue(key,out m)){
                var px=new Vector3D[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)px[y*w+x]=paint((x+.5)/w,(y+.5)/h);
                m=new Material[Steps];
                for(int k=0;k<Steps;k++){double q=(k+1)/(double)Steps;m[k]=new EmissiveMaterial(Pixels(w,h,(x,y)=>{var c=px[y*w+x]*q*255;if(anime){double hi=Math.Max(c.X,Math.Max(c.Y,c.Z));if(hi>1)c*=255*q*Step3(hi/(255*q))/hi;}return Argb(c.X,c.Y,c.Z);}));m[k].Freeze();}
                shades[key]=m;
            }
            for(int k=0;k<Steps;k++){step[k]=new GeometryModel3D(mesh,m[k]){BackMaterial=m[k],Transform=gone};root.Children.Add(step[k]);}
        }
        public void Set(double strength,Transform3D at){
            int k=strength<=.03?-1:Math.Min(Steps-1,(int)(strength*Steps));
            if(on>=0&&on!=k)step[on].Transform=gone;on=k;if(k>=0)step[k].Transform=at;
        }
    }
    static Vector3D Tone(string c){var q=Col(c);return new Vector3D(q.R/255.0,q.G/255.0,q.B/255.0);}
    static readonly Vector3D Pure=new Vector3D(1,1,1);
    static double Line01(double d,double w){return anime?d<w*.8?1:0:Math.Pow(Math.Max(0,1-d/w),1.5);}
    static MeshGeometry3D disc3,ball3;
    // A unit square facing +Z and a unit ball, both with texture coordinates.
    static MeshGeometry3D Disc3(){
        if(disc3==null){disc3=new MeshGeometry3D{Positions=new Point3DCollection{new Point3D(-1,1,0),new Point3D(-1,-1,0),new Point3D(1,-1,0),new Point3D(1,1,0)},
            TextureCoordinates=new PointCollection{new Point(.002,.002),new Point(.002,.998),new Point(.998,.998),new Point(.998,.002)},TriangleIndices=new Int32Collection{0,1,2,0,2,3}};disc3.Freeze();}
        return disc3;
    }
    static MeshGeometry3D Ball3(){
        if(ball3==null){
            const int R=18,C=36;var m=Lattice(R,C,(u,v)=>new Point3D(Math.Sin(Math.PI*u)*Math.Sin(2*Math.PI*v),Math.Cos(Math.PI*u),Math.Sin(Math.PI*u)*Math.Cos(2*Math.PI*v)));
            for(int i=0;i<=R;i++)for(int j=0;j<=C;j++)m.TextureCoordinates.Add(new Point(.002+.996*j/C,.002+.996*i/R));
            m.Freeze();ball3=m;
        }
        return ball3;
    }
    static double Ripple(double u,double v,int seed){
        return .5+.25*Math.Sin(6.2832*(2*u+v*1.4)+seed)+.15*Math.Sin(6.2832*(3*u-v*2.7)+seed*1.7)+.10*Math.Sin(6.2832*(5*u+v*4.1)+seed*2.3);
    }
    static Gleam Orb5(string tint,string core){
        var a=Tone(tint);var b=Tone(core);
        return new Gleam("orb"+tint+core+anime,64,64,Ball3(),(u,v)=>{double q=Ripple(u,v,3);if(anime)q=q>.62?1:q>.38?.55:.28;return a*(.35+.5*q)+b*Math.Pow(q,3)*.6;});
    }
    static Gleam Hoop5(string tint,string core){
        var a=Tone(tint);var b=Tone(core);
        return new Gleam("hoop"+tint+core+anime,128,128,Disc3(),(u,v)=>{
            double x=u*2-1,y=v*2-1,r=Math.Sqrt(x*x+y*y),d=Math.Abs(r-.84);if(r>=.995)return new Vector3D();
            return a*(Line01(d,.15)*.9+(r<.84?.28*Math.Pow(r/.84,5):0))+b*Line01(d,.05)*.8;
        });
    }
    // Magic circles. Each design is drawn from distances, so it stays sharp at any size.
    static Gleam Seal5(string design,string tint,string core){
        var a=Tone(tint);var b=Tone(core);
        return new Gleam("seal"+design+tint+core+anime,320,320,Disc3(),(u,v)=>{
            double x=u*2-1,y=1-v*2,r=Math.Sqrt(x*x+y*y),t=Math.Atan2(x,y),lit=0,hot=0;if(r>=.995)return new Vector3D();
            Func<double,double,double> ring=(R,w)=>Line01(Math.Abs(r-R),w);
            Func<double,double,double,double,double> seg=(ax,ay,bx,by)=>{double dx=bx-ax,dy=by-ay,q=Sat(((x-ax)*dx+(y-ay)*dy)/(dx*dx+dy*dy)),ex=x-ax-dx*q,ey=y-ay-dy*q;return Math.Sqrt(ex*ex+ey*ey);};
            Func<int,int,double,double,double> star=(n,skip,R,turn)=>{double best=9;for(int i=0;i<n;i++){double p=turn+i*6.28319/n,q=turn+(i+skip)*6.28319/n;best=Math.Min(best,seg(R*Math.Sin(p),R*Math.Cos(p),R*Math.Sin(q),R*Math.Cos(q)));}return best;};
            lit+=ring(.95,.022)+ring(.80,.016);hot+=ring(.95,.010);
            if(design=="sun"){
                double w=Math.Abs(((t/6.28319*16+16)%1)-.5)*2;if(r>.44&&r<.80){double edge=(1-w)-(r-.44)/.40;lit+=edge>0?.55:0;}
                lit+=ring(.42,.05);hot+=ring(.42,.022)+(r<.30?.7*(1-r/.30):0);
            }else if(design=="clock"){
                double k=(t/6.28319*12+24)%1,near=Math.Min(k,1-k)*6.28319/12*r;if(r>.60&&r<.78)hot+=Line01(near,.022);
                k=(t/6.28319*60+120)%1;near=Math.Min(k,1-k)*6.28319/60*r;if(r>.82&&r<.93)lit+=Line01(near,.010);
                lit+=ring(.20,.02)+ring(.54,.012);hot+=r<.05?1:0;
                double cog=.33+.05*Math.Sign(Math.Sin(t*12));lit+=Line01(Math.Abs(r-cog),.018);
            }else if(design=="seal"){
                double d=star(5,2,.80,0);lit+=Line01(d,.026);hot+=Line01(d,.011);lit+=ring(.30,.016);
                for(int i=0;i<5;i++){double p=i*1.25664,ex=x-.80*Math.Sin(p),ey=y-.80*Math.Cos(p),e=Math.Sqrt(ex*ex+ey*ey);lit+=Line01(Math.Abs(e-.09),.02);}
            }else if(design=="rose"){
                for(int k=0;k<4;k++){double R=.20+.16*k,w=R+.075*Math.Abs(Math.Sin(t*2.5+k*.63));lit+=Line01(Math.Abs(r-w),.022);}hot+=r<.09?.8:0;
                double thorn=((t/6.28319*24+24)%1);if(r>.80&&r<.80+.10*thorn)lit+=.6;
            }else if(design=="tech"){
                double k=(t/6.28319*8+8)%1;if(r>.60&&r<.74&&k>.12&&k<.70)lit+=.55;lit+=ring(.54,.014)+ring(.28,.03);
                k=(t/6.28319*4+4)%1;double near=Math.Min(k,1-k)*1.5708*r;if(r>.30)hot+=.8*Line01(near,.012);
            }else{ // mage: hexagram, inner star and runes
                double d=Math.Min(star(6,2,.80,0),9);lit+=Line01(d,.022);hot+=Line01(d,.009);lit+=ring(.46,.016)+Line01(star(6,2,.46,.5236),.014)+ring(.15,.02);
            }
            if(design!="clock"&&r>.82&&r<.93){ // rune band
                double k=(t/6.28319*36+36);int cell=(int)k;double f=k-cell,g=(r-.82)/.11;int bits=(cell*2654435+97)>>3;
                if(f>.18&&f<.82&&g>.12&&g<.88&&((bits>>((int)(f*3)+3*(int)(g*3)))&1)==1)lit+=.75;
            }
            return a*Math.Min(1.1,lit)+b*Math.Min(1,hot);
        });
    }
    static Gleam Eye5(string tint,string core){
        var a=Tone(tint);var b=Tone(core);
        return new Gleam("eye"+tint+core+anime,256,256,Disc3(),(u,v)=>{
            double x=u*2-1,y=1-v*2,lid=.52*Math.Pow(Math.Max(0,1-x*x),.75),r=Math.Sqrt(x*x+y*y),t=Math.Atan2(y,x);
            if(Math.Abs(y)>lid){double d=Math.Abs(y)-lid;double lash=.5+.5*Math.Cos(x*26);return a*(Math.Max(0,1-d*5)*.7*Math.Max(0,1-x*x)*(d<.14?.6+.4*lash:.4));}
            double rim=Line01(lid-Math.Abs(y),.05);
            if(r<.13)return b*.05+a*.10*(r/.13);
            if(r<.46){double fibre=.55+.45*Math.Sin(t*23+Math.Sin(t*7)*2),ring=Line01(Math.Abs(r-.44),.05);return a*(.45+.45*fibre*(r/.46))+b*(ring+.8*Math.Pow(1-(r-.13)/.33,3));}
            return a*(.20+.14*(1-r))+b*rim;
        });
    }
    // Cracks and heat left on the floor.
    static Gleam Scar5(string tint,string core){
        var a=Tone(tint);var b=Tone(core);var rnd=new Random(9);var dirs=Enumerable.Range(0,11).Select(i=>new[]{i*.5712+rnd.NextDouble()*.35,.55+.42*rnd.NextDouble(),rnd.NextDouble()*6}).ToArray();
        return new Gleam("scar"+tint+core+anime,256,256,Disc3(),(u,v)=>{
            double x=u*2-1,y=v*2-1,r=Math.Sqrt(x*x+y*y),t=Math.Atan2(y,x),lit=0,hot=0;if(r>.99)return new Vector3D();
            foreach(var d in dirs){double w=d[0]+.16*Math.Sin(r*11+d[2])+.07*Math.Sin(r*27+d[2]*2),off=Math.Abs(((t-w+9.4248)%6.28319)-3.14159)*r;if(r<d[1]){double k=1-r/d[1];lit+=Line01(off,.045*k+.012);hot+=Line01(off,.018*k+.004);}}
            return a*Math.Min(1,lit+.42*Math.Pow(Math.Max(0,1-r*1.5),2))+b*Math.Min(1,hot);
        });
    }
    static Gleam Funnel5(string tint,string core){
        var a=Tone(tint);var b=Tone(core);const int R=12,C=26;
        MeshGeometry3D m;if(!meshes.TryGetValue("funnel",out m)){
            m=Lattice(R,C,(u,v)=>{double q=.16+.84*Math.Pow(1-u,1.6);return new Point3D(q*Math.Sin(6.2832*v),1-u,q*Math.Cos(6.2832*v));});
            for(int i=0;i<=R;i++)for(int j=0;j<=C;j++)m.TextureCoordinates.Add(new Point(.002+.996*j/C,.002+.996*i/R));m.Freeze();meshes["funnel"]=m;
        }
        return new Gleam("funnel"+tint+core+anime,128,64,m,(u,v)=>{
            double k=(u*3+v*2.2)%1,w=Math.Pow(Math.Max(0,Math.Sin(k*3.1416)),6),edge=Math.Min(1,Math.Min(v,1-v)*6),q=Ripple(u,v,5);if(anime){w=w>.4?1:0;q=q>.55?.6:.2;}
            return (a*(.10+.24*q+.35*w)+b*.45*w*w)*edge;
        });
    }
    static readonly Dictionary<string,MeshGeometry3D> meshes=new Dictionary<string,MeshGeometry3D>();
    // Solid shapes. Colours glow a little so they read against a dark set.
    static GeometryModel3D Chunk(int n,string color,bool glow=false){
        MeshGeometry3D m;string key="rock"+n%5;
        if(!meshes.TryGetValue(key,out m)){
            var r=new Random(n%5*7+3);m=new MeshGeometry3D();const int R=5,C=7;var p=new Point3D[R+1,C];
            for(int i=0;i<=R;i++)for(int j=0;j<C;j++){double a=Math.PI*i/R,b=6.2832*j/C,q=i==0||i==R?.9:.72+.40*r.NextDouble();p[i,j]=new Point3D(q*Math.Sin(a)*Math.Sin(b),q*Math.Cos(a),q*Math.Sin(a)*Math.Cos(b));}
            for(int i=0;i<R;i++)for(int j=0;j<C;j++){int k=(j+1)%C;foreach(var q in new[]{p[i,j],p[i+1,j],p[i,k],p[i,k],p[i+1,j],p[i+1,k]}){m.TriangleIndices.Add(m.Positions.Count);m.Positions.Add(q);}}
            m.Freeze();meshes[key]=m;
        }
        return Enamel(m,color,glow);
    }
    static GeometryModel3D Splinter(string color){
        MeshGeometry3D m;
        if(!meshes.TryGetValue("splinter",out m)){
            m=new MeshGeometry3D();const int C=6;
            for(int j=0;j<C;j++){
                double a=6.2832*j/C,b=6.2832*(j+1)/C;Point3D top=new Point3D(0,1,0),foot=new Point3D(0,-1,0),p=new Point3D(.26*Math.Sin(a),.28,.20*Math.Cos(a)),q=new Point3D(.26*Math.Sin(b),.28,.20*Math.Cos(b));
                foreach(var v in new[]{top,p,q,foot,q,p}){m.TriangleIndices.Add(m.Positions.Count);m.Positions.Add(v);}
            }
            m.Freeze();meshes["splinter"]=m;
        }
        return Enamel(m,color,true);
    }
    // A curved leaf: narrow for feathers, round for petals.
    static GeometryModel3D Leaflet(string color,double wide,double bend){
        MeshGeometry3D m;string key="leaf"+wide+","+bend;
        if(!meshes.TryGetValue(key,out m)){
            m=Lattice(8,4,(u,v)=>{double k=(v-.5)*2,w=wide*Math.Pow(Math.Sin(Math.PI*Math.Min(1,.06+.92*u)),.7);return new Point3D(k*w,u*2-1,bend*Math.Sin(u*3.1416)-Math.Abs(k)*w*.35);});
            m=Smooth(m);m.Freeze();meshes[key]=m;
        }
        return Enamel(m,color,true);
    }
    static Model3DGroup Fist3(string skin,string trim){
        var g=new Model3DGroup();
        // Knuckles look along +Z.
        g.Children.Add(Orb3(0,0,-.12,.44,.40,.42,skin,true));
        for(int i=0;i<4;i++){double x=-.315+.21*i,h=.05*(i==1||i==2?1:0);g.Children.Add(Limb(new[]{new Point3D(x,.27+h,-.10),new Point3D(x,.31+h,.18),new Point3D(x,.16+h,.36),new Point3D(x,-.08,.37),new Point3D(x,-.20,.22)},.125,.112,skin,true));g.Children.Add(Orb3(x,.29+h,.20,.128,.115,.13,skin,true));}
        g.Children.Add(Limb(new[]{new Point3D(.42,.06,-.12),new Point3D(.44,-.10,.16),new Point3D(.24,-.18,.42),new Point3D(.02,-.16,.45)},.14,.10,skin,true));
        g.Children.Add(Limb(new[]{new Point3D(0,-.02,-.34),new Point3D(0,-.02,-.54)},.30,.27,skin,true));
        var cuff=Hoop(.29,.045,trim,0,90,0,true);((Transform3DGroup)cuff.Transform).Children.Add(new TranslateTransform3D(0,-.02,-.52));g.Children.Add(cuff);
        return Flatten(g);
    }
    static Model3DGroup Sword3(string blade,string trim){
        // Point along +Y, grip at the origin.
        var g=new Model3DGroup();Action<Model3D,double,double> flat=(q,x,z)=>{var h=Group(q);h.Transform=new ScaleTransform3D(x,1,z);g.Children.Add(h);};
        flat(Drum(.10,.84,.075,.060,blade,4,true),1,.28);flat(Drum(.84,1.02,.060,0,blade,4,true),1,.28);
        flat(Drum(.12,.80,.022,.016,"#FFFFFF",4,true),1,1.15);
        flat(Drum(.05,.105,.17,.13,trim,4,true),1.25,.45);g.Children.Add(Drum(-.18,.06,.026,.030,"#33405E",8));g.Children.Add(Orb3(0,-.20,0,.042,.042,.042,trim,true));
        return Flatten(g);
    }
    static Model3DGroup Rocket3(string body,string trim){
        var g=new Model3DGroup();g.Children.Add(Drum(-.8,.35,.20,.22,body,12));g.Children.Add(Drum(.35,1,.22,0,trim,12,true));g.Children.Add(Drum(-.92,-.8,.13,.20,"#2A3246",12));
        for(int i=0;i<4;i++){double a=i*1.5708;g.Children.Add(Turned(Drum(-.8,-.35,.10,.02,trim,4),.24*Math.Sin(a),0,.24*Math.Cos(a),0,0,a*57.3));}
        return Flatten(g);
    }
    static Model3DGroup Link3(string color){return Flatten(Hoop(1,.30,color,0,0,0));}
    static Model3DGroup Wave3(string deep,string crest){
        // A curling wall that travels along +X and spans Z: streaked water, a rolling lip and foam.
        // The outline is one closed curve, so the wall has a real body from every side.
        var g=new Model3DGroup();const int R=44,C=40;string mid=Shaded(deep,.80),pale=Col(crest).ToString();
        Func<double,double,Point3D> at=(u,v)=>{
            double z=v*2-1,h=(1-.42*z*z)*(1+.07*Math.Sin(v*13)+.04*Math.Sin(v*29)),x,y;
            if(u<.46){double q=u/.46;x=-1.15+1.25*Math.Pow(q,1.7);y=1.0*Math.Pow(q,1.35);}
            else if(u<.72){double q=(u-.46)/.26,an=1.75-q*3.5;x=.12+.30*Math.Cos(an)+.05;y=.72+.29*Math.Sin(an);}
            else{double q=(u-.72)/.28;x=.12-.12*Math.Sin(3.1416*Math.Min(1,q*1.05))+.42*q*q;y=.43*(1-q);}
            return new Point3D(x*(.80+.20*h)-.42*z*z+.05*Math.Sin(v*17),Math.Max(0,y*h),z*1.05);
        };
        var pts=new Point3D[R+1,C+1];for(int i=0;i<=R;i++)for(int j=0;j<=C;j++)pts[i,j]=at((double)i/R,(double)j/C);
        // Streaks of three blues run up the back and over the lip.
        var skins=new[]{new MeshGeometry3D(),new MeshGeometry3D(),new MeshGeometry3D(),new MeshGeometry3D()};
        for(int i=0;i<R;i++)for(int j=0;j<C;j++){
            double u=(i+.5)/R,v=(j+.5)/C,flow=Math.Sin(v*31+Math.Sin(u*9)*1.3)+.5*Math.Sin(v*57+u*7);int k=u>.44&&u<.70&&flow>-.75+(u<.50?.8:0)?3:flow>.55?1:flow<-.75?2:0;
            var m=skins[k];int b=m.Positions.Count;foreach(var q in new[]{pts[i,j],pts[i+1,j],pts[i+1,j+1],pts[i,j+1]})m.Positions.Add(q);foreach(int q in new[]{0,1,2,0,2,3})m.TriangleIndices.Add(b+q);
        }
        string[] ink={deep,"#"+pale.Substring(3),mid,"#F4FCFF"};
        for(int k=0;k<4;k++){if(skins[k].Positions.Count==0)continue;var m=Smooth(skins[k]);m.Freeze();g.Children.Add(Enamel(m,k==1?Shaded(deep,1.25):ink[k],k==3));}
        var r=new Random(4);for(int i=0;i<46;i++){double v=(i+.5)/46;var q=i%3==0?at(.62+.08*r.NextDouble(),v):at(i%3==1?.995:.02,v);double w=.045+.055*r.NextDouble();g.Children.Add(Orb3(q.X+.04*r.NextDouble(),q.Y+.02,q.Z,w,w*.8,w,"#F4FCFF",true));}
        return Flatten(g);
    }
    static Transform3D At(Point3D p,double sx,double sy,double sz,double yaw=0,double pitch=0,double roll=0){
        return new Transform3DGroup{Children={new ScaleTransform3D(sx,sy,sz),new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),roll)),new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),pitch)),Yaw(yaw),new TranslateTransform3D(p.X,p.Y,p.Z)}};
    }
    // Turns a shape that points along +Y (or +Z) to face a direction, with a spin about it.
    static Transform3D Toward(Point3D p,Vector3D d,double size,double spin=0,bool z=false){
        if(d.LengthSquared<1e-12)d=YAxis;d.Normalize();var from=z?new Vector3D(0,0,1):YAxis;var axis=Vector3D.CrossProduct(from,d);double a=Vector3D.AngleBetween(from,d);if(axis.LengthSquared<1e-9)axis=new Vector3D(1,0,0);
        return new Transform3DGroup{Children={new ScaleTransform3D(size,size,size),new RotateTransform3D(new AxisAngleRotation3D(from,spin)),new RotateTransform3D(new AxisAngleRotation3D(axis,a)),new TranslateTransform3D(p.X,p.Y,p.Z)}};
    }
}
