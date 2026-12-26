using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #177 old dragon-keeper sheltering a hatchling and a nest, #90 wind spirit on a whirlwind.
// Original designs from name, type, stats and ability, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        // Open hand. d runs along the fingers, side across the palm.
        void Hand5(string color,Point3D p,Vector3D d,Vector3D side,double k,double curl){
            d.Normalize();side.Normalize();var up=Vector3D.CrossProduct(d,side);Egg(color,p.X,p.Y,p.Z,.023*k,.019*k,.023*k);
            for(int j=0;j<5;j++){bool thumb=j==4;double q=thumb?-2.3:j-1.5,l=thumb?.7:1;var a0=p+side*(.0105*q*k)+d*(thumb?0:.010*k);var b0=a0+d*(.026*l*k)+side*((thumb?-.010:.002*q)*k)+up*(.010*curl*k);var c0=b0+d*(.022*l*k*(1-.7*curl))+up*(.024*curl*k)+side*(.001*q*k);Tube(color,1,a0.X,a0.Y,a0.Z,.0088*k,.0088*k,b0.X,b0.Y,b0.Z,.0078*k,.0078*k,c0.X,c0.Y,c0.Z,.0058*k,.0058*k);}
        }

        void DragonKeeper(){
            string robe="#7A2338",robe2="#561528",trim="#E0B65A",scale="#B9803F",scale2="#8C5A2A",tan="#D9A57C",silver="#D3D8E2",grey="#A9B1C2",cape="#2C4A5E",cape2="#1C3040",green="#4FA35B",pale="#E9DFA6",stone="#6E6C7C",twig="#7B5A38";flesh=tan;
            var hold=Posed(root,new TranslateTransform3D(0,0,.140));var ground=Here();
            Rod(stone,P(0,0,0),P(0,.030,0),.345,.320,11);for(int j=0;j<7;j++){double t=j*.9+.2;Egg(j%2==0?"#7D7B8C":"#5C5A6A",.265*Math.Sin(t),.022,.245*Math.Cos(t),.060,.026+.006*(j%3),.050);}

            Bone(hold,P(0,.03,.02),new Vector3D(1,0,.2),1.3,-7,9,-9,14);var core=Here();trunkSeat=core;
            Func<double,double,double,Point3D> drape=(t,v,o)=>{double r=.093+.020*Math.Cos(v*5.2)+.128*v*v+.013*Math.Sin(t*11)*v+o;return P(r*Math.Sin(t),.660-.625*v,.020+r*.88*Math.Cos(t));};
            Sheet(robe,robe2,18,88,(u,v)=>drape(-u*6.28319,v,0),.006);Sheet(trim,trim,2,88,(u,v)=>drape(-u*6.28319,.945+.045*v,.004),.004);
            // Stole down the front with small dragon scales, and a belt.
            foreach(int s in both){Sheet(robe2,robe2,14,5,(u,v)=>drape(s*(.16+.30*u),.10+.80*v,.010),.005);var q=new List<double>();for(int i=0;i<=9;i++){var p=drape(.47*s,.10+.089*i,.012);q.AddRange(new[]{p.X,p.Y,p.Z,.0050,.0050});}Tube(trim,1,q.ToArray());for(int j=0;j<6;j++){var p=drape(.31*s,.40+.095*j,.018);Quill(j%2==0?trim:scale,scale2,p+Y1*.020,p-Y1*.022,.014,Z1);}}
            var belt=new List<double>();for(int i=0;i<=24;i++){var p=drape(i*.2618,.335,.007);belt.AddRange(new[]{p.X,p.Y,p.Z,.0125,.0125});}Tube(scale2,1,belt.ToArray());var bk=drape(0,.335,.014);Egg(gold,bk.X,bk.Y,bk.Z,.030,.026,.012);Egg("#FF8A3A",bk.X,bk.Y,bk.Z+.010,.013,.013,.007);
            // Bronze scale mantle.
            Tube(scale2,1,0,.560,.015,.128,.106,0,.620,.012,.112,.094,0,.668,.012,.058,.055);
            for(int row=0;row<4;row++)for(int j=0;j<16;j++){double t=(j+(row%2)*.5)*.3927,y=.585+.026*row,r=.133-.018*row;var o=new Vector3D(Math.Sin(t),0,.84*Math.Cos(t));var a0=P(0,y+.018,.014)+o*(r-.020);Quill((j+row)%3==0?trim:scale,scale2,a0,a0+o*.026-Y1*.056,.026,o);}
            Tube(cape,1,0,.655,.010,.066,.060,0,.690,.006,.058,.054,0,.708,.000,.046,.044);

            // Head: weathered face, silver hair, long braided beard and a plain circlet.
            Bone(core.g,P(0,.690,.015),new Vector3D(1,.5,0),2,-9,9,-14,20,.8);var neck=Here();Posed(neck.g,Turn(YAxis,10,P(0,.70,.02)),Turn(X1,4,P(0,.70,.02)));var head=Here();const double hy=.800,hz=.040,hk=.62;
            Tube(tan,1,0,.670,.018,.034,.034,0,.740,.024,.031,.031);Visage(0,hy,hz,hk,tan,"#9C5A4A","#E8A33A",silver,false,1.0);HairCap("#A9B1C2",0,hy,hz,hk);
            foreach(int s in both){Tube(silver,1,.018*s,hy+.040,hz+.086,.008,.007,.044*s,hy+.044,hz+.076,.011,.008,.072*s,hy+.030,hz+.050,.004,.004);
                Tube(silver,1,.008*s,hy-.038,hz+.094,.010,.008,.034*s,hy-.050,hz+.084,.012,.009,.056*s,hy-.090,hz+.070,.007,.006,.050*s,hy-.125,hz+.072,.001,.001);
                for(int j=0;j<3;j++)Tube(j==1?grey:silver,1,(.062+.006*j)*s,hy+.040-.020*j,hz-.030,.022,.024,(.084+.006*j)*s,hy-.050,hz-.040-.010*j,.021,.022,(.080+.012*j)*s,hy-.140,hz-.020-.014*j,.013,.013,(.092+.012*j)*s,hy-.190,hz-.010,.002,.002);}
            for(int j=0;j<7;j++){double q=(j-3)/3.0;Tube(j%2==0?silver:grey,1,.058*q,hy-.062+.022*q*q,hz+.074-.022*q*q,.017,.015,.044*q,hy-.115,hz+.084-.016*q*q,.017,.015,.020*q,hy-.175,hz+.092,.012,.012);}
            for(int j=0;j<6;j++)Egg(j%2==0?silver:grey,.006*((j%2)*2-1),hy-.180-.022*j,hz+.094+.002*j,.021-.0015*j,.016,.017);Tube(gold,1,0,hy-.306,hz+.104,.013,.013,0,hy-.318,hz+.104,.013,.013);Egg(silver,0,hy-.332,hz+.104,.011,.020,.010);
            var ring=new List<double>();for(int i=0;i<=20;i++){double t=i*.31416;ring.AddRange(new[]{.081*Math.Sin(t),hy+.062+.008*Math.Cos(t),hz-.006+.084*Math.Cos(t),.0070,.0070});}Tube(gold,1,ring.ToArray());Egg("#FF8A3A",0,hy+.070,hz+.084,.012,.015,.008);

            // Cape spread like a wing over the hatchling. The ribs run out from the raised hand.
            Bone(core.g,P(.095,.630,.010),new Vector3D(.3,.3,1),2.4,12,-9,8,-16,.5);var wing=Here();
            Func<double,double,Point3D> veil=(u,v)=>P(-.150+.545*u+.060*v*(u-.25),.660+.035*Math.Sin(u*2.6)-(.560-.115*u-.050*Math.Abs(Math.Sin(u*12.5664)))*v,-.085+.170*u*u-.050*Math.Sin(v*3.1)+.010*Math.Sin(u*25)*v);
            Sheet(cape,cape2,40,20,(u,v)=>veil(v,u),.006);for(int j=0;j<5;j++){double u=.25*j;var q=new List<double>();for(int i=0;i<=8;i++){var p=veil(u,i/8.0);double r=.0110-.0065*i/8.0;q.AddRange(new[]{p.X,p.Y,p.Z+.006,r,r});}Tube(scale,1,q.ToArray());var e=veil(u,1);Rod(bone,e,e+new Vector3D(.006*(j-2),-.034,.006),.0080,0,7);}
            var top=new List<double>();for(int i=0;i<=10;i++){var p=veil(i/10.0,0);top.AddRange(new[]{p.X,p.Y,p.Z+.004,.0105,.0105});}Tube(scale,1,top.ToArray());
            Sleeve(robe,trim,P(.090,.630,.012),P(.200,.615,.080),P(.310,.665,.115),.040,.043);Hand5(tan,P(.342,.682,.126),new Vector3D(.80,.10,.55),new Vector3D(-.5,0,.8),1.15,.25);

            // Staff: its head is a small bronze dragon.
            Bone(core.g,P(-.100,.625,.015),new Vector3D(1,.1,.3),1.6,12,-15,8,18,.2);var arm=Here();const double sx=-.250,sz=.150;
            Sleeve(robe,trim,P(-.092,.625,.012),P(-.200,.500,.050),P(-.243,.560,.122),.040,.043);Hand5(tan,P(sx+.004,.585,sz-.008),new Vector3D(-.4,.1,.9),new Vector3D(0,1,0),1.15,1);
            Tube(twig,1,sx,.035,sz,.013,.013,sx+.006,.300,sz,.0145,.0145,sx,.560,sz,.0135,.0135,sx,.800,sz,.0150,.0150);foreach(double y in new[]{.05,.47,.70,.79})Tube(gold,1,sx,y,sz,.019,.019,sx,y+.014,sz,.019,.019);
            Tube(scale,1,sx,.800,sz,.018,.018,sx,.860,sz-.030,.021,.022,sx,.920,sz-.028,.022,.024,sx,.955,sz+.010,.023,.024);for(int j=0;j<5;j++)Rod(gold,P(sx,.835+.026*j,sz-.044+.004*j*j*.6),P(sx,.850+.030*j,sz-.082+.004*j*j),.0085,0,6);
            DrakeHead(sx,.965,sz+.040,.62,scale,trim,bone,"#FF6A2A",false);

            // Hatchling sitting under the cape.
            Bone(hold,P(.215,.05,.150),new Vector3D(.3,0,1),3,-6,8,-10,22,1.1);var pup=Here();
            Tube(green,1,.215,.028,.130,.056,.060,.215,.080,.135,.066,.068,.213,.140,.140,.050,.050,.208,.190,.150,.030,.032,.205,.235,.158,.028,.030);for(int j=0;j<6;j++)Tube(pale,1,.213-.001*j,.052+.024*j,.186-.001*j*j,.034-.0035*j,.018,.213-.001*j,.066+.024*j,.186-.001*j*j,.032-.0035*j,.018);
            foreach(int s in both){Egg(green,.215+.052*s,.050,.165,.034,.034,.046);Egg(green,.215+.056*s,.030,.205,.022,.015,.030);for(int j=0;j<3;j++)Rod(bone,P(.215+(.056+.012*(j-1))*s,.026,.226),P(.215+(.056+.014*(j-1))*s,.020,.246),.006,0,6);Tube(green,1,.215+.036*s,.140,.170,.013,.013,.215+.050*s,.112,.196,.010,.010,.215+.040*s,.094,.214,.008,.008);
                Bone(pup.g,P(.213+.030*s,.150,.105),new Vector3D(0,.4,1),10*s,30*s,-34*s,14*s,10*s,s);Sheet("#F0A650",green,5,8,(u,v)=>P(.213+s*(.030+.115*v),.160+.070*v-(.075-.030*Math.Abs(Math.Sin(v*6)))*u,.100-.035*v),.005);Tube(green,1,.213+.030*s,.155,.105,.009,.009,.213+.090*s,.205,.082,.008,.008,.213+.146*s,.232,.066,.002,.002);Sit(pup);}
            Tube(green,1,.230,.040,.080,.034,.030,.300,.034,.060,.024,.022,.340,.034,.120,.016,.015,.330,.036,.180,.010,.010,.300,.050,.205,.002,.002);
            Bone(pup.g,P(.205,.225,.150),new Vector3D(.5,1,0),9,-14,12,-14,14,.4);DrakeHead(.204,.262,.172,.60,green,pale,"#F3E6C2","#FFC83A",true);

            // Nest with three eggs, one hatching.
            Sit(ground);const double nx=-.045,nz=.245;for(int j=0;j<26;j++){double t=j*.2417*2.6,r=.098+.010*(j%3),y=.040+.008*(j%4);var a0=P(nx+r*Math.Sin(t),y,nz+r*.72*Math.Cos(t));var b0=P(nx+(r+.012)*Math.Sin(t+.75),y+.010*((j%2)*2-1),nz+(r+.012)*.72*Math.Cos(t+.75));Rod(j%3==0?"#9A7446":twig,a0,b0,.0075,.0055,6);}Rod("#5E432A",P(nx,.028,nz),P(nx,.046,nz),.095,.090,16);
            string[] shell={"#8FB7D9","#E7C46F"};for(int j=0;j<2;j++){double x=nx-.050+.104*j,z=nz-.010;Egg(shell[j],x,.086,z,.040,.052,.040);for(int i=0;i<7;i++){double t=i*.9-1.6,y=.075+.010*(i%4);Egg(Dim(shell[j],.68),x+.0375*Math.Sin(t),y,z+.0375*Math.Cos(t),.0065,.0080,.0065);}}
            double ex=nx+.006,ez=nz+.034;Sheet("#D98A8F","#F6E3DC",8,28,(u,v)=>{double t=-u*6.28319,y=-.046+(.052+.014*Math.Sin(t*7))*v,r=.040*Math.Sqrt(Math.Max(.01,1-y*y/.0024));return P(ex+r*Math.Sin(t),.088+y,ez+r*Math.Cos(t));},.004);
            Bone(hold,P(ex,.08,ez),new Vector3D(.4,1,0),16,10,-10,10,8,2);Tube("#E2703F",1,ex,.070,ez,.022,.022,ex,.104,ez,.020,.020);DrakeHead(ex,.122,ez+.004,.40,"#E2703F",pale,bone,"#3A2A60",true);
            headSeat=arm;headAt=P(sx,.950,sz+.12);chestAt=P(0,.52,.12);snout=.05;Drive(P(0,0,0),0,0,0);
        }

        void WindSpirit(){
            string air="#F2FBFC",mist="#A9DDE4",teal="#4FA9BF",deep="#2B6F8C",skin2="#CFE9EE",silk="#F0B84A",silk2="#D9862F",leaf="#7FB24A",gown="#F4F1E4";flesh=skin2;
            var hold=Posed(root,new TranslateTransform3D(0,0,.185));
            // Whirlwind from the waist down: currents of air twisted into a funnel with a thin foot.
            Func<double,double> girth=h=>h<.72?.016+.150*Math.Pow(h/.72,1.25):.166-.092*Math.Pow((h-.72)/.28,1.3);Func<double,double> swayx=h=>.045*Math.Sin(h*6.0)*(1-h),swayz=h=>.030*Math.Sin(h*5.0+1)*(1-h);
            Bone(hold,P(0,.02,0),YAxis,32,-50,110,30,60);var solid=new List<double>();for(int i=0;i<=12;i++){double h1=i/12.0,r=girth(h1)*.90;solid.AddRange(new[]{swayx(h1),.004+.490*h1,swayz(h1),r,r});}Tube(deep,1,solid.ToArray());
            string[] band={air,teal,mist,air,teal,mist};for(int k=0;k<6;k++){double ph=k*1.0472;var q=new List<double>();for(int i=0;i<=34;i++){double h1=i/34.0,t=ph+7.4*Math.Pow(h1,.8),r=girth(h1),w=(k%3==0?.026:.020)*(.30+1.0*Math.Sin(Math.Min(1,h1*1.05)*2.6));q.AddRange(new[]{swayx(h1)+r*Math.Sin(t),.006+.482*h1,swayz(h1)+r*Math.Cos(t),w,w});}Tube(band[k],1,q.ToArray());}
            // Wisps thrown off the widest part.
            for(int k=0;k<5;k++){double t=k*1.2566+.4,y=.300+.045*(k%3);var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var w=new Vector3D(o.Z,0,-o.X);var a0=P(0,y,0)+o*.160;var b0=a0+w*.070+o*.030+Y1*.012;var c0=a0+w*.125+o*.030+Y1*.040;var e=a0+w*.140+o*.012+Y1*.070;Tube(k%2==0?air:mist,1,a0.X,a0.Y,a0.Z,.024,.024,b0.X,b0.Y,b0.Z,.018,.018,c0.X,c0.Y,c0.Z,.010,.010,e.X,e.Y,e.Z,.001,.001);}
            // Loose curls of wind and leaves going round it.
            Bone(hold,P(0,.2,0),YAxis,46,-70,150,40,80,.6);for(int k=0;k<3;k++){double ph=k*2.0944,y0=.060+.120*k,R=.300-.020*k;var q=new List<double>();for(int i=0;i<=14;i++){double v=i/14.0,t=ph+v*2.9,r=.0075*Math.Sin(3.14159*Math.Min(.97,v+.03));q.AddRange(new[]{(R-.05*v)*Math.Sin(t),y0+.060*v,(R-.05*v)*.72*Math.Cos(t),r+.001,r+.001});}Tube(k==1?mist:air,1,q.ToArray());}
            for(int j=0;j<8;j++){double t=j*2.4,y=.070+.052*j,R=.255+.020*(j%3);var p=P(R*Math.Sin(t),y,R*.72*Math.Cos(t));var d=new Vector3D(Math.Cos(t),.35*((j%2)*2-1),-Math.Sin(t));Quill(j%3==0?silk:leaf,j%3==0?silk2:"#547F33",p-d*.024,p+d*.028,.017,new Vector3D(Math.Sin(t),.6,Math.Cos(t)));}

            Bone(hold,P(0,.46,0),new Vector3D(1,.2,.45),3.6,-13,18,-16,22);var core=Here();trunkSeat=core;
            // Wrapped gown, crossed at the front, with a sash.
            Tube(gown,1,0,.455,.000,.086,.080,0,.500,.002,.071,.062,0,.560,.006,.079,.064,0,.620,.004,.088,.062,0,.656,.000,.054,.046);
            foreach(int s in both){Sheet(s>0?mist:gown,teal,5,12,(u,v)=>P(s*(.070-.110*v+.020*(u-.5)),.645-.140*v+.036*(u-.5),.040+.036*Math.Sin(v*3.0)+.004*(s+1)),.005);Tube(teal,1,.074*s,.652,.030,.0055,.0055,.030*s,.602,.073,.0055,.0055,-.034*s,.520,.066,.0055,.0055);}
            Tube(silk,1,0,.488,.002,.078,.069,0,.512,.002,.076,.067);Egg(silk2,0,.500,.074,.020,.018,.012);
            for(int j=0;j<2;j++){int s=j;Bone(core.g,P(0,.500,.075),new Vector3D(.3,0,1),9,20,-30,14,14,j*.9);Sheet(silk,silk2,3,14,(u,v)=>P(.010+(.150+.050*s)*v+.012*Math.Sin(v*7+s),.500-(.120+.080*s)*v+(u-.5)*(.020+.026*v),.080+.030*Math.Sin(v*6+s*2)*v),.004);}

            // Calm face, hair blown out to one side.
            Bone(core.g,P(0,.670,.004),new Vector3D(1,.6,.2),2.8,-10,12,-18,22,.9);var neck=Here();Posed(neck.g,Turn(Z1,-6,P(0,.68,0)),Turn(YAxis,-8,P(0,.68,0)));var head=Here();const double hy=.782,hz=.022,hk=.60;
            Tube(skin2,1,0,.640,.004,.027,.027,0,.722,.012,.025,.025);Visage(0,hy,hz,hk,skin2,"#5E93A8","#F2B63C",deep,true,.96);HairCap(teal,0,hy,hz,hk);
            for(int j=0;j<11;j++){
                double q=j/10.0,y=hy+.092-.120*q,z=hz-.030-.050*Math.Sin(q*3.1),lift=.120-.170*q,l=.215+.070*Math.Sin(q*3.1+.5),w=.024-.004*Math.Abs(q-.4);string col=j%3==0?air:j%3==1?mist:teal;
                Bone(head.g,P(.040,y,z),new Vector3D(.1,1,.5),7,16,-26,14,16,j*.45);Tube(col,1,.010,y,z,w,w,.075,y+.012,z-.010,w*1.05,w,.075+l*.45,y+lift*.35+.022,z-.018,w*.86,w*.8,.075+l*.80,y+lift*.70-.014,z-.006,w*.58,w*.55,.075+l,y+lift+.010,z+.010,w*.28,w*.28,.075+l*.98,y+lift+.040,z+.014,.001,.001);
            }
            Sit(head);var ringq=new List<double>();for(int i=0;i<=20;i++){double t=i*.31416;ringq.AddRange(new[]{.077*Math.Sin(t),hy+.058+.008*Math.Cos(t),hz-.006+.081*Math.Cos(t),.0058,.0058});}Tube(gold,1,ringq.ToArray());
            var curl=new List<double>();for(int i=0;i<=16;i++){double t=i*.55,r=.026*(1-i/17.0);curl.AddRange(new[]{r*Math.Cos(t),hy+.086+r*Math.Sin(t),hz+.083,.0042,.0042});}Tube(gold,1,curl.ToArray());
            foreach(int s in both){Tube(gold,1,.070*s,hy-.030,hz+.008,.004,.004,.071*s,hy-.052,hz+.010,.004,.004);Egg(teal,.071*s,hy-.064,hz+.010,.008,.013,.008);}

            // Arms hold a long silk that fills like a sail overhead.
            foreach(int s in both){
                Bone(core.g,P(.080*s,.635,.002),new Vector3D(.9,.1,.4*s),5,s>0?-26:-20,s>0?46:40,16,24,s>0?.2:.7);var hp=P(.248*s,.800,.090);
                Tube(skin2,1,.074*s,.634,.002,.026,.026,.118*s,.640,.018,.023,.023,.172*s,.660,.040,.020,.020,.215*s,.735,.068,.017,.017,.244*s,.788,.086,.013,.013);
                Tube(gown,1,.070*s,.636,.002,.034,.034,.110*s,.640,.014,.036,.036,.136*s,.646,.022,.042,.042);Tube(gold,1,.228*s,.760,.077,.019,.019,.236*s,.774,.081,.018,.018);
                Hand5(skin2,hp,new Vector3D(.35*s,.75,.35),new Vector3D(-1*s,.3,0),1.05,.55);
                Sheet(silk,silk2,5,24,(u,v)=>P(s*(.262+.105*v+.034*Math.Sin(v*7+s)),.800-.390*v+.014*Math.Sin(u*3),.086-.050*v+(u-.5)*(.030+.080*v)+.026*Math.Sin(v*8+s)*v),.004);
                Sheet(silk,silk2,4,24,(u,v)=>P(s*(.262+.105*v+.034*Math.Sin(v*7+s))+(u-.5)*(.024+.055*v),.800-.390*v,.086-.050*v+.026*Math.Sin(v*8+s)*v),.004);
            }
            Bone(core.g,P(0,.80,.05),X1,4,-18,24,10,16,.5);
            Func<double,double,Point3D> sail=(u,v)=>{double a0=3.14159*(1-v),r=1+(u-.05)*.42*Math.Sin(v*3.14159);return P(-.250*Math.Cos(3.14159*v)*r,.800+.245*Math.Pow(Math.Sin(a0),.72)*r+.012*Math.Sin(v*19)*u,.086-.110*Math.Sin(a0)-.055*u*Math.Sin(a0)+.014*Math.Sin(v*15+u*3)*Math.Sin(a0));};
            Sheet(silk,silk2,10,60,sail,.005);foreach(double u0 in new[]{0.0,1.0}){var q=new List<double>();for(int i=0;i<=24;i++){var p=sail(u0,i/24.0);q.AddRange(new[]{p.X,p.Y,p.Z,.0065,.0065});}Tube(gown,1,q.ToArray());}
            headSeat=core;headAt=P(0,.80,.12);chestAt=P(0,.58,.10);snout=.05;Drive(P(0,0,0),0,0,0);
        }
    }
}
