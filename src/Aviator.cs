using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #334 cartoon macaw bombardier: feathered hair, bomber jacket and a round bomb in her feet.
// An original design from name, type, stats and ability, not the printed character.
partial class Studio {
    sealed partial class Carving {
        void StuntBird(){
            string red="#D9372F",yellow="#F6BE33",blue="#2F72D6",deep="#1D4A9C",tan="#E6AE84",jacket="#7B4A2B",hide="#5A3420",fleece="#F3E8D2",bow="#35B8A6",beak="#F2962E",claw="#3A3038";flesh=tan;
            // Puffs of cloud under her. She hovers, so nothing is painted on the floor.
            for(int k=0;k<3;k++){double t=.95+k*2.15,cx=.285*Math.Sin(t),cz=.245*Math.Cos(t),y=.070+.030*k;Bone(root,P(cx,y,cz),Z1,4,3,-6,6,6,k*1.7);for(int j=0;j<6;j++){double q=(j-2.5)/2.5;Egg(j%2==0?"#FFFFFF":"#E3EEF6",cx+.075*q*Math.Cos(t),y+.022*(1-q*q)+.010*(j%2),cz-.075*q*Math.Sin(t),.042-.014*Math.Abs(q),.034-.010*Math.Abs(q),.038-.012*Math.Abs(q));}}

            var hold=Posed(root,new ScaleTransform3D(.85,.85,.85),new TranslateTransform3D(0,.030,.100));
            Bone(hold,P(0,.52,0),new Vector3D(1,0,.35),3.5,-13,18,-16,24);var core=Here();trunkSeat=core;
            // Pear body in a leather flying jacket.
            Tube(red,1,0,.335,.000,.050,.050,0,.375,.000,.098,.092,0,.440,.002,.116,.108,0,.500,.004,.104,.096);
            Tube(jacket,1,0,.440,.002,.121,.113,0,.455,.002,.124,.116,0,.525,.004,.104,.096,0,.600,.004,.080,.074,0,.630,.004,.050,.048);
            Tube(fleece,1,0,.432,.002,.124,.116,0,.452,.002,.128,.120);Rod(gold,P(0,.440,.118),P(0,.440,.128),.017,.017,14);
            Path("#E0C26A",.0045,.0045,0,.455,.121,0,.510,.107,0,.560,.092,0,.600,.082);foreach(int s in both){
                Sheet(hide,hide,4,8,(u,v)=>P(s*(.012+.052*u),.612-.075*v*(1-.4*u),.086-.024*u+.020*v),.007);
                Rod(hide,P(.060*s,.490,.092),P(.062*s,.490,.100),.024,.024,4);Egg(gold,.063*s,.492,.102,.005,.005,.004);
            }
            // Little winged badge.
            Egg(gold,.056,.545,.090,.010,.010,.007);foreach(int s in both)Quill(gold,Dim(gold,.8),P(.056+.006*s,.545,.092),P(.056+.036*s,.553,.090-.006*s),.009,Z1);
            // Breast feathers showing under the hem, and a long macaw tail.
            for(int j=0;j<16;j++){double t=j*.3927+(j%2)*.1;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));Quill(j%2==0?red:Dim(red,1.15),Dim(red,.75),P(.108*o.X,.430,.100*o.Z),P(.106*o.X,.352-.012*(j%2),.098*o.Z),.030,o);}
            Bone(core.g,P(0,.390,-.070),X1,5,14,-22,10,18,.7);for(int j=0;j<7;j++){double q=(j-3)/3.0,l=.215+.075*(1-q*q);string col=j%3==0?blue:j%3==1?red:yellow;Quill(col,Dim(col,.75),P(.030*q,.400,-.075),P(.030*q+.120*q,.400-l,-.105-.030*Math.Abs(q)),.030,Z1);}
            Sit(core);

            // Wings: a jacket sleeve, then broad feathers in three colours.
            foreach(int s in both){
                Point3D sh=P(.075*s,.585,.005),el=P(.185*s,.640,.045),wr=P(.295*s,.735,.100);var face=new Vector3D(0,.12,1);
                Bone(core.g,sh,new Vector3D(.15,.25*s,1),9*s,30*s,-48*s,20*s,-52*s,.2);var inner=Here();
                for(int j=0;j<5;j++){double t=j/4.0;var f=sh+(el-sh)*(.25+.75*t);var d=new Vector3D(s*(.20+.22*t),-1,0);d.Normalize();double l=.150+.055*t;Quill(blue,deep,f+face*-.014,f+d*l+face*-.018,.036,face);Quill(yellow,Dim(yellow,.8),f+face*-.004,f+d*(l*.72),.036,face);Quill(red,Dim(red,.75),f+face*.006,f+d*(l*.46)+face*.010,.034,face);}
                Tube(jacket,1,sh.X-.015*s,sh.Y-.004,sh.Z,.044,.044,(sh.X+el.X)*.5,(sh.Y+el.Y)*.5,(sh.Z+el.Z)*.5,.041,.041,el.X,el.Y,el.Z,.036,.036);var cu=wr-el;cu.Normalize();var c1=el+cu*.012;Tube(fleece,1,el.X-.004*s,el.Y-.003,el.Z,.044,.044,c1.X,c1.Y,c1.Z,.044,.044);
                Bone(inner.g,el,new Vector3D(.10,.20*s,1),11*s,18*s,-34*s,16*s,-30*s,.9);
                Tube(red,1,el.X,el.Y,el.Z,.032,.032,(el.X+wr.X)*.5,(el.Y+wr.Y)*.5,(el.Z+wr.Z)*.5,.029,.029,wr.X,wr.Y,wr.Z,.022,.022);
                for(int j=0;j<6;j++){double t=j/5.0;var f=el+(wr-el)*(.10+.88*t);double g=-1.15+1.05*t;var d=new Vector3D(s*Math.Cos(g),Math.Sin(g),0);double l=.200+.030*Math.Sin(t*3);Quill(blue,deep,f+face*-.014,f+d*l+face*-.016,.038,face);Quill(yellow,Dim(yellow,.8),f+face*-.004,f+d*(l*.70),.037,face);Quill(red,Dim(red,.75),f+face*.006,f+d*(l*.44)+face*.010,.034,face);}
                // Fingertip feathers, spread like a cartoon hand.
                for(int j=0;j<4;j++){double g=.10+.40*j;var d=new Vector3D(s*Math.Cos(g),Math.Sin(g),.05);Quill(j==3?red:blue,j==3?Dim(red,.75):deep,wr,wr+d*(.150-.020*j),.030,face);Quill(yellow,Dim(yellow,.8),wr+face*.006,wr+d*(.085-.010*j)+face*.008,.027,face);}
                Egg(red,wr.X,wr.Y,wr.Z+.006,.028,.028,.022);
            }

            // Legs swing as one, with the bomb in both feet.
            Bone(core.g,P(0,.375,.010),X1,4,24,-46,14,20,.5);var legs=Here();var bomb=P(0,.170,.045);
            foreach(int s in both){
                Tube(red,1,.050*s,.385,.005,.044,.046,.062*s,.345,.025,.038,.040,.060*s,.318,.035,.020,.021);for(int j=0;j<6;j++){double t=j*1.0472;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));Quill(j%2==0?yellow:red,Dim(red,.75),P(.061*s,.340,.028)+o*.026,P(.060*s,.300,.036)+o*.034,.019,o);}
                Tube(beak,1,.060*s,.325,.034,.014,.014,.056*s,.290,.044,.0125,.0125,.050*s,.262,.045,.015,.015);for(int j=0;j<3;j++)Tube(Dim(beak,.8),1,.057*s,.302-.012*j,.041,.0150,.0150,.057*s,.299-.012*j,.041,.0150,.0150);
                for(int j=0;j<4;j++){double t=j==3?3.1416:(j-1)*.62+.35*s;var q=new List<double>();for(int i=0;i<=5;i++){double b0=.36+.155*i;var o=new Vector3D(Math.Sin(t)*Math.Sin(b0)+.030*s*(1-i/5.0),Math.Cos(b0),Math.Cos(t)*Math.Sin(b0));o.Normalize();var p=bomb+o*.1035;double r=i==0?.013:.0125-.0006*i;q.AddRange(new[]{p.X,p.Y,p.Z,r,r});if(i==5){var e=new Vector3D(Math.Sin(t)*Math.Sin(b0+.30),Math.Cos(b0+.30),Math.Cos(t)*Math.Sin(b0+.30));var m=bomb+e*.099;Tube(claw,1,p.X,p.Y,p.Z,.0105,.0105,m.X,m.Y,m.Z,.0008,.0008);}}Tube(beak,1,q.ToArray());}
            }
            Egg("#2C2F3C",bomb.X,bomb.Y,bomb.Z,.097,.097,.097);Egg("#7C859C",-.036,.206,.123,.016,.012,.007);
            // A worried face painted on the bomb.
            foreach(int s in both){Egg("#FFFFFF",.030*s,.176,.134,.0165,.0205,.010);Egg(ink,.027*s,.170,.143,.0070,.0090,.004);Tube("#FFFFFF",1,.014*s,.208,.129,.0035,.0035,.044*s,.198,.127,.0035,.0035);}Path("#FFFFFF",.0036,.0036,-.026,.136,.133,-.013,.143,.138,0,.136,.139,.013,.143,.138,.026,.136,.133);
            var cap=new Vector3D(.90,.30,.15);cap.Normalize();var f0=bomb+cap*.092;Rod(steel,f0,f0+cap*.020,.024,.022,14);
            var f1=f0+cap*.020;Path("#D8C08C",.0062,.0055,f1.X,f1.Y,f1.Z,f1.X+.022,f1.Y+.012,f1.Z+.016,f1.X+.040,f1.Y+.038,f1.Z+.014,f1.X+.036,f1.Y+.064,f1.Z+.006);var sp=P(f1.X+.036,f1.Y+.068,f1.Z+.006);
            Bone(legs.g,sp,Z1,40,60,-90,30,30);Egg("#FFF6C9",sp.X,sp.Y,sp.Z,.011,.011,.011);for(int j=0;j<8;j++){double t=j*.7854;var d=new Vector3D(Math.Cos(t),Math.Sin(t),.25*((j%2)*2-1));Rod(j%2==0?"#FFD23E":"#FF7A2B",sp,sp+d*(j%2==0?.034:.024),.0055,0,5);}

            // Head: comic face with lashes and a stub beak under a mane of long feathers.
            Sit(core);Tube(fleece,1,0,.606,.004,.062,.058,0,.626,.006,.066,.062,0,.640,.008,.054,.052);
            Bone(core.g,P(0,.660,.010),new Vector3D(.6,0,1),4.5,-10,14,-18,22,1.1);var neck=Here();Posed(neck.g,Turn(Z1,5,P(0,.70,.02)),Turn(X1,5,P(0,.70,.02)));var head=Here();
            const double hy=.770,hz=.022,hr=.112;Tube(tan,1,0,.630,.012,.030,.030,0,.690,.018,.030,.030);
            Egg(red,0,hy+.020,hz-.030,.120,.116,.104);Comic(0,hy,hz,hr,tan,"#A32A24",true);
            Tube(beak,1,0,hy+.004,hz+hr*.92,.030,.024,0,hy+.004,hz+hr*1.12,.024,.021,0,hy-.010,hz+hr*1.32,.013,.013,0,hy-.030,hz+hr*1.38,.001,.001);
            foreach(int s in both){
                for(int j=0;j<3;j++)Rod(ink,P((.062+.008*j)*s,hy+.066-.014*j,hz+.088-.007*j),P((.086+.014*j)*s,hy+.092-.020*j,hz+.092-.010*j),.0052,.0008,6);
                Egg(gold,.113*s,hy-.060,hz+.018,.012,.012,.012);Egg(gold,.113*s,hy-.084,hz+.018,.008,.013,.008);
                // Long feathers fall from the crown to below the shoulder.
                for(int row=0;row<3;row++)for(int j=0;j<4;j++){
                    double g=.50+.36*j+.10*row,l=.215-.045*row+.020*(j%2);var o=new Vector3D(s*Math.Sin(g),0,-Math.Cos(g)*.9);var a0=P(o.X*.096,hy+.075-.060*row,hz-.016+o.Z*.085);string col=row==0?((j%2==0)?red:Dim(red,1.12)):row==1?yellow:blue;
                    Quill(col,Dim(col,.75),a0,a0+o*(.050+.018*row)-Y1*(l+.020*row),.036,o);
                }
                // Swept fringe.
                for(int j=0;j<3;j++)Quill(j==1?yellow:red,Dim(red,.75),P(.012*s,hy+.128-.004*j,hz+.030),P((.070+.024*j)*s,hy+.098-.030*j,hz+.082-.020*j),.024,new Vector3D(.3*s,.5,1));
            }
            Bone(head.g,P(0,hy+.115,hz-.010),X1,8,18,-30,20,20,.4);for(int j=0;j<5;j++){double q=(j-2)/2.0;string col=j%2==0?red:yellow;Quill(col,Dim(col,.75),P(.016*q,hy+.112,hz-.005),P(.085*q-.010,hy+.205-.040*Math.Abs(q),hz-.050),.026,Z1);}
            // Bow at the side of the crown.
            Sit(head);var kn=P(.070,hy+.118,hz+.030);foreach(int s in both){var d=new Vector3D(.92*s,.38-.20*s,.05);Tube(bow,.8,kn.X,kn.Y,kn.Z,.010,.010,kn.X+d.X*.032,kn.Y+d.Y*.032,kn.Z,.026,.014,kn.X+d.X*.058,kn.Y+d.Y*.058,kn.Z-.004,.031,.012,kn.X+d.X*.066,kn.Y+d.Y*.066,kn.Z-.006,.020,.005);}Egg(Dim(bow,1.2),kn.X,kn.Y,kn.Z+.008,.015,.015,.012);
            Body();headSeat=legs;headAt=bomb;chestAt=P(0,.52,.12);snout=.10;Drive(P(0,0,0),0,0,0);
        }
    }
}
