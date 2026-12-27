using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// How a beaten figure goes down. It staggers, gives way, and then its own model comes
// apart: every piece on screen is a piece of that figure, moved by a closed formula.
partial class Studio {
    // stone, metal, soul, light, ash, melt, petal or frost
    string MannerOf(int id){
        string how=RemainsOf(id);if(how!="light"||id<=0||id==999)return how;string e=MoveOf(id,false)[1];
        return e=="fire"?"ash":e=="water"?"melt":e=="plant"?"petal":e=="ice"?"frost":e=="dark"||e=="venom"?"soul":e=="plasma"?"metal":"light";
    }
    static double LeanOf(string how){return how=="stone"?7:how=="metal"?15:how=="soul"?-13:how=="ash"?20:how=="melt"?4:how=="petal"?30:how=="frost"?6:24;}
    sealed class Wreck {
        sealed class Part{public MeshGeometry3D mesh;public Point3D[] rest;public int[] bit;}
        readonly List<Part> parts=new List<Part>();readonly List<Point3D> mid=new List<Point3D>();
        double[] late,spin,far;Vector3D[] axis,fly;readonly string how;readonly Point3D foot;readonly double high;
        public readonly Model3DGroup root=new Model3DGroup();
        // Takes the figure exactly as it stands, already posed and placed.
        public Wreck(Model3DGroup body,string manner,Point3D floor,double height,double m,Random r,string tint){
            how=manner;foot=floor;high=Math.Max(.4,height);
            var piles=new Dictionary<Material,Pile>();Gather(body,Matrix3D.Identity,piles);
            double cell=height*(how=="stone"?.17:how=="metal"?.15:how=="frost"?.12:how=="light"?.095:how=="melt"?9:.085);
            var bits=new Dictionary<long,int>();var sum=new List<Vector3D>();var many=new List<int>();
            foreach(var q in piles){
                var pile=q.Value;var pts=new List<Point3D>();var uv=new List<System.Windows.Point>();var ids=new List<int>(pile.ids.Count);var bit=new List<int>();var normal=new List<Vector3D>();var map=new Dictionary<long,int>();
                for(int i=0;i+2<pile.ids.Count;i+=3){
                    var c=pile.p[pile.ids[i]];var d=pile.p[pile.ids[i+1]];var e=pile.p[pile.ids[i+2]];double x=(c.X+d.X+e.X)/3,y=(c.Y+d.Y+e.Y)/3,z=(c.Z+d.Z+e.Z)/3;
                    // A slight shear keeps the breaks from lining up with the axes.
                    long key=(long)Math.Floor((x+.35*y)/cell+400)<<40|(long)Math.Floor((y-.30*z+.2*x)/cell+400)<<20|(long)Math.Floor((z+.25*x)/cell+400);int b;
                    if(!bits.TryGetValue(key,out b)){bits[key]=b=sum.Count;sum.Add(new Vector3D());many.Add(0);}
                    sum[b]+=new Vector3D(x,y,z);many[b]++;
                    for(int j=0;j<3;j++){int v=pile.ids[i+j],k;long own=((long)v<<24)|(uint)b;if(!map.TryGetValue(own,out k)){map[own]=k=pts.Count;pts.Add(pile.p[v]);uv.Add(pile.uv[v]);normal.Add(pile.n[v]);bit.Add(b);}ids.Add(k);}
                }
                var mesh=new MeshGeometry3D{Positions=new Point3DCollection(pts),Normals=new Vector3DCollection(normal),TextureCoordinates=new PointCollection(uv),TriangleIndices=new Int32Collection(ids)};
                var skin=q.Key;var glaze=skin;
                if(!pile.hollow&&!anime&&(how=="light"||how=="soul"||how=="frost"||how=="ash")){var g=new MaterialGroup();var old=skin as MaterialGroup;if(old!=null)foreach(var layer in old.Children)g.Children.Add(layer);else g.Children.Add(skin);var t=Tone(tint)*(how=="ash"?.22:.30);g.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb((byte)(t.X*255),(byte)(t.Y*255),(byte)(t.Z*255)))));g.Freeze();glaze=g;}
                root.Children.Add(pile.hollow?new GeometryModel3D(mesh,null){BackMaterial=skin}:new GeometryModel3D(mesh,glaze){BackMaterial=glaze});
                parts.Add(new Part{mesh=mesh,rest=pts.ToArray(),bit=bit.ToArray()});
            }
            int n=sum.Count;late=new double[n];spin=new double[n];far=new double[n];axis=new Vector3D[n];fly=new Vector3D[n];
            for(int i=0;i<n;i++){
                var c=new Point3D()+sum[i]/many[i];mid.Add(c);double h=Sat((c.Y-foot.Y)/high);var v=Spread(r);axis[i]=v;far[i]=.7+.6*r.NextDouble();var away=c-new Point3D(foot.X,foot.Y+high*.45,foot.Z);if(away.Length>1e-6)away.Normalize();
                switch(how){
                case "stone":late[i]=.34*(1-h)*0+.30*h*r.NextDouble()+.05*r.NextDouble();fly[i]=new Vector3D(away.X*.55+v.X*.35,.35*r.NextDouble(),away.Z*.55+v.Z*.35);spin[i]=(120+260*r.NextDouble())*(v.X>0?1:-1);break;
                case "metal":late[i]=.03*r.NextDouble();fly[i]=away*(1.7+1.7*r.NextDouble())+new Vector3D(.5*m,1.7+1.4*r.NextDouble(),0)+v*.5;spin[i]=300+700*r.NextDouble();break;
                case "frost":late[i]=.22*(1-h)+.05*r.NextDouble();fly[i]=away*.8+new Vector3D(0,.5*r.NextDouble(),0)+v*.35;spin[i]=200+400*r.NextDouble();break;
                case "light":late[i]=.10*r.NextDouble()+.16*(1-h);fly[i]=away*(.75+.8*r.NextDouble())+v*.35+new Vector3D(.25*m,.35,0);spin[i]=140+320*r.NextDouble();break;
                case "ash":late[i]=.62*(1-h)+.12*r.NextDouble();fly[i]=new Vector3D(.55*m+v.X*.4,.75+.7*r.NextDouble(),v.Z*.45);spin[i]=90+260*r.NextDouble();break;
                case "petal":late[i]=.45*(1-h)+.12*r.NextDouble();fly[i]=new Vector3D(v.X*.8+.2*m,.25+.4*r.NextDouble(),v.Z*.8);spin[i]=160+300*r.NextDouble();break;
                default:late[i]=.55*h+.10*r.NextDouble();fly[i]=new Vector3D(-v.Z*.5,.9+.8*r.NextDouble(),v.X*.5);spin[i]=60+160*r.NextDouble();break;
                }
            }
        }
        public void Update(double age){
            int n=mid.Count;var mx=new Matrix3D[n];
            for(int i=0;i<n;i++){
                double a=Math.Max(0,age-late[i]);var c=mid[i];var p=c;double k=1,turn=spin[i]*a;var v=fly[i];
                switch(how){
                case "stone":case "metal":case "frost":{
                    double drop=how=="metal"?3.6:4.2,rest=foot.Y-foot.Y+.03+.05*far[i],land=(v.Y+Math.Sqrt(v.Y*v.Y+4*drop*Math.Max(0,c.Y-rest)))/(2*drop),b=Math.Min(a,land);
                    p=new Point3D(c.X+v.X*b,Math.Max(Math.Min(c.Y,rest),c.Y+v.Y*b-drop*b*b),c.Z+v.Z*b);if(a>land){double e=a-land;p.Y=rest+Math.Abs(Math.Sin(e*10))*.16*Math.Exp(-e*6);p.X+=v.X*.10*(1-Math.Exp(-e*5));p.Z+=v.Z*.10*(1-Math.Exp(-e*5));}
                    turn=spin[i]*b;k=1-Smooth((age-(how=="frost"?.85:1.05)-.18*far[i])/.38);break;}
                case "light":{double e=(1-Math.Exp(-a*2.4))/2.4;p=c+v*e*1.35+new Vector3D(0,.55*a*a,0);k=1-Smooth((a-.18)/(.55+.25*far[i]));break;}
                case "ash":{p=c+v*a+new Vector3D(.14*Math.Sin(a*7+far[i]*9),0,.12*Math.Cos(a*6+far[i]*7));k=1-Smooth(a/(.50+.15*far[i]));break;}
                case "petal":{double e=(1-Math.Exp(-a*3))/3;p=c+v*e*1.6+new Vector3D(.16*Math.Sin(a*5+far[i]*9)*Sat(a*3),-.42*a*a,.14*Math.Cos(a*4.3+far[i]*7)*Sat(a*3));if(p.Y<.03)p.Y=.03;k=1-Smooth((a-.35)/.5);break;}
                case "melt":break;
                default:{double w=a*3.2,R=1+.35*a;double x=c.X-foot.X,z=c.Z-foot.Z,cs=Math.Cos(w*.5),sn=Math.Sin(w*.5);p=new Point3D(foot.X+(x*cs-z*sn)*R*(1-.3*Sat(a)),c.Y+v.Y*a*1.1,foot.Z+(z*cs+x*sn)*R*(1-.3*Sat(a)));k=1-Smooth((a-.05)/(.50+.2*far[i]));break;}
                }
                var z0=new Matrix3D();if(a>0||k<1){z0.Translate(new Vector3D(-c.X,-c.Y,-c.Z));if(a>0)z0.Rotate(new Quaternion(axis[i],turn));z0.Scale(new Vector3D(k,k,k));z0.Translate((Vector3D)p);}mx[i]=z0;
            }
            double melt=Smooth(age/.95),gone=1-Smooth((age-1.0)/.35);
            foreach(var part in parts){
                var q=new Point3D[part.rest.Length];
                if(how=="melt")for(int i=0;i<q.Length;i++){var p=part.rest[i];double h=Sat((p.Y-foot.Y)/high),sink=Smooth(melt*1.9-.9*(1-h)),y=foot.Y*(1-melt)+(p.Y-foot.Y)*(1-sink)*(1-melt*.96)+.012,w=(1+1.15*melt*(1-.4*h)+.05*Math.Sin(p.Y*19+age*13)*(1-melt))*Math.Sqrt(gone);q[i]=new Point3D(foot.X+(p.X-foot.X)*w,y,foot.Z+(p.Z-foot.Z)*w);}
                else for(int i=0;i<q.Length;i++){var p=part.rest[i];var t=mx[part.bit[i]];q[i]=new Point3D(p.X*t.M11+p.Y*t.M21+p.Z*t.M31+t.OffsetX,p.X*t.M12+p.Y*t.M22+p.Z*t.M32+t.OffsetY,p.X*t.M13+p.Y*t.M23+p.Z*t.M33+t.OffsetZ);}
                var c=new Point3DCollection(q);c.Freeze();part.mesh.Positions=c;
            }
        }
    }
    const double giveWay=.52; // seconds between the last blow and the break
    // Adds the break-up of one figure. "last" is where it stands at the moment it gives way.
    // Returns that moment; the caller hides the figure from then on.
    double Undo(Shot s,Random r,int id,Actor actor,Transform3D last,Point3D foot,double t0,double m,string[] ink){
        string how=MannerOf(id);double t=t0+giveWay,height=actor.size;
        string[] tone=how=="soul"?new[]{"#9A4CFF","#FF9BE4"}:how=="ash"?new[]{"#FF6A22","#FFD089"}:how=="melt"?new[]{"#2F93E6","#D8F6FF"}:how=="frost"?new[]{"#6FCBFF","#FFFFFF"}:how=="petal"?new[]{"#7ED24E","#F6BFD6"}:how=="stone"?new[]{"#D9974B","#FFE2AE"}:how=="metal"?new[]{"#FF9A3C","#FFF2C0"}:new[]{ink[0],"#FFFFFF"};
        var fx=new Fx{s=s,r=r,a=tone[0],b=tone[1],m=m,W=t0,I=t,goal=foot+new Vector3D(0,height*.45,0),from=foot,foot=foot};
        // Break the exact pose it holds as it gives way.
        actor.pose(new Beat{clock=t*.9,fall=1});actor.Place(last);var wreck=new Wreck(actor.root,how,foot,height,m,r,tone[0]);actor.pose(new Beat());
        s.solid.Children.Add(wreck.root);var away=new ScaleTransform3D(0,0,0);bool shown=true;
        s.parts.Add(z=>{bool on=z>=t;if(on!=shown){wreck.root.Transform=on?Transform3D.Identity:away;shown=on;}if(on)wreck.Update(z-t);});
        // Light leaks out before the break.
        for(int i=0;i<26;i++){var v=Spread(r);v.Y=Math.Abs(v.Y)*.6;s.sparks.Add(new Mote{born=t0+.08+(giveWay-.1)*r.NextDouble(),life=.35,at=foot+new Vector3D(v.X*.22,height*(.15+.6*r.NextDouble()),v.Z*.22),speed=v*1.5,drag=1.4,from=.05,to=.01,stretch=4,sprite=i%3==0?2:1,tint=i%3==0?4:i%2});}
        if(how!="stone"&&how!="melt")fx.Hoop(fx.goal,t-.03,.42,how=="metal"?1.7:1.25);fx.Ring(new Point3D(foot.X,.05,foot.Z),t,.75,.25,how=="metal"?2.3:1.7,.12);
        if(how=="metal"){fx.Dome(fx.goal,t-.02,.45,1.15);fx.Sparks(fx.goal,t,.10,70,5);fx.Scorch(new Point3D(foot.X,0,foot.Z),t,1.3);for(int i=0;i<16;i++)s.smoke.Add(new Mote{born=t+.05+.3*r.NextDouble(),life=1.1,at=foot+new Vector3D((r.NextDouble()-.5)*.6,height*.7*r.NextDouble(),0),speed=new Vector3D(0,.9,0)+Spread(r)*.5,drag=1.3,from=.18,to=.62,tint=1,sprite=i%4});}
        else if(how=="stone"){for(int i=0;i<26;i++){double an=i*.2417*6.28;s.smoke.Add(new Mote{born=t+.35*r.NextDouble(),life=.9+.4*r.NextDouble(),at=foot+new Vector3D(.3*Math.Cos(an),.08+.25*r.NextDouble(),.3*Math.Sin(an)),speed=new Vector3D(1.2*Math.Cos(an),.35,1.2*Math.Sin(an)),drag=2.2,from=.16,to=.55,tint=0,sprite=i%4,spin=.15});}fx.Sparks(foot,t+.25,.3,14,1.8,1,.5);}
        else if(how=="melt"){for(int i=0;i<60;i++){double an=r.NextDouble()*6.283;s.sparks.Add(new Mote{born=t+.7*r.NextDouble(),life=.6,at=foot+new Vector3D(.2*Math.Cos(an),height*.5*r.NextDouble(),.2*Math.Sin(an)),speed=new Vector3D(1.1*Math.Cos(an),1.2+r.NextDouble(),1.1*Math.Sin(an)),drag=1,fall=3.4,from=.06,to=.02,sprite=0,tint=i%2});}for(int i=0;i<3;i++)fx.Ring(new Point3D(foot.X,.04,foot.Z),t+.25+.22*i,.9,.2,1.6,.07);}
        else{
            bool up=how!="petal"&&how!="frost";int n=how=="ash"?120:90;
            for(int i=0;i<n;i++){double h=r.NextDouble(),an=r.NextDouble()*6.283,q=.10+.26*r.NextDouble();double when=how=="soul"?.55*h:how=="ash"?.62*(1-h):how=="petal"?.45*(1-h):.15*(1-h);
                s.sparks.Add(new Mote{born=t+when+.10*r.NextDouble(),life=.55+.6*r.NextDouble(),at=foot+new Vector3D(q*Math.Cos(an),height*h*.85+.05,q*Math.Sin(an)),speed=new Vector3D(.6*Math.Cos(an+1.4)+(how=="ash"?.6*m:0),(up?1.0:.2)*(.5+r.NextDouble()),.6*Math.Sin(an+1.4)),drag=.8,fall=up?-.2:.5,from=(how=="ash"?.10:.065)+.05*r.NextDouble(),to=.01,sprite=i%4==0?2:0,tint=i%4==0&&how!="ash"?4:i%2,spin=.3});}
            if(how=="soul"){for(int i=0;i<16;i++)s.fog.Add(new Mote{born=t+.05*i,life=1,at=foot+new Vector3D((r.NextDouble()-.5)*.35,.15+.08*i,(r.NextDouble()-.5)*.3),speed=new Vector3D(0,1.1,0),drag=.8,from=.2,to=.5,tint=i%2,sprite=i%4,spin=.2});for(int k=0;k<3;k++){var wisp=fx.Strip(22);double o=k*2.09;s.parts.Add(z=>{double u=(z-t)/1.0;if(u<=0||u>=1){wisp.Hide();return;}wisp.Set(v=>{double e=Smooth(u*1.4)-.34*(1-v),an=o+e*7;return new Point3D(foot.X+.34*Math.Cos(an),Math.Max(.03,foot.Y+.1+2.3*e),foot.Z+.34*Math.Sin(an));},v=>.09*v*Math.Sin(3.1416*u),s.eye);});}}
            if(how=="frost")for(int i=0;i<12;i++)s.smoke.Add(new Mote{born=t+.2*r.NextDouble(),life=.9,at=foot+Spread(r)*.25,speed=Spread(r)*.7,drag=1.6,from=.18,to=.5,tint=0,sprite=i%4});
        }
        return t;
    }
}
