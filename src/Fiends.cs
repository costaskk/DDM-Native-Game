using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #143 brute with a mouth in its belly, #130 gargoyle charged with lightning, #91 moon-faced judge of bad dreams.
// Original designs from name, type, stats and ability, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> fiends3=new HashSet<int>{91,130,143};
        void Fiendborn(int id){
            if(id==143)MawBrute();else if(id==130)StormGargoyle();else MoonJudge();
            Body();
        }
        // Curved claw or horn: leaves along d and bends towards w.
        void Crook(string col,Point3D m,Vector3D d,Vector3D w,double l,double r){
            d.Normalize();w.Normalize();var q=new List<double>();for(int i=0;i<=8;i++){double t=i/8.0;var p=m+d*(l*t*(1-.25*t))+w*(l*.48*t*t);double k=r*Math.Pow(1-t,.8)+.0006;q.AddRange(new[]{p.X,p.Y,p.Z,k,k});}Tube(col,1,q.ToArray());
        }

        void MawBrute(){
            string hide="#A8324C",hide2="#6E1C33",belly="#D9786A",shell="#2C2433",shell2="#4B3D56",horn="#E8D6A8",gum="#4A0F22",glow1="#FFB03A",glow2="#FFE9A0",rock="#5A4C52";
            var hold=Posed(root,new TranslateTransform3D(0,0,.100));var ground=Here();
            Rod("#3B3036",P(0,0,0),P(0,.036,0),.335,.300,11);for(int j=0;j<9;j++){double t=j*.698+.35;Crook(j%2==0?rock:"#443840",P(.275*Math.Sin(t),.020,.255*Math.Cos(t)),new Vector3D(Math.Sin(t)*.35,1,Math.Cos(t)*.35),new Vector3D(Math.Sin(t),0,Math.Cos(t)),.070+.030*(j%3),.030);}

            Bone(hold,P(0,.12,0),new Vector3D(1,.15,.2),2.0,-12,17,-12,18);var core=Here();trunkSeat=core;
            // Bent beast legs with split hooves.
            foreach(int s in both){Point3D hip=P(.110*s,.420,-.020),kn=P(.185*s,.300,.085),hk=P(.170*s,.160,-.060),an=P(.178*s,.060,.020);
                Tube(hide,1,hip.X,hip.Y+.02,hip.Z,.092,.100,(hip.X+kn.X)*.5+.012*s,(hip.Y+kn.Y)*.5,(hip.Z+kn.Z)*.5,.088,.092,kn.X,kn.Y,kn.Z,.058,.058);Tube(hide,1,kn.X,kn.Y+.010,kn.Z-.004,.057,.057,(kn.X+hk.X)*.5,(kn.Y+hk.Y)*.5,(kn.Z+hk.Z)*.5-.010,.052,.054,hk.X,hk.Y,hk.Z,.036,.038);Tube(hide2,1,hk.X,hk.Y,hk.Z,.036,.037,an.X,an.Y+.020,an.Z-.010,.036,.038,an.X,an.Y,an.Z+.010,.048,.052);
                Egg(shell,kn.X,kn.Y+.008,kn.Z+.030,.052,.052,.042);Crook(horn,P(kn.X+.010*s,kn.Y+.020,kn.Z+.060),new Vector3D(.2*s,.5,1),Y1,.085,.020);Crook(horn,P(hk.X,hk.Y+.004,hk.Z-.028),new Vector3D(0,.3,-1),Y1,.070,.016);foreach(int t in both)Tube(shell,1,an.X+.024*t,.056,an.Z+.010,.030,.030,an.X+.030*t,.040,an.Z+.060,.030,.024,an.X+.032*t,.028,an.Z+.112,.014,.010);}
            Tube(hide2,1,0,.400,-.120,.062,.062,.050,.300,-.200,.044,.044,.170,.215,-.215,.032,.032,.270,.260,-.160,.022,.022,.310,.350,-.120,.014,.014);for(int j=0;j<4;j++)Crook(horn,P(.090+.055*j,.262+.012*j*j-.020*j,-.212+.012*j),new Vector3D(.2,1,-.6),X1,.055-.006*j,.014);Crook(horn,P(.308,.345,-.120),new Vector3D(.1,1,.2),new Vector3D(-1,.2,0),.110,.016);

            // One great barrel of a body, open across the middle.
            Tube(hide,1,0,.335,-.010,.130,.120,0,.420,.005,.192,.165,0,.540,.010,.225,.185,0,.670,-.004,.232,.172,0,.775,-.030,.180,.140,0,.835,-.040,.080,.080);
            const double my=.535,mw=.176,mh=.100;Func<double,double,double,Point3D> skin1=(x,y,o)=>P(x,y,.010+(.185+o)*Math.Sqrt(Math.Max(.04,1-x*x/(.226*.226))));
            Egg(gum,0,my,.110,mw,mh,.088);Egg(ink,0,my+.004,.142,mw*.80,mh*.72,.066);Egg(glow1,0,my+.006,.170,.100,.040,.052);Egg(glow2,0,my+.008,.194,.060,.022,.036);
            var lip=new List<double>();for(int i=0;i<=30;i++){double t=i*.20944;var p=skin1(mw*Math.Cos(t),my+mh*Math.Sin(t)+.020*Math.Cos(2*t),.006);lip.AddRange(new[]{p.X,p.Y,p.Z,.0190,.0175});}Tube(belly,1,lip.ToArray());
            for(int j=0;j<9;j++){double q=(j-4)/4.4,x=mw*.95*q,e=Math.Sqrt(1-q*q),b0=j%2==0?1.0:.68;var up=skin1(x,my+mh*e*.96+.012,.012);var dn=skin1(x*.94,my-mh*e*.96-.006,.012);Rod(horn,up,P(up.X*.96,up.Y-(.042+.044*e)*b0,up.Z+.014),.0170,.0010,8);if(j>0&&j<8)Rod(horn,dn,P(dn.X*.96,dn.Y+(.036+.040*e)*(1.62-b0),dn.Z+.016),.0165,.0010,8);}
            Bone(core.g,P(0,my-.03,.17),X1,8,20,-40,14,30,.6);Tube("#E0567C",1,.010,my-.030,.150,.036,.016,.022,my-.056,.215,.034,.014,.034,my-.120,.236,.030,.012,.030,my-.185,.232,.022,.010,.012,my-.225,.256,.008,.005);
            Sit(core);foreach(int s in both){for(int j=0;j<3;j++){var p=skin1((.050+.050*j)*s,.700-.010*j,.004);Tube(hide2,1,p.X-.022*s,p.Y+.014,p.Z-.004,.007,.006,p.X,p.Y,p.Z+.002,.010,.008,p.X+.022*s,p.Y+.010,p.Z-.010,.007,.006);}for(int j=0;j<3;j++){var p=skin1((.120-.030*j)*s,.400-.022*j,-.010);Egg(belly,p.X,p.Y,p.Z-.012,.028,.018,.016);}}
            // Shell plates and spines down the back.
            for(int j=0;j<5;j++){double y=.790-.088*j,z=-.135-.050*Math.Sin(j*.75+.2);Tube(j%2==0?shell:shell2,1,-.150,y-.020,z+.050,.030,.022,-.080,y+.004,z,.042,.026,0,y+.014,z-.020,.048,.030,.080,y+.004,z,.042,.026,.150,y-.020,z+.050,.030,.022);foreach(double x in new[]{-.085,0,.085})Crook(horn,P(x,y+.012,z-.022),new Vector3D(x*3,.55,-1),Y1,x==0?.150-.012*j:.090,x==0?.026:.019);}

            // Small wedge head sunk between the shoulders, four horns, four eyes.
            Bone(core.g,P(0,.800,.020),new Vector3D(.8,.5,.2),3.2,-10,14,-16,22,.6);var head=Here();const double hy=.862,hz=.070;Tube(hide,1,0,.790,-.020,.090,.084,0,.840,.030,.074,.072);Tube(hide,1,0,hy+.010,hz-.080,.060,.056,0,hy+.018,hz-.020,.082,.070,0,hy-.004,hz+.050,.062,.050,0,hy-.022,hz+.098,.036,.030,0,hy-.028,hz+.112,.014,.012);Tube(shell,1,0,hy+.062,hz-.070,.040,.022,0,hy+.074,hz-.010,.046,.020,0,hy+.044,hz+.060,.026,.014,0,hy+.012,hz+.108,.006,.006);
            foreach(int s in both){Egg(glow1,.044*s,hy+.022,hz+.056,.017,.011,.012);Egg("#FFFFFF",.045*s,hy+.024,hz+.066,.006,.005,.004);Egg(glow1,.066*s,hy+.036,hz+.016,.012,.009,.010);Edge(shell,shell2,P(.018*s,hy+.036,hz+.078),P(.084*s,hy+.060,hz+.018),new Vector3D(0,.010,0),new Vector3D(0,0,.014),.8);Egg(ink,.012*s,hy-.018,hz+.104,.006,.004,.005);
                for(int j=0;j<3;j++)Rod(horn,P((.050-.013*j)*s,hy-.030,hz+.054+.020*j),P((.050-.012*j)*s,hy-.058,hz+.060+.021*j),.0075,.0006,6);
                Tube(horn,1,.062*s,hy+.056,hz-.030,.030,.030,.135*s,hy+.090,hz-.050,.025,.025,.195*s,hy+.150,hz-.030,.018,.018,.205*s,hy+.225,hz+.020,.009,.009,.190*s,hy+.265,hz+.060,.001,.001);Loop(shell,P(.084*s,hy+.066,hz-.036),new Vector3D(s,.5,-.2),.030,.0065,14);Crook(horn,P(.030*s,hy+.080,hz-.020),new Vector3D(.3*s,1,.1),new Vector3D(0,.2,1),.105,.017);}

            // Heavy arms ending in three sickle claws each.
            foreach(int s in both){
                Bone(core.g,P(.205*s,.735,-.020),new Vector3D(1,.35*s,.2*s),3,s<0?-40:22,s<0?74:-26,16,24,s*.9);Egg(hide,.232*s,.735,-.015,.090,.084,.086);Egg(shell,.245*s,.775,-.015,.092,.062,.090);foreach(double t in new[]{-.7,0,.7})Crook(horn,P((.262+.012*Math.Abs(t))*s,.815,-.015+.052*t),new Vector3D(.7*s,1,.5*t),new Vector3D(s,.1,0),.085,.020);
                Tube(hide,1,.240*s,.720,-.010,.070,.070,.312*s,.610,.030,.066,.064,.335*s,.555,.070,.050,.050);Tube(hide,1,.332*s,.560,.064,.052,.052,.345*s,.600,.130,.068,.066,.340*s,.655,.195,.046,.046);Tube(shell,1,.352*s,.560,.070,.050,.040,.374*s,.590,.120,.044,.044,.366*s,.640,.170,.026,.030);Crook(horn,P(.340*s,.535,.050),new Vector3D(.3*s,-.4,-1),Y1,.095,.022);
                Egg(hide2,.338*s,.682,.222,.052,.050,.046);for(int j=0;j<3;j++){double q=j-1;var k0=P((.338+.036*q)*s,.708,.246);var k1=P((.338+.050*q)*s,.752,.278);Tube(hide2,1,k0.X,k0.Y,k0.Z,.019,.019,k1.X,k1.Y,k1.Z,.017,.017);Crook(horn,k1,new Vector3D(.30*q*s,1,.35),new Vector3D(0,-.35,1),.175,.0175);}Crook(horn,P(.296*s,.690,.236),new Vector3D(-1*s,.5,.5),new Vector3D(0,.6,1),.100,.0165);
            }
            headSeat=core;headAt=P(0,.60,.24);chestAt=P(0,.54,.19);snout=.05;Drive(P(0,0,0),-2,5,-4);
        }

        void StormGargoyle(){
            string stone="#8D95A6",stone2="#636B7D",stone3="#B4BAC7",dark="#444B5B",moss="#74895A",arc="#4FE3FF",arc2="#E9FDFF",brick="#7A7486",brick2="#5D586B",gilt="#C99B45";
            var hold=Posed(root,new TranslateTransform3D(0,0,.105));var ground=Here();
            // Broken corner of a cathedral roof.
            Rod(brick2,P(0,0,0),P(0,.040,0),.300,.290,4);for(int k=0;k<3;k++)for(int j=0;j<8;j++){double t=j*.7854+.3927*(k%2);Tube((j+k)%3==0?brick2:(j+k)%3==1?brick:"#8A8496",.25,.158*Math.Sin(t),.050+.056*k,.158*Math.Cos(t),.050,.050,.158*Math.Sin(t),.090+.056*k,.158*Math.Cos(t),.050,.050);}Rod(brick,P(0,.030,0),P(0,.215,0),.172,.170,16);
            Rod(stone2,P(0,.205,0),P(0,.232,0),.195,.232,24);Rod(stone,P(0,.230,0),P(0,.262,0),.240,.238,24);for(int j=0;j<12;j++){double t=j*.5236;Egg(stone3,.226*Math.Sin(t),.212,.226*Math.Cos(t),.022,.020,.022);}for(int j=0;j<6;j++)Egg(moss,.232*Math.Sin(j*1.1+2),.262,.232*Math.Cos(j*1.1+2),.030,.010,.024);
            // Lightning rod behind it.
            Rod(gilt,P(-.150,.255,-.130),P(-.165,1.020,-.150),.0100,.0065,8);Egg(gilt,-.163,.940,-.148,.021,.021,.021);foreach(int s in both)Rod(gilt,P(-.163,.985,-.148),P(-.163+.045*s,1.040,-.148),.0055,.001,6);

            Bone(hold,P(0,.30,0),new Vector3D(1,0,.2),1.8,-14,20,-13,22);var core=Here();trunkSeat=core;
            // Crouched legs, knees high, toes over the ledge.
            foreach(int s in both){Point3D hip=P(.080*s,.360,-.060),kn=P(.185*s,.500,.085),an=P(.140*s,.300,.055);
                Tube(stone,1,hip.X,hip.Y,hip.Z,.076,.078,(hip.X+kn.X)*.5+.014*s,(hip.Y+kn.Y)*.5,(hip.Z+kn.Z)*.5,.074,.074,kn.X,kn.Y,kn.Z,.050,.050);Tube(stone2,1,kn.X,kn.Y,kn.Z,.048,.048,(kn.X+an.X)*.5+.010*s,(kn.Y+an.Y)*.5,(kn.Z+an.Z)*.5-.016,.046,.048,an.X,an.Y,an.Z,.032,.034);Egg(stone3,kn.X,kn.Y+.006,kn.Z+.020,.044,.042,.038);Crook(stone3,P(kn.X+.010*s,kn.Y+.030,kn.Z),new Vector3D(.3*s,1,-.3),Y1,.070,.018);
                Egg(stone2,an.X,.284,an.Z+.030,.044,.026,.056);for(int j=0;j<3;j++){double q=j-1;Tube(stone,1,an.X+.024*q,.286,an.Z+.060,.019,.017,an.X+.036*q,.284,an.Z+.112,.017,.016);Crook(dark,P(an.X+.036*q,.284,an.Z+.118),new Vector3D(.2*q,0,1),new Vector3D(0,-1,.1),.058,.0140);}
                // Charge leaking through cracks.
                Path(arc,.0065,.0040,(kn.X-.010*s),kn.Y-.050,kn.Z+.044,kn.X+.012*s,kn.Y-.090,kn.Z+.034,kn.X-.010*s,kn.Y-.120,kn.Z+.032,kn.X+.004*s,kn.Y-.165,kn.Z+.020);}
            // Hunched trunk, chest split by light.
            Tube(stone,1,0,.310,-.050,.110,.100,0,.390,-.045,.128,.112,0,.500,-.010,.132,.112,0,.610,.030,.172,.130,0,.690,.040,.160,.116,0,.745,.045,.078,.074);foreach(int s in both){Egg(stone3,.066*s,.630,.118,.068,.054,.044);for(int j=0;j<2;j++)Egg(stone3,.034*s,.540-.052*j,.088-.018*j,.030,.022,.018);}
            Egg(arc2,0,.590,.146,.020,.026,.014);Loop(arc,P(0,.590,.150),new Vector3D(0,.1,1),.030,.0060,16);Path(arc,.0085,.0045,.000,.620,.160,-.022,.655,.166,.008,.680,.160,-.014,.712,.140);Path(arc,.0085,.0045,0,.560,.146,.020,.525,.118,-.008,.495,.112,.012,.450,.086);foreach(int s in both)Path(arc,.0070,.0035,.026*s,.600,.160,.062*s,.590,.158,.090*s,.622,.152,.130*s,.600,.120);

            // Spined tail wrapped round the ledge.
            Tube(stone2,1,0,.330,-.130,.050,.050,.080,.290,-.200,.038,.038,.200,.275,-.165,.030,.030,.255,.255,-.040,.024,.024,.250,.200,.080,.018,.018,.215,.150,.150,.012,.012);Edge(arc,arc2,P(.217,.158,.146),P(.180,.080,.200),new Vector3D(.026,.010,0),new Vector3D(0,0,.010),.35);

            // Horned beak head pushed forward.
            Bone(core.g,P(0,.730,.050),new Vector3D(1,.45,.15),3,16,-26,-16,24,.7);var head=Here();const double hy=.775,hz=.140;Tube(stone,1,0,.715,.030,.076,.074,0,.755,.080,.064,.062,0,hy,hz-.030,.066,.062);
            Tube(stone,1,0,hy+.018,hz-.070,.050,.048,0,hy+.026,hz-.010,.078,.070,0,hy+.012,hz+.050,.058,.050,0,hy-.004,hz+.090,.038,.032);Tube(stone3,1,0,hy+.012,hz+.070,.040,.028,0,hy+.004,hz+.115,.030,.024,0,hy-.022,hz+.152,.014,.015,0,hy-.052,hz+.156,.002,.002);
            foreach(int s in both){Egg(ink,.045*s,hy+.026,hz+.052,.021,.015,.014);Egg(arc,.045*s,hy+.026,hz+.060,.015,.010,.010);Egg(arc2,.045*s,hy+.027,hz+.067,.007,.005,.004);Tube(stone3,1,.010*s,hy+.040,hz+.090,.012,.011,.044*s,hy+.054,hz+.066,.015,.013,.084*s,hy+.060,hz+.010,.007,.007);
                Edge(stone2,dark,P(.068*s,hy+.020,hz-.020),P(.150*s,hy+.070,hz-.070),new Vector3D(0,.032,0),new Vector3D(0,0,.012),.4);var hq=new List<double>();for(int i=0;i<=12;i++){double t=i/12.0;hq.AddRange(new[]{(.044+.075*t+.030*Math.Sin(t*3))*s,hy+.068+.215*t,hz-.030-.130*Math.Sin(t*2.2),.027*(1-t)+.001,.027*(1-t)+.001});}Tube(dark,1,hq.ToArray());for(int i=1;i<5;i++){double t=i/7.0;Loop(stone2,P((.044+.075*t+.030*Math.Sin(t*3))*s,hy+.068+.215*t,hz-.030-.130*Math.Sin(t*2.2)),new Vector3D(.3*s,1,-.7),.027*(1-t)+.002,.0050,12);}}
            Bone(head.g,P(0,hy-.020,hz+.020),X1,3,20,34,10,14,.2);Tube(stone2,1,0,hy-.034,hz+.020,.044,.020,0,hy-.050,hz+.072,.032,.016,0,hy-.056,hz+.112,.012,.008);Egg(arc,0,hy-.030,hz+.066,.024,.010,.034);Egg(arc2,0,hy-.027,hz+.080,.013,.006,.020);

            // Knuckles planted on the ledge.
            foreach(int s in both){Bone(core.g,P(.150*s,.690,.030),new Vector3D(1,0,.3*s),1.6,s<0?-30:-24,s<0?34:26,12,20,s*.6);Egg(stone,.168*s,.690,.030,.066,.062,.064);Crook(stone3,P(.186*s,.735,.020),new Vector3D(.6*s,1,-.2),new Vector3D(s,0,0),.075,.021);Tube(stone,1,.168*s,.680,.030,.054,.054,.215*s,.560,.050,.050,.050,.222*s,.500,.080,.038,.038);Tube(stone2,1,.222*s,.505,.076,.040,.040,.180*s,.405,.140,.044,.044,.090*s,.310,.185,.028,.030);Path(arc,.0060,.0035,.236*s,.480,.110,.208*s,.450,.156,.206*s,.410,.166,.166*s,.390,.186);
                Egg(stone,.074*s,.284,.196,.040,.030,.036);for(int j=0;j<3;j++)Crook(dark,P((.074+.022*(j-1))*s,.286,.222),new Vector3D(0,.1,1),new Vector3D(0,-1,.2),.060,.0145);}

            // Slate wings with glowing seams.
            foreach(int s in both){Bone(core.g,P(.070*s,.660,-.070),new Vector3D(.2,1,.3*s),5*s,26*s,-40*s,14*s,16*s,.3*s);Point3D w0=P(.070*s,.660,-.075),w1=P(.200*s,.860,-.150),w2=P(.315*s,1.060,-.110);Tube(stone2,1,w0.X,w0.Y,w0.Z,.034,.034,w1.X,w1.Y,w1.Z,.026,.026,w2.X,w2.Y,w2.Z,.012,.012);Crook(dark,w2,new Vector3D(.2*s,1,.3),new Vector3D(-s,0,.5),.075,.0130);
                Point3D[] tip={w2,P(.440*s,.850,-.140),P(.425*s,.650,-.150),P(.310*s,.500,-.150),P(.120*s,.480,-.125)};for(int j=0;j<4;j++){var a0=tip[j];var b0=tip[j+1];Sheet(j%2==0?stone:"#7C8496",stone2,8,8,(u,v)=>{var e=a0+(b0-a0)*v;double cut=.24*Math.Sin(3.14159*v);var o=w1+(e-w1)*(u*(1-cut*u));return P(o.X,o.Y,o.Z-.030*Math.Sin(3.14159*v)*u);},.010);if(j>0)Tube(stone3,1,w1.X,w1.Y,w1.Z+.008,.013,.013,(w1.X+a0.X)*.5,(w1.Y+a0.Y)*.5,(w1.Z+a0.Z)*.5+.010,.010,.010,a0.X,a0.Y,a0.Z,.003,.003);
                    var m0=w1+(a0+(b0-a0)*.5-w1)*.22;var m1=w1+(a0+(b0-a0)*.42-w1)*.42;var m2=w1+(a0+(b0-a0)*.58-w1)*.66;Path(arc,.0060,.0030,m0.X,m0.Y,m0.Z+.014,m1.X,m1.Y,m1.Z+.012,m2.X,m2.Y,m2.Z+.010);}
            }
            // Arcs jumping from the lightning rod to the horns.
            for(int k=0;k<2;k++){Bone(hold,P(-.10,.98,-.08),YAxis,20,40,-90,30,40,k*2.0);var q=new List<double>();Point3D p0=P(-.163,1.020,-.148),p1=k==0?P(-.115,1.045,-.010):P(.110,1.050,-.020);for(int i=0;i<=7;i++){double t=i/7.0,z=(i%2*2-1)*.022*(i==0||i==7?0:1);var p=p0+(p1-p0)*t;q.AddRange(new[]{p.X+z*.5,p.Y+z+.050*Math.Sin(3.14159*t)*(k==0?1:1.3),p.Z+z*.6,.0052,.0052});}Tube(k==0?arc:arc2,1,q.ToArray());}
            Jaw(head.g,P(0,.754,.195),37);
            Egg(stone2,0,.737,.242,.032,.016,.042);
            Egg(arc,0,.748,.25,.021,.009,.032);
            Sit(core);
            headSeat=head;headAt=P(0,.750,.23);chestAt=P(0,.60,.16);snout=.070;Drive(P(0,0,0),-2,4,-4);
        }

        void MoonJudge(){
            string robe="#2B2F63",robe2="#171A3D",trim="#8D7BE0",moon="#D9DCEB",moon2="#A9AECB",wig="#C4BEDF",wig2="#8F88B8",gilt="#D9AE52",wood="#6E3F2C",void1="#0C0A1C",portal="#7A4DFF",portal2="#C9B2FF",eye1="#F6F2D8",red="#E0475E";
            var hold=Posed(root,new TranslateTransform3D(0,0,.120));var ground=Here();
            // The hole it climbs out of.
            Rod(robe2,P(0,0,0),P(0,.034,0),.335,.318,36);Rod(void1,P(0,.032,0),P(0,.038,0),.285,.285,36);Loop(portal,P(0,.038,0),Y1,.292,.0110,40);for(int k=0;k<4;k++){var q=new List<double>();for(int i=0;i<=20;i++){double t=i/20.0,g=k*1.5708+t*3.6,r=.270-.180*t,w=.0085*Math.Sin(3.14159*Math.Min(.98,t+.02))+.0008;q.AddRange(new[]{r*Math.Sin(g),.040+.030*t,r*Math.Cos(g),w,w});}Tube(k%2==0?portal:portal2,1,q.ToArray());}

            Bone(hold,P(0,.10,0),new Vector3D(1,0,.6),2.6,-11,16,-13,24);var core=Here();trunkSeat=core;
            // Pleated robe that never reaches a foot.
            Func<double,double,Point3D> gown=(t,v)=>{double r=.090+.080*Math.Pow(v,.55)+.060*v*v+.016*Math.Sin(t*9)*v+.012*Math.Sin(t*4+1)*v,y=.790-.735*v;return P(r*Math.Sin(t)+.012*Math.Sin(v*4),y,r*.86*Math.Cos(t));};Sheet(robe,robe2,24,72,(u,v)=>gown(-v*6.28319,u),.006);
            foreach(int s in both){var q=new List<double>();for(int i=0;i<=16;i++){double v=i/16.0;var p=gown(.24*s+.12*s*v,v);q.AddRange(new[]{p.X,p.Y,p.Z+.006,.0110,.0070});}Tube(trim,1,q.ToArray());}for(int j=0;j<5;j++){var p=gown(0,.18+.13*j);Egg(gilt,p.X,p.Y,p.Z+.008,.012,.012,.008);}
            // Sleepless eyes in the cloth.
            double[] look={.75,.42,.024,-.80,.36,.020,1.05,.66,.030,-.62,.62,.028,-1.25,.76,.026,.62,.86,.026,1.60,.45,.022,-1.75,.52,.024};for(int j=0;j<8;j++){double t=look[3*j],v=look[3*j+1],r=look[3*j+2]*1.45;var p=gown(t,v);var n=new Vector3D(Math.Sin(t),.12,Math.Cos(t));n.Normalize();var w=Vector3D.CrossProduct(Y1,n);w.Normalize();var up=Vector3D.CrossProduct(n,w);var m=p+n*.020;Posed(core.g,Turn(YAxis,t*57.2958,m));Egg(eye1,m.X,m.Y,m.Z-.006,r,r*.70,.018);Egg(j%3==0?red:portal,m.X,m.Y,m.Z+.007,r*.46,r*.50,.007);Egg(ink,m.X,m.Y,m.Z+.012,r*.20,r*.34,.005);foreach(int s in both)Tube(robe2,1,m.X-r*1.05,m.Y,m.Z+.002,.004,.004,m.X,m.Y+r*.76*s,m.Z+.009,.007,.006,m.X+r*1.05,m.Y,m.Z+.002,.004,.004);}
            // Broad shoulder mantle and white bands.
            Sit(core);Sheet(robe2,trim,8,40,(u,v)=>{double t=-v*6.28319,r=.050+.135*Math.Pow(u,.7);return P(r*1.10*Math.Sin(t),.835-.115*u*u-.030*u,r*.74*Math.Cos(t));},.010);var hem=new List<double>();for(int i=0;i<=36;i++){double t=i*.174533;hem.AddRange(new[]{.2035*Math.Sin(t),.690,.137*Math.Cos(t),.0100,.0100});}Tube(gilt,1,hem.ToArray());foreach(int s in both)Edge("#E9E6F5",wig2,P(.010*s,.810,.080),P(.034*s,.640,.160),new Vector3D(.022,0,0),new Vector3D(0,.003,.006),.9);

            // A cratered moon for a face: one eye shut, one wide open.
            Bone(core.g,P(0,.810,.010),new Vector3D(.6,.4,.8),4,-9,13,-18,26,.8);var neck=Here();Tube(robe2,1,0,.790,0,.050,.048,0,.850,.010,.046,.044);Posed(neck.g,Turn(Z1,9,P(0,.85,0)),Turn(YAxis,-5,P(0,.85,0)));var head=Here();const double hy=.945,hz=.030;
            Egg(moon,0,hy,hz,.118,.122,.106);double[] pit={.062,.066,.018,-.078,-.010,.016,.030,-.078,.014,-.040,.080,.014,.088,-.034,.012};for(int j=0;j<5;j++){double x=pit[3*j],y=pit[3*j+1],r=pit[3*j+2];double z=.106*Math.Sqrt(Math.Max(0,1-x*x/.0139-y*y/.0149));Egg(moon2,x,hy+y,hz+z-.003,r,r*.9,.006);}
            Egg(ink,-.042,hy+.022,hz+.096,.033,.036,.013);Egg(eye1,-.042,hy+.022,hz+.103,.027,.030,.011);Egg(red,-.040,hy+.020,hz+.111,.013,.015,.007);Egg(ink,-.040,hy+.020,hz+.117,.006,.009,.004);Tube(ink,1,.018,hy+.020,hz+.104,.004,.004,.042,hy+.006,hz+.104,.0085,.007,.068,hy+.022,hz+.088,.004,.004);for(int j=0;j<3;j++)Rod(ink,P(.028+.014*j,hy+.010+.003*Math.Abs(j-1),hz+.104-.005*j),P(.024+.020*j,hy-.008+.003*Math.Abs(j-1),hz+.106-.006*j),.0030,.0010,5);
            Tube(wig2,1,-.078,hy+.066,hz+.074,.006,.006,-.044,hy+.084,hz+.080,.012,.010,-.012,hy+.062,hz+.100,.006,.006);Tube(wig2,1,.014,hy+.050,hz+.104,.006,.006,.044,hy+.054,hz+.096,.011,.009,.078,hy+.040,hz+.078,.005,.005);Tube(moon,1,0,hy+.012,hz+.104,.012,.010,.004,hy-.014,hz+.128,.020,.018,.002,hy-.024,hz+.112,.012,.010);
            Tube(ink,1,-.072,hy-.032,hz+.080,.006,.006,-.038,hy-.056,hz+.092,.017,.012,.004,hy-.064,hz+.094,.021,.013,.046,hy-.054,hz+.090,.017,.012,.078,hy-.026,hz+.076,.006,.006);for(int j=0;j<8;j++){double q=(j-3.5)/3.5;Egg(eye1,.003+.052*q,hy-.054+.014*q*q,hz+.106-.012*q*q,.0072,.0105,.005);}
            // Judge's wig in stiff rolls, with a square cap.
            Egg(wig,0,hy+.040,hz-.040,.128,.112,.104);foreach(int s in both)for(int j=0;j<5;j++){double y=hy+.070-.052*j,x=.112+.014*Math.Sin(j*.9);for(int k=0;k<2;k++){double z=hz+.022-.062*k;Rod(j%2==0?wig:"#D2CDE8",P(x*s,y,z-.028),P(x*s,y,z+.030),.027,.027,14);Rod(wig2,P(x*s,y,z+.029),P(x*s,y,z+.032),.014,.014,10);}}for(int j=0;j<4;j++)Rod(j%2==0?wig:"#D2CDE8",P(-.085,hy+.040-.052*j,hz-.120),P(.085,hy+.040-.052*j,hz-.120),.030,.030,14);foreach(double x in new[]{-.064,-.022,.022,.064})Egg(wig,x,hy+.098-.10*x*x*10*.2,hz+.040,.024,.022,.028);
            Posed(head.g,Turn(Z1,-10,P(0,hy+.14,hz)),Turn(YAxis,38,P(0,hy+.14,hz)));Rod(robe2,P(0,hy+.120,hz-.010),P(0,hy+.160,hz-.010),.086,.080,20);Rod(robe,P(0,hy+.158,hz-.010),P(0,hy+.172,hz-.010),.158,.154,4);Egg(gilt,0,hy+.176,hz-.010,.012,.010,.012);

            // Gavel arm.
            Bone(core.g,P(-.140,.760,0),new Vector3D(1,.3,.3),3,-30,84,14,24,.1);Tube(robe,1,-.120,.755,.004,.058,.056,-.215,.680,.040,.062,.062,-.255,.730,.105,.080,.074);Tube(trim,1,-.252,.727,.099,.083,.077,-.257,.735,.112,.084,.078);Tube(void1,1,-.256,.734,.108,.072,.066,-.260,.742,.120,.066,.060);Tube(moon2,1,-.255,.735,.100,.016,.016,-.268,.790,.145,.014,.014);var gp=P(-.272,.815,.160);Hand5(moon,gp,new Vector3D(.2,.5,.8),new Vector3D(-.3,1,0),1.45,1);
            var gd=new Vector3D(-.12,1,.10);gd.Normalize();Rod(wood,gp-gd*.110,gp+gd*.200,.0125,.0125,10);Egg(gilt,(gp-gd*.115).X,(gp-gd*.115).Y,(gp-gd*.115).Z,.018,.018,.018);var gh=gp+gd*.225;var gx=new Vector3D(.90,.08,.40);gx.Normalize();Rod(wood,gh-gx*.088,gh+gx*.088,.048,.048,20);foreach(double t in new[]{-.090,-.040,.022,.072})Rod(gilt,gh+gx*t,gh+gx*(t+.018),.054,.054,20);foreach(int s in both)Rod("#8A5238",gh+gx*(.088*s),gh+gx*(.102*s),.046,.038,20);
            // Scales weighing a candle against an open eye.
            Bone(core.g,P(.140,.760,0),new Vector3D(1,-.3,.4),3,14,-22,14,22,1.1);var arm=Here();Tube(robe,1,.120,.755,.004,.058,.056,.225,.670,.055,.062,.062,.300,.690,.140,.080,.074);Tube(trim,1,.294,.687,.133,.083,.077,.304,.693,.147,.084,.078);Tube(void1,1,.302,.692,.143,.072,.066,.310,.698,.155,.066,.060);Tube(moon2,1,.300,.692,.135,.016,.016,.326,.735,.186,.014,.014);var sp=P(.334,.760,.204);Hand5(moon,sp,new Vector3D(-.2,.4,.9),new Vector3D(.3,1,0),1.45,1);Rod(gilt,sp-Y1*.040,sp+Y1*.150,.0075,.0075,8);
            Bone(arm.g,sp+Y1*.150,Z1,7,14,-26,20,30,.4);var bar=Here();Posed(bar.g,Turn(Z1,-13,sp+Y1*.150));var bm=sp+Y1*.150;Tube(gilt,1,bm.X-.118,bm.Y-.004,bm.Z,.0060,.0060,bm.X,bm.Y+.016,bm.Z,.0105,.0105,bm.X+.118,bm.Y-.004,bm.Z,.0060,.0060);Egg(gilt,bm.X,bm.Y+.034,bm.Z,.013,.017,.013);
            foreach(int s in both){var e=P(bm.X+.118*s,bm.Y-.004,bm.Z);Posed(bar.g,Turn(Z1,13,e));for(int j=0;j<3;j++){double t=j*2.0944+.5;Rod(gilt,e,P(e.X+.050*Math.Sin(t),e.Y-.120,e.Z+.050*Math.Cos(t)),.0022,.0022,4);}Rod(gilt,P(e.X,e.Y-.134,e.Z),P(e.X,e.Y-.118,e.Z),.026,.055,20);if(s<0){Rod(eye1,P(e.X,e.Y-.120,e.Z),P(e.X,e.Y-.070,e.Z),.017,.016,12);Egg("#FFB347",e.X,e.Y-.050,e.Z,.0095,.020,.0095);Egg("#FFF3B8",e.X,e.Y-.054,e.Z+.003,.005,.011,.006);}else{Egg(eye1,e.X,e.Y-.090,e.Z,.034,.034,.034);Egg(portal,e.X-.004,e.Y-.088,e.Z+.028,.017,.017,.010);Egg(ink,e.X-.005,e.Y-.088,e.Z+.036,.008,.009,.004);}}

            // A floating chain with padlocks guards the bench.
            Posed(hold,Turn(X1,10,P(0,.36,0)),Turn(Z1,-7,P(0,.36,0)));var tilt=Here();Bone(tilt.g,P(0,.36,0),YAxis,26,40,-70,24,40);for(int j=0;j<26;j++){double t=j*.241661;var m=P(.318*Math.Sin(t),.360,.318*Math.Cos(t));if(j%13==0){Rod(gilt,m-Y1*.060,m-Y1*.004,.034,.034,12);Egg(ink,m.X*1.10,m.Y-.030,m.Z*1.10,.008,.010,.008);Loop(moon2,m+Y1*.004,new Vector3D(Math.Sin(t),0,Math.Cos(t)),.024,.0065,14);}else{var along=new Vector3D(Math.Cos(t),0,-Math.Sin(t));var side=j%2==0?Y1:new Vector3D(Math.Sin(t),0,Math.Cos(t));var q=new List<double>();for(int i=0;i<=10;i++){double g=i*.628319;var p=m+along*(.046*Math.Cos(g))+side*(.022*Math.Sin(g));q.AddRange(new[]{p.X,p.Y,p.Z,.0070,.0070});}Tube(j%2==0?trim:portal2,1,q.ToArray());}}
            headSeat=core;headAt=P(-.27,1.03,.20);chestAt=P(0,.62,.14);snout=.05;Drive(P(0,0,0),0,0,0);
        }
    }
}
