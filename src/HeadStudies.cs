using System;
using System.Windows.Media.Media3D;
partial class Studio {
    sealed partial class Carving {
        // Cross sections along the muzzle, specified as depth, height, half-width, half-height.
        void Visage(Point3D o,string top,string bottom,int sides,params double[] rings){
            var prev=new Point3D[sides];var next=new Point3D[sides];
            for(int i=0;i<rings.Length;i+=4){
                for(int j=0;j<sides;j++){
                    double a=j*2*Math.PI/sides;
                    next[j]=o+new Vector3D(Math.Cos(a)*rings[i+2],rings[i+1]+Math.Sin(a)*rings[i+3],rings[i]);
                }
                if(i>0)for(int j=0;j<sides;j++){
                    int k=(j+1)%sides;string color=j<sides/2?top:bottom;
                    Facet(color,prev[j],prev[k],next[k]);Facet(color,prev[j],next[k],next[j]);
                }
                var swap=prev;prev=next;next=swap;
            }
        }

        void SteelDragon(Point3D o,bool white){
            var skull=Here();
            Func<double,double,double,Point3D> p=(x,y,z)=>o+new Vector3D(x,y,z);
            string light=white?"#C9E6FF":"#79738C",mid=white?"#86A6CD":"#423F54",low=white?"#37567C":"#221F30",line="#101626";
            if(white){
                Visage(o,light,mid,8,-.143,.047,.004,.004,-.066,.055,.101,.091,.053,.046,.107,.079,.153,.015,.083,.059,.207,-.009,.061,.031,.236,-.02,.002,.003);
                Plate(light,mid,p(0,.068,.136),p(0,.211,-.183),X1*.088,YAxis*.051,.52);
                Fin(light,mid,p(0,.105,-.027),p(0,.254,-.13),.029,.025);
                foreach(int s in both){
                    Plate(light,mid,p(.053*s,.046,.08),p(.422*s,.134,-.035),YAxis*.045,Z1*.049,.24);
                    Rod(low,p(.12*s,.026,.128),p(.405*s,.129,-.022),.005,.001);
                    Curve(low,.007,.003,p(.026*s,.115,.088),p(.055*s,.086,.124),p(.042*s,.077,.14),p(.063*s,.047,.159));
                    Egg(mid,o.X+.098*s,o.Y-.017,o.Z+.089,.023,.058,.043);
                    Jewel(p(.102*s,-.013,.126),.018,low,"#1744AC");
                    Fin(line,low,p(.019*s,-.018,.228),p(.096*s,.024,.15),.018,.009);
                    Rod("#0FF4FF",p(.036*s,-.01,.22),p(.074*s,.011,.182),.006,.004);
                }
                Jewel(p(0,.114,.104),.046,low,"#1249A9");
                Egg("#47C7FF",o.X,o.Y+.107,o.Z+.137,.019,.009,.005);
            }else{
                Visage(o,mid,low,8,-.124,.024,.004,.004,-.044,.034,.099,.085,.066,.029,.082,.068,.178,.002,.046,.035,.267,-.052,.005,.009);
                Fin(light,low,p(0,.014,.206),p(0,.153,-.031),.038,.036);
                foreach(int s in both){
                    Plate(mid,low,p(.034*s,.045,.086),p(.134*s,.177,-.275),X1*.043,YAxis*.05,.24);
                    Rod(light,p(.051*s,.101,.01),p(.134*s,.177,-.275),.009,.001,5);
                    Fin(mid,low,p(.059*s,-.013,.107),p(.169*s,-.057,-.159),.05,.036);
                    Fin(line,low,p(.026*s,.003,.195),p(.096*s,.057,.068),.023,.014);
                    Rod("#FF142E",p(.042*s,.017,.174),p(.086*s,.044,.094),.012,.003,6);
                    Rod(light,p(.027*s,.031,.175),p(.093*s,.079,.046),.014,.003,5);
                    Jewel(p(.081*s,-.034,.079),.019,line,light);
                }
            }
            double len=white?.216:.255;
            for(int j=0;j<5;j++)foreach(int s in both){
                double z=.086+j*.026,x=(white?.071:.057)-.006*j;
                Rod(teeth,p(x*s,-.023,z),p((x-.005)*s,-.05-(j==3?.022:0),z+.009),.007,.001,5);
            }
            Jaw(skull.g,p(0,-.041,.048),white?38:29);
            Visage(o,low,mid,8,.014,-.04,.013,.008,.072,-.061,.071,.036,.172,-.083,.042,.026,len,-.066,.004,.005);
            Rod(white?"#FF711B":"#9A2436",p(0,-.032,.069),p(0,-.062,len-.015),.039,.014,7);
            foreach(int s in both)Rod(light,p(.06*s,-.065,.077),p(.012*s,-.074,len+.022),.023,.002,5);
            Sit(skull);
        }

        void PetHead(Point3D o){
            var skull=Here();
            Func<double,double,double,Point3D> p=(x,y,z)=>o+new Vector3D(x,y,z);
            const string ruby="#AB2532",dark="#41111D",rim="#E96546";
            Visage(o,ruby,dark,12,-.134,.006,.003,.004,-.055,.019,.103,.08,.04,.034,.093,.076,.129,.012,.059,.046,.217,-.004,.055,.028,.247,-.021,.003,.003);
            foreach(int s in both){
                var tip=p(.168*s,.347,-.175);
                Plate(ruby,dark,p(.044*s,.016,.063),tip,X1*.044,Z1*.047,.26);
                Curve(rim,.009,.001,p(.048*s,.075,.092),p(.088*s,.161,.019),tip);
                Fin(dark,ruby,p(.087*s,.035,.009),p(.239*s,.216,-.211),.039,.026);
                for(int i=0;i<4;i++)Fin(dark,ruby,p(.065*s,.019-.019*i,.045),p((.196-.014*i)*s,.079-.069*i,-.126),.033,.02);
                Rod(dark,p(.023*s,.034,.174),p(.09*s,.083,.057),.021,.006);
                Rod("#71FF34",p(.031*s,.042,.161),p(.078*s,.074,.084),.011,.005);
                Egg(ink,o.X+.026*s,o.Y+.018,o.Z+.212,.009,.006,.014);
            }
            Jewel(p(0,.08,.111),.023,dark,"#45FA46");
            Jaw(skull.g,p(0,-.038,.025),42);
            Visage(o,ruby,dark,10,.012,-.039,.021,.022,.069,-.066,.069,.036,.181,-.091,.044,.021,.244,-.073,.003,.003);
            Rod("#FE6055",p(0,-.036,.061),p(0,-.078,.218),.048,.014);
            for(int j=0;j<8;j++)foreach(int s in both){
                double x=(.06-.003*j)*s,z=.075+.021*j;
                Rod(teeth,p(x,-.077,z),p(x,-.048,z+.005),.007,.001,5);
            }
            Sit(skull);
            for(int j=0;j<8;j++)foreach(int s in both){
                double x=(.062-.003*j)*s,z=.075+.021*j;
                Rod(teeth,p(x,-.022,z),p(x,-.048-(j%3==0?.014:0),z+.004),.006,.001,5);
            }
        }

        void SolarHead(Point3D o){
            var skull=Here();
            Func<double,double,double,Point3D> p=(x,y,z)=>o+new Vector3D(x,y,z);
            const string bright="#FFE681",ochre="#BB6114",black="#32192B";
            Visage(o,gold,ochre,10,-.143,.023,.002,.003,-.036,.036,.105,.094,.069,.038,.091,.069,.149,.02,.051,.041,.197,.007,.006,.003);
            Visage(o,bright,gold,8,.117,.017,.041,.042,.183,.017,.053,.041,.243,.002,.026,.034,.274,-.043,.012,.021,.264,-.085,.002,.003);
            foreach(int s in both){
                for(int j=0;j<3;j++){
                    var end=p((.176-.018*j)*s,.191-.078*j,-.31+.048*j);
                    Plate(j==0?bright:gold,ochre,p(.047*s,.099-.041*j,.139),end,YAxis*(.056-.007*j),X1*(s*.048),.38);
                    Rod(bright,p(.105*s,.119-.047*j,.013),end,.011,.001,5);
                }
                Fin(black,black,p(.033*s,.019,.164),p(.113*s,.052,.044),.019,.013);
                Rod("#EF111A",p(.046*s,.024,.153),p(.098*s,.044,.077),.009,.003);
                Jewel(p(.086*s,-.022,.083),.033,ochre,bright);
                Fin(gold,ochre,p(.076*s,-.018,.061),p(.172*s,-.121,-.077),.056,.032);
            }
            Plate(bright,gold,p(0,.061,.153),p(0,.154,-.307),X1*.062,YAxis*.041);
            Jaw(skull.g,p(0,-.034,.028),35);
            Rod(gold,p(0,-.045,.044),p(0,-.083,.223),.048,.012,6);
            Rod(black,p(0,-.025,.069),p(0,-.075,.207),.032,.008,6);
            Sit(skull);snout=.248;
        }

        void SkyHead(Point3D o){
            var skull=Here();
            Func<double,double,double,Point3D> p=(x,y,z)=>o+new Vector3D(x,y,z);
            const string ruby="#D92038",rim="#FF5242",shade="#710E26",throat="#280E28";
            Visage(o,ruby,shade,10,-.131,0,.002,.002,-.046,.028,.131,.111,.117,.014,.115,.076,.241,-.004,.088,.045,.32,-.019,.004,.004);
            foreach(int s in both){
                Curve(ruby,.051,.001,p(.066*s,.041,.052),p(.2*s,.093,.028),p(.263*s,.201,-.16));
                Plate(ruby,shade,p(.098*s,-.016,.047),p(.196*s,-.309,.212),X1*.046,Z1*.04,.29);
                Curve(shade,.021,.001,p(.112*s,-.061,.12),p(.149*s,-.208,.224),p(.133*s,-.314,.292));
                Rod(throat,p(.038*s,.009,.29),p(.116*s,.053,.138),.019,.014);
                Rod("#54EDFF",p(.053*s,.019,.273),p(.107*s,.046,.16),.011,.005);
                Rod(rim,p(.048*s,.037,.254),p(.13*s,.082,.078),.019,.006);
                Rod(teeth,p(.063*s,-.027,.239),p(.061*s,-.145,.284),.019,.001,6);
            }
            // Upper mouth and lower mouth pivot in opposite directions around a fixed palate.
            Visage(o,throat,shade,10,.003,.088,.068,.025,.113,.083,.086,.036,.233,.056,.069,.012,.264,.05,.002,.002);
            for(int j=0;j<6;j++)foreach(int s in both){
                double x=(.082-.003*j)*s,z=.105+.027*j;
                Rod(teeth,p(x,-.036,z),p(x,-.083,z+.011),.012,.001,5);
                Rod(teeth,p(x,.074,z),p(x,.111,z+.005),.011,.001,5);
            }
            Jaw(skull.g,p(0,-.061,.018),32);
            Visage(o,shade,ruby,8,.01,-.043,.073,.035,.092,-.088,.096,.043,.225,-.12,.071,.024,.304,-.091,.002,.002);
            Rod("#BB3651",p(0,-.067,.081),p(0,-.105,.247),.044,.022);
            foreach(int s in both)for(int j=0;j<5;j++)Rod(teeth,p(.067*s,-.097,.097+j*.029),p(.063*s,-.061,.114+j*.029),.01,.001,5);
            Jaw(skull.g,p(0,.117,-.038),-33);
            Visage(o,ruby,shade,10,-.109,.145,.004,.004,.024,.168,.104,.082,.139,.154,.107,.049,.248,.119,.078,.037,.314,.087,.003,.003);
            Fin(ruby,shade,p(0,.189,.144),p(0,.354,-.127),.054,.042);
            foreach(int s in both){
                Fin(ruby,shade,p(.059*s,.17,.091),p(.185*s,.344,-.145),.046,.035);
                for(int j=0;j<6;j++)Rod(teeth,p(.077*s,.124-.005*j,.085+.029*j),p(.073*s,.085-.005*j,.093+.029*j),.011,.001,5);
            }
            Sit(skull);
        }

        void StoneMask(){
            const string blue="#303D77",dark="#101126",edge="#697ABD";
            headSeat=Here();headAt=P(0,.843,.167);snout=.082;
            Tube(dark,1,0,.724,.089,.059,.059,0,.809,.116,.107,.097,0,.91,.089,.121,.094,0,.962,.038,.057,.056);
            Fin(blue,dark,P(0,.857,.212),P(0,1.161,-.039),.054,.041);
            Jewel(P(0,.917,.206),.022,dark,"#EF195D");
            foreach(int s in both){
                Plate(blue,dark,P(.038*s,.852,.17),P(.365*s,1.017,-.103),YAxis*.068,Z1*.047,.32);
                Fin(blue,dark,P(.047*s,.878,.167),P(.143*s,1.096,-.003),.049,.054);
                Rod(edge,P(.044*s,.904,.206),P(.144*s,1.096,-.003),.01,.001,5);
                Fin(blue,dark,P(.004*s,.863,.225),P(.221*s,.931,.119),.031,.037);
                Rod("#FA143F",P(.018*s,.856,.222),P(.095*s,.873,.19),.012,.004);
                Rod("#FF9681",P(.027*s,.856,.233),P(.069*s,.866,.212),.004,.002);
                Fin(blue,dark,P(.053*s,.834,.221),P(.182*s,.779,.126),.034,.033);
                Fin(blue,dark,P(.083*s,.829,.165),P(.118*s,.695,.228),.042,.037);
                Rod(teeth,P(.057*s,.818,.224),P(.048*s,.76,.242),.014,.001,6);
            }
            Fin(edge,blue,P(0,.865,.219),P(0,.807,.242),.022,.016);
            for(int j=-3;j<=3;j++)Rod(teeth,P(j*.013,.815,.222),P(j*.013,.792,.235),.007,.001,5);
            Jaw(part,P(0,.779,.127),23);
            Fin(blue,dark,P(0,.683,.163),P(0,.784,.231),.093,.045,.68);
            for(int j=-3;j<=3;j++)Rod(teeth,P(.014*j,.771,.226),P(.014*j,.795,.236),.008,.001,5);
            Sit(headSeat);
        }

        void ChaosHelm(){
            const string shell="#193069",pink="#F61458",shade="#850B3E",skin="#A9DFE5",deep="#080A21";
            Egg(shell,0,.853,.024,.108,.13,.106);
            Tube(skin,1,0,.71,.106,.017,.024,0,.74,.1,.047,.045,0,.792,.088,.073,.059,0,.848,.071,.074,.056);
            Fin("#DFFFFF","#6596AE",P(0,.808,.142),P(0,.759,.16),.011,.008);
            Rod(deep,P(-.021,.739,.146),P(.021,.739,.146),.003,.003);
            Fin(pink,shade,P(0,.818,.154),P(0,1.128,.012),.029,.028,.59);
            foreach(int s in both){
                Rod(deep,P(.009*s,.792,.151),P(.061*s,.813,.128),.009,.004);
                Rod("#FD1841",P(.018*s,.793,.158),P(.05*s,.804,.143),.005,.002);
                Curve(deep,.019,.01,P(.076*s,.818,.086),P(.067*s,.756,.116),P(.028*s,.713,.123));
                Curve(pink,.014,.006,P(.002*s,.803,.164),P(.048*s,.846,.154),P(.102*s,.821,.121));
                Curve(pink,.027,.001,P(.076*s,.834,.108),P(.127*s,.797,.084),P(.133*s,.89,.074),P(.089*s,.991,.055));
                Curve(pink,.013,.004,P(.007*s,.866,.167),P(.069*s,.886,.139),P(.072*s,.933,.099));
                Tube(shell,.82,.054*s,.881,-.042,.044,.05,.156*s,.959,-.067,.096,.092,.259*s,1.021,-.11,.104,.1,.321*s,1.021,-.132,.059,.073,.337*s,.905,-.115,.004,.004);
                Loop(pink,P(.223*s,1.006,-.089),new Vector3D(s,.45,-.29),.105,.017,28);
                Curve(pink,.014,.002,P(.282*s,.937,-.054),P(.365*s,.978,-.106),P(.394*s,1.069,-.186));
            }
            Jewel(P(0,.839,.164),.019,deep,"#21E2E0");
            Jewel(P(0,.914,.135),.037,pink,"#FFE18C");
            Egg(deep,0,.914,.161,.014,.017,.005);
        }

        void ThousandMask(){
            const string violet="#753662",shadow="#34152E",ivory="#F8DB93",bronze="#865530";
            Egg(violet,0,.733,.033,.183,.129,.143);
            // The ringed forehead projects above the paired eye sockets on the DDM miniature.
            foreach(int s in both){
                Fin(shadow,violet,P(.021*s,.639,.202),P(.171*s,.715,.101),.05,.029);
                Rod("#092A31",P(.032*s,.656,.212),P(.144*s,.709,.149),.027,.007);
                Rod("#20EB9D",P(.044*s,.662,.229),P(.129*s,.699,.17),.016,.005);
                Rod("#B4FFD3",P(.058*s,.67,.242),P(.104*s,.69,.198),.005,.002);
                for(int j=0;j<3;j++){
                    var a=P((.022+j*.017)*s,.791,.137);
                    var b=P((.041+j*.049)*s,.881-j*.012,.065);
                    var c=P((.026+j*.038)*s,.917-j*.006,-.007);
                    Curve(ivory,.009,.005,a,b,c);
                    Egg(shadow,c.X,c.Y,c.Z,.017,.024,.021);
                }
                for(int j=0;j<3;j++)Jewel(P((.081+.032*j)*s,.76+.021*j,.16-.025*j),.016,shadow,gold);
            }
            var back=P(0,.801,.065);var tip=P(0,.706,.297);var axis=tip-back;
            Rod(bronze,back,tip,.074,.068,16);
            for(int j=0;j<4;j++)Loop(ivory,back+axis*(j/3.0),axis,.073-.002*j,.009,20);
            foreach(int s in both)Rod(ivory,back+X1*(s*.064),tip+X1*(s*.058),.009,.008,8);
            Rod(ivory,tip,tip+axis*.095,.068,.056,16);
            Hinge(part,tip,YAxis,7,24,17);
            Jewel(tip+axis*.101,.039,bronze,"#F7D770");
            Egg(shadow,0,.697,.347,.008,.019,.004);
        }

        void EyeMantle(Seat mantle,int s){
            var joint=P(.165*s,.793,0);
            Hinge(mantle.g,joint,new Vector3D(1,.38*s,.33*s),6,29,-34);
            Func<double,double,Point3D> surface=(u,v)=>{
                double t=v*1.48;
                return P(s*(.154+.422*Math.Sin(t)),.791-.353*(1-Math.Cos(t))+.073*Math.Sin(3.2*v)+.065*(u-.5),
                    .016+(.308-.139*v)*(u-.5)+.047*Math.Sin(u*Math.PI));
            };
            Sheet("#893674","#441834",24,12,surface,.024);
            for(int i=0;i<8;i++){
                double v=.04+.125*i;
                var a=surface(.05,v);var b=surface(.98,v);
                Curve("#BC609F",.011,.008,a,surface(.48,v)+YAxis*.036,b);
                for(int j=0;j<3;j++){
                    var p=surface(.17+.37*j,v+.047)+new Vector3D(.012*s,.022,.008);
                    Egg("#59224A",p.X,p.Y,p.Z,.028,.027,.024);
                    Jewel(p+new Vector3D(.007*s,.003,.021),.014,gold,ink);
                }
            }
            var rim=new Point3D[12];
            for(int i=0;i<rim.Length;i++)rim[i]=surface(1,i/11.0);
            Curve("#B353A0",.024,.012,rim);
        }
    }
}
