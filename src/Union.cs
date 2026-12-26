using System;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        const string cobalt="#3458B8", navy="#162767", red="#D12F3C", wine="#681A36", alloy="#8498C0", yellow="#FFCD33", jade="#166679";
        // Paired rails and moving gun sleeves are shared by the separate vehicles and their fusions.
        void Barrel(Point3D pivot, double length,double radius,string shell){
            Joint(pivot,new Vector3D(1,0,0),2.1,10,36);
            var axis=new Vector3D(0,.27,1)*length;
            Rod(ink,pivot,pivot+axis,radius*1.27,radius*.81,12);
            Rod(shell,pivot,pivot+axis*.41,radius*1.48,radius*1.28,12);
            Rod(alloy,pivot+axis*.41,pivot+axis*.92,radius,radius*.93,12);
            Rod(steel,pivot+axis*.89,pivot+axis*1.03,radius*1.24,radius*1.2,12);
            Rod(ink,pivot+axis*1.03,pivot+axis*1.04,radius*.92,radius*.92,12);
            Rod(glow,pivot+axis*1.04,pivot+axis*1.05,radius*.56,radius*.56,12);Body();
        }
        void UnionMachine(int id){
            bool fusion=id==229||id==230;
            if(id==206||fusion){
                Egg(yellow,0,.2,0,.25,.147,.21);
                Egg(ink,0,.21,.198,.096,.073,.043);
                Egg(glow,0,.216,.224,.056,.04,.027);
                foreach(int s in both){
                    double x=s*.299;
                    Block(ink,x,.095,-.014,.125,.09,.311);
                    for(int i=-2;i<=2;i++){
                        var hub=P(x+.125*s,.091,.119*i);
                        Rod(alloy,hub,hub+new Vector3D(.02*s,0,0),.056,.055,12);
                        Rod(ink,hub,hub+new Vector3D(.024*s,0,0),.034,.03,10);
                    }
                    Egg(yellow,x,.199,-.011,.168,.172,.371);
                    Egg("#18B5BC",x,.268,-.048,.148,.115,.283);
                    Plate(sun,gold,P(x,.318,.074),P(x,.066,.552),new Vector3D(.145,0,0),new Vector3D(0,.087,.015));
                    Rod(steel,P(x,.215,.315),P(x,.212,.35),.034,.022);
                    Barrel(P(.116*s,.302,.061),fusion?.32:.464,.038,brass);
                }
            }
            if(id==205||fusion){
                double y=fusion?.523:.37;
                Egg(red,0,y,-.101,.209,.154,.32);
                var neck=P(0,y,-.023);
                Joint(neck,new Vector3D(1,0,0),4,13,39);
                var top=part;
                Plate("#FF5960",wine,P(0,y+.021,-.177),P(0,y-.025,.572),new Vector3D(.17,0,0),new Vector3D(0,.146,0));
                foreach(int s in both){
                    Fin(red,wine,P(.04*s,y+.04,.063),P(.203*s,y+.197,-.143),.047,.063);
                    Rod(ink,P(s*.15,y+.06,.164),P(s*.067,y+.022,.387),.037,.016);
                    Rod(glow,P(s*.167,y+.065,.177),P(s*.079,y+.024,.365),.025,.004);
                    for(int i=0;i<7;i++){
                        double x=(.133-.014*i)*s,z=.18+.052*i;
                        Rod(bone,P(x,y,z),P(x,y-.05,z+.013),.014,0,6);
                    }
                }
                if(id==205){headSeat=Here();headAt=P(0,y-.06,.064);snout=.476;}
                Jaw(top,P(0,y,.07),29);
                Plate(red,wine,P(0,y,-.055),P(0,y-.17,.509),new Vector3D(.124,0,0),new Vector3D(0,-.061,0));
                for(int s=-1;s<=1;s+=2)for(int i=0;i<5;i++)
                    Rod(bone,P(s*(.087-i*.013),y-.089-i*.014,.22+.051*i),P(s*(.087-i*.013),y-.04-i*.014,.22+.051*i),.013,0,6);
                Body();
                foreach(int s in both){
                    var shoulder=P(.139*s,y,-.169);
                    Joint(shoulder,new Vector3D(0,1,.6),s*10,s*26,-58*s);
                    var elbow=P(.44*s,y+.306,-.364);
                    Curve(red,.059,.02,shoulder,elbow,P(.733*s,y+.174,-.403));
                    var last=shoulder;
                    for(int j=0;j<4;j++){
                        var tip=P((.325+j*.133)*s,y-.245+j*.103,-.42+.049*j);
                        var mid=tip+(last-tip)*.5+new Vector3D(0,.077,.02);
                        Facet(red,elbow,last,mid);Facet(wine,elbow,mid,tip);
                        Rod(red,elbow,tip,.023,.005);last=tip;
                    }
                    Body();
                    if(!fusion){
                        Joint(P(.122*s,y,0),new Vector3D(1,0,0),s*4,-51,28);
                        Curve(red,.063,.043,P(.122*s,y,0),P(.221*s,.222,-.11),P(.247*s,.109,.106));
                        for(int k=-1;k<=1;k++)Rod(steel,P(.242*s+.031*k,.112,.116),P(.246*s+.051*k,.025,.217),.019,0);
                        Body();
                    }
                }
                Curve(wine,.066,.004,P(0,y,-.246),P(-.17,y-.045,-.55),P(-.29,y+.165,-.646),P(-.224,y+.309,-.68));
            }
            if(id==204||fusion){
                double y=fusion?.789:.45;
                Rod(cobalt,P(0,y-.197,0),P(0,y+.038,0),.131,.233,8);
                Fin(yellow,brass,P(0,y+.035,.188),P(0,y-.165,.153),.142,.049);
                Egg(navy,0,y+.122,.052,.109,.126,.127);
                Egg(red,0,y+.134,.162,.094,.023,.035);
                Fin(steel,alloy,P(0,y+.108,.187),P(0,y+.041,.185),.077,.026);
                Fin(steel,alloy,P(0,y+.213,.112),P(0,y+.153,.207),.101,.033);
                foreach(int s in both){
                    double x=s*.293;
                    Egg(cobalt,x,y,0,.17,.19,.175);
                    Egg(yellow,x*1.21,y+.086,.074,.091,.171,.129);
                    Fin(sun,brass,P(x*1.12,y-.039,.18),P(s*.408,y+.323,.021),.081,.087,.37);
                    Barrel(P(s*.226,y+.039,.071),.533,.042,yellow);
                    Joint(P(x,y-.044,0),new Vector3D(1,.17*s,0),3,-62,64);
                    Curve(ink,.069,.083,P(x,y,0),P(.466*s,y-.18,0),P(.412*s,y-.27,.185));
                    Egg(cobalt,.447*s,y-.211,.097,.117,.127,.154);
                    Fin(yellow,brass,P(.438*s,y-.281,.234),P(.61*s,y-.043,.018),.076,.054);
                    for(int i=-1;i<=1;i++)Egg(steel,.409*s+.048*i,y-.301,.225,.027,.049,.043);
                    Body();
                }
            }
            if(id>=226&&id<=229){
                double y=id==229?.613:.327;
                foreach(int s in both){
                    if(id!=227){
                        var rootWing=P(.092*s,y,-.125);
                        Joint(rootWing,new Vector3D(0,0,1),3*s,21*s,-57*s);
                        var wing=P(.733*s,y+.115,-.324);
                        Plate(jade,"#269093",rootWing,wing,new Vector3D(0,0,.229),new Vector3D(0,.047,0),.65);
                        Rod(gold,rootWing,wing,.021,.009);
                        Fin(yellow,brass,P(.479*s,y+.08,-.32),P(.663*s,y+.378,-.338),.055,.046);
                        Body();
                    }
                    if(id!=226){
                        double x=s*(id==229?.606:.297);
                        Joint(P(x,y,-.136),new Vector3D(1,0,0),3,18,53);
                        Block(cobalt,x,y-.061,0,.117,.116,.367);
                        Block(navy,x,y-.057,.37,.103,.096,.014);
                        for(int m=0;m<3;m++)for(int k=0;k<2;k++)
                            Rod(steel,P(x+.054*(m-1),y-.09+.064*k,.381),P(x+.054*(m-1),y-.09+.064*k,.405),.024,.019,8);
                        Plate(cobalt,navy,P(x,y+.045,.18),P(x+s*.247,y+.28,-.413),new Vector3D(.113,0,0),new Vector3D(0,.041,0));
                        Rod(alloy,P(x,y-.071,-.311),P(x,y-.071,-.472),.084,.12,12);
                        Body();
                    }
                }
                if(id==227)Block(alloy,0,y-.065,-.044,.265,.068,.163);
                else{
                    double z=id==229?.226:0;
                    Egg(jade,0,y,-.117,.217,.132,.307);
                    Joint(P(0,y,z),new Vector3D(1,0,0),3,15,34);
                    Egg(yellow,0,y,.256+z,.172,.153,.185);
                    foreach(int s in both){
                        Fin(gold,brass,P(.068*s,y,.287+z),P(.176*s,y+.197,.266+z),.073,.046);
                        Rod(ink,P(.029*s,y+.024,.43+z),P(.129*s,y+.084,.363+z),.026,.004);
                        Egg(glow,s*.067,y+.037,.418+z,.022,.012,.014);
                        for(int j=0;j<3;j++)Fin(brass,ink,P(.129*s,y+.01-.036*j,.36+z),P(.041*s,y-.019-.043*j,.412+z),.012,.014);
                        Rod(bone,P(.061*s,y-.061,.419+z),P(.061*s,y-.164,.462+z),.024,0);
                    }
                    Egg(ink,0,y-.039,.452+z,.045,.028,.021);Body();
                }
            }
        }
        void Winged(bool evolved){
            const string fur="#70482D",tuft="#A07445",claw="#648C52",quill="#E9EBFF",shade="#A0AFD6";
            Egg(fur,0,.446,0,.302,.286,.255);
            for(int ring=0;ring<3;ring++)for(int j=0;j<14;j++){
                double angle=(j+ring*.5)*Math.PI/7;
                double x=Math.Sin(angle),z=Math.Cos(angle),y=.73-.148*ring;
                double r=.207+.056*ring+.028*Math.Cos(4*angle);
                if(ring>0&&z>.66)continue;
                Plate((j+ring)%3==0?tuft:fur,"#503120",P(.16*x,y-.018,.134*z),
                    P(r*x,y-.151-.031*(j%3),r*z),new Vector3D(.084*z,0,-.084*x),new Vector3D(.093*x,.037,.093*z));
            }
            foreach(int s in both){
                double x=s*.112;
                Egg("#CAAD72",x,.475,.235,.098,.101,.048);
                Egg(ink,x,.475,.252,.088,.093,.047);
                Egg(bone,x+.022,.508,.293,.025,.023,.012);
                Egg(steel,x-.036,.458,.297,.009,.009,.006);
                for(int j=0;j<2;j++){
                    var elbow=P(.181*s,.311-.119*j,.065);
                    Joint(elbow,new Vector3D(1,.2*s,.28*s),4*s,j==0?-58:-21,39);
                    Egg(claw,.189*s,.314-.157*j,.199-.073*j,.078,.099,.085);
                    for(int i=-1;i<2;i++){
                        double a=.189*s+.039*i;
                        Rod(bone,P(a,.287-.164*j,.246-.064*j),P(a+.008*i,.204-.13*j,.302-.058*j-.014*i*i),.024,0,7);
                    }
                    Body();
                }
                var baseWing=P(.204*s,.501,-.084);
                Joint(baseWing,new Vector3D(.2,1,.41),s*17,s*48,-64*s);
                double lift=evolved?1.034:.712,w=evolved?.82:.646;
                var wrist=P(w*.811*s,lift,-.111);
                Curve(quill,.063,.029,baseWing,P(s*.39,lift-.038,-.142),wrist,P(s*w,lift-.051,-.169));
                int count=evolved?13:8;
                var prev=wrist;
                for(int j=0;j<count;j++){
                    double a=(double)j/(count-1);
                    var tip=P((w+.078-(evolved?.417:.323)*a*a)*s,lift-.079-(evolved?.755:.279)*a,-.207-.124*a);
                    Facet(shade,baseWing,prev,tip);Facet(shade,tip,prev,baseWing);prev=tip;
                    var start=baseWing+(wrist-baseWing)*(.94-.88*a);
                    Fin(quill,shade,start,tip,.067,.053,.51);
                    Fin(bone,quill,start,start+(tip-start)*.627+new Vector3D(0,.026,.057),.048,.029,.55);
                }
                Body();
                if(evolved){
                    Fin(sun,brass,P(s*.024,.616,.228),P(s*.24,.819,-.233),.091,.083);
                    for(int i=0;i<4;i++)Fin(gold,brass,P(.128*s,.63-i*.031,.186),P(s*(.339-.021*i),.721-i*.084,-.127),.064,.049);
                    Joint(P(.11*s,.233,0),new Vector3D(0,0,1),s*6,27*s,19*s);
                    for(int i=0;i<6;i++)Fin(quill,shade,P(.045*s,.211,.051),P((.018+i*.068)*s,-.144+.034*i,-.044*i),.058,.039);
                    Body();
                }
            }
            if(evolved){
                foreach(int s in both){
                    Curve(sky,.025,.004,P(.06*s,.769,.109),P(.077*s,.855,.166),P(.153*s,.867,.173));
                    Fin(bone,alloy,P(.11*s,.369,.219),P(.217*s,.414,.324),.067,.05);
                }
                Fin(gold,brass,P(0,.784,.07),P(0,.49,.368),.127,.075);
                Fin(sun,brass,P(0,.572,.338),P(0,.397,.482),.062,.042);
                Egg(red,0,.637,.301,.044,.055,.038);
                Curve("#704C87",.041,.014,P(0,.16,-.08),P(-.251,-.109,-.234),P(-.507,-.12,-.227),P(-.638,.064,-.127));
                Fin(sun,brass,P(-.607,-.008,-.137),P(-.697,.147,-.124),.076,.042);
            }
        }
        void Magnet(double x,double y,double z,double size,bool inverted){
            double dir=inverted?-1:1;
            for(int j=0;j<12;j++){
                double a=Math.PI*j/12,b=Math.PI*(j+1)/12;
                Rod(steel,P(x+size*Math.Cos(a),y-dir*size*Math.Sin(a),z),P(x+size*Math.Cos(b),y-dir*size*Math.Sin(b),z),size*.338,size*.338,8);
            }
            foreach(int s in both){
                Block(steel,x+s*size,y+dir*size*.328,z,.326*size,.37*size,.32*size);
                Block(s==1?cobalt:red,x+s*size,y+dir*size*.984,z,.329*size,.306*size,.32*size);
            }
        }
        void Pole(double x,double y,double z,int side){
            Rod(gold,P(x,y,z),P(x,y,z+.035),.058,.055,14);
            double[] pts=side<0?new[]{-.023,-.026,-.023,.026,.023,-.026,.023,.026}:new[]{.02,.024,-.02,.024,-.02,0,.02,0,.02,-.024,-.02,-.024};
            for(int i=2;i<pts.Length;i+=2)
                Rod(side<0?red:cobalt,P(x+pts[i-2],y+pts[i-1],z+.039),P(x+pts[i],y+pts[i+1],z+.039),.009,.009,7);
        }
        void Magnetic(int id){
            bool beta=id==348,gamma=id==349,king=id==350;
            string armor=beta?yellow:gamma?"#DF7B87":steel;
            if(beta){
                Egg(yellow,0,.518,0,.168,.221,.15);
                Egg(yellow,0,.723,.062,.197,.224,.183);
                Magnet(0,.71,-.063,.254,false);
                foreach(int s in both){
                    Egg(ink,s*.061,.696,.235,.018,.024,.014);
                    Egg(bone,s*.061,.703,.246,.007,.008,.006);
                }
            }else{
                Rod(ink,P(0,.32,0),P(0,.58,0),.074,.136);
                for(int j=0;j<4;j++)Rod(alloy,P(0,.371+j*.04,0),P(0,.399+j*.04,0),.106,.108,10);
                Rod(armor,P(0,.492,0),P(0,.666,0),.118,.218,8);
                if(!king)Magnet(0,.649,.127,.123,false);
                else Fin(steel,alloy,P(0,.69,.171),P(0,.47,.151),.174,.054);
                if(gamma)Pole(0,.457,.092,1);
                if(king){
                    Loop(brass,P(0,.601,.195),Z1,.067,.012,20);
                    Egg(cobalt,0,.601,.200,.052,.056,.025);
                    Egg(bone,-.016,.624,.223,.013,.012,.007);
                    foreach(int side in both)Fin(sun,brass,P(.041*side,.61,.193),P(.171*side,.668,.121),.022,.010);
                }
                Joint(P(0,.646,0),YAxis,6,-18,27);
                Egg(king?sun:armor,0,.782,.018,.125,.139,.114);
                Egg(ink,0,.776,.098,.113,.044,.048);
                foreach(int s in both){
                    Egg(king?red:bone,s*.051,.78,.139,.015,.022,.009);
                    if(!gamma)Fin(king?gold:armor,alloy,P(s*.096,.874,.061),P(s*.089,.693,.119),.035,.035);
                    if(king){
                        Rod(steel,P(s*.089,.834,.03),P(.152*s,.941,.024),.042,.035,6);
                        Rod(s<0?red:cobalt,P(.152*s,.941,.024),P(.161*s,.967,.022),.035,.034,6);
                    }
                }
                if(!gamma&&!king)Magnet(0,.897,.022,.171,false);
                if(gamma)foreach(int side in both)Fin(armor,wine,P(.103*side,.824,.044),P(.168*side,.956,-.018),.039,.021);
                if(!gamma){
                    Fin(king?sun:red,king?brass:wine,P(0,.93,.062),P(0,.764,.167),.064,.053);
                    Rod(steel,P(0,.89,.036),P(0,1.076,.039),.036,0,7);
                }
                Body();
            }
            Egg(armor,0,.339,0,.159,.087,.113);
            foreach(int s in both){
                if(king||gamma){
                    var back=P(s*.072,.645,-.132);
                    Joint(back,new Vector3D(0,1,.62),10*s,s*37,-67*s);
                    var hinge=P(.312*s,.871,-.263);
                    for(int i=0;i<3;i++)
                        Fin("#CA7784",wine,back+new Vector3D(0,-i*.033,0),hinge+new Vector3D(-i*.012*s,-i*.026,0),.052,.049);
                    Egg(brass,hinge.X,hinge.Y,hinge.Z,.05,.05,.051);
                    Hinge(part,hinge,new Vector3D(0,0,1),s*5,s*27,28*s);
                    for(int i=0;i<4;i++){
                        var start=hinge+new Vector3D(.018*s,.018-i*.016,0);
                        var end=P((.786-.068*i)*s,1.157-.093*i,-.41);
                        Fin("#E59BA5","#A94462",start,end,.075,.035,.56);
                        Rod("#FFC3B7",start,end,.012,.003,6);
                    }
                    Body();
                }
                double x=.191*s;
                Joint(P(s*.095,.34,0),new Vector3D(1,0,0),s*1,-s*19,28*s);
                var hip=P(.092*s,.345,0);var knee=P(x,.207,.064*s);
                Rod(ink,hip,knee,.062,.057);
                Egg(beta?yellow:alloy,x,.211,.065*s,.078,.073,.076);
                Rod(armor,knee,P(x*1.14,.053,.022*s),.056,.087,8);
                Egg(armor,x*1.14,.052,.059+.022*s,.089,.056,.139);
                if(!beta)Pole(x,.207,.064*s+.067,s);
                Body();
                x=s*(gamma?.26:.219);
                Joint(P(x,.599,0),new Vector3D(1,.24*s,.19*s),s*4,s<0?-63:-29,58);
                Egg(beta||king?yellow:armor,x,.604,0,.104,.104,.104);
                Loop(alloy,P(x,.604,.083),Z1,.067,.011,18);
                Egg(s>0?cobalt:red,x,.604,.090,.053,.053,.022);
                Rod(bone,P(x-.027,.604,.113),P(x+.027,.604,.113),.007,.007);
                if(s>0)Rod(bone,P(x,.577,.113),P(x,.631,.113),.007,.007);
                if(king||gamma)Magnet(x,.61,.006,.104,false);
                var hand=P(s*.34,.417,.212);
                Curve(alloy,.049,.043,P(x,.604,0),P(s*.358,.444,-.021),hand);
                Rod(armor,P(s*.351,.443,.026),hand,.084,.093,8);
                Egg(beta?yellow:ink,hand.X,hand.Y,hand.Z,.079,.078,.065);
                if(beta)Magnet(hand.X,.38,.246,.07,true);
                else{
                    Pole(s*.356,.473,.208,s);
                    for(int i=0;i<4;i++)Egg(steel,hand.X+.047*(i-1.5),.402,.264,.026,.046,.035);
                    if(s<0&&!gamma){
                        Rod(ink,P(-.396,.298,.227),P(-.279,.555,.267),.021,.021);
                        Fin(cobalt,navy,P(-.443,.594,.295),P(-.13,.465,.297),.035,.027);
                        Pole(-.282,.531,.281,1);
                        Fin(bone,alloy,P(-.282,.536,.296),P(.069,.94,.561),.071,.031,.21);
                        Rod(king?gold:cobalt,P(-.282,.536,.332),P(.069,.94,.561),.013,.002,6);
                        Egg(brass,-.396,.298,.227,.038,.034,.036);
                    }
                }
                Body();
            }
        }
    }
}
