using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        // Original Workshop Harpie_1 geometry and face UVs. Only the disk under the feet is omitted.
        static MeshGeometry3D birdSource;
        static readonly Material[] birdDyes=new Material[4];
        static Material FeatherPalette(int v){
            if(birdDyes[v]!=null)return birdDyes[v];
            var tex=new FormatConvertedBitmap(Load("Art/54.skin.png"),PixelFormats.Bgra32,null,0);
            int w=tex.PixelWidth,h=tex.PixelHeight;
            var data=new byte[4*w*h];tex.CopyPixels(data,w*4,0);
            for(int y=0;y<h/2;y++)for(int x=0;x<w;x++){
                int k=(y*w+x)*4;
                double b=data[k],g=data[k+1],r=data[k+2],l=Math.Max(b,Math.Max(g,r));
                bool locks=x>=w/2&&x<w*.72,plume=x>=w*.72&&g>r*1.1;
                if(locks&&v!=2){
                    data[k]=(byte)(l*(v==0?.23:v==1?1:.74));data[k+1]=(byte)(l*(v==0?.81:v==1?.26:.10));data[k+2]=(byte)(l*(v==0?1:v==1?.36:.93));
                }else if(plume&&v==2){data[k]=(byte)Math.Min(255,l*1.29);data[k+1]=(byte)(l*.52);data[k+2]=(byte)(l*.94);}
                else if(plume&&v==1){data[k]=(byte)(l*.22);data[k+1]=(byte)(l*.86);data[k+2]=(byte)l;}
                else if(v<2&&x>=.25*w&&x<.5*w&&b>r*1.18){data[k]=(byte)(l*.22);data[k+1]=(byte)(l*.84);data[k+2]=(byte)l;}
            }
            var pic=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,data,w*4);pic.Freeze();
            var mat=new DiffuseMaterial(new ImageBrush(pic){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile});
            mat.Freeze();return birdDyes[v]=mat;
        }
        void Flock(bool toon){
            if(birdSource==null){
                var geo=(MeshGeometry3D)((GeometryModel3D)FigureArt("Art/54").Children[0]).Geometry;
                if(geo.Positions.Count!=4516)throw new InvalidOperationException("Rebind Harpie_1 before changing the Workshop mesh");
                var foot=geo.Positions.Skip(4322).ToArray();
                double cx=(foot.Max(p=>p.X)+foot.Min(p=>p.X))*.5,cz=(foot.Max(p=>p.Z)+foot.Min(p=>p.Z))*.5;
                double ground=geo.Bounds.Y,scale=1/geo.Bounds.SizeY;
                var m=new MeshGeometry3D{Positions=new Point3DCollection(geo.Positions.Take(4322).Select(p=>P((p.X-cx)*scale,(p.Y-ground)*scale,(p.Z-cz)*scale))),
                    TextureCoordinates=new PointCollection(geo.TextureCoordinates.Take(4322)),Normals=new Vector3DCollection(geo.Normals.Take(4322))};
                for(int j=0;j<geo.TriangleIndices.Count;j+=3)if(geo.TriangleIndices[j]<4322)
                    for(int i=0;i<3;i++)m.TriangleIndices.Add(geo.TriangleIndices[j+i]);
                m.Freeze();birdSource=m;
            }
            if(toon)Dancer(3);else for(int v=0;v<3;v++)Dancer(v);
            Drive(P(0,.35,0),-8,12,-16);
        }
        void Dancer(int v){
            bool toon=v==3;int side=toon?0:v-1;
            var rest=birdSource.Positions.ToArray();
            var dye=FeatherPalette(v);
            var mesh=birdSource.Clone();var body=new GeometryModel3D(mesh,dye){BackMaterial=dye};
            var mount=Group(body);root.Children.Add(mount);
            // Skinned contours cannot use the rigid-part outline cache.
            MeshGeometry3D outline=null;
            if(anime){
                outline=birdSource.Clone();
                mount.Children.Add(new GeometryModel3D(outline,null){BackMaterial=new DiffuseMaterial(B("#15112A"))});
            }
            Action<Beat> pose=q=>{
                double t=q.clock,phase=t*5.7+v*.93,life=1-q.fall;
                double beat=.26*Math.Sin(phase)*life+.41*q.wind-.57*q.strike-.34*q.hit;
                double lift=(toon?.02:side==0?.344:.025)+life*.038*Math.Sin(phase-.85)+.09*q.wind-.073*q.strike;
                double slide=side*(.29+.047*Math.Cos(phase*.5)*life+.09*q.wind-.064*q.strike);
                mount.Transform=FilmTransform(slide,lift,side==0&&!toon?-.19:.03+.31*q.strike,1,side*(16+19*q.wind-33*q.strike)+(toon?22+35*q.strike:0),6*q.hit+side*7);
                var pts=new Point3D[rest.Length];
                for(int i=0;i<rest.Length;i++){
                    var p=rest[i];double x=p.X,y=p.Y,z=p.Z,s=x<0?-1:1;
                    double wing=Smooth((Math.Abs(x)-.071)/.064)*Smooth((y-.59)/.13);
                    double head=Smooth((y-.784)/.035)*(1-Smooth((Math.Abs(x)-.054)/.038)),leg=Smooth((.595-y)/.31);
                    double poseAngle=toon?(s<0?-.74:-1.04):side==0?-.42:side*s<0?-1.31:-.51;
                    TurnJoint(ref x,ref y,s*.068,.767,s*(poseAngle+beat-.76*q.fall),wing);
                    TurnJoint(ref x,ref z,s*.068,0,s*(.27*Math.Cos(phase)+.66*q.strike-.38*q.wind),wing);
                    TurnJoint(ref y,ref z,.55,0,(s*.10+.08*Math.Cos(phase)+.48*q.wind-.67*q.strike)*leg,leg);
                    double k=toon?1.28:.29;
                    TurnJoint(ref z,ref y,.00,.817,.32,head);
                    x*=1+k*head;y+=(y-.784)*head*k*.85;z+=z*k*head;
                    if(toon){y-=.16*Smooth((y-.28)/.48);x*=1.05;z*=1.14;}
                    if(i>=3937)z+=.033*Math.Sin(phase-3*z)*Smooth(-z/.12);
                    pts[i]=P(x,y,z);
                }
                mesh.Positions=new Point3DCollection(pts);
                if(outline!=null){
                    for(int i=0;i<pts.Length;i++)pts[i]+=birdSource.Normals[i]*.0022;
                    outline.Positions=new Point3DCollection(pts);
                }
            };
            pose(new Beat());joints.Add(pose);
        }
        // Jinzo's helmet is supported by the high circuit collar. The double blade
        // wraps around the torso, with a second rib underneath the leading edge.
        void PsychicHand(int side,Point3D wrist){
            const string casing="#146052",dark="#081A26",metal="#BAD7C9";
            var hand=Here();
            Func<double,double,double,Point3D> p=(x,y,z)=>wrist+new Vector3D(side*x,y,z);
            Rod(casing,p(0,.067,.017),wrist,.054,.042,12);
            Loop(metal,p(0,.032,.011),YAxis,.048,.008,18);
            Egg(dark,wrist.X,wrist.Y,wrist.Z,.054,.055,.034);
            Fin(casing,dark,p(0,.047,.03),p(0,-.045,.031),.055,.019);
            Jewel(p(0,0,.048),.018,metal,"#FB0953");
            for(int j=0;j<4;j++){
                double x=(j-1.5)*.026,len=j==1?.105:j==3?.074:.093;
                var knuckle=p(x,-.032,.008);var middle=p(x*1.11,-.032-len*.49,.02);
                var end=p(x*1.12,-.032-len*.84,.037);
                Egg(metal,knuckle.X,knuckle.Y,knuckle.Z,.015,.017,.017);
                Hinge(hand.g,knuckle,X1,1.2+j*.25,side<0?14+j*2:-8-j*2,24);
                Rod(casing,knuckle,middle,.014,.011,8);
                Egg(dark,middle.X,middle.Y,middle.Z,.013,.013,.013);
                Hinge(part,middle,X1,1.3,side<0?16:-19,13);
                Rod(metal,middle,end,.011,.009,8);
                Rod(casing,end,p(x*1.09,-.032-len,.056),.01,.003,8);
            }
            Hinge(hand.g,p(-.035,.007,.013),YAxis,4*side,26*side,32);
            Rod(casing,p(-.035,.007,.013),p(-.078,-.015,.043),.02,.015);
            Rod(metal,p(-.078,-.015,.043),p(-.069,-.046,.072),.015,.007);
            Sit(hand);
        }

        void PsychicPlate(){
            // Continuous, outward-facing layers on the chest. No dependency on an arm's final joint.
            for(int j=0;j<2;j++){
                int layer=j;
                Func<double,double,Point3D> curve=(u,v)=>{
                    double t=2*u-1;
                    return P(t*(.43-.066*layer),.626+.028*layer+(.184+.013*layer)*t*t+.083*v*(1-.96*t*t),
                        .232-.125*t*t+.016*layer-.012*v);
                };
                Sheet(layer==0?"#348B6E":"#7EC4A6","#082622",8,48,curve,.011);
                var path=new Point3D[25];
                for(int i=0;i<25;i++)path[i]=curve(i/24.0,0);
                Curve("#DCF6ED",.006,.006,path);
            }
        }

        void Psychic(){
            const string bottle="#063D36",jet="#051822",mint="#6FDAA2",chrome="#BDDCCA",amber="#FABC2B",bronze="#984511",rubber="#10202B";
            // The waist is the common attachment for both long legs and the raised upper body.
            foreach(int s in both){
                var hip=P(.079*s,.68,0);var knee=P(.123*s,.358,.048*s);
                Joint(hip,X1,s*1.5,-8*s,s*31);
                Rod(jet,hip,knee,.087,.063);
                for(int n=0;n<6;n++)Loop(bottle,hip+(knee-hip)*(.19+.13*n),knee-hip,.081-.003*n,.008,18);
                Egg(bottle,knee.X,knee.Y,knee.Z,.063,.056,.06);
                Hinge(part,knee,X1,1,14,34);
                Rod(bottle,knee,P(.147*s,.054,.03*s),.079,.054);
                Egg(rubber,.149*s,.05,.054+.03*s,.074,.05,.129);
                for(int n=0;n<5;n++)Loop(n%2==0?mint:jet,P((.124+.004*n)*s,.323-n*.052,.04*s),YAxis,.075-n*.004,.007,18);
            }
            // The long split coat hangs from the belt with a separate moving panel on each side.
            foreach(int s in both){
                Hinge(root,P(.096*s,.655,0),new Vector3D(1,0,s*.04),1.5*s,-8*s,31*s);
                Func<double,double,Point3D> cloth=(u,v)=>{
                    double t=.285+u*2.88,r=.143+.126*v+.019*Math.Sin(Math.PI*v)+.006*Math.Sin(14*u);
                    return P(s*r*Math.Sin(t),.675-.641*v,.94*r*Math.Cos(t));
                };
                Sheet(s>0?bottle:"#105444",s>0?"#105444":bottle,18,18,cloth,.007);
                for(int j=0;j<4;j++){
                    double t=j*.218;
                    Curve(j==0?chrome:"#20866B",.009,.005,cloth(t,0),cloth(t,.51),cloth(t,1));
                }
            }
            var waist=Group();root.Children.Add(waist);
            waist.Transform=new Transform3DGroup{Children={
                new ScaleTransform3D(1,1.105,1,0,.395,0),new TranslateTransform3D(0,.274,0)}};
            Hinge(waist,P(0,.395,0),new Vector3D(1,-.38,0),1.6,9,-46);
            var torso=Here();
            Egg(jet,0,.397,0,.141,.095,.105);
            Rod(amber,P(0,.364,0),P(0,.406,0),.146,.146,20);
            Block(jet,0,.387,.154,.058,.031,.011);
            Tube(jet,.82,0,.345,0,.128,.09,0,.465,0,.132,.115,0,.604,0,.186,.126,0,.708,0,.214,.133,0,.763,0,.164,.108);
            for(int j=0;j<7;j++)Loop(bottle,P(0,.4+.042*j,0),YAxis,.124+j*.008,.013,24);
            Rod(bottle,P(0,.69,0),P(0,.957,0),.211,.117,24);
            Loop(amber,P(0,.955,0),YAxis,.118,.012,28);
            for(int j=0;j<18;j++){
                double y=.368+.032*j;
                Block(bronze,0,y,.169,.069-.002*j,.016,.018);
                Block(amber,0,y+.004,.183,.062-.002*j,.012,.009);
            }
            PsychicPlate();
            foreach(int s in both){
                Sit(torso);
                Curve(amber,.011,.008,P(.061*s,.361,.194),P(.044*s,.75,.192),P(.019*s,.916,.166),P(.102*s,.959,.061));
                Curve(mint,.012,.01,P(.119*s,.409,.116),P(.135*s,.693,.132),P(.105*s,.777,.15));
                // Raised sockets for the four locking lugs.
                for(int j=0;j<2;j++){
                    double x=s*(.084+j*.041),y=.866-.087*j;
                    Block(mint,x,y,.141,.043,.049,.016);
                    Block(jet,x,y,.158,.032,.039,.015);
                    Rod(chrome,P(x,y,.173),P(x+.054*s,y-.069,.212),.013,.011);
                    Rod(amber,P(x-.032*s,y-.046,.201),P(x+.053*s,y-.024,.197),.018,.021,8);
                    Rod(chrome,P(x+.046*s,y-.017,.094),P(x+.117*s,y+.024,.037),.023,.001);
                }
                // A slightly trailing elbow in repose, with the forearm flexing toward the body.
                // Keep the entire chain outside the torso's non-uniform scale for consistent limb lengths.
                var arm=Group();torso.g.Children.Add(arm);
                arm.Transform=new ScaleTransform3D(1,1/1.105,1,0,.712,0);
                var sh=P(.207*s,.712,-.009);var elbow=P(.249*s,.474,-.04);
                var wrist=P(.216*s,.289,.056);
                bool cast=s<0;
                var abduction=new AxisAngleRotation3D(Z1,0);
                var lift=new AxisAngleRotation3D(X1,0);
                arm.Transform=new Transform3DGroup{Children={
                    new RotateTransform3D(abduction,sh),new RotateTransform3D(lift,sh),arm.Transform}};
                joints.Add(q=>{
                    double action=q.strike*(1-q.fall);
                    abduction.Angle=s*(1.3*Math.Sin(2.1*q.clock)+12*q.wind+(cast?6:15)*action);
                    lift.Angle=1.6*s*Math.Sin(2.1*q.clock)+6*q.wind-(cast?84:21)*action+26*q.fall;
                });
                Hinge(arm,sh,YAxis,1.3*s,cast?9:-6,8*s);
                Egg(bottle,sh.X,.696,sh.Z,.079,.084,.085);
                Rod(rubber,sh,elbow,.063,.048);
                for(int j=0;j<5;j++){
                    var mid=sh+(elbow-sh)*(.31+.142*j);
                    Loop(j==0||j==4?mint:bottle,mid,elbow-sh,.062-.003*j,.007,18);
                }
                Egg(jet,elbow.X,elbow.Y,elbow.Z,.054,.054,.054);
                var bend=new AxisAngleRotation3D(X1,0);
                var forearm=Group();part.Children.Add(forearm);
                forearm.Transform=new RotateTransform3D(bend,elbow);
                joints.Add(q=>bend.Angle=2*Math.Sin(2.1*q.clock+.6*s)-32*q.wind-(cast?15:27)*q.strike+12*q.fall);
                Hinge(forearm,elbow,YAxis,1.5*s,-4*s,0);
                var axis=wrist-elbow;
                Rod(bottle,elbow,wrist,.06,.038,14);
                Rod("#165B4C",elbow+axis*.14,elbow+axis*.72,.066,.047,12);
                Loop(chrome,elbow+axis*.16,axis,.063,.005,18);
                Loop(mint,elbow+axis*.79,axis,.046,.006,18);
                for(int j=0;j<2;j++){
                    var a=elbow+axis*(.24+j*.24)+X1*(s*.046);
                    Rod(chrome,a,a+new Vector3D(.047*s,.052,-.014),.015,.001,7);
                }
                Hinge(part,wrist,X1,1.5,cast?19:-3,18);
                Hinge(part,wrist,YAxis,1.5*s,29*s,10);
                var handPose=Group();part.Children.Add(handPose);
                handPose.Transform=new Transform3DGroup{Children={
                    new ScaleTransform3D(.85,.89,.86,wrist.X,wrist.Y,wrist.Z),
                    new RotateTransform3D(new AxisAngleRotation3D(YAxis,-35*s),wrist)}};
                Hinge(handPose,wrist,Z1,1.2*s,4*s,4);
                PsychicHand(s,wrist+new Vector3D(0,-.045,.012));
            }
            var collar=Group();torso.g.Children.Add(collar);
            collar.Transform=new ScaleTransform3D(1,1/1.105,1,0,.945,0);
            Hinge(collar,P(0,.926,.011),new Vector3D(1,.21,0),2,-14,31);
            var skull=Here();headSeat=skull;headAt=P(0,1.076,.125);snout=.068;
            Egg("#E68186",0,1.092,.007,.123,.123,.113);
            Tube("#CC6369",1,0,.946,.044,.046,.053,0,1.023,.022,.104,.087,0,1.093,.007,.122,.11);
            Curve(bottle,.021,.022,P(0,1.045,.123),P(0,1.143,.111),P(0,1.21,.046),P(0,1.211,-.041),P(0,1.147,-.093));
            for(int j=0;j<3;j++)Block(bottle,0,1.083+j*.046,.122-.012*j,.026,.021,.012);
            foreach(int s in both){
                for(int j=0;j<3;j++){
                    double y=1.107+.014*j;
                    Curve("#7C3543",.003,.001,P(.024*s,y,.116-.004*j),P(.052*s,y+.013,.105-.005*j),P(.071*s,y+.006,.094-.007*j),P(.093*s,y+.023,.067-.007*j));
                    Rod("#943E47",P(.057*s,y+.01,.106-.006*j),P(.047*s,y+.025,.105-.004*j),.002,.001);
                }
                Egg(chrome,.121*s,1.049,.021,.022,.038,.023);
                Curve(bottle,.016,.014,P(.113*s,1.083,.062),P(.100*s,1.047,.096),P(.061*s,.985,.11),P(.029*s,.959,.119));
                Egg(jet,.054*s,1.045,.121,.046,.032,.021);
                Egg(mint,.054*s,1.045,.131,.042,.029,.017);
                Egg("#330B23",.054*s,1.045,.143,.034,.022,.012);
                Hinge(skull.g,P(.054*s,1.045,.143),YAxis,6,s*17,-22);
                Egg("#FA1455",.054*s,1.045,.154,.021,.014,.006);
                Egg("#FFD3C0",.047*s,1.052,.161,.009,.004,.002);
                Sit(skull);
                Jewel(P(.105*s,1.008,.107),.018,bottle,"#ED1554");
                Rod(mint,P(.096*s,1.006,.095),P(.058*s,.945,.081),.012,.013);
            }
            Jewel(P(0,1.089,.134),.018,jet,"#225744");
            Jewel(P(0,1.168,.109),.014,bottle,jet);
            Egg(bottle,0,.975,.109,.065,.052,.037);
            Egg(chrome,0,.975,.129,.054,.044,.024);
            foreach(int s in both){
                Rod(bottle,P(.022*s,1.048,.149),P(.058*s,1.007,.142),.009,.008);
                Rod(jet,P(.051*s,.998,.144),P(.031*s,.948,.148),.006,.004);
                Jewel(P(.079*s,1.001,.13),.014,bottle,"#F5194A");
            }
            Fin(mint,bottle,P(0,1.033,.154),P(0,.99,.161),.022,.009);
            for(int i=-2;i<=2;i++)Rod(jet,P(-.033,.973+i*.011,.154),P(.033,.973+i*.011,.154),.003,.003);
            Drive(P(0,.66,0),-8,11,-16);
        }

        // The assembled Guardian has a single pair of heavy arms. The wind spirit
        // folds its claws into its waist and the water spirit flares below it.
        void Tribunal(int id){
            bool stack=id==127;
            if(stack){
                foreach(int s in both){
                    Joint(P(.11*s,.412,-.067),new Vector3D(1,.1,s*.31),2,-s*12,s*23);
                    Tube("#123BBA",.77,.091*s,.445,-.063,.076,.085,.261*s,.273,-.041,.103,.119,.356*s,.09,.024,.112,.128,.401*s,-.073,.122,.138,.141);
                    Fin("#2765E4","#171E69",P(.227*s,.329,.017),P(.413*s,-.069,.243),.097,.071);
                    Egg("#132061",.391*s,-.057,.139,.149,.061,.17);
                }
                Body();
            }
            if(stack||id==126)ElementBody(126,0,stack?.88:1,stack);
            if(stack||id==125)ElementBody(125,stack?.403:0,stack?.79:1,stack);
            if(stack||id==124)ElementBody(124,stack?.762:0,1,stack);
            Drive(P(0,.29,0),-6,9,-14);
        }
        void ElementBody(int id,double y0,double scale,bool stack){
            var pad=LocalBody(0,y0,0,scale,0);
            Hinge(pad,P(0,.255,0),new Vector3D(.3,1,.08),3,id==125?-16:13,23);
            var core=Here();int order=id-125;
            var bob=new TranslateTransform3D();var rig=new Transform3DGroup();
            rig.Children.Add(core.g.Transform);rig.Children.Add(bob);core.g.Transform=rig;
            joints.Add(q=>{
                bob.OffsetY=(stack?.014:.026)*Math.Sin(2.8*q.clock+order*1.7)+order*(.077*q.wind-.026*q.strike+.12*q.fall);
                bob.OffsetZ=.054*Math.Sin(.62+order*.72)*q.strike;
            });
            if(id==126)WaterForm(core,stack);
            if(id==125)WindForm(core,stack);
            if(id==124){if(stack)ThunderForm(core,true);else ThunderIdol(core);}
            Body();
        }
        void WaterForm(Seat core,bool combined){
            const string blue="#28238D",ice="#91E4FF";
            Tube(blue,1,0,.012,0,.01,.01,0,.081,0,.177,.12,0,.198,0,.276,.204,0,.379,0,.223,.15,0,.471,0,.106,.08);
            TideMantle(core,combined);
            Hinge(core.g,P(0,.4,.066),X1,5,21,-24);
            var mask=Here();
            Egg(blue,0,.43,.132,.178,.172,.074);
            Egg(ice,0,.447,.177,.142,.144,.059);
            Loop("#2B215E",P(0,.444,.19),Z1,.15,.018,24);
            Curve(navy,.012,.009,P(-.012,.548,.224),P(0,.554,.225),P(0,.346,.239),P(-.035,.359,.235));
            Curve(navy,.013,.008,P(-.108,.471,.222),P(-.043,.472,.241),P(-.067,.415,.239),P(-.112,.386,.221));
            Curve(navy,.014,.006,P(.101,.514,.219),P(.018,.449,.241),P(.061,.406,.237),P(.112,.38,.216));
            Egg(ink,0,.236,.195,.086,.084,.048);
            Egg(sky,0,.243,.232,.064,.06,.02);
            Jaw(mask.g,P(0,.227,.163),39);
            Egg("#397ED4",0,.198,.218,.073,.03,.046);
            Sit(mask);headSeat=mask;headAt=P(0,.241,.205);snout=.063;
            for(int j=0;j<3;j++)Jewel(P(0,.146-.044*j,.16-.032*j),.027,blue,ice);
        }
        void WindForm(Seat core,bool stack){
            const string sea="#03AB73",leaf="#23E898",tide="#035446";
            Egg(sea,0,.266,0,.264,.217,.151);
            foreach(int s in both){
                Egg(sea,.122*s,.269,.054,.137,.116,.139);
                Egg(leaf,.139*s,.299,.142,.099,.071,.056);
                Egg(gold,.224*s,.377,-.037,.117,.119,.099);
                Curve(sun,.009,.014,P(.014*s,.086,.177),P(.096*s,.159,.178),P(.155*s,.191,.144));
            }
            Jewel(P(0,.147,.152),.079,sun,"#074633");Egg(red,0,.145,.213,.041,.018,.012);
            Hinge(core.g,P(0,.31,.05),YAxis,4,-21,48);
            headSeat=Here();headAt=P(0,.412,.162);snout=.095;
            Egg(sea,0,.398,.083,.162,.204,.137);
            Egg(leaf,0,.418,.177,.12,.166,.064);
            // Inscribed wind seal.
            Curve(sun,.011,.007,P(-.113,.302,.219),P(-.077,.369,.239),P(-.07,.548,.214),P(.076,.551,.212),P(.086,.346,.236),P(.116,.31,.213),P(.121,.354,.217));
            Rod(gold,P(-.045,.499,.239),P(.043,.521,.234),.009,.008);
            Rod(gold,P(0,.516,.241),P(0,.342,.245),.009,.01);
            Block(gold,0,.425,.24,.055,.036,.007);Block(tide,0,.425,.249,.042,.024,.004);
            Rod(gold,P(-.055,.349,.241),P(.049,.365,.238),.009,.008);
            WindArms(core,stack);
        }
        void WindArms(Seat core,bool stack,bool imported=false){
            string sea=imported?"#008454":"#03AB73",leaf=imported?"#12C585":"#23E898";
            foreach(int s in both){
                var sh=P(.254*s,.347,.023);var el=stack?P(.271*s,.182,.06):P(.395*s,.224,.074);
                var wrist=stack?P(.176*s,.102,.164):P(.265*s,.15,.235);
                Hinge(core.g,sh,new Vector3D(1,.32*s,.1),4*s,stack?-20:-54,s*55);
                Egg(sea,sh.X,sh.Y,sh.Z,.111,.106,.112);
                Rod(sea,sh,el,.101,.091,16);Egg(sea,el.X,el.Y,el.Z,.096,.098,.099);
                Hinge(part,el,X1,3,-34,44);
                Rod(sea,el,wrist,stack?.084:.115,.069,18);
                Egg(sea,(el.X+wrist.X)*.5,(el.Y+wrist.Y)*.5,(el.Z+wrist.Z)*.5,.108,.107,.116);
                Loop(leaf,wrist,el-wrist,.068,.011,18);Egg(sea,wrist.X,wrist.Y,wrist.Z,.077,.068,.075);
                Hinge(part,wrist,Z1,s*5,32*s,31);var palmRig=Here();
                for(int i=0;i<4;i++){
                    var a=wrist+new Vector3D(s*.019*(i-1),.021*(i-1),.036);
                    Flex(palmRig.g,a,X1,.48*i,4,19+3*i,23);
                    Curve(leaf,.024,.008,a,a+new Vector3D(-s*.048,.013,.067),a+new Vector3D(-s*(stack?.083:.126),-.028,.132),a+new Vector3D(-s*(stack?.103:.166),-.088,.141));
                }
            }
        }
        void ThunderForm(Seat core,bool tall){
            const string yellow="#D6A122",dark="#784312",hi="#FFE867",plate="#A12A17",lip="#E74120";
            Tube(yellow,.76,0,.073,0,.11,.08,0,.196,0,.217,.128,0,.322,0,.31,.161,0,.423,0,.241,.142);
            for(int j=0;j<3;j++)Curve(hi,.016,.018,P(-.178,.146+.048*j,.068),P(0,.112+.046*j,.145),P(.178,.146+.048*j,.068));
            foreach(int s in both){
                for(int j=0;j<3;j++){
                    double y=.214+.033*j;
                    Curve(j==0?hi:plate,.032,.048,P(0,y,.19),P(.261*s,y+.151,.149),P(.455*s,y+.215,.031));
                }
                for(int j=0;j<5;j++){
                    double x=.197+j*.058;
                    Fin(lip,plate,P(x*s,.396+.027*j,.072),P(s*(x+.035),.571+.013*j,-.038),.044,.053,.27);
                }
            }
            Hinge(core.g,P(0,.393,0),X1,3,14,39);
            headSeat=Here();headAt=P(0,.463,.143);snout=.067;
            Egg(dark,0,.464,.03,.177,.144,.126);
            Egg("#33141A",0,.472,.131,.118,.089,.056);
            foreach(int s in both){
                Tube(yellow,.83,.116*s,.376,.107,.041,.052,.138*s,.474,.083,.057,.062,.117*s,.571,.043,.049,.048,.065*s,.614,.016,.04,.043,0,.636,.005,.03,.032);
                Curve(hi,.013,.004,P(.095*s,.392,.172),P(.117*s,.512,.166),P(.067*s,.606,.077));
                Rod("#FF2718",P(.012*s,.46,.191),P(.079*s,.493,.182),.016,.005);
                Egg(hi,.031*s,.471,.202,.012,.009,.005);
            }
            foreach(int s in both){
                Curve(yellow,.019,.016,P(.054*s,.592,.006),P(.213*s,.611,-.075),P(.342*s,.449,-.064));
                Egg(yellow,.218*s,.599,-.067,.07,.07,.069);
            }
            Egg(yellow,0,.686,.006,.071,.071,.073);
            Plate(yellow,dark,P(0,.451,.19),P(0,.293,.224),new Vector3D(.104,0,0),new Vector3D(0,0,.047));
            Fin(hi,yellow,P(0,.657,0),P(0,.557,.155),.068,.056);
            foreach(int s in both){
                var sh=P(.379*s,.39,.01);var el=P(.506*s,tall?-.062:.184,.056);
                var palm=P(.397*s,tall?-.57:-.046,.263);
                Hinge(core.g,sh,new Vector3D(1,.11*s,.07*s),s*3,-58+13*s,49);
                Egg(yellow,sh.X,.389,0,.141,.129,.125);
                Loop(dark,sh,el-sh,.128,.018,22);
                Rod(yellow,sh,el,.062,.056,14);
                Rod(hi,sh+(el-sh)*.23,sh+(el-sh)*.77,.035,.025);
                Hinge(part,el,X1,4,-31,38);
                var d=palm-el;
                Rod(dark,el,el+d*.11,.089,.134,12);
                Rod(yellow,el+d*.10,el+d*.62,.137,.145,18);
                Rod(yellow,el+d*.62,palm,.144,.083,14);
                Loop(hi,el+d*.14,d,.139,.009,20);
                for(int j=-1;j<2;j++)Rod(j==0?hi:dark,el+d*.17+new Vector3D(.063*j,.049,.104),el+d*.81+new Vector3D(.055*j,.043,.086),.009,.004);
                Hinge(part,palm,new Vector3D(1,0,s*.4),5,-24,36);
                Egg(yellow,palm.X,palm.Y,palm.Z,.092,.073,.081);
                for(int j=-1;j<3;j++){
                    var a=palm+new Vector3D(.039*j,0,.038);
                    Curve(yellow,.022,.011,a,a+new Vector3D(-.028*s,-.073,.066),a+new Vector3D(-.084*s,-.134,.092));
                }
            }
        }

        void ChainCollar(Model3DGroup parent){
            var original=Here();
            Hinge(parent,P(0,.866,-.042),X1,2,-4,6);
            var collar=Here();
            Rod("#301B2D",P(0,.81,-.064),P(0,.894,-.018),.098,.091,22);
            foreach(int s in both)Loop("#E8B152",P(0,.852+.042*s,-.041+.023*s),new Vector3D(0,1,.55),.096,.008,24);
            for(int j=-2;j<=2;j++)Jewel(P(.091*Math.Sin(j*.67),.837,.092*Math.Cos(j*.67)-.037),.017,gold,sky);
            Hinge(collar.g,P(0,.823,.055),X1,9,-35,32);
            Hinge(part,P(0,.823,.055),Z1,11,26,32);
            for(int j=0;j<12;j++){
                double a=j/11.0;
                Loop(j%2==0?brass:sun,P(.343*a*a,.814-.384*a+.183*a*a,.07+.429*a),j%2==0?Z1:new Vector3D(.87,.41,-.09),.032,.006,12);
            }
            Sit(original);
        }
        void FamiliarDrake(){
            const string ruby="#9D2030",muscle="#BC3A31",maroon="#4F1625",horn="#431A23",blush="#FC8A62";
            c=ruby;
            Joint(P(0,.284,0),new Vector3D(1,.27,0),2,11,37);
            var core=Here();
            Tube(ruby,1,0,.137,-.124,.074,.09,0,.258,-.083,.152,.139,0,.39,-.029,.118,.123,0,.548,.008,.201,.154,0,.613,.002,.112,.104);
            foreach(int s in both){
                Egg(muscle,s*.082,.536,.091,.114,.077,.085);
                for(int j=0;j<3;j++)Egg(ruby,.039*s,.444-.049*j,.104-j*.016,.042,.032,.024);
                Leg(core.g,s,.086,s,.102,.251,-.094,.194,.186,.035,.224,.071,-.081,.169,.034,.062);
                Span(core.g,s,P(.135*s,.523,-.068),1.16,-21,4,ruby,maroon,horn,false);
                var sh=P(.158*s,.559,.01);var elbow=P(.352*s,.461,.11);var wrist=P(.489*s,.621,.221);
                Hinge(core.g,sh,new Vector3D(.22,0,1),s*5,26*s,42*s);
                Tube(muscle,1,sh.X,sh.Y,sh.Z,.076,.073,.262*s,.516,.061,.048,.048,elbow.X,elbow.Y,elbow.Z,.036,.034);
                Hinge(part,elbow,YAxis,4*s,-31*s,16);
                Tube(ruby,1,elbow.X,elbow.Y,elbow.Z,.041,.046,.414*s,.539,.151,.049,.048,wrist.X,wrist.Y,wrist.Z,.04,.039);
                Hinge(part,wrist,X1,5,39,48);
                for(int j=-1;j<2;j++){
                    var a=wrist+new Vector3D(j*.049,.012,j*.008);
                    Curve(maroon,.031,.023,wrist,a+YAxis*.064,a+new Vector3D(-.029*s,.056,.073));
                    Curve(bone,.023,.001,a+new Vector3D(-.029*s,.056,.073),a+new Vector3D(-.064*s,.012,.111),a+new Vector3D(-.084*s,-.062,.129));
                }
            }
            Hinge(core.g,P(0,.264,-.12),YAxis,15,37,44);
            Tube(ruby,1,0,.26,-.122,.13,.115,.126,.118,-.417,.075,.074,.319,.091,-.44,.053,.054,.51,.19,-.29,.032,.038,.536,.34,-.16,.001,.001);
            var crest=Neck(core.g,new[]{0,.53,.03,.105,.096,0,.655,.011,.084,.085,0,.766,-.078,.077,.081,0,.855,-.045,.076,.072,0,.931,.066,.065,.067,0,.947,.129,.072,.076},1.20,ruby,blush,horn,maroon,"","#56F246",0,-6,.43,false,0,.72);
            Sit(crest);
            Drive(P(0,.32,0),-6,8,-14);
        }

        void Parasite(bool thousand){
            string shell=thousand?"#502046":"#093B50",ridge=thousand?"#BC85AB":"#C6BDA0",dark=thousand?"#341C54":"#0C1925",gem=thousand?"#E8C945":"#95C831";
            Joint(P(0,.448,0),new Vector3D(1,.35,.1),4,27,73);var core=Here();
            Rod(dark,P(0,.006,0),P(0,.309,0),.004,.088);
            for(int j=0;j<6;j++)Loop(ridge,P(0,.058+.038*j,0),YAxis,.014+.011*j,.005,16);
            Rod(thousand?shell:alloy,P(0,.267,0),P(0,.398,.014),.141,.053,18);
            Loop(ridge,P(0,.276,0),YAxis,.137,.009,22);
            Egg(dark,0,.523,0,.175,.209,.154);
            Egg("#090B1D",0,.494,.114,.124,.124,.086);
            for(int j=0;j<16;j++){
                double angle=j*Math.PI/8,dx=Math.Sin(angle),dy=Math.Cos(angle);
                var pivot=P(.112*dx,.494+.112*dy,.157);
                Hinge(core.g,pivot,new Vector3D(-dy,dx,0),4,48,-18);
                Rod(ridge,pivot,pivot+new Vector3D(-.034*dx,-.034*dy,.047),.023,.014,7);
            }
            Hinge(core.g,P(0,.619,.074),new Vector3D(.6,1,0),8,23,48);
            var head=Here();
            if(thousand){
                ThousandMask();
            }else{
                Tube(shell,.83,0,.638,.033,.078,.079,-.04,.666,.141,.064,.066,-.089,.61,.233,.057,.055);
                for(int i=0;i<5;i++)Loop(ridge,P(-.007*i,.687+.028*i,.091+.018*i),new Vector3D(0,1,.65),.058-.006*i,.009,16);
                Egg(ink,-.029,.82,.16,.029,.045,.033);
                Jewel(P(-.029,.828,.188),.012,ridge,red);
            }
            if(!thousand){
                double ex=-.094,ey=.606,ez=.271,r=.041;
                Egg(ink,ex,ey,ez,r*1.25,r,.032);
                foreach(int s in both)Curve(gem,r*.22,.004,P(ex,ey+r*.46,ez+.031),P(ex+s*r,ey+r*.83,ez+.021),P(ex+s*r*1.44,ey+r*1.29,ez-.012));
                Hinge(head.g,P(ex,ey,ez),YAxis,18,29,60);
                Jewel(P(ex,ey,ez+.022),r,gem,"#110A29");
                Egg("#FFEC6B",ex,ey,ez+.022+r*.69,r*.17,r*.42,.007);
            }
            foreach(int s in both){
                Sit(core);
                var sh=P(.263*s,.72,.01);var elbow=P(.355*s,.479,.03);var wrist=P(.345*s,.296,.129);
                if(thousand){
                    elbow=P(.32*s,.583,.092);wrist=P(.391*s,.414,.226);
                    Fin(steel,alloy,P(.103*s,.425,.049),P(.254*s,.342,.185),.034,.022);
                }
                Hinge(core.g,P(.088*s,.625,0),Z1,s*5,(thousand?18:31)*s,49*s);
                var mantle=Here();
                Tube(shell,.92,.071*s,.604,0,.102,.107,.194*s,.728,.006,.116,.113,.305*s,.769,.014,.091,.089,.428*s,.851,.014,.002,.001);
                for(int j=0;j<3;j++)Loop(ridge,P(s*(.139+.078*j),.668+j*.047,.003),new Vector3D(s,.73,0),.109-j*.006,.011,18);
                if(thousand){
                    EyeMantle(mantle,s);
                }else{
                    Hinge(mantle.g,P(.116*s,.764,-.062),new Vector3D(1,.23,0),6,34,-55);
                    Sheet("#201B24",dark,12,10,(u,v)=>P(s*(.151+.127*v+(.039+.086*Math.Sin(2.6*v))*(2*u-1)),.759+.394*v,-.056-.127*v+.027*Math.Sin(Math.PI*u)));
                    for(int j=-1;j<2;j++)Curve(ridge,.01,.006,P((.151+.039*j)*s,.759,-.05),P((.218+.129*j)*s,.973,-.098),P((.278+.084*j)*s,1.153,-.175));
                    for(int k=1;k<5;k++)Rod(ridge,P((.041+.024*k)*s,.755+.076*k,-.045-.024*k),P((.255+.03*k)*s,.789+.076*k,-.045-.024*k),.006,.006);
                }
                Hinge(mantle.g,sh,new Vector3D(1,.34*s,0),3,-38,43);
                if(thousand)Egg(shell,sh.X,sh.Y,sh.Z,.112,.116,.104);
                Rod(shell,sh,elbow,thousand?.106:.083,thousand?.077:.061);
                Hinge(part,elbow,X1,4,-43,37);
                Rod(shell,elbow,wrist,.067,.041);
                for(int i=0;i<4;i++){
                    var a=elbow+(wrist-elbow)*(.28*i);
                    Loop(thousand?bone:ridge,a,wrist-elbow,.066-.006*i,thousand?.011:.007,16);
                    Jewel(a+new Vector3D(0,0,.061-.006*i),.024,thousand?bone:ridge,thousand?"#301029":"#234733");
                    Fin(steel,alloy,a+new Vector3D(.044*s,0,0),a+new Vector3D(.122*s,.079,.01),.019,.013);
                }
                Hinge(part,wrist,X1,6,-34,29);
                if(thousand){
                    Egg(shell,wrist.X,wrist.Y,wrist.Z,.076,.056,.065);
                    for(int j=-1;j<3;j++){
                        var start=wrist+new Vector3D((j-.5)*.045*s,-.013,.028);
                        Curve(steel,.021,.001,start,start+new Vector3D(.021*s,.051,.082),start+new Vector3D(.056*s,.016,.154),start+new Vector3D(.061*s,-.051,.193));
                    }
                    Curve(bone,.027,.001,wrist,wrist+new Vector3D(-.087*s,-.032,.053),wrist+new Vector3D(-.116*s,.021,.154));
                    continue;
                }
                for(int j=-1;j<=1;j++){
                    var a=wrist+new Vector3D(.032*j,0,.012);
                    Curve(steel,.021,.001,a,a+new Vector3D(-.036*s,-.072,.075),a+new Vector3D(-.121*s,-.107,.127));
                }
            }
            headSeat=core;headAt=P(0,.494,.152);snout=.079;
        }

        void BattlePlate(bool mage){
            const string onyx="#100D27",lilac="#6267AE",silver="#C6CEDC";
            string shell=mage?"#153980":"#29245F",rim=mage?"#5682CF":"#807DC2",trim=mage?"#F11165":"#F9CA58",gem=mage?"#43EDC7":"#229FB3";
            foreach(int s in both){
                var hip=P(.063*s,.431,0);var knee=P(.147*s,.244,.086*s);var heel=P(.159*s,.056,.055*s);
                Joint(hip,new Vector3D(1,.12,.19),s*2,-s*23,36*s);
                Rod(onyx,hip,knee,.072,.054);
                Rod(shell,hip,knee,.066,.059,10);
                Hinge(part,knee,X1,1,18,31);
                Rod(onyx,knee,heel,.069,.049);
                for(int i=0;i<4;i++)Rod(shell,knee+(heel-knee)*(.24*i),knee+(heel-knee)*(.24*i+.19),.076-.006*i,.064-.005*i,12);
                Fin(rim,shell,knee+new Vector3D(0,.091,.029),knee+new Vector3D(0,-.074,.089),.066,.042);
                Tube(shell,.65,heel.X,.048,heel.Z-.044,.052,.044,heel.X,.047,heel.Z+.054,.061,.042,heel.X,.054,heel.Z+.17,.006,.011);
            }
            Joint(P(0,.426,0),new Vector3D(.69,.85,.1),2,mage?27:-43,61);
            var torso=Here();
            Rod(onyx,P(0,.354,0),P(0,.7,0),.102,.155);
            for(int j=0;j<7;j++){
                double y=.412+.039*j;
                Rod(j<4&&!mage?silver:shell,P(0,y,0),P(0,y+.031,0),.091+j*.009,.107+j*.01,14);
                foreach(int s in both)Fin(shell,onyx,P(0,y,.113+j*.008),P((.124+.009*j)*s,y+.062,.042),.028,.027);
            }
            foreach(int s in both){
                Fin(shell,onyx,P(.064*s,.449,.057),P(.211*s,.283,-.044),.069,.048);
                Curve(trim,.008,.014,P(0,.55,.171),P(.098*s,.653,.155),P(.176*s,.747,.081));
                Fin(shell,onyx,P(.019*s,.575,.152),P(.161*s,.736,.09),.068,.022);
                Jewel(P(.097*s,.701,.136),.026,trim,red);
            }
            if(mage)for(int j=0;j<12;j++){
                double u=(j-5.5)/6;
                var pivot=P(.069*u,.844,-.061);
                Hinge(torso.g,pivot,new Vector3D(1,.28,u),8+4*u,-33+17*u,32*u);
                Tube(onyx,1,pivot.X,.844,-.061,.018,.017,u*.213,.878+.041*Math.Cos(j*5),-.211,.015,.013,u*.299,.814+.171*Math.Sin(j*3),-.316,.009,.007,u*.466,.794+.322*Math.Cos(j*2.7),-.383,.001,.001);
            }
            Hinge(torso.g,P(0,.725,.018),new Vector3D(1,-.66,0),4,-26,45);
            var head=Here();headSeat=head;headAt=P(0,.827,.112);snout=.045;
            if(mage)ChaosHelm();else{
            Egg(onyx,0,.828,.012,.102,.136,.107);
            Fin(shell,lilac,P(0,.969,.031),P(0,.811,.12),.096,.025);
            for(int j=0;j<4;j++)Rod(silver,P(-.036,.753+j*.014,.107),P(.036,.753+j*.014,.107),.005,.006);
            foreach(int s in both){
                Rod(onyx,P(.006*s,.831,.12),P(.075*s,.858,.091),.016,.008);
                Rod(mage?gem:"#FF4433",P(.008*s,.829,.129),P(.062*s,.85,.114),.008,.003);
                Curve(trim,.01,.004,P(.082*s,.93,.068),P(.065*s,.847,.111),P(.077*s,.776,.098),P(.041*s,.717,.086));
                    Fin(shell,lilac,P(.062*s,.862,.048),P(.243*s,1.105,-.121),.076,.046);
                    Curve(silver,.011,.002,P(.073*s,.889,.086),P(.181*s,1.003,.003),P(.243*s,1.105,-.121));
            }
            Fin(trim,brass,P(0,.851,.141),P(0,1.101,-.038),.019,.02);
            Jewel(P(0,.895,.119),.031,trim,gem);
            }
            foreach(int s in both){
                var sh=P(.189*s,.676,0);var elbow=P(.295*s,.527,.031);var hand=P(.212*s,.404,.268);
                Hinge(torso.g,sh,new Vector3D(1,s*.31,.22),3*s,s<0?-54:-78,61);
                Rod(onyx,sh,elbow,.072,.051);
                for(int j=0;j<6;j++)Rod(mage?shell:silver,sh+(elbow-sh)*(.16*j),sh+(elbow-sh)*(.16*j+.125),.079-j*.003,.081-j*.003,12);
                Egg(shell,sh.X,.704,.01,.112,.098,.113);
                Loop(rim,sh,elbow-sh,.109,.012,20);
                if(!mage){
                    Curve(trim,.014,.009,P(sh.X,.638,.107),P(.271*s,.704,.099),P(.332*s,.79,.04));
                    Fin(shell,lilac,P(.156*s,.668,.079),P(.383*s,.852,-.041),.108,.06);
                    Fin(onyx,lilac,P(.229*s,.69,-.042),P(.367*s,.806,-.205),.078,.032);
                }
                Hinge(part,elbow,new Vector3D(1,.24,0),2,-34,29);
                for(int j=0;j<4;j++){
                    var a=elbow+(hand-elbow)*(.24*j);
                    Rod(shell,a,a+(hand-elbow)*.27,.091-.007*j,.074-.006*j,14);
                    Loop(rim,a,hand-elbow,.088-.007*j,.006,16);
                }
                Hand(s,hand.X,hand.Y,hand.Z,shell,1.61,s>0);
                if(s>0)continue;
                Hinge(part,hand,new Vector3D(.3,.1,1),2,mage?41:-65,39);
                var axis=new Vector3D(mage?-.218:.341,.922,.076);var across=new Vector3D(.922,-axis.X,0);
                Rod(onyx,hand-axis*.345,hand+axis*.134,.024,.021);
                for(int j=-6;j<=2;j++)Rod(trim,hand+axis*(j*.05),hand+axis*(j*.05+.012),.027,.026,10);
                if(mage){
                    Rod(shell,hand,hand+axis*.536,.024,.023);
                    var crown=hand+axis*.55;
                    foreach(int sign in both)Curve(trim,.024,.003,crown,crown+across*(.078*sign)+axis*.083,crown+axis*.23);
                    Jewel(crown+axis*.088,.055,trim,gem);
                }else{
                    var guard=hand+axis*.167;
                    Rod(trim,guard-across*.15,guard+across*.15,.028,.031,10);
                    Jewel(guard+Z1*.047,.074,trim,gem);
                    Sheet("#C3DDFA","#415280",18,7,(u,v)=>guard+axis*(v*.711)+across*((2*u-1)*(.106-.026*v)*Math.Sqrt(1-v*v)-.118*v*v)+Z1*(.034*Math.Sin(Math.PI*u)),.018);
                    Curve(gold,.016,.005,guard-across*.076,guard+axis*.377-across*.129,guard+axis*.711-across*.118);
                }
            }
            Drive(P(0,.32,0),-7,13,-21);
        }
    }
}
