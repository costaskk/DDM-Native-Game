using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// The effect that belongs to each named attack. Everything is a function of film time:
// W is the release, I the moment of contact. Blows run along X from the attacker to the target.
partial class Studio {
    static readonly string[] rainbow={"#FF4B5C","#FF9A3C","#FFE14B","#5CE07A","#4BD6FF","#5A7BFF","#C06BFF"};
    // Effects that carry their own strike, so the plain one of the style is left out.
    static readonly HashSet<string> complete=new HashSet<string>("torrent triple fireball sigil column sunbeam stardust prism salvo tidal tornado miasma gaze psychic sonic rosefire thunder thunderforce guardian shardstorm shards bubbles petals leaves meteor firestorm fivefold clock".Split(' '));
    sealed class Fx {
        public Func<int,Point3D> socket;public Shot s;public Random r;public string a,b;public Point3D from,goal,foot;public double m,W,I,big=1,tall=1.5;public Vector3D charge;public bool grand,melee;
        double Off{get{return I+(grand?.62:.34);}}
        public Ribbon Strip(int n,string tint=null,string core=null){var q=new Ribbon(tint??a,core??b,n);s.light.Children.Add(q.model);return q;}
        Gleam Put(Gleam g){s.light.Children.Add(g.root);return g;}
        void Show(Gleam g,Func<double,double> strength,Func<double,Transform3D> at){Put(g);s.parts.Add(t=>{double q=strength(t);g.Set(q,q>.03?at(t):null);});}
        // A solid prop. at returns null while it is out of sight.
        void Solid(Model3D model,Func<double,Transform3D> at){
            model=Prop(model);var h=new Model3DGroup();s.solid.Children.Add(h);bool on=false;
            s.parts.Add(t=>{var q=at(t);if(q==null){if(on){h.Children.Clear();on=false;}return;}if(!on){h.Children.Add(model);on=true;}h.Transform=q;});
        }
        static double Hump(double q){return q<=0||q>=1?0:Math.Sin(3.14159*q);}
        static double Window(double t,double on,double off,double rise=.12,double fall=.18){return Smooth((t-on)/rise)*(1-Smooth((t-off)/fall));}
        Point3D Near(Point3D p,double k){var d=s.eye-p;d.Normalize();return p+d*k;}
        Transform3D Face(Point3D p,double size,double spin=0){return Toward(p,s.eye-p,size,spin,true);}
        Vector3D Fwd{get{return new Vector3D(m,0,0);}}
        public void Ring(Point3D at,double t0,double life,double from0,double to,double wide,string tint=null,double tilt=0){
            var q=Strip(44,tint);
            s.parts.Add(t=>{double u=(t-t0)/life;if(u<=0||u>=1){q.Hide();return;}double R=from0+(to-from0)*Math.Pow(u,.55),c=Math.Cos(tilt),z=Math.Sin(tilt);
                q.Set(v=>{double k=v*6.2832,x=R*Math.Cos(k),y=R*Math.Sin(k);return new Point3D(at.X+x*c,at.Y+x*z,at.Z+y);},v=>wide*(1-u),s.eye);});
        }
        public void Dome(Point3D at,double t0,double life,double size,string tint=null){
            Show(Orb5(tint??a,tint??a),t=>{double u=(t-t0)/life;return u<=0||u>=1?0:(size>1.3?.40:.50)*Math.Pow(1-u,.7);},t=>{double u=(t-t0)/life,k=size*(.25+.75*Math.Pow(u,.4));return At(at,k,k,k,t*140);});
        }
        public void Hoop(Point3D at,double t0,double life,double size,string tint=null){
            Show(Hoop5(tint??a,b),t=>{double u=(t-t0)/life;return u<=0||u>=1?0:1-u;},t=>Face(at,size*(.15+.85*Math.Pow((t-t0)/life,.5))));
        }
        public void Scorch(Point3D at,double t0,double size,string tint=null){
            Show(Scar5(tint??a,b),t=>t<t0?0:Math.Exp(-(t-t0)*1.1),t=>{double k=size*Smooth((t-t0)/.10+.15);return At(new Point3D(at.X,.014,at.Z),k,k,1,40,-90);});
        }
        public void Sparks(Point3D at,double t0,double span,int n,double speed,int sprite=1,double up=.25,double size=.05){
            for(int i=0;i<n;i++){var v=Spread(r);v.Y=v.Y*.8+up;s.sparks.Add(new Mote{born=t0+span*r.NextDouble(),life=.35+.5*r.NextDouble(),at=at+v*.1,speed=v*speed*(.5+r.NextDouble()),drag=2.6,fall=sprite==1?1.5:.1,from=size*(.8+.7*r.NextDouble()),to=.01,stretch=3.4,sprite=sprite,tint=i%5==0?4:i%2,spin=.4});}
        }
        public void Fog(Point3D at,double t0,double span,int n,double speed,double size,int tint=0){
            for(int i=0;i<n;i++){var v=Spread(r);v.Y=Math.Abs(v.Y)*.7;s.fog.Add(new Mote{born=t0+span*r.NextDouble(),life=.8+.6*r.NextDouble(),at=at+v*.2,speed=v*speed+new Vector3D(0,.25,0),drag=1.6,from=size*.4,to=size*(1+.5*r.NextDouble()),tint=tint,sprite=i%4,spin=.15});}
        }
        public void Blast(Point3D at,double t0,double size){
            Dome(at,t0,.55,.95*size);Hoop(at,t0,.45,1.7*size);Ring(new Point3D(at.X,.05,at.Z),t0,.7,.2,2.5*size,.17);Scorch(at,t0,1.25*size);Sparks(at,t0,.06,(int)(46*size),4.6*size);
        }
        public void Beam(Point3D p,Point3D q,double t0,double hit,double t1,double w,string tint=null,string core=null,int coils=2,int head=-1){
            if(head>=0&&socket!=null)s.parts.Add(t=>p=socket(head));
            tint=tint??a;core=core??b;var halo=Strip(22,Shaded(tint,.55),Shaded(tint,.35));var body=Strip(22,tint,core);var hot=Strip(22,core,"#FFFFFF");
            Func<double,double> reach=t=>Sat((t-t0)/(hit-t0)),life=t=>1-Smooth((t-t1+.18)/.18);
            s.parts.Add(t=>{
                double k=reach(t),f=life(t);if(k<=0||f<=.01){halo.Hide();body.Hide();hot.Hide();return;}
                var tip=Mix(p,q,k);double g=w*(1+.10*Math.Sin(t*63))*f;Func<double,double> mouth=u=>.45+.55*Math.Min(1,u*5);
                halo.Set(u=>Mix(p,tip,u),u=>g*2.5*mouth(u),s.eye);body.Set(u=>Near(Mix(p,tip,u),.05),u=>g*mouth(u)*(1.15+.13*Math.Sin(u*26-t*58)),s.eye);hot.Set(u=>Near(Mix(p,tip,u),.10),u=>g*.38*mouth(u),s.eye);
            });
            var axis=q-p;axis.Normalize();var side=Vector3D.CrossProduct(axis,YAxis);side.Normalize();var up=Vector3D.CrossProduct(side,axis);
            for(int c=0;c<coils;c++){
                var coil=Strip(46,core,"#FFFFFF");double turn=c*6.2832/coils;
                s.parts.Add(t=>{double k=reach(t),f=life(t);if(k<=0||f<=.01){coil.Hide();return;}var tip=Mix(p,q,k);
                    coil.Set(u=>{double an=turn+u*13-t*26,R=w*(1.15+.35*Math.Sin(u*3.14));return Mix(p,tip,u)+side*(R*Math.Cos(an))+up*(R*Math.Sin(an));},u=>.024*f,s.eye);});
            }
            Show(Hoop5(tint,core),t=>Window(t,t0-.03,t1-.12,.05)*.9,t=>Toward(p+axis*.10,axis,w*(2.6+.4*Math.Sin(t*50)),t*200,true));
            for(double t=t0;t<t1-.1;t+=.075)Show(Hoop5(tint,core),PulseAt(t,.26),Along(p,q,axis,t,.26,w*2.3));
            for(int i=0;i<(int)(90*(t1-t0+.3));i++){double e=t0+(t1-t0)*r.NextDouble(),u=r.NextDouble();var v=Spread(r);s.sparks.Add(new Mote{born=Math.Max(e,t0+u*(hit-t0)),life=.34,at=Mix(p,q,u)+v*w*.7,speed=v*1.2+axis*5,drag=2,from=.05,to=.01,sprite=i%4==0?2:1,stretch=4,tint=i%3==0?4:i%2});}
            Sparks(q,hit,t1-hit-.1,(int)(120*(t1-hit)),4.2);
        }
        static Func<double,double> PulseAt(double t0,double life){return t=>{double u=(t-t0)/life;return u<=0||u>=1?0:.75*(1-u*.6);};}
        static Func<double,Transform3D> Along(Point3D p,Point3D q,Vector3D axis,double t0,double life,double size){return t=>Toward(Mix(p,q,(t-t0)/life),axis,size*(.7+.5*(t-t0)/life),0,true);}
        // Forked lightning that redraws itself about 26 times a second.
        public void Bolt(Point3D p,Point3D q,double t0,double life,double w,double jag=.30,string tint=null,int forks=1){
            for(int k=0;k<=forks;k++){
                var line=Strip(17,tint,k==0?"#FFFFFF":b);int n=k;var kick=new double[9,17,2];for(int i=0;i<9;i++)for(int j=0;j<17;j++){kick[i,j,0]=r.NextDouble()-.5;kick[i,j,1]=r.NextDouble()-.5;}
                var tip=q+Spread(r)*.55;if(tip.Y<.05)tip.Y=.05;double start=.35+.3*r.NextDouble();
                var axis=q-p;axis.Normalize();var side=Vector3D.CrossProduct(axis,new Vector3D(0,0,1));if(side.LengthSquared<.01)side=new Vector3D(1,0,0);side.Normalize();var deep=Vector3D.CrossProduct(axis,side);
                s.parts.Add(t=>{
                    double e=(t-t0)/life;if(e<0||e>=1||((int)((t-t0)*40)%5==3)){line.Hide();return;}
                    int f=(int)((t-t0)*26)%9;Func<double,Point3D> main=u=>{int j=(int)Math.Round(u*16);double z=jag*Hump(u*.96+.02)*1.4;return Mix(p,q,u)+side*(kick[f,j,0]*z)+deep*(kick[f,j,1]*z);};
                    if(n==0)line.Set(main,u=>w*(.45+.55*(1-e))*(1.15-.5*u),s.eye);
                    else line.Set(u=>{var z=main(start);int j=(int)Math.Round(u*16);return Mix(z,tip,u)+side*(kick[(f+n)%9,j,0]*jag*.6*Hump(u))+deep*(kick[(f+n)%9,j,1]*jag*.6*Hump(u));},u=>w*.45*(1-u)*(1-e),s.eye);
                });
            }
        }
        // A tilted sword arc with a bright leading edge.
        public void Arc(double t0,double life,double tilt,double size,double wide,bool back,string tint=null,string core=null){
            foreach(int layer in new[]{0,1}){
                var q=Strip(30,tint,layer==0?core:"#FFFFFF");int n=layer;
                s.parts.Add(t=>{
                    double u=(t-t0)/life;if(u<=0||u>=1){q.Hide();return;}double head=Smooth(u*3.2),tail=Smooth((u-.30)/.70)*.92,c=Math.Cos(tilt),z=Math.Sin(tilt);
                    q.Set(v=>{double k=(back?-1:1)*(1.75-3.5*(tail+(head-tail)*v)),x=size*(.98-.05*n)*Math.Cos(k)-size*.55,y=size*Math.Sin(k);return new Point3D(goal.X+(x*c-y*z*.5)*m,goal.Y+x*z*.5+y*c,goal.Z+.30+.42*Math.Cos(k)+.04*n);},v=>wide*(n==0?1:.34)*Math.Pow(Math.Sin(3.1416*Math.Pow(v,.75)),.8)*(1-tail*.9),s.eye);
                });
            }
        }
        void Seal(string design,Func<double,double> strength,Func<double,Transform3D> at,string tint=null,string core=null){Show(Seal5(design,tint??a,core??b),strength,at);}
        static readonly string[] stoneInk={"#8B7A62","#6F6252","#A8977C"};
        // Energy gathers at the source during the wind-up; more of it before a great attack.
        public void Gather(){
            var p=from+charge+new Vector3D((grand?.20:.06)*m,0,0);double t0=grand?1.0:.16,span=W-.42-t0;
            var ready=from+new Vector3D((grand?.10:.04)*m,0,0);Func<double,Point3D> held=t=>socket==null?Mix(p,ready,Smooth((t-W+.09)/.12)):socket(0)+new Vector3D(.085*m,0,0);
            if(!melee){
                for(int i=0;i<(grand?110:34);i++){var v=Spread(r);double life=.30+.14*r.NextDouble(),d=(grand?1.2:.75)*(.7+.5*r.NextDouble());
                    s.sparks.Add(new Mote{born=t0+span*Math.Sqrt(r.NextDouble()),life=life,at=p+v*d,speed=v*(-d*.96/life),drag=0,from=.045,to=.02,stretch=3,sprite=i%3==0?0:1,tint=i%2});}
                Show(Orb5(a,b),t=>Window(t,t0,W,.4,.10),t=>{double k=(socket!=null?.14:grand?.26:.13)*big*Math.Pow(Sat((t-t0)/(W-t0)),.7)*(1+.10*Math.Sin(t*40));return At(held(t),k,k,k,t*300);});
                Show(Hoop5(a,b),t=>Window(t,t0,W,.4,.08)*.8,t=>{double k=(socket!=null?.245:grand?.52:.27)*(1.15+.2*Math.Sin(t*31));return Face(held(t),k,t*90);});
                s.sparks.Add(new Mote{born=W-.03,life=.24,at=from,from=grand?1.1:.62,to=.12,sprite=2,tint=4,spin=.1});
            }
            // Light climbs from the floor around the attacker.
            var stand=new Point3D(-1.8*m,.05,0);int streaks=grand?70:16;
            for(int i=0;i<streaks;i++){double k=r.NextDouble()*6.283,R=.45+.4*r.NextDouble();s.sparks.Add(new Mote{born=(grand?.7:.15)+(W-(grand?.9:.35))*r.NextDouble(),life=.45,at=stand+new Vector3D(R*Math.Cos(k),0,R*Math.Sin(k)),speed=new Vector3D(0,1.6+1.8*r.NextDouble(),0),drag=.4,from=.035,to=.01,stretch=6,sprite=1,tint=i%2});}
            for(int i=0;i<(grand?5:1);i++)Ring(stand,(grand?.8:.2)+.26*i,.55,1.5,.35,.09);
            if(grand){Scorch(stand,1.0,1.1);for(int i=0;i<9;i++){double k=i*.698,R=.75+.3*r.NextDouble();Lift(stand+new Vector3D(R*Math.Cos(k),0,R*Math.Sin(k)),1.0+.07*i,W+.15,.045+.05*r.NextDouble());}}
        }
        // A stone that floats up during the charge and drops at the release.
        void Lift(Point3D p,double t0,double t1,double size){
            double rise=.35+.7*r.NextDouble(),spin=90+160*r.NextDouble();var rock=Chunk(r.Next(5),stoneInk[r.Next(3)]);
            Solid(rock,t=>{if(t<t0||t>t1+.5)return null;double y=rise*Smooth((t-t0)/(t1-t0))-(t>t1?6*(t-t1)*(t-t1):0);if(y<-.05)return null;return At(p+new Vector3D(0,y,0),size,size,size,t*spin,t*spin*.7);});
        }
        Point3D Arcs(Point3D p,Point3D q,double u,double h){return Mix(p,q,u)+new Vector3D(0,h*Math.Sin(3.1416*Sat(u)),0);}
        // Three independent entrances. Time zero is the unfolding die.
        public void Calling(int id,double birth,double hit){
            var eye=new Point3D(0,1.08,-.57);var floor=new Point3D(0,.045,0);
            if(id==72){
                for(int j=0;j<20;j++){
                    double a0=j*2.4;
                    var p=new Point3D(Math.Cos(a0)*1.21,.04,Math.Sin(a0)*1.18);
                    Flame(p,birth-.33+.05*j,1.42+.47*Math.Sin(j),a0);
                    Fog(p,birth-.9+.057*j,.71,3,.54,.39);
                }
                for(int j=0;j<6;j++){
                    double x=(j%2==0?1:-1)*1.47;
                    Bolt(new Point3D(x*1.95,2.77,-.7),new Point3D(x,.16,-.21),hit-.18+.126*j,.32,.053,.37,"#FF2121",2);
                }
                Ring(floor,hit,.82,.39,3.8,.141);Sparks(floor,hit,.53,44,2.85);
            }else if(id==32){
                for(int i=0;i<3;i++){
                    int k=i;double scale=1.31-.23*i;
                    Seal("mage",t=>Window(t,.49+.18*k,hit+.49,.5,.75)*.68,
                        t=>At(k==2?floor:eye,scale,scale,scale,0,k==2?-90:0,t*(k==0?31:-43)),k==1?"#46FADF":"#9440FF");
                }
                for(int i=0;i<7;i++){
                    var star=Strip(27,i%2==0?"#23DBAD":"#B922FF","#E0FFEE");double off=6.283*i/7;
                    s.parts.Add(t=>{
                        double p=Window(t,.72,hit+.19,.55,.44);if(p<.001){star.Hide();return;}
                        star.Set(v=>new Point3D((1-v*.64)*Math.Cos(off+v*3+3*t),.06+v*2.1,(1-v*.64)*Math.Sin(off+v*3+3*t)),v=>.036*p*Math.Sin(3.14*v),s.eye);
                    });
                }
                Sparks(eye,hit,.38,40,2.41,2);
            }else if(id==175){
                for(int i=0;i<11;i++){
                    double off=i*.571;
                    var vortex=Strip(39,"#6911A5","#F68BC7");
                    s.parts.Add(t=>{
                        double strength=Window(t,.47,hit+.21,.33,.32);if(strength<.001){vortex.Hide();return;}
                        vortex.Set(v=>{double th=off+5*v-3.1*t,rad=.08+2.06*v*v;
                            return new Point3D(rad*Math.Cos(th),1.08+rad*.67*Math.Sin(th),-.38-.69*v);},
                            v=>.119*strength*Math.Sin(v*3.14),s.eye);
                    });
                }
                Show(Orb5("#BE38B7","#49073C"),t=>Window(t,.62,birth,.38,.26),t=>At(eye,.62,.26+.24*Math.Cos(4*t),.39,t*33));
                Hoop(eye,birth,.72,1.37,"#BFF615");
            }else{
                bool ghost=id==208;
                Seal("seal",t=>Window(t,.51,hit+.74,.79,.43),t=>At(eye,1.41,1.41,1.41,0,0,t*(ghost?-19:17)));
                for(int i=0;i<5;i++){
                    double angle=1.571+i*1.25664;var p=new Point3D(Math.Cos(angle)*1.17,1.11+.87*Math.Sin(angle),-.33);
                    double t0=.55+.23*i;
                    Seal("seal",t=>Window(t,t0,birth,.24,.25),t=>At(p,.34,.34,.34,0,0,-t*41));
                    Bolt(p,eye,birth-.31+.027*i,.41,.068,.20,a,1);
                    Sparks(p,birth,.2,9,2,2);
                    if(ghost)Fog(p,birth-.48,1.53,7,.48,.51);
                }
                Ring(floor,hit,.67,.2,3.31,.122);
                if(ghost)for(int j=0;j<12;j++){
                    double an=j*.5236;
                    Lift(new Point3D(Math.Cos(an)*.96,.06,Math.Sin(an)*.96),.76+.05*j,hit,.082);
                }
            }
        }
        public void SkyGate(double rise,double cry){
            // Chase lightning across the span as the wings open, then ground it.
            foreach(int sign in new[]{-1,1}){
                int side=sign;
                for(int n=0;n<6;n++){
                    double when=rise+.07+n*.291+.042*side;
                    double radius=1.14+.26*Math.Sin(n*3);
                    var shoulder=new Point3D(.48*side,1.49+.15*Math.Cos(n),-.46);
                    var wingtip=new Point3D(side*radius,2.13+.34*Math.Cos(n*2),-.38);
                    Bolt(shoulder,wingtip,when,.235,.051,.23,"#FFE071",2);
                    Bolt(wingtip,new Point3D(side*(2.06+.22*Math.Cos(n)),n%2==0?3.96:.07,-.52),when+.043,.271,.068,.36,"#FFDA53",2);
                    Sparks(wingtip,when+.041,.08,4,1.43,2);
                }
            }
            var arc=new Point3D(0,1.35,-.67);
            for(int i=0;i<10;i++){
                double angle=i*.628,span=1.1+.65*r.NextDouble(),when=.82+i*.246;
                var cloud=new Point3D(1.63*Math.Cos(angle),2.02+.42*r.NextDouble(),-.72+.38*Math.Sin(angle));
                Fog(cloud,.52+i*.075,1.45,7,.52,.73);
                var contact=new Point3D(span*Math.Cos(angle),.05,span*Math.Sin(angle));
                Bolt(cloud+YAxis*1.72,contact,when,.24,.062,.61,i%2==0?"#FFBCE5":"#FF3C4F",2);
                Ring(contact,when,.62,.04,.57,.047);Sparks(contact,when,.12,7,2.1);
            }
            for(int i=0;i<3;i++){
                double off=i*2.0944;var coil=Strip(68,"#DD112D","#FFDFBC");
                s.parts.Add(t=>{
                    double power=Window(t,.83,rise+.47,.56,.51);
                    if(power<.01){coil.Hide();return;}
                    double u=Sat((t-.8)/(rise-.8));
                    coil.Set(v=>{
                        double angle=off+t*3.2-v*6.28,rad=(1.45-.85*u)*(.20+.8*v);
                        return new Point3D(rad*Math.Cos(angle),.16+v*(2.5-.81*u),rad*Math.Sin(angle));
                    },v=>.082*power*Math.Sin(v*3.14159),s.eye);
                });
            }
            for(int i=-1;i<=1;i+=2){
                Bolt(new Point3D(2.4*i,4,-.78),arc,rise-.27,.43,.128,.74,"#FF5050",3);
                var wing=new Point3D(i*1.05,1.62,-.35);
                Bolt(wing,new Point3D(2.8*i,.08,-.41),cry,.39,.095,.43,"#FFA4B7",3);
                Bolt(wing,new Point3D(2.1*i,3.8,-1),cry+.18,.36,.069,.48,"#FFF9D1",2);
            }
            Hoop(arc,rise-.22,.76,1.62);
            Ring(new Point3D(0,.1,0),cry,.83,.3,3.15,.137);
        }
        public void StoneGate(double rise,double cry){
            // The two converging arcs hit the same places as the fist impacts.
            foreach(int side in new[]{-1,1}){
                var fist=new Point3D(side*.81,.095,.19);
                for(int j=0;j<4;j++){
                    var source=new Point3D(side*(2.37-.27*j),3.12+.41*j,-1.36+.44*j);
                    Bolt(source,fist,cry-.19+.052*j,.38,.053,.29,"#77BBFF",2);
                }
                Ring(fist,cry,.64,.12,1.46,.094,"#BCF7FF");
                Dome(fist,cry,.36,.78,"#418BFF");
            }
            // Impact fissures extend along the floor in short, branching sections.
            for(int j=0;j<13;j++){
                double angle=j*2.39996;var prev=new Point3D(.14*Math.Cos(angle),.019,.14*Math.Sin(angle));
                for(int k=1;k<=5;k++){
                    double a0=angle+.13*Math.Sin(4.7*k+j);
                    var to=new Point3D((.14+.476*k)*Math.Cos(a0),.026,(.14+.47*k)*Math.Sin(a0));
                    var start=prev;var ray=Strip(4,"#0085FF","#BEFFFF");
                    double time=cry-.03+k*.044;double width=.081-.01*k;
                    s.parts.Add(t=>{
                        double light=Window(t,time,time+1.02,.051,.66);
                        if(light<.01){ray.Hide();return;}
                        ray.Set(u=>Mix(start,to,u*Smooth((t-time)/.065)),u=>width*light,s.eye);
                    });
                    if(k==3)Bolt(to,to+new Vector3D(.42*Math.Cos(angle+.92),.045,.39*Math.Sin(angle+.92)),time,.36,.025,.08,"#5CE6FF",1);
                    prev=to;
                }
            }
            for(int i=0;i<2;i++){
                double side=i==0?-1:1;
                var point=new Point3D(side*.81,.066,.19);
                Fog(point,cry,.3,9,1.91,.54);
                Sparks(point,cry,.11,17,3.8,2);
                Bolt(point+YAxis*2.57,point,cry-.135,.38,.085,.31,"#39CFFF",2);
            }
            var origin=new Point3D(0,.035,0);
            for(int i=0;i<8;i++){
                double x=(i%2==0?-1:1)*(.72+.38*(i/2)),z=-1.52+.42*(i/2);
                var foot=new Point3D(x,.02,z);double at=.68+.144*i,top=2.28-.24*(i/2);
                var stone=Group(Metal(0,top,.26,.179,"#243968",4),Metal(top,top+.39,.192,.002,"#85BEFF",4));
                for(int j=0;j<4;j++)stone.Children.Add(Metal(.20+j*.36,.236+j*.36,.265-.012*j,.265-.012*j,"#C5A059",4));
                Solid(stone,t=>{
                    double h=Smooth((t-at)/.48)*(1-Smooth((t-cry-.23)/.77));if(h<.005)return null;
                    return At(foot,1,h,1,0,0,-x*Pulse(t-cry,3)*5);
                });
                Lift(foot,at,rise+.14,.168);Fog(foot,at,.34,4,1,.46);
                Bolt(foot+YAxis*(top+.39),new Point3D(0,1,-.72),rise-.8+.078*i,.35,.048,.29,"#92E0FF",1);
            }
            for(int i=0;i<22;i++){
                double a=i*2.4,rad=.53+r.NextDouble();
                var f=new Point3D(rad*Math.Sin(a),.04,rad*Math.Cos(a));
                Lift(f,1.6+i*.036,rise+.14,.068+.091*r.NextDouble());
                var chip=Chunk(i%5,i%2==0?"#556898":"#857A70");
                double spin=200*r.NextDouble(),speed=1.2+1.6*r.NextDouble();
                Solid(chip,t=>{double u=t-cry;if(u<=0||u>=1)return null;
                    var p=f+new Vector3D(u*1.7*Math.Sin(a),u*(speed-3.8*u),u*1.72*Math.Cos(a));
                    return p.Y<0?null:At(p,.089,.142,.118,spin*u,257*u);});
            }
            for(int i=0;i<3;i++){double at=cry+i*.12;Ring(origin,at,1.03,.22,3.7,.172,"#61BAFF");}
            Scorch(origin,rise,2.1);Scorch(origin,cry,2.65);
            Fog(origin,cry,.10,24,3.45,.42);Sparks(origin,cry,.09,52,4.41,1);
        }
        public void SunGate(double rise,double cry){
            // Solar prominences shed from the sphere then trail the opening wings.
            for(int j=0;j<12;j++){
                double a=j*Math.PI/6,at=rise-.34+.026*j;
                var plume=Strip(20,"#FF4C0B","#FFF59B");
                s.parts.Add(t=>{
                    double age=Sat((t-at)/1.85),p=Window(t,at,at+1.85,.29,.57);
                    if(p<.005){plume.Hide();return;}
                    plume.Set(v=>{
                        double r=.52+age*(1.12+.65*v),angle=a+1.76*age-.95*v;
                        return new Point3D(r*Math.Cos(angle),1.2+.67*r*Math.Sin(angle)+age*.28,-.43-.45*v);
                    },v=>.068*p*Math.Sin(Math.PI*v),s.eye);
                });
            }
            for(int j=0;j<3;j++){
                double at=cry+.109*j;
                Hoop(new Point3D(0,1.23,-.51),at,.99,1.73+.18*j);
            }
            // Two ranks of flame streamers follow a phoenix silhouette behind Ra.
            for(int j=0;j<26;j++){
                double side=j<13?-1:1,u=(j%13)/12.0,phase=.71*j;
                var feather=Strip(27,j%2==0?"#AE1401":"#DD2901","#FF6506");
                double t0=rise-.55+u*.44;
                s.parts.Add(t=>{
                    double power=Window(t,t0,cry+.59+.21*u,.53,.74);
                    if(power<.005){feather.Hide();return;}
                    double unfurl=Smooth((t-t0)/.82),beat=.23*Math.Sin((t-rise)*3.1)+.26*Pulse(t-cry,2.7);
                    var a0=new Point3D(side*(.21+.53*u),.86+.62*u,-.37);
                    var tip=new Point3D(side*(1.17+.77*u)*unfurl,.55+1.82*u+beat,-.56-.24*u);
                    feather.Set(v=>Mix(a0,tip,v)+new Vector3D(.051*v*Math.Sin(12*v-9*t+phase),.276*Math.Sin(Math.PI*v)+.075*v*Math.Sin(8*t+phase),-.17*Math.Sin(3.14*v)),v=>power*(.093+.021*Math.Sin(14*t+phase))*Math.Sin(Math.PI*Math.Pow(v,.77)),s.eye);
                });
                if(j%2==0)Flame(new Point3D(side*(.54+.75*u),.35+u*.87,-.39),cry-.22+.12*u,1.21,.61*j);
            }
            var heart=new Point3D(0,1.16,-.89);
            Seal("sun",t=>Window(t,.46,cry+1.21,.93,.6)*.89,t=>At(heart,1.44,1.44,1.44,0,0,t*16));
            Show(Orb5("#FF7616","#FFF293"),t=>Window(t,.91,rise,.8,.25)*.46,t=>At(heart,.97,.97,.97,0,0,t*26));
            for(int i=0;i<16;i++){
                double angle=i*.392699;
                var ray=Strip(18,"#F59A22","#FFFAC5");
                s.parts.Add(t=>{
                    double p=Window(t,1.27,rise+.10,.84,.62);if(p<.005){ray.Hide();return;}
                    double k=angle+.28*t,len=1.25+.35*Math.Sin(t*3+angle*5)+.74*Pulse(t-rise,1.9);
                    ray.Set(v=>heart+new Vector3D(Math.Sin(k),Math.Cos(k),0)*(.72+v*len),v=>.064*p*Math.Sin(v*3.14159),s.eye);
                });
                var baseP=new Point3D(1.25*Math.Cos(angle),.06,1.25*Math.Sin(angle));
                Flame(baseP,rise-.58+i*.033,1.42,angle);
                Flame(baseP,cry+i*.034,.9,angle);
            }
            Dome(new Point3D(0,1.12,0),rise-.17,.67,1.57,"#FFDD44");
            for(int i=0;i<5;i++)Ring(new Point3D(0,.1+.26*i,0),rise+.071*i,.92,.16,2.2,.063);
            Sparks(heart,1.55,3.81,100,2.4,2,.81,.068);
        }
        public void Play(string kind,int n){
            double fly=I-W;var ground=new Point3D(goal.X,.05,goal.Z);double S=grand?1.35:1;
            switch(kind){
            case "torrent":
                Beam(from,goal,W,I,Off,(grand?.26:.17),head:0);
                for(int i=0;i<n*(grand?4:2);i++){double t0=W+.05+i*(Off-W-.2)/(n*(grand?4:2));Bolt(from+Spread(r)*.15,goal+Spread(r)*.35,t0,.16,.055,.55);}
                Blast(goal,I,S);if(grand){Dome(goal,I+.16,.7,1.5);for(int i=0;i<4;i++)Bolt(new Point3D(goal.X+(i-1.5)*.5,4.2,-.6),goal,I+.05+.08*i,.20,.10,.6);}
                break;
            case "triple":{
                // Three heads, three streams, one point of impact.
                var mouths=new[]{from+new Vector3D(-.10*m,.30,-.16),from+new Vector3D(.06*m,-.06,.34),from+new Vector3D(-.06*m,-.02,-.44)};var meet=Mix(from,goal,.52)+new Vector3D(0,.05,0);double join=W+fly*.55;
                for(int i=0;i<mouths.Length;i++){int index=i;var q=mouths[i];Beam(q,meet,W,join,Off,.115,null,null,1,index);Show(Orb5(a,b),t=>Window(t,1.1,W,.5,.1),t=>{double k=.13*Sat((t-1.1)/(W-1.2));return At(socket==null?q:socket(index),k,k,k,t*260);});}
                Dome(meet,join,Off-join,.55);Beam(meet,goal,join,I,Off+.04,.225,null,null,3);Blast(goal,I,1.7);Dome(goal,I+.14,.75,1.8);for(int i=0;i<5;i++)Bolt(goal+Spread(r)*.2,goal+Spread(r)*1.5,I+.06*i,.22,.08,.5);
                break;}
            case "sunbeam":{
                var sun=new Point3D(-1.8*m-.55*m,1.35,-.35);Seal("sun",t=>Window(t,.9,Off,.6),t=>Toward(sun,Fwd+new Vector3D(0,0,1.1),1.35*Smooth((t-.9)/.6)+.02,t*24,true));
                Beam(from,goal,W,I,Off+.05,.31,null,null,4,0);for(int i=0;i<n;i++)Flame(goal,I+.04*i,1.4,i*.6);Blast(goal,I,1.75);Dome(goal,I+.18,.75,1.9);
                break;}
            case "stardust":
                Beam(from,goal,W,I,Off,.22,null,null,3,0);
                for(int i=0;i<70;i++){double u=r.NextDouble(),k=r.NextDouble()*6.283,R=.25+.45*r.NextDouble();s.sparks.Add(new Mote{born=W+u*fly+.3*r.NextDouble(),life=.8,at=Mix(from,goal,u)+new Vector3D(0,R*Math.Sin(k),R*Math.Cos(k)),speed=new Vector3D(1.4*m,.4,0),drag=1.2,from=.11,to=.02,sprite=2,tint=i%3==0?4:i%2,spin=.6});}
                for(int i=0;i<4;i++)Traveller(W+.06+.10*i,fly*1.1,.55+.08*i);
                Blast(goal,I,1.5);Dome(goal,I+.15,.7,1.55);Sparks(goal,I,.35,60,2.4,2,.4,.12);
                break;
            case "prism":
                for(int i=0;i<n;i++){
                    var band=Strip(30,rainbow[i%7],"#FFFFFF");int k=i;double turn=i*6.2832/n;
                    s.parts.Add(t=>{double u=(t-W-.012*k)/fly,f=1-Smooth((t-Off+.12)/.2);if(u<=0||f<=.01){band.Hide();return;}double head=Sat(u);
                        band.Set(v=>{double e=v*head,R=(grand?.62:.46)*Math.Sin(3.1416*e);return Mix(from,goal,e)+new Vector3D(0,R*Math.Sin(turn+e*5-t*5)+.25*Math.Sin(3.1416*e),R*Math.Cos(turn+e*5-t*5));},v=>(grand?.085:.060)*f,s.eye);});
                    Ring(goal,I+.05*i,.6,.1,1.0+.14*i,.07,rainbow[i%7],.5*(i-3)*.4);
                }
                if(grand)Seal("mage",t=>Window(t,1.0,W+.2,.5),t=>Toward(from+new Vector3D(.35*m,0,0),Fwd,.75,t*60,true));Blast(goal,I,S*1.1);
                break;
            case "fireball":{
                double size=(grand?.40:.24)*big;Func<double,Point3D> path=t=>Arcs(from,goal,Sat((t-W)/fly),.14);
                Show(Orb5(a,b),t=>t>=W&&t<=I+.03?1:0,t=>{double k=size*(1+.08*Math.Sin(t*60));return At(path(t),k*1.15,k,k,t*500,0,t*200);});
                Show(Hoop5(a,b),t=>t>=W&&t<=I?1:0,t=>Face(path(t),size*2.1,t*300));
                for(int i=0;i<(grand?170:80);i++){double u=r.NextDouble();var v=Spread(r);s.sparks.Add(new Mote{born=W+u*fly,life=.25+.3*r.NextDouble(),at=path(W+u*fly)+v*size*.7,speed=v*.5+new Vector3D(-1.2*m,.7,0),drag=1,fall=-.3,from=size*.65,to=.03,sprite=i%9==0?2:0,tint=i%4==0?1:0});}
                for(int k=0;k<3;k++){var tail=Strip(16);double o=k*2.09;s.parts.Add(t=>{double u=(t-W)/fly;if(u<=0||u>=1.15){tail.Hide();return;}tail.Set(v=>{double e=Sat(u-.30+.30*v),R=size*.8*(1-v*.4);return Arcs(from,goal,e,.14)+new Vector3D(0,R*Math.Sin(o+e*22),R*Math.Cos(o+e*22));},v=>.10*v*size*4,s.eye);});}
                Blast(goal,I,S*(.75+.02*n));for(int i=0;i<n;i++)Flame(goal,I+.02*i,.75*S,i*6.2832/n);if(grand)Dome(goal,I+.16,.7,1.6);
                break;}
            case "firestorm":
                if(socket!=null)Beam(from,ground,W,I,I+.33,.103,a,b,1,0);
                // Fire runs along the floor, then climbs around the target.
                for(int i=0;i<(grand?150:80);i++){double u=r.NextDouble();var p=new Point3D(-1.5*m+3.2*m*u,.08,(r.NextDouble()-.5)*.5);s.sparks.Add(new Mote{born=W+u*fly*.95,life=.35+.3*r.NextDouble(),at=p,speed=new Vector3D(1.0*m,1.4+r.NextDouble(),0),drag=1,from=.20,to=.03,sprite=i%11==0?2:0,tint=i%4==0?1:0});}
                for(int i=0;i<n;i++){
                    var lash=Strip(24);int k=i;double turn=i*6.2832/n,lag=.02*(i%4);
                    s.parts.Add(t=>{double u=(t-I+.05-lag)/(grand?.95:.70);if(u<=0||u>=1){lash.Hide();return;}double f=1-Smooth((u-.55)/.45),h=(grand?2.5:1.8)*Smooth(u*2.2);lash.Set(v=>{double an=turn+v*4.2+t*9,R=.28+.50*Math.Sin(3.1416*Math.Min(1,v*.9+.12))+.08*(k%3);return new Point3D(goal.X+R*Math.Cos(an),.02+h*v,R*Math.Sin(an));},v=>.16*(1-v*.8)*f,s.eye);});
                }
                for(int i=0;i<90;i++){double k=r.NextDouble()*6.283,R=.25+.5*r.NextDouble();s.sparks.Add(new Mote{born=I+.5*r.NextDouble(),life=.6,at=ground+new Vector3D(R*Math.Cos(k),0,R*Math.Sin(k)),speed=new Vector3D(-1.6*Math.Sin(k),2.4+1.5*r.NextDouble(),1.6*Math.Cos(k)),drag=.8,from=.22,to=.03,sprite=i%8==0?2:0,tint=i%4==0?1:0});}
                Blast(goal,I,S);if(grand)Dome(goal,I+.2,.75,1.7);
                break;
            case "firesword":case "greatsword":{
                bool fire=kind=="firesword";var sword=Sword3(fire?"#FFB23C":"#DCE8FF",fire?"#FF5A1E":"#E0B45A");double len=grand?2.3:1.5;
                Solid(sword,t=>{if(t<W-.45||t>I+.34)return null;double u=Smooth((t-W+.1)/(I-W+.12)),k=len*Smooth((t-W+.45)/.3)*(1-Smooth((t-I-.16)/.18));if(k<.02)return null;
                    double an=(1.95-2.75*u);var d=new Vector3D(-Math.Cos(an-.35)*m*-1,Math.Sin(an+.12),.10);var hilt=new Point3D(goal.X-(1.25-.45*u)*m,goal.Y+.42-.12*u,.34);return Toward(hilt,new Vector3D(m*Math.Cos(an),Math.Sin(an),.05),k,0);});
                Arc(I-.10,.42,.10,1.35*S,.30*S,false);Arc(I-.04,.42,-.35,1.2*S,.18*S,true);
                for(int i=0;i<(fire?90:30);i++){double u=r.NextDouble(),an=1.95-2.75*u,R=len*(.35+.6*r.NextDouble());s.sparks.Add(new Mote{born=W-.1+u*(fly+.12),life=.4,at=new Point3D(goal.X-(1.25-.45*u)*m+m*R*Math.Cos(an),goal.Y+.4+R*Math.Sin(an),.34),speed=Spread(r)*.5+new Vector3D(0,fire?.9:0,0),drag=1,from=fire?.17:.07,to=.02,sprite=fire?0:2,tint=i%3==0?1:0});}
                Fissure(ground,I,1.7*S,7);Blast(goal,I,S*.95);
                break;}
            case "column":{
                Seal("seal",t=>Window(t,.9,Off+.2,.5),t=>At(new Point3D(goal.X,.03,0),1.35*Smooth((t-.9)/.7)+.01,1.35*Smooth((t-.9)/.7)+.01,1,t*40,-90));
                Seal("seal",t=>Window(t,.9,W+.15,.5),t=>Toward(new Point3D(-1.8*m-.4*m,1.35,-.4),Fwd+new Vector3D(0,0,1.1),1.35,t*18,true));
                Fireline(W,fly);foreach(int k in new[]{0,1,2}){var wall=Strip(16,k==0?a:k==1?a:b,k==0?a:k==1?b:"#FFFFFF");int z=k;s.parts.Add(t=>{double u=(t-I+.02)/.95;if(u<=0||u>=1){wall.Hide();return;}double f=Math.Pow(Hump(Math.Min(.999,u*.9+.08)),.6);wall.Set(v=>Near(new Point3D(goal.X,-.3+5.6*v*Smooth(u*7),0),.05*z),v=>(z==0?1.25:z==1?.66:.28)*f*(1+.08*Math.Sin(v*20-t*50)),s.eye);});}
                for(int i=0;i<n;i++)Ring(new Point3D(goal.X,.2+.42*i,0),I+.05*i,.6,.35,1.35,.10);for(int i=0;i<90;i++){double k=r.NextDouble()*6.283,R=.2+.7*r.NextDouble();s.sparks.Add(new Mote{born=I+.6*r.NextDouble(),life=.6,at=ground+new Vector3D(R*Math.Cos(k),0,R*Math.Sin(k)),speed=new Vector3D(0,4+3*r.NextDouble(),0),drag=.5,from=.06,to=.02,stretch=5,sprite=1,tint=i%2});}
                Blast(goal,I,1.5);
                break;}
            case "sigil":{
                double R=(grand?.86:.52);var gate=from+new Vector3D(.20*m,.02,.05);
                Seal("mage",t=>Window(t,grand?.95:.18,W+.18,.35),t=>{double k=R*Smooth((t-(grand?.95:.18))/.4)+.01;return Toward(gate,Fwd+new Vector3D(0,0,.55),k,t*70,true);});
                Seal("mage",t=>Window(t,grand?.8:.12,W+.1,.35)*.8,t=>At(new Point3D(-1.8*m,.025,0),.95,.95,1,-t*50,-90));
                for(int i=0;i<n;i++){double lag=.028*i,o=i*6.2832/n;Func<double,Point3D> path=u=>Mix(gate,goal,u)+new Vector3D(0,.36*Math.Sin(3.1416*u)*Math.Sin(o+u*7),.36*Math.Sin(3.1416*u)*Math.Cos(o+u*7));Shot1(path,W+lag,fly-lag,grand?.17:.12,i%2==0?a:b);}
                if(grand){
                    // The magic closes on the target from every side, then bursts.
                    Beam(gate,goal,W,I,I+.30,.15,null,null,2);Seal("mage",t=>Window(t,W,Off,.15),t=>Toward(goal+new Vector3D(.42*m,0,-.25),Fwd+new Vector3D(0,0,.9),1.15*Smooth((t-W)/.2)+.01,-t*90,true));
                    Show(Orb5(a,b),t=>Window(t,I-.05,I+.34,.06,.05),t=>{double k=1.15*(1-.72*Smooth((t-I)/.32));return At(goal,k,k,k,t*420);});
                    for(int i=0;i<60;i++){var v=Spread(r);s.sparks.Add(new Mote{born=I+.02+.22*r.NextDouble(),life=.14,at=goal+v*1.2,speed=v*-7,drag=0,from=.05,to=.02,stretch=4,sprite=1,tint=i%2});}
                    Blast(goal,I+.32,1.5);Dome(goal,I+.40,.7,1.7);
                }else{Seal("mage",t=>Window(t,I-.04,I+.30,.08,.3),t=>Face(goal,.35+1.1*Smooth((t-I)/.4),t*140));Blast(goal,I,.85);}
                break;}
            case "psychic":
                for(int i=0;i<n*2;i++)Traveller(W+.035*i,fly+.03,.30+.045*i,i%2==0?a:b);
                if(grand){Seal("tech",t=>Window(t,.95,W+.2,.4),t=>Toward(from+new Vector3D(.25*m,0,0),Fwd+new Vector3D(0,0,.45),.80,t*120,true));Seal("tech",t=>Window(t,W+.05,Off,.1),t=>Face(goal,1.25,-t*160));}
                for(int i=0;i<n;i++)Bolt(from,goal+Spread(r)*.3,W+.05*i,.18,.06,.8);for(int i=0;i<6;i++)Bolt(goal+Spread(r)*.7,goal+Spread(r)*.7,I+.06*i,.14,.05,.5);Blast(goal,I,S);
                break;
            case "sonic":
                for(int i=0;i<n;i++)Traveller(W+.05*i,fly,.34+.05*i,i%2==0?a:b);
                for(int i=0;i<n;i++)Hoop(goal,I+.06*i,.5,.7+.15*i,i%2==0?a:b);Ring(ground,I,.7,.2,2.2,.13);Sparks(goal,I,.2,30,3.6);Scorch(ground,I,.9);
                break;
            case "thunder":case "thunderforce":case "guardian":{
                if(kind=="guardian")foreach(int k in new[]{0,1,2}){string ink=new[]{"#74E8C4","#FFD23C","#4FA8FF"}[k];var c=new Point3D(-1.8*m+(k-1)*.62*m,2.15+(k==1?.25:0),-.45);int z=k;Seal("tech",t=>Window(t,.8+.15*z,W+.05,.4),t=>Toward(c,new Vector3D(.35*m,-.2,1),.40,t*80,true),ink);for(int i=0;i<2;i++)Bolt(c,from,1.15+.22*i+.1*k,.25,.05,.4,ink);}
                bool force=kind=="thunderforce";if(force)Beam(from,goal,W,I,Off,.24,null,null,3,0);
                for(int i=0;i<n;i++){double an=i*2.4,R=i==0?0:.25+.6*r.NextDouble();var hit=new Point3D(goal.X+R*Math.Cos(an),i==0?goal.Y:.05,R*Math.Sin(an)*.7);Bolt(new Point3D(hit.X-.6*m+(r.NextDouble()-.5),4.6,-.5),hit,I-.02+.055*i,.26,i==0?.17:.11,.62,null,2);s.sparks.Add(new Mote{born=I+.055*i,life=.18,at=hit,from=.62,to=.1,sprite=2,tint=4,spin=.1});}
                if(!force){for(int i=0;i<3;i++)Bolt(from,goal,W+.03*i,fly+.08,.085,.5);}
                for(int i=0;i<(grand?9:4);i++){double an=r.NextDouble()*6.283;Bolt(ground,ground+new Vector3D(1.4*Math.Cos(an),0,1.1*Math.Sin(an)),I+.05*i,.20,.06,.35);}
                if(grand){for(int i=0;i<7;i++){var p=new Point3D(-1.8*m,.1+.25*i,0);double an=i*1.9;Bolt(p+new Vector3D(.5*Math.Cos(an),0,.5*Math.Sin(an)),p+new Vector3D(-.4*Math.Cos(an),.5,.5*Math.Sin(an)),.95+.17*i,.18,.05,.4);}Dome(goal,I+.15,.7,1.7);}
                Blast(goal,I,S*1.05);
                break;}
            case "fist":case "godfist":{
                bool god=kind=="godfist";double size=(god?1.0:grand?.78:.56);
                for(int i=0;i<n;i++){
                    double hit=I+.10*i,t0=hit-(god?.30:.20);var side=new Vector3D(0,n==1?0:.24*(i%2==0?1:-1),n==1?.05:.28*(i%2==0?1:-1));var model=Fist3(a,b);var start=new Point3D(goal.X-(god?1.9:1.35)*m,goal.Y+(god?.75:.30),.42)+side;
                    Solid(model,t=>{if(t<t0||t>hit+.30)return null;double u=Math.Pow(Sat((t-t0)/(hit-t0)),1.6),k=size*Smooth((t-t0)/.09)*(1-Smooth((t-hit-.12)/.18));return k<.02?null:Toward(Mix(start,goal+side*.6-new Vector3D(.34*size*m,0,0),u),goal-start,k,0,true);});
                    for(int j=0;j<5;j++){var tail=Strip(10);double an=j*1.2566,z=size*.42;s.parts.Add(t=>{double u=Math.Pow(Sat((t-t0)/(hit-t0)),1.6);if(t<t0||t>hit+.12){tail.Hide();return;}tail.Set(v=>Mix(start,goal,Math.Max(0,u-.55+.40*v))+side+new Vector3D(0,z*Math.Sin(an),z*Math.Cos(an)),v=>.06*size*v*2,s.eye);});}
                    Hoop(goal+side,hit,.36,.9*size+.5);Sparks(goal+side,hit,.03,24,4.5);
                }
                Blast(goal,I,god?1.6:grand?1.4:.85);Fissure(ground,I,god?2.2:1.2,god?10:5);if(god)for(int i=0;i<6;i++)Bolt(goal+Spread(r)*.3,goal+Spread(r)*1.4,I+.05*i,.2,.07,.4);
                break;}
            case "drill":{
                double t0=W-.05;var tip=goal-new Vector3D(.05*m,0,0);
                Show(Funnel5(a,b),t=>Window(t,t0,I+(grand?.45:.26),.08,.12),t=>{double u=Sat((t-t0)/(I-t0)),k=(grand?.52:.36);var p=Mix(new Point3D(goal.X-1.7*m,goal.Y,.1),tip,u);return new Transform3DGroup{Children={new ScaleTransform3D(k,1.5*(grand?1.2:1),k),Yaw(t*1500),new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),90*m)),new TranslateTransform3D(p.X,p.Y,p.Z)}};});
                for(int i=0;i<n;i++){var coil=Strip(34);double o=i*6.2832/n;s.parts.Add(t=>{double u=(t-t0)/(I-t0),f=1-Smooth((t-I-(grand?.35:.18))/.2);if(u<=0||f<=.01){coil.Hide();return;}double head=Sat(u);coil.Set(v=>{double R=(grand?.60:.42)*(1-v),an=o+v*11-t*34;return new Point3D(goal.X+(-1.9*(1-v)-(1-head)*1.4)*m,goal.Y+R*Math.Sin(an),.1+R*Math.Cos(an));},v=>.055*(1-v*.5)*f,s.eye);});}
                for(int i=0;i<5;i++)Hoop(tip+new Vector3D(.12*i*m,0,0),I+.05*i,.32,.45+.12*i);for(int i=0;i<70;i++){double an=r.NextDouble()*6.283;s.sparks.Add(new Mote{born=I+(grand?.4:.2)*r.NextDouble(),life=.4,at=tip,speed=new Vector3D(-1.5*m,3.4*Math.Sin(an),3.4*Math.Cos(an)),drag=2,fall=1,from=.045,to=.01,stretch=4,sprite=1,tint=i%2});}
                Blast(goal,I+(grand?.12:0),S*.9);
                break;}
            case "cross":
                for(int i=0;i<Math.Max(1,n);i++)Arc(I-.10+.085*i,.44,(i%2==0?.55:-.75)+.22*(i/2),(1.05+.10*i)*S,.24*S,i%2==1,null,null);
                Cut(I+.04,n);Ring(ground,I,.6,.2,1.6,.11);Scorch(ground,I,.8);Sparks(goal,I,.12*n,26+14*n,4.4);Hoop(goal,I,.32,1.1);
                break;
            case "chaos":
                Arc(I-.10,.5,.6,1.45,.34,false,"#FFE38A","#FFFFFF");Arc(I+.02,.5,-.7,1.45,.34,true,"#7A3CFF","#D8C8FF");for(int i=0;i<n;i++)Arc(I+.10+.06*i,.36,i*.8-.6,1.1,.16,i%2==1,i%2==0?"#7A3CFF":"#FFE38A","#FFFFFF");
                Dome(goal,I+.18,.8,1.25,"#7A3CFF");Dome(goal,I+.26,.7,1.7,"#FFE38A");Cut(I+.05,2);Blast(goal,I+.2,1.45);Seal("mage",t=>Window(t,.95,W,.4),t=>At(new Point3D(-1.8*m,.025,0),1.15,1.15,1,t*50,-90));
                break;
            case "crescent":
                for(int i=0;i<n;i++){
                    var wave=Strip(24);double lag=.055*i,t0=I-.24+lag,tilt=(i%2==0?.5:-.5)*(n>1?1:0);
                    s.parts.Add(t=>{double u=(t-t0)/.24;if(u<=0||u>=1.9){wave.Hide();return;}double x=-1.3*(1-Sat(u)),f=1-Smooth((u-1)/.9),k=.62+.30*Sat(u)+(u>1?.35*(u-1):0);wave.Set(v=>{double an=-1.35+2.7*v;double z=k*Math.Cos(an)-k*.6,y=k*Math.Sin(an)*1.15;return new Point3D(goal.X+(x+z)*m,goal.Y+y*Math.Cos(tilt),goal.Z+.2+y*Math.Sin(tilt));},v=>.17*Math.Pow(Math.Sin(3.1416*v),.7)*f,s.eye);});
                    Hoop(goal,I+lag,.3,.8);
                }
                Cut(I+.05,n);Sparks(goal,I,.05*n,30,4);Ring(ground,I,.55,.2,1.5,.10);Scorch(ground,I,.7);
                break;
            case "claws":
                for(int pass=0;pass<(n>4?2:1);pass++)for(int i=0;i<Math.Min(n,5);i++){
                    var gash=Strip(18);var hot=Strip(18,b,"#FFFFFF");double o=(i-(Math.Min(n,5)-1)*.5)*.21,t0=I-.05+.012*i+.17*pass;int dir=pass==0?1:-1;
                    s.parts.Add(t=>{double u=(t-t0)/.55;if(u<=0||u>=1){gash.Hide();hot.Hide();return;}double head=Smooth(u*4.5),f=1-Smooth((u-.35)/.65);Func<double,Point3D> p=v=>{double e=head*v;return new Point3D(goal.X+((-.55+1.05*e)*dir+o)*m,goal.Y+.68-1.35*e+o*.55*dir+.16*Math.Sin(3.1416*e),goal.Z+.36);};gash.Set(p,v=>.115*S*Math.Pow(Math.Sin(3.1416*v),.8)*f,s.eye);hot.Set(v=>Near(p(v),.03),v=>.045*S*Math.Pow(Math.Sin(3.1416*v),.8)*f,s.eye);});
                }
                Sparks(goal,I,.2,34,4.2);Hoop(goal,I,.3,1.0);Scorch(ground,I,.75);Ring(ground,I,.55,.2,1.5,.10);
                break;
            case "triangle":{
                // Three strikes close from the corners of a triangle.
                var corner=new[]{new Point3D(goal.X-1.15*m,.25,.3),new Point3D(goal.X+1.05*m,.25,.3),new Point3D(goal.X,goal.Y+1.25,.1)};
                for(int i=0;i<3;i++){int k=i;Beam(corner[i],corner[(i+1)%3],I-.18+.05*i,I-.06+.05*i,I+.50,.055,null,null,1);Beam(corner[i],goal,I+.10,I+.18,I+.50,.10,null,null,1);Show(Orb5(a,b),t=>Window(t,I-.26+.04*k,I+.45,.1),t=>At(corner[k],.17,.17,.17,t*300));Bolt(from,corner[i],W-.02+.05*i,.24,.07,.4);}
                for(int i=0;i<3;i++)Arc(I-.02+.07*i,.4,i*1.1-1,1.1,.18,i%2==1);Blast(goal,I+.18,1.35);Sparks(goal,I+.18,.2,50,3,2,.3,.10);
                break;}
            case "blades":case "clockblade":
                for(int i=0;i<n;i++){
                    double an=i*6.2832/n+.3,hit=I+.045*i,t0=W-.34+.03*i;var hang=kind=="clockblade"?new Point3D(goal.X-.1*m+1.05*Math.Cos(an),goal.Y+1.05*Math.Sin(an)+.2,.15):new Point3D(goal.X-(1.35+.12*(i%2))*m,goal.Y+(i-(n-1)*.5)*.30+.25,(i%2==0?.25:-.25));if(hang.Y<.3)hang.Y=.3;var d=goal-hang;
                    Solid(Sword3(b=="#FFFFFF"?"#DCE8FF":b,a),t=>{if(t<t0||t>hit+.36)return null;double k=.72*Smooth((t-t0)/.14)*(1-Smooth((t-hit-.2)/.16)),u=Math.Pow(Sat((t-hit+.12)/.12),1.5);return k<.02?null:Toward(Mix(hang,goal-d*.12,u)-d*(k*.75/Math.Max(.2,d.Length)),d,k,(1-Sat((t-t0)/.3))*720);});
                    var trail=Strip(8);s.parts.Add(t=>{double u=(t-hit+.12)/.12;if(u<=0||u>=2){trail.Hide();return;}trail.Set(v=>Mix(hang,goal,Sat(u)*v),v=>.05*v*(2-u),s.eye);});
                    s.sparks.Add(new Mote{born=t0,life=.25,at=hang,from=.4,to=.05,sprite=2,tint=1});Hoop(goal+Spread(r)*.15,hit,.25,.55);
                }
                Sparks(goal,I,.05*n,44,4);Blast(goal,I+.03*n,.7*S);
                break;
            case "shards":case "shardstorm":{
                bool ice=a!="#D9974B"&&a!="#B9A98C";Func<int,GeometryModel3D> bit=i=>ice?Splinter(i%3==0?b:a):Chunk(i,stoneInk[i%3]);double sz=ice?.17:.12;
                for(int i=0;i<n;i++){
                    double u0=i/(double)n,t0=W-.02+fly*.9*u0,f=fly*(.75+.2*r.NextDouble()),spin=400+300*r.NextDouble();var end=goal+Spread(r)*.35;var way=end-from;var off=Spread(r)*.22;double k=sz*(.6+.8*r.NextDouble());
                    Solid(bit(i),t=>{double u=(t-t0)/f;if(u<=0||u>=1)return null;var p=Mix(from+off*.4,end,u)+new Vector3D(0,.18*Math.Sin(3.1416*u),0);return ice?Toward(p,way,k,t*spin):At(p,k,k,k,t*spin,t*spin*.6);});
                }
                for(int i=0;i<(grand?140:60);i++){double u=r.NextDouble();var v=Spread(r);s.sparks.Add(new Mote{born=W+u*fly,life=.4,at=Mix(from,goal,u)+v*.14*(1+u),speed=v*.5+(goal-from)*.6,drag=1.4,from=.13,to=.02,sprite=i%5==0?2:0,tint=i%2});}
                // A crown of crystal or rock breaks out around the target.
                int crown=grand?16:10;for(int i=0;i<crown;i++){double an=i*6.2832/crown,R=.42+.22*(i%2),h=(.34+.34*((i*7)%5)/5.0)*(ice?1.0:.8)*Math.Min(1.15,S);var p=ground+new Vector3D(R*Math.Cos(an),0,R*Math.Sin(an));var d=new Vector3D(.42*Math.Cos(an),1,.42*Math.Sin(an));double t0=I+.012*i;
                    Solid(ice?Splinter(i%2==0?a:b):Chunk(i,stoneInk[i%3]),t=>{double g=Smooth((t-t0)/.10)*(1-Smooth((t-I-.75)/.25));return g<.02?null:ice?Toward(p+d*(h*.35*g),d,h*g,i*40):At(p+new Vector3D(0,h*.18*g,0),h*.30*g,h*.5*g,h*.30*g,i*50);});}
                if(grand)Beam(from,goal,W,I,Off,.16);Fog(goal,I,.3,14,1.0,.5,1);Blast(goal,I,S*.95);
                break;}
            case "spears":
                for(int i=0;i<n;i++){double an=i*6.2832/n+.2,R=.62,t0=I-.05+.02*i;var p=ground+new Vector3D(R*Math.Cos(an),-.1,R*Math.Sin(an));var d=new Vector3D(-.42*Math.Cos(an),1,-.42*Math.Sin(an));
                    Solid(Drum(-.1,1,.075,0,i%2==0?a:b,6,true),t=>{double g=Smooth((t-t0)/.09)*(1-Smooth((t-I-.55)/.2));return g<.02?null:new Transform3DGroup{Children={new ScaleTransform3D(1.1,1.35*g*S,1.1),Toward(p,d,1)}};});}
                Sparks(ground,I,.15,34,3.6,1,.6);Blast(goal,I,.7);
                break;
            case "meteor":{
                for(int i=0;i<n;i++){
                    double hit=I+.075*i,an=i*2.4,R=i==0?0:.35+.75*r.NextDouble();var end=i==0?goal:new Point3D(goal.X+R*Math.Cos(an),.12,R*Math.Sin(an)*.8);var start=end+new Vector3D(-2.6*m+(r.NextDouble()-.5),4.4,-1.2);double k=(i==0?.34*S:.17+.08*r.NextDouble()),t0=hit-.38;
                    Solid(Chunk(i,i%2==0?"#5A3A30":"#6B4636",true),t=>{double u=(t-t0)/.38;return u<=0||u>=1?null:At(Mix(start,end,u*u*.35+u*.65),k,k,k,t*500,t*380);});
                    var tail=Strip(14);var hot=Strip(14,b,"#FFFFFF");s.parts.Add(t=>{double u=(t-t0)/.38;if(u<=0||u>=1.2){tail.Hide();hot.Hide();return;}Func<double,Point3D> p=v=>{double e=Sat(u-.36+.36*v);return Mix(start,end,e*e*.35+e*.65);};tail.Set(p,v=>k*1.9*v,s.eye);hot.Set(v=>Near(p(v),.04),v=>k*.9*v*v,s.eye);});
                    Show(Orb5(a,b),t=>{double u=(t-t0)/.38;return u<=0||u>=1?0:.8;},t=>{double u=(t-t0)/.38;return At(Mix(start,end,u*u*.35+u*.65),k*1.25,k*1.25,k*1.25,t*700);});
                    for(int j=0;j<10;j++){double u=j/10.0;s.sparks.Add(new Mote{born=t0+u*.38,life=.4,at=Mix(start,end,u)+Spread(r)*k*.5,speed=Spread(r)*.4,drag=1,from=k*.9,to=.03,sprite=0,tint=j%3==0?1:0});}
                    if(i==0)Blast(end,hit,1.1*S);else{Dome(end,hit,.4,.45);Ring(new Point3D(end.X,.05,end.Z),hit,.45,.1,.9,.09);Sparks(end,hit,.03,14,3.4);}
                }
                if(!melee)Beam(from,new Point3D(from.X+.6*m,5,-.8),W-.10,W+.02,W+.22,.10);
                break;}
            case "tornado":{
                double t0=W-.05;Func<double,double> x=t=>grand||!melee?Mix(from,goal,Smooth((t-t0)/(I-t0))).X:goal.X;double h=1.15+.12*n;
                for(int k=0;k<2;k++){int z=k;Show(Funnel5(k==0?a:b,b),t=>Window(t,t0,I+(grand?.85:.55),.15,.25)*(z==0?1:.55),t=>{double g=Smooth((t-t0)/.3),w=(.46+.05*n)*(1-.35*z)*g*S;return new Transform3DGroup{Children={new ScaleTransform3D(w+.001,-h*S*g-.001,w+.001),new TranslateTransform3D(0,h*S*g,0),Yaw(-t*(720+400*z)),new TranslateTransform3D(x(t)+.05*Math.Sin(t*9),.02,0)}};});}
                for(int i=0;i<4+n;i++){var band=Strip(26);double o=i*1.3,hh=(i+.5)/(4+n);s.parts.Add(t=>{double f=Window(t,t0,I+(grand?.8:.5),.15,.2);if(f<.02){band.Hide();return;}double R=(.10+.62*Math.Pow(hh,1.4))*S*Smooth((t-t0)/.3);band.Set(v=>{double an=o+v*3.6+t*17;return new Point3D(x(t)+R*Math.Cos(an),.04+(hh+.10*v)*h*S,R*Math.Sin(an));},v=>.06*Math.Sin(3.1416*v)*f,s.eye);});}
                for(int i=0;i<70;i++){double hh=r.NextDouble(),an=r.NextDouble()*6.283,R=.2+.7*hh;double born=I-.1+.6*r.NextDouble();s.sparks.Add(new Mote{born=born,life=.35,at=ground+new Vector3D(R*Math.Cos(an),hh*h,R*Math.Sin(an)),speed=new Vector3D(-4*Math.Sin(an),1.2,4*Math.Cos(an)),drag=.5,from=.05,to=.01,stretch=4,sprite=1,tint=i%2});}
                Debris(ground,I,8);Ring(ground,I,.7,.2,2.0,.12);Scorch(ground,I,.9);
                break;}
            case "tidal":
                for(int i=0;i<n;i++){double lag=.20*i,t0=W-.06+lag,hit=I+lag;Solid(Wave3(a,b),t=>{if(t<t0||t>hit+.42)return null;double u=(t-t0)/(hit-t0),g=Smooth((t-t0)/.14)*(1-Smooth((t-hit-.10)/.30));if(g<.02)return null;double px=-1.35+(goal.X*m+1.10)*Math.Pow(Sat(u),1.2)+.5*Math.Max(0,u-1);return new Transform3DGroup{Children={new ScaleTransform3D(.95,1.15*g*(1+.2*i),.86),Yaw(m>0?0:180),new TranslateTransform3D(px*m,0,0)}};});
                    for(int j=0;j<70;j++){double u=r.NextDouble();s.sparks.Add(new Mote{born=t0+u*(hit-t0)+.1*r.NextDouble(),life=.5,at=new Point3D((-1.1+(goal.X*m+1.1)*u)*m,.5+.6*r.NextDouble(),(r.NextDouble()-.5)*1.6),speed=new Vector3D(2*m,1.2+r.NextDouble(),0)+Spread(r)*.6,drag=1,fall=2.6,from=.09,to=.02,sprite=0,tint=j%2});}}
                for(int i=0;i<90;i++){double an=r.NextDouble()*6.283;s.sparks.Add(new Mote{born=I+.12*r.NextDouble(),life=.8,at=ground+new Vector3D(0,.2,0),speed=new Vector3D(1.7*Math.Cos(an)+m,3.2+2*r.NextDouble(),1.7*Math.Sin(an)),drag=1,fall=4,from=.08,to=.02,sprite=0,tint=i%2});}
                Ring(ground,I,.8,.3,2.4,.20);Ring(ground,I+.12,.8,.3,2.0,.12);Fog(goal,I,.2,10,1.2,.45,1);Hoop(goal,I,.4,1.3);
                break;
            case "bubbles":
                for(int i=0;i<n;i++){double lag=.4*r.NextDouble()*fly,f=(I-W-lag)+.10*r.NextDouble(),k=.07+.12*r.NextDouble(),o=r.NextDouble()*6.28;var end=goal+Spread(r)*.40;Func<double,Point3D> p=u=>Mix(from,end,u)+new Vector3D(0,.30*Math.Sin(3.1416*u)*Math.Sin(o),.40*Math.Sin(3.1416*u)*Math.Cos(o));double t0=W+lag;Show(Hoop5(a,b),t=>{double u=(t-t0)/f;return u<=0||u>=1?0:1;},t=>Face(p(Sat((t-t0)/f)),k*(1+.1*Math.Sin(t*30+o))));Hoop(end,t0+f,.22,k*3);Sparks(end,t0+f,.02,5,2.4,0,.2,.05);}
                Blast(goal,I+.04,.75);
                break;
            case "feathers":case "leaves":case "petals":case "rosefire":{
                double wide=kind=="feathers"?.20:kind=="leaves"?.34:.55,k=kind=="feathers"?.17:.12;bool rose=kind=="rosefire";n=Math.Min(n,grand?24:16);
                if(rose){Seal("rose",t=>Window(t,.9,W+.1,.5),t=>Toward(from+new Vector3D(.3*m,0,0),Fwd+new Vector3D(0,0,.6),.85,t*50,true));Beam(from,goal,W,I,Off,.22,null,null,3,0);}
                for(int i=0;i<n;i++){
                    double lag=fly*.45*i/n,hit=I+.02*(i%5),o=i*2.4,spin=300+300*r.NextDouble(),z=k*(.8+.5*r.NextDouble())*(rose?1.3:1);var start=melee?goal-new Vector3D(1.5*m,-.3,0):from;double R=.42+.35*r.NextDouble(),hh=.2+1.2*r.NextDouble();
                    Solid(Leaflet(i%3==0?b:a,wide,.18),t=>{
                        double t0=W-.03+lag,u=(t-t0)/(hit-t0);if(u<=0)return null;double e=t-hit;if(e>.72)return null;Point3D p;Vector3D d;
                        if(u<1){double w=.42*Math.Sin(3.1416*u);p=Mix(start,goal,u)+new Vector3D(0,w*Math.Sin(o+u*6),w*Math.Cos(o+u*6));d=new Vector3D(m,.6*Math.Cos(o+u*6),-.6*Math.Sin(o+u*6));}
                        else{double an=o+e*9,q=R*Smooth(e/.18+.2);p=new Point3D(goal.X+q*Math.Cos(an),Math.Max(.05,goal.Y+(hh-goal.Y)*Smooth(e/.3)+.3*e),q*Math.Sin(an));d=new Vector3D(-Math.Sin(an),.35,Math.Cos(an));}
                        double g=z*(1-Smooth((e-.48)/.24));return g<.01?null:Toward(p,d,g,t*spin);});
                }
                for(int i=0;i<60;i++){double u=r.NextDouble();var v=Spread(r);s.sparks.Add(new Mote{born=W+u*fly,life=.6,at=Mix(melee?goal-new Vector3D(1.5*m,0,0):from,goal,u)+v*.25,speed=v*.4+new Vector3D(m,.2,0),drag=1,from=.08,to=.01,sprite=i%2==0?2:0,tint=i%2,spin=.8});}
                for(int i=0;i<3;i++){var curl=Strip(24);double o=i*2.09;s.parts.Add(t=>{double u=(t-I+.08)/.6;if(u<=0||u>=1){curl.Hide();return;}curl.Set(v=>{double an=o+v*4+t*8;return new Point3D(goal.X+.7*Math.Cos(an),.1+1.4*v*Smooth(u*2),.7*Math.Sin(an));},v=>.07*Math.Sin(3.1416*v)*(1-u),s.eye);});}
                Blast(goal,I,rose?1.6:.75);if(rose){for(int i=0;i<8;i++)Flame(goal,I+.03*i,1.3,i*.785);Dome(goal,I+.15,.75,1.7);}
                break;}
            case "gaze":{
                double t1=grand?.9:.20;var lid=new Point3D(-1.95*m,1.75,-.40);
                Show(Eye5(a,b),t=>Window(t,t1,I+.30,.2),t=>{double open=Smooth((t-t1)/.35)*(1-.85*Pulse(t-W+.06,14));return new Transform3DGroup{Children={new ScaleTransform3D(.80,.80*open+.01,1),Toward(lid,s.eye-lid+new Vector3D(1.4*m,0,0),1,0,true)}};});
                Beam(lid+new Vector3D(.15*m,0,.15),goal,W,I,Off,.13,null,null,2);for(int i=1;i<n;i++){double an=i*6.2832/n;var p=goal+new Vector3D(1.05*Math.Cos(an),.95*Math.Sin(an),-.1);Show(Eye5(a,b),t=>Window(t,I-.1+.03*i,I+.55,.12),t=>Face(p,.34));Beam(p,goal,I+.06,I+.12,I+.45,.05,null,null,0);}
                Hoop(goal,I,.5,1.3);for(int i=0;i<4;i++)Hoop(goal,I+.08*i,.45,.6+.2*i,i%2==0?a:b);Blast(goal,I,.8);
                break;}
            case "chain":{
                var link=Link3(a);for(int c=0;c<n;c++){
                    double o=c*6.2832/n,tilt=(c-(n-1)*.5)*.45;var start=melee?goal-new Vector3D(1.6*m,-.2,0):from;const int L=15;
                    for(int i=0;i<L;i++){double v=i/(L-1.0);int k=i;
                        Func<double,double,Point3D> path=(t,e)=>{double u=Smooth((t-W+.05-.02*c)/(I-W+.02));if(e>.45){double an=o+(e-.45)*11.5+1.2*Smooth((t-I)/.5),R=.62-.12*Smooth((t-I-.05)/.2);var q=new Point3D(goal.X+R*Math.Cos(an),goal.Y+R*Math.Sin(an)*Math.Sin(tilt)+(e-.7)*.5,R*Math.Sin(an)*Math.Cos(tilt));return Mix(start,q,u);}return Mix(start,Mix(start,goal-new Vector3D(.6*m,0,0),e/.45),u)+new Vector3D(0,.18*Math.Sin(12*e-t*18)*(1-u*.7),0);};
                        Solid(link,t=>{double g=Smooth((t-W+.05)/.08)*(1-Smooth((t-I-.62)/.22));if(g<.02)return null;var p=path(t,v);var d=path(t,Math.Min(1,v+.03))-path(t,Math.Max(0,v-.03));if(d.Length<1e-6)d=YAxis;return new Transform3DGroup{Children={new ScaleTransform3D(.045*g,.045*g,.075*g),Toward(p,d,1,k%2*90,true)}};});}
                }
                Hoop(goal,I,.35,1.1);Hoop(goal,I+.16,.35,1.3);Sparks(goal,I,.2,40,3.6);Ring(ground,I,.6,.2,1.7,.12);Scorch(ground,I,.8);
                break;}
            case "clock":
                Seal("clock",t=>Window(t,.2,Off+.3,.4),t=>{double k=1.15*Smooth((t-.2)/.4)+.01;return Toward(goal+new Vector3D(.35*m,.15,-.35),s.eye-goal,k,0,true);});
                for(int i=0;i<2;i++){var hand=Strip(8,b,"#FFFFFF");int k=i;s.parts.Add(t=>{double f=Window(t,.3,Off+.25,.3);if(f<.02){hand.Hide();return;}double an=1.57-(k==0?t*t*7:t*t*1.1);var c=goal+new Vector3D(.30*m,.15,-.28);var look=s.eye-c;look.Normalize();var x=Vector3D.CrossProduct(YAxis,look);x.Normalize();var y=Vector3D.CrossProduct(look,x);hand.Set(v=>c+x*(Math.Cos(an)*v*(k==0?.82:.5))+y*(Math.Sin(an)*v*(k==0?.82:.5)),v=>.05*f,s.eye);});}
                for(int i=0;i<n;i++){double an=i*6.2832/n;var p=goal+new Vector3D(1.0*Math.Cos(an),1.0*Math.Sin(an)+.15,.2);Shot1(u=>Mix(p,goal,u*u),I-.10+.02*i,.16,.08,i%2==0?a:b);}
                for(int i=0;i<3;i++)Hoop(goal,I+.10*i,.5,1.4);Blast(goal,I,.95);
                break;
            case "salvo":{
                bool shell=n>5||grand;for(int i=0;i<n;i++){
                    double lag=(grand?.55:.30)*i/n,hit=I+lag,t0=W-.02+lag*.9,o=i*2.4;var end=i==0?goal:goal+new Vector3D(.35*Math.Cos(o),.40*Math.Sin(o),.35*Math.Sin(o*1.7));var start=from+new Vector3D(0,.14*Math.Sin(o),.22*Math.Cos(o));double bow=shell?.55*Math.Sin(o*1.3):.10,deep=shell?.55*Math.Cos(o):0;Func<double,Point3D> p=u=>Mix(start,end,u)+new Vector3D(0,Math.Abs(bow)*Math.Sin(3.1416*u)+.08,deep*Math.Sin(3.1416*u));
                    double k=grand?.17:.14;Solid(Rocket3("#C9D3E4",a),t=>{double u=(t-t0)/(hit-t0);if(u<=0||u>=1)return null;u=Math.Pow(u,1.25);return Toward(p(u),p(Math.Min(1,u+.03))-p(Math.Max(0,u-.03)),k,t*300);});
                    var jet=Strip(9);s.parts.Add(t=>{double u=(t-t0)/(hit-t0);if(u<=0||u>=1){jet.Hide();return;}u=Math.Pow(u,1.25);jet.Set(v=>p(Math.Max(0,u-.14+.12*v)),v=>.075*v,s.eye);});
                    for(int j=0;j<9;j++){double u=j/9.0;s.smoke.Add(new Mote{born=t0+Math.Pow(u,.8)*(hit-t0),life=.55,at=p(u),speed=Spread(r)*.2,drag=1,from=.05,to=.19,sprite=j%4,tint=0});}
                    s.sparks.Add(new Mote{born=t0,life=.14,at=start,from=.5,to=.12,sprite=2,tint=4});Dome(end,hit,.34,.42);Hoop(end,hit,.26,.65);Sparks(end,hit,.02,11,3.6);s.smoke.Add(new Mote{born=hit+.03,life=.8,at=end,speed=new Vector3D(0,.6,0),drag=1,from=.18,to=.52,tint=1,sprite=i%4});
                }
                if(grand&&(kind=="salvo"))Beam(from,goal,W,I,I+.45,.13,null,null,1);Blast(goal,I+(grand?.45:.08),S);if(grand)Dome(goal,I+.55,.6,1.6);
                break;}
            case "quake":Fissure(ground,I,1.3*S,n);for(int i=0;i<n;i++){double an=i*6.2832/n;Bolt(ground,ground+new Vector3D(1.6*Math.Cos(an),0,1.3*Math.Sin(an)),I+.015*i,.55,.075,.26);}Ring(ground,I,.7,.2,2.3,.15);Ring(ground,I+.09,.7,.2,1.8,.10);Hoop(goal,I,.3,1.0);Sparks(ground,I,.1,34,3.8,1,.7);break;
            case "fissure":{
                // The floor splits from the attacker to the target.
                for(int i=0;i<n+4;i++){double u=i/(n+3.0),t0=I-.20+.20*u,h=.15+.30*u*Math.Min(1.15,S)+.10*r.NextDouble();var p=new Point3D(goal.X-(1.35*(1-u))*m,0,(i%2==0?.10:-.10)*(1-u)+(r.NextDouble()-.5)*.25);double lean=(r.NextDouble()-.5)*40;
                    Solid(Chunk(i,stoneInk[i%3]),t=>{double g=Smooth((t-t0)/.08)*(1-Smooth((t-I-.60)/.25));return g<.02?null:At(p+new Vector3D(0,h*.30*g,0),h*.42,h*.95*g,h*.42,i*70,lean);});}
                var crack=Strip(20);s.parts.Add(t=>{double u=(t-I+.22)/.22,f=1-Smooth((t-I-.4)/.4);if(u<=0||f<.02){crack.Hide();return;}crack.Set(v=>new Point3D(goal.X-(1.45*(1-v*Sat(u)))*m,.04,.10*Math.Sin(v*19)),v=>.12*f*(.5+.5*v),s.eye);});
                Fissure(ground,I,1.25*S,6);Blast(goal,I,.85*S);
                break;}
            case "miasma":
                for(int i=0;i<60+n*4;i++){double u=r.NextDouble();var v=Spread(r);if(melee)u=1;s.fog.Add(new Mote{born=W+u*fly*.9+.15*r.NextDouble(),life=.8+.5*r.NextDouble(),at=Mix(from,goal,u)+v*(.10+.25*u),speed=(melee?new Vector3D():(goal-from)*.35)+v*.45+new Vector3D(0,.25,0),drag=1.2,from=.12,to=.34+.25*r.NextDouble(),sprite=i%4,tint=i%3==0?1:0,spin=.2});}
                for(int i=0;i<50;i++){var v=Spread(r);s.sparks.Add(new Mote{born=I-.05+.6*r.NextDouble(),life=.6,at=goal+v*.5,speed=v*.4+new Vector3D(0,1.1,0),drag=1,from=.07,to=.02,sprite=i%3==0?3:0,tint=i%2});}
                for(int i=0;i<n;i++){double an=i*6.2832/n;var rag=Strip(18);double o=an;s.parts.Add(t=>{double u=(t-I+.05)/.8;if(u<=0||u>=1){rag.Hide();return;}rag.Set(v=>new Point3D(goal.X+(.55-.2*v)*Math.Cos(o+v*2.4+t*2),.05+1.6*v*Smooth(u*2),(.55-.2*v)*Math.Sin(o+v*2.4+t*2)),v=>.12*Math.Sin(3.1416*v)*(1-u),s.eye);});}
                Ring(ground,I,.8,.2,1.9,.14);Scorch(ground,I,.9);Hoop(goal,I,.4,1.0);
                break;
            case "phoenix":
                // Wings of flame wrap the dive and rise again out of the blast.
                foreach(int side in new[]{-1,1})for(int k=0;k<5;k++){var wing=Strip(20);int q=k,z=side;s.parts.Add(t=>{double f=Window(t,W-.55,I+.08,.3,.1);if(f<.02){wing.Hide();return;}double x=-1.8+(goal.X*m+1.4)*Math.Pow(Sat((t-W)/(I-W)),1.4),flap=.45*Math.Sin(t*11);wing.Set(v=>new Point3D((x-.25*v-.16*q*v)*m,1.0+(.95-.17*q)*Math.Sin(v*1.7)*(1+flap*.3)-.12*q*v,z*(.15+(1.35-.13*q)*v)),v=>.17*(1-v*.75)*f,s.eye);});}
                for(int i=0;i<120;i++){double u=r.NextDouble();s.sparks.Add(new Mote{born=W+u*fly,life=.5,at=new Point3D((-1.6+3.2*u)*m,.9,0)+Spread(r)*.45,speed=new Vector3D(-1.4*m,.7,0)+Spread(r)*.5,drag=1,from=.24,to=.03,sprite=i%7==0?2:0,tint=i%4==0?1:0});}
                for(int i=0;i<n;i++)Flame(goal,I+.025*i,1.6,i*6.2832/n);foreach(int side in new[]{-1,1})for(int k=0;k<4;k++){var wing=Strip(20);int q=k,z=side;s.parts.Add(t=>{double u=(t-I-.12)/.75;if(u<=0||u>=1){wing.Hide();return;}double f=Hump(u),y=.5+1.2*u;wing.Set(v=>new Point3D(goal.X+z*(1.7-.2*q)*v*Smooth(u*2.5),y+(1.0-.2*q)*Math.Sin(v*1.9),-.1),v=>.20*(1-v*.7)*f,s.eye);});}
                Blast(goal,I,1.7);Dome(goal,I+.14,.75,1.8);
                break;
            case "fivefold":{
                string[] five={"#FF5A3C","#4FA8FF","#FFD23C","#7ED24E","#A06BFF"};var gather=from+new Vector3D(.55*m,.12,.1);
                for(int i=0;i<5;i++){double an=i*1.2566+1.57;int k=i;var p=gather+new Vector3D(-.15*m,.72*Math.Sin(an),.72*Math.Cos(an));Show(Orb5(five[i],"#FFFFFF"),t=>Window(t,.9+.12*k,W,.2,.06),t=>{double u=Smooth((t-W+.42)/.38);return At(Mix(p,gather,u),.17,.17,.17,t*300);});Bolt(p,gather,W-.40+.04*i,.36,.05,.3,five[i]);var band=Strip(22,five[i],"#FFFFFF");s.parts.Add(t=>{double u=(t-W)/fly,f=1-Smooth((t-Off)/.15);if(u<=0||f<.02){band.Hide();return;}band.Set(v=>{double e=v*Sat(u);return Mix(gather,goal,e)+new Vector3D(0,.42*Math.Sin(an+e*9-t*14),.42*Math.Cos(an+e*9-t*14))*Math.Sin(3.1416*Math.Min(1,e+.1));},v=>.085*f,s.eye);});Ring(goal,I+.07*i,.6,.1,1.3+.12*i,.10,five[i],(i-2)*.35);Dome(goal,I+.08*i,.5,.8+.2*i,five[i]);}
                Beam(gather,goal,W,I,Off,.22);Blast(goal,I,1.6);
                break;}
            default:Lines(kind,n);break;
            }
        }
        // A bright shot that follows a path and leaves a trail.
        void Shot1(Func<double,Point3D> path,double t0,double life,double size,string tint){
            Show(Orb5(tint,b),t=>{double u=(t-t0)/life;return u<=0||u>=1?0:1;},t=>At(path(Sat((t-t0)/life)),size,size,size,t*400));
            var tail=Strip(14,tint);s.parts.Add(t=>{double u=(t-t0)/life;if(u<=0||u>=1.2){tail.Hide();return;}tail.Set(v=>path(Sat(u-.38+.38*v)),v=>size*1.05*v,s.eye);});
            for(int i=0;i<14;i++){double u=i/13.0;s.sparks.Add(new Mote{born=t0+u*life,life=.26,at=path(u),speed=Spread(r)*.25,from=size*1.1,to=.02,sprite=i%4==0?2:0,tint=i%2});}
        }
        void Traveller(double t0,double life,double size,string tint=null){
            var q=goal-from;q.Normalize();Show(Hoop5(tint??a,b),t=>{double u=(t-t0)/life;return u<=0||u>=1?0:.9;},t=>{double u=(t-t0)/life;return Toward(Mix(from,goal,u),q,size*(.35+.9*u),0,true);});
        }
        void Flame(Point3D at,double t0,double size,double an){
            var tongue=Strip(14);double R=.30*size;s.parts.Add(t=>{double u=(t-t0)/.62;if(u<=0||u>=1){tongue.Hide();return;}double h=size*1.1*Smooth(u*3),f=1-Smooth((u-.4)/.6);tongue.Set(v=>new Point3D(at.X+(R+.35*size*v)*Math.Cos(an+v*.8),Math.Max(.03,at.Y-.45)+h*v,(R+.35*size*v)*Math.Sin(an+v*.8)+.08*Math.Sin(v*9-t*22)),v=>.20*size*(1-v)*f,s.eye);});
        }
        void Fireline(double t0,double fly){
            for(int i=0;i<110;i++){double u=r.NextDouble();s.sparks.Add(new Mote{born=t0+u*fly,life=.4,at=Mix(from,goal,u)+Spread(r)*.14,speed=(goal-from)*.5+Spread(r)*.4,drag=1,from=.24,to=.04,sprite=i%9==0?2:0,tint=i%4==0?1:0});}
        }
        void Debris(Point3D at,double t0,int n){
            for(int i=0;i<n;i++){double an=r.NextDouble()*6.283,v=1.4+1.8*r.NextDouble(),up=2.2+1.8*r.NextDouble(),k=.05+.07*r.NextDouble(),spin=300+500*r.NextDouble();Solid(Chunk(i,stoneInk[i%3]),t=>{double e=t-t0;if(e<=0||e>1.1)return null;double y=.05+up*e-4.6*e*e;if(y<k*.4)y=k*.4;double land=Math.Min(e,up/4.6),g=k*(1-Smooth((e-.8)/.3));return g<.005?null:At(at+new Vector3D(v*land*Math.Cos(an),y,v*land*Math.Sin(an)),g,g,g,land*spin,land*spin*.7);});}
        }
        void Fissure(Point3D at,double t0,double size,int n){
            Scorch(at,t0,1.1*size);Debris(at,t0,n+3);
            for(int i=0;i<n;i++){double an=i*6.2832/n+.3,R=.55*size+.2*r.NextDouble(),h=(.13+.15*r.NextDouble())*Math.Min(1.4,size);var p=at+new Vector3D(R*Math.Cos(an),0,R*Math.Sin(an)*.85);Solid(Chunk(i+2,stoneInk[i%3]),t=>{double g=Smooth((t-t0)/.09)*(1-Smooth((t-t0-.65)/.25));return g<.02?null:At(p+new Vector3D(0,h*.2*g,0),h*.6,h*g,h*.6,an*57,0,0);});}
        }
        // Straight cuts that hang in the air for a moment.
        void Cut(double t0,int n){
            for(int i=0;i<Math.Min(5,Math.Max(1,n));i++){var line=Strip(12,b,"#FFFFFF");double an=.6+i*2.2,late=.05*i;s.parts.Add(t=>{double u=(t-t0-late)/.36;if(u<=0||u>=1){line.Hide();return;}double L=1.35*Smooth(u*5);line.Set(v=>new Point3D(goal.X+(v-.5)*2*L*Math.Cos(an),goal.Y+(v-.5)*2*L*Math.Sin(an),goal.Z+.42),v=>.050*Math.Sin(3.1416*v)*(1-u),s.eye);});}
        }
        void Lines(string kind,int n){
            for(int i=0;i<n;i++){
                var line=Strip(kind=="halo"||kind=="wheel"?40:28);int j=i;double an=j*6.2832/n,ca=Math.Cos(an),sa=Math.Sin(an),late=.10*((j*5)%n)/n;
                s.parts.Add(t=>{
                    double u,k;Func<double,Point3D> at;Func<double,double> wide;
                    switch(kind){
                    case "spiral":
                        u=(t-I+.10-late*.6)/.75;k=1-Smooth((u-.5)/.5);
                        at=v=>{double e=v*Smooth(u*2),w=an+e*7+t*3,R=.70*(1-.4*e);return new Point3D(goal.X+R*Math.Cos(w),.04+1.75*e,R*Math.Sin(w));};wide=v=>.085*Math.Sin(3.1416*v)*k;break;
                    case "wheel":
                        u=(t-I+.14)/.62;k=1-Smooth((u-.5)/.5);
                        at=v=>{double w=an+v*(1.4+2.2/n)-t*20,R=.30+.62*Math.Min(1,v*1.2);double lean=.35;return new Point3D(goal.X+R*Math.Cos(w)*.92,goal.Y+R*Math.Sin(w),goal.Z+.22+lean*R*Math.Cos(w)*.4);};wide=v=>.13*(1-v*.5)*k;break;
                    case "cage":
                        u=(t-I+.20-late*.5)/.92;k=1-Smooth((u-.72)/.28);
                        at=v=>{double drop=2.6*(1-Smooth(u*4.5)),R=.66+.16*Math.Sin(3.1416*v);return new Point3D(goal.X+R*ca,.03+1.65*v+drop,R*sa);};wide=v=>.052*k;break;
                    case "rain":
                        u=(t-I+.16-late*1.4)/.34;k=u<.75?1:1-Sat((u-.75)/.25);
                        at=v=>{double R=.12+.62*((j*7)%n)/(double)n,e=Sat(u*1.3)-.22*(1-v);return new Point3D(goal.X+R*ca-1.1*m*(1-e),3.4-3.3*e,R*sa-.3);};wide=v=>.09*Math.Pow(v,1.4)*k;break;
                    case "strings":
                        u=(t-W)/(I-W+.55);k=Hump(u);
                        at=v=>{double e=v*Smooth(u*2.2),wrap=Smooth((e-.72)/.2);var p=new Point3D((-1.5+3.3*e)*m,goal.Y+(j-(n-1)*.5)*.15+.11*Math.Sin(e*(9+j)-t*(16+3*j))*Math.Sin(3.1416*v),.14*ca);return Mix(p,new Point3D(goal.X+.55*Math.Cos(an+e*14+t*4),p.Y,.55*Math.Sin(an+e*14+t*4)),wrap);};wide=v=>.034*k;break;
                    default: // halo
                        u=(t-I-.055*j)/.60;k=1-Sat(u);
                        at=v=>{double w=v*6.2832,R=(.25+1.15*Math.Sqrt(Sat(u)))*(1-.05*j),lean=(j-(n-1)*.5)*.30;return new Point3D(goal.X+R*Math.Cos(w),goal.Y+R*Math.Sin(w)*Math.Sin(lean)+.10*(j-(n-1)*.5),R*Math.Sin(w)*Math.Cos(lean));};wide=v=>.095*k;break;
                    }
                    if(u<=0||u>=1){line.Hide();return;}line.Set(at,wide,s.eye);
                });
            }
            var ground=new Point3D(goal.X,.05,goal.Z);
            if(kind=="cage"){Seal("seal",t=>Window(t,I-.2,I+.55,.15,.25),t=>At(new Point3D(goal.X,.03,0),1,1,1,t*60,-90));Ring(new Point3D(goal.X,1.68,0),I-.02,.75,.66,.60,.10);}
            if(kind=="wheel"){Hoop(goal,I,.4,1.2);Sparks(goal,I-.05,.3,40,3.8);}
            if(grand){Dome(goal,I+.12,.7,1.6);Blast(goal,I,1.45);}else{Ring(ground,I,.6,.2,1.7,.12);Scorch(ground,I,.8);Hoop(goal,I,.35,1.05);Sparks(goal,I,.15,30,3.4);}
        }
    }
}
