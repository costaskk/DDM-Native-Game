using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

// Building blocks for the attack films: actors, styles, particles, ribbons,
// shadows and the arena set. Every effect is a pure function of film time, so
// a film can be skipped, sped up or sampled for a test at any instant.
partial class Studio {
    static readonly Dictionary<string,string[]> elements=new Dictionary<string,string[]>{
        {"fire",new[]{"#FF6A22","#FFD089"}},{"ice",new[]{"#6FCBFF","#E6FBFF"}},{"water",new[]{"#2F93E6","#BDEBFF"}},
        {"thunder",new[]{"#FFD23C","#FFFBD8"}},{"plant",new[]{"#7ED24E","#F6BFD6"}},{"dark",new[]{"#9A4CFF","#FF86DD"}},
        {"holy",new[]{"#FFD98A","#FFFFFF"}},{"wind",new[]{"#74E8C4","#F1FFFA"}},{"steel",new[]{"#8FB6FF","#FFFFFF"}},
        {"earth",new[]{"#D9974B","#FFE2AE"}},{"venom",new[]{"#A7D33A","#F2FF9E"}},{"plasma",new[]{"#35E0D2","#DDFFFB"}},{"storm",new[]{"#5AA8FF","#F2FAFF"}}
    };
    // Supplied models and bespoke sculpts: strike style and element.
    static readonly Dictionary<int,string> signatureMoves=new Dictionary<int,string>{
        {215,"dive wind"},{216,"spell fire"},{217,"crush earth"},{218,"slash steel"},{219,"breath fire"},{220,"beam thunder"},
        {256,"lightning thunder"},{257,"jet water"},{258,"slash earth"},{272,"spores plant"},{328,"beam holy"},
        {1,"beam storm"},{15,"spell holy"},{20,"spell fire"},{21,"lightning thunder"},{32,"spell dark"},{54,"claw wind"},{72,"breath fire"},{73,"spell dark"},
        {88,"soul dark"},{98,"jet water"},{133,"beam storm"},{162,"crush ice"},{169,"dive fire"},{179,"cannon plasma"},{181,"spell holy"},{208,"crush dark"},
        {345,"slash steel"},{346,"thrust water"},{4,"breath fire"},{7,"breath wind"},{8,"crush earth"},{159,"thrust venom"},{9,"soul dark"},{10,"breath fire"},
        {16,"crush holy"},{17,"crush holy"},{18,"crush holy"},{19,"crush holy"},{35,"thrust steel"},{51,"pounce dark"},{61,"breath venom"},{62,"jet water"},
        {63,"lightning thunder"},{64,"spores wind"},{80,"slash steel"},{81,"slash steel"},{82,"slash steel"},{96,"breath plant"},{112,"beam dark"},{113,"breath fire"},
        {115,"dive ice"},{116,"crush holy"},{118,"slash dark"},{120,"crush earth"},{128,"bite earth"},{174,"spell dark"},{175,"soul dark"},{176,"soul dark"},
        {182,"breath fire"},{186,"lightning thunder"},{203,"breath ice"},{204,"cannon plasma"},{205,"breath fire"},{206,"cannon plasma"},{214,"beam holy"},{344,"beam holy"},
        {224,"beam holy"},{225,"beam holy"},{226,"cannon plasma"},{227,"cannon plasma"},{228,"cannon plasma"},{229,"cannon plasma"},{230,"cannon plasma"},
        {243,"lightning thunder"},{244,"crush storm"},{245,"beam fire"},{999,"beam fire"},{274,"breath storm"},{275,"bite venom"},{283,"spell dark"},{288,"bite venom"},
        {289,"beam fire"},{296,"dive fire"},{307,"claw ice"},{310,"cannon water"},{311,"breath fire"},{314,"arrow steel"},{318,"spores plant"},{320,"spores plant"},
        {322,"crush dark"},{327,"spores plant"},{156,"spell holy"},{332,"crush storm"},{55,"spell wind"},{53,"bite water"},{78,"cannon earth"},{94,"bite venom"},{91,"spell dark"},{130,"breath plasma"},{143,"claw dark"},{132,"spell plasma"},{286,"thrust water"},{362,"crush dark"},{27,"soul dark"},{336,"cannon fire"},{358,"crush earth"},{360,"soul plant"},{74,"slash dark"},{85,"slash steel"},{101,"slash earth"},{157,"spell holy"},{90,"spell wind"},{177,"breath fire"},{334,"cannon fire"},{335,"cannon water"},{340,"breath dark"},{347,"slash thunder"},{348,"slash thunder"},{349,"crush thunder"},{350,"slash thunder"}
    };
    static bool Melee(string style){return style=="slash"||style=="thrust"||style=="crush"||style=="claw"||style=="bite"||style=="dive"||style=="pounce";}
    string[] MoveOf(int id,bool skill){
        if(id==400||id==401)return MoveOf(IconId(id),skill);
        string known;var act=AttackOfDie(id);if(act!=null&&act.style!=null){var own=act.style.Split(' ');if(skill&&Melee(own[0]))own[0]="spell";return own;}
        if(signatureMoves.TryGetValue(id,out known)||originalMoves.TryGetValue(id,out known)){
            var pair=known.Split(' ');if(skill&&Melee(pair[0]))pair[0]="spell";return pair;
        }
        var card=id<=0||!NativeText.ContainsKey(id)?null:FindCard(id);string[] kit;
        if(!designs.TryGetValue(id,out kit))kit=new[]{"","",""};
        Func<string,bool> has=q=>Array.IndexOf(kit,q,1)>=0;string kind=kit[1];
        string element=has("fire")||has("flame")?"fire":has("thunder")||has("magnet")?"thunder":has("water")||has("fins")||kind=="fish"?"water":
            has("leaf")||has("flower")||has("thorn")?"plant":has("wind")||has("feather")||kind=="bird"?"wind":has("crystal")||has("gem")?"ice":
            has("rock")||has("stone")||kind=="golem"?"earth":has("snake")||has("spider")||kind=="insect"?"venom":kind=="robot"||kind=="machine"||kind=="tank"?"plasma":
            kind=="undead"||kind=="fiend"||has("skull")||has("hood")?"dark":kind=="priest"||has("elf")||has("crown")?"holy":
            kind=="drake"||kind=="wyrm"?new[]{"fire","storm","venom","ice"}[id%4]:kind=="witch"||kind=="wizard"||kind=="monk"||kind=="clown"||kind=="spirit"?new[]{"dark","storm","fire","holy"}[id%4]:"steel";
        string style=has("cannon")||has("gun")?"cannon":has("bow")||kind=="ninja"&&has("star")?"arrow":
            has("staff")||has("orb")||has("star")?(element=="thunder"?"lightning":"spell"):
            has("blade")||has("axe")||has("scythe")||has("whip")||has("jutte")?"slash":has("lance")||has("spear")||has("fork")?"thrust":
            has("club")||has("hammer")||has("fist")||has("drill")?"crush":kind=="drake"||kind=="wyrm"?"breath":
            kind=="wizard"||kind=="witch"||kind=="priest"||kind=="monk"||kind=="clown"?"spell":kind=="spirit"?"soul":
            kind=="idol"?(element=="thunder"?"lightning":element=="water"?"jet":"spell"):kind=="robot"?"beam":kind=="machine"||kind=="tank"?"cannon":
            kind=="fish"?"jet":kind=="bird"?"dive":kind=="rex"||kind=="worm"?"bite":kind=="insect"?(has("wing")?"dive":"bite"):
            kind=="giant"||kind=="golem"||kind=="fighter"||kind=="hero"?"crush":kind=="imp"?"pounce":
            kind=="beast"||kind=="fiend"||kind=="undead"||kind=="ninja"||kind=="girl"?"claw":
            card!=null&&card.r[4]=="Dragon"?"breath":card!=null&&card.r[4]=="Spellcaster"?"spell":"slash";
        if(skill&&Melee(style))style="spell";
        return new[]{style,element};
    }
    // How a body comes apart when it is destroyed.
    static string RemainsOf(int id){
        if(id<=0)return "stone";
        string[] kit;string kind=designs.TryGetValue(id,out kit)?kit[1]:"";
        if(id==308||id==122)return "stone";if(id==249||id==280||id==317)return "metal";
        if(kind=="golem"&&id!=77&&id!=140||id==120||id==116||kind=="idol"||kind=="giant"&&kit.Contains("rock"))return "stone";
        if(kind=="robot"||kind=="machine"||kind=="tank"||id>=204&&id<=206||id>=226&&id<=230||id>=347&&id<=350||id==179||id==310||id==77||id==140)return "metal";
        if(kind=="undead"||kind=="spirit"||kind=="fiend"||id==9||id==88||id==283||id==208||id==175||id==176)return "soul";
        return "light";
    }
    sealed class Actor {
        public Model3DGroup root=new Model3DGroup();
        public Action<Beat> pose=b=>{};
        public Point3D mouth=new Point3D(0,.74,.24),hand=new Point3D(.19,.72,.36);
        public Model3DGroup shade;
        public Func<Beat,Point3D> muzzle;public Func<int,Point3D> socket;
        public double size=1.5;
        public bool aloft;
        public void Place(Transform3D at){root.Transform=at;if(shade!=null)((Model3DGroup)shade.Children[0]).Transform=at;}
        public Point3D World(Point3D p){return root.Transform.Transform(p);}
    }
    // Supplied models have no joints. Bend their vertices so they breathe,
    // coil, lunge and flinch without changing the authored mesh.
    static double JawOpen(Beat b){
        return Sat(b.gape>=0?b.gape:Math.Max(b.wind*.45,b.strike))*(1-Sat(b.fall));
    }
    // Bind once in normalized model space. A local hinge always rotates about
    // its joint, then rides on the parent torso. No edits to the source meshes.
    // Lab-only pose regression. Sample the live geometry including texture and outline layers.
    void JawChecks(){
        stage.Children.Clear();Backdrop(stage,610,324);
        int row=0;
        foreach(int id in new[]{1,133,72}){
            Point3D[] rest=null;
            for(int n=0;n<2;n++){
                var a=Perform(id);
                a.pose(new Beat{clock=.5,gape=n});
                var points=((MeshGeometry3D)((GeometryModel3D)a.root.Children[0]).Geometry).Positions.ToArray();
                if(n==0)rest=points;
                else{
                    var delta=points.Select((p,i)=>(p-rest[i]).Length).ToArray();
                    if(delta.Any(double.IsNaN)||delta.Max()<.018)throw new Exception("Mouth did not open "+id);
                }
                var v=Put(stage,new Scene{Width=627,Height=237},8+635*n,2+239*row);
                double x=id==1?-.254:id==133?-.12:.041,y=id==133?.65:.51,z=id==1?.47:id==133?.31:.33;
                v.Camera=new OrthographicCamera(new Point3D(x+(id==133?2:4),y-.035,z+(id==133?4:2)),new Vector3D(id==133?-2:-4,.035,id==133?-4:-2),YAxis,id==133?1.13:.77);
                var scene=Lit();scene.Children.Add(a.root);v.Set(scene,false);
            }
            row++;
        }
        Snapshot("jaw-study");
    }
    void MotionChecks(){
        JawChecks();
        var ids=libraryIDs.Where(i=>FindCard(i).mesh).OrderBy(i=>i).ToArray();
        if(ids.Length!=50)throw new Exception("Workshop roster");
        var rows=new List<string>();
        int page=0;
        foreach(var list in new[]{ids.Take(7),ids.Skip(7).Take(7),ids.Skip(14).Take(7),ids.Skip(21).Take(7),ids.Skip(28).Take(7),ids.Skip(35).Take(7),ids.Skip(42).Take(7),ids.Skip(49),new[]{243,244,245,219,272,328,258}.AsEnumerable(),new[]{215,216,217,218,220,256,257}.AsEnumerable(),new[]{180,171,176,138,178,213}.AsEnumerable()}){
            stage.Children.Clear();Backdrop(stage,610,324);int col=0;
            Text(stage,"M O T I O N     /     Rest   •   Wind-up   •   Release",36,16,16,Teal,830,true);
            foreach(int id in list){
                int left=8+col++*181;
                Fit(stage,FigureName(id),left+6,53,13,White,172,true);
                Point3D[] initial=null;
                for(int n=0;n<3;n++){
                    var a=Perform(id);a.pose(new Beat{clock=n==0?.23:n==1?1.32:2.4,wind=n==1?1:0,strike=n==2?1:0,act=n*.38});
                    if(FindCard(id).mesh){
                        var pts=((MeshGeometry3D)((GeometryModel3D)a.root.Children[0]).Geometry).Positions.ToArray();
                        if(n==0)initial=pts;
                        else{
                            double d=pts.Select((p,k)=>(p-initial[k]).Length).Max();
                            if(double.IsNaN(d)||d<.01||d>1.3)throw new Exception("Unexpected motion "+id+" "+d);
                            rows.Add(id+"	"+n+"	"+d.ToString("F4"));
                        }
                    }
                    var v=Put(stage,new Scene{Width=180,Height=218},left,79+n*220);
                    v.Camera=new OrthographicCamera(new Point3D(0,1.22,5),new Vector3D(0,-.72,-5),YAxis,1.52);
                    var scene=Lit();scene.Children.Add(Node(a.root,id==1?-.10:0,0,0,1,id==1?39:id==133?20:-20));v.Set(scene,false);
                }
            }
            Snapshot("motion-"+(anime?"ink-":"")+(++page));
        }
        System.IO.File.WriteAllLines("../lab/motion-"+(anime?"ink":"classic")+".tsv",rows);
    }
    struct JointWeight {
        public double body,wing,tail,face,jaw,limb,side;
        public int head;
    }
    static JointWeight BindPose(Point3D p,int id,int i,int count){
        double x=p.X,y=p.Y,z=p.Z,w=Math.Abs(x);
        var j=new JointWeight{body=Smooth((y-.06)/.52),side=x<0?-1:1};
        if(id==209){j.body=1;return j;}
        if(y<.055&&!(id==1&&i>=3931))return j;
        j.face=id==179?0:Smooth((y-.68)/.16);
        j.limb=Smooth((w-.105)/.165)*Smooth((y-.14)/.26)*(1-Smooth((y-.75)/.21));
        bool blue=id==1&&count==4615,three=id==133&&count==6717;
        if(blue||three){
            // These exports have separate wing and tail islands after the body.
            bool appendage=i>=(blue?3208:5535);
            j.face=0;j.limb=0;
            if(appendage){
                bool tail=blue?i>=3931:i>=5893&&i!=6286;
                if(tail){j.tail=Smooth((blue?x+.04-z:-z-.09)/.54);j.body*=1-j.tail;}
                else if(i==3208||i==3302||i==5535||i==5783)j.wing=Smooth((Math.Abs(x+.035)+Math.Max(0,y-.51)*.65+Math.Max(0,.41-y)*.5-.09)/.29);
                return j;
            }
            if(blue){
                j.face=Smooth((z-.17)/.21)*Smooth((y-.34)/.10);
                j.jaw=j.face*Smooth((.491+.39*(.548-z)-y)/.026)*Smooth((z-.377)/.105);
            }else{
                j.head=i==226?1:i==194?2:i==258?0:x<-.237?1:x>.008?2:0;
                double start=j.head==1?.015:j.head==2?.155:.219;
                double floor=j.head==1?.572:j.head==2?.39:.51;
                j.face=Smooth((z-start)/.135)*Smooth((y-floor)/.060);
                // Inclined bite planes keep the long upper snouts out of the lower jaw.
                double lip=j.head==1?.708-.75*(z-.25):j.head==2?.541-.82*(z-.38):.654-.78*(z-.46);
                j.jaw=j.face*Smooth((lip-y)/.022)*Smooth((z-start-.115)/.089);
            }
            j.limb=(1-j.face)*Smooth((z-.03)/.14)*Smooth((y-.18)/.12)*(1-Smooth((y-.39)/.12));
        }else switch(id){
            case 72:j.wing=(i==1273||i==1387)?Smooth((w-.095)/.26):0;
                j.tail=Smooth((-z-.10)/.20)*(1-j.wing);j.face=Smooth((z-.16)/.14)*Smooth((y-.33)/.1);
                j.jaw=j.face*Smooth((.49-y)/.06);break;
            case 169:
                j.jaw=Smooth((.855-y-.39*(z-.177))/.024)*Smooth((z-.167)/.059)*Smooth((.11-w)/.045);
                goto case 21;
            case 54:j.wing=Smooth((w-.082)/.11)*Smooth((y-.60)/.12);break;
            case 21:j.wing=Smooth((w-.13)/.29)*Smooth((y-.26)/.22);break;
            case 372:case 373:case 375:case 381:case 389:case 390:
                j.wing=Smooth((w-.12)/.28)*Smooth((y-.24)/.28);
                j.tail=Smooth((-z-.14)/.30)*(1-j.wing);break;
            case 371:j.tail=Smooth((-z-.13)/.3)*(1-j.face);j.limb=0;break;
            case 35:case 346:j.tail=Smooth((-z-.16)/.40);break;
            case 88:j.tail=Smooth((w-.19)/.34);break;
            case 73:case 209:j.face=j.limb=0;break;
        }
        j.limb*=1-j.wing;
        return j;
    }
    static void TurnJoint(ref double a,ref double b,double x,double y,double angle,double weight){
        if(weight<=0)return;
        double c=Math.Cos(angle),s=Math.Sin(angle),u=a-x,v=b-y;
        a+=weight*(u*(c-1)-v*s);b+=weight*(u*s+v*(c-1));
    }
    sealed class Motion {
        readonly int id;
        readonly double gape,time,breath,sway,snap,wind,beat,step,shock,settle,look;
        readonly double[] nod=new double[3],scan=new double[3];
        public Motion(int figure,Beat b){
            id=figure;gape=JawOpen(b);time=b.clock;wind=b.wind;snap=b.strike;shock=b.hit;settle=b.fall;
            breath=Math.Sin(time*(id==15||id==162?3.9:id==20||id==208?1.7:2.55));
            sway=Math.Sin(time*1.72);step=Math.Sin(time*3.1);look=Math.Sin(time*1.29);
            beat=Math.Sin(time*(id==54?6.6:id==169?4.8:id==133?2.45:3.34))*.29+.43*wind-.46*snap-.32*shock;
            for(int i=0;i<3;i++){
                double phase=i==1?2.05:i==2?-1.84:0;
                nod[i]=.091*Math.Sin(time*(2.18+.14*i)+phase)+.17*wind-.185*snap+.13*shock;
                scan[i]=.14*Math.Sin(time*1.32+phase)+.055*look+phase*.044*wind;
            }
        }
        public void Move(ref double x,ref double y,ref double z,JointWeight j){
            double h=j.body,s=j.side;
            if(h==0&&j.tail==0)return;
            if(id==209||id==73){
                TurnJoint(ref x,ref z,0,0,(id==209?.27:.083)*sway+.41*snap-.21*wind,h);
                y+=h*((id==209?.028:.014)*breath+.055*wind-.032*shock);return;
            }
            double chest=.013*breath+.019*wind-.024*shock-.052*settle;
            y+=h*chest;z+=h*(.012*sway+.039*snap-.021*wind);x+=h*.013*look;
            if(j.wing>0){
                double hinge=id==1?-.036:0;
                TurnJoint(ref x,ref y,hinge+s*.104,id==72?.4:id==54?.769:.52,beat*s,j.wing);
                TurnJoint(ref x,ref z,hinge+s*.104,.01,s*(.42*beat+.10*step),j.wing);
            }
            if(j.tail>0){
                double q=j.tail,whip=Math.Sin(2.94*time-3.1*q)*.091+(.115*wind-.16*snap)*q;
                if(id==1){z+=whip*q;y+=q*(.028+.027*Math.Sin(time*3.1-q*2));}
                else if(id==88){y+=q*(whip+.06*s*step);z+=q*.061*sway;}
                else{x+=q*whip;y+=q*(.022+.02*step);}
            }
            if(id==1||id==133||id==72){
                int k=j.head;
                double cx=id==1?-.254:id==72?.041:k==1?-.353:k==2?.128:-.124;
                double cy=id==1?.55:id==72?.52:k==1?.736:k==2?.569:.69;
                double cz=id==1?.356:id==72?.21:k==1?.12:k==2?.232:.308;
                double angle=id==1?.015+.55*gape:id==133?-.33+.57*gape:-.21+.53*gape;
                TurnJoint(ref y,ref z,id==1?.496:cy-.025,id==1?.458:cz+.072,angle+.012*breath,j.jaw);
                TurnJoint(ref z,ref y,cz,cy,.13*gape,j.face*(1-j.jaw));
                TurnJoint(ref z,ref y,cz,cy,nod[k],j.face);
                TurnJoint(ref z,ref x,cz,cx,scan[k],j.face);
                y+=j.face*(.021*Math.Sin(time*2.7+k*2.13)+.028*wind);
                z+=j.face*(.061*snap-.038*wind);
                TurnJoint(ref z,ref y,.075,.45,.13*step*s+.28*wind-.21*snap,j.limb);
            }else{
                TurnJoint(ref z,ref x,0,0,.103*look-.08*wind+.11*snap,j.face);
                double arm=.096*Math.Sin(time*2.26+s*.92)+.24*wind-.28*snap;
                switch(id){
                    case 54:
                        arm=0;
                        TurnJoint(ref y,ref z,.566,0,.1*step*s+.21*wind-.38*snap,Smooth((.59-y)/.32));
                        break;
                    case 15:case 162:arm*=1.56;y+=h*(.027*step+.03*wind);break;
                    case 169:TurnJoint(ref y,ref z,.858,.174,.37*gape,j.jaw);break;
                    case 20:arm=.1*breath+(.50+s*.08)*wind-(.45+s*.10)*snap;z+=j.limb*((.105+s*.024)*snap-.048*wind);break;
                    case 208:arm=.09*breath+.44*wind-.37*snap;z+=j.limb*(.083*snap-.038*wind);break;
                    case 394:case 395:case 396:case 397:case 398:case 399:case 32:case 98:case 181:arm*=s<0?1.25:.72;x+=j.limb*.019*step;break;
                    case 35:case 346:y+=h*.014*step;arm*=.38;break;
                    case 387:case 388:case 179:arm=0;z+=Smooth((z-.18)/.22)*(-.098*snap+.019*step);break;
                    case 345:case 351:arm*=.42;break;
                    case 88:arm*=.30;break;
                }
                TurnJoint(ref z,ref y,.02,.57,arm,j.limb);
            }
            if(id==1||id==133||id==72||id==169||id==35)
                z+=.018*s*step*h*(1-h)*4;
        }
    }
    static readonly Dictionary<int,int[]> islands=new Dictionary<int,int[]>();
    static int[] Islands(int id,Point3D[] rest,MeshGeometry3D mesh){
        if(id!=1&&id!=133&&id!=72)return null;
        int[] group;
        if(islands.TryGetValue(id,out group)&&group.Length==rest.Length)return group;
        // Weld duplicate texture seam vertices before assigning wing and tail groups.
        var seen=new Dictionary<Point3D,int>();group=new int[rest.Length];
        for(int i=0;i<rest.Length;i++){int first;if(!seen.TryGetValue(rest[i],out first))seen[rest[i]]=first=i;group[i]=first;}
        Func<int,int> root=a=>{while(group[a]!=a){group[a]=group[group[a]];a=group[a];}return a;};
        var triangles=mesh.TriangleIndices.ToArray();
        for(int i=0;i<triangles.Length;i+=3)for(int j=1;j<=2;j++){
            int a=root(triangles[i]),b=root(triangles[i+j]);group[Math.Max(a,b)]=Math.Min(a,b);
        }
        for(int i=0;i<group.Length;i++)group[i]=root(i);
        islands[id]=group;return group;
    }
    static Actor Pliant(Model3DGroup source,int id){
        var actor=new Actor();var holder=(Model3DGroup)source.Children[0];
        var body=(GeometryModel3D)holder.Children[0];var geo=(MeshGeometry3D)body.Geometry;
        var rest=geo.Positions.Select(p=>holder.Transform.Transform(p)).ToArray();
        var live=new MeshGeometry3D{TriangleIndices=geo.TriangleIndices,TextureCoordinates=geo.TextureCoordinates,Normals=geo.Normals,Positions=new Point3DCollection(rest)};
        actor.root.Children.Add(new GeometryModel3D(live,body.Material){BackMaterial=body.BackMaterial});var layers=new List<MeshGeometry3D>();
        // The drawn look adds a shadow layer on the same vertices and an outline just outside them.
        MeshGeometry3D line=null;Point3D[] rim=null;
        for(int k=1;k<holder.Children.Count;k++){
            var extra=(GeometryModel3D)holder.Children[k];var g=(MeshGeometry3D)extra.Geometry;
            if(extra.Material==null){rim=g.Positions.Select(p=>holder.Transform.Transform(p)).ToArray();line=new MeshGeometry3D{TriangleIndices=g.TriangleIndices,Positions=new Point3DCollection(rim)};actor.root.Children.Add(new GeometryModel3D(line,null){BackMaterial=extra.BackMaterial});}
            else{var wash=new MeshGeometry3D{TriangleIndices=g.TriangleIndices,TextureCoordinates=g.TextureCoordinates,Normals=g.Normals,Positions=live.Positions};layers.Add(wash);actor.root.Children.Add(new GeometryModel3D(wash,extra.Material){BackMaterial=extra.BackMaterial});}
        }
        // The furthest forward point of the upper body is a good muzzle.
        double reach=-9;int lip=0;for(int i=0;i<rest.Length;i++){var p=rest[i];if(p.Y>.5&&Math.Abs(p.X)<.3&&p.Z+.35*p.Y>reach){reach=p.Z+.35*p.Y;actor.mouth=p;lip=i;}}
        // The same point can be followed through the bend.
        actor.muzzle=b=>{actor.pose(b);var p=live.Positions[lip];actor.pose(new Beat());return p;};
        var parts=Islands(id,rest,geo);
        var bind=new JointWeight[rest.Length];
        for(int i=0;i<rest.Length;i++)bind[i]=BindPose(rest[i],id,parts==null?i:parts[i],rest.Length);
        // The Workshop dragon's upper teeth overlap the chin in profile.
        // Keep the entire upper lip rigid and move the separate lower teeth with their gum.
        if(id==1&&rest.Length==4615){
            for(int i=0;i<bind.Length;i++){
                bool lower=(i>=1771&&i<=1812)||(i>=2013&&i<=2116)||(i>=1255&&i<1327);
                bind[i].jaw=lower?Smooth((rest[i].Z-.44)/.043):0;
            }
        }
        if(id==1||id==133||id==72){
            var tips=id==133?new[]{new Point3D(-.12,.60,.56),new Point3D(-.36,.667,.35),new Point3D(.126,.50,.49)}:
                new[]{id==1?new Point3D(-.25,.478,.54):new Point3D(.032,.475,.40)};
            var lips=tips.Select(t=>Enumerable.Range(0,rest.Length).OrderBy(i=>(rest[i]-t).LengthSquared).First()).ToArray();
            lip=lips[0];actor.mouth=rest[lip];actor.socket=k=>actor.World(live.Positions[lips[k]]);
        }
        actor.pose=b=>{
            var motion=new Motion(id,b);
            for(int layer=0;layer<(rim==null?1:2);layer++){var shape=layer==0?rest:rim;
            var q=new Point3D[shape.Length];
            double lean=.42*b.strike-.26*b.wind-.40*b.hit+.018*Math.Sin(b.clock*2.1),turn=.55*b.strike-.62*b.wind+.03*Math.Sin(b.clock*1.3);
            // The imported lances occupy separate OBJ groups. Breaker's blade
            // and shield share a group, split at the weapon hand. The counts
            // guard the two known exports against a different mesh layout.
            bool gaia=id==35&&rest.Length==4862,breaker=id==351&&rest.Length==5238;
            double swing=1.53*b.strike-.46*b.wind,sc=Math.Cos(swing),ss=Math.Sin(swing);
            double aim=.57*b.strike-.14*b.wind,ac=Math.Cos(aim),sn=Math.Sin(aim);
            if(gaia||breaker){turn*=.53;lean*=.63;}
            if(id==1||id==133||id==72){lean*=.55;turn*=.55;}
            if(id==209||id==73){lean=0;turn=0;}
            if(id==179){lean*=.34;turn*=.28;}
            double puff=id==209?1:1+.008*Math.Sin(b.clock*2.1);
            for(int i=0;i<q.Length;i++){
                var p=shape[i];var joint=bind[Math.Min(i,bind.Length-1)];
                double h=Math.Max(0,p.Y-.06)*(1-joint.tail),x=p.X*(1+(puff-1)*joint.body),y=p.Y,z=p.Z;
                motion.Move(ref x,ref y,ref z,joint);
                if(gaia&&i>=4572&&i<4668){
                    double side=i<4620?-1:1,px=side<0?-.006:.181,pz=side<0?-.110:.005;
                    double dx=x-px,dz=z-pz;
                    x=px+dx*ac-side*dz*sn;z=pz+dz*ac+side*dx*sn;
                    h=.61;
                }else if(breaker&&i>=4674&&i<5044&&p.X<-.22&&p.Z<-.1){
                    double dy=y-.557,dz=z+.161;
                    y=.557+dy*sc-dz*ss;z=-.161+dy*ss+dz*sc;
                    h=.497;
                }

                double a=turn*h,ca=Math.Cos(a),sa=Math.Sin(a),X=x*ca+z*sa,Z=z*ca-x*sa;
                a=lean*h;ca=Math.Cos(a);sa=Math.Sin(a);
                q[i]=new Point3D(X,y*ca-Z*sa*.4,Z*ca+y*sa);
            }
            var c=new Point3DCollection(q);c.Freeze();if(layer==1)line.Positions=c;else{live.Positions=c;foreach(var g in layers)g.Positions=c;}
            }
        };
        return actor;
    }
    // Idle motion for close-ups: joints on carved figures, soft bending on supplied ones.
    Actor TwinDragon(){
        // Each coil needs its own live vertex buffer. Offset breathing only,
        // keeping impacts and defeat frames synchronized with the duel.
        var left=Pliant(Sculpture(371),371);
        var right=Pliant(Sculpture(371),371);
        var pair=new Actor();
        pair.root=Group(Node(left.root,-.16,0,0,.68,-12),Node(right.root,.16,.11,.04,.68,12));
        pair.pose=b=>{
            left.pose(b);
            right.pose(new Beat{clock=b.clock+.52,wind=b.wind,strike=b.strike,hit=b.hit,fall=b.fall,gape=b.gape,act=b.act});
        };
        return pair;
    }
    Model3DGroup Living(int id,out Action<double,double> move){
        if(ShowStand(id)){move=null;return Group(Stand(id));}
        if(id==400){
            var pair=TwinDragon();
            move=(t,strike)=>pair.pose(new Beat{clock=t,wind=Math.Max(0,-strike),strike=Math.Max(0,strike)});
            return Group(pair.root);
        }
        if(id==401)return Node(Living(43,out move),0,0,0,.8);
        var card=FindCard(id);
        if(Sculpted(id)&&!card.mesh){var c=new Carving(id);move=(t,strike)=>c.Move(t,strike,0);
            Sculpture(id);double fit=footings[id];var g=Group(c.root);g.Transform=new ScaleTransform3D(fit,fit,fit);return Group(g);}
        if(card!=null&&card.mesh){var soft=Pliant(Sculpture(id),id);move=(t,strike)=>soft.pose(new Beat{clock=t,wind=Math.Max(0,-strike),strike=Math.Max(0,strike)});return Group(soft.root);}
        move=null;return Group(Sculpture(id));
    }
    Actor Perform(int id){
        Actor actor;var card=id<=0||id==999?null:FindCard(id);
        if(id==400)actor=TwinDragon();
        else if(id==401){actor=Perform(43);actor.size*=.8;return actor;}
        else if(card!=null&&card.mesh)actor=Pliant(Sculpture(id),id);
        else if(card!=null&&Sculpted(id)&&card.r[4]!="Item"){
            Carving c;Carving.bare=true;try{c=new Carving(id);}finally{Carving.bare=false;}actor=new Actor();actor.root.Children.Add(c.root);actor.pose=c.Pose;
            if(c.headAt!=new Point3D()){
                var p=Carving.ImportedCurse(id)||Carving.ImportedFang(id)||Carving.ImportedGate(id)||id==180||id==244||id==243||id==245?c.CurrentMuzzle():c.root.Transform.Transform(new Point3D(c.headAt.X,c.headAt.Y,c.headAt.Z+.18));actor.mouth=p;actor.muzzle=c.Muzzle;
                if(Carving.ImportedGate(id)||c.jawCount>0||id==180||id==220||id==257||id==216||id==256)
                    actor.socket=k=>actor.World(c.CurrentMuzzle());
            }
        }else if(id<=0||id>=366||card==null||card.r[4]=="Item"){actor=new Actor();actor.root.Children.Add(Sculpture(id));}
        else{
            var rig=new Puppet(Proxy(card,id));actor=new Actor();actor.root.Children.Add(rig.root);
            actor.pose=b=>rig.Sample(b.fall>0?27+29*b.fall:1+25*b.act);
        }
        actor.aloft=card!=null&&card.r[8]=="Flying"&&id!=236; // the ray already hovers above its own lava bed
        bool shaped=actor.mouth==new Point3D(0,.74,.24);string manner=id>0&&NativeText.ContainsKey(id)?MoveOf(id,false)[0]:"";
        double depth=0;
        bool placed=id==78||id==334||id==335||id==336; // catapult, bomb, slingshot and rocket tube fire from their own socket
        if(id>0&&!placed&&(shaped||manner=="arrow"||manner=="cannon")){
            // Bodies without a head socket fire from their furthest forward point.
            var piles=new Dictionary<Material,Pile>();Gather(actor.root,Matrix3D.Identity,piles);
            double near=9,far=-9,best=-99,low=manner=="arrow"?.45:.38,high=manner=="arrow"?.80:9;
            foreach(var pile in piles.Values)foreach(var p in pile.p){
                near=Math.Min(near,p.Z);far=Math.Max(far,p.Z);
                double q=p.Z+.45*Math.Min(p.Y,.75)-.35*Math.Abs(p.X);
                if(p.Y>low&&p.Y<high&&q>best){best=q;actor.mouth=p;}
            }
            if(card==null||!card.mesh)actor.muzzle=null;if(shaped)depth=far-near;
        }
        int level=card==null?2:int.Parse(card.r[3]);
        actor.size=(id<=0?1.55:1.34+.10*level)*(depth>.80?Math.Max(.70,.80/depth):1);
        // The shadow shares geometry and live joint transforms with the actor.
        var cast=new Model3DGroup();foreach(var m in actor.root.Children){var s=Shade(m);if(s!=null)cast.Children.Add(s);}
        actor.shade=Group(cast);
        actor.shade.Transform=new MatrixTransform3D(new Matrix3D(1,0,0,0,.42,.0006,-.52,0,0,0,1,0,0,.012,0,1));
        return actor;
    }
    static Material gloom;
    static Model3D Shade(Model3D source){
        if(gloom==null){
            var m=new MaterialGroup();m.Children.Add(new DiffuseMaterial(Brushes.Black));m.Children.Add(new EmissiveMaterial(B("#050A13")));m.Freeze();gloom=m;
        }
        var body=source as GeometryModel3D;
        if(body!=null){
            if(body.Material==null||body.Material is EmissiveMaterial||veils.Contains(body.Material))return null;
            return new GeometryModel3D(body.Geometry,gloom){BackMaterial=gloom,Transform=body.Transform};
        }
        var group=source as Model3DGroup;if(group==null)return null;
        var copy=new Model3DGroup{Transform=group.Transform};
        foreach(var child in group.Children){var s=Shade(child);if(s!=null)copy.Children.Add(s);}
        return copy;
    }
    static Brush Pixels(int w,int h,Func<int,int,int> f){
        var px=new int[w*h];for(int y=0;y<h;y++)for(int x=0;x<w;x++)px[y*w+x]=f(x,y);
        var bmp=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,px,w*4);bmp.Freeze();
        var b=new ImageBrush(bmp){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile};b.Freeze();return b;
    }
    static int Argb(double r,double g,double b,double a=255){return Clamp8(a)<<24|Clamp8(r)<<16|Clamp8(g)<<8|Clamp8(b);}
    // Camera-facing strip used for sword arcs, beams, bolts and shock rings.
    sealed class Ribbon {
        static readonly Dictionary<string,Material> inks=new Dictionary<string,Material>();
        readonly MeshGeometry3D mesh=new MeshGeometry3D();
        readonly int n;
        public readonly GeometryModel3D model;
        public Ribbon(string tint,string core,int count){
            n=count;Material m;string key=tint+core+anime;
            if(!inks.TryGetValue(key,out m)){
                var t=Col(tint);var c=Col(core);
                m=new EmissiveMaterial(Pixels(32,32,(x,y)=>{
                    double u=Math.Abs((x-15.5)/16),v=y/31.0,edge=Math.Pow(Math.Max(0,1-u),1.7),hot=Math.Pow(Math.Max(0,1-u*2.1),1.4);
                    double fade=Math.Min(1,Math.Min(v,1-v)*7);if(anime){edge=Step3(edge);hot=Step3(hot*1.25);}
                    return Argb((t.R*edge+c.R*hot)*fade,(t.G*edge+c.G*hot)*fade,(t.B*edge+c.B*hot)*fade);
                }));m.Freeze();inks[key]=m;
            }
            var uv=new PointCollection();var ids=new Int32Collection();
            for(int i=0;i<n;i++){
                double v=.02+.96*i/(n-1);uv.Add(new Point(.02,v));uv.Add(new Point(.98,v));
                if(i+1<n)foreach(int k in new[]{0,1,2,1,3,2})ids.Add(2*i+k);
            }
            uv.Freeze();ids.Freeze();mesh.TextureCoordinates=uv;mesh.TriangleIndices=ids;
            model=new GeometryModel3D(mesh,m){BackMaterial=m};Hide();
        }
        public void Hide(){
            var p=new Point3D[2*n];for(int i=0;i<p.Length;i++)p[i]=new Point3D(0,-40,0);
            mesh.Positions=new Point3DCollection(p);
        }
        // path and width take 0..1 along the strip.
        public void Set(Func<double,Point3D> path,Func<double,double> width,Point3D eye){
            var p=new Point3D[2*n];
            for(int i=0;i<n;i++){
                double t=i/(n-1.0);var c=path(t);var d=path(Math.Min(1,t+.02))-path(Math.Max(0,t-.02));
                var side=Vector3D.CrossProduct(d,eye-c);if(side.Length<1e-9)side=YAxis;side.Normalize();
                double w=width(t);p[2*i]=c-side*w;p[2*i+1]=c+side*w;
            }
            var q=new Point3DCollection(p);q.Freeze();mesh.Positions=q;
        }
    }
    // One spark of light. Motion has a closed form in its age.
    sealed class Mote {
        public double born,life=.6,drag=1.5,fall,from=.1,to=.02,stretch=1,spin;
        public Point3D at;public Vector3D speed;
        public int tint,sprite;
        public Point3D Where(double age){
            double k=drag<.01?age:(1-Math.Exp(-drag*age))/drag;
            return at+speed*k+new Vector3D(0,-fall*age*age,0);
        }
    }
    // All motes share one sorted mesh and one additive atlas.
    sealed class Swarm {
        const int Sprites=4,Levels=4,Cell=48;
        readonly List<Mote> motes=new List<Mote>();
        readonly MeshGeometry3D mesh=new MeshGeometry3D();
        readonly int tints;
        readonly bool veil;
        public readonly GeometryModel3D model;
        static readonly Dictionary<string,Material> atlases=new Dictionary<string,Material>();
        public Swarm(bool smoke,params string[] colors){
            tints=colors.Length;veil=smoke;Material m;string key=smoke+string.Join("",colors)+anime;
            if(!atlases.TryGetValue(key,out m)){
                var c=colors.Select(Col).ToArray();
                var brush=Pixels(Cell*Sprites*tints,Cell*Levels,(x,y)=>{
                    int cell=x/Cell,sprite=cell%Sprites;var t=c[cell/Sprites];double level=(y/Cell+1)/(double)Levels;
                    double u=(x%Cell-23.5)/22.5,v=(y%Cell-23.5)/22.5,r=Math.Sqrt(u*u+v*v),glow=Math.Max(0,1-r),hot=0,body;
                    if(sprite==0){body=.85*Math.Pow(glow,1.8);hot=.42*Math.Pow(Math.Max(0,1-r*2.2),2);}
                    else if(sprite==1){double w=Math.Max(0,1-Math.Abs(u)*3.4)*Math.Max(0,1-v*v);body=w;hot=w*w*w;}
                    else if(sprite==2){double w=Math.Max(0,1-Math.Abs(u*v)*26-r*.72);body=w+.5*Math.Pow(glow,3);hot=w*w+Math.Pow(glow,5);}
                    else {double w=Math.Max(0,1-Math.Abs(r-.72)*5);body=w*.8;hot=w*w*.35;}
                    if(anime){body=Step3(Math.Min(1,body*1.15));hot=Step3(hot);}
                    if(smoke){
                        double puff=Math.Max(0,1-r*r)*(.72+.28*Math.Sin(u*7+sprite*2)*Math.Cos(v*6+sprite));
                        if(anime){double rim2=r+.10*Math.Sin(Math.Atan2(v,u)*5+sprite*2);puff=rim2<.84?1:0;double lit=u*.5+v>.22?.74:1;return Argb(t.R*lit+(1-lit)*30,t.G*lit+(1-lit)*24,t.B*lit+(1-lit)*70,205*Math.Min(1,level*1.2)*puff);}
                        return Argb(t.R,t.G,t.B,170*level*puff);
                    }
                    if(r>=1&&sprite!=1)body=hot=0;
                    return Argb((t.R*body+255*hot*.85)*level,(t.G*body+255*hot*.85)*level,(t.B*body+255*hot*.85)*level);
                });
                m=smoke?(Material)new DiffuseMaterial(brush):new EmissiveMaterial(brush);m.Freeze();atlases[key]=m;
                if(smoke)veils.Add(m);
            }
            model=new GeometryModel3D(mesh,m){BackMaterial=m};
        }
        public void Add(Mote m){motes.Add(m);}
        public void Seal(){
            var ids=new Int32Collection();for(int i=0;i<motes.Count;i++)foreach(int k in new[]{0,1,2,0,2,3})ids.Add(4*i+k);
            ids.Freeze();mesh.TriangleIndices=ids;
        }
        struct Live{public Mote m;public Point3D p;public double age,depth;}
        public void Update(double t,Point3D eye,Vector3D look){
            look.Normalize();var right=Vector3D.CrossProduct(look,YAxis);right.Normalize();var up=Vector3D.CrossProduct(right,look);
            var live=new List<Live>();
            foreach(var m in motes){
                double age=t-m.born;if(age<0||age>=m.life)continue;
                var p=m.Where(age);live.Add(new Live{m=m,p=p,age=age/m.life,depth=Vector3D.DotProduct(p-eye,look)});
            }
            live.Sort((a,b)=>b.depth.CompareTo(a.depth));
            var pts=new Point3D[motes.Count*4];var uv=new Point[pts.Length];
            for(int i=0;i<motes.Count;i++){
                if(i>=live.Count){for(int k=0;k<4;k++)pts[4*i+k]=new Point3D(0,-40,0);continue;}
                var q=live[i];var m=q.m;double s=m.from+(m.to-m.from)*q.age;
                double rise=Math.Min(1,q.age*9),fade=veil?Math.Min(1,Math.Min(q.age*5,(1-q.age)*1.5)):Math.Min(rise,Math.Pow(1-q.age,.6));
                int level=Math.Min(Levels-1,(int)(fade*Levels));if(!veil)s*=.35+.65*fade;
                Vector3D x=right*s,y=up*s;
                if(m.sprite==1&&m.stretch!=1){
                    // Sparks align with travel as seen by the camera.
                    var d=m.Where(q.age*m.life+.02)-q.p;double dx=Vector3D.DotProduct(d,right),dy=Vector3D.DotProduct(d,up),n=Math.Sqrt(dx*dx+dy*dy);
                    if(n>1e-9){dx/=n;dy/=n;y=(right*dx+up*dy)*s*m.stretch;x=(right*dy-up*dx)*s;}
                }else if(m.spin!=0){double a=m.spin*q.age*6.28,c=Math.Cos(a),z=Math.Sin(a);var nx=x*c+y*z;y=y*c-x*z;x=nx;}
                pts[4*i]=q.p-x+y;pts[4*i+1]=q.p-x-y;pts[4*i+2]=q.p+x-y;pts[4*i+3]=q.p+x+y;
                double u0=(m.tint*Sprites+m.sprite)/(double)(tints*Sprites),u1=u0+1.0/(tints*Sprites),v0=level/(double)Levels,v1=v0+1.0/Levels,e=.0015;
                uv[4*i]=new Point(u0+e,v0+e);uv[4*i+1]=new Point(u0+e,v1-e);uv[4*i+2]=new Point(u1-e,v1-e);uv[4*i+3]=new Point(u1-e,v0+e);
            }
            var pc=new Point3DCollection(pts);pc.Freeze();var tc=new PointCollection(uv);tc.Freeze();
            mesh.Positions=pc;mesh.TextureCoordinates=tc;
        }
    }
    static Vector3D Spread(Random r){
        double z=r.NextDouble()*2-1,a=r.NextDouble()*Math.PI*2,k=Math.Sqrt(1-z*z);return new Vector3D(k*Math.Cos(a),z,k*Math.Sin(a));
    }
    static MeshGeometry3D heart;
    static GeometryModel3D Heart(){
        if(heart==null){
            var m=new MeshGeometry3D();const int A=30,B1=10;
            for(int j=0;j<=B1;j++)for(int i=0;i<=A;i++){
                double t=i*Math.PI*2/A,v=(j/(double)B1-.5)*Math.PI,k=Math.Cos(v),s=Math.Sin(t);
                m.Positions.Add(new Point3D(16*s*s*s*k/17,(13*Math.Cos(t)-5*Math.Cos(2*t)-2*Math.Cos(3*t)-Math.Cos(4*t))*k/17,Math.Sin(v)*.42));
                if(i<A&&j<B1){int q=j*(A+1)+i;foreach(int id in new[]{q,q+1,q+A+1,q+1,q+A+2,q+A+1})m.TriangleIndices.Add(id);}
            }
            m=Smooth(m);m.Freeze();heart=m;
        }
        var mat=new MaterialGroup();mat.Children.Add(new DiffuseMaterial(Studio.B("#E8395C")));mat.Children.Add(new EmissiveMaterial(Studio.B("#5C0E22")));mat.Children.Add(new SpecularMaterial(Studio.B("#FFFFFF"),50));mat.Freeze();
        return new GeometryModel3D(heart,mat){BackMaterial=mat};
    }
    static readonly Dictionary<string,Model3DGroup> stages=new Dictionary<string,Model3DGroup>();
    // Inlaid stone ring with obelisks. Baked once for each pair of team colours.
    static Model3DGroup Arena3D(string near,string far){
        Model3DGroup set;if(stages.TryGetValue(near+far+anime,out set))return set;
        var n=Col(near);var f=Col(far);const int S=640;
        var rnd=new Random(5);var grain=new double[64,64];for(int i=0;i<64;i++)for(int j=0;j<64;j++)grain[i,j]=rnd.NextDouble();
        var floor=Pixels(S,S,(x,y)=>{
            double u=(x+.5)/S*2-1,v=(y+.5)/S*2-1,r=Math.Sqrt(u*u+v*v),a=Math.Atan2(v,u);
            double lum=.78+.22*grain[(x/5)&63,(y/5)&63]+.08*grain[x&63,y&63];
            double red=26,green=40,blue=60;var team=u<0?n:f;double side=Math.Min(1,Math.Abs(u)*2.4);
            red+=team.R*.10*side;green+=team.G*.10*side;blue+=team.B*.10*side;
            // Paving joints follow the rings.
            double ring=r*11;int k=(int)ring;double seg=(a+Math.PI)/(Math.PI*2)*(6+k*6)+k*.5;
            double joint=Math.Min(Math.Min(ring-k,1-ring+k)/11,Math.Min(seg-Math.Floor(seg),Math.Ceiling(seg)-seg)*r*6.28/(6+k*6));
            if(joint<.0042)lum*=.45;else lum*=.92+.16*grain[(k*13+(int)seg*7)&63,(k*5)&63];
            double line=Math.Min(Math.Abs(r-.30),Math.Min(Math.Abs(r-.33),Math.Abs(r-.62)));
            if(line<.0035){red=226;green=172;blue=88;lum=.95;}
            // Eight inlaid rays between the two gold rings.
            if(r>.34&&r<.61){double q=Math.Abs(((a+Math.PI)/(Math.PI/4)+.5)%1-.5)*r;if(q<.012*(1-(r-.34)/.27)+.002){red=team.R*.8;green=team.G*.8;blue=team.B*.8;lum=.9;}}
            double fade=r<.55?1:Math.Max(0,1-(r-.55)/.45);fade*=fade;
            return Argb((red*lum)*fade+5,(green*lum)*fade+10,(blue*lum)*fade+19);
        });
        set=new Model3DGroup();
        // Cut into squares: the software renderer drops a triangle that reaches behind the camera.
        const int cuts=20;var mesh=Lattice(cuts,cuts,(u,v)=>new Point3D(-8.5+17*u,0,-8.5+17*v));
        for(int i=0;i<=cuts;i++)for(int j=0;j<=cuts;j++)mesh.TextureCoordinates.Add(new Point(.001+.998*i/cuts,.001+.998*j/cuts));
        for(int i=0;i+2<mesh.TriangleIndices.Count;i+=3){int a=mesh.TriangleIndices[i],b=mesh.TriangleIndices[i+1],c=mesh.TriangleIndices[i+2];if(Vector3D.CrossProduct(mesh.Positions[b]-mesh.Positions[a],mesh.Positions[c]-mesh.Positions[a]).Y<0){mesh.TriangleIndices[i+1]=c;mesh.TriangleIndices[i+2]=b;}}
        mesh.Freeze();
        var mat=new MaterialGroup();mat.Children.Add(new DiffuseMaterial(floor));mat.Children.Add(new SpecularMaterial(B("#2A3340"),18));
        set.Children.Add(new GeometryModel3D(mesh,mat){BackMaterial=mat});
        for(int i=0;i<9;i++){
            double a=Math.PI*(1.0+i/8.0),x=6.1*Math.Cos(a),z=5.4*Math.Sin(a)-.2;var tone=Col(x<0?near:far);string ink=string.Format("#{0:X2}{1:X2}{2:X2}",tone.R*2/5,tone.G*2/5,tone.B*2/5);
            var pillar=Group(Metal(0,.22,.52,.46,"#1B2740",6),Metal(.22,2.3+.5*Math.Sin(i*2.4),.30,.21,"#16213A",6));
            double top=2.3+.5*Math.Sin(i*2.4);
            pillar.Children.Add(Metal(top,top+.08,.27,.27,"#8C6A3C",6));pillar.Children.Add(Metal(top+.12,top+.52,.13,0,ink,4,true));pillar.Children.Add(Metal(top+.12,top+.02,.13,0,ink,4,true));
            set.Children.Add(Node(pillar,x,0,z,1,a*57));
        }
        if(anime){
            // The floor becomes flat stone with drawn joints; the obelisks are inked like the figures.
            var ground=new GeometryModel3D(mesh,Unlit(Plate((ImageBrush)floor,1024,7,.5,1.75)));ground.BackMaterial=ground.Material;set.Children.RemoveAt(0);set=Drawn(set,.03);set.Children.Insert(0,ground);
        }
        set.Freeze();stages[near+far+anime]=set;return set;
    }
}
