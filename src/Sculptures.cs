using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Media3D;

partial class Studio {
    // All parts are built in model space. Each joint has its own material batches.
    static readonly HashSet<int> carved=new HashSet<int>{
        16,17,18,19,62,63,115,307,310,288,311,318,320,327,112,174,175,176,186,120,322,113,
        4,7,8,9,10,51,61,64,82,96,116,128,159,182,203,224,225,274,275,289,314,340
    };
    void ModelChecks(int part=0,int parts=1,int[] only=null){
        var checks=new List<string>();
        var ids=carved.OrderBy(k=>k).Concat(designs.Keys.OrderBy(k=>k)).ToArray();
        if(ids.Length!=331||ids.Distinct().Count()!=331)throw new Exception("Sculpt registry");
        if(only!=null)ids=only;
        for(int p=0;p<(ids.Length+10)/11;p++){
            if(p%parts!=part)continue;
            stage.Children.Clear();Backdrop(stage,610,324);
            Text(stage,"N A T I V E    /    M O N S T E R    S T U D I E S",42,28,16,Teal,830,true);
            for(int j=0;j<(only==null?11:8)&&11*p+j<ids.Length;j++){
                int id=ids[11*p+j],x=25+j%4*309,y=57+j/4*231,w=293,h=194;
                if(only!=null){x=10+j%4*316;y=30+j/4*360;w=310;h=330;}
                var model=new Carving(id);
                if(model.Articulations==0)throw new Exception("Missing joints "+id);
                checks.Add(id+"\t"+model.Articulations+"\t"+model.Signature());
                model.Move(.8,1,0);model.Move(.7,0,1);model.Move(.3,0,0);
                if(!(model.root.Bounds.SizeY>.35))throw new Exception("Invalid figure "+id);
                PreviewSculpture(id,x,y,w,h);
                Center(FindCard(id).name,x,y+h-1,w,16,White);
            }
            Snapshot((only==null?"arena-models":"pick")+(1+p));
        }
        if(only==null)System.IO.File.WriteAllLines("../lab/sculpt-checks"+(parts>1?"."+part:"")+".tsv",checks);
        SetupDraw();
    }
    sealed partial class Carving {
        const string ink="#151728",bone="#FFF6E0",steel="#C1D0EE",gold="#F1AD31",teeth="#F9F1DC";
        public Model3DGroup root=Group();
        readonly List<Action<Beat>> joints=new List<Action<Beat>>();
        readonly Dictionary<string,GeometryModel3D> surfaces=new Dictionary<string,GeometryModel3D>();
        readonly ScaleTransform3D breath=new ScaleTransform3D();
        readonly Dictionary<string,Shell> batches=new Dictionary<string,Shell>();
        Model3DGroup part;
        int serial;
        static Point3D P(double x,double y,double z){return new Point3D(x,y,z);}
        public Carving(int id){
            part=root;ReadVitals(id);
            coat=id==128||id==203||id==224||id==225||id==243||id==4||id==7?'h':id>=62&&id<=63||id==9?'e':id==8||id==159||id==64?'k':id==120?'s':id==51||id==275||id==314||id==214||id==344?'f':id==115||id==307||id==310?'k':id==288||id==311||id==318||id==320||id==327?'c':id==35||id==80||id==81?'h':carved.Contains(id)&&!designs.ContainsKey(id)&&id!=82&&id!=116&&!(id>=174&&id<=176)&&id!=112&&id!=186&&!(id>=16&&id<=19)?'h':'m';
            if(ImportedFang(id))SilverFang();
            else if(id==243&&HasSkyMesh())SkyMesh();
            else if(ImportedGod(id))DivineMesh(id);
            else if(ImportedCurse(id))CurseFlight(id==34);
            else if(id==36)CursedRelic();
            else if(ImportedKnight(id)){if(id==118)LusterFlight();else ChaosRig();}
            else if(id==171)ChaosEffigy();
            else if(id==34||id==61||id==99||id==178||id==213||id==352)HeraldDragon(id);
            else if(id==290||id==354||id==356)SwordBearer(id);
            else if(id==55||id==334)Flock(id==334);
            else if(id==138)FamiliarDrake();
            else if(id==175||id==176)Parasite(id==176);
            else if(id==180)Psychic();
            else if(id==276)BattlePlate(false);
            else if(ImportedGate(id))GateFigure(id);
            else if(id>=124&&id<=127)Tribunal(id);
            else if(WorkshopCast(id))BuildCast(id);
            else if((id>=215&&id<=220)||(id>=256&&id<=258))HeroFigure(id);
            else if(id==328||id==272)Synchro(id==272);
            else if(originals.Contains(id))Original(id);else if(garden.Contains(id))Garden(id);else if(prisms.Contains(id))Prism(id);else if(depths.Contains(id))Deep(id);else if(boneyard.Contains(id))Graveborn(id);else if(barrow.Contains(id))Barrowborn(id);else if(relics3.Contains(id))Relicborn(id);else if(fiends3.Contains(id))Fiendborn(id);else if(id==334)StuntBird();else if(id==177){DragonKeeper();Body();}else if(id==90){WindSpirit();Body();}else switch(id){
            case 16:case 17:case 18:case 19:Relic(id);break;
            case 62:case 63:Sea(id);break;
            case 115:case 307:case 310:Penguin(id);break;
            case 288:case 311:case 318:case 320:case 327:Bloom(id);break;
            case 112:case 174:case 175:case 176:case 186:Machine(id);break;
            case 120:Labyrinth();break;
            case 322:SkullDie();break;
            case 113:Dragon(id,"#C65627","#D7A55A","#932324",3);break;
            case 4:Dragon(id,"#EE7226","#FFCE97","#973024",1);break;
            case 7:Dragon(id,"#278ED7","#BDEFFF","#154692",1);break;
            case 10:Dragon(id,"#15775E","#F9CE6A","#6DB940",1);break;
            case 61:Dragon(id,"#BC5422","#EC8573","#7B3120",1);break;
            case 96:Dragon(id,"#C5CC22","#FFEA69","#A9E045",1);break;
            case 182:Dragon(id,"#25894C","#FDD763","#B4C337",2);break;
            case 203:case 224:case 225:case 243:Serpent(id);break;
            case 35:case 80:case 81:Mounted(id);break;
            case 118:BlackLuster();break;
            case 283:DarkRuler();break;
            case 244:Titan();break;
            case 245:case 296:SunGod(id==296);break;
            case 204:case 205:case 206:case 226:case 227:case 228:case 229:case 230:UnionMachine(id);break;
            case 214:case 344:Winged(id==344);break;
            case 347:case 348:case 349:case 350:Magnetic(id);break;
            case 999:Orb();break;
            case 192:case 193:case 194:case 195:case 196:case 197:case 198:case 199:case 200:case 201:Treasure(id);break;
            case 274:Dragon(id,"#A6D8F7","#ECF9FF","#448DC9",1);break;
            case 289:Dragon(id,"#56607C","#9E9CC5","#873E5D",5);break;
            case 340:Dragon(id,"#73417B","#CC558F","#311D58",1);break;
            case 8:case 159:Mushroom(id);break;
            case 9:Shade();Body();break;
            case 64:Cocoon();break;
            case 82:Samurai();break;
            case 116:Shield();break;
            case 128:Worm();break;
            default:if(designs.ContainsKey(id))Build(id);else Small(id);break;
            }
            if(!designs.ContainsKey(id))TraitBase(id);
            Finish();
            root.Transform=settle;var bounds=root.Bounds;
            double size=1/Math.Max(bounds.SizeY,Math.Max(bounds.SizeX*.70,bounds.SizeZ*.72));
            size=Scale(size);if(swarm.ContainsKey(id))size=Math.Min(size,1.08/bounds.SizeX);
            if(id==180)size=1.09/bounds.SizeY;
            else if(kind=="idol"||kind=="tank"||kind=="machine"||id==120)size*=.86;
            root.Transform=new Transform3DGroup{Children={settle,drive,new TranslateTransform3D(0,-bounds.Y,0),new ScaleTransform3D(size,size,size),breath}};
            if(anime&&id!=55&&id!=334&&!skyImported)ToonFigure(root,id+(bare?"b":""));
        }
        public void Move(double clock,double strike,double fall){
            Pose(new Beat{clock=clock,wind=Math.Max(0,-strike),strike=Math.Max(0,strike),fall=fall});
        }
        public void Pose(Beat q){
            foreach(var animate in joints)animate(q);
            double b=.009*Math.Sin(q.clock*2.15)*(1-q.fall);
            breath.ScaleY=1+b-.055*q.hit+.02*q.wind;breath.ScaleX=breath.ScaleZ=1-b*.6+.030*q.hit-.01*q.wind;
        }
        // A jaw has its own release envelope and remains open for sustained attacks.
        public int jawCount;
        void Jaw(Model3DGroup parent,Point3D at,double angle,Vector3D? axis=null){
            jawCount++;
            part=Group();parent.Children.Add(part);serial=joints.Count+1;
            var hinge=new AxisAngleRotation3D(axis??X1,0);part.Transform=new RotateTransform3D(hinge,at);
            joints.Add(q=>hinge.Angle=angle*JawOpen(q)+1.2*Math.Sin(q.clock*2.7));
        }
        void Joint(Point3D at,Vector3D axis,double idle,double action,double fall=0){
            Hinge(root,at,axis,idle,action,fall);
        }
        void Hinge(Model3DGroup parent,Point3D at,Vector3D axis,double idle,double action,double fall){
            part=Group();parent.Children.Add(part);serial=joints.Count+1;
            var rot=new AxisAngleRotation3D(axis,0);
            part.Transform=new RotateTransform3D(rot,at);
            double phase=at.Y*1.1-at.Z*.52;
            joints.Add(q=>rot.Angle=idle*Math.Sin(q.clock*2.6+phase)*(1-q.fall)+action*(q.strike-.38*q.wind-.30*q.hit)+fall*q.fall);
        }
        void Body(){part=root;serial=0;}
        Shell Batch(string color){
            Shell mesh;string key=serial+":"+color;
            if(!batches.TryGetValue(key,out mesh)){
                mesh=new Shell();batches[key]=mesh;
                var shape=new GeometryModel3D();surfaces[key]=shape;part.Children.Add(shape);
            }
            return mesh;
        }
        static void Tri(Shell m,int a,int b,int c){
            m.TriangleIndices.Add(a);m.TriangleIndices.Add(b);m.TriangleIndices.Add(c);
        }
        void Egg(string c,double x,double y,double z,double rx,double ry,double rz){
            var m=Batch(c);
            double big=Math.Max(rx,Math.Max(ry,rz));int k=m.Positions.Count,sides=big>.14?28:big>.05?20:big>.02?14:8,bands=sides/2;
            for(int j=0;j<=bands;j++){
                double v=Math.PI*(j/(double)bands-.5),r=Math.Cos(v),h=Math.Sin(v);
                for(int i=0;i<sides;i++){
                    double a=i*Math.PI*2/sides,u=Math.Sin(a)*r,w=Math.Cos(a)*r;
                    m.Positions.Add(P(x+rx*u,y+ry*h,z+rz*w));
                    var n=new Vector3D(u/rx,h/ry,w/rz);n.Normalize();m.Normals.Add(n);
                    if(j==bands)continue;
                    int l=k+j*sides+i,b=k+j*sides+(i+1)%sides;
                    Tri(m,l,b,l+sides);Tri(m,b,b+sides,l+sides);
                }
            }
        }
        void Rod(string c,Point3D a,Point3D b,double r,double tip,int count=14){
            var m=Batch(c);
            Vector3D axis=b-a;double len=axis.Length;axis.Normalize();
            var u=Vector3D.CrossProduct(axis,Math.Abs(axis.Y)<.95?YAxis:new Vector3D(1,0,0));u.Normalize();
            var v=Vector3D.CrossProduct(axis,u);
            int start=m.Positions.Count;
            for(int j=0;j<count;j++){
                double angle=j*Math.PI*2/count;
                var dir=u*Math.Cos(angle)+v*Math.Sin(angle);
                m.Positions.Add(a+dir*r);m.Positions.Add(b+dir*tip);
                var n=dir*len+axis*(r-tip);n.Normalize();m.Normals.Add(n);m.Normals.Add(n);
                int p=start+j*2,q=start+((j+1)%count)*2;
                Tri(m,p,q,p+1);Tri(m,q,q+1,p+1);
            }
            for(int j=1;j<count-1;j++){
                Tri(m,start,start+2*j+2,start+2*j);
                Tri(m,start+1,start+2*j+1,start+2*j+3);
            }
        }
        void Facet(string color,Point3D a,Point3D b,Point3D c){
            var m=Batch(color);int k=m.Positions.Count;
            var n=Vector3D.CrossProduct(b-a,c-a);n.Normalize();
            foreach(var p in new[]{a,b,c}){m.Positions.Add(p);m.Normals.Add(n);}
            Tri(m,k,k+1,k+2);
        }
        void Eye(double x,double y,double z,double r,string iris){
            Egg(bone,x,y,z,r,r*1.1,r*.57);Egg(iris,x,y,z+r*.31,r*.79,r*.89,r*.48);
            Egg(ink,x,y,z+r*.67,r*.52,r*.64,r*.26);
            Egg("#FFFFFF",x-r*.18,y+r*.25,z+r*.92,r*.19,r*.2,r*.07);
        }
        static readonly int[] both={-1,1};
        void Relic(int id){
            bool arm=id>17;double s=id%2==0?1:-1;
            var a=P(-s*.41,.05,-.13);var b=P(s*.41,.05,-.13);var c=P(0,.92,-.13);
            Facet("#242068",a,b,c);Rod(gold,a,b,.018,.018);Rod(gold,b,c,.018,.018);Rod(gold,c,a,.018,.018);
            foreach(int side in both){
                Rod("#FFDC70",P(.336*side,.091,-.122),P(0,.808,-.122),.006,.006);
                for(int n=0;n<6;n++)Egg("#EBA545",side*(.351-.057*n),.12+n*.121,-.111,.012,.017,.007);
            }
            Joint(P(s*.10,.79,0),new Vector3D(1,0,0),5,-59,65);
            var shoulder=P(.097*s,.782,0);var knee=P(.077*s,.55,.061);var wrist=P(-.112*s,.291,.083);
            Rod("#C57A22",shoulder,knee,.119,.066);
            Egg(gold,shoulder.X,shoulder.Y,0,.13,.115,.126);Egg("#9D481E",knee.X,knee.Y,knee.Z,.083,.086,.084);
            Rod(gold,knee,wrist,.114,.064);
            Egg("#D63628",wrist.X,wrist.Y,wrist.Z,.095,.073,.085);
            var hand=Here();
            for(int j=0;j<3;j++){
                var pos=wrist+(knee-wrist)*(.02+j*.127);
                Loop(j==1?"#76232A":"#FFE782",pos,knee-wrist,.092+j*.004,.015,18);
            }
            Egg("#7B2318",wrist.X,.334,.178,.044,.058,.018);
            Egg("#F54B30",wrist.X,.334,.192,.028,.042,.014);
            if(arm){
                Egg(gold,-.136*s,.21,.091,.088,.07,.037);
                for(int i=-2;i<3;i++){
                    var knuckle=P(-.155*s+.039*i,.144+.010*Math.Abs(i),.125);
                    Rod(gold,P(-.14*s+.03*i,.2,.11),knuckle,.020,.016);
                    Egg("#AF5619",knuckle.X,knuckle.Y,.125,.018,.019,.018);
                    Hinge(hand.g,knuckle,X1,3,-61,24);
                    Rod("#FFD468",knuckle,P(-.18*s+.052*i,.072+.019*Math.Abs(i),.138),.016,.011);
                    Sit(hand);
                }
            }else{
                Rod(gold,wrist,P(-.116*s,.133,.127),.062,.084);
                Egg(gold,-.132*s,.118,.181,.113,.07,.183);
            }
            if(!arm)for(int j=-2;j<=2;j++)Egg("#FFCE5E",-.132*s+j*.038,.111,.337-.009*j*j,.019,.032,.038);
            for(int j=1;j<=7;j++){
                var link=P(wrist.X+s*.067*j,.30-.091*Math.Sin(j*.45),.098);
                Hinge(hand.g,link,X1,j*2,24,52);
                Loop(j%2==0?"#A73524":"#EF6133",link,j%2==0?Z1:new Vector3D(0,1,.28),.042,.011,14);
            }
        }
        void Sea(int id){
            bool jelly=id==63;
            string c=jelly?"#8BD8F8":"#C9BB78";
            Egg(c,0,.642,0,.341,.212,.341);
            Rod(c,P(0,.653,0),P(0,.938,0),.315,jelly?.048:.009,16);
            Egg(jelly?"#BBEEFB":ink,0,.548,0,.376,.076,.376);
            if(!jelly)foreach(int s in both)Eye(.111*s,.552,.324,.049,gold);
            for(int j=0;j<10;j++){
                double a=.62831853*j;var axis=new Vector3D(Math.Cos(a),0,Math.Sin(a));
                var p=P(0,.565,0)+axis*.198;
                Joint(p,Vector3D.CrossProduct(axis,YAxis),9,27,-26);
                for(int k=1;k<=8;k++){
                    double t=k/8.0;
                    var q=P(0,.566-.51*t+(jelly?0:.437*Math.Pow(t,3)),0)+axis*(.198+(jelly?.058*Math.Sin(8*t+a):.289*t));
                    Rod(c,p,q,.052-.028*t,.049-.029*t);
                    Egg(jelly?c:"#9B5436",q.X,q.Y,q.Z,.044-.017*t,.036,.044-.017*t);p=q;
                }
            }
        }
        void Penguin(int id){
            string blue=id==307?"#344158":"#243797";
            Egg(blue,0,.435,0,.259,.388,.246);
            Egg(bone,0,.405,.11,.217,.305,.154);
            Egg(blue,0,.701,.018,.214,.214,.201);
            Rod(gold,P(0,.645,.176),P(0,.611,.331),.062,.007,6);
            foreach(int s in both){
                Eye(.08*s,.721,.184,.054,"#379ABF");
                Egg(gold,.167*s,.047,.09,.112,.046,.16);
                if(id==115)Rod(blue,P(0,.735,.17),P(.316*s,.963,.107),.05,.006);
                if(id==307)Rod(ink,P(.073*s,.805,.102),P(.185*s,1.04,-.026),.089,0);
                if(id==310)Rod(steel,P(.18*s,.315,.12),P(.23*s,.286,.477),.102,.015);
                Joint(P(.11*s,.588,0),new Vector3D(0,0,1),s*17,s*69,-s*19);
                Rod(blue,P(.16*s,.563,0),P(.41*s,.297,.09),.095,.019);
            }
        }
        void Bloom(int id){
            string c=id==311?"#F76523":id==327?"#CC1B51":id==288?"#7E43B2":id==320?"#A63E65":"#EB6688";
            Rod("#347749",P(0,0,0),P(0,.616,0),.043,.031);
            for(int j=0;j<7;j++){
                var d=new Vector3D(Math.Cos(j*6.28/7),0,Math.Sin(j*6.28/7));
                var tip=P(0,.452,0)+d*.369;
                Rod("#358855",P(0,.125,0),tip,.068,.015,7);
                Rod("#76AB53",tip,tip+new Vector3D(0,.156,0),.035,0);
            }
            if(id==320)foreach(int s in both){
                a="#AC2448";h="#EF748A";
                Joint(P(0,.126,0),new Vector3D(0,1,.4),14*s,51*s,69);
                var p=P(0,.126,0);
                for(int l=0;l<14;l++){
                    var q=P(s*(.313+.17*Math.Sin(l*.347)),.166+l*.041,.12*Math.Cos(l*.434));
                    Rod("#286A45",p,q,.032,.029);
                    if(l%2==0)Rod(c,q,q+new Vector3D(s*.062,.061,.012),.019,0);
                    p=q;
                }
                Flower(p.X,p.Y,p.Z,.66);
            }
            Joint(P(0,.55,0),new Vector3D(1,0,0),6,31,76);
            for(int j=0;j<17;j++){
                double t=j*2.39996,r=.078+.186*j/17;
                Egg(j%2==0?c:"#AC1F48",r*Math.Cos(t),.714-.003*j,r*Math.Sin(t),.116,.147,.122);
            }
            if(id==288)Eye(0,.702,.307,.124,"#67CD5D");
            else Egg(gold,0,.788,.008,.113,.113,.113);
        }
        void Machine(int id){
            bool ball=id==186,mask=id>=174&&id<=176;
            string coat=ball?"#657287":id==174?"#C9882B":id==175?"#10576A":"#49366E";
            string trim=ball?"#D33240":id==174?ink:steel;
            Egg(coat,0,.512,0,.33,.31,.294);
            if(ball){
                Rod(steel,P(0,.821,0),P(0,.936,0),.089,.138);
                foreach(int s in both)Eye(.045*s,.85,.091,.035,"#47DDE4");
            }else{
                Eye(0,.601,.268,.123,id==175?"#5AC345":gold);
                Rod(trim,P(0,.364,.02),P(0,.017,.024),.148,.008);
                if(mask)foreach(int s in both)Rod(coat,P(.14*s,.658,-.088),P(.368*s,1.027,-.17),.142,0);
            }
            foreach(int s in both)foreach(int k in both){
                var p=P(s*.204,.51+k*.145,0);var q=P(s*.454,.51+k*.184,.04);
                var r=P(s*.33,.51+(mask&&k==1?-.166:k*.445),.223);
                Joint(p,new Vector3D(1,0,0),7*k,-55,31);
                Rod(coat,p,q,.089,.056);Egg(trim,q.X,q.Y,q.Z,.082,.082,.082);
                Rod(coat,q,r,.074,.059);Egg(coat,r.X,r.Y,r.Z,.084,.093,.074);
                if(id==176)Eye(q.X,q.Y,.097,.046,gold);
                if(!ball)for(int j=-1;j<2;j++)Rod(trim,r+new Vector3D(.041*j,0,0),r+new Vector3D(.049*j,-.125,.081),.028,0);
            }
        }
        void Labyrinth(){
            Joint(P(0,.1,0),YAxis,2,43,78);
            for(int y=0;y<5;y++)for(int x=0;x<5;x++)for(int z=0;z<3;z++){
                if(z==1&&x%2==1||z==2&&x%2==0&&y<4||z==0&&x%2!=0||y==4&&x%2==1)continue;
                part.Children.Add(Node(Metal(0,.178,.105,.105,(x+z+y)%3==0?"#9D8F68":"#C7B98F",4),(x-2)*.213,.18*y,(z-1)*.21));
            }
        }
        void SkullDie(){
            Joint(P(0,.37,0),YAxis,7,167,68);
            part.Children.Add(Metal(0,.74,.37,.37,"#452355",4));
            foreach(int s in both){
                for(int i=-1;i<=1;i++)Egg("#F8DF99",.369*s,.37+.22*i,.22*i,.016,.067,.067);
                Egg(teeth,0,.42,s*.368,.231,.211,.039);
                foreach(int j in both){
                    Egg(ink,.104*j,.428,.404*s,.071,.075,.016);
                    Egg(teeth,.063*j,.187,.404*s,.057,.076,.021);
                }
            }
        }
        void Small(int id){
            bool fur=id==51,bolt=id==314;
            string c=fur?"#935931":bolt?"#EDA02B":"#CD7147",paw=fur?"#96C25A":"#FFB480";
            Egg(c,0,.42,0,.411,.421,.333);
            if(fur){
                var rng=new Random(51);
                for(int j=0;j<6;j++)for(int i=0;i<22;i++){
                    double a=i*.2856+j*.13,v=.32+j*.441,h=.42+.389*Math.Cos(v),r=Math.Sin(v);
                    double x=Math.Sin(a)*r,z=Math.Cos(a)*r;
                    if(z>.52&&h>.35&&h<.67)continue;
                    Rod(new[]{"#AE7143","#915830","#78402A"}[rng.Next(3)],P(x*.347,h,z*.29),P(x*.486,h+(j==0?.135:-.143),z*.405),.094,0,6);
                }
            }else{
                Egg(bolt?"#F4B643":"#FFE3BC",0,.43,.075,.366,.36,.319);
                if(bolt)for(int j=0;j<13;j++){
                    double a=(j-6)*.33;
                    var v=new Vector3D(Math.Sin(a),Math.Cos(a),-.25);
                    var p=P(0,.42,0);
                    Rod("#65788E",p+v*.32,p+v*.56,.045,.049);
                    for(int i=0;i<4;i++)Rod(ink,p+v*(.39+i*.046),p+v*(.404+i*.046),.05,.05);
                    Rod(steel,p+v*.545,p+v*.602,.084,.085,6);
                }
                Egg(ink,0,.532,.402,.043,.027,.02);
                if(id==275){
                    headSeat=Here();headAt=P(0,.456,.34);snout=.084;
                    Jaw(headSeat.g,P(0,.46,.318),36);
                    Egg("#BC6753",0,.448,.393,.065,.028,.055);
                    Egg("#F28783",0,.467,.400,.046,.017,.044);
                    Sit(headSeat);
                    foreach(int k in both)Rod(bone,P(k*.021,.504,.416),P(k*.022,.458,.429),.016,.011);
                }
                if(bolt)foreach(int s in both)Egg(bone,s*.017,.465,.396,.016,.029,.012);
            }
            foreach(int s in both){
                if(id==275){Egg(c,s*.239,.706,0,.123,.132,.075);Egg("#FC9995",s*.239,.706,.04,.092,.096,.057);}
                Eye(.138*s,.545,fur?.298:.355,fur?.111:.057,bolt?"#16745D":ink);
                Egg(paw,s*.20,.083,.05,.117,.086,.156);
                Joint(P(s*.245,.385,.196),new Vector3D(1,0,0),6,-60,55);
                Egg(paw,s*.224,.28,.287,.086,.101,.085);
                if(fur)for(int i=-1;i<=1;i++)Rod(steel,P(.23*s+i*.042,.27,.33),P(.23*s+i*.052,.176,.41),.024,0);
            }
        }
        void Mushroom(int id){
            string stem=id==8?"#F7DEB8":"#AF7854";
            Rod(stem,P(0,.01,0),P(0,.69,0),.35,.124,20);
            foreach(int s in both){
                Joint(P(.1*s,.45,0),new Vector3D(0,0,1),s*10,s*25,-s*44);
                Rod(stem,P(.103*s,.436,0),P(.356*s,.478,.044),.061,.042);
                Rod(stem,P(.356*s,.478,.044),P(.43*s,.596,.07),.05,.03);
                for(int j=-1;j<2;j++)Rod(stem,P(.43*s,.588,.07),P(.439*s+j*.044,.655,.083),.018,.011);
            }
            Body();
            Egg(ink,0,.546,0,.198,.103,.188);
            Egg(id==8?"#E11643":"#487BBA",0,.685,0,.404,.173,.396);
            foreach(int s in both)Rod(gold,P(.031*s,.505,.188),P(.126*s,.544,.199),.023,.014);
        }
        void Cocoon(){
            Joint(P(0,.11,0),new Vector3D(.15,.1,1),4,-26,83);
            Egg("#D573AE",0,.48,0,.282,.47,.252);
            for(int j=0;j<15;j++){
                double v=(j-7)*.053,r=Math.Sqrt(1-v*v/.22);
                Egg(j%2==0?"#FFDBE9":"#F9A3D2",0,.48+v,0,r*.30,.055,r*.269);
            }
        }
        void Specter(){
            for(int j=0;j<12;j++){
                double a=j*Math.PI/6;
                var p=P(.28*Math.Sin(a),.31+.25*Math.Cos(a),-.066);
                Rod("#741CB2",p,P(p.X*1.41,p.Y+.425+.09*Math.Sin(5*a),-.179),.104,0,7);
            }
            Egg("#AC35D2",0,.412,0,.319,.381,.237);
            Joint(P(0,.388,0),YAxis,18,-20,42);
            Egg("#F6D688",0,.441,.204,.155,.20,.141);
            foreach(int s in both){
                Egg(ink,.064*s,.461,.328,.052,.065,.037);
                Egg("#FE4DB5",.064*s,.46,.36,.014,.025,.01);
                for(int i=0;i<3;i++)Egg(teeth,s*(.015+.028*i),.292,.29,.012,.038,.019);
            }
            Egg(ink,0,.384,.337,.018,.032,.018);
        }
        void Shield(){
            Joint(P(0,.35,0),new Vector3D(1,.3,0),3,-28,61);
            var p=P(0,.47,.19);
            var border=new[]{P(0,0,0),P(.315,.29,0),P(.45,.88,0),P(.17,.785,0),P(0,.973,0),P(-.17,.785,0),P(-.45,.88,0),P(-.315,.29,0)};
            for(int j=0;j<8;j++){
                var a=border[j];var b=border[(j+1)%8];
                Facet("#AE1735",a,b,p);Facet("#752139",b,a,P(0,.49,-.095));
                Rod(gold,a,b,.037,.037);Egg(gold,a.X,a.Y,0,.037,.037,.037);
            }
            Egg(gold,0,.49,.156,.207,.097,.063);
            Egg("#B53421",0,.49,.184,.073,.073,.057);
            Loop("#FFDD74",P(0,.49,.234),Z1,.066,.009,28);
            foreach(int side in both){
                Tube("#FFDC79",1,0,.562,.209,.014,.014,.098*side,.55,.202,.016,.016,.204*side,.50,.167,.011,.011,.285*side,.57,.110,.004,.004);
                Tube("#FFC452",1,.068*side,.412,.192,.015,.015,.092*side,.336,.146,.011,.011,.052*side,.274,.116,.006,.006);
                for(int i=0;i<6;i++)Egg("#FFE89C",side*(.324+i*.022),.318+i*.106,.032,.013,.013,.011);
                Loop(gold,P(.260*side,.693,.084),Z1,.054,.009,16);
            }
            var plate=Here();
            Hinge(plate.g,P(0,.49,.20),YAxis,8,36,0);
            Egg("#FFE498",0,.49,.223,.053,.053,.043);
            Egg("#411725",0,.49,.26,.014,.04,.010);
            Sit(plate);
            foreach(int s in both){
                Rod(gold,P(.13*s,.48,.114),P(.347*s,.573,.036),.033,.015);
                Rod(gold,P(.12*s,.46,.114),P(.202*s,.27,.042),.028,.012);
                Egg("#5446CD",s*.26,.693,.069,.043,.056,.029);
            }
        }
        void Worm(){
            for(int j=0;j<30;j++){
                double t=j/29.0;
                double x=.375*(1-t)*Math.Sin(8*t+2),z=.346*(1-t)*Math.Cos(8*t+2);
                var p=P(x,.08+.73*t*t,z);
                double r=.065+.139*t;
                Egg(j%2==0?"#76331F":"#E28737",p.X,p.Y,p.Z,r,.09,r);
            }
            Joint(P(0,.704,0),new Vector3D(1,0,0),9,45,73);
            Egg("#C46422",0,.805,.115,.218,.221,.196);
            Egg("#451125",0,.822,.266,.181,.178,.096);
            headSeat=Here();headAt=P(0,.822,.29);snout=.10;
            for(int j=0;j<18;j++){
                double a=j*Math.PI/9,x=Math.Cos(a)*.176,y=Math.Sin(a)*.176;
                Jaw(headSeat.g,P(x,.82+y,.29),27,new Vector3D(-y,x,0));
                Rod(steel,P(x,.82+y,.29),P(x*.79,.82+y*.79,.4+(j%3)*.035),.029,0,7);
            }
        }
        void Samurai(){
            string plate="#862E37",trim="#D26448";
            Egg(ink,0,.483,0,.16,.238,.116);
            for(int i=0;i<5;i++){
                double y=.28+i*.064;
                Rod(plate,P(0,y,0),P(0,y+.059,0),.201-i*.014,.165-i*.009,9);
                Egg(gold,0,y+.031,.185-i*.011,.016,.016,.012);
            }
            Egg(ink,0,.714,0,.14,.164,.128);
            Egg(plate,0,.798,0,.193,.114,.169);
            Rod(gold,P(0,.786,.164),P(0,.919,.163),.028,0);
            foreach(int s in both){
                Egg("#66D8DC",.056*s,.723,.112,.032,.012,.011);
                Rod(gold,P(0,.779,.169),P(.145*s,.883,.143),.024,.016);
                Rod(gold,P(.145*s,.883,.143),P(.165*s,.972,.104),.016,0);
                Rod(ink,P(s*.108,.356,0),P(s*.24,.06,.02),.088,.065);
                Egg(plate,s*.24,.067,.048,.095,.065,.143);
                Rod(plate,P(s*.22,.109,.024),P(s*.177,.226,.018),.072,.095);
                for(int i=0;i<3;i++)Egg(i==2?trim:plate,s*(.184+.021*i),.612-.04*i,0,.096,.056,.156);
            }
            Joint(P(.15,.55,0),new Vector3D(0,0,1),2,-85,63);
            foreach(int s in both){
                Rod(ink,P(s*.214,.52,0),P(s*.127,.472,.237),.059,.054);
                Egg("#567086",s*.127,.472,.237,.061,.071,.061);
            }
            Rod(ink,P(-.229,.446,.238),P(.18,.50,.241),.024,.024);
            Rod(gold,P(.158,.444,.24),P(.142,.553,.24),.029,.029);
            Rod(steel,P(.15,.499,.24),P(.601,.653,.238),.03,.021,5);
            Rod(steel,P(.601,.653,.238),P(.71,.729,.232),.021,0,5);
        }
    }
}
