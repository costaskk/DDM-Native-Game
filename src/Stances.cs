using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Original poses and dragon bodies. A stance is chosen from equipment, type and
// stats. It fades out as an attack starts, so every battle motion stays the same.
partial class Studio {
    sealed partial class Carving {
        readonly TranslateTransform3D settle=new TranslateTransform3D();
        static double Hold(Beat q){return (1-Studio.Smooth(Math.Min(1,(q.wind+q.strike)*1.15)))*(1-q.fall);}
        // Adds a resting rotation, in degrees, to the bone that was just made.
        void Rest(Point3D at,double x,double y,double z,double lunge=0){
            if(x==0&&y==0&&z==0&&lunge==0)return;
            var rx=new AxisAngleRotation3D(X1,x);var ry=new AxisAngleRotation3D(YAxis,y);var rz=new AxisAngleRotation3D(Z1,z);
            part.Transform=new Transform3DGroup{Children={new RotateTransform3D(rx,at),new RotateTransform3D(rz,at),new RotateTransform3D(ry,at),part.Transform}};
            joints.Add(q=>{double w=Hold(q);rx.Angle=x*w+lunge*q.strike;ry.Angle=y*w;rz.Angle=z*w;});
        }
        // Torso and head: pitch, yaw, roll. Arms: shoulder pitch, outward, elbow pitch,
        // elbow inward, tool pitch, tool outward. Legs: thigh pitch, outward, knee pitch.
        sealed class Stance {
            public double[] trunk={0,0,0},head={0,0,0};
            public readonly double[][] arm={new double[6],new double[6]},leg={new double[3],new double[3]};
        }
        Stance stance=new Stance();
        static int Side(int s){return s>0?1:0;}
        void PickStance(int id,bool robe,bool digi){
            var q=stance=new Stance();int[] v;if(!vitals.TryGetValue(id,out v))v=new[]{2,20,20,20,0};
            int pick=(id*7+id/5)%97;bool fierce=v[2]>=30,firm=v[3]>=30&&!fierce,large=Is("giant","golem")||Has("giant");
            bool twin=Has("twin")||Has("dual"),shield=Has("shield");
            bool gun=Has("gun")||Has("dragon")||Has("bow"),pole=Has("lance")||Has("spear")||Has("fork")||Has("scythe")||Has("staff");
            bool swing=!pole&&!gun&&(Has("blade")||Has("axe")||Has("club")||Has("hammer")||Has("jutte"));
            bool cast=!swing&&!pole&&!gun&&(Has("orb")||Has("star")||Has("thunder")||robe);
            // Main hand.
            double[][] set;
            if(gun)set=new[]{new double[]{-38,14,6,0,32,0},new double[]{-58,8,26,0,32,0}};
            else if(swing)set=new[]{
                new double[]{4,20,-58,0,-16,14},     // carried over the shoulder
                new double[]{6,40,-4,0,16,142},      // swept low and wide
                new double[]{-118,22,-30,0,34,26},   // raised, blade angled back
                new double[]{-22,24,-18,0,16,58},    // angled across the open side
                new double[]{-34,34,-30,0,6,82}};    // levelled at shoulder height
            else if(pole)set=new[]{new double[]{-8,34,10,0,-2,34},new double[]{-16,26,-14,0,14,66},new double[]{-46,22,-10,0,34,-2},new double[]{4,30,-34,0,20,96}};
            else if(cast)set=new[]{new double[]{-64,26,-22,0,60,0},new double[]{-100,30,-24,0,96,0},new double[]{-28,44,-44,0,48,0}};
            else if(Has("whip"))set=new[]{new double[]{-52,46,-22,0,40,20}};
            else if(Has("claw")||digi)set=new[]{new double[]{-24,44,-34,0,20,0},new double[]{-70,30,-30,0,30,0},new double[]{6,54,-40,0,0,0}};
            else set=new[]{new double[]{-30,16,-64,0,0,0},new double[]{-4,34,-34,0,0,0},new double[]{-66,18,-26,0,0,0}};
            int main=fierce&&swing?(pick%3==0?1:pick%3==1?2:4):firm&&swing?(pick%2==0?3:0):pick%set.Length;
            q.arm[1]=set[main%set.Length];
            // Off hand.
            double[] hip={14,42,46,64,0,0},ward={-34,16,-58,0,0,0},reach={-72,16,12,0,-10,0},open={-4,48,-22,0,0,0},behind={34,12,8,0,0,0},claw={-14,48,-40,0,0,0};
            q.arm[0]=shield?(firm?new double[]{-40,2,-14,0,46,0}:new double[]{-22,24,-12,0,30,0}):twin&&(swing||pole||gun)?set[(main+1+pick%2)%set.Length]:
                digi?(pick%2==0?claw:reach):large?open:robe?new[]{open,reach,ward}[pick%3]:Is("girl")?(pick%3==1?open:hip):new[]{ward,open,hip,behind}[(pick/3)%4];
            // Torso.
            double turn=(pick%2==0?1:-1)*(8+pick%9);if(main==1&&swing)turn=-16;
            q.trunk=new double[]{large?9:digi?12:Is("ninja")?14:fierce?8:firm?-2:2,turn,(pick%5-2)*1.2};
            q.head=new double[]{large?-7:digi?-9:-3,-turn*.75,Is("undead")||Is("clown")?(pick%2==0?13:-13):Is("girl")?6:0};
            if(Is("undead")&&!swing&&!pole){q.arm[1]=new double[]{-66,8,10,0,0,0};q.arm[0]=new double[]{-44,14,-8,0,0,0};}
            if(robe){q.trunk[0]=1;q.trunk[1]*=.6;return;}
            // Legs, front foot first. The main hand is on side 1.
            double[] f,b;
            if(large){f=new double[]{-12,15,10};b=new double[]{4,15,6};}
            else if(digi){f=new double[]{-20,13,12};b=new double[]{12,13,6};}
            else if(Is("ninja")||fierce&&swing){f=new double[]{-34,8,32};b=new double[]{20,8,6};}
            else if(Is("girl")){f=new double[]{-11,3,10};b=new double[]{1,4,1};}
            else if(firm||shield||Is("robot")){f=new double[]{-13,14,12};b=new double[]{5,14,4};}
            else{f=new double[]{-20,9,18};b=new double[]{11,9,4};}
            q.leg[0]=f;q.leg[1]=b;
        }
        // Bends the lower leg until both feet share one ground height.
        void Plant(double W,bool digi){
            Func<int,double> low=i=>{
                double s=i==1?1:-1,dz=-.052*s,ky=digi?.31:.28,kz=digi?.085+dz*.4:.022+dz*.6,best=9;var g=stance.leg[i];
                foreach(double fz in new[]{-.045,.105}){
                    double t=g[2]*Math.PI/180,y=.004-ky,z=fz+dz-kz,Y=y*Math.Cos(t)-z*Math.Sin(t)+ky,Z=y*Math.Sin(t)+z*Math.Cos(t)+kz;
                    t=g[0]*Math.PI/180;y=Y-.49;best=Math.Min(best,(y*Math.Cos(t)-Z*Math.Sin(t))*Math.Cos(g[1]*Math.PI/180)+.49);
                }
                return best;
            };
            for(int n=0;n<60;n++){double l=low(0),r=low(1);if(Math.Abs(l-r)<.002)break;var g=stance.leg[l<r?0:1];g[0]-=1;g[2]+=1.7;}
            double sink=Math.Min(low(0),low(1));sink*=stride;settle.OffsetY=-sink;joints.Add(q=>settle.OffsetY=-sink*Hold(q)-.040*stride*q.strike);
        }

        // Body plan, horns, tail tip, wing form, neck length, build.
        // Plans: p prowls on four legs, s sits upright, a is airborne.
        static readonly Dictionary<int,string> wyrmkin=new Dictionary<int,string>{
            {7,"a swept barb wide 1.04 .90"},{10,"p ram flame raised .96 1.02"},{61,"s antler fan low 1.12 .98"},{340,"p crown barb torn 1 1.06"},
            {28,"p ram barb raised 1 .94"},{34,"p swept blade raised .94 1.08"},{36,"a frill barb wide 1.12 .90"},{86,"p crown club torn 1.05 .88"},
            {95,"s crown flame raised 1 1"},{99,"s ram barb torn 1 1.08"},{136,"a none fan plume .92 .94"},{138,"a frill fan wide 1 1"},
            {166,"a swept barb double 1.16 .92"},{167,"p nose club low .86 1.16"},{187,"s ram blade raised 1.05 .92"},{213,"a antler crystal wide 1.10 .96"},
            {233,"s swept club low .96 1.06"},{272,"p antler fan wide 1.10 .94"},{273,"a antler fan raised 1.06 .90"},{305,"p frill club low .90 1.14"},
            {328,"p antler crystal double 1.12 .94"},{329,"a swept fan plume 1.05 .98"},{339,"p crown blade raised .98 1.18"},{343,"s antler club raised .95 1.10"},
            {352,"s crown crystal double 1.08 1.04"},{357,"a crown barb torn 1.05 .92"}
        };
        static double[] Along(double[] v,double t){
            int n=v.Length/5;double p=Math.Max(0,Math.Min(1,t))*(n-1);int i=Math.Min(n-2,(int)p);double f=p-i;var q=new double[5];
            for(int k=0;k<5;k++)q[k]=v[5*i+k]*(1-f)+v[5*(i+1)+k]*f;return q;
        }
        static double[] Girth(double[] v,double g){var q=(double[])v.Clone();for(int i=0;i<q.Length;i+=5){q[i+3]*=g;q[i+4]*=g;}return q;}
        void Limb(string color,double g,params double[] v){Tube(color,1,Girth(v,g));}
        void Antlers(string style,double x,double y,double z,double k,string horn,string web){
            foreach(int side in both){
                int s=side;Func<double,double,double,double,double[]> at=(u,v,w,r)=>new[]{x+s*u*k,y+v*k,z+w*k,r*k,r*k};
                Action<string,double[][]> run=(color,pts)=>Tube(color,1,pts.SelectMany(q=>q).ToArray());
                switch(style){
                case "ram":run(horn,new[]{at(.040,.060,-.02,.027),at(.100,.105,-.07,.026),at(.150,.070,-.12,.022),at(.155,.000,-.10,.018),at(.135,-.035,-.03,.012),at(.130,-.015,.03,.002)});break;
                case "antler":
                    run(horn,new[]{at(.035,.060,-.03,.016),at(.075,.140,-.07,.014),at(.130,.210,-.10,.011),at(.150,.300,-.09,.002)});
                    run(horn,new[]{at(.075,.140,-.07,.011),at(.120,.150,-.01,.008),at(.150,.200,.03,.001)});
                    run(horn,new[]{at(.115,.190,-.09,.010),at(.185,.215,-.13,.007),at(.225,.270,-.14,.001)});break;
                case "crown":
                    for(int j=0;j<3;j++)run(horn,new[]{at(.022+.032*j,.066-.018*j,-.03,.016),at(.036+.055*j,.135-.032*j,-.085,.012),at(.044+.074*j,.215-.052*j,-.115,.001)});break;
                case "nose":
                    run(horn,new[]{at(.045,.056,.00,.018),at(.070,.095,-.04,.013),at(.075,.135,-.05,.001)});
                    if(s>0)run(horn,new[]{at(0,.020,.150,.024),at(0,.085,.175,.017),at(0,.165,.215,.001)});break;
                case "frill":
                    Sheet(web,horn,7,9,(u,v)=>{double t=-1.05+2.1*v,r=(.05+.165*u*(.80+.20*Math.Abs(Math.Cos(v*9.4))))*k;return P(x+s*(.045*k+r*Math.Cos(t)),y+.015*k+r*Math.Sin(t),z-.035*k-.075*k*u);},.004);
                    for(int j=0;j<4;j++){double t=-1.05+.70*j;run(horn,new[]{at(.05,.015,-.03,.010),at(.05+.12*Math.Cos(t),.015+.12*Math.Sin(t),-.070,.007),at(.05+.225*Math.Cos(t),.015+.225*Math.Sin(t),-.115,.001)});}break;
                case "swept":run(horn,new[]{at(.040,.058,-.02,.022),at(.066,.090,-.10,.018),at(.080,.085,-.21,.012),at(.070,.115,-.31,.001)});
                    run(horn,new[]{at(.066,.010,-.04,.014),at(.112,.000,-.10,.010),at(.125,.010,-.18,.001)});break;
                }
            }
        }
        void TailTip(string style,double[] e,Vector3D along,string horn,string web){
            var p=P(e[0],e[1],e[2]);along.Normalize();var side=Vector3D.CrossProduct(along,YAxis);if(side.Length<.01)side=X1;side.Normalize();var up=Vector3D.CrossProduct(side,along);
            if(style=="club"){
                Egg(horn,p.X,p.Y,p.Z,.044,.040,.044);
                for(int j=0;j<8;j++){double t=j*.785;var d=side*Math.Cos(t)+up*Math.Sin(t);Rod(bone,p+d*.034,p+d*.082+along*.010,.013,0,7);}
            }else if(style=="fan"){
                for(int j=-3;j<=3;j++)Quill(j%2==0?web:horn,c,p-along*.02,p+along*(.165-.012*j*j)+side*(.036*j),.026,up);
            }else if(style=="barb"){
                foreach(int s in both)Edge(horn,web,p,p+along*.10+side*(.055*s),up*.016,side*.010,.35);
                Edge(horn,web,p,p+along*.15,up*.018,side*.010,.35);
            }else if(style=="flame"){
                for(int j=0;j<5;j++){double t=j*1.2566;var d=side*Math.Cos(t)+up*Math.Sin(t);var m=p+d*.026+along*.05;var q=p+d*.010+along*(.14+.02*(j%2));
                    Tube(j%2==0?"#F0541E":"#FFA22E",1,p.X,p.Y,p.Z,.016,.016,m.X,m.Y,m.Z,.022,.022,q.X,q.Y+.03,q.Z,.001,.001);}
            }else if(style=="crystal"){
                for(int j=0;j<5;j++){double t=j*1.2566;var d=side*Math.Cos(t)+up*Math.Sin(t);Edge(j%2==0?glow:bone,"#8CC9E8",p,p+along*(.13-.012*j)+d*.050,up*.016,side*.014,.6);}
            }else Edge(horn,web,p,p+along*.14,side*.036,up*.012,.40);
        }
        void Wyrmkin(int id){
            var plan=wyrmkin[id].Split(' ');char pose=plan[0][0];string crown=plan[1],tip=plan[2],wing=plan[3];
            double reachN=double.Parse(plan[4],System.Globalization.CultureInfo.InvariantCulture),g=double.Parse(plan[5],System.Globalization.CultureInfo.InvariantCulture)*Math.Sqrt(bulk);
            string hide=c,belly=a,web=h,horn=belly;int way=id%2==0?1:-1;
            // Rump to chest, then neck, then tail: x, y, z, half width, half depth.
            double[] body,neck,tail;Point3D hip,shoulder;
            if(pose=='p'){
                body=new[]{0,.355,-.300,.074,.078,0,.395,-.200,.112,.118,0,.400,-.060,.116,.124,0,.425,.070,.128,.142,0,.470,.165,.100,.112,0,.525,.215,.068,.074};
                neck=new[]{0,.505,.195,.074,.080,.012*way,.610,.262,.058,.060,.018*way,.720,.258,.050,.052,.010*way,.815,.222,.046,.048,0,.870,.250,.046,.044};
                tail=new[]{0,.365,-.285,.078,.080,.03*way,.300,-.390,.060,.060,.12*way,.200,-.475,.044,.044,.25*way,.125,-.440,.031,.031,.35*way,.150,-.330,.020,.020,.37*way,.225,-.250,.011,.011};
                hip=P(.092*g,.385,-.205);shoulder=P(.105*g,.440,.105);
            }else if(pose=='s'){
                body=new[]{0,.115,-.215,.090,.090,0,.215,-.190,.132,.128,0,.340,-.115,.128,.126,0,.460,-.020,.124,.122,0,.555,.045,.098,.096,0,.620,.070,.066,.068};
                neck=new[]{0,.590,.060,.074,.076,.014*way,.690,.092,.058,.060,.020*way,.790,.070,.050,.052,.010*way,.875,.050,.046,.048,0,.925,.090,.045,.043};
                tail=new[]{0,.120,-.225,.084,.082,.09*way,.060,-.330,.060,.058,.25*way,.045,-.300,.046,.044,.34*way,.042,-.150,.034,.034,.33*way,.045,.020,.024,.024,.24*way,.070,.150,.013,.013};
                hip=P(.110*g,.175,-.130);shoulder=P(.100*g,.490,.030);
            }else{
                body=new[]{0,.400,-.230,.066,.068,0,.465,-.150,.098,.098,0,.545,-.045,.108,.106,0,.630,.055,.120,.116,0,.690,.125,.090,.090,0,.725,.170,.062,.064};
                neck=new[]{0,.710,.150,.068,.070,.012*way,.785,.225,.054,.056,.018*way,.875,.245,.047,.049,.010*way,.950,.235,.044,.045,0,.985,.270,.043,.042};
                tail=new[]{0,.410,-.225,.070,.070,.05*way,.290,-.300,.056,.056,.14*way,.165,-.250,.045,.045,.15*way,.080,-.100,.037,.037,-.02*way,.045,.030,.030,.030,-.18*way,.045,-.050,.022,.022,-.17*way,.080,-.190,.011,.011};
                hip=P(.080*g,.450,-.165);shoulder=P(.095*g,.640,.060);
            }
            // Longer or shorter necks move the head with them.
            for(int i=5;i<neck.Length;i+=5){neck[i+1]=neck[1]+(neck[i+1]-neck[1])*reachN;neck[i+2]=neck[2]+(neck[i+2]-neck[2])*(2-reachN);}
            body=Girth(body,g);neck=Girth(neck,g);tail=Girth(tail,g);
            Bone(root,P(tail[0],tail[1],tail[2]),YAxis,pose=='a'?4:7,-10,17,-8,20,1.2);
            Tube(hide,1,tail);
            for(int j=1;j<9;j++){var q=Along(tail,j/10.0);Edge(horn,web,P(q[0],q[1]+q[4]*.65,q[2]),P(q[0],q[1]+q[4]+.052*(1.1-j/10.0),q[2]-.022),new Vector3D(0,0,.020*(1.2-j/10.0)),new Vector3D(.007,0,0),.2);}
            {var e=Along(tail,1);var d=Along(tail,.90);TailTip(tip,e,new Vector3D(e[0]-d[0],e[1]-d[1],e[2]-d[2]),horn,web);}
            // Hind legs.
            foreach(int s in both){
                double x=hip.X*s;Bone(root,P(x,hip.Y,hip.Z),X1,.6*s,5*s,-10*s,6,pose=='a'?20:30);
                if(pose=='p'){
                    double z=-.04*s*way;
                    Limb(hide,g,x*.8,.400,-.205,.062,.086,x*1.35,.300,-.165+z*.4,.066,.088,x*1.55,.205,-.110+z*.7,.042,.050);
                    Limb(hide,g,x*1.55,.212,-.108+z*.7,.040,.046,x*1.60,.140,-.205+z,.030,.036,x*1.60,.080,-.225+z,.025,.028,x*1.60,.030,-.180+z,.033,.026);
                    Claws(x*1.60,.024,-.175+z,1.0*g,bone,s);
                }else if(pose=='s'){
                    Limb(hide,g,x*.85,.185,-.175,.070,.092,x*1.35,.205,-.070,.080,.092,x*1.55,.165,.035,.050,.056);
                    Limb(hide,g,x*1.55,.165,.030,.042,.046,x*1.62,.085,-.030,.034,.036,x*1.62,.032,.020,.036,.026);
                    Claws(x*1.62,.024,.030,1.1*g,bone,s);
                }else{
                    Limb(hide,g,x*.8,.460,-.165,.056,.072,x*1.45,.370,-.150,.056,.068,x*1.70,.290,-.095,.036,.042);
                    Limb(hide,g,x*1.70,.295,-.098,.034,.038,x*1.75,.235,-.195,.026,.030,x*1.75,.180,-.215,.024,.024);
                    foreach(int j in new[]{-1,0,1}){Limb(hide,g,x*1.75,.182,-.210,.015,.015,x*1.75+j*.022,.140,-.200,.012,.012);Rod(bone,P(x*1.75+j*.023,.142,-.200),P(x*1.75+j*.028,.098,-.175),.0095*g,0,7);}
                }
            }
            Bone(root,P(0,hip.Y,hip.Z),new Vector3D(1,.25,0),pose=='a'?2.4:1.2,-7,11,-11,15);var core=Here();trunkSeat=core;
            Tube(hide,1,body);
            // Belly plates follow the underside.
            for(int j=0;j<15;j++){
                var q=Along(body,.12+.056*j);var r=Along(body,.16+.056*j);var run=new Vector3D(0,r[1]-q[1],r[2]-q[2]);run.Normalize();var under=new Vector3D(0,-run.Z,run.Y);
                var p=P(q[0],q[1],q[2])+under*(q[4]*.88-.010);Egg(belly,p.X,p.Y,p.Z,q[3]*.72,.019+.026*Math.Abs(run.Y),.019+.026*Math.Abs(run.Z));
            }
            Func<double,Vector3D> back=t=>{var q=Along(body,t-.04);var r=Along(body,t+.04);var run=new Vector3D(0,r[1]-q[1],r[2]-q[2]);run.Normalize();return new Vector3D(0,run.Z,-run.Y);};
            Func<double,double,Point3D> spine=(t,o)=>{var q=Along(body,t);return P(q[0],q[1],q[2])+back(t)*(q[4]*.9+o);};
            for(int j=0;j<6;j++){double t=.08+.15*j;Edge(horn,web,spine(t,-.012),spine(t,.060)+new Vector3D(0,0,-.030),new Vector3D(0,.006,.026),new Vector3D(.008,0,0),.2);}
            // Forelegs carry weight, or reach out in flight.
            foreach(int s in both){
                double x=shoulder.X*s;Bone(core.g,P(x,shoulder.Y,shoulder.Z),X1,1.0*s,18,-34,12,22,s);
                if(pose=='p'){
                    double z=.045*s*way;
                    Limb(hide,g,x*.85,.455,.100,.056,.074,x*1.35,.345,.065+z*.4,.050,.060,x*1.45,.245,.075+z*.7,.035,.040);
                    Limb(hide,g,x*1.45,.250,.074+z*.7,.035,.039,x*1.48,.140,.115+z,.030,.033,x*1.48,.060,.110+z,.026,.028,x*1.48,.028,.125+z,.033,.024);
                    Claws(x*1.48,.024,.130+z,1.0*g,bone,s);
                }else if(pose=='s'){
                    Limb(hide,g,x*.85,.500,.020,.050,.064,x*1.20,.385,.060,.046,.054,x*1.22,.270,.120,.033,.036);
                    Limb(hide,g,x*1.22,.275,.118,.033,.036,x*1.10,.150,.160,.028,.030,x*1.08,.060,.160,.025,.027,x*1.08,.028,.175,.033,.024);
                    Claws(x*1.08,.024,.180,1.0*g,bone,s);
                }else{
                    Limb(hide,g,x*.85,.650,.050,.044,.054,x*1.45,.565,.090,.038,.044,x*1.65,.515,.165,.027,.029);
                    Limb(hide,g,x*1.65,.518,.162,.027,.029,x*1.60,.530,.235,.028,.028,x*1.50,.530,.275,.020,.018);
                    for(int j=-1;j<=1;j++){Limb(hide,g,x*1.50+j*.013,.530,.272,.012,.012,x*1.50+j*.026,.520,.312,.010,.010);Rod(bone,P(x*1.50+j*.027,.522,.310),P(x*1.50+j*.032,.488,.345),.0095*g,0,7);}
                }
            }
            // Wings. Each pair turns as a whole, so one membrane makes several silhouettes.
            int pairs=wing=="double"?2:1;
            for(int n=0;n<pairs;n++)foreach(int s in both){
                var q=Along(body,pose=='a'?.62-.22*n:.68-.24*n);var at=P(.055*g*s,q[1]+q[4]*.62*Math.Abs(back(.65).Y),q[2]-q[4]*.62*Math.Abs(back(.65).Z));
                double roll=wing=="wide"?-24:wing=="low"?-42:wing=="torn"?-10:n==1?-46:-2,sweep=wing=="low"?30:wing=="raised"?12:pose=='a'?-6:4,size=(wing=="low"?.82:wing=="wide"?1.06:n==1?.70:1)*(pose=='a'?1.06:.98);
                var hinge=Group();hinge.Transform=new Transform3DGroup{Children={new RotateTransform3D(new AxisAngleRotation3D(Z1,roll*s),at),new RotateTransform3D(new AxisAngleRotation3D(YAxis,sweep*s),at)}};core.g.Children.Add(hinge);
                if(wing=="plume")PlumeWing(hinge,s,at,web,belly,hide,size*1.15);else WebWing(hinge,s,at,hide,web,horn,size,wing=="torn");
            }
            Dressing(core,body,spine,g,horn,web);
            // Neck and head.
            Bone(core.g,P(neck[0],neck[1],neck[2]),new Vector3D(1,.35*way,0),2.4,-20,27,-19,34,.9);
            Tube(hide,1,neck);
            for(int j=0;j<7;j++){var q=Along(neck,.08+.13*j);var r=Along(neck,.14+.13*j);var run=new Vector3D(0,r[1]-q[1],r[2]-q[2]);run.Normalize();Egg(belly,q[0],q[1]-run.Z*q[4]*.72,q[2]+run.Y*q[4]*.72,q[3]*.76,.024,.024);}
            for(int j=0;j<5;j++){var q=Along(neck,.10+.17*j);var r=Along(neck,.20+.17*j);var run=new Vector3D(0,r[1]-q[1],r[2]-q[2]);run.Normalize();var up=new Vector3D(0,run.Z,-run.Y);var p=P(q[0],q[1],q[2])+up*q[4]*.85;Edge(horn,web,p,p+up*.055+new Vector3D(0,.008,-.012),run*.020,new Vector3D(.006,0,0),.2);}
            if(Has("feather")||Has("mane"))for(int r=0;r<3;r++)for(int j=0;j<9;j++){var q=Along(neck,.18+.22*r);double t=(j-4)*.52;Quill((j+r)%2==0?web:belly,hide,P(q[0]+q[3]*Math.Sin(t),q[1]+.01,q[2]-q[4]*Math.Cos(t)),P(q[0]+(q[3]+.075)*Math.Sin(t),q[1]-.065,q[2]-(q[4]+.070)*Math.Cos(t)),.026,new Vector3D(0,.4,-1));}
            int e5=neck.Length-5;double hx=neck[e5],hy=neck[e5+1]+.012,hz=neck[e5+2]+.075,k=1.14*Math.Sqrt(g);
            headAt=P(hx,hy,hz);snout=.29*Math.Sqrt(g);var last=Along(body,.80);chestAt=P(0,last[1]-.03,last[2]+last[4]*.95);
            DrakeHead(hx,hy,hz,k,hide,belly,horn,gold,false,0,Has("beak"));headSeat=Here();
            Antlers(crown,hx,hy,hz,k,horn,web);
            if(Has("skull"))Tube(bone,.92,hx,hy+.036*k,hz-.02*k,.062*k,.044*k,hx,hy+.030*k,hz+.06*k,.056*k,.036*k,hx,hy+.012*k,hz+.16*k,.034*k,.022*k);
            if(Has("hat")){string keep=c;c=h;Tube(a,1,0,hy+.075,hz-.02,.125,.125,0,hy+.083,hz-.02,.120,.120);Tube(c,1,0,hy+.080,hz-.02,.072,.072,0,hy+.165,hz-.035,.050,.050,-.03,hy+.235,hz-.065,.022,.022,-.075,hy+.250,hz-.10,.002,.002);c=keep;}
            if(pose=='p')Drive(P(0,0,-.24),5,-15,-5);else if(pose=='s')Drive(P(0,0,-.10),-7,11,-8);else Drive(P(0,.40,0),-6,5,-10);
            Body();
        }
        // Equipment from the die's traits, laid along whichever body it has.
        void Dressing(Seat core,double[] body,Func<double,double,Point3D> spine,double g,string horn,string web){
            Sit(core);
            if(Has("rider")){var p=spine(.45,-.045);Rider(p.Y,p.Z);Sit(core);}
            if(Has("armor")||Has("bone")){
                string plate=Has("armor")?steel:bone;
                for(int j=0;j<5;j++){var p=Along(body,.20+.13*j);var q=Along(body,.25+.13*j);Tube(plate,.9,p[0],p[1],p[2],p[3]*1.07,p[4]*1.05,q[0],q[1],q[2],q[3]*1.09,q[4]*1.07);}
            }
            if(Has("chain"))for(int j=0;j<14;j++){double v=j*.4488;var q=Along(body,.90);Tube(j%2==0?steel:alloy,1,(q[3]+.012)*Math.Sin(v),q[1]-.030*Math.Cos(v)-.006,q[2]+(q[4]+.012)*Math.Cos(v),.016,.010,(q[3]+.012)*Math.Sin(v),q[1]-.030*Math.Cos(v)+.014,q[2]+(q[4]+.012)*Math.Cos(v),.016,.010);}
            if(Has("shell")){var q=spine(.45,-.030);Egg(web,q.X,q.Y,q.Z,.150*g,.105*g,.175*g);for(int j=0;j<9;j++){double t=j*2.4,r=.095*Math.Sqrt(j/9.0);Egg(horn,q.X+r*Math.Cos(t),q.Y+.100*g-.35*r,q.Z+1.2*r*Math.Sin(t),.026,.016,.028);}}
            if(Has("rock"))for(int j=0;j<13;j++){double t=.10+.065*j;var p=spine(t,-.02);double x=(j%3-1)*.070;Tube(j%2==0?web:horn,.5,x,p.Y-.028,p.Z,.038,.036,x*1.1,p.Y+.030-(j%3-1)*(j%3-1)*.02,p.Z-.01,.024,.022);}
            foreach(int s in both){
                if(Has("star")||Has("crystal"))for(int j=0;j<5;j++){var p=spine(.18+.15*j,-.025);Edge(j%2==0?glow:bone,"#8CC9E8",P(s*.045,p.Y,p.Z),P(s*(.095+.016*j),p.Y+.13-.012*Math.Abs(j-3)*2,p.Z-.05),new Vector3D(.018,0,.010),new Vector3D(0,0,.014),.72);}
                if(Has("spike"))for(int j=0;j<4;j++){var q=Along(body,.25+.17*j);Tube(bone,1,s*q[3]*.85,q[1]+.02,q[2],.018,.018,s*(q[3]+.045),q[1]+.060,q[2]-.015,.010,.010,s*(q[3]+.070),q[1]+.115,q[2]-.040,.001,.001);}
                if(Has("flower")){var q=Along(body,.80);Flower(s*(q[3]+.004),q[1]+.045,q[2]+.055,.46);Flower(s*(q[3]*.6),q[1]+.105,q[2]-.055,.34);}
                if(Has("thorn")||Has("bat"))for(int j=0;j<5;j++){var q=Along(body,.18+.15*j);Tube(Has("thorn")?web:bone,1,s*q[3]*.9,q[1]+.02,q[2],.012,.012,s*(q[3]+.065),q[1]+.045,q[2]-.045,.001,.001);}
            }
        }
    }
}
