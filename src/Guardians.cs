using System;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        // Additional Workshop sculpts. Every attachment is built under its moving parent.
        static bool WorkshopCast(int id){
            switch(id){
                case 2:case 55:case 57:case 120:case 124:case 125:case 126:case 127:
                case 134:case 138:case 180:case 191:case 292:case 305:case 315:case 322:
                case 332:case 333:case 334:case 335:case 336:case 359:return true;
                default:return false;
            }
        }
        void BuildCast(int id){
            switch(id){
                case 124:case 125:case 126:case 127:
                    if(id==127){
                        GatePart(126,0,.81);GatePart(125,.491,.70);GatePart(124,.883,.875);
                    }else GatePart(id,0,1);
                    Drive(P(0,.14,0),-7,14,-19);break;
                case 2:case 55:case 332:case 334:case 335:case 359:Enchantress(id);break;
                case 134:case 305:case 333:case 336:ToonCast(id);break;
                case 180:case 191:case 315:Royal(id);break;
                case 292:case 322:Fortune(id==322);break;
                case 138:PetDrake();break;
                case 120:Maze();break;
                case 57:MoonWolf();break;
            }
            Body();
        }
        Model3DGroup LocalBody(double x,double y,double z,double size,double yaw){
            var n=Group();n.Transform=FilmTransform(x,y,z,size,yaw,0);root.Children.Add(n);return n;
        }
        void Eyes(double y,double z,double width,double radius,string iris,bool fierce){
            foreach(int s in both){
                double x=s*width;
                Egg("#FFFFF2",x,y,z,radius*.81,radius,radius*.54);
                Egg(iris,x-s*.13*radius,y,z+.45*radius,radius*.52,radius*.72,radius*.19);
                Egg(ink,x-s*.14*radius,y,z+.59*radius,radius*.32,radius*.50,radius*.15);
                Egg("#FFFFFF",x-.23*radius,y+.33*radius,z+.73*radius,radius*.17,radius*.18,radius*.06);
                if(fierce)Rod(ink,P(x-s*.81*radius,y+.44*radius,z+.72*radius),P(x+s*radius,y+1.23*radius,z+.3*radius),.21*radius,.055*radius);
            }
        }
        void GatePart(int id,double y0,double scale){
            bool thunder=id==124,wind=id==125;
            string shell=thunder?"#B97B23":wind?"#139960":"#5343B7",rim=thunder?"#FADA6B":wind?"#61F0B4":"#B4BEFF";
            var pivot=LocalBody(0,y0,0,scale,0);
            Hinge(pivot,P(0,.21,0),new Vector3D(.4,1,0),4,thunder?-17:wind?20:-13,32);
            var torso=Here();
            if(thunder){
                Egg(shell,0,.306,0,.312,.192,.208);
                for(int j=0;j<4;j++)Fin(gold,brass,P(0,.152+.048*j,.194),P(0,.091+.058*j,.155),.153+.032*j,.027);
                foreach(int s in both){
                    Plate("#AB2621","#59172A",P(.013*s,.261,.191),P(.429*s,.524,.028),new Vector3D(.03*s,-.104,0),new Vector3D(0,0,.061));
                    Curve(sun,.024,.016,P(.005*s,.193,.227),P(.259*s,.396,.194),P(.446*s,.551,.066));
                    for(int j=0;j<4;j++){
                        var p=P(s*(.19+j*.068),.439+.031*j,.024);
                        Fin("#B3221B",wine,p,p+new Vector3D(.042*s,.171-.022*j,-.116),.053,.052);
                    }
                }
                Hinge(torso.g,P(0,.426,0),X1,3,18,42);
                Egg("#CA912A",0,.501,0,.196,.181,.159);
                Plate(gold,brass,P(0,.669,-.068),P(0,.527,.217),new Vector3D(.169,0,0),new Vector3D(0,.058,0));
                Egg(ink,0,.501,.149,.153,.056,.046);
                foreach(int s in both){
                    Fin(gold,brass,P(.128*s,.549,.114),P(.109*s,.321,.15),.065,.047);
                    Rod("#FF442D",P(.022*s,.495,.20),P(.121*s,.521,.183),.017,.009);
                }
                Fin(sun,brass,P(0,.523,.178),P(0,.284,.211),.094,.055);
                Jewel(P(0,.621,.151),.041,brass,red);
            }else if(wind){
                Egg(shell,0,.309,.006,.298,.254,.198);
                foreach(int s in both){
                    Egg("#12B980",.137*s,.285,.081,.165,.161,.141);
                    Egg(gold,.252*s,.45,-.027,.149,.119,.113);
                    Fin(rim,shell,P(.104*s,.281,.197),P(.286*s,.404,.139),.049,.021);
                }
                Jewel(P(0,.155,.191),.079,sun,"#0B5A46");
                Hinge(torso.g,P(0,.321,.062),YAxis,6,25,-40);
                Rod("#177651",P(0,.282,.112),P(0,.576,.068),.176,.108,10);
                Loop(sun,P(0,.409,.205),Z1,.135,.014,26);
                Egg("#2FC286",0,.409,.195,.125,.129,.027);
                foreach(int s in both){
                    Rod(sun,P(.043*s,.489,.225),P(.061*s,.351,.225),.013,.011);
                    Rod(ink,P(.018*s,.413,.23),P(.092*s,.452,.22),.018,.006);
                    Rod(bone,P(.025*s,.413,.246),P(.067*s,.432,.242),.006,.003);
                }
                Rod(sun,P(-.057,.487,.226),P(.062,.487,.226),.012,.013);
                Rod(sun,P(0,.461,.224),P(0,.33,.239),.013,.01);
            }else{
                for(int i=0;i<4;i++){
                    double a=.14+.083*i;
                    Egg(i%2==0?shell:"#362D90",0,a,-.013,.35-i*.021,.149,.206);
                    Loop("#877BE8",P(0,a,-.025),YAxis,.226+.032*(3-i),.023,26);
                }
                foreach(int s in both)for(int j=0;j<4;j++){
                    var a=P(s*.17,.407-.057*j,0);
                    Vane(j%2==0?"#7153E1":shell,"#211863",a,P(s*(.461-.015*j),.531-.125*j,-.037),.106,.02,.046);
                }
                Hinge(torso.g,P(0,.426,.11),X1,4,19,32);
                var mask=Here();
                Egg("#8CDAF5",0,.469,.155,.167,.154,.082);
                Loop(navy,P(0,.469,.201),Z1,.154,.022,30);
                foreach(int s in both){
                    Curve(navy,.013,.008,P(0,.422,.249),P(.055*s,.473,.244),P(.091*s,.525,.228));
                    Rod(navy,P(.027*s,.464,.249),P(.115*s,.422,.226),.019,.008);
                    Egg("#EDFAFF",.076*s,.449,.248,.021,.011,.01);
                }
                Rod(navy,P(0,.565,.231),P(0,.379,.251),.014,.011);
                Egg(ink,0,.303,.21,.076,.056,.055);
                Jaw(mask.g,P(0,.291,.176),38);
                Egg("#3182AD",0,.273,.227,.084,.049,.075);
                Sit(mask);headSeat=mask;headAt=P(0,.307,.214);snout=.078;
                for(int j=0;j<3;j++)Jewel(P(0,.209-j*.053,.2),.034,navy,sky);
            }
            if(thunder||wind)foreach(int s in both){
                var shoulder=P(.346*s,.402,.015);var elbow=P(.474*s,.17,.112);
                var fist=P((wind?.245:.465)*s,.048,.314);
                Hinge(torso.g,shoulder,new Vector3D(1,.17*s,.29*s),s*4,-47-s*13,57);
                Egg(shell,shoulder.X,shoulder.Y,0,.126,.112,.123);
                Rod(shell,shoulder,elbow,wind?.104:.064,wind?.095:.055,10);
                Hinge(part,elbow,X1,3,-23,18);
                Rod(shell,elbow,fist,.127,.072,12);
                Rod(rim,elbow,elbow+(fist-elbow)*.19,.13,.122,12);
                Egg(shell,fist.X,fist.Y,fist.Z,.079,.062,.088);
                for(int j=-1;j<3;j++){
                    var a=fist+new Vector3D(.037*j,0,.022);
                    Curve(rim,.027,.004,a,a+new Vector3D(-.064*s,-.058,.084),a+new Vector3D(-.109*s,-.123,.133));
                }
            }
            Body();
        }
        void Maze(){
            string[] blocks={"#B89E72","#917955","#D6BF8C","#A88654"};
            for(int z=0;z<5;z++){
                Joint(P(0,0,(z-2)*.204),X1,0,4*(z-2),-51+z*24);
                for(int x=0;x<7;x++){
                    if((new[]{109,69,85,81,119}[z]&(1<<x))==0)continue;
                    double a=(x-3)*.204,b=(z-2)*.204;
                    for(int y=0;y<5;y++)Block(blocks[(x+z*2+y*3)%4],a,y*.115+.057,b,.101,.056,.101);
                    Block("#E1C28B",a,.598,b,.106,.024,.106);
                    if(z==4&&x%2==0)Block("#AD9166",a,.665,b,.072,.054,.072);
                }
            }
            Body();
        }
        void Royal(int id){
            bool jin=id==180,hawk=id==315;
            string shell=jin?"#184C4D":hawk?"#CE9847":"#4A327D",edge=jin?"#68D7AC":sun,
                cloth=jin?"#172435":hawk?"#233A64":"#2E2253";
            double hip=hawk?.44:.427;
            foreach(int s in both){
                Joint(P(.079*s,hip,0),X1,1.3*s,-14*s,s*28);
                var k=P(.128*s,.227,.053*s);var p=P(.156*s,.044,.035*s);
                Rod(cloth,P(.067*s,hip,0),k,.092,.064);
                Hinge(part,k,X1,1,16,24);Rod(shell,k,p,.077,.054,10);
                Egg(cloth,p.X,.041,p.Z+.039,.072,.041,.108);
                Rod(edge,k,k+(p-k)*.14,.083,.086,9);
                if(!jin)Fin(gold,brass,k+new Vector3D(0,.068,.054),p+new Vector3D(0,0,.068),.035,.023);
                Body();
            }
            Joint(P(0,hip,0),new Vector3D(1,.66,0),2,jin?15:24,-48);
            var torso=Here();
            Rod(cloth,P(0,.351,0),P(0,.713,0),.108,.182,12);
            Rod(shell,P(0,.483,0),P(0,.741,0),.108,.218,10);
            Rod(jin?gold:hawk?wine:brass,P(0,.386,0),P(0,.46,0),.156,.128,12);
            if(jin){
                Block(gold,0,.631,.152,.05,.22,.031);
                for(int i=0;i<14;i++)Rod("#96602B",P(-.046,.438+.029*i,.185),P(.046,.438+.029*i,.185),.004,.004);
                Rod("#142F2D",P(0,.718,0),P(0,.875,0),.211,.144,16);
                Loop(sun,P(0,.871,0),YAxis,.151,.012,24);
                foreach(int s in both){
                    Plate("#79BDA1","#13292E",P(0,.649,.201),P(.393*s,.799,-.014),new Vector3D(0,.081,0),new Vector3D(0,0,.081));
                    Curve("#BFEBD3",.014,.005,P(.014*s,.571,.213),P(.289*s,.659,.134),P(.411*s,.826,-.044));
                    for(int j=0;j<2;j++)Block(ink,(.089+.034*j)*s,.782,.145,.013,.046,.017);
                    Curve(gold,.016,.013,P(.102*s,.82,.133),P(.104*s,.749,.193),P(.025*s,.734,.21));
                }
            }else{
                foreach(int s in both){
                    Plate(shell,brass,P(.005*s,.544,.178),P(.22*s,.729,.059),new Vector3D(.079,.042,0),new Vector3D(0,0,.061));
                    Fin(edge,brass,P(.011*s,.56,.201),P(.215*s,.699,.135),.021,.021);
                    for(int j=0;j<3;j++)Fin(gold,brass,P(0,.579-.04*j,.162),P(.146*s,.62-.044*j,.106),.023,.022);
                    Hinge(torso.g,P(.107*s,.721,-.121),X1,5,21,-24);
                    Sheet(hawk?"#F4CD7D":"#9A2944",hawk?brass:wine,10,14,(u,v)=>P(s*(u*(.155+.24*v)),.724-.643*v+.041*Math.Cos(9*u)*v,-.111-.164*v+.038*Math.Sin(u*13)));
                    Sit(torso);
                }
                if(hawk)Sheet("#243E63",navy,8,7,(u,v)=>P((u-.5)*(.24+.08*v),.407-.287*v,.135+.063*v+.017*Math.Sin(19*u)));
                else Jewel(P(0,.443,.16),.061,gold,"#8E3BA2");
            }
            Hinge(torso.g,P(0,.729,0),new Vector3D(1,.4,0),3,-13,28);
            if(jin){
                const string flesh="#BD657F",rim="#6D3441";
                Egg(flesh,0,.987,.024,.139,.161,.132);
                for(int j=0;j<3;j++)Loop(rim,P(0,.998+.041*j,.018),YAxis,.137-.012*j,.006,24);
                Curve("#293F39",.021,.019,P(0,.986,.146),P(0,1.108,.117),P(0,1.156,.017),P(0,1.087,-.092));
                foreach(int s in both){
                    Jewel(P(.061*s,.979,.148),.051,ink,"#621735");
                    Loop(edge,P(.061*s,.979,.157),Z1,.049,.008,18);
                    for(int j=0;j<4;j++)Egg("#A74D54",.126*s,1.014+.033*j,.056,.014,.013,.018);
                    Curve(edge,.012,.008,P(.117*s,1.037,.091),P(.137*s,.967,.052),P(.072*s,.903,.134));
                }
                Jewel(P(0,1.047,.139),.027,ink,glow);
                Egg(ink,0,.909,.126,.066,.059,.046);
                Loop(edge,P(0,.905,.158),Z1,.056,.012,20);
                for(int j=-2;j<=2;j++)Rod("#92B292",P(-.039,.904+.014*j,.176),P(.039,.904+.014*j,.176),.004,.004);
            }else if(hawk){
                Rod(brass,P(0,.695,0),P(0,.912,.02),.066,.084,8);
                Egg(shell,0,.888,.034,.098,.097,.122);
                Fin(sun,brass,P(0,.923,.083),P(0,.815,.251),.059,.061);
                Fin(shell,brass,P(0,.916,.02),P(0,1.045,-.216),.079,.057);
                foreach(int s in both){
                    Rod(ink,P(.094*s,.907,.052),P(.034*s,.884,.164),.019,.008);
                    Rod(sky,P(.096*s,.901,.058),P(.047*s,.885,.16),.008,.003);
                    Fin(gold,brass,P(.071*s,.901,.014),P(.104*s,.708,-.081),.054,.034);
                }
            }else{
                Egg(shell,0,.81,.02,.113,.132,.11);
                Egg(ink,0,.809,.073,.105,.061,.072);
                foreach(int s in both){
                    Rod(red,P(.008*s,.818,.153),P(.082*s,.843,.121),.008,.004);
                    Curve(gold,.027,.02,P(.101*s,.916,.025),P(.091*s,.779,.107),P(.022*s,.727,.129));
                    Fin(shell,brass,P(.07*s,.842,0),P(.187*s,1.046,-.091),.05,.05);
                }
                Loop(gold,P(0,.862,.018),YAxis,.114,.016,24);
                Vane("#DD2E51",wine,P(0,.903,.033),P(0,1.013,-.27),.066,.105,.03);
                Rod(gold,P(0,.869,.124),P(0,.751,.146),.014,.012);
            }
            foreach(int s in both){
                var sh=P(.189*s,.687,0);var e=P(s*.268,.494,.021);
                var palm=P(.237*s,.362,.206);
                Hinge(torso.g,sh,new Vector3D(1,.24*s,0),s*3,jin?-67:hawk?-37:s<0?-81:-37,58);
                Egg(shell,sh.X,.69,0,.112,.104,.119);
                Rod(cloth,sh,e,.071,.061);
                if(!jin){
                    Rod(shell,sh,P(.299*s,.781,-.012),.121,.099,9);
                    Rod(gold,P(.277*s,.763,-.009),P(.304*s,.788,-.01),.11,.109,9);
                    Fin(shell,brass,sh,P(.416*s,.851,-.04),.084,.097);
                }else for(int j=0;j<6;j++)Rod(edge,sh+(e-sh)*(.16*j),sh+(e-sh)*(.16*j+.039),.079,.079);
                Hinge(part,e,X1,2,-23,14);
                Rod(shell,e,palm,.085,.062,9);Rod(edge,e,e+(palm-e)*.20,.088,.09,9);
                Hand(s,palm.X,palm.Y,palm.Z,jin?"#96A699":shell,1.08,jin);
                if(jin)for(int j=0;j<3;j++)Fin("#99CFB1",ink,e+(palm-e)*(.22*j),e+new Vector3D(.154*s,.078-.061*j,.042),.028,.024);
                if(!jin&&!hawk&&s<0){
                    Rod(ink,palm-YAxis*.153,palm+YAxis*.166,.024,.024);
                    Rod(gold,palm+new Vector3D(-.14,.121,0),palm+new Vector3D(.14,.121,0),.025,.029);
                    Plate(steel,alloy,palm+YAxis*.137,palm+new Vector3D(-.22,.874,.069),new Vector3D(.084,.019,0),new Vector3D(0,0,.027));
                    Jewel(palm+new Vector3D(0,.121,.016),.056,gold,"#58EBFF");
                }
            }
        }
        void Enchantress(int id){
            bool elf=id==2,sisters=id==55,harpy=id==334||sisters,pair=id==332,sea=id==335,witch=id==359;
            int n=sisters?3:pair?2:1;
            for(int i=0;i<n;i++){
                double dx=sisters?(i-1)*.52:pair?(i==0?-.221:.221):0;
                var baseG=LocalBody(dx,sisters&&i==1?.186:0,sisters&&i==1?-.22:0,1,-dx*47);
                string hair=elf?"#DAA037":sea?"#69CA43":harpy?id==334?"#982D73":new[]{"#F1CA39","#D12C67","#7353BE"}[i]:pair&&i==1?"#A45730":"#FFD750";
                string face=elf?"#5BC9EC":sea?"#BB6777":harpy?"#F2C2AE":"#FFD0A8";
                string dress=elf?"#E2F8FF":witch?"#2965AE":sea?"#20BCB5":pair&&i==0?"#3489DC":harpy?"#652070":"#924CB2";
                string border=witch?"#FF75B5":elf?"#8CC9EB":gold;
                Hinge(baseG,P(0,.411,0),new Vector3D(1,.7,0),3,18+i*5,53);
                var core=Here();
                Tube(dress,1,0,.365,0,.129,.089,0,.53,0,.084,.067,0,.678,0,.146,.094,0,.713,0,.119,.076);
                Rod(face,P(0,.664,0),P(0,.797,0),.049,.051);
                if(elf||pair||witch){
                    Hinge(baseG,P(0,.423,0),X1,2,-11,28);
                    for(int j=0;j<12;j++){
                        double a=j*Math.PI/6,hem=witch?.303:.026;
                        Sheet(j%2==0?dress:Dim(dress,.85),border,7,5,(u,v)=>{
                            double skirt=.102+(.15+.016*Math.Sin(u*3.1416))*v,t=a+.524*u;
                            return P(Math.Cos(t)*skirt,.47-v*(.47-hem)+v*.031*Math.Cos(t*6),skirt*Math.Sin(t));
                        });
                    }
                    Loop(border,P(0,.461,0),YAxis,.11,.016,24);Sit(core);
                }
                if(sea){
                    Hinge(baseG,P(0,.393,0),X1,7,-24,36);
                    Tube(dress,1,0,.445,0,.128,.116,-.094,.25,.034,.149,.124,-.054,.129,.194,.134,.116,.173,.086,.211,.073,.059,.382,.206,.137,.037,.036);
                    foreach(int h in both)Vane("#80E7DB",dress,P(.36,.18,.129),P(.55+.07*h,.388+.109*h,.083),.084,-.05,.021);
                    Sit(core);
                    Hinge(baseG,P(0,.102,-.173),X1,5,21,-45);
                    for(int j=-6;j<=6;j++){
                        var end=P(.658*Math.Sin(j*.238),.543+.514*Math.Cos(j*.238),-.194);
                        Vane(j%2==0?"#DBC8EA":"#B993B9","#723E69",P(0,.07,-.13),end,.133,.052,-.188);
                        if(Math.Abs(j)==1)Jewel(end+new Vector3D(0,-.033,.048),.083,steel,sky);
                    }
                }
                if(harpy||witch)foreach(int s in both){
                    var hip=P(.063*s,.396,0);var knee=P(.122*s,.219,.081+.079*s);
                    Hinge(baseG,hip,X1,5*s,s*31,-43);Rod(dress,hip,knee,.067,.041);
                    Hinge(part,knee,X1,3,-23,27);
                    var ankle=P(.153*s,.046,.048*s);
                    Rod(harpy?gold:dress,knee,ankle,.048,.03);
                    if(harpy)for(int j=-1;j<2;j++)Curve(gold,.022,.003,ankle,ankle+new Vector3D(.041*j,-.006,.086),ankle+new Vector3D(.054*j,-.057,.122));
                    else Egg(dress,ankle.X,.041,ankle.Z+.04,.047,.044,.094);
                }
                foreach(int s in both){
                    Sit(core);
                    var sh=P(.117*s,.673,0);
                    var elbow=P((elf?.154:.22)*s,.503,.048);
                    var palm=P((elf?.027:.126)*s,elf?.646:.424,.199);
                    if(elf){
                        Fin(dress,border,P(.094*s,.609,.026),P(.213*s,.816,-.042),.075,.046);
                        Curve(gold,.008,.006,P(.109*s,.706,.05),P(.061*s,.627,.114),P(0,.592,.097));
                    }
                    Hinge(core.g,sh,harpy?Z1:X1,harpy?9*s:3,harpy?36*s:elf?-26:-59,51*s);
                    if(harpy){
                        var wrist=P(.381*s,.724,.008);
                        Curve("#4B982E",.053,.035,sh,P(.233*s,.714,-.036),wrist);
                        Hinge(part,wrist,new Vector3D(.24,1,.4),s*11,s*44,-38);
                        for(int j=0;j<9;j++){
                            double q=j*.125;
                            var top=P((.174+.25*q)*s,.72+.078*q,-.041);
                            var end=P((.25+.421*q)*s,.233+.524*q,-.197);
                            Vane(j%2==0?"#74CD38":"#42913D","#1C5431",top,end,.052,.11,.057);
                            Vane("#9EE453","#27793E",top,top+(end-top)*.57+new Vector3D(0,0,.031),.055,.052,.028);
                        }
                        Egg(gold,wrist.X,wrist.Y,.026,.067,.073,.063);
                        for(int j=-1;j<=1;j++)Curve(bone,.018,.002,wrist,wrist+new Vector3D(.027*j,.038,.086),wrist+new Vector3D(.041*j,-.023,.139));
                    }else{
                        Rod(elf||sea?face:dress,sh,elbow,.042,.034);
                        Hinge(part,elbow,X1,2,elf?21:-26,27);
                        Rod(elf||sea?face:dress,elbow,palm,.039,.026);
                        Hand(s,palm.X,palm.Y,palm.Z,face,.74,elf);
                        if(witch&&s<0){
                            Rod(border,palm-YAxis*.23,palm+YAxis*.36,.021,.022);
                            Jewel(palm+YAxis*.362,.073,gold,"#70E8EA");
                        }
                        if(sea&&s>0){
                            Curve(gold,.017,.016,P(.043,.665,.265),P(.16,.612,.247),P(.216,.444,.224),P(.106,.312,.27),P(.028,.227,.303));
                            Rod(bone,P(.043,.665,.265),P(.028,.227,.303),.004,.004);
                        }
                    }
                }
                Hinge(core.g,P(0,.732,0),new Vector3D(1,.39,0),3,-17,27);
                double r=elf?.103:sisters?.119:.158;
                double y=.835;Egg(hair,0,y+.016,-.025,r*1.21,r*1.23,r*1.13);
                Egg(face,0,y,.031,r,r*1.12,r*.925);
                foreach(int s in both){
                    Fin(face,hair,P(.071*s,y,.033),P((elf?.193:.232)*s,y+.087,-.039),.038,.033);
                    for(int j=0;j<5;j++){
                        double w=r*(.82+j*.085);
                        Curve(j%2==0?hair:Dim(hair,.80),r*.29,r*.061,P(.41*s*r,y+r,-.01),P(w*s,y+.018,-.015),
                            P((w+(elf?.02:.097))*s,.661,-.119),P((w+(elf?.018:.177))*s,elf?.414:.525+.053*j,-.181));
                    }
                    if(elf){
                        Curve(steel,.033,.019,P(0,.876,.141),P(.081*s,.961,.067),P(.151*s,.962,-.051));
                        Curve(ink,.006,.003,P(.012*s,.838,.127),P(.045*s,.832,.126),P(.073*s,.851,.101));
                    }else{
                        Fin(hair,Dim(hair,.79),P(.099*s,.981,.037),P(.017*s,.88,r+.034),.053,.041);
                        Egg(gold,.121*s,.794,.072,.016,.026,.016);
                    }
                }
                if(elf){
                    Fin(steel,border,P(0,.876,.113),P(0,1.103,.008),.118,.071);
                    Jewel(P(0,.892,.157),.024,gold,sky);
                }else Eyes(y,r*.938,.048,.044,sea?"#247FC0":jade,harpy);
                Curve("#763046",.004,.003,P(-.026,.793,r*.985),P(.003,.781,r*1.032),P(.028,.793,r*.979));
                if(witch){
                    Rod(dress,P(0,.959,0),P(-.12,1.222,-.11),.21,0,14);
                    Loop(border,P(0,.965,0),YAxis,.193,.022,24);
                    Fin(dress,border,P(0,.956,.091),P(-.308,1.048,.014),.049,.036);
                    Jewel(P(0,.967,.204),.045,border,"#A21A69");
                }
            }
        }
        void Fortune(bool skull){
            string die=skull?"#C82231":"#233F9A",cloak=skull?"#2A2445":"#F9DBB3";
            var pivot=P(.131,.349,.083);
            Joint(pivot,new Vector3D(.35,1,.34),8,284,82);
            Block(die,pivot.X,pivot.Y,pivot.Z,.301,.301,.301);
            for(int face=0;face<6;face++){
                int count=new[]{1,6,3,4,5,2}[face];
                for(int j=0;j<count;j++){
                    int k=j/2;double sign=j%2==0?1:-1;
                    double a=.166*sign,b=(count==6?.157*(k-1):.16*(k==0?sign:-sign));
                    if(count%2==1&&j==count-1)a=b=0;
                    var n=face<2?Z1:face<4?new Vector3D(1,0,0):YAxis;
                    var p=pivot+n*(face%2==0?.302:-.302)+(face<2?new Vector3D(a,b,0):face<4?new Vector3D(0,b,a):new Vector3D(a,0,b));
                    Egg("#1D132D",p.X,p.Y,p.Z,n.X==0?.057:.009,n.Y==0?.057:.009,n.Z==0?.057:.009);
                }
            }
            Joint(P(-.27,.463,0),Z1,6,-37,32);var imp=Here();
            Egg(cloak,-.257,.489,0,.108,.142,.096);
            Egg(skull?ink:skin,-.273,.721,.045,.146,.146,.144);
            if(!skull){
                Egg("#FFE4C9",-.273,.782,.034,.178,.124,.167);
                Loop(bone,P(-.273,.761,.035),YAxis,.178,.018,24);
            }
            foreach(int s in both){
                Sit(imp);
                var p=P(-.273+.054*s,.72,.177);
                Egg(skull?bone:ink,p.X,p.Y,p.Z,.017,.024,.011);
                if(skull){
                    Fin(ink,navy,P(-.273+.094*s,.819,0),P(-.273+.234*s,1.067,-.02),.066,.042);
                    for(int j=0;j<3;j++)Rod(teeth,P(p.X+j*.014*s,.681,.151),P(p.X+j*.014*s,.649,.164),.01,.003);
                }
                Hinge(imp.g,P(-.251,.542,-.01),Z1,14*s,s*25,53);
                for(int j=0;j<5;j++)Vane(skull?navy:bone,skull?ink:steel,P(-.26,.55,-.036),P(-.27+s*(.412-.038*j),.833-.082*j,-.141),.061,.042,.026);
                Hinge(imp.g,P(-.282,.45,0),X1,6*s,-44*s,21);
                Egg(skull?navy:"#F4B534",-.271+.09*s,.292,.034*s,.068,.146,.066);
                Hinge(imp.g,P(-.27,.499,.035),X1,4,-33,31);
                Curve(cloak,.041,.039,P(-.27,.527,0),P(-.402,.481,.173),P(-.209,.361,.316));
                Egg(skull?ink:red,-.186,.398+.061*s,.351,.062,.054,.064);
            }
        }
        void ToonCast(int id){
            bool croc=id==134,egg=id==305,gang=id==333,skull=id==336;
            string hide=croc?"#419747":egg?"#C35D35":gang?"#63B837":"#222056";
            int n=gang?3:1;
            for(int a=0;a<n;a++){
                double dx=gang?(a-1)*.434:0;
                var parent=LocalBody(dx,0,a==1?.09:0,dx==0?1:.689,-dx*51);
                Hinge(parent,P(0,.229,0),new Vector3D(1,.4,0),4,23,47);
                var core=Here();
                Egg(hide,0,.357,0,.246,.235,.201);
                Egg(gang?"#D29D60":skull?"#364788":"#FFE39B",0,.336,.097,.192,.189,.132);
                if(egg){
                    Egg(alloy,0,.31,0,.282,.289,.268);
                    for(int k=0;k<11;k++){
                        double t=k*.571;
                        var v=new Vector3D(Math.Sin(t),0,Math.Cos(t));
                        Fin("#5243AD",navy,P(0,.177,0)+v*.258,P(0,.339,0)+v*.34,.092,.063);
                    }
                    Jewel(P(0,.413,.264),.044,navy,sky);
                }
                if(gang){
                    Rod("#844CAE",P(0,.182,0),P(0,.251,0),.24,.249,12);
                    Jewel(P(0,.231,.254),.054,brass,gold);
                }
                foreach(int s in both){
                    Sit(core);
                    if(skull||egg){
                        var shoulder=P(.117*s,.5,-.076);
                        Hinge(core.g,shoulder,YAxis,14*s,s*39,37);
                        var top=P(.53*s,.943,-.146);
                        for(int j=0;j<5;j++){
                            var v=P((.638-.092*j)*s,.503-.054*j,-.164);
                            Fin(egg?wine:navy,ink,top,v,.116,.029);
                            Curve(hide,.024,.009,shoulder,top,v);
                        }
                    }
                    Hinge(parent,P(.1*s,.258,0),X1,6*s,-28*s,36);
                    Egg(hide,.185*s,.152,.036,.094,.127,.097);
                    Egg(hide,.247*s,.078,.099,.149,.081,.13);
                    for(int j=-1;j<2;j++)Rod(bone,P(.24*s+.047*j,.077,.193),P(.263*s+.062*j,.042,.308),.032,0);
                    Hinge(core.g,P(.175*s,.482,0),new Vector3D(1,.38*s,0),5*s,s<0?-61:-19,56);
                    Curve(hide,.076,.064,P(.158*s,.508,0),P(.311*s,.369,.073),P(.329*s,.476,.241));
                    Egg(hide,.33*s,.482,.246,.092,.074,.081);
                    for(int j=-1;j<=1;j++)Curve(skull?steel:hide,.026,.004,P(.329*s+.035*j,.489,.277),P(.332*s+.046*j,.452,.373),P(.329*s+.059*j,.387,.343));
                    if(gang&&s<0){
                        var head=P(-.483,.849,.29);
                        Rod("#815036",P(-.298,.37,.229),head,.036,.051);
                        Egg(alloy,head.X,head.Y,head.Z,.126,.166,.134);
                        for(int j=0;j<7;j++)Egg(ink,head.X+.126*Math.Sin(j*2.39),head.Y+.037*(j-3),head.Z+.107*Math.Cos(j*2.39),.035,.035,.035);
                    }
                }
                Hinge(core.g,P(0,.508,0),X1,4,-16,48);
                var skullSeat=Here();
                double y=.701;headAt=P(0,.616,.15);headSeat=skullSeat;snout=croc?.305:.235;
                Egg(skull?bone:hide,0,y,0,.197,.191,.197);
                if(gang){
                    Egg("#B88440",0,.814,-.047,.236,.127,.215);
                    Loop(ink,P(0,.791,0),YAxis,.212,.018,20);
                }
                Eyes(y+.061,.171,.089,.073,skull?red:sky,true);
                foreach(int s in both){
                    if(skull)Curve(bone,.059,.009,P(.116*s,.836,0),P(.296*s,1.03,-.078),P(.428*s,.78,.073),P(.282*s,.669,.121));
                    else if(gang)Fin(hide,ink,P(.151*s,.661,0),P(.311*s,.789,.021),.071,.041);
                    else Rod(hide,P(.116*s,.796,0),P(.154*s,.944,-.026),.059,.024);
                }
                if(egg){
                    Egg("#395099",0,.861,-.033,.207,.116,.173);
                    foreach(int h in both)Fin(steel,navy,P(.13*h,.874,0),P(.411*h,1.05,-.068),.063,.041);
                }
                double z=croc?.374:egg?.334:.196;
                Egg(skull?bone:hide,0,.643,z*.63,.185,.084,z*.58);
                Egg(ink,0,.567,z*.56,.156,.06,z*.54);
                foreach(int h in both){
                    Egg(ink,.063*h,.689,z*1.14,.023,.019,.018);
                    for(int j=0;j<5;j++)Rod(teeth,P(.143*h,.603,.083+j*z*.169),P(.134*h,.539,.095+j*z*.169),.016,0);
                }
                Jaw(skullSeat.g,P(0,.543,.024),34);
                Egg(skull?bone:hide,0,.524,z*.568,.172,.051,z*.54);
                Egg("#EA6E79",0,.554,z*.71,.113,.029,z*.356);
                for(int j=-3;j<=3;j++)Rod(bone,P(.038*j,.544,z*1.038-.006*j*j),P(.038*j,.595,z*1.045-.006*j*j),.014,0);
            }
        }
        void MoonWolf(){
            const string fur="#A7BDD3",ruff="#E6F3F4",dark="#536682";
            Joint(P(0,.325,0),new Vector3D(1,.26,0),2,18,-41);
            var torso=Here();
            Tube(fur,1,0,.345,-.371,.085,.134,0,.342,-.284,.132,.155,0,.307,-.043,.11,.102,0,.382,.161,.148,.194,0,.427,.25,.123,.142);
            foreach(int s in both)for(int j=0;j<2;j++){
                double z=j==0?.152:-.244;
                var hip=P(.079*s,.351,z);
                Hinge(torso.g,hip,X1,s*2,j==0?-38:33,52);
                var knee=P(.109*s,.181,z+(j==0?.023:.096));
                Rod(fur,hip,knee,.078,.042);
                Hinge(part,knee,X1,1,j==0?21:-24,41);
                var heel=P(.11*s,.108,z+(j==0?.006:-.026));
                Curve(ruff,.045,.028,knee,heel,P(.12*s,.039,z+.036));
                for(int l=-1;l<=1;l++)Egg(ruff,.119*s+l*.026,.035,z+.074,.021,.029,.054);
            }
            Hinge(torso.g,P(0,.35,-.29),YAxis,18,44,55);
            Tube(fur,1,0,.35,-.291,.048,.057,.091,.409,-.467,.066,.081,.217,.551,-.533,.09,.093,.308,.646,-.463,.027,.039);
            Fin(ruff,dark,P(.226,.557,-.532),P(.366,.756,-.41),.067,.049);
            Hinge(torso.g,P(0,.398,.147),X1,5,21,52);
            Rod(fur,P(0,.399,.155),P(0,.601,.23),.148,.111);
            for(int j=0;j<14;j++){
                double a=j*.4488;
                var p=P(.119*Math.Sin(a),.521,.218+.101*Math.Cos(a));
                Vane(j%2==0?ruff:fur,dark,p,p+new Vector3D(.081*Math.Sin(a),-.25,.105*Math.Cos(a)),.067,.04,.034);
            }
            Hinge(part,P(0,.61,.201),X1,3,-22,27);
            headAt=P(0,.596,.276);headSeat=Here();snout=.181;
            Egg(fur,0,.636,.237,.125,.133,.123);
            foreach(int s in both){
                Fin(fur,dark,P(.067*s,.681,.191),P(.125*s,.861,.163),.057,.05);
                Fin("#E7B8BC",dark,P(.067*s,.718,.235),P(.118*s,.829,.194),.028,.018);
                Rod(ink,P(.018*s,.664,.356),P(.102*s,.699,.303),.021,.009);
                Egg("#FFE472",.056*s,.67,.339,.016,.009,.009);
                for(int j=0;j<3;j++)Fin(ruff,fur,P(.078*s,.657-.033*j,.257),P(.192*s,.627-j*.061,.117),.038,.052);
            }
            Rod(fur,P(0,.632,.299),P(0,.626,.459),.075,.046,10);
            Egg(ink,0,.64,.466,.048,.032,.031);
            Jaw(part,P(0,.586,.263),29);
            Rod(ruff,P(0,.577,.27),P(0,.559,.449),.067,.029);
            foreach(int s in both)Rod(bone,P(.035*s,.568,.41),P(.037*s,.599,.418),.009,0);
            Drive(P(0,.205,0),-11,13,16);
        }
        void PetDrake(){
            const string hide="#AD2E33",belly="#D58160",shade="#4E1926";
            c=hide;
            Joint(P(0,.327,0),new Vector3D(1,.41,0),3,13,38);
            var body=Here();
            Egg(hide,0,.335,0,.19,.246,.243);
            for(int j=0;j<6;j++)Fin(belly,wine,P(0,.279+j*.047,.224),P(0,.173+.051*j,.183),.137,.034);
            foreach(int s in both){
                Leg(body.g,s,.089,s,.115,.281,-.052,.246,.206,.11,.239,.088,-.054,.227,.034,.073);
                Span(body.g,s,P(.11*s,.472,-.111),1.28,-7,4,hide,shade,steel,false);
                Hinge(body.g,P(.117*s,.5,.093),X1,4,-47,28);
                Curve(hide,.06,.034,P(.107*s,.523,.122),P(.294*s,.352,.141),P(.311*s,.286,.325));
                for(int j=-1;j<2;j++)Rod(bone,P(.31*s+.027*j,.292,.317),P(.33*s+.041*j,.185,.411),.017,0);
            }
            Hinge(body.g,P(0,.331,-.139),YAxis,12,35,46);
            Tube(hide,1,0,.336,-.124,.142,.139,.11,.152,-.422,.103,.08,.314,.103,-.461,.064,.067,.516,.192,-.285,.031,.038,.545,.33,-.154,.003,.004);
            var crown=Neck(body.g,new[]{0,.438,.01,.126,.112,0,.596,.045,.091,.088,0,.747,.032,.071,.074,0,.839,.113,.079,.084},1.26,hide,belly,bone,shade,"",sky,0,-8,.29);
            Sit(crown);
            foreach(int s in both){
                Curve(bone,.04,.001,P(.065*s,.934,.103),P(.207*s,.972,-.058),P(.238*s,1.094,-.183));
                Fin(hide,wine,P(.079*s,.838,.086),P(.242*s,.738,-.054),.06,.049);
            }
            Sit(body);
            Rod(ink,P(0,.548,.046),P(0,.652,.045),.121,.119,14);
            foreach(int k in both)Loop(gold,P(0,.604+.045*k,.046),YAxis,.12,.012,24);
            Jewel(P(0,.592,.174),.048,gold,sky);
            for(int i=0;i<8;i++)Loop(i%2==0?steel:alloy,P(.021*i,.572-.045*i,.19+.024*i),i%2==0?Z1:new Vector3D(.91,0,.3),.032,.008,10);
            Drive(P(0,.236,0),-9,11,-14);
        }
    }
}
