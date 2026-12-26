using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #9 an empty shroud that climbs out of its own shadow behind a cracked mask.
// An original design from name, type and stats, not the printed character.
partial class Studio {
    sealed partial class Carving {
        void Shade(){
            string cloth="#7A2FB0",fold="#4A1B78",lining="#22103A",edge="#B567DC",mask="#F3DDA6",maskDark="#C9A86A",soul="#FF5FBE",heart="#FFE3F4",pool="#170C28",iron="#4B4560";
            const double cz=.055;var hold=Posed(root,new TranslateTransform3D(0,0,.105)); // hood stays in front of the summoning beam
            // Shadow on the floor: an uneven pool with fingers running outwards.
            Func<double,double> shore=t=>.270+.040*Math.Sin(t*3+.6)+.024*Math.Sin(t*7+1.1);
            Sheet(pool,pool,4,72,(u,v)=>{double t=-u*6.28319,r=shore(t)*v;return P(r*Math.Sin(t),.012*(1-v*v)+.003,r*Math.Cos(t));},.002);
            Sheet(fold,fold,1,72,(u,v)=>{double t=-u*6.28319,r=shore(t)*(.955+.055*v);return P(r*Math.Sin(t),.006,r*Math.Cos(t));},.002);
            for(int j=0;j<11;j++){double t=j*.5712+.25,r=shore(t)*.86,l=.105+.045*(j%3);var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var w=new Vector3D(o.Z,0,-o.X);var a0=P(0,.006,0)+o*r;var b0=a0+o*(l*.6)+w*(.022*((j%2)*2-1));var c0=a0+o*l;Tube(pool,1,a0.X,.006,a0.Z,.030,.007,b0.X,.006,b0.Z,.017,.006,c0.X,.005,c0.Z,.002,.002);}
            // Lesser shades: hands of shadow that claw their way up.
            double[] grab={-.215,.120,.150,-1, .225,-.050,.185,1, -.170,-.150,.165,-1, .160,.190,.095,1};
            for(int j=0;j<grab.Length/4;j++){
                double x=grab[4*j],z=grab[4*j+1],h1=grab[4*j+2],s=grab[4*j+3];Bone(hold,P(x,.010,z),new Vector3D(1,0,.4*s),7,-16,24,10,34,j*1.3);
                Tube(fold,1,x,.000,z,.034,.030,x+.006*s,h1*.45,z,.019,.017,x-.004*s,h1*.80,z+.008,.017,.015,x-.006*s,h1,z+.014,.023,.013);
                for(int k=0;k<4;k++){double q=(k-1.5);var f=P(x-.006*s+.012*q,h1+.010,z+.014);Tube(fold,1,f.X,f.Y,f.Z,.0075,.0075,f.X+.010*q,f.Y+.036-.004*q*q,f.Z+.008,.0065,.0065,f.X+.013*q,f.Y+.052-.005*q*q,f.Z+.032,.0050,.0050,f.X+.012*q,f.Y+.036-.004*q*q,f.Z+.048,.0008,.0008);}
            }

            // Shroud. The hem is torn; a twist of smoke ties it to the pool.
            Bone(hold,P(0,.05,cz),new Vector3D(1,.2,.35),3.2,-15,22,-16,20);var core=Here();trunkSeat=core;
            for(int k=0;k<3;k++){double g=k*2.0944;var q=new List<double>();for(int i=0;i<=8;i++){double v=i/8.0,r=.020+.070*v,t=g+v*4.4;q.AddRange(new[]{r*Math.Sin(t),.010+.270*v,cz+r*Math.Cos(t),.046-.012*v,.046-.012*v});}Tube(k==0?lining:fold,1,q.ToArray());}
            Func<double,double,double,Point3D> drape=(t,v,o)=>{
                double tear=.115*Math.Abs(Math.Sin(t*4.5+.4))+.050*Math.Abs(Math.Sin(t*10+1.2)),y=.655-(.545-tear)*v,r=.072+.040*Math.Sin(Math.Min(1,v*3)*1.5708)+.115*Math.Pow(v,1.35)+.024*Math.Sin(t*9)*v+o;
                return P(r*Math.Sin(t),y,cz+r*.90*Math.Cos(t)-.045*v*v);
            };
            Sheet(cloth,lining,18,108,(u,v)=>drape(-u*6.28319,v,0),.007);
            Sheet(edge,edge,2,108,(u,v)=>drape(-u*6.28319,.955+.045*v,.003),.004);
            // Second ragged layer, open at the front.
            Sheet(fold,lining,12,60,(u,v)=>{double t=6.28319-.62-u*5.04;var p=drape(t,v*.56,.016+.012*v);return P(p.X,p.Y+.012-.040*Math.Abs(Math.Sin(t*5.5))*v,p.Z);},.007);
            // Chain across the chest with a small clasp.
            for(int j=0;j<11;j++){double q=(j-5)/5.0;var p=P(.092*q,.612-.050*(1-q*q),cz+.128-.050*q*q);Egg(j%2==0?"#8C86A6":"#D5D0E8",p.X,p.Y,p.Z,.0125,.0095,.009);}Egg(gold,0,.556,cz+.134,.022,.024,.010);Egg(soul,0,.556,cz+.142,.014,.016,.009);

            // Hood, hollow inside.
            Bone(core.g,P(0,.655,cz),new Vector3D(1,.5,.2),3.5,-14,12,-20,26,.6);var head=Here();
            var mid=P(0,.765,cz+.010);
            Egg(lining,mid.X,mid.Y,mid.Z-.012,.120,.128,.108);
            Func<double,double,double,Point3D> cowl=(u,v,o)=>{double open=.70+.12*Math.Sin(v*3.14159),t=6.28319-open-u*(6.28319-2*open),lat=.04+2.35*v,r=(.148+o)*Math.Pow(Math.Sin(Math.Min(3.0,lat+.10)),.80),peak=.110*Math.Pow(1-v,3);return P(r*Math.Sin(t),mid.Y+.142*Math.Cos(lat)+peak*.62,mid.Z+r*Math.Cos(t)*1.04-peak*.85);};
            Sheet(cloth,lining,16,44,(u,v)=>cowl(u,v,0),.008);
            foreach(int s in both){var q=new List<double>();for(int i=0;i<=9;i++){var p=cowl(s>0?.985:.015,i/9.0,.002);q.AddRange(new[]{p.X,p.Y,p.Z,.0105,.0105});}Tube(edge,1,q.ToArray());}
            Tube(cloth,1,0,mid.Y+.180,mid.Z-.070,.050,.046,.012,mid.Y+.215,mid.Z-.125,.034,.032,.028,mid.Y+.205,mid.Z-.185,.022,.021,.030,mid.Y+.160,mid.Z-.225,.012,.012,.020,mid.Y+.115,mid.Z-.235,.001,.001);
            // Mask: skull plate, hollow sockets with a flame in each, a crack and a loose jaw.
            Posed(head.g,Turn(Z1,-7,mid),new TranslateTransform3D(0,-.004,.004));var face=Here();double fz=mid.Z+.062,fy=mid.Y;
            Tube(mask,1,0,fy-.058,fz+.030,.040,.030,0,fy-.030,fz+.026,.066,.044,0,fy+.018,fz+.016,.090,.062,0,fy+.062,fz+.004,.086,.064,0,fy+.098,fz-.014,.050,.046,0,fy+.108,fz-.020,.012,.012);
            foreach(int s in both){
                double big=s>0?1.12:.96;Egg(ink,.040*s,fy+.018,fz+.058,.030*big,.033*big,.024);Egg(soul,.040*s,fy+.013,fz+.074,.0155,.0175,.010);Egg(heart,.040*s,fy+.011,fz+.082,.0075,.0090,.005);
                Quill(soul,edge,P(.040*s,fy+.018,fz+.076),P(.052*s,fy+.078,fz+.070),.0125,Z1);Quill(heart,soul,P(.040*s,fy+.016,fz+.080),P(.045*s,fy+.047,fz+.080),.0065,Z1);
                Tube(maskDark,1,.012*s,fy+.050,fz+.072,.007,.007,.045*s,fy+.062,fz+.066,.010,.008,.078*s,fy+.044,fz+.044,.006,.006);Egg(mask,.058*s,fy-.024,fz+.044,.022,.016,.018);
                Rod(ink,P(.010*s,fy-.010,fz+.076),P(.005*s,fy-.030,fz+.075),.0065,.0045,7);
            }
            Path(ink,.0042,.0020,.022,fy+.102,fz+.030,.014,fy+.086,fz+.054,.030,fy+.074,fz+.062,.020,fy+.058,fz+.072,.034,fy+.046,fz+.074);Path(ink,.0030,.0014,.030,fy+.074,fz+.062,.050,fy+.080,fz+.050,.062,fy+.070,fz+.048);
            for(int j=0;j<6;j++){double q=(j-2.5)/2.5;Egg(teeth,.036*q,fy-.062,fz+.058-.014*q*q,.0072,.0120,.0065);}
            Bone(face.g,P(0,fy-.050,fz+.005),X1,3,12,26,16,10,.4);Tube(mask,1,-.056,fy-.056,fz+.008,.010,.012,-.046,fy-.098,fz+.034,.013,.013,0,fy-.112,fz+.052,.019,.015,.046,fy-.098,fz+.034,.013,.013,.056,fy-.056,fz+.008,.010,.012);
            for(int j=0;j<5;j++){double q=(j-2)/2.0;Egg(teeth,.032*q,fy-.088,fz+.052-.012*q*q,.0068,.0105,.0060);}

            // Sleeves with nothing but thin claws in them.
            Action<Point3D,Point3D,Point3D,double> sleeve=(a0,b0,c0,flare)=>{
                Tube(cloth,1,a0.X,a0.Y,a0.Z,.050,.050,b0.X,b0.Y,b0.Z,.044,.046,c0.X,c0.Y,c0.Z,flare*.72,flare*.80);
                var d=c0-b0;d.Normalize();var e1=Vector3D.CrossProduct(d,Y1);e1.Normalize();var e2=Vector3D.CrossProduct(e1,d);
                Sheet(cloth,lining,5,36,(u,v)=>{double t=-u*6.28319,r=flare*(.70+.36*v),low=Math.Max(0,-Math.Cos(t));return c0+d*(.045*v+.020*Math.Sin(t*5)*v)+e1*(r*Math.Sin(t))+e2*(r*Math.Cos(t)-.085*low*v*(1+.35*Math.Sin(t*7)));},.006);
                Egg(lining,c0.X,c0.Y,c0.Z,flare*.66,flare*.66,flare*.66);
            };
            Action<Point3D,Vector3D,Vector3D,bool> claw=(p,d,side,shut)=>{
                d.Normalize();side.Normalize();var up=Vector3D.CrossProduct(d,side);Egg("#CDB9E6",p.X,p.Y,p.Z,.021,.018,.021);
                for(int j=0;j<5;j++){bool thumb=j==4;double q=thumb?-2.1:j-1.5;var a0=p+side*(.010*q);var b0=a0+d*(thumb?.026:.046)+side*(.010*q)+up*(shut?.010:.004);var c0=b0+d*(shut?-.004:.034)+up*(shut?.034:.012)+side*(.003*q);var e=c0+d*(shut?-.026:.018)+up*(shut?.012:.030);Tube("#CDB9E6",1,a0.X,a0.Y,a0.Z,.0085,.0085,b0.X,b0.Y,b0.Z,.0078,.0078,c0.X,c0.Y,c0.Z,.0062,.0062,e.X,e.Y,e.Z,.0008,.0008);}
            };
            // Left side of the sheet: lantern held out. Right side: reaching claw.
            Bone(core.g,P(-.090,.615,cz),new Vector3D(1,.2,.4),4,-22,14,12,22,.9);var arm=Here();var grip=P(-.262,.640,cz+.165);
            sleeve(P(-.078,.610,cz),P(-.178,.560,cz+.060),P(-.232,.612,cz+.125),.058);claw(grip,new Vector3D(-.35,.20,.90),new Vector3D(1,0,.35),true);
            var ring=grip+new Vector3D(-.016,.006,.028);Bone(arm.g,ring,new Vector3D(1,0,.5),9,16,-26,14,10,.2);var lamp=Here();
            Path(iron,.0055,.0055,ring.X,ring.Y+.012,ring.Z,ring.X+.012,ring.Y,ring.Z,ring.X,ring.Y-.018,ring.Z,ring.X-.012,ring.Y,ring.Z,ring.X,ring.Y+.012,ring.Z);for(int j=0;j<3;j++)Egg(j%2==0?"#8C86A6":iron,ring.X,ring.Y-.026-.016*j,ring.Z,.0055,.0100,.0055);
            var lc=ring+new Vector3D(0,-.150,0);Rod(iron,lc+Y1*.058,lc+Y1*.086,.052,.012,6);Rod(iron,lc+Y1*.050,lc+Y1*.060,.056,.056,6);Rod(iron,lc-Y1*.066,lc-Y1*.052,.044,.054,6);
            for(int j=0;j<6;j++){double t=j*1.0472;var o=new Vector3D(Math.Cos(t),0,Math.Sin(t));Rod(iron,lc+o*.046-Y1*.054,lc+o*.050+Y1*.052,.0055,.0055,6);}
            Egg(soul,lc.X,lc.Y-.016,lc.Z,.029,.031,.029);Egg(heart,lc.X,lc.Y-.018,lc.Z+.012,.016,.019,.018);for(int j=0;j<4;j++){double t=j*1.5708+.4;Quill(j%2==0?soul:heart,edge,lc+new Vector3D(.014*Math.Sin(t),-.006,.014*Math.Cos(t)),lc+new Vector3D(.006*Math.Sin(t),.046-.008*(j%2),.006*Math.Cos(t)),.014,new Vector3D(Math.Sin(t),0,Math.Cos(t)));}
            foreach(int s in both)Egg(ink,lc.X+.010*s,lc.Y-.014,lc.Z+.029,.0045,.0065,.003);Egg(ink,lc.X,lc.Y-.028,lc.Z+.029,.0040,.0060,.003);
            Bone(core.g,P(.090,.615,cz),new Vector3D(1,-.3,-.4),5,26,-42,14,22,1.6);
            sleeve(P(.078,.610,cz),P(.180,.640,cz+.040),P(.250,.735,cz+.085),.058);claw(P(.276,.782,cz+.108),new Vector3D(.25,.75,.55),new Vector3D(-1,.2,.2),false);

            // Loose souls drifting round it.
            for(int j=0;j<4;j++){
                double t=j*1.62+.5,y=.300+.150*j,r=.300-.028*j;Bone(hold,P(0,y,cz),YAxis,16,26,-50,20,30,j*1.1);var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var w=new Vector3D(o.Z,0,-o.X);var p=P(0,y,cz)+o*r;double k=.024-.002*j;
                Egg(soul,p.X,p.Y,p.Z,k,k,k);Egg(heart,p.X+o.X*.006,p.Y,p.Z+o.Z*.006,k*.62,k*.62,k*.62);var m=p-w*(k*1.7)+Y1*.012;var e=p-w*(k*4.0)+Y1*.034;Tube(soul,1,p.X,p.Y,p.Z,k*.85,k*.85,m.X,m.Y,m.Z,k*.50,k*.50,e.X,e.Y,e.Z,.001,.001);
            }
            headSeat=lamp;headAt=lc;chestAt=P(0,.50,cz+.12);snout=.05;Drive(P(0,0,0),0,0,0);
        }
    }
}
