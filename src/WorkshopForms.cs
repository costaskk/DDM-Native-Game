using System;
using System.Collections.Generic;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        // Slifer is one unskinned mesh. Bind in GLB space so coincident UV seams
        // get identical deformation, and sample the same pose for the lightning.
        const string skyAsset="Prints/slifer";
        static GeometryModel3D skySource;
        bool skyImported;
        public static bool HasSkyMesh(){
            return System.IO.File.Exists(skyAsset+".mesh")&&System.IO.File.Exists(skyAsset+".skin.png");
        }
        struct SkyJoint {
            public Point3D p;
            public double wing,tail,neck,jaw,body;
            public SkyJoint(Point3D point){
                p=point;
                double x=p.X,y=p.Y,z=p.Z,w=Math.Abs(x-.064);
                wing=Smooth((w-.115)/.205)*Smooth((y+.015)/.157)*Smooth((.195-z)/.179);
                tail=Smooth((-x-.187)/.304)*Smooth((.105-y)/.162);
                neck=Smooth((y-.005)/.188)*Smooth((.23-w)/.12)*Smooth((z+.07)/.18);
                jaw=neck*Smooth((z-.13)/.092)*Smooth((.256-y-.09*(z-.21))/.037);
                body=Smooth((y+.73)/.89);
            }
            public Point3D Sample(double flap,double coil,double nod,double gape,double heave,double thrust,double turn,double fold){
                double x=p.X,y=p.Y,z=p.Z,s=x<.064?-1:1;
                if(wing>0){
                    TurnJoint(ref x,ref z,.064+s*.18,-.034,s*flap,wing);
                    TurnJoint(ref x,ref y,.064+s*.18,.28,-s*fold,wing);
                }
                if(tail>0)TurnJoint(ref z,ref y,-.24,-.08,coil,tail);
                if(jaw>0)TurnJoint(ref z,ref y,.172,.226,-gape,jaw);
                if(neck>0){
                    TurnJoint(ref z,ref y,.042,.185,nod,neck);
                    TurnJoint(ref x,ref z,.094,.035,turn,neck);
                }
                return P(x+body*turn*.19,y+heave*body,z+thrust*(.55*body+.45*neck));
            }
        }
        void SkyMesh(){
            skyImported=true;
            if(skySource==null){
                skySource=(GeometryModel3D)FigureArt(skyAsset).Children[0];
                skySource.Freeze();
            }
            var src=(MeshGeometry3D)skySource.Geometry;
            var live=new MeshGeometry3D{Positions=src.Positions,Normals=src.Normals,TextureCoordinates=src.TextureCoordinates,TriangleIndices=src.TriangleIndices};
            root.Children.Add(new GeometryModel3D(live,skySource.Material){BackMaterial=skySource.BackMaterial});
            var weights=new SkyJoint[src.Positions.Count];
            for(int i=0;i<weights.Length;i++)weights[i]=new SkyJoint(src.Positions[i]);
            var points=new Point3D[weights.Length];
            var socket=new SkyJoint(P(.1,.253,.341));
            headAt=socket.p;snout=0;jawCount++;
            joints.Add(q=>{
                double t=q.clock,f=q.fall,awake=1-f;
                double flap=(.245*Math.Sin(2.42*t)+.32*q.wind-.41*q.strike)*awake-.73*f;
                double coil=.24*Math.Sin(1.91*t+.94)*awake+.33*q.strike-.46*f;
                double nod=.089*Math.Sin(2.24*t)*awake+.22*q.wind-.21*q.strike+.1*q.hit-.42*f;
                double gape=.37*JawOpen(q)+.025*Math.Sin(2.67*t)*awake;
                double heave=(.031*Math.Sin(2.42*t-.84)+.074*q.wind-.082*q.hit)*awake-.26*f;
                double thrust=.162*q.strike-.067*q.wind-.044*q.hit;
                double turn=.112*Math.Sin(1.44*t)*awake*(1-q.strike);
                double fold=.068*Math.Sin(2.42*t-.91)*awake+.53*f-.16*q.wind;
                for(int i=0;i<points.Length;i++)points[i]=weights[i].Sample(flap,coil,nod,gape,heave,thrust,turn,fold);
                var posed=new Point3DCollection(points);posed.Freeze();live.Positions=posed;
                headAt=socket.Sample(flap,coil,nod,0,heave,thrust,turn,fold);
            });
            Drive(P(0,-.24,0),-6,9,-12);
        }
        // The small Workshop piece has a long, downward pointed skull, two
        // forked shoulder hooks and a curled, jewelled lower spine.
        // Secondary joints have their own phase so plates and digits settle in sequence.
        // Evaluate from the current beat, keeping paused previews and replays deterministic.
        void Flex(Model3DGroup parent,Point3D pivot,Vector3D axis,double lag,double idle,double spread,double fold){
            part=Group();parent.Children.Add(part);serial=joints.Count+1;
            var rotation=new AxisAngleRotation3D(axis,0);
            part.Transform=new RotateTransform3D(rotation,pivot);
            joints.Add(q=>{
                double wave=Math.Sin(2.6*q.clock-lag);
                double sweep=spread*(q.strike-.52*q.wind-.24*q.hit);
                rotation.Angle=(idle*wave+sweep)*(1-q.fall)+fold*q.fall;
            });
        }
        void CursedRelic(){
            const string shell="#E7AD3F",ridge="#FFDD80",shade="#9B5320",ruby="#BF1432";
            Joint(P(0,.27,-.015),YAxis,6,-29,49);
            var spine=Here();
            Tube(shell,.82,.39,.042,.053,.005,.009,.29,.068,.025,.065,.05,.18,.09,-.089,.084,.059,
                0,.116,-.126,.091,.081,-.047,.189,-.011,.089,.073,0,.33,.041,.088,.096,
                0,.49,.002,.122,.129,0,.604,-.086,.118,.10,0,.701,.018,.079,.081);
            for(int j=0;j<5;j++){
                double y=.161+.064*j;
                Egg(ridge,0,y,.07+.044*Math.Sin(j*.85),.098,.052,.061);
                if(j<3)Jewel(P(0,y,.123+.044*Math.Sin(j*.85)),.033,shade,ruby);
            }
            foreach(int s in both){
                Sit(spine);
                for(int j=0;j<4;j++){
                    var a=P(.059*s,.326+.063*j,-.025);
                    Curve(shell,.046,.006,a,a+new Vector3D(.106*s,.03,.021),a+new Vector3D(.194*s,-.023,.053),a+new Vector3D(.241*s,-.102,.092));
                }
                var basePt=P(.087*s,.541,-.063);
                Hinge(spine.g,basePt,new Vector3D(.07,1,.41),s*10,s*39,s*79);
                var elbow=P(.314*s,.692,-.089);
                Rod(shell,basePt,elbow,.089,.055);
                Egg(ridge,elbow.X,elbow.Y,elbow.Z,.071,.061,.084);
                Flex(part,elbow,Z1,.74,s*6,-s*17,-s*36);
                for(int j=0;j<3;j++){
                    var tip=P((.401+.126*j)*s,.458-.029*j,.129-.13*j);
                    var bend=P((.332+.11*j)*s,.648-.031*j,.064-.12*j);
                    Curve(j==1?ridge:shell,.047,.003,elbow,bend,tip);
                    if(j>0)Sheet("#F4BA58",shade,8,7,(u,v)=>elbow+(tip-elbow)*v+
                        new Vector3D(-.121*s*u*v,.072*Math.Sin(Math.PI*v)+.048*Math.Sin(Math.PI*u)*v,.128*u*v),.009);
                }
                Jewel(elbow+new Vector3D(.04*s,.025,.047),.037,shade,ruby);
                Sit(spine);Jewel(P(.108*s,.543,.024),.045,shade,ruby);
                Fin(ridge,shell,P(.063*s,.59,-.068),P(.171*s,.796,-.207),.043,.045);
            }
            Hinge(spine.g,P(0,.64,-.03),X1,5,21,32);
            headSeat=Here();headAt=P(0,.69,.085);snout=.35;
            Tube(ridge,.73,0,.715,-.077,.083,.086,0,.71,.084,.132,.113,0,.66,.202,.101,.079,
                 0,.596,.313,.048,.045,0,.477,.438,.005,.006);
            Curve(shell,.059,.002,P(0,.75,.031),P(0,.942,-.069),P(0,1.103,-.203));
            Fin(ridge,shell,P(0,.786,.126),P(0,1.096,-.202),.039,.042);
            foreach(int s in both){
                Curve(shade,.012,.002,P(.121*s,.707,.119),P(.091*s,.721,.218),P(.017*s,.614,.338));
                Curve(shell,.016,.004,P(.085*s,.642,.208),P(.059*s,.587,.291),P(.014*s,.512,.4));
                for(int j=0;j<3;j++){
                    var fang=P((.057-.011*j)*s,.588-.016*j,.242+.033*j);
                    Fin(bone,shade,fang,fang+new Vector3D(-.006*s,-.043+.006*j,.013),.01,.009);
                }
                Egg(shade,.099*s,.67,.193,.026,.049,.057);
                Egg(ruby,.117*s,.673,.208,.016,.034,.044);
                Egg("#FFE8BD",.13*s,.688,.226,.007,.012,.014);
                Fin(shell,shade,P(.054*s,.694,.199),P(.202*s,.775,-.077),.031,.034);
                Fin(shell,shade,P(.102*s,.644,.122),P(.147*s,.495,.161),.033,.024);
                Jewel(P(.105*s,.724,.089),.03,shade,ruby);
            }
            Jaw(headSeat.g,P(0,.628,.128),32);
            Sheet("#702338",shade,8,7,(u,v)=>P((2*u-1)*.056*(1-v),.612-.114*v,.142+.236*v),.009);
            Curve(shell,.051,.003,P(0,.63,.115),P(0,.568,.252),P(0,.496,.386));
            Body();Drive(P(0,.31,0),-8,16,-14);
        }
        // The supplied #32 mesh also uses the face atlas on its hands.
        // Cut the head island in model coordinates, retaining its original UVs.
        static GeometryModel3D magicianFace;
        static GeometryModel3D ChaosFace(){
            if(magicianFace!=null)return magicianFace;
            var raw=(GeometryModel3D)FigureArt("Art/32").Children[0];
            var source=(MeshGeometry3D)raw.Geometry;
            var face=new MeshGeometry3D();var map=new Dictionary<int,int>();
            var indices=source.TriangleIndices;
            for(int i=0;i<indices.Count;i+=3){
                bool keep=true;
                for(int j=i;j<i+3;j++){
                    var t=source.TextureCoordinates[indices[j]];
                    if(t.X>.5||t.Y>.5||source.Positions[indices[j]].Y<.397)keep=false;
                }
                if(!keep)continue;
                for(int j=i;j<i+3;j++){
                    int key=indices[j],v;
                    if(!map.TryGetValue(key,out v)){
                        v=face.Positions.Count;map.Add(key,v);
                        var p=source.Positions[key];
                        // Undo the slight turn and tilt in the staff pose.
                        double u=p.X+.0126,w=p.Z+.051;
                        double x=u*.968+w*.251,z=w*.968-u*.251;
                        double y=p.Y-.506;
                        face.Positions.Add(P(x*1.98,.804+(y+.086*z)*1.79,.084+(z-.086*y)*2.12));
                        face.TextureCoordinates.Add(source.TextureCoordinates[key]);
                    }
                    face.TriangleIndices.Add(v);
                }
            }
            if(map.Count!=200)throw new InvalidOperationException("Unexpected Dark Magician head mesh");
            // Curve the new edge midpoints against the original vertex normals.
            // Source vertices are fixed, including the eyelids and corners of the mouth.
            Smooth(face);
            var refined=face.Clone();
            var mids=new Dictionary<long,int>();
            Func<int,int,int> split=(a,b)=>{
                long key=((long)Math.Min(a,b)<<32)|(uint)Math.Max(a,b);
                int ix;if(mids.TryGetValue(key,out ix))return ix;
                var edge=face.Positions[b]-face.Positions[a];
                var na=face.Normals[a];var nb=face.Normals[b];
                var mid=face.Positions[a]+edge*.5;
                if(Vector3D.DotProduct(na,nb)>.38)
                    mid+=(nb*Vector3D.DotProduct(nb,edge)-na*Vector3D.DotProduct(na,edge))*.125;
                ix=refined.Positions.Count;mids.Add(key,ix);
                refined.Positions.Add(mid);
                var uv=face.TextureCoordinates[a];refined.TextureCoordinates.Add(uv+(face.TextureCoordinates[b]-uv)*.5);
                return ix;
            };
            var tris=refined.TriangleIndices;tris.Clear();
            Action<int,int,int> triangle=(a,b,c)=>{tris.Add(a);tris.Add(b);tris.Add(c);};
            for(int j=0;j<face.TriangleIndices.Count;j+=3){
                int a=face.TriangleIndices[j],b=face.TriangleIndices[j+1],c=face.TriangleIndices[j+2];
                int x=split(a,b),y=split(b,c),z=split(c,a);
                triangle(a,x,z);triangle(x,b,y);triangle(z,y,c);triangle(x,y,z);
            }
            face=Smooth(refined);face.Freeze();
            magicianFace=new GeometryModel3D(face,raw.Material){BackMaterial=raw.Material};
            magicianFace.Freeze();return magicianFace;
        }
        // Keep the Workshop index islands, including UV seams. Identify each
        // connected piece by its first vertex in the supplied #32 asset.
        static MeshGeometry3D donor;
        static int[] donorPart;
        static void ReadMagician(){
            if(donor!=null)return;
            donor=(MeshGeometry3D)((GeometryModel3D)FigureArt("Art/32").Children[0]).Geometry;
            int n=donor.Positions.Count;
            donorPart=new int[n];
            for(int i=0;i<n;i++)donorPart[i]=i;
            Func<int,int> rootOf=i=>{while(i!=donorPart[i])i=donorPart[i];return i;};
            var ids=donor.TriangleIndices;
            for(int j=0;j<ids.Count;j+=3){
                int a=rootOf(ids[j]),b=rootOf(ids[j+1]),c=rootOf(ids[j+2]);
                donorPart[a]=donorPart[b]=donorPart[c]=Math.Min(a,Math.Min(b,c));
            }
            for(int j=0;j<n;j++)donorPart[j]=rootOf(j);
        }
        // Transfer each source limb by aligning the two joint axes. Keep the
        // sculpted cross section while adapting the length to the new stance.
        static Func<Point3D,Point3D> FitLimb(Point3D a,Point3D b,Point3D start,Point3D stop,double width){
            Vector3D axis=b-a,goal=stop-start;
            double length=axis.Length;axis.Normalize();
            var cross=Vector3D.CrossProduct(axis,goal);
            if(cross.Length<.00001)cross=X1;
            var rotation=new RotateTransform3D(new AxisAngleRotation3D(cross,Vector3D.AngleBetween(axis,goal)));
            return p=>{
                double t=Vector3D.DotProduct(p-a,axis);
                return start+goal*(t/length)+rotation.Transform(p-a-axis*t)*width;
            };
        }
        void MagicianSection(string color,Func<Point3D,Point3D> transform,params int[] islands){
            ReadMagician();
            var selected=new HashSet<int>(islands);
            var ids=donor.TriangleIndices;var pts=donor.Positions;
            for(int j=0;j<ids.Count;j+=3){
                if(!selected.Contains(donorPart[ids[j]]))continue;
                var a=transform(pts[ids[j]]);var b=transform(pts[ids[j+1]]);var c=transform(pts[ids[j+2]]);
                if(Vector3D.CrossProduct(b-a,c-a).LengthSquared>1e-18)Facet(color,a,b,c);
            }
        }
        void MagicianArmor(string blue,string rim,string band){
            Func<Point3D,Point3D> body=p=>P((p.X+.011*p.Y)*1.25,.385+.774*p.Y,(p.Z+.078)*1.37);
            MagicianSection(blue,body,3057,3105,3130,3768,3772);
            MagicianSection(rim,body,3553);
            MagicianSection(band,body,3601);
            // Straighten the stride below the waist. The central hip piece
            // remains continuous where both sides meet the belt.
            MagicianSection(blue,p=>{
                double t=Smooth((.06-p.Y)/.19);
                return P(p.X*(1.15-.54*t),.383+.687*p.Y,(p.Z+.074-.13*t)*.96);
            },3207,3308,3311);
            Body();
            foreach(int s in both){
                var hip=P(.063*s,.394,.021);var knee=P(.063*s,.273,.012*s+.011);
                var heel=P(.058*s,.064,.017*s);
                for(int j=0;j<2;j++){
                    var mid=hip+(knee-hip)*(.19+.45*j);
                    Rod(band,mid,mid-YAxis*.02,.066,.066,16);
                }
                Joint(knee,X1,1.1,s*10,s*23);
                var ankle=s<0?P(-.106,-.386,-.15):P(.12,-.499,.082);
                var srcKnee=s<0?P(-.128,-.143,.047):P(.103,-.147,.058);
                var leg=FitLimb(srcKnee,ankle,knee,heel,1.08);
                if(s<0)MagicianSection(blue,leg,3502,3520,3534,1552,1573,1594);
                else MagicianSection(blue,leg,3456,3470,3488,1476,1497,1518);
                Rod(blue,knee,heel,.046,.039);
                for(int j=0;j<4;j++){
                    var mid=knee+(heel-knee)*(.058+j*.243);
                    Rod(band,mid,mid-YAxis*.018,.059-j*.003,.059-j*.003,16);
                }
                Func<Point3D,Point3D> boot=p=>heel+new Vector3D((p.X-ankle.X)*1.29,(p.Y-ankle.Y)*(s<0?.423:.611),(p.Z-ankle.Z)*1.08);
                if(s<0)MagicianSection(blue,boot,3314,3340,3349,3353,3364,3368,1615);
                else MagicianSection(blue,boot,3151,3172,3181,3185,3198,3201,1441);
                Loop(band,heel,YAxis,.048,.009,18);
                Body();
            }
        }
        void ChaosEffigy(){
            const string blue="#302971",navy="#100D2D",rim="#6765B7",band="#DF2540";
            Joint(P(0,.448,0),YAxis,2,-14,34);
            var chest=Here();
            MagicianArmor(blue,rim,band);
            Sit(chest);
            Rod(navy,P(0,.672,-.014),P(0,.755,.028),.071,.054);
            for(int j=0;j<2;j++)Loop(band,P(0,.467+j*.059,0),YAxis,.096,.009,24);
            foreach(int s in both){
                Fin(blue,navy,P(.085*s,.533,.013),P(.115*s,.289,.039),.052,.049);
                Fin(band,navy,P(.075*s,.497,.06),P(.103*s,.35,.069),.014,.016);
                for(int j=0;j<5;j++){
                    var a=P(.063*s,.871,-.049);
                    Hinge(chest.g,a,X1,6,-27,34);
                    Curve(navy,.025,.004,a,P((.121+.018*j)*s,.823+.012*j,-.132),P((.157+.023*j)*s,.713+.009*j,-.247-j*.021));
                    Sit(chest);
                }
            }
            Hinge(chest.g,P(0,.742,0),YAxis,4,23,-22);
            headSeat=Here();headAt=P(0,.83,.08);snout=.09;
            part.Children.Add(ChaosFace());
            Egg(blue,0,.868,-.006,.108,.129,.11);
            Egg(blue,0,.901,.076,.094,.084,.085);
            foreach(int s in both){
                Curve(navy,.021,.005,P(.075*s,.836,.094),P(.077*s,.774,.102),P(.053*s,.728,.106));
                Fin(blue,navy,P(.063*s,.855,.093),P(.105*s,.747,.078),.023,.022);
                Curve(band,.008,.003,P(.067*s,.855,.129),P(.094*s,.799,.077),P(.11*s,.774,.051));
            }
            foreach(int s in both){

                Curve(band,.016,.007,P(.003*s,.824,.161),P(.068*s,.853,.135),P(.085*s,.929,.058),P(.048*s,.99,-.015));
                Curve(blue,.047,.008,P(.082*s,.848,0),P(.143*s,.956,-.021),P(.178*s,.995,-.075));
                Loop(band,P(.113*s,.903,-.012),new Vector3D(.6*s,1,-.2),.045,.011,16);
                Fin(rim,blue,P(.075*s,.836,.077),P(.096*s,.737,.088),.02,.013);
            }
            Jewel(P(0,.883,.157),.036,band,"#37E3D0");
            Fin(band,"#FF674E",P(0,.905,.156),P(0,1.033,.021),.021,.025);
            foreach(int s in both){
                Curve(band,.009,.003,P(.018*s,.856,.159),P(.044*s,.904,.156),P(.061*s,.978,.077));
                Curve(rim,.007,.002,P(.063*s,.86,.136),P(.085*s,.894,.08),P(.158*s,.97,-.035));
            }

            foreach(int s in both){
                var sh=P(.148*s,.691,.014);var el=P(.142*s,.575,.094);
                var grip=P(-.102*s,.71,.181+.033*s);
                Hinge(chest.g,sh,new Vector3D(.77,.85*s,0),2,-34,-32);
                var donorShoulder=s<0?P(-.12,.386,-.111):P(.12,.406,-.112);
                var donorElbow=s<0?P(-.15,.375,.062):P(.179,.286,-.159);
                var donorWrist=s<0?P(-.186,.363,.19):P(.286,.19,-.104);
                MagicianSection(blue,FitLimb(donorShoulder,donorElbow,sh,el,1.30),s<0?3373:3404);
                Egg(blue,el.X,el.Y,el.Z,.055,.055,.056);
                Egg(blue,sh.X,sh.Y,sh.Z,.078,.073,.082);
                Loop(band,sh,el-sh,.076,.013,16);
                Hinge(part,el,YAxis,1,-s*62,s*35);
                var axis=grip-el;
                var forearm=FitLimb(donorElbow,donorWrist,el,grip,1.42);
                if(s<0)MagicianSection(blue,forearm,1868,2589,4162,2047,2546);
                else MagicianSection(blue,forearm,1943,3780,2068,2568);
                Rod(blue,el,grip,.042,.034);
                for(int j=0;j<3;j++){
                    var mark=el+axis*(.118+j*.27);
                    Rod(band,mark,mark+axis*.084,.066-j*.005,.066-j*.005,22);
                    Loop("#FF5A53",mark,axis,.064-j*.005,.002,22);
                }
                var palm=s<0?P(-.201,.35,.258):P(.334,.155,-.074);
                var glove=FitLimb(donorWrist,palm,grip-axis*.136,grip+axis*.046,1.04);
                if(s<0)MagicianSection(rim,glove,291,359);
                else MagicianSection(rim,glove,194,242);
                Loop(band,grip-axis*.133,axis,.047,.007,18);
                if(s>0)for(int j=0;j<4;j++){
                    var knuckle=grip+new Vector3D(.009*j-.02,.014*j-.022,.022);
                    Curve(blue,.009,.006,knuckle-X1*.02,knuckle+Z1*.011,knuckle+X1*.015-Z1*.004);
                }
                if(s<0)continue;
                Flex(part,grip,Z1,1.2,1.4,-12,16);
                var heel=grip+new Vector3D(.294,-.53,0);
                var shaft=grip-heel;
                Fin(band,navy,heel+shaft*.13,heel-shaft*.07,.019,.016);
                for(int j=0;j<3;j++)Loop(band,heel+shaft*(.12+.05*j),shaft,.017,.004,16);
                var crown=grip+new Vector3D(-.114,.205,0);
                Rod(navy,grip+new Vector3D(.294,-.53,0),crown,.016,.018);
                Loop("#FF7167",crown+Z1*.014,Z1,.054,.004,28);
                Loop(band,crown,Z1,.054,.018,24);
                Jewel(crown,.031,navy,"#46E4CA");
                foreach(int h in both)Fin(band,navy,crown+new Vector3D(.049*h,-.014,0),crown+new Vector3D(.064*h,.093,-.012),.019,.02);
            }
            Body();Drive(P(0,.31,0),-4,9,-14);
        }
        void ThunderIdol(Seat core){
            const string plum="#302035",metal="#554859",rim="#897586",red="#C02454",hi="#FA6080";
            Tube(plum,.82,0,.065,0,.138,.093,0,.194,0,.203,.146,0,.354,0,.33,.173,0,.419,0,.214,.102);
            for(int j=0;j<4;j++)Loop(metal,P(0,.098+.042*j,0),YAxis,.151+.017*j,.018,22);
            foreach(int s in both){
                Sit(core);
                Curve(gold,.016,.018,P(0,.688,-.041),P(.181*s,.648,-.059),P(.209*s,.557,-.054),P(.224*s,.408,.003));
                Egg(gold,.194*s,.599,-.046,.072,.077,.077);
                Fin("#FFE794",gold,P(.19*s,.657,.015),P(.19*s,.552,.03),.037,.013);
                Curve(metal,.04,.063,P(0,.287,.171),P(.243*s,.348,.144),P(.411*s,.402,.024));
                Curve(red,.041,.067,P(0,.32,.184),P(.233*s,.383,.166),P(.419*s,.425,.034));
                for(int k=0;k<4;k++){
                    var a=P((.171+.081*k)*s,.367+.021*k,.143-.026*k);
                    Fin(red,hi,a,a+new Vector3D(.026*s,.114+.033*(k%2),-.034),.054,.049);
                }
                var sh=P(.352*s,.364,0);var el=P(.391*s,.156,.073);var wrist=P(.207*s,.169,.261);
                Hinge(core.g,sh,X1,3,-46,53);Egg(plum,sh.X,sh.Y,0,.104,.096,.107);
                Rod(metal,sh,el,.059,.046);Egg(plum,el.X,el.Y,el.Z,.079,.084,.085);
                Hinge(part,el,YAxis,3*s,32*s,28);
                Rod(metal,el,wrist,.091,.086);Loop(rim,wrist,wrist-el,.081,.013,20);
                Hinge(part,wrist,X1,4,19,32);
                Egg(metal,wrist.X,wrist.Y,wrist.Z,.082,.084,.064);
                var hand=Here();
                for(int j=-1;j<3;j++){
                    var a=wrist+new Vector3D(-.038*s,.036*j,.021);
                    var b=a+new Vector3D(-.071*s,.01*j,.031);
                    Flex(hand.g,a,YAxis,.31*j+1,s*3,s*(21+j*3),s*28);
                    Egg(rim,a.X,a.Y,a.Z,.024,.021,.022);
                    Rod(metal,a,b,.023,.02);Rod(rim,b,b+new Vector3D(-.041*s,-.021,.011),.019,.008);
                }
            }
            Sit(core);Egg(gold,0,.689,-.041,.079,.081,.081);
            Fin("#FFE794",gold,P(0,.755,.021),P(0,.632,.039),.038,.017);
            Hinge(core.g,P(0,.405,.074),YAxis,4,-21,56);
            headSeat=Here();headAt=P(0,.457,.124);snout=.103;
            Egg(plum,0,.466,.083,.115,.129,.124);
            Fin(red,plum,P(0,.499,.141),P(0,.659,.093),.028,.052);
            Loop(rim,P(0,.469,.174),Z1,.098,.012,24);
            // Raised thunder seal on the dark face.
            Block(gold,0,.518,.2,.043,.005,.006);
            Block(gold,0,.486,.212,.064,.005,.006);
            Block(gold,0,.489,.214,.005,.031,.006);
            foreach(int s in both){
                Block(gold,.061*s,.473,.211,.005,.016,.005);
                Block(gold,.04*s,.427,.207,.005,.027,.005);
            }
            for(int j=0;j<3;j++)Block(gold,0,.404+.023*j,.211,.043,.004,.004);
            Block(gold,0,.426,.213,.004,.024,.004);
        }
        void TideMantle(Seat core,bool combined){
            const string sea="#23166D",trim="#6255E9";
            foreach(int s in both){
                var rootPt=P(.049*s,.399,-.024);
                Hinge(core.g,rootPt,Z1,3*s,16*s,48*s);var mantle=Here();
                for(int j=0;j<4;j++){
                    int k=j;
                    var edge=rootPt+new Vector3D(Math.Sin(.73+k*.62)*s*.342*(combined?1.18:1),(.185-k*.157)*(combined?1.17:1),-.123);
                    Flex(mantle.g,rootPt,YAxis,.44*j,3*s,(j-1.5)*6*s,22*s);
                    Curve(trim,.013,.004,rootPt,rootPt+(edge-rootPt)*.55+Z1*.128,edge);
                    Sheet(j%2==0?"#3928C9":"#4D38DD",sea,13,12,(u,v)=>{
                        double a=.73+(k+u)*.62;
                        double reach=(.342+.073*Math.Sin(u*Math.PI))*(combined?1.18:1);
                        return rootPt+new Vector3D(s*Math.Sin(a)*v*reach,
                            v*(.185-(k+u)*.157+.034*Math.Sin(Math.PI*u))*(combined?1.17:1),
                            .105*Math.Sin(u*Math.PI)*v+.094*Math.Sin(v*Math.PI)-.123*v*v);
                    },.035);
                }
                Sit(mantle);Curve(trim,.026,.004,P(.074*s,.447,.113),P(.105*s,.539,.104),P(.126*s,.609,.017));
            }
            Sit(core);
        }
    }
}
