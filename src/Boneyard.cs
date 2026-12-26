using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #85 dead knight in rusted plate, #74 card dealer with a scythe, #101 assassin breaking out of a tunnel,
// #157 skeleton cherub with shield and bugle.
// Original designs from name, type, stats and ability, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> boneyard=new HashSet<int>{74,85,101,157};
        void Graveborn(int id){
            if(id==85)DeadKnight();else if(id==74)CardDealer();else if(id==101)TunnelKiller();else BoneCherub();
            Body();
        }
        // Skull with its own jaw. k is half its width; the face looks along +z from (x,y,z).
        void Cranium(double x,double y,double z,double k,string col,string shade,string eye,double jaw){
            var seat=Here();Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            Egg(col,x,y+.30*k,z-.12*k,k,.94*k,1.10*k);
            Tube(col,1,x,y+.42*k,z+.34*k,.86*k,.56*k,x,y+.05*k,z+.42*k,.80*k,.50*k,x,y-.28*k,z+.46*k,.58*k,.44*k,x,y-.62*k,z+.50*k,.44*k,.36*k,x,y-.74*k,z+.48*k,.36*k,.28*k);
            foreach(int s in both){
                var o=at(.37*s,.10,.84);Egg(ink,o.X,o.Y,o.Z,.27*k,.29*k,.19*k);if(eye!=null){var g=at(.35*s,.07,.99);Egg(eye,g.X,g.Y,g.Z,.105*k,.12*k,.07*k);var w=at(.35*s,.08,1.05);Egg("#FFFFFF",w.X,w.Y,w.Z,.042*k,.05*k,.03*k);}
                var b0=at(.08*s,.36,.96);var b1=at(.40*s,.50,.90);var b2=at(.76*s,.32,.62);Tube(col,1,b0.X,b0.Y,b0.Z,.10*k,.10*k,b1.X,b1.Y,b1.Z,.13*k,.12*k,b2.X,b2.Y,b2.Z,.09*k,.09*k);
                var c0=at(.24*s,-.26,.90);var c1=at(.66*s,-.22,.70);var c2=at(.92*s,-.04,.10);Tube(col,1,c0.X,c0.Y,c0.Z,.08*k,.08*k,c1.X,c1.Y,c1.Z,.13*k,.11*k,c2.X,c2.Y,c2.Z,.07*k,.07*k);
                Rod(ink,at(.09*s,-.12,.93),at(.05*s,-.34,.95),.075*k,.045*k,7);var h1=at(.62*s,-.46,.50);Egg(shade,h1.X,h1.Y,h1.Z,.12*k,.18*k,.20*k);
            }
            for(int j=0;j<8;j++){double q=(j-3.5)/3.5;var t=at(.36*q,-.76,.80-.20*q*q);Egg(teeth,t.X,t.Y,t.Z,.062*k,.120*k,.055*k);}
            Bone(seat.g,at(0,-.45,.05),X1,2.5,12,20,14,12,.4);
            var j0=at(-.62,-.50,.12);var j1=at(-.50,-1.02-jaw,.42);var j2=at(0,-1.20-jaw,.76);var j3=at(.50,-1.02-jaw,.42);var j4=at(.62,-.50,.12);
            Tube(col,1,j0.X,j0.Y,j0.Z,.10*k,.12*k,j1.X,j1.Y,j1.Z,.15*k,.15*k,j2.X,j2.Y,j2.Z,.21*k,.17*k,j3.X,j3.Y,j3.Z,.15*k,.15*k,j4.X,j4.Y,j4.Z,.10*k,.12*k);
            for(int j=0;j<7;j++){double q=(j-3)/3.0;var t=at(.33*q,-.98-jaw,.80-.20*q*q);Egg(teeth,t.X,t.Y,t.Z,.060*k,.105*k,.052*k);}
            Sit(seat);
        }
        // Long bone with knuckled ends.
        void Shank(string col,Point3D a0,Point3D b0,double r){
            var d=b0-a0;var m=a0+d*.18;var n=a0+d*.82;Tube(col,1,a0.X,a0.Y,a0.Z,r*1.25,r*1.25,m.X,m.Y,m.Z,r*.72,r*.72,n.X,n.Y,n.Z,r*.72,r*.72,b0.X,b0.Y,b0.Z,r*1.2,r*1.2);
            d.Normalize();var w=Vector3D.CrossProduct(d,Z1);if(w.Length<.05)w=X1;w.Normalize();foreach(int s in both){var p=a0+w*(r*.65*s);Egg(col,p.X,p.Y,p.Z,r,r,r);p=b0+w*(r*.6*s);Egg(col,p.X,p.Y,p.Z,r*.95,r*.95,r*.95);}
        }
        // Open ribcage with a spine, centred on x=0.
        void RibCage(string col,double low,double high,double wide,double deep1,double z,int n){
            Tube(col,1,0,low-.04,z-deep1*.55,.016,.018,0,(low+high)*.5,z-deep1*.75,.016,.018,0,high+.03,z-deep1*.45,.015,.017);
            for(int j=0;j<n;j++){double q=j/(n-1.0),y=low+(high-low)*q,r=wide*(.78+.30*Math.Sin(q*2.6+.3));foreach(int s in both)Tube(col,1,0,y+.012,z-deep1*.70,.010,.009,r*.85*s,y+.010,z-deep1*.30,.010,.0085,r*s,y-.004,z+deep1*.25,.010,.0085,r*.55*s,y-.016,z+deep1*.85,.009,.008,.010*s,y-.012,z+deep1,.007,.007);}
            Tube(col,1,0,low+.004,z+deep1,.010,.007,0,high,z+deep1*.95,.017,.009);foreach(int s in both)Tube(col,1,0,high+.012,z+deep1*.75,.010,.010,wide*1.15*s,high+.022,z,.012,.011);
        }

        void DeadKnight(){
            string iron="#767D89",iron2="#4C525D",rust="#A3602F",rust2="#7A4322",flesh1="#93A86C",flesh2="#6C8250",cloth="#7E2D2B",dirt="#5B4330",moss="#6E8F3F";flesh=flesh1;
            var hold=Posed(root,new TranslateTransform3D(0,0,.095));var ground=Here();
            Rod(dirt,P(0,0,0),P(0,.040,0),.330,.270,18);for(int j=0;j<11;j++){double t=j*.571+.2;Egg(j%3==0?"#6E5239":j%3==1?dirt:"#4A3626",.255*Math.Sin(t),.026,.235*Math.Cos(t),.056,.030+.008*(j%3),.050);}for(int j=0;j<9;j++){double t=j*.7+.1;Quill(moss,Dim(moss,.7),P(.265*Math.Sin(t),.035,.245*Math.Cos(t)),P(.290*Math.Sin(t+.1),.090+.012*(j%3),.265*Math.Cos(t+.1)),.012,Z1);}
            // The grave marker it pushed over.
            Posed(hold,Turn(Z1,-24,P(.255,.03,-.02)),Turn(YAxis,-14,P(.255,.03,-.02)));Tube("#8B8F96",.35,.255,.010,-.030,.075,.026,.255,.170,-.030,.075,.026);Tube("#8B8F96",1,.255,.165,-.030,.074,.026,.255,.215,-.030,.050,.024,.255,.232,-.030,.010,.010);Tube(iron2,1,.255,.200,-.002,.006,.004,.255,.110,-.002,.006,.004);Tube(iron2,1,.228,.172,-.002,.006,.004,.282,.172,-.002,.006,.004);

            Bone(hold,P(0,.10,0),new Vector3D(1,0,.5),2.2,-12,16,-13,20);var core=Here();trunkSeat=core;
            // Legs: one still plated, one bare to the shin bone.
            foreach(int s in both){Point3D hip=P(.070*s,.430,.005),kn=P(.108*s,.255,s<0?.075:.030),an=P(.112*s,.075,s<0?.050:-.020);
                Tube(iron2,1,hip.X,hip.Y,hip.Z,.062,.062,(hip.X+kn.X)*.5,(hip.Y+kn.Y)*.5,(hip.Z+kn.Z)*.5+.006,.060,.060,kn.X,kn.Y+.020,kn.Z,.045,.045);Tube(iron,1,hip.X+.006*s,hip.Y-.030,hip.Z+.010,.064,.062,kn.X,kn.Y+.050,kn.Z+.004,.053,.052);
                if(s<0){Tube(iron,1,kn.X,kn.Y-.010,kn.Z,.046,.046,kn.X,kn.Y-.070,kn.Z-.004,.055,.056,an.X,an.Y,an.Z,.038,.040);for(int j=0;j<3;j++)Tube(rust,1,kn.X,kn.Y-.030-.040*j,kn.Z-.002,.054-.004*j,.055-.004*j,kn.X,kn.Y-.040-.040*j,kn.Z-.003,.054-.004*j,.055-.004*j);}
                else{Shank("#D9D2B8",P(kn.X,kn.Y-.010,kn.Z),an,.019);Shank("#D9D2B8",P(kn.X+.020,kn.Y-.020,kn.Z-.012),P(an.X+.016,an.Y+.010,an.Z-.010),.011);}
                Egg(rust,kn.X,kn.Y,kn.Z+.022,.046,.044,.040);Rod(iron,P(kn.X,kn.Y,kn.Z+.052),P(kn.X,kn.Y+.004,kn.Z+.098),.018,0,8);
                Tube(s<0?iron:flesh1,1,an.X,.052,an.Z-.030,.030,.024,an.X,.056,an.Z+.020,.040,.030,an.X+.006*s,.042,an.Z+.080,.034,.018,an.X+.006*s,.036,an.Z+.104,.012,.008);}
            // Torn tabard and faulds.
            for(int j=0;j<5;j++){double q=(j-2)/2.0;Sheet(cloth,Dim(cloth,.7),6,3,(u,v)=>P(.050*q+(v-.5)*.030,.455-(.190+.040*((j*3)%4)/3.0)*u,.094-.020*q*q+.020*u+.008*Math.Sin(u*5+j)),.005);}
            foreach(int s in both)for(int j=0;j<3;j++)Tube(j%2==0?iron:rust,1,(.050+.010*j)*s,.452-.038*j,.004,.070,.092-.004*j,(.054+.010*j)*s,.418-.038*j,.006,.074,.096-.004*j);
            // Breastplate, split open over the ribs on one side.
            Tube(iron,1,0,.440,.004,.108,.086,0,.500,.008,.130,.106,0,.590,.010,.158,.126,0,.665,.004,.140,.106,0,.705,.000,.080,.070);Tube(rust,1,0,.436,.004,.114,.092,0,.456,.004,.118,.096);Rod(iron2,P(0,.455,.108),P(0,.660,.112),.010,.008,5);
            Egg(ink,.074,.570,.092,.052,.062,.044);for(int j=0;j<4;j++)Tube("#D9D2B8",1,.030,.602-.022*j,.128,.007,.006,.074,.606-.022*j,.138,.008,.007,.118,.594-.022*j,.112,.006,.006);foreach(double t in new[]{.4,1.3,2.2,3.3,4.2,5.4}){var a0=P(.074+.050*Math.Cos(t),.570+.060*Math.Sin(t),.116);Edge(iron,iron2,a0,P(.074+.074*Math.Cos(t),.570+.084*Math.Sin(t),.142),new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.013,new Vector3D(0,0,.005),.3);}
            double[] spots={-.085,.560,.104,.024,-.050,.625,.112,.018,-.110,.500,.076,.022,-.020,.500,.112,.016,.110,.480,.080,.018};for(int j=0;j<spots.Length/4;j++)Egg(j%2==0?rust:rust2,spots[4*j],spots[4*j+1],spots[4*j+2],spots[4*j+3],spots[4*j+3]*.8,.010);
            for(int j=0;j<5;j++)Egg(moss,-.130+.018*j,.672+.006*(j%2),.050+.010*j,.018,.010,.016);
            // Arrows nobody pulled out.
            double[] shot={.095,.665,.060,.62,.62,.45, -.060,.520,.110,-.50,.35,.80, .020,.690,-.020,.25,.95,-.10};for(int j=0;j<3;j++){var a0=P(shot[6*j],shot[6*j+1],shot[6*j+2]);var d=new Vector3D(shot[6*j+3],shot[6*j+4],shot[6*j+5]);d.Normalize();Rod("#A07A4B",a0-d*.020,a0+d*.150,.0060,.0060,6);var w=Vector3D.CrossProduct(d,Y1);w.Normalize();foreach(int s in both)Quill("#E8E2D0",cloth,a0+d*.105,a0+d*.158+w*(.018*s),.010,Vector3D.CrossProduct(d,w));}

            // Head: rotting face under half a helmet.
            Bone(core.g,P(0,.690,.010),new Vector3D(.7,.2,1),3.5,-8,12,-18,26,.7);var neck=Here();Posed(neck.g,Turn(Z1,9,P(0,.72,.02)),Turn(X1,6,P(0,.72,.02)));var head=Here();Tube(flesh2,1,0,.680,.006,.044,.042,0,.755,.022,.036,.036);
            const double hx=0,hy=.805,hz=.036,k=.082;Cranium(hx,hy,hz,k,flesh1,flesh2,"#FFD24A",.10);Tube("#D9D2B8",1,.052,hy-.024,hz+.052,.008,.007,.072,hy-.010,hz+.030,.007,.006);
            Tube(iron,1,0,hy+.048,hz-.008,.093,.101,0,hy+.074,hz-.012,.092,.100,0,hy+.108,hz-.016,.066,.072,0,hy+.130,hz-.018,.020,.022);Tube(rust,1,0,hy+.040,hz-.008,.097,.105,0,hy+.054,hz-.008,.098,.106);
            Tube(iron,1,-.092,hy+.040,hz-.010,.014,.060,-.094,hy-.020,hz-.008,.014,.062,-.086,hy-.080,hz+.000,.012,.050,-.076,hy-.105,hz+.006,.005,.020);Edge(iron,iron2,P(0,hy+.056,hz+.090),P(0,hy-.018,hz+.104),new Vector3D(.011,0,0),new Vector3D(0,0,.008),.7);
            Tube(bone,1,-.088,hy+.075,hz-.010,.022,.022,-.140,hy+.095,hz-.008,.018,.018,-.168,hy+.150,hz-.004,.011,.011,-.160,hy+.205,hz,.001,.001);Tube(bone,1,.088,hy+.075,hz-.010,.022,.022,.124,hy+.086,hz-.008,.019,.019);Edge(bone,"#CFC8AE",P(.122,hy+.085,hz-.008),P(.140,hy+.102,hz-.006),new Vector3D(0,.014,0),new Vector3D(0,0,.012),.2);

            // Reaching arm: mail sleeve, then dead flesh.
            Bone(core.g,P(.150,.655,.005),new Vector3D(1,-.2,.2),3.5,-10,-22,12,26,1.2);
            Tube(iron2,1,.140,.650,.004,.048,.048,.190,.585,.060,.042,.042,.205,.560,.115,.038,.038);Tube(flesh1,1,.205,.560,.110,.030,.030,.208,.572,.175,.027,.026,.205,.594,.228,.021,.019);for(int j=0;j<6;j++){double t=j*1.05;Quill(iron2,Dim(iron2,.7),P(.204+.032*Math.Cos(t),.558+.032*Math.Sin(t),.108),P(.206+.036*Math.Cos(t),.560+.036*Math.Sin(t),.150),.014,new Vector3D(Math.Cos(t),Math.Sin(t),0));}
            Hand5(flesh1,P(.205,.602,.250),new Vector3D(0,.15,1),new Vector3D(1,0,0),1.45,.45);Egg(iron,.168,.668,.004,.066,.050,.062);Tube(rust,1,.176,.640,.006,.068,.066,.180,.626,.008,.069,.067);
            // Sword arm and a notched greatsword.
            Bone(core.g,P(-.150,.655,.005),new Vector3D(1,.35,.25),3,-34,78,16,24,.2);
            Tube(iron2,1,-.140,.650,.004,.050,.050,-.215,.570,.030,.044,.044,-.225,.530,.050,.040,.040);Tube(iron,1,-.222,.540,.045,.047,.047,-.232,.500,.110,.044,.044,-.235,.505,.160,.034,.034);Tube(rust,1,-.224,.530,.062,.050,.050,-.226,.524,.076,.050,.050);
            Egg(iron,-.172,.672,.002,.080,.060,.074);Tube(rust,1,-.184,.640,.004,.082,.076,-.190,.624,.006,.083,.077);foreach(double t in new[]{-.6,.1,.8})Rod(iron2,P(-.172+.050*Math.Sin(t)-.020,.715,.010+.040*t),P(-.172+.080*Math.Sin(t)-.045,.785,.010+.060*t),.016,0,7);
            var g0=P(-.238,.505,.185);var sd=new Vector3D(-.30,.92,.20);sd.Normalize();var sw=Vector3D.CrossProduct(sd,Z1);sw.Normalize();Egg(iron,g0.X,g0.Y,g0.Z,.034,.034,.032);
            Rod("#4A2C20",g0-sd*.090,g0+sd*.050,.013,.013,9);Egg(rust,(g0-sd*.098).X,(g0-sd*.098).Y,(g0-sd*.098).Z,.021,.021,.021);Edge(iron,iron2,g0+sd*.052-sw*.085,g0+sd*.052+sw*.085,sd*.014,new Vector3D(0,0,.014),.9);Edge("#A9B0BC",iron2,g0+sd*.056,g0+sd*.480,sw*.034,new Vector3D(0,0,.009),.86);
            for(int j=0;j<4;j++){var n0=g0+sd*(.130+.075*j)+sw*(.034*((j%2)*2-1));Egg(j%2==0?rust:rust2,n0.X,n0.Y,n0.Z,.011,.016,.010);}for(int j=0;j<3;j++){var n0=g0+sd*(.170+.090*j);Egg(rust,n0.X,n0.Y,n0.Z+.007,.012,.026,.004);}
            headSeat=core;headAt=P(0,.80,.10);chestAt=P(0,.58,.13);snout=.05;Drive(P(0,0,0),-2,5,-5);
        }

        // Playing card with a coloured pip on each side.
        void Pasteboard(Point3D m,Vector3D up,Vector3D face,double k,string back,int pip){
            up.Normalize();var w=Vector3D.CrossProduct(up,face);w.Normalize();face=Vector3D.CrossProduct(w,up);
            Sheet("#F6EEDB",back,1,1,(u,v)=>m+w*((u-.5)*.070*k)+up*((v-.5)*.104*k),.003);string[] ink1={"#C2323F","#2A2438","#D79A2B","#3B6FB5"};string col=ink1[pip%4];
            foreach(int s in both){var c0=m+face*(.0025*s);if(pip%2==0)Rod(col,c0,c0+face*(.0022*s),.020*k,.018*k,4);else{var q=new List<double>();for(int i=0;i<=8;i++){double t=.6+i*.63;var p=c0+w*(.015*k*Math.Cos(t))+up*(.015*k*Math.Sin(t))+face*(.0010*s);double r=.0062*k*Math.Sin(Math.PI*(i+.6)/9.2);q.AddRange(new[]{p.X,p.Y,p.Z,r,r});}Tube(col,1,q.ToArray());}}
        }
        void CardDealer(){
            string coat="#23202F",lining="#A02336",vest="#6B1A2B",ivory="#EFE6CC",shade="#B9AD8C",gilt="#E0B24A",wood="#3A2A2E",blade="#C9D3E2";
            var hold=Posed(root,new TranslateTransform3D(0,0,.120));var ground=Here();
            Rod("#1E3B33",P(0,0,0),P(0,.022,0),.320,.300,40);var rail=new List<double>();for(int i=0;i<=40;i++){double t=i*.15708;rail.AddRange(new[]{.308*Math.Sin(t),.018,.308*Math.Cos(t),.0120,.0120});}Tube(gilt,1,rail.ToArray());for(int j=0;j<9;j++){double t=j*.698+.2,r=.225+.030*(j%2);Pasteboard(P(r*Math.Sin(t),.030+.003*(j%3),r*Math.Cos(t)),new Vector3D(Math.Sin(t*2.3),0,Math.Cos(t*2.3)),Y1,.95,lining,j);}

            Bone(hold,P(0,.03,0),new Vector3D(1,0,.4),2.0,-9,13,-11,18);var core=Here();trunkSeat=core;
            foreach(int s in both){Tube("#4A465C",1,.040*s,.440,.005,.040,.040,.050*s,.260,.012,.030,.030,.052*s,.070,.010,.026,.026);for(int j=0;j<3;j++)Tube("#6D688A",1,(.036+.012*j)*s,.420,.043-.006*j,.0028,.0028,(.046+.008*j)*s,.080,.036-.004*j,.0028,.0028);Tube("#17141F",1,.052*s,.050,-.012,.028,.026,.054*s,.044,.040,.030,.022,.062*s,.036,.100,.018,.012,.068*s,.052,.140,.004,.004);Egg(gilt,.056*s,.062,.054,.013,.008,.010);}
            // Tail coat, open in front, with a red lining.
            Func<double,double,Point3D> tail=(t,v)=>{double r=.090+.026*Math.Cos(v*3.6+.4)+.125*v*v+.012*Math.Sin(t*8)*v;return P(r*Math.Sin(t),.660-(.575-.13*Math.Pow(Math.Cos(t*.5),2))*v,.004+r*.82*Math.Cos(t));};
            Sheet(coat,lining,20,64,(u,v)=>tail(6.28319-(.30+.42*v)-u*(6.28319-2*(.30+.42*v)),v),.007);foreach(int s in both){var q=new List<double>();for(int i=0;i<=10;i++){double v=i/10.0;var p=tail(s>0?.30+.42*v:6.28319-(.30+.42*v),v);q.AddRange(new[]{p.X,p.Y,p.Z,.0060,.0060});}Tube(gilt,1,q.ToArray());}
            // Waistcoat with card pips, watch chain and cravat.
            Tube(vest,1,0,.405,.006,.070,.060,0,.480,.010,.078,.070,0,.580,.010,.092,.078,0,.650,.004,.060,.054);foreach(int s in both)for(int j=0;j<3;j++)Rod(j%2==0?gilt:ivory,P(.030*s,.470+.050*j,.079+.004*j),P(.030*s,.470+.050*j,.086+.004*j),.014,.013,4);for(int j=0;j<4;j++)Egg(gilt,0,.440+.042*j,.079+.003*j,.0065,.0065,.005);Path(gilt,.0040,.0040,0,.482,.086,.026,.452,.088,.058,.458,.078,.070,.480,.066);
            foreach(int s in both)Sheet(coat,Dim(coat,1.5),6,3,(u,v)=>P(s*(.022+.046*v+.012*u),.655-.150*u,.066+.018*Math.Sin(u*2.4)-.022*v),.006);Egg(ivory,0,.648,.066,.022,.017,.016);foreach(int s in both)Quill(ivory,shade,P(0,.648,.076),P(.040*s,.624,.082),.017,Z1);Quill(ivory,shade,P(0,.645,.076),P(.004,.582,.094),.020,Z1);Egg("#C2323F",0,.648,.084,.008,.008,.006);

            // Skull under a tall hat with a card tucked in the band.
            Bone(core.g,P(0,.670,.005),new Vector3D(.7,0,1),3.2,-8,10,-16,24,.8);var neck=Here();Tube(shade,1,0,.640,.000,.020,.020,0,.735,.010,.018,.018);for(int j=0;j<3;j++)Tube(ivory,1,0,.676+.018*j,.004,.024,.024,0,.684+.018*j,.006,.024,.024);Posed(neck.g,Turn(Z1,-7,P(0,.72,.02)),Turn(YAxis,6,P(0,.72,.02)));
            const double hy=.795,hz=.026,k=.080;Cranium(0,hy,hz,k,ivory,shade,"#FF4B5E",.02);
            Posed(neck.g,Turn(Z1,-13,P(0,hy+.060,hz)),Turn(X1,-6,P(0,hy+.060,hz)));Tube("#1B1826",1,0,hy+.066,hz-.008,.128,.126,0,hy+.076,hz-.008,.134,.132,0,hy+.080,hz-.008,.090,.090);foreach(int s in both)Tube("#1B1826",1,.112*s,hy+.074,hz-.080,.014,.012,.142*s,hy+.092,hz-.008,.014,.014,.112*s,hy+.074,hz+.064,.014,.012);Tube("#1B1826",1,0,hy+.074,hz-.008,.078,.078,0,hy+.190,hz-.012,.080,.080,0,hy+.236,hz-.014,.091,.090,0,hy+.242,hz-.014,.086,.085);Tube(lining,1,0,hy+.082,hz-.008,.082,.082,0,hy+.110,hz-.009,.081,.081);
            Pasteboard(P(.045,hy+.135,hz+.072),new Vector3D(.35,1,0),new Vector3D(.5,0,1),.85,lining,2);

            // Scythe.
            Bone(core.g,P(-.092,.625,.004),new Vector3D(1,.45,.35),2.4,-26,56,12,20,.2);const double sx=-.262,sz=.120;
            Sleeve(coat,gilt,P(-.080,.628,.002),P(-.190,.520,.030),P(-.238,.560,.098),.036,.036);Hand5(ivory,P(sx+.006,.580,sz-.004),new Vector3D(-.3,.1,.9),new Vector3D(0,1,0),1.15,1);
            Tube(wood,1,sx+.020,.040,sz+.020,.012,.012,sx-.012,.300,sz+.010,.014,.014,sx+.004,.600,sz,.0135,.0135,sx-.004,.900,sz-.010,.0145,.0145,sx+.004,1.080,sz-.014,.013,.013);foreach(double y in new[]{.10,.50,.68,1.00})Tube(gilt,1,sx,y,sz-.004,.019,.019,sx,y+.014,sz-.004,.019,.019);
            Func<double,double,Point3D> edge=(u,v)=>{double t=u*1.95,R=.330;double x=sx-.010-R*Math.Sin(t)*.98,y=1.045+.105*Math.Sin(t*1.5)-.250*Math.Pow(u,2.3);double w=.092*Math.Pow(1-u,.55)*(1-.10*u);return P(x+.25*w*v,y-w*v+.004,sz-.014+.010*u);};
            Sheet(blade,"#8E9AB0",8,30,(u,v)=>edge(v,u),.009);var spine=new List<double>();for(int i=0;i<=14;i++){var p=edge(i/14.0,0);double r=.0110*(1-.85*i/14.0);spine.AddRange(new[]{p.X,p.Y,p.Z,r,r});}Tube("#5B6478",1,spine.ToArray());Egg(gilt,sx+.004,1.030,sz-.012,.028,.034,.024);Egg("#FF4B5E",sx+.004,1.030,sz+.012,.013,.016,.008);

            // Fan of cards in the other hand.
            Bone(core.g,P(.092,.625,.004),new Vector3D(.6,-.3,1),3.4,14,-24,10,18,1.1);Sleeve(coat,gilt,P(.080,.628,.002),P(.175,.525,.050),P(.212,.560,.120),.036,.036);var hp=P(.226,.582,.146);Hand5(ivory,hp,new Vector3D(.15,.85,.35),new Vector3D(-1,.1,.2),1.15,.9);
            for(int j=0;j<5;j++){double q=(j-2)*.36;var d=new Vector3D(Math.Sin(q)+.12,Math.Cos(q),.06);d.Normalize();Pasteboard(hp+d*.088+new Vector3D(0,0,.004*j-.002),d,new Vector3D(-.10,0,1),1.12,lining,j);}
            // Cards dealt into the air behind the fan.
            for(int j=0;j<6;j++){double q=j/5.0,x=.300-.030*q+.035*Math.Sin(q*6),y=.260+.560*q+(q>.4?.14:0);if(j==2)continue;Bone(hold,P(x,y,.06),new Vector3D(.5,1,.2),14,24,-70,20,40,j*.9);Pasteboard(P(x+.030*(j%2),y,.050+.040*Math.Cos(j*2.0)),new Vector3D(Math.Sin(j*1.7),.9,.2),new Vector3D(.5*Math.Cos(j*1.3),.25,1),.92,lining,j+1);}
            headSeat=core;headAt=P(0,.80,.10);chestAt=P(0,.56,.10);snout=.05;Drive(P(0,0,0),-2,4,-5);
        }

        void TunnelKiller(){
            string wrap="#2E3550",wrap2="#1C2136",sash="#D8583A",ivory="#EDE4CB",shade="#B5A988",dirt="#6A4C34",dirt2="#4B3524",rock="#7C746E",leather="#6B4630",blade="#BFCBDD";fabric.Add(wrap);
            var hold=Posed(root,new TranslateTransform3D(0,0,.120));var ground=Here();
            // Burst ground: raised rim, dark shaft, cracked slabs and flying clods.
            Rod(dirt2,P(0,0,0),P(0,.020,0),.345,.330,26);Rod("#0E0B10",P(0,.018,0),P(0,.050,0),.185,.180,26);
            for(int j=0;j<16;j++){double t=j*.3927,r=.225+.018*((j*5)%3);Egg(j%3==0?dirt2:dirt,r*Math.Sin(t),.040+.010*(j%2),r*Math.Cos(t),.062,.040+.012*((j*3)%4)/3.0,.056);}
            for(int j=0;j<9;j++){double t=j*.698+.25;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var a0=P(0,.045,0)+o*.215;var d=o*.55+Y1*(.70+.2*(j%2));d.Normalize();Edge(rock,"#565052",a0,a0+d*(.095+.030*(j%3)),new Vector3D(o.Z,0,-o.X)*(.040-.006*(j%3)),o*.013,.72);}
            for(int j=0;j<13;j++){double t=j*2.4,r=.215+.085*((j*7)%5)/4.0,y=.170+.300*((j*3)%8)/8.0;Bone(hold,P(r*Math.Sin(t),y,r*Math.Cos(t)),new Vector3D(.5,1,.3),20,-40,70,30,50,j);double k0=.011+.005*(j%3);Egg(j%2==0?dirt:rock,r*Math.Sin(t),y,r*Math.Cos(t),k0,k0*.8,k0);}

            // Everything above the waist lunges out of the hole.
            Bone(hold,P(0,.08,0),new Vector3D(1,.15,.35),2.8,-17,20,-20,40);var body=Here();Posed(body.g,Turn(X1,9,P(0,.10,0)),Turn(Z1,-6,P(0,.10,0)));var core=Here();trunkSeat=core;
            for(int j=0;j<14;j++){double t=j*.4488;var o=new Vector3D(Math.Sin(t),0,.85*Math.Cos(t));Quill(j%2==0?wrap:wrap2,wrap2,P(0,.300,0)+o*.085,P(0,.070+.020*(j%3),0)+o*.155,.045,o);}
            Tube(sash,1,0,.292,.000,.090,.074,0,.330,.000,.092,.076);Tube(sash,1,.060,.310,.062,.018,.012,.085,.230,.110,.022,.008,.075,.160,.140,.016,.004);
            Tube(wrap,1,0,.320,.000,.080,.066,0,.400,.000,.092,.076,0,.490,.000,.115,.088,0,.545,.000,.098,.076,0,.575,.000,.048,.046);RibCage(ivory,.385,.500,.098,.090,.004,4);
            foreach(int s in both)Sheet(wrap,wrap2,10,5,(u,v)=>P(s*(.118-.150*u+.040*(v-.5)),.560-.215*u+.020*(v-.5),.052+.056*Math.Sin(u*2.6)+.004*s),.007);
            for(int j=0;j<4;j++){var p=P(.070-.036*j,.500-.046*j,.112);Rod(steel,p-new Vector3D(.010,.020,-.004),p+new Vector3D(.012,.034,.004),.0065,0,6);Egg(leather,p.X-.006,p.Y-.012,p.Z,.013,.012,.010);}

            // Skull in a wrapped hood; the lower face is masked.
            Bone(core.g,P(0,.570,.010),new Vector3D(1,.6,.2),3.0,-10,10,-18,24,.7);var neck=Here();Posed(neck.g,Turn(X1,-8,P(0,.62,.02)),Turn(YAxis,-7,P(0,.62,.02)));var head=Here();Tube(wrap2,1,0,.555,.004,.040,.040,0,.630,.016,.038,.038);
            const double hy=.690,hz=.040,k=.084;Cranium(0,hy,hz,k,ivory,shade,"#FF3B30",0);
            Func<double,double,Point3D> cowl=(u,v)=>{double open=.86+.10*Math.Sin(v*3.1),t=6.28319-open-u*(6.28319-2*open),lat=.03+2.30*v,r=.112*Math.Pow(Math.Sin(Math.Min(3.0,lat+.12)),.75);return P(r*Math.Sin(t),hy+.022+.112*Math.Cos(lat)+.014*Math.Pow(1-v,3),hz-.012+r*Math.Cos(t)*1.05);};Sheet(wrap,wrap2,14,40,(u,v)=>cowl(v,u),.008);foreach(int s in both){var q=new List<double>();for(int i=0;i<=9;i++){var p=cowl(s>0?.99:.01,i/9.0);q.AddRange(new[]{p.X,p.Y,p.Z,.010,.010});}Tube(wrap,1,q.ToArray());}
            Tube(sash,1,0,hy+.054,hz+.002,.091,.096,0,hy+.074,hz-.004,.089,.094);Rod(steel,P(0,hy+.064,hz+.096),P(0,hy+.064,hz+.104),.026,.024,4);
            Tube(wrap,1,0,hy-.118,hz+.020,.060,.056,0,hy-.080,hz+.026,.076,.072,0,hy-.044,hz+.024,.080,.072,0,hy-.034,hz+.020,.074,.066);for(int j=0;j<3;j++)Tube(wrap2,1,-.074,hy-.048-.022*j,hz+.034,.004,.004,0,hy-.056-.022*j,hz+.099-.004*j,.004,.004,.074,hy-.048-.022*j,hz+.034,.004,.004);
            foreach(int s in both){Bone(head.g,P(.050,hy+.062,hz-.090),YAxis,14,18,-40,18,20,s);Sheet(sash,Dim(sash,.7),3,14,(u,v)=>P(.050+.230*v,hy+.062+.034*s*v+(u-.5)*(.024+.014*v)+.018*Math.Sin(v*7+s),hz-.075+.020*Math.Sin(v*6+s)*v),.004);}

            // One hand hauls on the rim, the other has a curved knife raised.
            Bone(core.g,P(-.105,.535,.004),new Vector3D(1,0,.5),2,8,-10,10,20,.4);Egg(leather,-.118,.545,.004,.050,.042,.050);Shank(ivory,P(-.122,.530,.010),P(-.225,.400,.070),.019);Shank(ivory,P(-.225,.400,.070),P(-.235,.215,.160),.015);Shank(ivory,P(-.212,.395,.078),P(-.220,.220,.166),.010);Tube(leather,1,-.232,.335,.102,.032,.032,-.236,.235,.150,.026,.026);foreach(double q in new[]{.31,.27})Tube(sash,1,-.233,q+.006,.102+(.335-q)*.48,.032,.032,-.233,q-.006,.108+(.335-q)*.48,.032,.032);
            Hand5(ivory,P(-.238,.180,.180),new Vector3D(-.1,-.75,.65),new Vector3D(1,0,0),1.45,.35);
            Bone(core.g,P(.105,.535,.004),new Vector3D(1,-.45,.35),3,-38,92,14,26,1.0);Egg(leather,.118,.545,.004,.050,.042,.050);Shank(ivory,P(.122,.535,.006),P(.235,.590,.030),.019);Shank(ivory,P(.235,.590,.030),P(.262,.760,.100),.015);Shank(ivory,P(.222,.594,.036),P(.248,.758,.106),.010);Tube(leather,1,.240,.625,.046,.031,.031,.258,.725,.086,.026,.026);foreach(double q in new[]{.655,.695})Tube(sash,1,.246,q-.006,.030+(q-.59)*.42+.014,.031,.031,.248,q+.006,.034+(q-.59)*.42+.014,.031,.031);
            var kp=P(.264,.795,.118);Hand5(ivory,kp,new Vector3D(-.5,.2,.85),new Vector3D(.35,1,0),1.35,1);Rod(leather,kp-new Vector3D(.022,.070,0),kp+new Vector3D(.018,.056,0),.013,.013,9);Egg(gold,kp.X-.024,kp.Y-.076,kp.Z,.017,.017,.017);Rod(gold,kp+new Vector3D(.018,.056,0),kp+new Vector3D(.021,.066,0),.030,.030,12);
            Func<double,double,Point3D> hook=(u,v)=>{double w=.046*Math.Pow(Math.Max(0,1-u),.6),x=kp.X+.020+.070*u-.235*u*u,y=kp.Y+.066+.250*u-.040*u*u;var n=new Vector3D(.24-.04*u,-(.07-.47*u),0);n.Normalize();return P(x,y,kp.Z)+n*((v-.35)*w);};Sheet(blade,"#8793A8",18,5,(u,v)=>hook(v,u),.009);Sheet(blade,"#8793A8",18,5,(u,v)=>hook(v,1-u),.009);
            // Second knife sheathed on the back.
            Sit(core);Rod(leather,P(-.075,.350,-.080),P(-.150,.585,-.070),.017,.020,9);Rod(wrap2,P(-.150,.585,-.070),P(-.178,.670,-.066),.012,.012,9);Egg(gold,-.182,.682,-.066,.016,.016,.016);
            headSeat=core;headAt=P(0,.69,.12);chestAt=P(0,.45,.10);snout=.05;Drive(P(0,0,0),0,0,0);
        }

        void BoneCherub(){
            string ivory="#F1EAD6",shade="#C2B797",feather="#FDFBF4",feather2="#C9D7EA",gilt="#E8BC4E",cloth="#4F7FC4",cloth2="#2F5490",marble="#C9CCD6",marble2="#9A9FAF",red="#C6433E";
            var hold=Posed(root,new TranslateTransform3D(0,0,.105));var ground=Here();
            // Stump of a fluted column.
            Rod(marble2,P(0,0,0),P(0,.045,0),.270,.262,4);Rod(marble,P(0,.043,0),P(0,.072,0),.215,.205,28);Rod(marble2,P(0,.070,0),P(0,.215,0),.166,.158,28);for(int j=0;j<16;j++){double t=j*.3927;Rod(marble,P(.164*Math.Sin(t),.074,.164*Math.Cos(t)),P(.157*Math.Sin(t),.214,.157*Math.Cos(t)),.021,.020,8);}Rod(marble,P(0,.212,0),P(0,.232,0),.185,.180,28);
            foreach(int s in both)Egg(marble,.255*s,.030,.150,.036,.030,.032);for(int j=0;j<6;j++)Quill(j%2==0?"#6E9A4B":"#547F3A","#3F6330",P(-.150+.012*j,.210-.030*j,.115+.004*j),P(-.185+.018*j,.180-.032*j,.150),.018,Z1);

            Bone(hold,P(0,.24,0),new Vector3D(1,0,.5),3,-10,14,-13,20);var core=Here();trunkSeat=core;
            // Short legs, open ribs, a pleated skirt and a sash.
            foreach(int s in both){Point3D hip=P(.034*s,.385,.004),kn=P(.050*s,.315,s>0?.050:.018),an=P(.052*s,.248,s>0?.030:-.008);Shank(ivory,hip,kn,.013);Shank(ivory,kn,an,.011);Tube(ivory,1,an.X,.240,an.Z-.014,.014,.010,an.X,.242,an.Z+.022,.019,.012,an.X+.004*s,.238,an.Z+.052,.014,.008);Tube(gilt,1,an.X,.258,an.Z,.017,.017,an.X,.268,an.Z,.017,.017);}
            for(int j=0;j<18;j++){double t=j*.34907;var o=new Vector3D(Math.Sin(t),0,.85*Math.Cos(t));Quill(j%2==0?feather:cloth,j%2==0?feather2:cloth2,P(0,.420,0)+o*.048,P(0,.335,0)+o*.085,.022,o);}Tube(gilt,1,0,.410,0,.053,.046,0,.426,0,.053,.046);Egg(red,0,.418,.047,.013,.013,.008);
            RibCage(ivory,.448,.535,.070,.058,.002,4);Egg("#FFD66B",0,.495,.004,.026,.030,.022);

            // Large skull and a halo.
            Bone(core.g,P(0,.560,.005),new Vector3D(.6,.2,1),4,-9,10,-18,24,.7);var neck=Here();Posed(neck.g,Turn(Z1,6,P(0,.60,.01)),Turn(YAxis,6,P(0,.60,.01)));var head=Here();Tube(ivory,1,0,.545,.000,.013,.013,0,.610,.008,.013,.013);
            const double hy=.715,hz=.026,k=.112;Cranium(0,hy,hz,k,ivory,shade,"#59B8FF",-.02);foreach(int s in both)Egg("#EFA7A0",.074*s,hy-.040,hz+.070,.020,.013,.010);
            for(int j=0;j<3;j++)Tube(gilt,1,.004*(j-1),hy+.130,hz-.010+.010*j,.012,.012,.030*(j-1),hy+.165,hz+.012*j-.012,.009,.009,.044*(j-1)+.008,hy+.158,hz+.022+.008*j,.002,.002);
            Bone(head.g,P(0,hy+.21,hz),new Vector3D(1,0,.6),7,10,-12,20,60,.2);Posed(Here().g,Turn(X1,12,P(0,hy+.215,hz-.010)),Turn(Z1,-8,P(0,hy+.215,hz-.010)));var halo=new List<double>();for(int i=0;i<=28;i++){double t=i*.224400;halo.AddRange(new[]{.100*Math.Sin(t),hy+.215,hz-.010+.100*Math.Cos(t),.0115,.0095});}Tube("#FFD66B",1,halo.ToArray());

            // Wings: finger bones dressed in white feathers.
            foreach(int s in both){
                Point3D a0=P(.030*s,.520,-.045),b0=P(.165*s,.640,-.060),c0=P(.330*s,.690,-.035);var f=new Vector3D(0,.05,1);Bone(core.g,a0,new Vector3D(.1,.4*s,1),8*s,28*s,-34*s,16*s,-40*s,.2);Shank(ivory,a0,b0,.014);Shank(ivory,b0,c0,.012);
                for(int j=0;j<11;j++){double t=j/10.0;var p=t<.45?a0+(b0-a0)*(.25+.75*t/.45):b0+(c0-b0)*((t-.45)/.55);double g=-1.62+1.45*t*t;var d=new Vector3D(s*Math.Cos(g),Math.Sin(g),0);double l=.130+.120*t;Quill(feather,feather2,p+f*-.006,p+d*l+f*-.012,.030,f);Quill(j%2==0?feather2:feather,feather2,p+f*.006,p+d*(l*.55)+f*.008,.026,f);}
            }

            // Shield nearly as big as the bearer.
            Bone(core.g,P(-.080,.545,.010),new Vector3D(.3,1,.3),2.5,12,-26,-14,20,1);Shank(ivory,P(-.080,.545,.010),P(-.145,.470,.060),.012);Shank(ivory,P(-.145,.470,.060),P(-.150,.455,.135),.011);
            var m=P(-.165,.430,.165);var n=new Vector3D(-.25,.06,1);n.Normalize();var ex=Vector3D.CrossProduct(Y1,n);ex.Normalize();var ey=Vector3D.CrossProduct(n,ex);Func<double,double,double,Point3D> at=(x,y,o)=>m+ex*x+ey*y+n*(o+.030*(1-(x*x+y*y)/.0196));
            Rod(gilt,m-n*.010,m+n*.006,.150,.148,36);Sheet(cloth,cloth2,8,40,(u,v)=>{double t=-u*6.28319,r=.136*v;return at(r*Math.Sin(t),r*Math.Cos(t),.004);},.005);var rim=new List<double>();for(int i=0;i<=32;i++){double t=i*.19635;var p=m+ex*(.142*Math.Sin(t))+ey*(.142*Math.Cos(t))+n*.006;rim.AddRange(new[]{p.X,p.Y,p.Z,.0125,.0125});}Tube(gilt,1,rim.ToArray());
            for(int j=0;j<8;j++){double t=j*.7854;var p=m+ex*(.142*Math.Sin(t))+ey*(.142*Math.Cos(t))+n*.018;Egg(ivory,p.X,p.Y,p.Z,.009,.009,.009);}
            foreach(int s in both)for(int j=0;j<4;j++){double g=.95-.42*j,l=.092-.012*j;var p=at(.020*s,-.012-.008*j,.010);var e=at(s*(.020+l*Math.Cos(g)),-.012-.008*j+l*Math.Sin(g),.010);Quill(feather,feather2,p,e,.015,n);}{var p=at(0,.004,.012);Egg("#FFD66B",p.X,p.Y,p.Z,.026,.030,.016);var q=at(0,-.052,.012);Edge(gilt,Dim(gilt,.7),at(0,-.020,.014),at(0,-.105,.010),ex*.012,n*.008,.4);}

            // Bugle raised to rally the other warriors.
            Bone(core.g,P(.080,.545,.010),new Vector3D(1,.1,-.4),3,16,-22,12,22,.4);Shank(ivory,P(.080,.545,.010),P(.175,.500,.055),.012);Shank(ivory,P(.175,.500,.055),P(.190,.615,.130),.011);var bp=P(.192,.640,.145);Hand5(ivory,bp,new Vector3D(-.55,.3,.75),new Vector3D(.5,.1,-.3),1.05,.95);
            var a1=P(.085,.625,.165);var bd=new Vector3D(.80,.30,.40);bd.Normalize();Rod(gilt,a1,a1+bd*.012,.013,.008,10);Tube(gilt,1,(a1+bd*.010).X,(a1+bd*.010).Y,(a1+bd*.010).Z,.007,.007,(a1+bd*.150).X,(a1+bd*.150).Y,(a1+bd*.150).Z,.010,.010,(a1+bd*.225).X,(a1+bd*.225).Y,(a1+bd*.225).Z,.018,.018);Rod(gilt,a1+bd*.222,a1+bd*.275,.018,.052,20);Rod("#8A5E1E",a1+bd*.274,a1+bd*.277,.044,.043,20);
            Bone(Here().g,a1+bd*.12,bd,10,16,-24,14,14,.5);Sheet(red,cloth2,6,8,(u,v)=>{var p=a1+bd*(.075+.110*v);return P(p.X+.012*Math.Sin(u*4),p.Y-.010-(.125-.030*Math.Abs(v-.5)*2)*u,p.Z+.012*Math.Sin(u*5+v*2));},.004);
            headSeat=core;headAt=P(.29,.72,.20);chestAt=P(0,.50,.08);snout=.05;Drive(P(0,0,0),0,0,0);
        }
    }
}
