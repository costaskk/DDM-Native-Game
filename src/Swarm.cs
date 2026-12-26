using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Insect body plans, personal gear for people, and whole-body attack motion.
partial class Studio {
    sealed partial class Carving {
        readonly AxisAngleRotation3D pitch=new AxisAngleRotation3D(new Vector3D(1,0,0),0);
        RotateTransform3D drive=new RotateTransform3D();
        bool person;double snout=.18;
        // Tips the whole body about one point: degrees for wind-up, release and recoil.
        void Drive(Point3D at,double wind,double strike,double hit){
            int[] v;double k=vitals.TryGetValue(figure,out v)&&v[4]==2?.35:1;
            drive=new RotateTransform3D(pitch,at);
            joints.Add(q=>pitch.Angle=(wind*q.wind+strike*q.strike+hit*q.hit)*k*(1-q.fall));
        }
        static bool Chain(Model3DGroup at,Model3DGroup find,ref Matrix3D m){
            if(at==find){m=at.Transform.Value;return true;}
            foreach(var child in at.Children){var g=child as Model3DGroup;if(g!=null&&Chain(g,find,ref m)){m.Append(at.Transform.Value);return true;}}
            return false;
        }
        // Where the mouth really is in a given pose, so breath leaves the jaws.
        public Point3D Muzzle(Beat q){
            Pose(q);return CurrentMuzzle();
        }
        public Point3D CurrentMuzzle(){
            var p=P(headAt.X,headAt.Y-(snout>.2?.035:0),headAt.Z+snout);var m=Matrix3D.Identity;
            return headSeat!=null&&Chain(root,headSeat.g,ref m)?m.Transform(p):root.Transform.Transform(p);
        }
        // Raised weapons no longer shrink the person who holds them.
        double Scale(double size){
            if(!person||headAt==new Point3D())return size;
            return Math.Max(size,Math.Min(.86/(headAt.Y+rise+.13),size*1.30));
        }

        // Plan, leg reach, shell height, build.
        static readonly Dictionary<int,string> swarm=new Dictionary<int,string>{
            {43,"flat 1.12 .62 1.00"},{45,"dome .96 1.05 1.06"},{46,"wasp 1 1 1"},{47,"plate 1.00 .95 1.00"},{48,"flea 1 1 1"},{68,"scorpion 1.0 .8 1.02"},
            {121,"spider 1.22 1 1.02"},{142,"spider .98 1.12 1.10"},{152,"mantis 1 1 1"},{153,"scorpion 1.1 1 .94"},{302,"dome .84 1.32 1.04"}
        };
        void Leg(Seat body,int s,int j,Point3D hip,Point3D knee,Point3D foot,double r,string top,string low){
            Bone(root,hip,new Vector3D(.25,1,.35*s),1.8*(j%2==0?1:-1),(j==0?-20:5)*s,(j==0?30:-11)*s,5*s,s*30,j);
            var ankle=knee+(foot-knee)*.72;ankle.X+=.012*s;
            Tube(top,1,hip.X,hip.Y,hip.Z,r*1.25,r*1.25,(hip.X+knee.X)/2,(hip.Y+knee.Y)/2+.018,(hip.Z+knee.Z)/2,r*1.35,r*1.2,knee.X,knee.Y,knee.Z,r*.85,r*.85);
            Egg(top,knee.X,knee.Y,knee.Z,r*1.12,r*1.12,r*1.12);
            Tube(low,1,knee.X,knee.Y,knee.Z,r*.90,r*.90,ankle.X,ankle.Y,ankle.Z,r*.58,r*.58,foot.X,foot.Y,foot.Z,r*.20,r*.20);
            for(int n=0;n<3;n++){var p=knee+(ankle-knee)*(.2+.27*n);Tube(top,1,p.X,p.Y,p.Z,r*.34,r*.34,p.X+.030*s,p.Y+.014,p.Z-.010,.001,.001);}
        }
        void BugHead(double x,double y,double z,double k,string plan){
            string eye=h==c?gold:h,trim=a==c?h:a;headAt=P(x,y,z);
            bool narrow=plan=="mantis"||plan=="wasp";
            Tube(c,1,x,y-.004*k,z-.055*k,.046*k,.046*k,x,y+.008*k,z,(narrow?.088:.076)*k,.064*k,x,y-.016*k,z+.050*k,.050*k,.046*k,x,y-(narrow?.060:.034)*k,z+.082*k,.022*k,.022*k);
            foreach(int s in both){
                double ex=(narrow?.078:.060)*k,er=(narrow?.040:.030)*k;
                Egg(ink,x+s*ex,y+.022*k,z+.008*k,er*1.06,er*1.18,er*1.12);Egg(eye,x+s*(ex+.007*k),y+.026*k,z+.014*k,er*.92,er*1.05,er*.98);Egg(bone,x+s*(ex+.022*k),y+.042*k,z+.032*k,.007*k,.007*k,.007*k);
                var skull=Here();Jaw(skull.g,P(x+s*.028*k,y-.036*k,z+.052*k),28*s,YAxis);
                Tube(trim,1,x+s*.028*k,y-.036*k,z+.052*k,.014*k,.014*k,x+s*.058*k,y-.054*k,z+.098*k,.012*k,.012*k,x+s*.020*k,y-.062*k,z+.140*k,.001,.001);
                Sit(skull);
                if(plan!="spider")Tube(ink,1,x+s*.026*k,y+.056*k,z+.026*k,.008*k,.008*k,x+s*.070*k,y+.150*k,z+.070*k,.006*k,.006*k,x+s*.150*k,y+.185*k,z+(plan=="flat"?-.10:.13)*k,.003,.003);
                else for(int j=0;j<2;j++)Egg(glow,x+s*(.020+.014*j)*k,y+(.054-.014*j)*k,z+(.034+.008*j)*k,.010*k,.010*k,.010*k);
                if(Has("feeler"))for(int j=0;j<6;j++){double t=j/5.0;Quill(h,a,P(x+s*(.045+.055*t)*k,y+(.11+.06*t)*k,z+(.05+.06*t)*k),P(x+s*(.095+.075*t)*k,y+(.10+.08*t)*k,z+(.04+.08*t)*k),.009,YAxis);}
            }
        }
        void Pincer(Seat core,int s,Point3D from,double k){
            var el=from+new Vector3D(.115*s,.030,.075)*k;var ha=from+new Vector3D(.105*s,.035,.200)*k;
            Bone(core.g,from,new Vector3D(1,.45*s,0),2.2*s,-34,24,10,20,s);var arm=Here();
            Tube(c,1,from.X,from.Y,from.Z,.030*k,.030*k,el.X,el.Y,el.Z,.030*k,.030*k,ha.X,ha.Y,ha.Z,.024*k,.024*k);
            Egg(h,ha.X,ha.Y,ha.Z+.045*k,.052*k,.044*k,.068*k);
            Tube(h,1,ha.X+.030*s*k,ha.Y,ha.Z+.080*k,.028*k,.026*k,ha.X+.044*s*k,ha.Y+.008,ha.Z+.150*k,.020*k,.018*k,ha.X+.002*s*k,ha.Y+.008,ha.Z+.215*k,.001,.001);
            Bone(arm.g,P(ha.X-.022*s*k,ha.Y,ha.Z+.080*k),YAxis,3*s,26*s,-14*s,10*s,20*s,.4);
            Tube(a==c?h:a,1,ha.X-.024*s*k,ha.Y,ha.Z+.075*k,.018*k,.018*k,ha.X-.042*s*k,ha.Y+.004,ha.Z+.135*k,.014*k,.014*k,ha.X-.010*s*k,ha.Y+.006,ha.Z+.195*k,.001,.001);
        }
        void Swarm(int id){
            var plan=swarm[id].Split(' ');string way=plan[0];Func<int,double> n=i=>double.Parse(plan[i],System.Globalization.CultureInfo.InvariantCulture);
            double reach=n(1),high=n(2),g=1.45*n(3)*bulk;string shell=a,low=a==c?ink:a;
            Bone(root,P(0,.33,-.04),new Vector3D(1,.3,0),1.8,-10,13,-11,22);var core=Here();trunkSeat=core;
            if(way=="mantis"){
                // Upright duellist: long thorax, folded scythes and four walking legs.
                Tube(c,1,0,.215,-.420,.012,.012,0,.260,-.340,.060*g,.058*g,0,.320,-.210,.080*g,.078*g,0,.370,-.080,.058*g,.056*g);
                for(int j=0;j<6;j++)Tube(h,1,0,.262+.017*j,-.330+.040*j,(.066+.011*Math.Sin(j*.55))*g,(.064+.011*Math.Sin(j*.55))*g,0,.267+.017*j,-.318+.040*j,(.067+.011*Math.Sin(j*.55))*g,(.065+.011*Math.Sin(j*.55))*g);
                foreach(int s in both)Sheet(shell,h,10,4,(u,v)=>P(s*(.006+.105*v*Math.Sin(Math.PI*Math.Min(1,.25+.62*u))),.430-.17*u-.05*v*v,-.055-.46*u),.008);
                Sit(core);Tube(c,1,0,.355,-.110,.060*g,.058*g,0,.470,-.015,.052*g,.050*g,0,.610,.035,.056*g,.052*g,0,.700,.055,.034*g,.032*g);
                for(int j=0;j<4;j++)Tube(a,.9,0,.455+.060*j,-.020+.018*j,.058*g,.056*g,0,.487+.060*j,-.010+.018*j,.050*g,.048*g);
                foreach(int s in both){
                    for(int j=0;j<2;j++)Leg(core,s,j,P(.055*s,.350,-.04-.12*j),P(.215*s,.470,.03-.24*j),P(.315*s,.006,.10-.42*j),.022,h,low);
                    Bone(core.g,P(.060*s,.610,.045),new Vector3D(1,.30*s,0),2.4*s,-52,40,12,20,s);var arm=Here();
                    Tube(c,1,.050*s,.610,.040,.028,.028,.150*s,.500,.110,.026,.026,.165*s,.610,.200,.022,.022);
                    Bone(arm.g,P(.165*s,.610,.200),X1,1.5*s,-26,66,-8,18,.7);
                    Edge("#E4ECFA",steel,P(.165*s,.605,.195),P(.150*s,.360,.360),new Vector3D(0,.024,.032),new Vector3D(.009,0,0),.55);
                    for(int j=0;j<4;j++)Rod(bone,P(.163*s,.560-.045*j,.215+.030*j),P(.160*s,.535-.045*j,.195+.030*j),.007,0,6);
                }
                Bone(core.g,P(0,.700,.055),new Vector3D(1,.5,0),3,-12,16,-18,24,.5);headSeat=Here();BugHead(0,.755,.085,1.20,way);
            }else if(way=="wasp"){
                // Hovering, with the sting curled forward under the body.
                Tube(c,1,0,.545,-.115,.022*g,.022*g,0,.540,-.190,.070*g,.070*g,0,.460,-.285,.088*g,.088*g,0,.330,-.300,.070*g,.070*g,0,.215,-.235,.040*g,.040*g,0,.150,-.160,.010,.010);
                Tube(steel,1,0,.160,-.170,.011,.011,0,.070,-.075,.001,.001);
                double[] ring={0,.525,-.215,.082,.082,0,.455,-.285,.090,.090,0,.385,-.302,.084,.084,0,.315,-.296,.070,.070,0,.255,-.264,.053,.053};
                for(int j=0;j<5;j++)Egg(ink,0,ring[5*j+1],ring[5*j+2],ring[5*j+3]*g*1.03,.018*g+.030*(j<1?1:.2),.020*g+.075*g*(j<1?.5:.95));
                Egg(c,0,.565,-.020,.088*g,.082*g,.098*g);for(int j=0;j<12;j++){double t=j*.5236;Quill(a,h,P(.060*g*Math.Cos(t),.565+.055*g*Math.Sin(t),.060),P(.092*g*Math.Cos(t),.565+.084*g*Math.Sin(t),.030),.018,new Vector3D(0,0,1));}
                Wings(core.g,.640,-.030,1.05);Sit(core);
                foreach(int s in both)for(int j=0;j<3;j++)Leg(core,s,j,P(.050*s,.510,.040-.055*j),P(.155*s,.430,.075-.085*j),P(.120*s,.205+.02*j,.030-.115*j),.015,h,low);
                Bone(core.g,P(0,.560,.075),new Vector3D(1,.4,0),3,-14,20,-18,24,.5);headSeat=Here();BugHead(0,.575,.145,1.12,way);
                Drive(P(0,.55,0),-14,24,-10);
            }else if(way=="scorpion"){
                // Low plated body, two pincers and a sting held over the back.
                Tube(c,1,0,.225,-.290,.052*g,.044*g,0,.245,-.180,.108*g,.074*g,0,.255,-.030,.122*g,.084*g,0,.250,.090,.080*g,.062*g);
                for(int j=0;j<6;j++)Tube(shell,.9,0,.262+.004*j,-.250+.056*j,(.085+.040*Math.Sin(.35+j*.45))*g,(.060+.020*Math.Sin(.35+j*.45))*g,0,.270+.004*j,-.212+.056*j,(.074+.036*Math.Sin(.35+j*.45))*g,(.054+.018*Math.Sin(.35+j*.45))*g);
                Bone(core.g,P(0,.24,-.27),X1,2.6,-22,46,-12,-40,.8);
                double[] t0={0,.250,-.300,0,.330,-.420,0,.480,-.470,0,.630,-.425,0,.725,-.310,0,.735,-.190};
                for(int j=0;j<5;j++){double r=(.050-.004*j)*g;Tube(j%2==0?c:shell,1,t0[3*j],t0[3*j+1],t0[3*j+2],r*.72,r*.72,0,(t0[3*j+1]+t0[3*j+4])/2,(t0[3*j+2]+t0[3*j+5])/2,r,r,0,t0[3*j+4],t0[3*j+5],r*.70,r*.70);}
                Egg(h,0,.725,-.170,.044*g,.044*g,.056*g);Tube(bone,1,0,.715,-.130,.022,.022,0,.690,-.050,.014,.014,0,.605,-.010,.001,.001);
                if(Has("spike"))foreach(int s in both)for(int j=0;j<4;j++)Tube(bone,1,s*.075*g,.300,-.200+.070*j,.016,.016,s*.115*g,.385,-.235+.070*j,.001,.001);
                foreach(int s in both){
                    for(int j=0;j<4;j++)Leg(core,s,j,P(.095*s,.235,.050-.080*j),P(.235*s*reach,.310,.085-.120*j),P(.330*s*reach,.006,.115-.150*j),.020,h,low);
                    Pincer(core,s,P(.085*s,.260,.100),1.20);
                }
                Bone(core.g,P(0,.250,.100),new Vector3D(1,.3,0),2,-8,12,-12,18,.5);headSeat=Here();BugHead(0,.270,.155,1.05,way);
            }else if(way=="flea"){
                // Tall, narrow and coiled over enormous jumping legs.
                Tube(c,1,0,.300,-.300,.040*g,.060*g,0,.390,-.230,.080*g,.135*g,0,.480,-.090,.090*g,.150*g,0,.500,.050,.070*g,.105*g,0,.470,.140,.044*g,.060*g);
                for(int j=0;j<7;j++)Sheet(j%2==0?shell:h,c,4,8,(u,v)=>{double t=(v-.5)*3.6,r=1.05+.05*u;return P(.086*g*r*Math.Sin(t),.410+.016*j+(.125-.006*Math.Abs(j-3))*g*r*Math.Cos(t)*.95,-.235+.050*j-.055*u);},.006);
                foreach(int s in both){
                    Leg(core,s,1,P(.070*s,.390,-.120),P(.215*s,.660,-.230),P(.255*s,.180,-.330),.034,h,h);
                    Tube(low,1,.255*s,.190,-.330,.018,.018,.265*s,.060,-.200,.014,.014,.270*s,.006,-.080,.004,.004);
                    for(int j=0;j<2;j++)Leg(core,s,j,P(.050*s,.410,.070-.070*j),P(.165*s,.420,.150-.110*j),P(.190*s,.006,.190-.150*j),.017,h,low);
                }
                Bone(core.g,P(0,.460,.135),new Vector3D(1,.3,0),2.4,-10,18,-14,24,.5);headSeat=Here();BugHead(0,.450,.200,.95,way);
                Tube(steel,1,0,.405,.255,.013,.013,0,.300,.290,.001,.001);Drive(P(0,0,-.10),9,-17,-6);
            }else if(way=="spider"){
                // Low body slung between high-arched legs.
                double by=.330*high;
                Tube(shell,1,0,by+.020,-.440,.020,.020,0,by+.050,-.350,.120*g,.112*g,0,by+.055,-.230,.142*g,.130*g,0,by+.010,-.110,.060*g,.052*g);
                for(int j=0;j<5;j++)Edge(j%2==0?h:bone,c,P(0,by+.175*g-.012*j*j*.6,-.180-.050*j),P(0,by+.185*g-.012*j*j*.6,-.235-.050*j),new Vector3D(.040-.005*j,0,0),new Vector3D(0,.012,0),.5);
                Egg(c,0,by,-.010,.098*g,.072*g,.105*g);
                if(Has("cannon"))ShoulderGun(0,by+.230,-.120);
                Sit(core);
                foreach(int s in both)for(int j=0;j<4;j++){double f=(1.5-j)*.17;Leg(core,s,j,P(.080*s,by,.050-.045*j),P(.235*s*reach,by+.260-.02*Math.Abs(j-1.5),.030+f*1.15),P(.400*s*reach,.006,.040+f*2.1),.020,h,low);}
                Bone(core.g,P(0,by,.080),new Vector3D(1,.3,0),2.2,-10,16,-14,24,.5);headSeat=Here();BugHead(0,by+.010,.140,1.10,way);
                foreach(int s in both)Tube(bone,1,.022*s,by-.030,.215,.018,.018,.030*s,by-.085,.245,.011,.011,.014*s,by-.150,.225,.001,.001);
                Drive(P(0,0,-.24),4,-15,-6);
            }else{
                // Beetles: flat runner, plated grub-back or round dome.
                double by=.235,top=.190*high*g,wide=(way=="flat"?.140:.150)*g,len=way=="flat"?.50:way=="plate"?.48:.40;
                Tube(c,1,0,by,-.10-len*.52,.030*g,.030*g,0,by,-.10-len*.25,wide*.84,.056*g,0,by,-.10+len*.18,wide*.80,.056*g,0,by+.004,.170,.060*g,.046*g);
                if(way=="plate")for(int j=0;j<7;j++){double w=Math.Sin(.55+j*.36);Sheet(j%2==0?shell:h,ink,4,12,(u,v)=>{double t=(v-.5)*3.0;return P(wide*w*1.04*Math.Sin(t),by+top*w*(1+.05*u)*Math.Cos(t),.120-.066*j-.085*u);},.009);}
                else foreach(int s in both)Sheet(shell,h,10,10,(u,v)=>{double w=Math.Pow(Math.Sin(Math.PI*Math.Min(1,.20+.77*v)),.7);return P(s*(.004+wide*1.06*Math.Sin(u*1.62)*w),by+.006+top*Math.Cos(u*1.60)*w,.060-len*.98*v);},.012);
                double hood=Math.Min(top,.205*g);Tube(c,.95,0,by+.020,.055,wide*.80,hood*.56,0,by+.024,.125,wide*.66,hood*.44,0,by+.018,.175,wide*.40,hood*.28);
                if(id==302)foreach(int s in both)for(int j=0;j<3;j++){double v=.24+.24*j,u=.55+.15*(j%2),w=Math.Pow(Math.Sin(Math.PI*Math.Min(1,.20+.77*v)),.7);Egg(gold,s*(.006+wide*1.09*Math.Sin(u*1.62)*w),by+.010+top*1.03*Math.Cos(u*1.60)*w,.060-len*.98*v,.024,.018,.024);}
                if(way=="flat")for(int s=-1;s<=1;s+=2)Tube(ink,1,.030*s,by,-.10-len*.50,.010,.010,.085*s,by+.02,-.10-len*.72,.001,.001);
                foreach(int s in both)for(int j=0;j<3;j++)Leg(core,s,j,P(wide*.62*s,by-.010,.095-.125*j),P((wide+.090)*s*reach,by+.075,.150-.175*j),P((wide+.150)*s*reach,.006,.185-.225*j),.024,h,low);
                Bone(core.g,P(0,by,.165),new Vector3D(1,.3,0),2.2,-10,17,-14,24,.5);headSeat=Here();BugHead(0,by+.012,.235,1.02,way);
                if(Has("beetle")){
                    Tube(h,1,0,by+.040,.255,.034,.034,0,by+.120,.380,.027,.027,0,by+.260,.450,.018,.018,0,by+.370,.400,.002,.002);
                    Sit(core);Tube(h,1,0,by+.120,.120,.034,.034,0,by+.250,.200,.026,.026,0,by+.340,.320,.016,.016,0,by+.330,.430,.002,.002);
                }
                Drive(P(0,0,-.26),5,-13,-5);
            }
            Body();
        }

        static readonly Dictionary<int,string> rexCrown=new Dictionary<int,string>{{11,"nose"},{29,"swept"},{44,"ram"},{70,"frill"},{71,"crown"},{183,"frill"},{190,"nose"}};
        // Torso pitch, torso turn, neck pitch, neck turn.
        double[] RexPose(){
            var all=new[]{new double[]{-17,-8,12,14},new double[]{9,10,-14,-16},new double[]{-6,-14,4,22},new double[]{3,14,-20,-8}};
            return all[(figure*5+figure/7)%4];
        }

        // Small personal details, chosen by type and die number, so relatives differ.
        void Gear(double W,bool robe,bool robot,bool stone,bool bones,bool large){
            int pick=(figure*11+figure/3)%4;var seat=Here();int[] v;bool chief=vitals.TryGetValue(figure,out v)&&v.Length>2&&v[2]>=40;
            string trim=h==c?a:h;
            if(robot){
                foreach(int s in both){
                    if(pick%2==0)Edge(trim,steel,P(.075*W*s,.800,-.070*W),P(.175*W*s,.990,-.150*W),new Vector3D(0,.020,.040),new Vector3D(.010,0,0),.6);
                    else{Tube(steel,.8,.052*W*s,.640,-.120*W,.030,.030,.052*W*s,.790,-.125*W,.034,.034);Egg(glow,.052*W*s,.622,-.120*W,.022,.018,.022);}
                }
                if(pick==1)Rod(steel,P(.060*W,.800,-.09*W),P(.075*W,1.060,-.12*W),.008,.004,6);
            }else if(robe){
                if(pick==0)for(int j=0;j<12;j++){double t=j*.5236;Egg(j%3==0?glow:gold,.105*W*Math.Sin(t),.795+.018*Math.Cos(t),.090*W*Math.Cos(t),.014,.014,.014);}
                else if(pick==1)foreach(int s in both)Tube(a,1,.050*W*s,.835,-.030,.030,.034,.115*W*s,.900,-.045,.026,.050,.150*W*s,.985,-.060,.004,.018);
                else if(pick==2){Tube("#6B4530",.75,-.105*W,.560,.020,.040,.026,-.105*W,.500,.020,.044,.030);Badge(-.105*W,.530,.052,.013);}
                else{Bone(seat.g,P(0,.70,0),YAxis,60,120,220,30,90);for(int j=0;j<3;j++){double t=j*2.094;Edge(glow,trim,P(.255*Math.Sin(t),.62+.05*j,.255*Math.Cos(t)),P(.255*Math.Sin(t),.72+.05*j,.255*Math.Cos(t)),new Vector3D(.022*Math.Cos(t),0,-.022*Math.Sin(t)),new Vector3D(.008*Math.Sin(t),0,.008*Math.Cos(t)),.5);}Sit(seat);}
            }else if(bones){
                if(pick<2)for(int j=0;j<3;j++){double x=(j-1)*.045;var p=P(x,.72+.03*(j%2),-.060);Rod("#7A5A3C",p,p+new Vector3D(x*1.2,.110,-.150),.006,.006,6);Quill(trim,a,p+new Vector3D(x,.085,-.115),p+new Vector3D(x*1.2,.125,-.170),.016,X1);}
                else Sheet(a,trim,8,6,(u,q)=>P((-.115+.23*u)*W,.815-.030*Math.Sin(u*3.1)-q*(.20+.07*Math.Abs(Math.Sin(u*9))),-.070-.050*q-.012*Math.Sin(u*12)),.006);
            }else if(stone||large){
                if(pick%2==0)for(int j=0;j<11;j++){double t=-.75+j*.15;Tube(j%2==0?steel:alloy,.8,.125*W*t,.800-.165*(t+.75)/1.5,.108*W-.020*t*t,.016,.012,.125*W*t+.010,.782-.165*(t+.75)/1.5,.110*W-.020*t*t,.016,.012);}
                else foreach(int s in both){Tube(trim,.7,.150*W*s,.800,-.005,.062*W,.070*W,.165*W*s,.850,-.005,.046*W,.052*W);Tube(bone,1,.170*W*s,.850,-.005,.020,.020,.205*W*s,.945,-.020,.001,.001);}
            }else if(Is("fiend","imp","beast")){
                if(pick==0)for(int j=0;j<5;j++)Tube(bone,1,0,.800-.050*j,-.060*W,.015,.017,0,.838-.050*j,-.125*W,.010,.011,0,.890-.050*j,-.160*W,.001,.001);
                else if(pick==1)for(int j=0;j<13;j++){double t=(j-6)*.32;Quill(j%2==0?trim:a,c,P(.095*W*Math.Sin(t),.815,-.010+.070*W*Math.Cos(t)),P(.170*W*Math.Sin(t),.735,-.015+.135*W*Math.Cos(t)),.026,new Vector3D(0,1,.4));}
                else if(pick==2)for(int j=0;j<7;j++){double t=(j-3)*.34;Tube(bone,1,.100*W*Math.Sin(t),.800-.045*Math.Cos(t),.092*W*Math.Cos(t),.010,.010,.106*W*Math.Sin(t),.745-.045*Math.Cos(t),.104*W*Math.Cos(t),.001,.001);}
                else foreach(int s in both)Tube(steel,.85,.142*W*s,.750,-.002,.052*W,.056*W,.152*W*s,.716,-.004,.050*W,.054*W);
            }else{
                if(pick==0){ // Half cloak on the shield-side shoulder.
                    Bone(seat.g,P(-.09*W,.82,-.02),X1,3,14,24,-8,12,.6);
                    Sheet(a==c?h:a,trim,8,6,(u,q)=>P((-.030-.150*u)*W-.020*q,.832-.030*u-.36*q,(-.060+.060*u)-.070*q-.012*Math.Sin(u*9)*q),.007);
                    Egg(gold,-.055*W,.815,.050,.018,.018,.012);Sit(seat);
                }else if(pick==1){Tube("#8A6A48",1,-.150*W,.700,-.115*W,.036,.036,.150*W,.700,-.115*W,.036,.036);foreach(int s in both)Tube(ink,1,.070*W*s,.700,-.115*W,.039,.039,.085*W*s,.700,-.115*W,.039,.039);}
                else if(pick==2)foreach(int s in both){Tube("#6B4530",.7,.088*W*s,.572,.035,.030,.022,.094*W*s,.520,.040,.034,.026);Egg(gold,.094*W*s,.548,.066,.009,.009,.006);}
                else for(int j=0;j<9;j++){double t=j/8.0;Tube("#6B4530",.7,(.105-.200*t)*W,.810-.225*t,(.060+.050*Math.Sin(t*3.1))*W,.017,.011,(.094-.200*t)*W,.798-.225*t,(.062+.050*Math.Sin(t*3.1))*W,.017,.011);}
            }
            if(chief&&!robot&&!bones)for(int j=-2;j<=2;j++)Edge(gold,brass,P(.030*j*W,.835,-.085*W),P(.075*j*W,1.03-.030*Math.Abs(j),-.150*W),new Vector3D(.014,0,0),new Vector3D(0,.004,.008),.4);
            Sit(seat);
        }
    }
}
