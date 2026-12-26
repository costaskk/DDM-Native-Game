using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #362 hollow siege armour that breaks spell seals, #132 genie pouring out of a lamp, #286 armoured diver.
// Original designs from name, type, stats and ability, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> relics3=new HashSet<int>{132,286,362};
        void Relicborn(int id){
            if(id==362)SealBreaker();else if(id==132)LampSpirit();else DeepDiver();
            Body();
        }
        void Fist(string col,string shade,Point3D m,double k,double side){
            Egg(col,m.X,m.Y,m.Z,.040*k,.038*k,.040*k);for(int j=0;j<4;j++){double q=j-1.5;Tube(j%2==0?col:shade,1,m.X+.020*q*k,m.Y+.022*k,m.Z+.030*k,.0115*k,.012*k,m.X+.020*q*k,m.Y-.004*k,m.Z+.046*k,.0115*k,.012*k,m.X+.019*q*k,m.Y-.026*k,m.Z+.030*k,.010*k,.010*k);}
            Tube(col,1,m.X+.036*side*k,m.Y+.012*k,m.Z+.010*k,.012*k,.012*k,m.X+.026*side*k,m.Y+.006*k,m.Z+.044*k,.012*k,.012*k,m.X-.004*side*k,m.Y+.004*k,m.Z+.054*k,.009*k,.009*k);
        }

        void SealBreaker(){
            string plate="#3E4456",plate2="#262A38",edge="#8C95AC",brass1="#B98A3E",fire="#FF7A22",fire2="#FFD56A",ghost="#7C4DFF",cape="#4A1826",stone="#7F8492",stone2="#555A68",wood="#3B2A26";
            var hold=Posed(root,new TranslateTransform3D(0,0,.105));var ground=Here();
            // Cracked flagstones under its weight.
            Rod(stone2,P(0,0,0),P(0,.024,0),.335,.325,8);for(int j=0;j<7;j++){double t=j*.8976+.3,r=.215;var m=P(r*Math.Sin(t),.026,r*Math.Cos(t));Rod(j%2==0?stone:"#6B707E",m,m+new Vector3D(.006*Math.Sin(t),.024+.008*(j%3),.006*Math.Cos(t)),.092,.084,5);}Rod(stone,P(0,.024,0),P(0,.050,0),.125,.118,6);

            Bone(hold,P(0,.06,0),new Vector3D(1,0,.35),1.5,-10,16,-10,17);var core=Here();trunkSeat=core;
            foreach(int s in both){Point3D hip=P(.082*s,.440,0),kn=P(.128*s,.265,s<0?.070:.030),an=P(.136*s,.090,s<0?.045:-.015);
                Tube(plate2,1,hip.X,hip.Y,hip.Z,.072,.070,kn.X,kn.Y,kn.Z,.055,.055);Tube(plate,1,hip.X+.008*s,hip.Y-.020,hip.Z+.012,.076,.074,kn.X,kn.Y+.045,kn.Z+.008,.062,.062);
                Tube(plate,1,kn.X,kn.Y-.020,kn.Z,.052,.054,kn.X+.002*s,kn.Y-.080,kn.Z,.068,.070,an.X,an.Y,an.Z,.050,.054);Tube(brass1,1,an.X,an.Y-.004,an.Z,.057,.061,an.X,an.Y+.014,an.Z,.057,.061);Edge(edge,plate2,P(kn.X,kn.Y-.040,kn.Z+.062),P(an.X,an.Y+.020,an.Z+.052),new Vector3D(.016,0,0),new Vector3D(0,0,.010),.8);
                Egg(plate,kn.X,kn.Y+.006,kn.Z+.032,.054,.054,.044);Edge(edge,plate2,P(kn.X,kn.Y-.030,kn.Z+.066),P(kn.X,kn.Y+.080,kn.Z+.078),new Vector3D(.026,0,0),new Vector3D(0,0,.014),.35);
                Tube(plate,.6,an.X,.072,an.Z-.045,.046,.030,an.X,.076,an.Z+.030,.054,.036,an.X+.008*s,.066,an.Z+.095,.044,.024,an.X+.010*s,.060,an.Z+.130,.016,.012);for(int j=0;j<2;j++)Tube(plate2,1,an.X-.050,.080-.004*j,an.Z+.030+.032*j,.007,.007,an.X,.110-.010*j,an.Z+.034+.032*j,.007,.007,an.X+.055,.080-.004*j,an.Z+.030+.032*j,.007,.007);}
            // Skirt of heavy plates and a torn cape.
            for(int j=0;j<9;j++){double t=-1.9+j*.475;var o=new Vector3D(Math.Sin(t),0,.86*Math.Cos(t));var w=new Vector3D(Math.Cos(t),0,-.86*Math.Sin(t));Edge(j%2==0?plate:"#4B5267",plate2,P(0,.475,0)+o*.112,P(0,.310-.018*(j%2),0)+o*.176,w*.044,o*.012,.72);}
            Tube(brass1,1,0,.462,0,.122,.104,0,.488,0,.118,.100);Rod(brass1,P(0,.474,.098),P(0,.474,.116),.040,.036,8);Rod(fire,P(0,.474,.114),P(0,.474,.120),.020,.018,8);
            Bone(core.g,P(0,.760,-.090),X1,3,10,-20,12,20,.6);Sheet(cape,Dim(cape,1.6),12,24,(u,v)=>{double q=2*v-1;return P(q*(.165+.085*u),.775-(.600+.050*Math.Sin(v*22)*u)*u,-.095-.085*u-.030*(1-q*q)+.018*Math.Sin(v*17)*u);},.007);

            // Hollow breastplate: a furnace grate where the heart would be.
            Sit(core);Tube(plate,1,0,.485,0,.108,.088,0,.550,.004,.140,.112,0,.660,.008,.182,.140,0,.750,-.004,.166,.122,0,.800,-.008,.092,.080);
            Egg(ink,0,.640,.112,.078,.074,.044);Egg(fire,0,.632,.124,.058,.054,.034);Egg(fire2,0,.622,.142,.030,.030,.018);Loop(brass1,P(0,.640,.145),new Vector3D(0,.06,1),.080,.0110);for(int j=0;j<5;j++){double x=-.052+.026*j,l=Math.Sqrt(.0062-x*x);Rod(plate2,P(x,.640-l,.156),P(x,.640+l,.156),.0070,.0070,6);}
            foreach(int s in both){Edge(edge,plate2,P(.030*s,.752,.112),P(.140*s,.700,.108),new Vector3D(.004*s,.016,0),new Vector3D(0,0,.010),.8);for(int j=0;j<3;j++)Rod(ink,P((.105+.004*j)*s,.560+.024*j,.094),P((.130+.006*j)*s,.566+.024*j,.080),.0055,.0055,5);}

            // Chimney stacks on the back.
            foreach(int s in both){Tube(plate2,1,.080*s,.740,-.100,.036,.036,.100*s,.860,-.130,.032,.032,.108*s,.925,-.142,.034,.034);Loop(brass1,P(.108*s,.925,-.142),new Vector3D(.1*s,1,-.18),.036,.0085);Egg(fire,.108*s,.930,-.143,.024,.010,.024);Bone(core.g,P(.108*s,.93,-.142),X1,8,16,-20,20,30,s*1.2);Quill(ghost,"#C7B2FF",P(.108*s,.925,-.142),P(.124*s,1.050,-.170),.028,X1);Quill("#C7B2FF",ghost,P(.108*s,.925,-.138),P(.104*s,1.000,-.150),.018,Z1);Sit(core);}

            // Bucket helm; nobody is inside.
            Bone(core.g,P(0,.785,.005),new Vector3D(.8,.5,.3),2.6,-8,12,-14,20,.7);var head=Here();Tube(plate2,1,0,.775,0,.080,.076,0,.815,.006,.070,.068);
            const double hy=.880,hz=.022;Tube(plate,.85,0,hy-.085,hz,.066,.072,0,hy-.030,hz,.078,.086,0,hy+.040,hz-.002,.080,.086,0,hy+.074,hz-.004,.066,.070,0,hy+.086,hz-.006,.030,.032);
            foreach(int s in both){Edge(fire,fire,P(.010*s,hy+.008,hz+.090),P(.070*s,hy+.018,hz+.056),new Vector3D(0,.011,0),new Vector3D(0,0,.006),.9);Egg(fire2,.032*s,hy+.012,hz+.086,.013,.008,.007);for(int j=0;j<3;j++)Rod(fire,P((.022+.013*j)*s,hy-.042,hz+.081-.007*j),P((.022+.013*j)*s,hy-.068,hz+.074-.007*j),.0035,.0035,5);
                Edge(edge,plate2,P(.006*s,hy+.034,hz+.088),P(.086*s,hy+.044,hz+.036),new Vector3D(0,.010,0),new Vector3D(0,0,.012),.9);
                // Forward-swept iron horns.
                Rod(brass1,P(.068*s,hy+.046,hz-.012),P(.094*s,hy+.054,hz-.014),.034,.030,12);Tube(edge,1,.086*s,hy+.052,hz-.014,.028,.028,.148*s,hy+.070,hz-.020,.023,.023,.182*s,hy+.130,hz+.012,.016,.016,.176*s,hy+.190,hz+.060,.008,.008,.166*s,hy+.216,hz+.086,.001,.001);}
            Edge(edge,plate2,P(0,hy+.060,hz+.082),P(0,hy-.088,hz+.082),new Vector3D(.010,0,0),new Vector3D(0,0,.014),.85);for(int j=0;j<6;j++){double v=j/5.0;Bone(head.g,P(0,hy+.075,hz-.020),X1,7,14,-18,16,24,j*.5);Quill(j%2==0?ghost:"#C7B2FF",ghost,P(0,hy+.078-.050*v,hz-.010-.070*v),P(.010*(j%2*2-1),hy+.185-.120*v,hz-.055-.110*v),.030,X1);}

            foreach(int s in both){Sit(core);Egg(plate,.200*s,.750,-.004,.098,.074,.092);for(int j=0;j<2;j++)Tube(j==0?brass1:plate,1,(.206+.014*j)*s,.722-.034*j,-.002,.098-.006*j,.090-.006*j,(.212+.014*j)*s,.700-.034*j,0,.099-.006*j,.091-.006*j);foreach(double t in new[]{-.55,.15,.85})Rod(edge,P((.200+.030*t)*s,.805-.018*t*t,.004),P((.215+.075*t)*s,.885-.030*t*t,.004),.020,0,8);}
            // Maul arm: head like a siege ram.
            Bone(core.g,P(-.195,.735,0),new Vector3D(1,.25,.2),2.2,-34,76,14,22,.2);Tube(plate2,1,-.205,.725,0,.050,.050,-.265,.600,.040,.044,.044);Tube(plate,1,-.262,.615,.034,.056,.056,-.268,.560,.080,.062,.062,-.262,.535,.150,.044,.044);Tube(brass1,1,-.266,.552,.100,.063,.063,-.265,.547,.118,.062,.062);var gp=P(-.262,.530,.190);Fist(plate,plate2,gp,1.35,1);
            var md=new Vector3D(-.10,1,-.06);md.Normalize();Rod(wood,gp-md*.330,gp+md*.440,.0165,.0165,10);foreach(double h1 in new[]{-.33,-.10,.10,.30})Rod(brass1,gp+md*h1,gp+md*(h1+.022),.023,.023,10);
            var mh=gp+md*.470;var mx=new Vector3D(.94,.10,.34);mx.Normalize();Rod(plate,mh-mx*.115,mh+mx*.115,.076,.076,8);foreach(int s in both){Rod(brass1,mh+mx*(.080*s),mh+mx*(.105*s),.086,.086,8);Rod(edge,mh+mx*(.112*s),mh+mx*(.150*s),.082,.066,8);for(int j=0;j<5;j++){double t=j*1.2566;var e1=Vector3D.CrossProduct(mx,Y1);e1.Normalize();var e2=Vector3D.CrossProduct(mx,e1);var o=(e1*Math.Cos(t)+e2*Math.Sin(t))*.040;Rod(plate2,mh+mx*(.148*s)+o,mh+mx*(.185*s)+o,.016,0,6);}}Rod(edge,mh+md*.066,mh+md*.150,.026,0,8);
            for(int j=0;j<3;j++){var o=mh+mx*(-.045+.045*j);var fz=Vector3D.CrossProduct(mx,md);fz.Normalize();if(fz.Z<0)fz=-fz;Edge(fire,fire,o+fz*.072-md*.030,o+fz*.072+md*.030,mx*.008,fz*.007,.5);}

            // The other gauntlet crushes a glowing spell seal.
            Bone(core.g,P(.195,.735,0),new Vector3D(1,-.4,.2),2.6,16,-26,12,20,1.0);var crush=Here();Tube(plate2,1,.205,.725,0,.050,.050,.275,.615,.050,.044,.044);Tube(plate,1,.272,.625,.046,.056,.056,.286,.600,.095,.062,.062,.288,.625,.165,.044,.044);Tube(brass1,1,.286,.602,.112,.063,.063,.287,.607,.130,.062,.062);var sp=P(.290,.645,.205);Fist(plate,plate2,sp,1.35,-1);
            for(int j=0;j<6;j++){double t=j*1.0472+.3,r=.098+.016*(j%2);var o=new Vector3D(Math.Cos(t),Math.Sin(t),.25*Math.Sin(j*2.0));Bone(crush.g,sp,new Vector3D(.2,.3,1),9,20,-36,20,30,j*.8);var a0=sp+o*r*.62;Edge(j%2==0?"#8FF3E6":"#4CC7C0","#1F6E78",a0,a0+o*(.070+.018*(j%3)),new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.040,new Vector3D(0,0,.008),.45);Edge("#FFFFFF","#FFFFFF",a0+o*.012+Z1*.009,a0+o*.050+Z1*.009,new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.006,new Vector3D(0,0,.004),.5);}
            headSeat=core;headAt=P(0,.88,.12);chestAt=P(0,.64,.17);snout=.05;Drive(P(0,0,0),-2,5,-4);
        }

        void LampSpirit(){
            string hide="#C9653A",hide2="#8A3B22",light1="#E08A58",smoke1="#D99A55",smoke2="#F2CC8A",smoke3="#A65A30",gilt="#E9B645",gilt2="#A87420",silk="#3B3F9E",silk2="#F3E3C0",ruby="#35D6C0",wrap="#343A94",wrap2="#E9DDBF",star="#FFF2B0";
            var hold=Posed(root,new TranslateTransform3D(0,0,.110));var ground=Here();
            // Round rug and the lamp.
            Rod("#7A2436",P(0,0,0),P(0,.036,0),.330,.330,40);Loop(gilt,P(0,.037,0),Y1,.305,.0090,40);for(int j=0;j<16;j++){double t=j*.3927;Rod(silk2,P(.272*Math.Sin(t),.035,.272*Math.Cos(t)),P(.272*Math.Sin(t),.040,.272*Math.Cos(t)),.017,.015,4);}hold=Posed(root,new TranslateTransform3D(0,.022,.110));
            Rod(gilt2,P(-.030,.014,0),P(-.030,.032,0),.080,.070,24);Rod(gilt,P(-.030,.030,0),P(-.030,.064,0),.040,.034,20);Egg(gilt,-.030,.125,0,.142,.070,.110);Egg(gilt2,-.030,.185,0,.062,.024,.054);Egg(gilt,-.030,.212,0,.016,.018,.016);
            Tube(gilt,1,.080,.115,0,.050,.044,.165,.125,0,.034,.032,.225,.180,0,.024,.024,.262,.235,0,.026,.026);Rod(ink,P(.262,.236,0),P(.265,.246,0),.022,.020,12);Loop(gilt2,P(.264,.242,0),new Vector3D(.25,1,0),.025,.0065,16);var hq=new List<double>();for(int i=0;i<=16;i++){double t=-2.2+i*.275;hq.AddRange(new[]{-.215-.062*Math.Cos(t),.135+.062*Math.Sin(t),0,.0110,.0110});}Tube(gilt,1,hq.ToArray());
            foreach(int s in both)for(int j=0;j<3;j++)Egg(j==1?ruby:"#3FC8B4",-.095+.065*j,.128,.106*s-.012*s*Math.Abs(j-1),.017,.019,.010);

            // Smoke leaves the spout, loops round and becomes the body.
            Point3D[] sm={P(.268,.240,0),P(.300,.330,.020),P(.170,.395,.090),P(-.060,.375,.105),P(-.150,.420,-.010),P(-.030,.500,-.060),P(.012,.560,-.010),P(0,.606,.000)};
            Bone(hold,P(.26,.24,0),new Vector3D(.4,0,1),2.2,8,-12,8,16,.2);var haze=Here();for(int w=0;w<4;w++){var q=new List<double>();for(int i=0;i<=34;i++){double t=i/34.0,r=.016+.076*Math.Pow(t,1.25),g=w*1.5708+t*9;var p=Spline3(sm,t);double o=r*.42;q.AddRange(new[]{p.X+o*Math.Cos(g),p.Y+o*.55*Math.Sin(g),p.Z+o*Math.Sin(g),r*.68,r*.68});}Tube(w==0?smoke1:w==1?smoke3:w==2?smoke2:hide,1,q.ToArray());}
            for(int j=0;j<8;j++){double t=.20+.09*j;var p=Spline3(sm,t);double g=j*2.3,r=.050+.060*t;Bone(haze.g,p,new Vector3D(.3,1,.4),10,20,-40,20,30,j*.7);Tube(j%2==0?smoke2:smoke1,1,p.X+r*Math.Cos(g),p.Y+.4*r*Math.Sin(g),p.Z+r*Math.Sin(g),.020,.020,p.X+1.7*r*Math.Cos(g+.5),p.Y+.030,p.Z+1.7*r*Math.Sin(g+.5),.013,.013,p.X+1.8*r*Math.Cos(g+1.0),p.Y+.070,p.Z+1.8*r*Math.Sin(g+1.0),.002,.002);}

            Bone(hold,P(0,.600,0),new Vector3D(1,0,.7),3.2,-12,15,-14,26,.6);var core=Here();trunkSeat=core;
            Rod(silk,P(0,.594,0),P(0,.668,0),.112,.116,28);foreach(double y in new[]{.594,.668})Loop(gilt,P(0,y,0),Y1,.114,.0105,28);Rod(gilt,P(0,.632,.106),P(0,.632,.124),.036,.032,16);Egg(ruby,0,.632,.126,.018,.018,.010);foreach(int s in both)Sheet(silk,Dim(silk,.65),8,3,(u,v)=>P(.012*s+(v-.5)*(.036+.030*u)+.030*s*u,.620-.150*u,.118+.030*Math.Sin(u*2.6)+.008*Math.Sin(v*6)),.005);
            Tube(hide,1,0,.650,0,.090,.076,0,.720,.004,.112,.094,0,.810,.008,.158,.120,0,.880,.000,.146,.104,0,.925,-.004,.060,.054);foreach(int s in both){Egg(hide,.066*s,.826,.088,.072,.052,.040);Egg(hide2,.120*s,.700,.040,.014,.030,.020);for(int j=0;j<2;j++)Egg(light1,.028*s,.735-.040*j,.088-.006*j,.024,.017,.012);}
            for(int j=0;j<13;j++){double t=-1.5+j*.25;Egg(j%2==0?gilt:gilt2,.118*Math.Sin(t),.900-.062*Math.Cos(t),.058+.072*Math.Cos(t),.0125,.0125,.0125);}Rod(gilt,P(0,.822,.126),P(0,.822,.138),.026,.022,6);Egg("#3FC8B4",0,.822,.140,.013,.014,.008);
            // Open waistcoat.
            foreach(int s in both)Sheet(silk,Dim(silk,.65),12,8,(u,v)=>{double t=(.62+1.95*v)*s,y=.905-.235*u,r=.100+.070*Math.Sin(Math.Min(1.0,(y-.62)/.24)*1.75);return P(r*1.03*Math.Sin(t),y,.002+r*.80*Math.Cos(t));},.008);

            // Broad laughing face, curled moustache and jewelled turban.
            Bone(core.g,P(0,.925,0),new Vector3D(.8,.2,.8),4,-10,12,-16,24,.8);var neck=Here();Tube(hide,1,0,.900,0,.046,.044,0,.965,.012,.042,.040);Posed(neck.g,Turn(Z1,-6,P(0,.95,0)),Turn(X1,-4,P(0,.95,0)));
            const double hy=1.030,hz=.026;Tube(hide,1,0,hy-.086,hz+.010,.026,.026,0,hy-.060,hz+.006,.060,.056,0,hy-.010,hz,.078,.080,0,hy+.045,hz-.004,.074,.080,0,hy+.088,hz-.010,.040,.044);
            Egg(ink,0,hy-.044,hz+.064,.040,.024,.016);Tube(teeth,1,-.032,hy-.033,hz+.072,.0085,.006,0,hy-.036,hz+.082,.0100,.006,.032,hy-.033,hz+.072,.0085,.006);Egg("#D9566B",0,hy-.053,hz+.070,.018,.008,.008);Tube(hide,1,-.036,hy-.052,hz+.060,.007,.007,0,hy-.066,hz+.072,.009,.008,.036,hy-.052,hz+.060,.007,.007);
            Tube(hide,1,0,hy+.026,hz+.074,.011,.011,0,hy-.002,hz+.096,.017,.016,0,hy-.012,hz+.090,.014,.010);
            foreach(int s in both){Egg("#FFF6D8",.031*s,hy+.022,hz+.070,.022,.018,.012);Egg("#F2A51E",.030*s,hy+.021,hz+.079,.0115,.0130,.006);Egg(ink,.030*s,hy+.021,hz+.084,.0045,.0065,.003);Tube("#3A1712",1,.012*s,hy+.040,hz+.082,.007,.006,.036*s,hy+.054,hz+.076,.010,.008,.066*s,hy+.040,hz+.050,.003,.003);
                Tube("#3A1712",1,.002*s,hy-.018,hz+.092,.011,.010,.040*s,hy-.026,hz+.082,.013,.012,.078*s,hy-.010,hz+.062,.009,.009,.098*s,hy+.022,hz+.054,.006,.006,.084*s,hy+.040,hz+.058,.003,.003,.074*s,hy+.026,hz+.062,.0015,.0015);Egg(hide2,.052*s,hy-.012,hz+.056,.020,.014,.014);
                Edge(hide,hide2,P(.070*s,hy+.004,hz-.006),P(.136*s,hy+.050,hz-.030),new Vector3D(0,.024,0),new Vector3D(0,0,.010),.4);Loop(gilt,P(.090*s,hy-.026,hz-.004),new Vector3D(1,0,.4),.020,.0050,16);}
            foreach(int s in both)Tube(hide,1,.060*s,hy-.040,hz+.030,.018,.018,.030*s,hy-.074,hz+.050,.018,.016,0,hy-.080,hz+.056,.018,.016);
            for(int j=0;j<4;j++){double y=hy+.066+.030*j,r=.098-.016*j;Tube(j%2==0?wrap:wrap2,1,-r,y+.012,hz-.012,.023,.026,0,y-.006,hz-.012+r*.92,.026,.024,r,y+.012,hz-.012,.023,.026,0,y+.026,hz-.012-r*.92,.026,.024,-r,y+.012,hz-.012,.023,.026);}Egg(wrap,0,hy+.150,hz-.012,.052,.036,.052);Egg(wrap,0,hy+.110,hz-.012,.076,.050,.076);
            Rod(gilt,P(0,hy+.082,hz+.092),P(0,hy+.084,hz+.108),.028,.024,14);Egg(ruby,0,hy+.084,hz+.109,.017,.019,.010);foreach(int s in both)Quill(s<0?ruby:"#FF9A3C",hide2,P(.004*s,hy+.105,hz+.094),P(.034*s,hy+.250,hz+.060),.020,Z1);Quill(silk2,gilt,P(0,hy+.105,hz+.098),P(.004,hy+.275,hz+.066),.022,Z1);

            // Two open arms, each keeping a small sky in the air.
            foreach(int s in both){
                Bone(core.g,P(.150*s,.865,0),new Vector3D(1,.3*s,.5*s),4,s<0?-26:14,s<0?46:-28,14,24,s*.9);var arm=Here();Egg(hide,.166*s,.868,0,.062,.058,.058);Tube(hide,1,.165*s,.860,0,.048,.048,.225*s,.775,.030,.052,.050,.262*s,.725,.060,.036,.036,.300*s,.775,.105,.042,.040,.325*s,.850,.140,.025,.024);Loop(gilt,P(.226*s,.774,.030),new Vector3D(.055*s,-.085,.03),.053,.0100,18);Tube(gilt,1,.309*s,.802,.118,.036,.036,.321*s,.836,.133,.030,.030);
                var hp=P(.334*s,.878,.152);Hand5(hide,hp,new Vector3D(.35*s,.75,.45),new Vector3D(s<0?-1:1,.2,-.2),1.50,.25);var o=P(.352*s,.990,.180);
                Bone(arm.g,o,new Vector3D(.3,1,.2),24,60,-160,40,60,s);var orb=Here();Egg(s<0?"#FF9A3C":"#58D8F0",o.X,o.Y,o.Z,.042,.042,.042);Egg(s<0?star:"#E4FBFF",o.X-.006,o.Y+.008,o.Z+.022,.022,.022,.022);if(s<0)for(int j=0;j<10;j++){double t=j*.6283;var d=new Vector3D(Math.Cos(t),Math.Sin(t),.35*Math.Sin(j*2.0));Rod(j%2==0?"#FFD25A":"#FF7A2E",o+d*.040,o+d*(j%2==0?.082:.064),.0105,0,6);}else{Loop(gilt,o,new Vector3D(.35,1,.25),.070,.0050,28);Loop(star,o,new Vector3D(-.5,.6,.6),.058,.0035,24);Egg("#FFFFFF",o.X+.064,o.Y-.018,o.Z+.020,.011,.011,.011);}
            }
            // Loose stars caught in the smoke.
            for(int j=0;j<9;j++){double t=j*2.4,y=.420+.045*j,r=.185+.055*(j%3);if(j>5)r+=.02;Bone(hold,P(r*Math.Sin(t),y,r*Math.Cos(t)),Z1,40,60,-120,40,60,j);var m=P(r*Math.Sin(t),y,.7*r*Math.Cos(t));double k=.012+.004*(j%3);Rod(star,m-X1*k,m,0,.0035,4);Rod(star,m,m+X1*k,.0035,0,4);Rod(star,m-Y1*k,m,0,.0035,4);Rod(star,m,m+Y1*k,.0035,0,4);}
            headSeat=core;headAt=P(0,1.02,.12);chestAt=P(0,.80,.13);snout=.05;Drive(P(0,0,0),0,0,0);
        }
        // Even walk through a list of points (Catmull-Rom).
        static Point3D Spline3(Point3D[] p,double t){
            int n=p.Length-1;double f=Math.Max(0,Math.Min(.99999,t))*n;int i=(int)f;f-=i;var a0=p[Math.Max(0,i-1)];var a1=p[i];var a2=p[i+1];var a3=p[Math.Min(n,i+2)];
            Func<double,double,double,double,double> g=(w,x,y,z)=>.5*(2*x+(y-w)*f+(2*w-5*x+4*y-z)*f*f+(3*x-w-3*y+z)*f*f*f);return new Point3D(g(a0.X,a1.X,a2.X,a3.X),g(a0.Y,a1.Y,a2.Y,a3.Y),g(a0.Z,a1.Z,a2.Z,a3.Z));
        }

        void DeepDiver(){
            string copper="#C27B3E",copper2="#7E4A22",brass1="#E0B355",suit="#3F6E78",suit2="#264852",canvas="#C9A46A",canvas2="#8F6E40",glass="#8FF0E4",light1="#FFF4B8",iron="#6C7684",iron2="#434B58",sand="#CDB47E",sand2="#A08655",weed="#3F8F5A",coral="#F0705E",barn="#E6DDC8";
            var hold=Posed(root,new TranslateTransform3D(0,0,.110));var ground=Here();
            // Sea floor.
            Rod(sand2,P(0,0,0),P(0,.040,0),.335,.290,28);Rod(sand,P(0,.038,0),P(0,.050,0),.290,.250,28);Coral(coral,.235,-.070,.85,-.2);Coral("#F2A65A",-.250,-.060,.65,.3);
            for(int j=0;j<5;j++){double x=-.215+.022*j,z=.085+.018*(j%2);Bone(hold,P(x,.04,z),Z1,7,8,-8,10,10,j*.8);var q=new List<double>();double l=.120+.045*(j%3);for(int i=0;i<=6;i++){double v=i/6.0;q.AddRange(new[]{x+.018*Math.Sin(v*5+j),.035+l*v,z,.0110*(1-.85*v),.0050*(1-.85*v)});}Tube(j%2==0?weed:"#62B36F",1,q.ToArray());}
            Sit(ground);for(int j=0;j<5;j++){double t=j*1.2566+.35;Rod("#F6C95E",P(.170,.052,.185),P(.170+.050*Math.Sin(t),.050,.185+.050*Math.Cos(t)),.016,.004,8);}Egg("#F6C95E",.170,.054,.185,.016,.011,.016);

            Bone(hold,P(0,.08,0),new Vector3D(1,0,.45),2.2,-10,14,-12,20);var core=Here();trunkSeat=core;
            // Weighted boots and baggy canvas suit.
            foreach(int s in both){Point3D hip=P(.062*s,.430,0),kn=P(.098*s,.275,s<0?.066:.024),an=P(.108*s,.125,s<0?.050:-.028);
                Tube(suit,1,hip.X,hip.Y,hip.Z,.072,.072,(hip.X+kn.X)*.5+.004*s,(hip.Y+kn.Y)*.5,(hip.Z+kn.Z)*.5,.072,.070,kn.X,kn.Y,kn.Z,.058,.058,(kn.X+an.X)*.5,(kn.Y+an.Y)*.5,(kn.Z+an.Z)*.5-.004,.064,.064,an.X,an.Y,an.Z,.050,.050);for(int j=0;j<3;j++)Tube(suit2,1,an.X-.050,an.Y+.026+.022*j,an.Z+.026,.0055,.0055,an.X,an.Y+.018+.022*j,an.Z+.060,.0055,.0055,an.X+.050,an.Y+.026+.022*j,an.Z+.026,.0055,.0055);
                Egg(copper,kn.X,kn.Y,kn.Z+.038,.046,.046,.028);for(int j=0;j<4;j++){double t=j*1.5708+.785;Egg(brass1,kn.X+.034*Math.Cos(t),kn.Y+.034*Math.Sin(t),kn.Z+.056,.0065,.0065,.005);}
                Tube(copper2,.6,an.X,.062,an.Z-.045,.046,.022,an.X,.062,an.Z+.040,.054,.022,an.X+.008*s,.060,an.Z+.100,.042,.018);Tube(canvas2,1,an.X,.140,an.Z,.054,.056,an.X,.100,an.Z,.054,.058);Egg(copper,an.X+.006*s,.084,an.Z+.076,.048,.032,.046);Tube(canvas,1,an.X-.052,.104,an.Z+.020,.008,.008,an.X,.126,an.Z+.040,.008,.008,an.X+.052,.104,an.Z+.020,.008,.008);}
            Tube(suit,1,0,.415,0,.110,.092,0,.480,.004,.122,.102,0,.580,.006,.138,.110,0,.660,.000,.132,.098,0,.705,-.002,.080,.070);Tube(canvas2,1,0,.448,0,.122,.104,0,.476,0,.124,.106);Rod(brass1,P(0,.462,.102),P(0,.462,.114),.026,.024,4);foreach(int s in both)for(int j=0;j<2;j++)Tube(iron2,.3,(.060+.046*j)*s,.480,.092-.024*j,.019,.013,(.062+.048*j)*s,.425,.096-.024*j,.020,.014);
            // Copper collar with bolts, gauge and valve.
            Tube(copper,1,0,.622,.002,.148,.118,0,.650,.002,.150,.120,0,.700,.000,.122,.104,0,.728,.000,.086,.084);Loop(brass1,P(0,.732,.002),Y1,.086,.0130,28);for(int j=0;j<10;j++){double t=j*.6283+.31;Egg(brass1,.146*Math.Sin(t),.655,.118*Math.Cos(t),.0120,.0120,.0120);}
            Rod(brass1,P(.052,.575,.102),P(.052,.575,.120),.034,.032,20);Rod("#F4EFDD",P(.052,.575,.119),P(.052,.575,.123),.026,.026,20);Rod("#D6362E",P(.052,.575,.125),P(.066,.590,.125),.0035,.0020,5);foreach(int s in both)Tube(canvas,1,.110*s,.655,.050,.013,.009,.074*s,.560,.108,.013,.008,.050*s,.478,.104,.013,.008);
            // Air tanks.
            foreach(int s in both){Rod(iron,P(.052*s,.450,-.130),P(.052*s,.660,-.130),.044,.044,18);Egg(iron,.052*s,.660,-.130,.044,.034,.044);Egg(iron,.052*s,.450,-.130,.044,.026,.044);foreach(double y in new[]{.500,.620})Loop(brass1,P(.052*s,y,-.130),Y1,.045,.0065,18);Rod(brass1,P(.052*s,.690,-.130),P(.052*s,.715,-.130),.012,.012,8);}Tube(iron2,1,-.052,.712,-.130,.009,.009,.052,.712,-.130,.009,.009);

            // Spherical helmet: glowing portholes, crest fin and lamp.
            Bone(core.g,P(0,.735,0),new Vector3D(.7,.7,.3),3.2,-8,11,-14,22,.8);var head=Here();const double hy=.832,hz=.010,R=.108;Egg(copper,0,hy,hz,R,R*1.02,R);
            var fn=new Vector3D(0,-.04,1);Rod(copper2,P(0,hy-.004,hz+.082),P(0,hy-.004,hz+.106),.070,.066,28);Rod("#12343C",P(0,hy-.004,hz+.105),P(0,hy-.004,hz+.109),.058,.058,28);Loop(brass1,P(0,hy-.004,hz+.108),fn,.065,.0110,28);for(int j=0;j<8;j++){double t=j*.7854+.39;Egg(copper2,.066*Math.Cos(t),hy-.004+.066*Math.Sin(t),hz+.118,.0070,.0070,.005);}
            foreach(int s in both){Egg(glass,.023*s,hy+.004,hz+.111,.012,.017,.006);Egg("#FFFFFF",.021*s,hy+.009,hz+.116,.0045,.0060,.003);Rod(ink,P(.006*s,hy+.026,hz+.112),P(.040*s,hy+.032,hz+.111),.0050,.0040,5);
                Rod(copper2,P(.090*s,hy,hz),P(.112*s,hy,hz),.042,.040,20);Rod("#1D5561",P(.111*s,hy,hz),P(.114*s,hy,hz),.034,.034,20);Loop(brass1,P(.112*s,hy,hz),X1,.039,.0080,20);foreach(double o in new[]{-.015,.015})Rod(brass1,P(.116*s,hy-.036,hz+o),P(.116*s,hy+.036,hz+o),.0040,.0040,5);}
            foreach(double x in new[]{-.022,.022})Rod(brass1,P(x,hy-.066,hz+.116),P(x,hy+.058,hz+.116),.0042,.0042,6);
            for(int j=0;j<6;j++){double g=.70+j*.42;var o=new Vector3D(0,Math.Sin(g),Math.Cos(g));Edge(j%2==0?coral:"#D8503F",copper2,P(0,hy,hz)+o*(R*.96),P(0,hy,hz)+new Vector3D(0,Math.Sin(g+.25),Math.Cos(g+.25))*(R+.060-.006*Math.Abs(j-2)),new Vector3D(0,-Math.Cos(g),Math.Sin(g))*-.030,new Vector3D(.0075,0,0),.55);}
            Tube(iron2,1,.060,hy+.082,hz+.030,.010,.010,.088,hy+.124,hz+.040,.009,.009);Rod(brass1,P(.090,hy+.126,hz+.022),P(.090,hy+.122,hz+.070),.020,.034,16);Rod(light1,P(.090,hy+.122,hz+.069),P(.090,hy+.122,hz+.073),.029,.029,16);
            foreach(int s in both){var o=P(.038*s,.712,-.130);Tube(iron2,1,o.X,o.Y,o.Z,.012,.012,.070*s,.760,-.150,.013,.013,.082*s,.815,-.110,.013,.013,.058*s,hy-.010,hz-.080,.013,.013);}
            for(int j=0;j<6;j++){double t=2.0+j*.36;var m=P(-.098*Math.Sin(t-1.2),hy-.050+.018*(j%3),hz+.030+.040*Math.Cos(t));Egg(barn,m.X,m.Y,m.Z,.012+.003*(j%2),.011,.012);}
            // Bubbles from the exhaust.
            for(int j=0;j<7;j++){double y=hy+.050+.052*j;Bone(head.g,P(-.095,y,-.03),YAxis,30,50,-90,30,40,j*.9);Egg(j%2==0?"#BFF6F2":"#7FDDE6",-.112-.022*Math.Sin(j*1.9),y,-.030+.020*Math.Cos(j*1.7),.009+.004*(j%3),.009+.004*(j%3),.009+.004*(j%3));}

            // Trident arm.
            Bone(core.g,P(-.140,.655,0),new Vector3D(1,.2,.2),2.6,18,-30,14,22,.2);Egg(copper,-.160,.668,0,.066,.056,.062);foreach(double t in new[]{-.5,.5})Egg(brass1,-.180,.700,.040*t,.010,.010,.010);Tube(suit,1,-.158,.655,0,.050,.050,-.215,.565,.030,.052,.050,-.232,.545,.080,.044,.044);Tube(canvas2,1,-.231,.546,.074,.048,.048,-.236,.548,.122,.042,.042);Tube(brass1,1,-.235,.547,.104,.049,.049,-.236,.548,.116,.047,.047);var gp=P(-.240,.552,.160);Fist(canvas,canvas2,gp,1.20,1);
            var td=new Vector3D(.06,1,.10);td.Normalize();var tx=new Vector3D(1,-.06,0);tx.Normalize();Rod(iron2,gp-td*.440,gp+td*.360,.0125,.0125,10);foreach(double h1 in new[]{-.42,-.09,.09,.33})Rod(brass1,gp+td*h1,gp+td*(h1+.018),.018,.018,10);var tb=gp+td*.360;Tube(brass1,1,(tb-tx*.070).X,(tb-tx*.070).Y,(tb-tx*.070).Z,.011,.011,(tb-td*.012).X,(tb-td*.012).Y,(tb-td*.012).Z,.017,.017,(tb+tx*.070).X,(tb+tx*.070).Y,(tb+tx*.070).Z,.011,.011);
            for(int j=-1;j<2;j++){var o=tb+tx*(.070*j);var e=o+td*(j==0?.185:.145);Rod("#B9C6D2",o,e,.0095,.0080,8);Edge("#E3ECF2",iron,e-td*.012,e+td*.066,tx*.022,new Vector3D(0,0,.007),.25);}
            // Shield made from a ship's wheel over a hatch.
            Bone(core.g,P(.140,.655,0),new Vector3D(.4,-1,.2),2.6,12,-18,-14,20,1.0);var sh=Here();Egg(copper,.160,.668,0,.066,.056,.062);foreach(double t in new[]{-.5,.5})Egg(brass1,.180,.700,.040*t,.010,.010,.010);Tube(suit,1,.158,.655,0,.050,.050,.225,.565,.040,.050,.050,.232,.535,.110,.040,.040);
            var m0=P(.240,.500,.165);var n=new Vector3D(.30,.05,1);n.Normalize();var ex=Vector3D.CrossProduct(Y1,n);ex.Normalize();var ey=Vector3D.CrossProduct(n,ex);Rod(iron2,m0-n*.012,m0+n*.004,.142,.140,32);Rod(iron,m0+n*.003,m0+n*.016,.132,.124,32);Loop(copper,m0+n*.018,n,.108,.0140,32);Rod(copper,m0+n*.012,m0+n*.034,.034,.028,16);Egg(brass1,(m0+n*.036).X,(m0+n*.036).Y,(m0+n*.036).Z,.017,.017,.010);
            for(int j=0;j<8;j++){double t=j*.7854;var o=ex*Math.Cos(t)+ey*Math.Sin(t);Rod(brass1,m0+n*.020+o*.030,m0+n*.020+o*.108,.0085,.0085,8);Rod(copper2,m0+n*.018+o*.118,m0+n*.018+o*.168,.0100,.0135,8);var b0=m0+n*.012+(ex*Math.Cos(t+.39)+ey*Math.Sin(t+.39))*.130;Egg(brass1,b0.X,b0.Y,b0.Z,.0085,.0085,.0070);}
            for(int j=0;j<4;j++){var b0=m0+n*.020-ey*(.070+.012*(j%2))+ex*(-.055+.026*j);Egg(barn,b0.X,b0.Y,b0.Z,.013,.012,.010);}
            headSeat=core;headAt=P(0,.83,.13);chestAt=P(0,.58,.12);snout=.05;Drive(P(0,0,0),-2,4,-4);
        }
    }
}
