using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #27 skeleton war-drummer, #358 giant risen from a graveyard, #360 skeleton rebuilding itself,
// #336 cartoon imp with a rocket tube.
// Original designs from name, type, stats and ability, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> barrow=new HashSet<int>{27,336,358,360};
        void Barrowborn(int id){
            if(id==27)WarDrummer();else if(id==358)GraveGiant();else if(id==360)SelfBuilder();else RocketImp();
            Body();
        }
        void Loop(string col,Point3D m,Vector3D n,double r,double thick,int count=24){
            n.Normalize();var e1=Vector3D.CrossProduct(Math.Abs(n.Y)>.9?X1:Y1,n);e1.Normalize();var e2=Vector3D.CrossProduct(n,e1);var q=new List<double>();
            for(int i=0;i<=count;i++){double t=i*6.28319/count;var p=m+e1*(r*Math.Sin(t))+e2*(r*Math.Cos(t));q.AddRange(new[]{p.X,p.Y,p.Z,thick,thick});}Tube(col,1,q.ToArray());
        }

        void WarDrummer(){
            string ivory="#E9E0C6",shade="#B8AC8A",leather="#7A4A2C",dark="#4A2C1E",red="#9E2F2B",iron="#7D8592",iron2="#525966",hide="#E6D3AC",rope="#D8C294",flag="#5B2F86",glow1="#B06CFF",dirt="#5A4636";
            var hold=Posed(root,new TranslateTransform3D(0,0,.110));var ground=Here();
            Rod(dirt,P(0,0,0),P(0,.044,0),.325,.285,22);for(int j=0;j<8;j++){double t=j*.785+.3;Egg(j%2==0?"#6C5644":"#49382B",.260*Math.Sin(t),.022,.240*Math.Cos(t),.050,.022,.044);}
            // Leavings of an old battle.
            Rod(leather,P(-.300,.040,.060),P(-.110,.050,.255),.0085,.0085,7);Edge(iron,iron2,P(-.110,.050,.255),P(-.055,.052,.310),new Vector3D(.012,0,-.012),new Vector3D(0,.006,0),.35);
            Posed(hold,Turn(X1,-64,P(.215,.05,.150)),Turn(YAxis,24,P(.215,.05,.150)));Rod(red,P(.215,.05,.142),P(.215,.05,.154),.082,.080,22);Loop(iron,P(.215,.05,.154),Z1,.080,.0085);Egg(iron,.215,.05,.158,.022,.022,.016);

            Bone(hold,P(0,.05,0),new Vector3D(1,0,.4),2.0,-7,10,-13,18);var core=Here();trunkSeat=core;
            foreach(int s in both){Point3D hip=P(.046*s,.430,0),kn=P(.080*s,.262,s<0?.060:.026),an=P(.086*s,.075,s<0?.040:-.030);Shank(ivory,hip,kn,.020);Shank(ivory,kn,an,.017);Shank(ivory,P(kn.X+.020*s,kn.Y-.020,kn.Z-.008),P(an.X+.015*s,an.Y+.020,an.Z-.006),.010);
                Tube(leather,1,an.X,.130,an.Z,.030,.031,an.X,.070,an.Z,.029,.031,an.X,.050,an.Z+.030,.031,.026,an.X+.006*s,.042,an.Z+.085,.024,.014);foreach(double y in new[]{.092,.122})Tube(dark,1,an.X,y,an.Z,.033,.034,an.X,y+.008,an.Z,.033,.034);}
            Egg(ivory,0,.445,0,.066,.040,.042);foreach(int s in both)Egg(ivory,.046*s,.455,.006,.040,.036,.026);
            for(int j=0;j<14;j++){double t=j*.4488;var o=new Vector3D(Math.Sin(t),0,.84*Math.Cos(t));Quill(j%2==0?red:leather,dark,P(0,.480,0)+o*.066,P(0,.330+.014*(j%3),0)+o*.112,.026,o);}Tube(leather,1,0,.462,0,.076,.064,0,.486,0,.074,.062);
            RibCage(ivory,.515,.660,.096,.080,.002,6);foreach(int s in both){Path(leather,.0115,.0070,.075*s,.700,-.030,.080*s,.700,.050,.090*s,.560,.110,.100*s,.440,.160);}

            // Drum slung in front, struck by a pair of thigh bones.
            var dm=P(0,.415,.215);var dn=new Vector3D(0,.80,.60);dn.Normalize();Rod(leather,dm-dn*.075,dm,.112,.134,28);Rod(leather,dm,dm+dn*.075,.134,.122,28);Rod(hide,dm+dn*.074,dm+dn*.084,.121,.118,28);foreach(int s in both)Loop(iron,dm+dn*(.074*s),dn,s>0?.124:.115,.0095);
            var e1=X1;var e2=Vector3D.CrossProduct(dn,e1);e2.Normalize();for(int j=0;j<14;j++){double t=j*.4488,t2=t+.2244;var a0=dm+dn*.066+e1*(.128*Math.Sin(t))+e2*(.128*Math.Cos(t));var b0=dm+e1*(.139*Math.Sin(t2))+e2*(.139*Math.Cos(t2));var c0=dm-dn*.066+e1*(.118*Math.Sin(t))+e2*(.118*Math.Cos(t));var b1=dm+e1*(.139*Math.Sin(t2-.4488))+e2*(.139*Math.Cos(t2-.4488));Rod(rope,a0,b0,.0040,.0040,5);Rod(rope,b0,c0,.0040,.0040,5);Rod(rope,a0,b1,.0040,.0040,5);Rod(rope,b1,c0,.0040,.0040,5);}
            for(int j=0;j<3;j++)Loop(j==2?glow1:Dim(glow1,.75),dm+dn*.086,dn,.030+.032*j,.0035);

            // War banner strapped to the spine.
            Rod(dark,P(.030,.440,-.060),P(.085,1.150,-.085),.0120,.0105,9);Rod(dark,P(-.070,1.075,-.072),P(.235,1.095,-.072),.0085,.0085,8);Edge(iron,iron2,P(.084,1.140,-.085),P(.092,1.235,-.088),new Vector3D(.020,0,0),new Vector3D(0,0,.007),.3);
            Bone(core.g,P(.085,1.085,-.072),X1,4,14,-20,12,16,.8);Sheet(flag,Dim(flag,1.5),14,16,(u,v)=>P(-.062+.290*v+.010*Math.Sin(u*5),1.076+.018*v-(.270+.050*Math.Abs(Math.Sin(v*9.4)))*u,-.066+.022*Math.Sin(v*5+u*3)*u),.005);
            // A bone hand on the cloth.
            for(int j=0;j<4;j++)Rod(ivory,P(.125+.018*j,.955,-.034),P(.110+.028*j,1.025-.006*Math.Abs(j-1.5),-.040),.0070,.0050,7);Egg(ivory,.152,.940,-.034,.034,.024,.010);Rod(ivory,P(.125,.937,-.034),P(.095,.965,-.034),.0070,.0050,7);

            // Head in a dented iron hat with a horsehair crest.
            Bone(core.g,P(0,.690,.002),new Vector3D(1,.3,.3),4.5,-14,14,-16,24,.4);var neck=Here();Tube(shade,1,0,.660,-.020,.017,.017,0,.750,.006,.016,.016);for(int j=0;j<3;j++)Tube(ivory,1,0,.692+.019*j,-.010+.005*j,.023,.023,0,.700+.019*j,-.008+.005*j,.023,.023);
            Posed(neck.g,Turn(Z1,-5,P(0,.74,.02)),Turn(X1,5,P(0,.74,.02)));const double hy=.815,hz=.022,k=.080;Cranium(0,hy,hz,k,ivory,shade,glow1,.10);
            Tube(iron,1,0,hy+.050,hz-.008,.090,.096,0,hy+.084,hz-.012,.086,.092,0,hy+.118,hz-.014,.058,.062,0,hy+.134,hz-.014,.016,.018);Loop(iron2,P(0,hy+.048,hz-.008),Y1,.100,.0115);Egg(iron2,.052,hy+.092,hz+.048,.018,.016,.010);
            foreach(int s in both)Tube(iron,1,.088*s,hy+.040,hz+.000,.010,.030,.090*s,hy-.020,hz+.004,.010,.030,.074*s,hy-.070,hz+.020,.008,.016);for(int j=0;j<9;j++){double q=j/8.0,g=-.75+2.6*q;var d=new Vector3D(0,Math.Cos(g),-Math.Sin(g)*.95);var a0=P(0,hy+.050,hz-.012)+d*.080;Quill(j%2==0?red:Dim(red,.75),dark,a0,a0+d*.066+new Vector3D(0,0,-.016),.022,X1);}

            Bone(core.g,P(-.120,.668,.002),new Vector3D(1,.2,.4),7,-26,62,12,22,.0);Egg(leather,-.128,.676,.002,.046,.036,.044);Shank(ivory,P(-.124,.664,.002),P(-.225,.590,.045),.018);Shank(ivory,P(-.225,.590,.045),P(-.240,.745,.110),.014);Shank(ivory,P(-.212,.596,.052),P(-.226,.742,.116),.010);var h0=P(-.238,.780,.126);Hand5(ivory,h0,new Vector3D(.3,.3,.9),new Vector3D(-.2,1,0),1.2,1);Shank("#FBF4E0",h0-new Vector3D(.040,.060,0),P(-.128,.945,.150),.016);
            Bone(core.g,P(.120,.668,.002),new Vector3D(1,-.2,-.4),9,10,-26,12,22,1.57);Egg(leather,.128,.676,.002,.046,.036,.044);Shank(ivory,P(.124,.664,.002),P(.222,.560,.055),.018);Shank(ivory,P(.222,.560,.055),P(.172,.575,.190),.014);var h1=P(.158,.582,.222);Hand5(ivory,h1,new Vector3D(-.5,.2,.8),new Vector3D(.4,1,0),1.2,1);Shank("#FBF4E0",h1+new Vector3D(.055,.040,-.020),P(.030,.512,.282),.016);
            headSeat=core;headAt=P(0,.50,.28);chestAt=P(0,.60,.10);snout=.05;Drive(P(0,0,0),0,0,0);
        }

        void GraveGiant(){
            string soil="#5D4937",soil2="#463627",moss="#6F8B3E",stone="#8E929B",stone2="#6A6E78",ivory="#DDD3B6",horn="#C2A878",horn2="#6B5636",iron="#3C404A",ember="#FF8A2E",ember2="#FFD27A";
            var hold=Posed(root,new TranslateTransform3D(0,0,.105));var ground=Here();
            Rod(soil2,P(0,0,0),P(0,.022,0),.360,.340,24);for(int j=0;j<14;j++){double t=j*.4488+.2,r=.285+.025*(j%3);Egg(j%3==0?stone2:j%3==1?soil:soil2,r*Math.Sin(t),.030,r*.92*Math.Cos(t),.050+.010*(j%2),.034,.046);}

            Bone(hold,P(0,.16,0),new Vector3D(1,0,.25),1.6,-11,17,-9,16);var core=Here();trunkSeat=core;
            foreach(int s in both){Tube(soil,1,.100*s,.300,-.040,.100,.100,.150*s,.190,.030,.090,.088,.155*s,.090,.020,.072,.074,.160*s,.030,.040,.082,.090);for(int j=0;j<3;j++)Egg(stone2,(.115+.045*j)*s,.032,.120-.006*j*j,.024,.022,.030);Egg(stone,.170*s,.205,.100,.050,.044,.034);}
            // Barrel of packed earth with ribs showing through and an ember for a heart.
            Tube(soil,1,0,.260,-.030,.170,.140,0,.380,-.010,.215,.175,0,.530,.000,.260,.205,0,.660,-.030,.235,.190,0,.755,-.075,.130,.120,0,.790,-.090,.030,.030);
            for(int j=0;j<16;j++){double t=j*2.4,y=.330+.026*j,r=.245*Math.Sqrt(Math.Max(.1,1-Math.Pow((y-.52)/.30,2)));Egg(j%4==0?moss:j%2==0?soil2:"#6E5743",r*Math.Sin(t),y,-.015+r*.80*Math.Cos(t),.056,.040,.048);}
            Egg(ink,0,.385,.142,.094,.084,.050);Egg(ember,0,.385,.166,.044,.050,.034);Egg(ember2,0,.380,.190,.022,.028,.018);foreach(int s in both)for(int j=0;j<3;j++)Tube(ivory,1,.150*s,.455-.052*j,.115,.017,.015,.095*s,.440-.052*j,.196,.016,.014,.022*s,.424-.050*j,.214,.010,.009);
            for(int j=0;j<5;j++){double q=(j-2)/2.0;Tube(horn2,1,.090*q,.735,.085,.011,.011,.135*q,.660,.172,.010,.010,.150*q+.012,.560,.202-.030*q*q,.008,.008,.185*q-.010,.480,.180-.030*q*q,.003,.003);}
            // The cemetery it carries: headstones, railing and a dead tree.
            double[] slab={-.130,.700,-.060,24,1.0, .120,.715,-.070,-20,1.12, .010,.755,-.110,4,1.25, -.215,.600,-.050,52,.80, .220,.585,-.050,-54,.78};
            for(int j=0;j<slab.Length/5;j++){double x=slab[5*j],y=slab[5*j+1],z=slab[5*j+2],k0=slab[5*j+4];Posed(core.g,Turn(Z1,slab[5*j+3],P(x,y,z)),Turn(X1,-12,P(x,y,z)));if(j==2){Tube(stone,.35,x,y-.02,z,.018,.016,x,y+.190*k0,z,.016,.014);Tube(stone,.35,x-.055*k0,y+.125*k0,z,.015,.013,x+.055*k0,y+.125*k0,z,.015,.013);}
                else{Tube(j%2==0?stone:"#9BA0A8",.35,x,y-.02,z,.050*k0,.019,x,y+.085*k0,z,.050*k0,.019);Tube(j%2==0?stone:"#9BA0A8",1,x,y+.080*k0,z,.050*k0,.019,x,y+.118*k0,z,.036*k0,.018,x,y+.134*k0,z,.008,.008);for(int i=0;i<2;i++)Tube(stone2,1,x-.026*k0,y+(.075-.024*i)*k0,z+.020,.0035,.003,x+.026*k0,y+(.075-.024*i)*k0,z+.020,.0035,.003);}
                Egg(moss,x+.020,y+.010,z+.018,.032,.016,.018);}
            Sit(core);for(int j=0;j<5;j++){double q=(j-2)/2.0;var a0=P(.165+.030*q,.690-.012*j,.030-.030*j);Rod(iron,a0,a0+new Vector3D(.030,.105,0),.0055,.0055,6);Edge(iron,Dim(iron,.7),a0+new Vector3D(.029,.100,0),a0+new Vector3D(.038,.135,0),new Vector3D(.011,0,0),new Vector3D(0,0,.005),.35);}Rod(iron,P(.150,.760,.040),P(.216,.712,-.100),.0050,.0050,6);
            Tube(horn2,1,-.060,.740,-.120,.026,.026,-.075,.850,-.125,.018,.018,-.050,.950,-.120,.012,.012,-.080,1.040,-.115,.002,.002);Tube(horn2,1,-.074,.845,-.124,.012,.012,-.130,.910,-.115,.008,.008,-.150,.985,-.110,.002,.002);Tube(horn2,1,-.055,.920,-.120,.010,.010,-.010,.975,-.115,.006,.006,-.005,1.030,-.112,.001,.001);

            // Ram skull set low between the shoulders.
            Bone(core.g,P(0,.590,.120),X1,2.4,18,-24,16,18,.6);var head=Here();const double hx=0,hy=.585,hz=.235;
            Tube(soil2,1,0,.620,.090,.120,.110,0,.600,.190,.090,.084);Egg(ivory,hx,hy+.030,hz-.010,.094,.082,.090);Tube(ivory,1,0,hy+.020,hz+.040,.080,.066,0,hy-.030,hz+.095,.058,.050,0,hy-.085,hz+.140,.046,.038,0,hy-.115,hz+.158,.040,.030);
            foreach(int s in both){Egg(ink,.052*s,hy+.022,hz+.082,.026,.023,.020);Egg(ember,.050*s,hy+.018,hz+.098,.012,.012,.008);Egg(ember2,.049*s,hy+.018,hz+.105,.005,.006,.004);Tube(ivory,1,.016*s,hy+.044,hz+.102,.010,.010,.050*s,hy+.054,hz+.098,.013,.012,.088*s,hy+.032,hz+.058,.010,.010);Tube(ivory,1,.030*s,hy-.030,hz+.106,.009,.009,.062*s,hy-.022,hz+.080,.012,.011,.082*s,hy+.000,hz+.030,.008,.008);Tube(ink,1,.017*s,hy-.078,hz+.176,.0085,.007,.012*s,hy-.108,hz+.186,.006,.005);
                for(int j=0;j<4;j++)Egg(teeth,(.012+.010*j)*s,hy-.136+.006*j,hz+.170-.014*j,.0065,.013,.006);
                // Curled horns.
                var q=new List<double>();for(int i=0;i<=20;i++){double v=i/20.0,g=1.75-v*5.6,r=.128-.076*v;q.AddRange(new[]{s*(.080+.150*v+.030*Math.Sin(v*3)),hy+.070+r*Math.Sin(g)-.055,hz-.055+r*Math.Cos(g)*1.0+.045*v,.046-.041*v,.046-.041*v});}Tube(horn,1,q.ToArray());for(int i=1;i<9;i++){double v=i/10.0,g=1.75-v*5.6,r=.128-.076*v;var m=P(s*(.080+.150*v+.030*Math.Sin(v*3)),hy+.015+r*Math.Sin(g),hz-.055+r*Math.Cos(g)+.045*v);Loop(horn2,m,new Vector3D(s*.15,-r*Math.Cos(g),r*Math.Sin(g)),.044-.040*v,.0055,12);}}
            Bone(head.g,P(0,hy-.030,hz+.010),X1,3,14,26,12,10,.4);Tube(ivory,1,-.062,hy-.040,hz+.020,.012,.016,-.050,hy-.105,hz+.080,.016,.016,0,hy-.158,hz+.148,.026,.018,.050,hy-.105,hz+.080,.016,.016,.062,hy-.040,hz+.020,.012,.016);for(int j=0;j<5;j++)Egg(teeth,.013*(j-2),hy-.144,hz+.160-.004*(j-2)*(j-2),.0062,.011,.006);
            // Arms like battering rams.
            foreach(int s in both){
                Bone(core.g,P(.235*s,.640,0),new Vector3D(1,0,.25*s),2.2,s<0?22:-40,s<0?-30:58,12,20,s*.8);Egg(soil,.255*s,.640,.000,.125,.115,.120);for(int j=0;j<13;j++){double t=j*2.4,w=.020+.0075*j,x=(.258+w*Math.Sin(t))*s,z=-.005+w*Math.Cos(t),y=.752-w*w*5.2;Egg(j%3==0?Dim(moss,.8):j%3==1?moss:"#7F9A4A",x,y,z,.030,.018,.028);if(j%2==0)Quill("#86A34E",Dim(moss,.7),P(x,y,z),P(x+.012*s,y+.048,z+.006),.011,Z1);}
                for(int j=0;j<12;j++){double v=j/11.0,t=j*2.4;Egg(j%3==0?stone2:j%3==1?soil2:"#75604A",(.300+.066*Math.Min(1,v*1.6)+.094*Math.Sin(t))*s,.575-.390*v,.030+.140*v+.094*Math.Cos(t),.034,.028+.008*(j%2),.032);}
                for(int j=0;j<3;j++){double o0=.030*(j-1);Tube(horn2,1,(.262+o0)*s,.700,.085-.02*j,.011,.011,(.330+o0)*s,.560,.128,.010,.010,(.352+.5*o0)*s,.420,.165,.008,.008,(.340+1.6*o0)*s,.300,.236,.003,.003);}
                Tube(soil,1,.250*s,.620,.010,.105,.105,.345*s,.480,.050,.088,.090,.375*s,.370,.090,.084,.086,.362*s,.240,.150,.100,.102,.350*s,.150,.185,.110,.110,.348*s,.090,.195,.080,.080);Shank(ivory,P(.440*s,.400,.120),P(.425*s,.215,.205),.024);
                for(int j=0;j<3;j++)Rod(stone,P((.395+.012*j)*s,.420-.080*j,.060+.030*j),P((.480+.016*j)*s,.455-.080*j,.040+.030*j),.024,0,6);
                Egg(stone2,.350*s,.105,.205,.112,.090,.100);for(int j=0;j<4;j++){double q=(j-1.5);Tube(stone,.5,(.350+.050*q)*s,.135,.285,.028,.026,(.350+.050*q)*s,.080,.305,.027,.026,(.350+.048*q)*s,.036,.280,.022,.022);Egg("#A4A8B0",(.350+.050*q)*s,.142,.286,.026,.020,.024);}
                Loop(iron,P(.360*s,.225,.158),new Vector3D(.1*s,1,-.45),.110,.012);for(int j=0;j<4;j++)Egg(iron,(.432+.012*Math.Sin(j*1.5))*s,.190-.030*j,.250+.010*j,.012,.019,.010);
            }
            headSeat=core;headAt=P(0,.56,.38);chestAt=P(0,.40,.20);snout=.08;Drive(P(0,0,0),-2,5,-4);
        }

        void SelfBuilder(){
            string ivory="#EFE8D0",shade="#B9AE8B",soul="#5BEB8E",soul2="#D9FFE4",dark="#1F5A3C",cloth="#3D4A3F",stone="#666C74";
            var hold=Posed(root,new TranslateTransform3D(0,0,.120));var ground=Here();
            Rod(stone,P(0,0,0),P(0,.020,0),.325,.310,9);Loop(soul,P(0,.022,0),Y1,.262,.0060,36);Loop(soul,P(0,.022,0),Y1,.205,.0040,32);for(int j=0;j<8;j++){double t=j*.7854;var a0=P(.210*Math.Sin(t),.024,.210*Math.Cos(t));var b0=P(.258*Math.Sin(t+.22),.024,.258*Math.Cos(t+.22));Rod(soul,a0,b0,.0045,.0045,5);}
            // Bones still waiting in the heap.
            for(int j=0;j<15;j++){double t=j*2.4,r=.050+.140*((j*7)%15)/15.0,g=j*1.13;var m=P(r*Math.Sin(t),.040+.030*(1-r/.2)+.012*(j%3),r*Math.Cos(t));var d=new Vector3D(Math.Sin(g),.22*Math.Sin(j*2.1),Math.Cos(g));double l=.045+.016*(j%3);Shank(j%4==0?shade:ivory,m-d*l,m+d*l,.0120);}
            foreach(int s in both)Tube(ivory,1,.150*s,.050,.130,.008,.008,.185*s,.095,.150,.007,.007,.170*s,.130,.180,.005,.005,.130*s,.120,.200,.002,.002);

            // Green current that lifts the pieces back into place.
            Bone(hold,P(0,.3,0),YAxis,38,-60,130,40,90);for(int k=0;k<3;k++){double ph=k*2.0944;var q=new List<double>();for(int i=0;i<=26;i++){double v=i/26.0,t=ph+v*6.4,r=.215-.120*Math.Sin(v*2.9)+.060*v,w=.0100*Math.Sin(3.14159*Math.Min(.985,v+.015));q.AddRange(new[]{r*Math.Sin(t),.040+.760*v,r*Math.Cos(t),w+.0008,w+.0008});}Tube(k==1?soul2:soul,1,q.ToArray());}
            for(int j=0;j<9;j++){double t=j*2.1,y=.130+.080*j,r=.190+.030*(j%3);Egg(j%2==0?soul:soul2,r*Math.Sin(t),y,r*Math.Cos(t),.010,.013,.010);}

            Bone(hold,P(0,.10,0),new Vector3D(1,0,.4),2.4,-10,14,-15,24);var core=Here();trunkSeat=core;
            // One leg finished, the other hanging in pieces.
            Shank(ivory,P(-.048,.430,0),P(-.085,.268,.050),.021);Shank(ivory,P(-.085,.268,.050),P(-.088,.090,.020),.017);Tube(ivory,1,-.088,.072,.000,.020,.018,-.090,.066,.050,.026,.016,-.096,.056,.105,.020,.010);
            Bone(core.g,P(.070,.30,.02),new Vector3D(.4,1,.3),8,16,-24,24,44,.8);Shank(ivory,P(.052,.420,.004),P(.092,.300,.050),.020);Egg(soul,.098,.268,.056,.013,.013,.013);Shank(ivory,P(.106,.236,.052),P(.122,.110,.010),.016);Egg(soul,.124,.084,.012,.011,.011,.011);Tube(ivory,1,.122,.058,.000,.018,.015,.130,.052,.050,.024,.014,.138,.046,.100,.018,.009);
            Sit(core);Egg(ivory,0,.448,0,.064,.038,.040);foreach(int s in both)Egg(ivory,.046*s,.460,.006,.040,.038,.026);for(int j=0;j<5;j++)Quill(cloth,Dim(cloth,.7),P(-.040+.020*j,.450,.038),P(-.050+.026*j,.300+.026*(j%3),.070),.018,Z1);
            // Vertebrae with light between them, then a spiked ribcage.
            for(int j=0;j<3;j++){Egg(ivory,.004*(j-1),.496+.034*j,-.010,.026,.013,.024);Rod(shade,P(0,.496+.034*j,-.030),P(0,.490+.034*j,-.060),.010,.002,6);Egg(soul,0,.513+.034*j,-.010,.012,.008,.012);}
            RibCage(ivory,.600,.735,.100,.084,.000,6);Egg(soul,0,.670,.010,.036,.046,.034);Egg(soul2,0,.668,.030,.018,.026,.018);
            foreach(int s in both){for(int j=0;j<4;j++){var a0=P((.075+.028*j)*s,.755-.006*j*j,-.030);Rod(ivory,a0,a0+new Vector3D((.012+.026*j)*s,.120-.020*j,-.040),.014,0,7);}}for(int j=0;j<4;j++)Rod(shade,P(0,.735-.040*j,-.062),P(0,.755-.040*j,-.135+.008*j),.011,0,6);
            Tube(ivory,1,0,.745,-.030,.017,.017,0,.800,-.016,.016,.016);foreach(double h1 in new[]{.768,.790})Tube(ivory,1,0,h1,-.024,.024,.024,0,h1+.009,-.022,.024,.024);for(int j=0;j<5;j++){double t=j*1.2566;Quill(j%2==0?soul:soul2,dark,P(.010*Math.Sin(t),.802,-.014+.010*Math.Cos(t)),P(.020*Math.Sin(t),.868+.012*(j%2),-.014+.018*Math.Cos(t)),.014,new Vector3D(Math.Sin(t),0,Math.Cos(t)));}

            // Its own head, held up out of the light.
            Bone(core.g,P(.120,.745,.002),new Vector3D(1,-.3,.4),4,-24,40,14,26,.3);var arm=Here();Shank(ivory,P(.122,.745,.002),P(.232,.700,.055),.018);Shank(ivory,P(.232,.700,.055),P(.250,.835,.105),.014);Shank(ivory,P(.220,.704,.062),P(.236,.832,.112),.010);var hp=P(.250,.870,.118);Hand5(ivory,hp,new Vector3D(0,.95,.2),new Vector3D(-1,0,.1),1.45,.35);foreach(double t in new[]{.25,.6})Rod(ivory,P(.232+.018*t,.700+.135*t,.040+.050*t),P(.292+.018*t,.722+.135*t,.020+.050*t),.012,0,7);
            Posed(arm.g,Turn(YAxis,-10,P(.25,.98,.13)),Turn(Z1,-10,P(.25,.98,.13)));Cranium(.250,.990,.125,.074,ivory,shade,soul,.16);
            // Other arm: the forearm has not quite arrived.
            Bone(core.g,P(-.120,.745,.002),new Vector3D(1,.3,.5),4,16,-32,16,30,1.3);var rest=Here();Shank(ivory,P(-.122,.745,.002),P(-.215,.625,.040),.018);Egg(soul,-.232,.600,.056,.014,.014,.014);Bone(rest.g,P(-.232,.600,.056),new Vector3D(.3,1,.4),12,24,-50,30,60,.5);Shank(ivory,P(-.250,.575,.075),P(-.290,.480,.160),.014);Shank(ivory,P(-.236,.570,.080),P(-.276,.478,.166),.010);foreach(double t in new[]{.2,.55,.9})Rod(ivory,P(-.254-.040*t,.572-.094*t,.074+.085*t),P(-.318-.040*t,.590-.094*t,.066+.085*t),.012,0,7);Egg(soul,-.297,.458,.180,.010,.010,.010);Hand5(ivory,P(-.306,.432,.205),new Vector3D(-.2,-.25,.95),new Vector3D(1,.1,.1),1.45,.3);
            headSeat=arm;headAt=P(.250,.980,.14);chestAt=P(0,.67,.10);snout=.05;Drive(P(0,0,0),0,0,0);
        }

        void Rocket(Point3D foot,Vector3D d,double k,string one,string two,string nose){
            d.Normalize();var w=Vector3D.CrossProduct(d,Z1);if(w.Length<.05)w=X1;w.Normalize();var n=Vector3D.CrossProduct(d,w);
            Rod("#C49A62",foot-d*(.100*k),foot+d*(.030*k),.0050*k,.0050*k,6);for(int j=0;j<4;j++)Rod(j%2==0?one:two,foot+d*(.028*j*k),foot+d*(.028*(j+1)*k),.026*k,.026*k,16);Rod(nose,foot+d*(.112*k),foot+d*(.175*k),.034*k,0,16);Rod(ink,foot-d*(.006*k),foot,.016*k,.020*k,10);
            for(int j=0;j<4;j++){double t=j*1.5708;var o=w*Math.Cos(t)+n*Math.Sin(t);Edge(two,Dim(two,.7),foot+d*(.030*k)+o*(.022*k),foot-d*(.016*k)+o*(.052*k),d*(.022*k),Vector3D.CrossProduct(d,o)*(.004*k),.5);}
        }
        void RocketImp(){
            string body1="#7C3FA8",belly="#C99BE0",dark="#4E2470",ivory="#FFF6E2",shade="#D9C7A6",horn="#F0A63A",wing="#E4577F",wing2="#A83560",wood="#A8733F",wood2="#7C5129",gilt="#F2C14A",red="#E0433C",blue="#3C8FE0",green="#4FBF6A";
            var hold=Posed(root,new TranslateTransform3D(0,0,.120));var ground=Here();
            // Crate of fireworks.
            foreach(int s in both){for(int j=0;j<3;j++){Tube(j%2==0?wood:Dim(wood,1.1),.2,-.195,.035+.055*j,.135*s,.012,.024,.195,.035+.055*j,.135*s,.012,.024);Tube(j%2==0?wood:Dim(wood,1.1),.2,.195*s,.035+.055*j,-.135,.012,.024,.195*s,.035+.055*j,.135,.012,.024);}foreach(int t in both)Tube(wood2,.2,.192*s,.006,.142*t,.020,.018,.192*s,.176,.142*t,.020,.018);}
            Tube(wood2,.2,-.185,.166,0,.130,.012,.185,.166,0,.130,.012);Rod(red,P(0,.090,.146),P(0,.090,.156),.058,.058,5);Rod(gilt,P(0,.090,.155),P(0,.090,.161),.036,.036,5);
            double[] pile={-.150,.200,.085,-.35,1,.25, -.165,.200,-.060,-.55,1,-.2, .165,.200,-.080,.50,1,-.3, .160,.200,.080,.42,1,.35, -.080,.200,-.105,-.15,1,-.4};string[] c1={red,blue,green,gilt,wing};for(int j=0;j<5;j++)Rocket(P(pile[6*j],pile[6*j+1],pile[6*j+2]),new Vector3D(pile[6*j+3],pile[6*j+4],pile[6*j+5]),.80,c1[j],"#FFFFFF",c1[(j+2)%5]);
            Rocket(P(-.270,.028,.190),new Vector3D(.9,.05,.5),.85,blue,"#FFFFFF",red);

            Bone(hold,P(0,.18,0),new Vector3D(1,0,.6),4,-11,15,-16,22);var core=Here();trunkSeat=core;
            // Short legs, round belly, arrow tail.
            foreach(int s in both){Tube(body1,1,.052*s,.330,.000,.044,.046,.070*s,.255,.020,.034,.036,.070*s,.205,.012,.028,.030);Tube(body1,1,.070*s,.192,.000,.030,.020,.076*s,.196,.050,.040,.024,.080*s,.190,.082,.028,.016);for(int j=0;j<3;j++)Rod(ivory,P((.080+.020*(j-1))*s,.190,.092),P((.080+.024*(j-1))*s,.184,.120),.0095,0,7);}
            Egg(body1,0,.385,.000,.118,.112,.108);Egg(belly,0,.375,.040,.090,.090,.076);Tube(body1,1,0,.440,.000,.090,.084,0,.510,.004,.056,.054);Tube(red,1,0,.492,.004,.062,.060,0,.512,.006,.064,.062);foreach(int s in both)Edge(red,Dim(red,.7),P(0,.500,.066),P(.076*s,.500+.018*s,.082),new Vector3D(0,.026,0),new Vector3D(0,0,.010),.9);Egg(gilt,0,.500,.074,.014,.014,.010);
            Bone(core.g,P(0,.320,-.090),YAxis,18,30,-60,20,30,.5);Tube(body1,1,0,.320,-.080,.026,.026,.080,.290,-.130,.019,.019,.190,.330,-.110,.015,.015,.245,.430,-.080,.012,.012,.225,.500,-.070,.010,.010);Edge(wing,wing2,P(.226,.495,-.070),P(.210,.585,-.066),new Vector3D(.040,.004,0),new Vector3D(0,0,.010),.25);
            foreach(int s in both){Bone(core.g,P(.050*s,.470,-.075),new Vector3D(.2,1,.4*s),16*s,34*s,-50*s,20*s,10*s,s*.5);Sheet(wing,wing2,6,12,(u,v)=>P(s*(.050+.165*v),.475+.115*Math.Sin(v*2.3)-(.110-.045*Math.Abs(Math.Sin(v*9.4)))*u*(.45+.55*v),-.085-.020*v),.006);var q=new List<double>();for(int i=0;i<=8;i++){double v=i/8.0,r=.0100-.0075*v;q.AddRange(new[]{s*(.050+.165*v),.475+.115*Math.Sin(v*2.3),-.085-.020*v,r,r});}Tube(dark,1,q.ToArray());}

            // Oversized grinning skull with popping eyes and striped horns.
            Bone(core.g,P(0,.520,.005),new Vector3D(.7,.2,1),5,-12,13,-18,24,.8);var neck=Here();Posed(neck.g,Turn(Z1,8,P(0,.56,.01)),Turn(YAxis,-6,P(0,.56,.01)));var head=Here();const double hy=.690,hz=.030,k=.132;Cranium(0,hy,hz,k,ivory,shade,null,.04);
            foreach(int s in both){double big=s>0?1.12:.94;Egg("#FFFFFF",.050*s,hy+.020,hz+.122,.040*big,.049*big,.022);Egg("#5B2C8A",(.050*s-.008),hy+.016,hz+.138,.018,.022,.010);Egg(ink,(.050*s-.009),hy+.015,hz+.145,.010,.013,.006);Egg("#FFFFFF",(.050*s-.014),hy+.024,hz+.150,.0045,.0055,.003);Tube(dark,1,.018*s,hy+.074+.010*(s+1),hz+.122,.008,.007,.052*s,hy+.090+.010*(s+1),hz+.112,.012,.009,.092*s,hy+.068+.008*(s+1),hz+.082,.006,.006);
                for(int j=0;j<5;j++){Func<double,Point3D> hz1=t=>P(s*(.070+.085*t+.020*Math.Sin(t*3)),hy+.128+.130*t,hz-.020+.010*t);Rod(j%2==0?horn:"#FFE3A0",hz1(j/5.0),hz1((j+1)/5.0),.032*(1-.19*j),.032*(1-.19*(j+1))+.0005,14);}Egg("#F2A0B0",.098*s,hy-.052,hz+.074,.022,.014,.012);}

            // Rocket tube on one shoulder, a sparkler in the other hand.
            Bone(core.g,P(-.075,.475,.010),new Vector3D(1,.1,.2),2.6,-20,16,12,20,.3);var arm=Here();Tube(body1,1,-.070,.472,.006,.032,.032,-.150,.420,.030,.026,.026,-.205,.470,.090,.022,.022);var t0=P(-.225,.415,-.080);var td=new Vector3D(-.10,.52,.85);td.Normalize();
            Rod(green,t0,t0+td*.300,.052,.052,20);Rod(ink,t0+td*.299,t0+td*.302,.043,.043,20);foreach(double h1 in new[]{.004,.150,.296})Loop(gilt,t0+td*h1,td,.053,.0085);foreach(double h1 in new[]{.075,.225})Loop("#2F8446",t0+td*h1,td,.053,.0050);Rocket(t0+td*.235,td,1.15,red,"#FFFFFF",gilt);Hand5("#FFFFFF",P(-.212,.478,.108),new Vector3D(-.6,.5,.4),new Vector3D(.2,-.4,1),1.5,.8);Quill("#FFD23E",red,t0,t0-td*.075,.030,X1);Quill("#FFF3B0","#FFD23E",t0,t0-td*.050,.018,Y1);
            Bone(core.g,P(.075,.475,.010),new Vector3D(.6,.2,1),7,14,-34,14,20,1.2);var wave=Here();Tube(body1,1,.070,.472,.006,.032,.032,.160,.440,.040,.026,.026,.225,.515,.085,.022,.022);var sp=P(.236,.545,.098);Hand5("#FFFFFF",sp,new Vector3D(-.4,.3,.85),new Vector3D(.2,1,0),1.5,1);Rod(steel,sp-new Vector3D(.008,.030,0),P(.262,.690,.120),.0045,.0035,6);Bone(wave.g,P(.262,.690,.120),Z1,60,60,-120,30,30);Egg("#FFFBE0",.262,.690,.120,.016,.016,.016);for(int j=0;j<14;j++){double t=j*.4488,l=j%2==0?.070:.044;var d=new Vector3D(Math.Cos(t),Math.Sin(t),.5*Math.Sin(j*2.1));Rod(j%2==0?"#FFD23E":"#FF8FB8",P(.262,.690,.120),P(.262,.690,.120)+d*l,.0055,0,5);if(j%2==0){var e=P(.262,.690,.120)+d*(l+.012);Egg("#FFF3B0",e.X,e.Y,e.Z,.0055,.0055,.0055);}}
            headSeat=arm;headAt=t0+td*.36-new Vector3D(0,0,.10);chestAt=P(0,.40,.10);snout=.05;Drive(P(0,0,0),0,0,0);
        }
    }
}
