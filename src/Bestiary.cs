using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Media3D;

partial class Studio {
    // ID, body plan, three enamel colours and the equipment/traits visible on the die.
    static readonly Dictionary<int,string[]> designs=ReadList("Sculpts.tsv").ToDictionary(r=>int.Parse(r[0]));
    static bool Sculpted(int id){return carved.Contains(id)||designs.ContainsKey(id);}
    sealed partial class Carving {
        static readonly Dictionary<char,string> enamel=new Dictionary<char,string>{
            {'r',"#C8353E"},{'y',"#FFC342"},{'b',"#965733"},{'o',"#F67A24"},{'t',"#32B9BE"},
            {'s',"#9DAECB"},{'k',"#2C2943"},{'w',"#E6F3FF"},{'g',"#409853"},{'l',"#9ACF39"},
            {'u',"#355DB6"},{'p',"#8652AF"},{'m',"#EA6A99"},{'a',"#EEB171"},{'z',"#413058"},
            {'j',"#6EEFE4"},{'e',"#CCA273"}
        };
        string kind,c,a,h;string[] spec;
        const string skin="#F3B788",glow="#7DFCF7";
        bool Has(string f){return spec!=null&&Array.IndexOf(spec,f,3)>=0;}
        bool Is(params string[] types){return types.Contains(kind);}
        public string Signature(){
            // Include topology, positions and materials, excluding the name and catalogue ID.
            unchecked{
                ulong sum=14695981039346656037UL;
                if(figure==55||figure==334||skyImported){
                    var posed=new Dictionary<Material,Pile>();Gather(root,Matrix3D.Identity,posed);
                    foreach(var patch in posed.Values)foreach(var p in patch.p)sum=(sum^(uint)(10000*(p.X+2*p.Y+3*p.Z)))*1099511628211UL;
                }
                foreach(var b in batches){
                    foreach(char t in b.Key)sum=(sum^t)*1099511628211UL;
                    foreach(var p in b.Value.Positions){
                        sum=(sum^(uint)(p.X*10000))*1099511628211UL;
                        sum=(sum^(uint)(p.Y*10000))*1099511628211UL;
                        sum=(sum^(uint)(p.Z*10000))*1099511628211UL;
                    }
                }
                return sum.ToString("X16");
            }
        }
        public int Articulations{get{return joints.Count;}}
        void Build(int id){
            spec=designs[id];kind=spec[1];c=enamel[spec[2][0]];a=enamel[spec[2][1]];h=enamel[spec[2][2]];
            var paint=Livery(id,c);c=paint[0];a=paint[1];h=paint[2];
            ReadVitals(id);
            if(champions.ContainsKey(id)){Champion(id);TraitBase(id);Body();return;}
            if(pairs.Contains(id))Pair(id);
            else if(id==55)ThreeBirds();
            else if(elders.Contains(id))Elder(id);
            else if(kind=="drake")Drake(id);
            else if(Is("beast")&&!Has("horse")&&(Has("blade")||Has("axe")||Has("spear")||Has("club")))Person();
            else if(Is("beast","rex","fish","bird"))Animal();
            else if(Is("worm","wyrm"))Coil();
            else if(Is("insect"))Insect();
            else if(Is("imp")&&(Has("fur")||Has("leaf")))Puffball();
            else if(id==140){PendulumRig();Body();}
            else if(Is("tank","machine","idol"))Construct();
            else if(Has("twin")&&kind=="girl"||Has("trio"))Sisters();
            else Person();
            TraitBase(id);
            Body();
            if(Has("tail")){
                Bone(root,P(0,.50,-.05),new Vector3D(.2,1,0),13,-16,30,-12,14,.9);
                Tube(c,1,0,.50,-.05,.032,.032,.03,.40,-.17,.027,.027,.13,.34,-.27,.021,.021,.23,.42,-.32,.016,.016,.25,.53,-.28,.011,.011);
                Edge(h,a,P(.25,.52,-.285),P(.26,.64,-.25),new Vector3D(.036,0,.01),new Vector3D(0,.004,.012),.35);Body();
            }
            if(Has("stitch"))for(int j=0;j<6;j++)
                Rod(ink,P(-.022,.60+.026*j,.094),P(.022,.606+.026*j,.094),.0035,.0035,5);
            if(Has("wind")||Has("water")||Has("thunder")&&kind=="idol"){
                Joint(P(0,.4,0),YAxis,35,147,90);
                for(int j=0;j<3;j++){
                    double v=2.094*j;
                    for(int t=0;t<10;t++){
                        double k=v+t*.157;
                        var p=P(.52*Math.Cos(k),.06+.014*t,.52*Math.Sin(k));
                        var q=P(.52*Math.Cos(k+.157),.074+.014*t,.52*Math.Sin(k+.157));
                        Rod(j==0?glow:a,p,q,.026-.002*t,.024-.002*t);
                    }
                }
                Body();
            }
            if(Has("gate")){
                foreach(int s in both)Block(a,s*.286,.334,.244,.04,.32,.052);
                for(int j=-2;j<3;j++)Rod(steel,P(.099*j,.046,.262),P(.099*j,.568,.262),.018,.021);
                Block(h,0,.574,.259,.35,.048,.061);
            }
            if(Has("heart")){
                var chest=chestAt==P(0,0,0)?P(0,.72,.10):chestAt;
                foreach(int s in both)Egg("#EF4883",chest.X+.017*s,chest.Y+.012,chest.Z,.022,.021,.015);
                Rod("#EF4883",chest+new Vector3D(0,.006,0),chest+new Vector3D(0,-.045,0),.031,0,8);
            }
            if(Has("face")){
                Egg(bone,0,.700,.080,.046,.052,.024);
                foreach(int s in both)Egg(ink,.018*s,.712,.102,.010,.007,.005);
                Egg(ink,0,.682,.102,.012,.010,.004);
            }
            if(Has("flame")||Has("fire")){
                // Banked tongues of flame rise behind the shoulders.
                for(int j=-3;j<=3;j++){
                    Bone(root,P(j*.055,.38,-.15),new Vector3D(.3,0,1),5,-10,16,-10,25,j);
                    double top=.92-.075*Math.Abs(j)+.04*(j&1),x=j*.062;
                    Tube(j%2==0?"#F0541E":"#FFA22E",1,x,.36,-.15,.012,.010,x*1.35+.012,.50,-.18,.040,.022,x*1.75-.010,.68,-.205,.028,.016,x*1.95+.016,top,-.19,.001,.001);
                    if(j%2==0)Tube("#FFE07A",1,x,.40,-.142,.007,.007,x*1.35+.010,.52,-.162,.021,.012,x*1.7,.68,-.182,.001,.001);
                }
                Body();
            }
        }
        void Drake(int id){
            if(wyrmkin.ContainsKey(id)){Wyrmkin(id);return;}
            Dragon(id,c,a,h,1);
            var head=headAt;double y=head.Y,z=head.Z;
            if(Has("rider")){Sit(trunkSeat);Rider(.575,-.085);}
            Sit(trunkSeat);
            if(Has("chain"))for(int j=0;j<11;j++){double v=(j-5)*.30;Tube(j%2==0?steel:alloy,1,.128*Math.Sin(v),.475-.035*Math.Cos(v),.005+.128*Math.Cos(v),.017,.010,.128*Math.Sin(v),.495-.035*Math.Cos(v),.005+.128*Math.Cos(v),.017,.010);}
            if(Has("cannon"))foreach(int s in both)ShoulderGun(.125*s,.645,-.04);
            if(Has("armor")||Has("bone")||Has("skull")){
                string plateColor=Has("armor")?steel:bone;
                for(int j=0;j<5;j++)Tube(plateColor,.9,0,.335+.052*j,-.068+.020*j,(.139-.004*j)*bulk,.134*bulk-.006*j,0,.353+.052*j,-.061+.020*j,(.140-.004*j)*bulk,.135*bulk-.006*j);
                foreach(int s in both)Tube(plateColor,.85,.095*s,.575,.020,.050,.056,.128*s,.545,.026,.046,.052);
            }
            if(Has("shell"))Tube(a,.9,0,.30,-.14,.120,.105,0,.43,-.085,.150,.112,0,.55,-.040,.105,.075);
            if(Has("rock"))for(int j=0;j<9;j++){double t=j*2.4;Tube(j%2==0?a:h,.5,.10*Math.Sin(t),.36+.024*j,-.10-.02*Math.Cos(t),.036,.034,.115*Math.Sin(t),.405+.024*j,-.125-.02*Math.Cos(t),.022,.020);}
            foreach(int s in both){
                if(Has("star")||Has("crystal"))for(int j=0;j<4;j++)Edge(j%2==0?glow:bone,"#8CC9E8",P(s*(.045+.028*j),.575-.020*j,-.075),P(s*(.095+.075*j),.80-.065*j,-.165),new Vector3D(.020,0,.010),new Vector3D(0,0,.014),.72);
                if(Has("spike"))for(int j=0;j<3;j++)Tube(bone,1,s*(.095+.012*j),.555-.055*j,.01,.018,.018,s*(.155+.012*j),.605-.060*j,-.01,.010,.010,s*(.185+.012*j),.665-.065*j,-.035,.001,.001);
                if(Has("feather"))for(int j=0;j<5;j++)Quill(j%2==0?h:a,c,P(s*(.05+.012*j),.565-.012*j,-.06),P(s*(.15+.032*j),.50-.07*j,-.17),.034,new Vector3D(0,.4,1));
                if(Has("flower"))Flower(s*.105,.535,.085,.44);
                if(Has("thorn")||Has("bat"))for(int j=0;j<4;j++)Tube(Has("thorn")?a:bone,1,s*.10,.52-.05*j,-.05,.013,.013,s*(.17+.01*j),.53-.055*j,-.09,.001,.001);
            }
            Badge(0,.478,.128*bulk,.024);
            if(headSeat!=null){
                Sit(headSeat);
                if(Has("hat")){string keep=c;c=h;Tube(a,1,0,y+.075,z-.02,.125,.125,0,y+.083,z-.02,.120,.120);Tube(c,1,0,y+.080,z-.02,.072,.072,0,y+.165,z-.035,.050,.050,-.03,y+.235,z-.065,.022,.022,-.075,y+.250,z-.10,.002,.002);c=keep;}
                if(Has("mane"))Mane(0,y-.025,z-.07,.58);
                if(Has("crown"))for(int j=-2;j<=2;j++)Edge(gold,brass,P(.026*j,y+.075,z-.01),P(.045*j,y+.185-.02*Math.Abs(j),z-.05),new Vector3D(.016,0,0),new Vector3D(0,.004,.007),.3);
                if(Has("crest"))for(int j=0;j<5;j++)Edge(h,a,P(0,y+.070-.012*j,z+.02-.05*j),P(0,y+.19-.03*j,z-.05-.06*j),new Vector3D(0,.006,.026),new Vector3D(.008,0,0),.3);
            }
            Body();
        }
        void Badge(double x,double y,double z,double r){
            Egg(gold,x,y,z,r,r*1.14,r*.39);
            Egg(Has("gem")?c:h,x,y,z+.23*r,.78*r,.84*r,r*.41);
            Egg(bone,x-.23*r,y+.36*r,z+.61*r,r*.15,r*.15,r*.08);
        }
        void Flower(double x,double y,double z,double k){
            for(int j=0;j<9;j++){
                double v=j*6.283/9;
                Egg(j%2==0?a:h,x+k*.088*Math.Sin(v),y+k*.088*Math.Cos(v),z,.051*k,.062*k,.042*k);
            }
            Egg(gold,x,y,z+.032*k,.058*k,.058*k,.051*k);
        }
        void Cannon(double x,double y,double z){
            Rod(ink,P(x,y,z-.32),P(x,y+.04,z+.24),.108,.082);
            Rod(steel,P(x,y+.032,z+.133),P(x,y+.04,z+.25),.095,.099);
            Egg(ink,x,y+.04,z+.251,.072,.072,.012);Egg(a,x,y+.04,z+.26,.035,.035,.009);
        }
        void Sisters(){
            int n=Has("trio")?3:2;
            if(n==3)Wings(root,.56,-.10,.9);Body();
            for(int j=0;j<n;j++){
                double x=(j-(n-1)*.5)*.352,z=Math.Abs(x)*-.35;
                Joint(P(x,.2,z),new Vector3D(0,0,1),2+j,9*(j==0?1:-1),28);
                string gown=j==0?c:a,trim=j==0?a:c;cloth=gown;
                pleat=.07;Tube(gown,1,x,.010,z,.150,.140,x,.12,z,.122,.114,x,.32,z,.074,.068,x,.44,z,.058,.052);pleat=0;
                Tube(trim,1,x,.008,z,.156,.146,x,.030,z,.150,.140);
                Tube(gown,1,x,.42,z,.060,.052,x,.50,z,.068,.054,x,.565,z,.083,.058,x,.605,z,.060,.042);
                Tube(trim,1,x,.435,z,.064,.056,x,.452,z,.063,.055);Tube(skin,1,x,.60,z,.026,.026,x,.665,z,.024,.025);
                foreach(int s in both){
                    Tube(gown,1,x+.075*s,.590,z,.029,.030,x+.112*s,.500,z+.012,.026,.027,x+.105*s,.450,z+.075,.034,.036);
                    Hand(s,x+.096*s,.440,z+.105,skin,.78,true);
                }
                string temp=h;if(j==0)h=gold;
                Head(x,.715,z,.58,skin,false);h=temp;
            }Body();
        }
        void Block(string color,double x,double y,double z,double X,double Y,double Z){
            // Chamfered box: six faces, twelve edges and eight corners catch light.
            double e=Math.Min(X,Math.Min(Y,Z))*.17;
            Func<double,double,double,Point3D> v=(i,j,k)=>P(x+i,y+j,z+k);
            Action<Point3D,Point3D,Point3D,Point3D> quad=(p,q,r,s)=>{Facet(color,p,q,r);Facet(color,p,r,s);};
            foreach(int s in both){
                quad(v(-X+e,-Y+e,s*Z),v(X-e,-Y+e,s*Z),v(X-e,Y-e,s*Z),v(-X+e,Y-e,s*Z));
                quad(v(s*X,-Y+e,-Z+e),v(s*X,-Y+e,Z-e),v(s*X,Y-e,Z-e),v(s*X,Y-e,-Z+e));
                quad(v(-X+e,s*Y,-Z+e),v(X-e,s*Y,-Z+e),v(X-e,s*Y,Z-e),v(-X+e,s*Y,Z-e));
                foreach(int u in both){
                    quad(v(s*(X-e),u*Y,-Z+e),v(s*(X-e),u*Y,Z-e),v(s*X,u*(Y-e),Z-e),v(s*X,u*(Y-e),-Z+e));
                    quad(v(-X+e,s*(Y-e),u*Z),v(X-e,s*(Y-e),u*Z),v(X-e,s*Y,u*(Z-e)),v(-X+e,s*Y,u*(Z-e)));
                    quad(v(s*(X-e),-Y+e,u*Z),v(s*(X-e),Y-e,u*Z),v(s*X,Y-e,u*(Z-e)),v(s*X,-Y+e,u*(Z-e)));
                    foreach(int w in both)Facet(color,v(s*(X-e),u*(Y-e),w*Z),v(s*X,u*(Y-e),w*(Z-e)),v(s*(X-e),u*Y,w*(Z-e)));
                }
            }
        }
        // Low cruiser: round tyres, spoked rims, swept frame, tank, saddle, fork and twin exhausts.
        void Motorbike(){
            bool grim=Has("skull");
            foreach(int q in both){
                double z=q*.300,r=q>0?.150:.158,w=q>0?.040:.058;
                Joint(P(0,r,z),new Vector3D(1,0,0),1,0,0);
                var v=new List<double>();
                for(int i=0;i<=20;i++){double t=i*Math.PI/10;v.AddRange(new[]{0,r+(r-.036)*Math.Cos(t),z+(r-.036)*Math.Sin(t),w,.036});}
                Sweep(ink,1,10,v.ToArray());
                Rod(steel,P(-w*.9,r,z),P(w*.9,r,z),.030,.030,12);
                for(int i=0;i<8;i++){double t=i*Math.PI/4;Rod(i%2==0?gold:steel,P(0,r,z),P(0,r+(r-.05)*Math.Cos(t),z+(r-.05)*Math.Sin(t)),.012,.009,6);}
                Body();
                // Mudguard.
                v.Clear();for(int i=0;i<=8;i++){double t=-1.25+2.2*i/8-(q>0?-.25:.35);v.AddRange(new[]{0,r+(r+.022)*Math.Cos(t),z+(r+.022)*Math.Sin(t),w+.016,.010});}
                Sweep(c,1,10,v.ToArray());
            }
            Tube(steel,1,0,.170,-.290,.030,.026,0,.215,-.110,.046,.040,0,.205,.060,.046,.040,0,.330,.170,.030,.030);
            for(int j=0;j<4;j++)Tube(j%2==0?steel:ink,.8,0,.150+.034*j,-.020,.074-.006*j,.090-.008*j,0,.166+.034*j,-.020,.074-.006*j,.090-.008*j);
            Tube(c,1,0,.335,-.030,.040,.030,0,.365,.030,.088,.066,0,.372,.110,.084,.066,0,.352,.190,.034,.030);
            Tube(a,.8,0,.345,-.330,.030,.012,0,.330,-.250,.070,.024,0,.322,-.120,.078,.028,0,.350,-.020,.050,.020);
            foreach(int s in both){
                Tube(steel,1,.052*s,.150,.300,.014,.014,.050*s,.300,.225,.015,.015,.046*s,.440,.160,.014,.014);
                Tube(steel,1,.030*s,.440,.165,.013,.013,.130*s,.470,.130,.013,.013,.185*s,.445,.070,.013,.013);
                Rod(ink,P(.160*s,.460,.095),P(.215*s,.430,.035),.020,.018,10);
                Tube(steel,1,.070*s,.140,.020,.020,.020,.105*s,.100,-.120,.024,.024,.110*s,.135,-.330,.030,.030,.110*s,.165,-.430,.036,.036);
                Rod(ink,P(.110*s,.164,-.428),P(.110*s,.166,-.436),.028,.028,10);
            }
            if(grim){
                // Bone cowl with hollow sockets and a trailing spray of quills.
                Egg(bone,0,.400,.235,.092,.082,.082);Egg(bone,0,.345,.275,.058,.036,.052);
                foreach(int s in both){Egg(ink,.040*s,.405,.300,.024,.022,.018);Egg(glow,.040*s,.405,.312,.010,.010,.010);}
                for(int j=-2;j<=2;j++)Rod(teeth,P(.018*j,.335,.318),P(.018*j,.306,.322),.008,.002,6);
                for(int j=-2;j<=2;j++)Quill(h,a,P(.022*j,.345,-.320),P(.085*j,.560-.022*j*j,-.560),.034,new Vector3D(0,1,.4));
            }else{
                // Horned visor and angular fairing.
                Tube(a,.7,0,.330,.300,.052,.034,0,.400,.262,.086,.056,0,.475,.185,.060,.030);
                Egg(glow,0,.372,.322,.034,.022,.018);
                foreach(int s in both){
                    Tube(h,1,.060*s,.430,.235,.024,.024,.130*s,.480,.265,.018,.018,.150*s,.560,.300,.003,.003);
                    Edge(a,c,P(.070*s,.360,.260),P(.170*s,.250,.080),new Vector3D(0,.050,.010),new Vector3D(.010*s,0,0),.3);
                    Edge(h,a,P(.075*s,.330,-.250),P(.150*s,.430,-.430),new Vector3D(0,.026,0),new Vector3D(.010,0,0),.25);
                }
            }
            Rider(.375,-.150);Body();
            // Helmets tell the two riders apart.
            foreach(int s in both)
                if(grim)Edge(h,a,P(.030*s,.625,-.160),P(.095*s,.735,-.270),new Vector3D(0,.026,0),new Vector3D(.010,0,0),.25);
                else Tube(h,1,.040*s,.620,-.145,.018,.018,.098*s,.650,-.135,.014,.014,.105*s,.725,-.110,.002,.002);
        }
        void PendulumRig(){
            // Wheeled siege frame. The crescent blade swings from the top housing.
            Block(a,0,.170,0,.235,.045,.250);Block(c,0,.235,-.02,.180,.032,.190);
            foreach(int s in both)foreach(int q in both){
                Rod(ink,P(.215*s,.105,.175*q),P(.275*s,.105,.175*q),.105,.105,18);
                Rod(steel,P(.212*s,.105,.175*q),P(.282*s,.105,.175*q),.060,.060,12);Egg(gold,.284*s,.105,.175*q,.018,.026,.026);
                Tube(c,.7,.190*s,.240,.160*q,.028,.030,.150*s,.560,.080*q,.024,.026,.110*s,.835,.020*q,.026,.028);
            }
            foreach(int s in both)Tube(a,.7,.172*s,.430,-.110,.016,.016,.172*s,.430,.110,.016,.016);
            Tube(c,.8,-.190,.850,0,.066,.082,.190,.850,0,.066,.082);foreach(int s in both)Egg(gold,.196*s,.850,0,.026,.052,.052);
            Block(a,0,.905,-.005,.095,.045,.085);Eye(0,.905,.084,.036,glow);
            foreach(int s in both)Tube(steel,1,.075*s,.930,-.02,.020,.020,.130*s,1.000,-.05,.004,.004);
            Bone(root,P(0,.850,0),new Vector3D(0,0,1),13,-46,58,18,70);
            Tube(steel,1,0,.850,.020,.020,.020,0,.480,.020,.017,.017);Egg(gold,0,.480,.020,.040,.040,.034);
            for(int i=0;i<16;i++){
                Func<int,double> ang=k=>-1.12+2.24*k/16.0;Func<int,double> rim=k=>.150+.085*Math.Cos(ang(k)*1.35);
                double A=ang(i),B0=ang(i+1),x0=.215*Math.Sin(A),x1=.215*Math.Sin(B0),y0=.560-.235*Math.Cos(A),y1=.560-.235*Math.Cos(B0);
                double u0=.500-rim(i)*.35*Math.Cos(A),u1=.500-rim(i+1)*.35*Math.Cos(B0),w0=x0*.92,w1=x1*.92;
                foreach(int s in both){
                    double z=.020+.016*s;
                    Facet(steel,P(w0,u0,z),P(x0,y0,.020),P(x1,y1,.020));Facet(steel,P(w0,u0,z),P(x1,y1,.020),P(w1,u1,z));
                }
                Facet(gold,P(w0,u0,.004),P(w0,u0,.036),P(w1,u1,.036));Facet(gold,P(w0,u0,.004),P(w1,u1,.036),P(w1,u1,.004));
            }
        }
        void OilLamp(){
            Joint(P(0,.02,0),YAxis,2,10,-14);
            Tube(a,1,0,.010,0,.150,.150,0,.032,0,.146,.146,0,.060,0,.080,.080,0,.105,0,.056,.056,0,.135,0,.070,.070);
            Tube(c,1,0,.125,0,.066,.066,0,.170,0,.168,.176,0,.240,0,.226,.236,0,.305,0,.210,.220,0,.360,0,.140,.146,0,.385,0,.112,.116);
            foreach(double y in new[]{.200,.300})Tube(gold,1,0,y-.010,0,y<.25?.203:.217,y<.25?.212:.227,0,y+.010,0,y<.25?.217:.209,y<.25?.226:.219);
            for(int i=0;i<10;i++){double t=i*Math.PI/5;Egg(i%2==0?h:gold,.226*Math.Sin(t),.250,.236*Math.Cos(t),.020,.026,.020);}
            Tube(c,1,0,.215,.170,.082,.070,0,.225,.270,.058,.050,0,.285,.365,.040,.036,0,.370,.430,.036,.032,0,.400,.470,.046,.026);
            Egg(ink,0,.408,.476,.030,.012,.018);
            Tube(a,1,0,.330,-.180,.022,.022,0,.400,-.300,.022,.022,0,.330,-.400,.021,.021,0,.225,-.360,.019,.019,0,.190,-.235,.017,.017);
            Joint(P(0,.385,0),new Vector3D(1,0,0),2,8,-20);
            Tube(a,1,0,.382,0,.122,.126,0,.400,0,.118,.122,0,.440,0,.074,.076,0,.465,0,.026,.026,0,.485,0,.030,.030,0,.520,0,.004,.004);
            Body();Joint(P(0,.42,.47),new Vector3D(0,0,1),3,16,30);
            for(int i=0;i<7;i++){double t=i/6.0;Egg(glow,.045*Math.Sin(t*5),.440+.250*t,.475-.070*t,.030*(1.1-t)+.006,.044*(1.1-t)+.008,.024*(1.1-t)+.006);}
        }
        void Piper(){
            // A small spirit that lives in a banded jar and plays a long pipe.
            Tube(c,1,0,.010,0,.110,.110,0,.050,0,.170,.170,0,.150,0,.228,.228,0,.245,0,.206,.206,0,.300,0,.130,.130,0,.330,0,.122,.122,0,.350,0,.146,.146);
            foreach(double y in new[]{.090,.215})Tube(gold,1,0,y-.011,0,.205,.205,0,y+.011,0,y<.1?.217:.222,y<.1?.217:.222);
            for(int i=0;i<8;i++){double t=i*Math.PI/4;Edge(a,h,P(.228*Math.Sin(t),.185,.228*Math.Cos(t)),P(.224*Math.Sin(t),.110,.224*Math.Cos(t)),new Vector3D(.022*Math.Cos(t),0,-.022*Math.Sin(t)),new Vector3D(.006*Math.Sin(t),0,.006*Math.Cos(t)),.4);}
            var waist=Joint2(P(0,.33,0));
            Tube(skin,1,0,.310,0,.075,.070,0,.400,0,.092,.078,0,.490,0,.112,.082,0,.545,0,.070,.056,0,.590,.005,.040,.040);
            Tube(a,1,0,.340,0,.100,.092,0,.365,0,.098,.088);
            foreach(int s in both){
                Tube(skin,1,.098*s,.520,0,.036,.036,.165*s,.440,.050,.030,.030,s>0?.050:-.045,s>0?.455:.500,s>0?.235:.170,.024,.024);
                Tube(gold,1,.150*s,.452,.042,.036,.036,.158*s,.440,.052,.036,.036);
            }
            Head(0,.700,.010,.92,skin,false);
            Tube("#8A5F3C",1,0,.655,.110,.014,.014,0,.560,.170,.018,.018,0,.420,.260,.022,.022,0,.330,.330,.034,.034,0,.300,.360,.056,.050);
            for(int j=0;j<4;j++)Egg(ink,0,.555-.045*j,.192+.029*j,.007,.007,.007);
            Hand(1,.030,.455,.262,skin,.72,true);Hand(-1,-.030,.525,.205,skin,.72,true);
            for(int j=0;j<4;j++)Tube(j%2==0?h:a,1,.004*j,.772+.030*j,-.004,.112-.014*j,.112-.014*j,0,.796+.030*j,-.008,.104-.016*j,.104-.016*j);
            Badge(0,.800,.108,.026);Sit(waist);
        }
        Seat Joint2(Point3D p){Bone(root,p,new Vector3D(.3,1,0),1.8,10,-16,16,34);return Here();}
        void Construct(){
            if(Is("tank")&&Has("rider")&&Has("wheel")){Motorbike();Body();return;}
            if(Has("lamp")){OilLamp();Body();return;}
            if(Has("pipe")){Piper();Body();return;}
            if(Has("wing"))Wings(root,.53,-.06,1.0);Body();
            if(Is("tank")||Has("fortress"))foreach(int s in both){
                int n=Has("wheel")?1:3;
                for(int j=0;j<n;j++){
                    double z=n==1?s*.265:(j-1)*.233,w=n==1?0:.218*s;
                    Rod(ink,P(w-.089,.149,z),P(w+.089,.149,z),.154,.154,16);
                    Rod(steel,P(w-.094,.149,z),P(w+.094,.149,z),.083,.083,10);
                }
            }
            if(Has("rider"))Rider(.545,-.05);Body();
            Joint(P(0,.215,0),new Vector3D(.17,1,0),6,36,82);
            if(Has("wall")||Has("grave")){
                Tube(a,.55,0,.02,0,.270,.170,0,.07,0,.262,.162);
                // Staggered blocks with open joints.
                for(int r=0;r<5;r++)for(int j=0;j<3;j++){double x=(j-1)*.165+(r%2==0?0:.055);Block((r*3+j)%4==0?a:c,Math.Max(-.19,Math.Min(.19,x)),.130+r*.108,.006*((r+j)%3),.078,.051,.108);}
                Block(a,0,.665,0,.250,.026,.130);
                if(Has("wall"))for(int i=0;i<13;i++)Egg(c,.218*Math.Sin(i*2),.083+.05*i,.162,.065,.108,.028);
                else Flower(0,.441,.16,1.26);
            }else if(Has("mirror")||Has("guard")){
                Egg(a,0,.471,0,.326,.45,.101);Egg(c,0,.471,.067,.265,.368,.065);Eye(0,.475,.13,.084,h);
            }else if(Has("die")||Has("slots")||Has("chest")){
                // Cabinet on feet with a framed window, corner posts and side trim.
                Block(c,0,.330,0,.215,.235,.170);Block(a,0,.075,0,.235,.040,.190);Block(a,0,.590,0,.235,.034,.190);
                foreach(int s in both){
                    foreach(int q in both){Tube(gold,.8,.215*s,.10,.170*q,.022,.022,.215*s,.58,.170*q,.022,.022);Egg(gold,.200*s,.025,.155*q,.036,.030,.036);}
                    for(int j=0;j<3;j++)Block(a,.218*s,.22+.11*j,0,.012,.034,.110);
                }
                Block(ink,0,.400,.168,.185,.078,.014);Block(gold,0,.488,.176,.200,.014,.016);Block(gold,0,.312,.176,.200,.014,.016);
                for(int j=-1;j<2;j++){Tube(bone,.9,j*.118-.046,.400,.165,.066,.030,j*.118+.046,.400,.165,.066,.030);Egg(j==0?h:a,j*.118,.400,.196,.030,.034,.012);}
                if(Has("slots")){
                    Tube(steel,1,.235,.36,0,.016,.016,.300,.40,.02,.014,.014,.305,.56,.03,.012,.012);Egg("#D9483B",.305,.59,.03,.036,.036,.036);
                    Tube(c,.8,0,.600,0,.190,.150,0,.660,0,.150,.115,0,.700,0,.070,.055);Badge(0,.660,.120,.034);
                    Block(steel,0,.205,.176,.110,.020,.022);
                }
                if(Has("chest")){Tube(c,.8,-.215,.615,0,.105,.165,.215,.615,0,.105,.165);foreach(int s in both)Tube(gold,.8,.13*s-.016,.618,0,.112,.172,.13*s+.016,.618,0,.112,.172);Badge(0,.560,.190,.036);}
                if(Has("die")){Egg(a,0,.735,0,.120,.115,.118);Eye(0,.735,.108,.046,ink);}
                if(Has("chest"))for(int j=-2;j<=2;j++)Rod(bone,P(.080*j,.478,.200),P(.080*j,.418,.206),.020,0);
            }else if(Has("lamp")||Has("pipe")){
                Egg(c,0,.297,0,.333,.181,.196);Rod(a,P(0,.41,0),P(0,.586,0),.184,.011);
                Rod(c,P(.211,.312,0),P(.509,.529,0),.108,.044);
                Rod(h,P(-.172,.306,0),P(-.418,.507,0),.091,.131);
            }else if(Has("fist")){
                Egg(c,0,.32,0,.267,.234,.166);
                for(int j=0;j<4;j++)Egg(j%2==0?c:a,(j-1.5)*.117,.545,0,.071,.157,.121);
                Egg(h,-.227,.401,.131,.079,.153,.106);
            }else{
                if(Is("idol")||Has("head")){
                    Head(0,.50,0,1.85,c,false);
                    Rod(a,P(0,.04,0),P(0,.317,0),.201,.336,8);
                    foreach(int s in both)Rod(h,P(0,.344,0),P(s*.397,.702,-.062),.144,.016);
                }else{
                    Block(c,0,.302,0,.227,.122,.265);
                    Egg(a,0,.437,0,.203,.133,.242);
                    if(Has("blade"))foreach(int s in both)
                        Rod(steel,P(s*.181,.321,.229),P(s*.373,.35,.643),.062,0,4);
                    if(Has("jet"))foreach(int v in both){
                        Rod(h,P(v*.17,.32,-.033),P(v*.58,.43,-.221),.088,.014,4);
                        Rod(a,P(v*.114,.414,-.115),P(v*.18,.69,-.314),.074,0,4);
                        if(Has("ears"))Rod(h,P(.092*v,.489,.12),P(.192*v,.598,.102),.057,0);
                    }
                    if(Has("jet"))Rod(c,P(0,.316,.172),P(0,.348,.644),.177,.006,6);
                    if(Has("drill"))Rod(steel,P(0,.317,.235),P(0,.291,.718),.153,0,7);
                    if(Has("cannon")||Has("gun"))foreach(int s in Has("twin")?both:new[]{0})Cannon(s*.142,.537,.132);
                    if(Has("fortress"))foreach(int s in both)Block(steel,.209*s,.561,-.122,.064,.209,.071);
                    if(Has("shell"))Head(0,.30,.33,.80,c,true);
                }
            }
            Body();
        }
    }
}
