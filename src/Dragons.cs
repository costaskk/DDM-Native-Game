using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Ten dragons that do not fit the shared plans in Stances.cs: the young, the
// many-headed, the serpents and one brute. Original designs from type, traits
// and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> elders=new HashSet<int>{4,65,96,113,146,163,182,274,289,316};
        int extra=920;
        void Elder(int id){
            switch(id){
            case 4:Hatchling();break;
            case 96:Whelp();break;
            case 274:SpringDragon();break;
            case 113:Tortoise();break;
            case 182:Burrower();break;
            case 289:FiveCrowns();break;
            case 316:Brute();break;
            case 65:HoodedSerpent();break;
            case 146:StormSpiral();break;
            case 163:LyreSerpent();break;
            }
            Body();
        }
        static Vector3D Rise(double[] path,double t,Vector3D hint){
            var q=Along(path,t-.03);var r=Along(path,t+.03);var run=new Vector3D(r[0]-q[0],r[1]-q[1],r[2]-q[2]);run.Normalize();
            var up=hint-run*Vector3D.DotProduct(hint,run);if(up.Length<.05)up=new Vector3D(0,0,-1);up.Normalize();return up;
        }
        void Ridge(double[] path,double from,double to,int n,double tall,string light,string dark,Func<double,Vector3D> hint){
            for(int j=0;j<n;j++){
                double t=from+(to-from)*j/Math.Max(1,n-1.0);var q=Along(path,t);var r=Along(path,Math.Min(1,t+.02));var o=Along(path,Math.Max(0,t-.02));
                var run=new Vector3D(r[0]-o[0],r[1]-o[1],r[2]-o[2]);run.Normalize();var up=Rise(path,t,hint(t));var side=Vector3D.CrossProduct(run,up);
                var p=P(q[0],q[1],q[2])+up*(q[4]*.82);double k=.55+q[4]*8;
                Edge(light,dark,p,p+up*(tall*k)-run*(tall*.45*k),run*(tall*.36*k),side*.007,.25);
            }
        }
        void Plates(double[] path,double from,double to,int n,string color,Func<double,Vector3D> hint){
            for(int j=0;j<n;j++){
                double t=from+(to-from)*j/Math.Max(1,n-1.0);var q=Along(path,t);var up=Rise(path,t,hint(t));var p=P(q[0],q[1],q[2])-up*(q[4]*.72);
                Egg(color,p.X,p.Y,p.Z,q[3]*.74,.020+q[4]*.12,.020+q[4]*.12);
            }
        }
        // Limb through hip, knee, hock and foot, ending in claws on the ground.
        void Leg(Model3DGroup parent,int s,double r,double lag,params double[] q){
            Bone(parent,P(q[0]*s,q[1],q[2]),X1,.7*s,6*s,-12*s,7,24,lag);
            Tube(c,1,q[0]*s,q[1],q[2],r*1.25,r*1.65,(q[0]+q[3])*.5*s+.012*s,(q[1]+q[4])*.5,(q[2]+q[5])*.5,r*1.20,r*1.45,q[3]*s,q[4],q[5],r*.78,r*.88);
            Tube(c,1,q[3]*s,q[4],q[5],r*.80,r*.90,q[6]*s,q[7],q[8],r*.58,r*.66,q[9]*s,q[10],q[11],r*.80,r*.58);
            Claws(q[9]*s,q[10],q[11]+.008,r*19,bone,s);
        }
        void Span(Model3DGroup core,int s,Point3D at,double size,double roll,double sweep,string arm,string web,string horn,bool torn){
            var hinge=Group();hinge.Transform=new Transform3DGroup{Children={new RotateTransform3D(new AxisAngleRotation3D(Z1,roll*s),at),new RotateTransform3D(new AxisAngleRotation3D(YAxis,sweep*s),at)}};
            core.Children.Add(hinge);WebWing(hinge,s,at,arm,web,horn,size,torn);
        }
        // One neck with its own head, crown and rhythm. Yaw and pitch turn only the head.
        Seat Neck(Model3DGroup core,double[] neck,double k,string hide,string belly,string horn,string web,string crown,string eye,double yaw,double pitch,double lag,bool young=false,int horns=0,double swing=1){
            int e=neck.Length-5;
            Bone(core,P(neck[0],neck[1],neck[2]),new Vector3D(1,.30*Math.Sign(neck[e]+.001),0),2.6,-21*swing,28*swing,-18,33,lag);var stem=Here();
            Tube(hide,1,neck);if(figure==138)ChainCollar(stem.g);
            Ridge(neck,.12,.88,6,.030,horn,web,t=>new Vector3D(0,.4,-1));if(figure==213||figure==178){
                for(int i=0;i<5;i++){
                    var a=Along(neck,.12+.154*i);var b=Along(neck,.255+.154*i);
                    var p=P(a[0],a[1],a[2]);var q=P(b[0],b[1],b[2]);
                    Rod(hide,p,q,.084-i*.004,.077-i*.004,8);
                    Loop(web,q,q-p,.074-i*.004,.004,12);
                }
            }else Plates(neck,.10,.90,8,belly,t=>new Vector3D(0,.4,-1));
            var end=P(neck[e],neck[e+1],neck[e+2]);
            var turn=Group();turn.Transform=new Transform3DGroup{Children={new RotateTransform3D(new AxisAngleRotation3D(X1,pitch),end),new RotateTransform3D(new AxisAngleRotation3D(YAxis,yaw),end)}};stem.g.Children.Add(turn);
            In(turn,extra++);
            Bone(turn,end,X1,1.6,7,-26*swing,-10,12,lag+.7); // The head stays on its target while the neck lunges.
            double x=end.X,y=end.Y+.010*k,z=end.Z+.062*k;
            if(figure==138||figure==178||figure==213){
                headAt=P(x,y,z);headSeat=Here();snout=figure==213?.217:.246;
                if(figure==138)PetHead(headAt);else SteelDragon(headAt,figure==213);
                return headSeat;
            }
            DrakeHead(x,y,z,k,hide,belly,horn,eye,young,horns);if(crown!="")Antlers(crown,x,y,z,k,horn,web);
            headAt=P(x,y,z);headSeat=Here();snout=.24*k;return headSeat;
        }
        void Stones(double r,int n,int seed){
            var rnd=new Random(seed);
            for(int j=0;j<n;j++){double t=j*6.2832/n+rnd.NextDouble()*.25,q=.030+.030*rnd.NextDouble(),u=r*(.92+.16*rnd.NextDouble());Tube(j%3==0?"#8C7458":"#5E4C3E",.55,u*Math.Sin(t),-.004,u*Math.Cos(t),q*1.25,q*1.15,u*.94*Math.Sin(t),q*1.35,u*.94*Math.Cos(t),q*.75,q*.70);}
        }

        // #4: still in the egg. The shell rocks when it lunges.
        void Hatchling(){
            string hide=c,belly=a,wing=h,shell="#EFE4CC",mark=h;
            Bone(root,P(0,0,0),new Vector3D(.3,0,1),2.4,-3,3,6,-20);var egg=Here();
            Func<double,double> wide=v=>.228*Math.Sqrt(Math.Max(.03,1-Math.Pow((v-.205)/.212,2)));
            Sheet(shell,"#CDBE9E",12,40,(u,v)=>{double q=u*40,y=v*(.285+.050*(((int)(q+.5))%2==0?1:-1)*v+.024*Math.Sin(u*18.85)*v),t=-u*6.28319,r=wide(y);return P(r*Math.Sin(t),y,r*Math.Cos(t));},.012);
            for(int j=0;j<13;j++){double t=j*2.4,y=.07+.016*(j%10),r=wide(y);Egg(mark,r*Math.Sin(t),y,r*Math.Cos(t),.020+.010*(j%3)*Math.Abs(Math.Cos(t)),.020+.006*(j%2),.020+.010*(j%3)*Math.Abs(Math.Sin(t)));}
            // Tail has kicked its own hole in the side.
            Bone(egg.g,P(-.17,.12,.04),YAxis,9,-14,22,-8,12,1);
            Tube(hide,1,-.15,.12,.02,.046,.046,-.245,.10,.07,.038,.038,-.275,.065,.17,.028,.028,-.200,.060,.250,.018,.018,-.130,.110,.265,.010,.010);
            Edge(h,hide,P(-.130,.108,.265),P(-.075,.185,.262),new Vector3D(.028,.010,0),new Vector3D(0,0,.010),.4);
            foreach(int s in both)for(int j=0;j<3;j++)Rod(shell,P(-.215+.012*j,.145-.045*j,.055+.02*s),P(-.255,.150-.045*j,.065+.045*s),.014,0,5);
            Bone(egg.g,P(0,.18,0),new Vector3D(1,.25,0),2.4,16,-10,-12,24,.6);var core=Here();trunkSeat=core;
            Tube(hide,1,0,.12,0,.150,.140,0,.27,.004,.142,.130,0,.38,.010,.112,.104,0,.46,.018,.084,.080);
            for(int j=0;j<5;j++)Egg(belly,0,.27+.045*j,.088-.012*j,.088-.010*j,.027,.058);
            foreach(int s in both){
                Bone(core.g,P(.10*s,.37,.05),X1,3*s,-20,34,12,20,s);
                Tube(hide,1,.095*s,.375,.04,.040,.044,.165*s,.350,.115,.036,.036,.150*s,.325,.205,.036,.030);
                for(int j=-1;j<=1;j++){Egg(hide,.150*s+.024*j,.318,.226,.015,.017,.018);Rod(bone,P(.150*s+.024*j,.314,.236),P(.150*s+.026*j,.288,.256),.010,0,7);}
                Span(core.g,s,P(.075*s,.395,-.070),.46,-10,8,hide,wing,bone,false);
            }
            var head=Neck(core.g,new[]{0,.42,.010,.078,.076,0,.50,.020,.066,.066,0,.565,.030,.062,.062},1.86,hide,belly,bone,wing,"","#36A8E0",0,-4,.9,true,1,.6);
            // A piece of shell came along as a hat.
            double x=headAt.X,y0=headAt.Y+.098,z=headAt.Z-.045;
            Sheet(shell,"#CDBE9E",6,24,(u,v)=>{double t=-u*6.28319,r=.112*Math.Cos(v*1.5),dip=(((int)(u*24+.5))%2==0?.022:-.014)*(1-v);return P(x+.018+r*Math.Sin(t),y0-dip+.092*Math.Sin(v*1.5)+.25*r*Math.Sin(t),z+r*Math.Cos(t));},.010);
            Egg(mark,x+.055,y0+.075,z+.055,.022,.016,.022);
            Sit(head);foreach(int s in both)Quill(wing,hide,P(x+.105*s,headAt.Y+.02,headAt.Z-.03),P(x+.225*s,headAt.Y+.075,headAt.Z-.10),.044,new Vector3D(0,.6,1));
            chestAt=P(0,.36,.13);Drive(P(0,0,.02),-10,17,-12);
        }

        // #96: a wingless pup in a play bow, rump up and tail wagging.
        void Whelp(){
            string hide=c,belly=a,fan=h;
            double[] body={0,.335,-.270,.080,.084,0,.345,-.195,.122,.124,0,.300,-.070,.122,.120,0,.235,.055,.116,.108,0,.215,.140,.088,.082};
            double[] tail={0,.365,-.265,.070,.070,.02,.450,-.350,.056,.056,.05,.565,-.385,.045,.045,.03,.680,-.350,.034,.034,-.03,.755,-.275,.022,.022};
            Bone(root,P(0,.36,-.26),new Vector3D(0,.35,1),17,-26,30,-10,30,.4);
            Tube(hide,1,tail);Ridge(tail,.08,.86,6,.030,fan,belly,t=>new Vector3D(0,.3,-1));
            for(int j=-2;j<=2;j++)Quill(j%2==0?fan:belly,hide,P(-.025,.745,-.285),P(-.055+.070*j,.900-.020*j*j,-.215),.040,new Vector3D(0,.2,1));
            foreach(int s in both)Leg(root,s,.052,s,.085,.330,-.185,.125,.215,-.125,.125,.120,-.215,.125,.032,-.180);
            Bone(root,P(0,.33,-.18),X1,1.4,-7,9,-9,12);var core=Here();trunkSeat=core;
            Tube(hide,1,body);Plates(body,.12,.92,9,belly,t=>YAxis);
            for(int j=0;j<5;j++){var q=Along(body,.10+.19*j);Tube(fan,1,0,q[1]+q[4]*.85,q[2],.022,.032,0,q[1]+q[4]+.038,q[2]-.012,.013,.022,0,q[1]+q[4]+.060,q[2]-.028,.002,.004);}
            foreach(int s in both)for(int j=0;j<4;j++){var q=Along(body,.16+.20*j);Egg(fan,q[3]*.88*s,q[1]+.030,q[2],.024,.024,.030);}
            foreach(int s in both)Leg(core.g,s,.044,s+1,.090,.215,.095,.140,.130,.100,.140,.058,.185,.135,.030,.265);
            var head=Neck(core.g,new[]{0,.225,.110,.080,.076,0,.262,.165,.068,.068,0,.300,.200,.064,.064},1.70,hide,belly,belly,fan,"","#E8A02E",0,-9,.6,true,1,.7);
            double x=headAt.X,y=headAt.Y,z=headAt.Z;
            foreach(int s in both){
                Quill(hide,belly,P(x+.095*s,y+.055,z-.045),P(x+.245*s,y+.170,z-.150),.062,new Vector3D(0,.4,1));
                Quill(belly,belly,P(x+.108*s,y+.060,z-.030),P(x+.220*s,y+.145,z-.120),.036,new Vector3D(0,.4,1));
                Egg(fan,x+.088*s,y-.018,z+.105,.020,.016,.018);
            }
            Sheet("#D9576B","#B23C52",6,4,(u,v)=>P(x+(u-.5)*.040*(1-.4*v*v),y-.060-.055*v*v,z+.200+.060*v),.006);
            Sit(head);chestAt=P(0,.21,.21);Drive(P(0,0,-.18),6,-16,-7);
        }

        // #274: comic dragon that bounces on its own tail.
        void SpringDragon(){
            string hide=c,belly=a,dark=h,white="#FFFFFF";
            var coil=new List<double>();for(int i=0;i<=24;i++){double t=i/24.0,q=t*18.85+.6,r=.165-.055*t;coil.AddRange(new[]{r*Math.Sin(q),.030+.275*t,r*Math.Cos(q),.031+.010*t,.031+.010*t});}
            Bone(root,P(0,0,0),new Vector3D(.4,0,1),2.8,-5,5,7,20);var spring=Here();
            Tube(hide,1,coil.ToArray());Edge(dark,hide,P(coil[0],.03,coil[2]),P(coil[0]+.150,.055,coil[2]+.090),new Vector3D(-.03,0,.05),new Vector3D(0,.016,0),.45);
            Bone(spring.g,P(0,.29,0),new Vector3D(1,.2,0),3,-15,14,-14,20,.5);var core=Here();trunkSeat=core;
            Egg(hide,0,.420,0,.150,.165,.135);Egg(belly,0,.405,.040,.112,.132,.108);
            for(int j=0;j<4;j++)Tube(hide,1,-.052,.342+.042*j,.121,.004,.004,0,.337+.042*j,.139-.004*Math.Abs(j-1.5),.004,.004,.052,.342+.042*j,.121,.004,.004);
            foreach(int s in both){
                Bone(core.g,P(.075*s,.30,.03),X1,5*s,18,-30,10,20,s);
                Tube(hide,1,.075*s,.310,.030,.036,.036,.110*s,.235,.060,.028,.028);Egg(hide,.120*s,.210,.095,.046,.034,.070);for(int j=-1;j<=1;j++)Egg(bone,.120*s+.026*j,.202,.158,.013,.014,.014);
                bool wave=s>0;
                // Rubber arms: one on the hip, one waving.
                Bone(core.g,P(.120*s,.500,.02),wave?Z1:X1,wave?11:2,wave?-30:15,wave?46:-40,12,20,s);
                if(wave)Tube(hide,1,.115,.500,.010,.028,.028,.215,.480,.030,.023,.023,.285,.560,.050,.022,.022,.300,.665,.065,.022,.022);
                else Tube(hide,1,-.115,.500,.010,.028,.028,-.235,.485,.010,.023,.023,-.255,.400,.045,.022,.022,-.165,.365,.085,.022,.022);
                double hx=wave?.302:-.160,hy=wave?.705:.360,hz=wave?.070:.098;Egg(white,hx,hy,hz,.050,.052,.036);
                for(int j=0;j<3;j++){double q=wave?-.5+.5*j:0;if(wave)Tube(white,1,hx,hy+.02,hz,.020,.020,hx+.055*Math.Sin(q),hy+.085*Math.Cos(q),hz,.018,.018);else Tube(white,1,hx,hy+.022-.022*j,hz,.016,.016,hx+.045,hy+.022-.022*j,hz+.014,.014,.014);}
                Tube(white,1,hx-.02*s,hy-.01,hz,.018,.018,hx-.065*(wave?1:-.2),hy+.022,hz+.012,.015,.015);
                Span(core.g,s,P(.080*s,.490,-.090),.50,-6,10,hide,dark,bone,false);
            }
            Bone(core.g,P(0,.555,.01),new Vector3D(1,.3,0),3.4,-9,-14,-19,26,1);var head=Here();headSeat=head;
            Tube(hide,1,0,.530,0,.062,.060,0,.600,.010,.056,.056);
            double y=.745;headAt=P(0,y-.02,.120);snout=.18;
            Egg(hide,0,y+.030,-.020,.185,.165,.160);Egg(hide,0,y-.055,.110,.190,.090,.135);
            Jaw(head.g,P(0,y-.066,.070),31);
            Egg(hide,0,y-.113,.134,.172,.051,.114);
            Egg("#7F233E",0,y-.088,.156,.154,.038,.092);
            Egg("#F7768C",0,y-.069,.187,.091,.022,.059);
            for(int j=-4;j<=4;j++)Egg(teeth,j*.027,y-.092,.24-.003*j*j,.012,.017,.012);
            Sit(head);
            // Grin, cheeks and nostrils.
            Tube(ink,1,-.165,y-.045,.165,.012,.022,-.110,y-.085,.222,.012,.030,0,y-.100,.246,.012,.034,.110,y-.085,.222,.012,.030,.165,y-.045,.165,.012,.022);
            for(int j=-4;j<=4;j++){double q=j*.17,tx=.180*Math.Sin(q);Egg(teeth,tx,y-.098+.030*q*q*2.2,.118+.140*Math.Cos(q),.0155,.023,.012);}
            foreach(int s in both){
                for(int n=0;n<3;n++)Fin(hide,dark,P(.138*s,y+.067-n*.052,-.015),P((.26-.014*n)*s,y+.128-n*.081,-.135),.043,.026);
                Rod(dark,P(.014*s,y+.135,.146),P(.140*s,y+.192,.105),.012,.004);
                Egg(hide,.045*s,y-.010,.225,.034,.024,.026);Egg(ink,.046*s,y-.006,.249,.011,.009,.007);Egg("#E98BA0",.165*s,y-.070,.135,.030,.022,.032);
                Egg(white,.070*s,y+.110,.085,.066,.096,.056);Egg("#3C6FD0",.062*s,y+.100,.130,.034,.054,.020);Egg(ink,.058*s,y+.098,.144,.018,.034,.012);Egg(white,.070*s,y+.122,.152,.010,.014,.007);
                Tube(hide,1,.010*s,y+.150,.128,.016,.014,.070*s,y+.182,.142,.022,.016,.140*s,y+.205,.088,.012,.012);
                Tube(bone,1,.115*s,y+.150,-.040,.036,.036,.200*s,y+.215,-.060,.029,.029,.250*s,y+.315,-.050,.018,.018,.215*s,y+.390,-.030,.002,.002);
                Sheet(dark,belly,6,6,(u,v)=>P(s*(.165+.155*u),y+.030+(.060-.150*v)*(.35+.75*u),-.040-.080*u+.012*Math.Cos(v*14)*u),.007);
            }
            for(int j=0;j<4;j++)Edge(dark,hide,P(0,y+.180-.050*j,-.030-.050*j),P(0,y+.290-.075*j,-.085-.075*j),new Vector3D(0,.012,.038),new Vector3D(.012,0,0),.4);
            chestAt=P(0,.42,.15);Drive(P(0,0,0),-9,13,-13);
            Sit(head);
        }

        // #113: a low armoured body that three heads take turns to guard.
        void Tortoise(){
            string hide=c,belly=a,plate=h,horn=bone,rim=Dim(h,.62);
            double[] tail={0,.200,-.285,.085,.075,.04,.150,-.390,.060,.054,.13,.095,-.450,.043,.040,.24,.080,-.430,.030,.030,.32,.095,-.350,.020,.020};
            Bone(root,P(0,.2,-.28),YAxis,8,-14,24,-10,20,1);Tube(hide,1,tail);Ridge(tail,.1,.8,5,.034,horn,plate,t=>YAxis);TailTip("club",Along(tail,1),new Vector3D(.5,.1,.8),horn,plate);
            foreach(int s in both)Leg(root,s,.060,s,.155,.225,-.185,.235,.160,-.150,.225,.090,-.210,.230,.034,-.170);
            Bone(root,P(0,.2,-.10),X1,1,-4,7,-7,12);var core=Here();trunkSeat=core;
            Tube(hide,1,0,.185,-.310,.090,.070,0,.225,-.200,.185,.110,0,.235,-.020,.215,.120,0,.255,.130,.165,.115,0,.285,.200,.105,.090);
            for(int j=0;j<6;j++)Egg(belly,0,.215-.015*Math.Sin(j*.6),.225-.050*j,.095,.075,.030);
            foreach(int s in both)Leg(core.g,s,.058,s+1,.150,.245,.090,.245,.180,.110,.240,.095,.075,.245,.034,.125);
            // Domed shield of overlapping scutes.
            Func<double,double,double,Point3D> dome=(t,p,o)=>P((.250+o)*Math.Sin(p)*Math.Sin(t),.235+(.215+o)*Math.Cos(p),-.055+(.280+o)*Math.Sin(p)*Math.Cos(t));
            Sheet(rim,rim,10,28,(u,v)=>dome(-u*6.28319,.05+1.52*v,-.012),.010);
            for(int r=0;r<3;r++){int n=new[]{1,6,11}[r];for(int j=0;j<n;j++){
                double t=j*6.28319/n+(r==2?.28:0),p=r==0?0:.18+.50*r;var at=dome(t,p,0);var tip=dome(t,p,r==2?.050:.085);
                double ht=r==0?3.14159:3.14159/n*.93,p0=r==0?0:p-.235,p1=r==0?.40:p+.235;
                Sheet(j%2==0||r==0?plate:Dim(h,.80),rim,6,r==0?18:6,(u,v)=>{double du=r==0?1:1-Math.Pow(Math.Abs(u-.5)*2,4),dv=r==0?1-Math.Pow(v,4):1-Math.Pow(Math.Abs(v-.5)*2,4);return dome(t-(u-.5)*2*ht,p0+(p1-p0)*v,.004+.030*du*dv);},.006);
                var axis=tip-at;var side=Vector3D.CrossProduct(axis,X1);if(side.Length<1e-6)side=Z1;side.Normalize();Tube(horn,1,at.X+axis.X*.30,at.Y+axis.Y*.30,at.Z+axis.Z*.30,.022,.022,at.X+axis.X*.85,at.Y+axis.Y*.85,at.Z+axis.Z*.85,.013,.013,tip.X+axis.X*.25,tip.Y+axis.Y*.25-.004,tip.Z+axis.Z*.25,.001,.001);
            }}
            foreach(int s in both)Neck(core.g,new[]{.075*s,.275,.140,.066,.064,.165*s,.300,.235,.054,.054,.250*s,.395,.270,.045,.046,.275*s,.480,.265,.042,.042,.272*s,.530,.300,.042,.042},.98,s<0?Dim(c,.78):Dim(c,1.22),belly,horn,plate,s<0?"nose":"swept",gold,24*s,0,1.2+s,false,0,.8);
            Neck(core.g,new[]{0,.305,.150,.080,.078,-.012,.420,.250,.062,.064,.012,.560,.240,.052,.054,.010,.680,.200,.048,.048,0,.745,.235,.046,.046},1.16,hide,belly,horn,plate,"crown",gold,0,4,.3);
            chestAt=P(0,.27,.22);Drive(P(0,0,-.20),4,-9,-5);
        }

        // #182: undead twins sharing one rotten body, breaking out of the ground.
        void Burrower(){
            string hide=c,belly=a,web=h,horn=bone,soil="#5E4C3E";
            Tube(soil,.8,0,-.010,-.01,.225,.215,0,.045,-.01,.175,.165,0,.080,-.01,.110,.100);Stones(.200,13,182);
            // The tail surfaces again behind.
            double[] tail={.02,-.02,-.215,.058,.058,.05,.130,-.270,.050,.050,.13,.230,-.275,.038,.038,.215,.230,-.240,.026,.026,.255,.140,-.205,.014,.014};
            Bone(root,P(.02,0,-.215),Z1,6,-10,18,-8,-20,.8);Tube(hide,1,tail);Ridge(tail,.08,.85,6,.034,horn,web,t=>new Vector3D(.3,1,-.2));TailTip("barb",Along(tail,1),new Vector3D(.35,-.9,.2),horn,web);
            foreach(int s in both){
                // Shovel claws drag it forward.
                Bone(root,P(.125*s,.275,.03),X1,1.2*s,-10,20,8,16,s);
                Tube(hide,1,.095*s,.285,.010,.054,.062,.200*s,.255,.050,.048,.052,.255*s,.165,.110,.036,.038);
                Tube(hide,1,.255*s,.170,.105,.036,.038,.265*s,.095,.180,.036,.034,.262*s,.055,.220,.050,.028);Egg(bone,.262*s,.168,.112,.030,.030,.030);
                for(int j=-1;j<=2;j++)Tube(horn,1,.262*s+.028*(j-.5),.052,.232,.017,.017,.262*s+.042*(j-.5),.066,.290,.015,.013,.262*s+.048*(j-.5),.030,.350,.001,.001);
            }
            Bone(root,P(0,.04,0),new Vector3D(1,.25,0),1.8,-9,13,-12,18);var core=Here();trunkSeat=core;
            Tube(Dim(c,.45),1,0,.020,-.010,.110,.105,0,.150,-.010,.098,.092,0,.270,.005,.106,.092,0,.350,.010,.090,.080);
            Tube(hide,1,0,.030,-.045,.128,.090,0,.150,-.050,.118,.078,0,.270,-.035,.128,.080,0,.360,-.010,.122,.094,0,.405,.005,.080,.072);
            foreach(int s in both)for(int j=0;j<4;j++){double y=.120+.055*j,w=.112+.006*j;Tube(bone,1,w*.95*s,y+.018,-.020,.012,.013,w*s,y+.008,.040,.013,.013,w*.62*s,y-.004,.092,.012,.012,.018*s,y-.012,.106,.009,.009);}
            Tube(bone,1,0,.100,.108,.011,.011,0,.330,.100,.013,.013);Egg(glow,0,.225,.050,.034,.044,.026);
            for(int j=0;j<5;j++)Edge(horn,web,P(0,.110+.060*j,-.110),P(0,.150+.065*j,-.185),new Vector3D(0,.022,0),new Vector3D(.008,0,0),.25);
            // Two necks wind once around each other before they part.
            foreach(int s in both){
                string face=s<0?hide:Dim(c,.74);
                Neck(core.g,new[]{.052*s,.365,.0,.058,.058,.066*s,.445,.050,.050,.050,-.050*s,.535,.010*s+.02,.045,.045,-.040*s,.625,-.045*s,.043,.043,.115*s,.700,-.010,.041,.041,.165*s,.755,.040,.040,.040},1.12,face,belly,horn,web,s<0?"swept":"ram",s<0?gold:"#FF7A5A",15*s,2,s<0?.2:1.6);
                if(s>0){double x=headAt.X,y=headAt.Y,z=headAt.Z;Tube(bone,.92,x,y+.044,z-.02,.066,.044,x,y+.036,z+.07,.060,.036,x,y+.016,z+.18,.038,.024,x,y+.008,z+.235,.026,.018);}
            }
            chestAt=P(0,.27,.10);Drive(P(0,0,0),-8,12,-10);
        }

        // #289: a seated giant. Each head wears its own crown.
        void FiveCrowns(){
            string hide="#252238",belly="#B89944",web="#20182E",horn="#E7C467";double g=1.10;
            double[] tail={0,.110,-.250,.098,.092,-.10,.060,-.360,.070,.064,-.28,.050,-.330,.052,.050,-.40,.048,-.170,.038,.038,-.39,.052,.020,.026,.026,-.29,.085,.150,.014,.014};
            Bone(root,P(0,.12,-.25),YAxis,5,-9,16,-7,16,1.2);Tube(hide,1,tail);Ridge(tail,.08,.9,9,.034,horn,web,t=>YAxis);TailTip("blade",Along(tail,1),new Vector3D(.8,.35,.6),horn,web);
            foreach(int s in both){
                Bone(root,P(.13*s,.19,-.14),X1,.5*s,4*s,-8*s,6,26);
                Tube(hide,1,.100*s,.190,-.190,.082*g,.110*g,.180*s,.215,-.070,.094*g,.110*g,.215*s,.170,.045,.058*g,.064*g);
                Tube(hide,1,.215*s,.172,.040,.050*g,.054*g,.228*s,.090,-.030,.040*g,.042*g,.228*s,.034,.030,.044*g,.030*g);Claws(.228*s,.026,.045,1.30*g,bone,s);
            }
            Bone(root,P(0,.17,-.14),new Vector3D(1,.2,0),1,-6,10,-10,13);var core=Here();trunkSeat=core;
            double[] body={0,.115,-.220,.110,.105,0,.225,-.190,.165,.150,0,.360,-.110,.160,.150,0,.485,-.010,.165,.142,0,.575,.030,.150,.115,0,.625,.030,.110,.085};
            Tube(hide,1,body);Plates(body,.18,.94,14,belly,t=>new Vector3D(0,.35,-1));Ridge(body,.10,.75,6,.040,horn,web,t=>new Vector3D(0,.4,-1));
            foreach(int s in both){
                Bone(core.g,P(.135*s,.490,.030),X1,.9*s,16,-30,11,18,s);
                Tube(hide,1,.120*s,.510,.010,.060,.074,.180*s,.390,.060,.054,.062,.180*s,.265,.125,.038,.042);
                Tube(hide,1,.180*s,.270,.122,.038,.042,.165*s,.150,.165,.032,.035,.160*s,.034,.170,.040,.028);Claws(.160*s,.026,.180,1.15*g,bone,s);
                for(int j=0;j<3;j++)Edge(horn,web,P((.150+.012*j)*s,.555-.055*j,.02),P((.235+.012*j)*s,.620-.075*j,-.020),new Vector3D(0,.010,.022),new Vector3D(.010,-.006,0),.3);
                Span(core.g,s,P(.085*s,.510,-.085),1.16,-18,-4,hide,web,horn,false);
            }
            string[] crowns={"frill","antler","crown","ram","nose"};
            int[] order={0,4,1,3,2};
            foreach(int j in order){
                double t=j-2,v=Math.Abs(t),x=.165*t,y=v==0?.965:v==1?.880:.690,z=v==0?.070:v==1?.110:.190,r=v==0?1.08:v==1?.96:.92;string face=new[]{"#C34322","#3859B3","#292536","#CAC8E6","#B98A25"}[j];
                Neck(core.g,new[]{.060*t,.590,.020,.060*r,.060*r,x*.62,.590+(y-.59)*.30,.050+.030*v,.050*r,.050*r,x*1.02,.590+(y-.59)*.62,z*.45,.043*r,.044*r,x*1.08,.590+(y-.59)*.88,z*.62,.040*r,.041*r,x*1.10,y,z,.039*r,.039*r},1.04*r,face,belly,horn,web,crowns[j],v==2?"#FF7A5A":gold,15*t,v==0?2:-2,j*1.3,false,0,.75);
            }
            chestAt=P(0,.45,.14);Drive(P(0,0,-.10),-6,9,-7);
        }

        // #316: a knuckle-walking brute with one burning fist raised.
        void Brute(){
            string hide=c,belly=a,web=h,horn=bone,hot="#FF9A3D",dark=Dim(c,.58);
            double[] tail={0,.290,-.215,.078,.076,.05,.190,-.330,.058,.056,.16,.100,-.390,.043,.042,.29,.075,-.330,.031,.031,.36,.120,-.215,.020,.020,.34,.200,-.150,.011,.011};
            Bone(root,P(0,.29,-.21),YAxis,7,-15,26,-9,20,1.2);Tube(hide,1,tail);Ridge(tail,.08,.88,8,.034,horn,dark,t=>YAxis);TailTip("barb",Along(tail,1),new Vector3D(-.2,.8,.6),horn,web);
            foreach(int s in both)Leg(root,s,.066,s,.090,.315,-.150,.185,.235,-.045,.180,.135,-.130,.185,.036,-.075);
            Bone(root,P(0,.33,-.13),new Vector3D(1,.45,0),1.5,-12,11,-13,16);var core=Here();trunkSeat=core;
            double[] body={0,.285,-.215,.090,.088,0,.345,-.145,.118,.112,0,.440,-.075,.118,.112,0,.560,.005,.178,.148,0,.660,.050,.165,.128,0,.715,.080,.100,.090};
            Tube(hide,1,body);Ridge(body,.12,.88,7,.044,horn,dark,t=>new Vector3D(0,.7,-1));
            foreach(int s in both){
                Tube(belly,1,.030*s,.640,.170,.050,.026,.085*s,.600,.146,.056,.028,.098*s,.550,.120,.038,.020);
                for(int j=0;j<3;j++)Egg(belly,.040*s,.505-.048*j,.112-.036*j,.040-.004*j,.025,.024);
                for(int j=0;j<3;j++)Tube(hot,1,.012*s,.585-.035*j,.160-.014*j,.0055,.006,.060*s,.565-.030*j,.156-.014*j,.007,.007,.105*s,.585-.030*j,.122-.014*j,.004,.004);
                Tube(horn,1,.165*s,.700,.030,.034,.034,.215*s,.780,.000,.024,.024,.225*s,.870,-.020,.001,.001);Tube(horn,1,.200*s,.660,.030,.026,.026,.270*s,.710,.000,.017,.017,.300*s,.780,-.020,.001,.001);
                Span(core.g,s,P(.090*s,.640,-.060),1.04,-12,6,hide,web,horn,true);
                bool up=s>0;var p=P(.170*s,.640,.050);
                Bone(core.g,p,X1,1.4*s,up?-26:8,up?66:-13,-12,18,s);var arm=Here();
                if(up){
                    Tube(hide,1,.150,.650,.040,.078,.086,.250,.655,.070,.072,.076,.330,.650,.105,.048,.050);
                    Bone(arm.g,P(.330,.650,.105),X1,1.5,-14,22,-8,10,.8);
                    Tube(hide,1,.330,.645,.100,.048,.052,.340,.750,.130,.064,.066,.310,.850,.165,.042,.044);
                    Egg(hide,.302,.905,.180,.066,.062,.064);for(int j=0;j<4;j++)Egg(dark,.262+.028*j,.915,.232,.018,.030,.020);
                    for(int j=0;j<9;j++){double t=j*.698,r=j==0?0:.060;Tube(j%3==0?"#FFE07A":j%2==0?"#F0541E":hot,1,.302+r*Math.Cos(t),.900,.180+r*Math.Sin(t),.024,.024,.302+r*1.45*Math.Cos(t+.3),.985,.170+r*1.35*Math.Sin(t+.3),.027,.027,.302+r*.7*Math.Cos(t),1.075+.035*(j%3),.150+r*.6*Math.Sin(t),.001,.001);}
                }else{
                    Tube(hide,1,-.150,.650,.040,.078,.086,-.255,.545,.055,.072,.078,-.300,.390,.060,.050,.054);
                    Tube(hide,1,-.300,.400,.058,.050,.054,-.300,.270,.105,.066,.070,-.270,.140,.165,.044,.046);
                    Egg(hide,-.262,.070,.185,.070,.066,.066);for(int j=0;j<4;j++)Egg(dark,-.300+.028*j,.042,.236,.018,.034,.022);
                    for(int j=0;j<3;j++)Edge(horn,dark,P(-.335,.320-.060*j,.080+.018*j),P(-.400,.370-.060*j,.030),new Vector3D(0,.022,0),new Vector3D(0,0,.010),.3);
                }
            }
            Neck(core.g,new[]{0,.690,.075,.105,.095,0,.745,.140,.080,.078,0,.790,.180,.070,.068},1.42,hide,belly,horn,web,"ram","#FFC23D",0,6,.6,false,0,.8);
            double x=headAt.X,y=headAt.Y,z=headAt.Z;
            foreach(int s in both)Tube(horn,1,x+.050*s,y-.070,z+.060,.018,.018,x+.075*s,y-.120,z+.110,.013,.013,x+.060*s,y-.150,z+.190,.001,.001);
            Edge(horn,dark,P(x,y+.075,z+.02),P(x,y+.205,z-.040),new Vector3D(0,.010,.034),new Vector3D(.014,0,0),.4);
            chestAt=P(0,.60,.16);Drive(P(0,0,-.12),-6,6,-7);
        }

        // Flat coil on the floor that rises to a point behind the middle.
        double[] Loops(double turns,double r0,double r1,double thin,double thick,double top){
            var v=new List<double>();int n=(int)(turns*12);
            for(int i=0;i<=n;i++){double t=i/(double)n,q=Math.PI-turns*6.28319*(1-t),r=r0+(r1-r0)*t,w=thin+(thick-thin)*Math.Min(1,t*1.8);v.AddRange(new[]{r*Math.Sin(q),w*.85+(top-w*.85)*Math.Pow(t,2.2),r*Math.Cos(q),w,w});}
            return v.ToArray();
        }

        // #65: sea serpent with a cobra's hood made of fins, on breaking surf.
        void HoodedSerpent(){
            string hide=c,belly=a,fin=h,horn=bone,sea="#2E7FA6",foam="#E6F6F8";
            Bone(root,P(0,0,0),YAxis,3,6,14,-4,10);
            Sheet(sea,sea,8,40,(u,v)=>{double t=-u*6.28319,r=.06+.31*v;return P(r*Math.Sin(t),.028+.018*Math.Sin(t*6+v*7)*v-.030*v*v*v,r*Math.Cos(t));},.012);
            for(int j=0;j<9;j++){double t=j*.698,r=.325;Tube(j%2==0?foam:"#8CCBDD",1,r*Math.Sin(t-.25),.006,r*Math.Cos(t-.25),.030,.014,r*1.02*Math.Sin(t),.040+.014*(j%2),r*1.02*Math.Cos(t),.036,.020,r*.93*Math.Sin(t+.18),.062+.014*(j%2),r*.93*Math.Cos(t+.18),.022,.014,r*.86*Math.Sin(t+.26),.040,r*.84*Math.Cos(t+.20),.004,.004);}
            // The tail breaks the surface on its own.
            double[] tail={-.235,-.01,-.060,.050,.050,-.285,.120,-.110,.042,.042,-.270,.240,-.170,.031,.031,-.200,.330,-.200,.020,.020};
            Bone(root,P(-.235,0,-.06),Z1,8,-12,20,-8,24,1);Tube(hide,1,tail);
            foreach(int s in both)Sheet(fin,hide,7,6,(u,v)=>P(-.205+(.030+.190*v)*(s*.75+.30)*(.35+.65*u),.315+.200*v*(1-.35*u),-.200-.020*Math.Sin(u*9)*v),.006);
            double[] neck={.030,-.02,-.090,.112,.110,.070,.120,-.120,.106,.106,.050,.260,-.115,.098,.096,.000,.400,-.055,.088,.086,-.020,.540,.015,.078,.076,-.010,.660,.030,.066,.066,0,.750,.060,.056,.056};
            Bone(root,P(.03,0,-.09),new Vector3D(1,.35,.2),3,-14,15,-15,26);var core=Here();trunkSeat=core;
            Tube(hide,1,neck);Func<double,Vector3D> back=t=>new Vector3D(0,.2,-1);
            Plates(neck,.10,.97,17,belly,back);Ridge(neck,.08,.60,6,.040,fin,hide,back);
            foreach(int s in both){
                // Ribbed hood opens from mid neck to jaw.
                Bone(core.g,P(-.01,.55,.0),YAxis,5*s,-24*s,20*s,10*s,-18*s,.5);
                Sheet(fin,hide,16,12,(u,v)=>{var q=Along(neck,.52+.46*v);double w=Math.Pow(Math.Sin(Math.PI*(.08+.84*v)),.75)*(1+.07*Math.Cos(v*31));return P(q[0]+s*(q[3]*.6+.205*u*w),q[1]+.045*u*u,q[2]-.035-.050*u*u+.055*u*u*u);},.007);
                for(int j=0;j<5;j++){double v=.12+.19*j;var q=Along(neck,.52+.46*v);double w=Math.Pow(Math.Sin(Math.PI*(.08+.84*v)),.75);Tube(horn,1,q[0]+s*q[3]*.6,q[1],q[2]-.026,.010,.010,q[0]+s*(q[3]*.6+.11*w),q[1]+.014,q[2]-.036,.008,.008,q[0]+s*(q[3]*.6+.225*w),q[1]+.052,q[2]-.024,.002,.002);}
                Egg(belly,-.012+.135*s,.625,.005,.030,.040,.012);Egg(ink,-.012+.135*s,.625,.012,.016,.024,.010);
            }
            Sit(core);Neck(core.g,new[]{0,.730,.050,.058,.058,0,.785,.075,.054,.054,0,.825,.100,.052,.052},1.36,hide,belly,horn,fin,"swept","#FFD257",0,4,.8,false,3,.6);
            double x=headAt.X,y=headAt.Y,z=headAt.Z;
            foreach(int s in both)Tube(fin,1,x+.030*s,y-.040,z+.250,.008,.008,x+.110*s,y-.060,z+.270,.007,.007,x+.180*s,y-.140,z+.230,.005,.005,x+.190*s,y-.230,z+.190,.001,.001);
            chestAt=P(-.02,.50,.09);Drive(P(0,0,0),-5,7,-8);
        }

        // #146: a long storm dragon climbing around its own lightning.
        void StormSpiral(){
            string hide=c,belly=a,mane=h,horn=gold,cloud="#B9C4D8";
            for(int j=0;j<11;j++){double t=j*.571,r=.12+.085*(j%3);Egg(j%3==0?"#E3E9F3":j%2==0?cloud:"#8E9BB6",r*Math.Sin(t),.030+.012*(j%3),r*Math.Cos(t),.105,.046,.098);}
            // Bolt runs from the cloud to the throat.
            Point3D last=P(0,.06,0);for(int j=1;j<=6;j++){var p=P((j%2==0?.040:-.040)*(j==6?0:1),.06+.115*j,.018*(j%3-1));Edge(j%2==0?"#FFE07A":gold,"#FFF3B8",last,p,new Vector3D(.022,.010,0),new Vector3D(0,0,.012),.6);last=p;}
            for(int j=0;j<4;j++){double q=j*1.7+.5;var p=P(.06*Math.Sin(q),.18+.13*j,.06*Math.Cos(q));Edge(gold,"#FFE07A",P(0,p.Y-.03,0),P(.125*Math.Sin(q),p.Y+.055,.125*Math.Cos(q)),new Vector3D(0,.012,0),new Vector3D(.006,0,.006),.4);}
            var v=new List<double>();int n=30;
            for(int i=0;i<=n;i++){double t=i/(double)n,q=Math.PI-(1-t)*2.15*6.28319,r=.245-.065*t+.03*Math.Sin(t*9),w=.016+.064*Math.Sin(Math.Min(1.57,t*2.6));v.AddRange(new[]{r*Math.Sin(q),.085+.645*t,r*Math.Cos(q),w,w});}
            v.AddRange(new[]{-.010,.800,-.130,.070,.070,-.006,.850,-.050,.062,.062});
            var body=v.ToArray();Func<double,Vector3D> outward=t=>{var q=Along(body,t);return new Vector3D(q[0],.10,q[2]);};
            Bone(root,P(0,.05,0),YAxis,7,-30,42,-14,24);var core=Here();trunkSeat=core;
            Tube(hide,1,body);Ridge(body,.05,.93,26,.030,mane,horn,outward);Plates(body,.12,.97,38,belly,outward);
            for(int j=-2;j<=2;j++)Quill(j%2==0?mane:horn,hide,P(body[0],body[1],body[2]),P(body[0]+.030*j,body[1]+.120-.012*j*j,body[2]+.090),.026,new Vector3D(0,0,1));
            // Four short grasping legs ride the outside of the loop.
            foreach(double t in new[]{.36,.47,.72,.83}){
                var q=Along(body,t);double k=Math.Sqrt(q[0]*q[0]+q[2]*q[2]),ux=q[0]/k,uz=q[2]/k;var o=new Vector3D(ux,0,uz);var side=new Vector3D(-uz,0,ux);var p=P(q[0],q[1],q[2]);
                Bone(core.g,p,side,6,14,-24,10,14,t*9);
                var e=p+o*.105+new Vector3D(0,.030,0);var f=p+o*.155+new Vector3D(0,-.050,0);
                Tube(hide,1,p.X,p.Y,p.Z,.036,.038,e.X,e.Y,e.Z,.026,.027,f.X,f.Y,f.Z,.020,.020);
                for(int j=-1;j<=1;j++){var tip=f+o*.045+side*(.034*j)+new Vector3D(0,-.045,0);Tube(horn,1,f.X,f.Y,f.Z,.013,.013,f.X+o.X*.034+side.X*.026*j,f.Y-.010,f.Z+o.Z*.034+side.Z*.026*j,.011,.011,tip.X,tip.Y,tip.Z,.001,.001);}
            }
            Sit(core);var head=Neck(core.g,new[]{-.006,.835,-.070,.064,.064,-.002,.880,.000,.059,.059,0,.905,.065,.055,.055},1.42,hide,belly,horn,mane,"antler","#FFE07A",0,8,.5,false,0,.6);
            double x=headAt.X,y=headAt.Y,z=headAt.Z;
            for(int r=0;r<2;r++)for(int j=0;j<9;j++){double t=(j-4)*.56;Quill((j+r)%2==0?mane:horn,hide,P(x+.060*Math.Sin(t),y+.050*Math.Cos(t),z-.060-.03*r),P(x+(.165+.02*r)*Math.Sin(t),y+(.140+.02*r)*Math.Cos(t),z-.185-.05*r),.034,new Vector3D(Math.Sin(t),Math.Cos(t),.3));}
            foreach(int s in both)Tube(mane,1,x+.028*s,y-.010,z+.265,.009,.009,x+.110*s,y+.020,z+.310,.008,.008,x+.200*s,y-.030,z+.270,.006,.006,x+.250*s,y+.050,z+.210,.001,.001);
            for(int j=-1;j<=1;j++)Tube(mane,1,x+.018*j,y-.080,z+.120,.012,.010,x+.022*j,y-.150,z+.130,.009,.008,x+.010*j,y-.215,z+.110,.001,.001);
            Sit(head);chestAt=P(0,.76,-.10);Drive(P(0,0,0),-5,11,-9);
        }

        // #163: two necks part like a lyre and hold a storm between them.
        void LyreSerpent(){
            string hide=c,belly=a,mane=h,horn=gold;
            var loop=Loops(1.55,.315,.090,.018,.112,.150);Func<double,Vector3D> outward=t=>{var q=Along(loop,t);return new Vector3D(q[0]*.5,1,q[2]*.5);};
            Bone(root,P(0,.05,0),YAxis,2,4,-8,3,8);Tube(hide,1,loop);Ridge(loop,.05,.80,17,.032,horn,mane,outward);
            Bone(root,P(0,.12,-.08),new Vector3D(1,.25,0),2,-10,12,-12,18);var core=Here();trunkSeat=core;
            Tube(hide,1,0,.110,-.090,.112,.110,0,.200,-.085,.122,.104,0,.290,-.060,.140,.092,0,.340,-.050,.118,.080);
            for(int j=0;j<6;j++)Egg(belly,0,.165+.034*j,.020-.004*j,.080+.004*j,.026,.030);
            foreach(int s in both)for(int j=0;j<3;j++)Edge(horn,mane,P(.105*s,.200+.052*j,-.100),P((.215-.014*j)*s,.270+.062*j,-.165),new Vector3D(0,.020,0),new Vector3D(0,0,.009),.35);
            foreach(int s in both){
                Neck(core.g,new[]{.070*s,.300,-.055,.086,.084,.165*s,.400,-.060,.078,.076,.245*s,.520,-.045,.069,.068,.255*s,.645,-.025,.061,.061,.205*s,.750,.000,.055,.055,.160*s,.815,.045,.052,.052},1.32,s<0?hide:Dim(c,.76),belly,horn,mane,s<0?"antler":"crown",s<0?gold:"#FF9A5A",-9*s,5,s<0?.2:1.7,false,0,.8);
                double x=headAt.X,y=headAt.Y,z=headAt.Z;foreach(int q in both)Sheet(mane,horn,5,6,(u,v)=>P(x+q*(.075+.090*u),y+.010+(.045-.110*v)*(.4+.7*u),z-.030-.080*u+.010*Math.Cos(v*14)*u),.006);
            }
            // Caught lightning turns slowly in the gap.
            Bone(core.g,P(0,.565,0),YAxis,40,90,170,30,60);
            Egg(glow,0,.565,0,.052,.052,.052);
            for(int j=0;j<6;j++){double t=j*1.0472,y=.565+.030*(j%2==0?1:-1);var m=P(.085*Math.Cos(t),y,.085*Math.Sin(t));var e=P(.150*Math.Cos(t+.35),.565+.085*(j%2==0?1:-1),.150*Math.Sin(t+.35));Edge("#FFE07A",gold,P(.03*Math.Cos(t),.565,.03*Math.Sin(t)),m,new Vector3D(0,.012,0),new Vector3D(.006,0,.006),.5);Edge("#FFF3B8",gold,m,e,new Vector3D(0,.011,0),new Vector3D(.006,0,.006),.3);}
            chestAt=P(0,.26,.05);Drive(P(0,0,-.05),-5,6,-8);
        }
    }
}
