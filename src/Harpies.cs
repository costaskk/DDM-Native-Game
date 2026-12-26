using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #55: three sisters who are three different birds, on one basalt crag.
// Wings are their arms and talons are their feet. An original design from name,
// type and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        sealed class Bird {
            public int kind;public string back,mid,tip,breast,face,leg,claw,lip,iris;public double lag;
        }
        static double Girth(double y){return y<.44?.050+.024*Math.Pow((.44-y)/.10,1.5):y<.54?.050+.022*Math.Sin((y-.44)/.10*1.5708):.072-.024*Math.Pow((y-.54)/.09,2);}
        // Feathered arm: shoulder, elbow, wrist. The fan opens from trail to reach.
        void ArmWing(Model3DGroup parent,Bird b,int s,Point3D sh,Point3D el,Point3D wr,Vector3D trail,Vector3D reach,double len,double narrow,double wind,double strike){
            trail.Normalize();reach.Normalize();var axis=new Vector3D(.25,.35*s,1.0);var face=new Vector3D(0,.15,1);
            Bone(parent,sh,axis,5*s,wind*s,strike*s,14*s,-46*s,b.lag);var inner=Here();
            Tube(b.back,1,sh.X-.012*s,sh.Y,sh.Z,.034,.034,(sh.X+el.X)*.5,(sh.Y+el.Y)*.5,(sh.Z+el.Z)*.5,.030,.032,el.X,el.Y,el.Z,.024,.026,wr.X,wr.Y,wr.Z,.018,.020);
            for(int j=0;j<7;j++){
                double t=j/6.0;var f=t<.4?sh+(el-sh)*(t/.4):el+(wr-el)*((t-.4)/.6);var d=trail*(1-.25*t)+reach*(.18*t);d.Normalize();double l=len*(.62+.24*t);
                Quill(b.tip,b.mid,f+face*-.012,f+d*l+face*-.022,.034*narrow,face);
                Quill(b.mid,b.back,f+face*.004,f+d*(l*.64)+face*.006,.032*narrow,face);
                Quill(b.back,b.mid,f-d*.012+face*.018,f+d*(l*.34)+face*.022,.029*narrow,face);
            }
            Bone(inner.g,wr,axis,6*s,wind*.7*s,strike*.8*s,10*s,-30*s,b.lag+.7);
            for(int j=0;j<8;j++){
                double t=j/7.0;var d=trail*Math.Cos(t*1.5708)+reach*Math.Sin(t*1.5708);d.Normalize();var f=wr+reach*(.052*t);double l=len*(.88+.34*Math.Sin(t*2.3)+(b.kind==2?.34*t*t:0));
                Quill(j%3==1&&b.kind==1?b.back:b.tip,b.mid,f+face*(-.010+.002*j),f+d*l+face*-.030,.029*narrow,face);
                Quill(b.mid,b.back,f+face*.010,f+d*(l*.50)+face*.010,.027*narrow,face);
                if(b.kind==1){var m=f+d*(l*.76);Quill(b.back,b.back,m+face*-.004,m+d*(l*.10)+face*-.006,.022*narrow,face);}
            }
            var h1=wr+reach*.070;Tube(b.back,1,wr.X,wr.Y,wr.Z,.021,.022,h1.X,h1.Y,h1.Z,.012,.012);
            // Three hooked fingers at the bend of the wing.
            for(int j=0;j<3;j++){var u=reach*(.8-.3*j)-trail*(.35+.35*j)+face*.35;u.Normalize();var p=wr+u*.016;var q=wr+u*.044;var e=q+u*.018+face*.012+trail*.012;Tube(b.leg,1,p.X,p.Y,p.Z,.009,.009,q.X,q.Y,q.Z,.0075,.0075);Tube(b.claw,1,q.X,q.Y,q.Z,.0070,.0070,e.X,e.Y,e.Z,.0008,.0008);}
        }
        void BirdLeg(Bird b,int s,Point3D hip,Point3D knee,Point3D hock,Point3D foot,double curl){
            Tube(b.back,1,hip.X,hip.Y,hip.Z,.050,.054,(hip.X+knee.X)*.5,(hip.Y+knee.Y)*.5,(hip.Z+knee.Z)*.5,.049,.052,knee.X,knee.Y,knee.Z,.034,.036,knee.X+(hock.X-knee.X)*.35,knee.Y+(hock.Y-knee.Y)*.35,knee.Z+(hock.Z-knee.Z)*.35,.019,.020);
            for(int r=0;r<3;r++)for(int j=0;j<7;j++){double t=(j+(r%2)*.5)*.8976,u=.12+.27*r,w=.050-.010*u;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var m=hip+(knee-hip)*u;Quill((r+j)%2==0?b.back:b.mid,b.back,m+o*(w*.90)+new Vector3D(0,.026,0),m+(knee-hip)*.34+o*(w*1.10),.025,o);}
            for(int j=0;j<7;j++){double t=j*.8976;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));Quill(j%2==0?b.mid:b.back,b.back,knee+o*.026+new Vector3D(0,.040,0),knee+(hock-knee)*.55+o*.040,.021,o);}
            Tube(b.leg,1,knee.X,knee.Y,knee.Z,.017,.018,hock.X,hock.Y,hock.Z,.0135,.0145,foot.X,foot.Y,foot.Z,.0125,.0130);
            for(int j=1;j<5;j++){var p=hock+(foot-hock)*(j/5.0);Tube(Dim(b.leg,.78),1,p.X,p.Y-.003,p.Z,.0150,.0155,p.X,p.Y+.003,p.Z,.0150,.0155);}
            for(int j=0;j<4;j++){
                double t=j==3?3.14159:(j-1)*.62+.12*s;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));double l=j==3?.046:.066;
                var m=foot+o*(l*.55)+new Vector3D(0,.010-.020*curl,0);var e=foot+o*l+new Vector3D(0,-.004-.046*curl,0);var n=e+o*(.030-.030*curl)+new Vector3D(0,-.012-.022*curl,0);
                Tube(b.leg,1,foot.X,foot.Y,foot.Z,.013,.013,m.X,m.Y,m.Z,.0115,.0115,e.X,e.Y,e.Z,.0095,.0095);Tube(b.claw,1,e.X,e.Y,e.Z,.0090,.0095,(e.X+n.X)*.5,(e.Y+n.Y)*.5+.005,(e.Z+n.Z)*.5,.0060,.0065,n.X,n.Y,n.Z,.0006,.0006);
            }
        }
        // Torso in overlapping feathers, tail, neck and head. Returns the chest seat.
        Seat BirdBody(Model3DGroup g,Bird b,double tail){
            Bone(g,P(0,.36,0),new Vector3D(1,.25,0),1.8,-10,16,-14,18,b.lag);var chest=Here();
            var v=new List<double>();for(int i=0;i<=9;i++){double y=.345+.031*i;v.AddRange(new[]{0,y,0,Girth(y)*1.02,Girth(y)*.82});}v.AddRange(new[]{0,.665,.004,.024,.024});Tube(b.back,1,v.ToArray());
            for(int r=0;r<6;r++)for(int j=0;j<11;j++){
                double t=(j+(r%2)*.5)*.5712,y=.385+.044*r,w=Girth(y+.02);var o=new Vector3D(Math.Sin(t),0,.82*Math.Cos(t));bool front=Math.Cos(t)>.35;
                Quill(front?(r%2==0?b.breast:Dim(b.breast,.92)):r%2==0?b.back:b.mid,front?Dim(b.breast,.75):b.back,P(0,y+.034,0)+o*(w*.92),P(0,y-.030,0)+o*(w*1.13+.004),.024,o);
            }
            // Ruff hides where neck meets wings.
            for(int j=0;j<16;j++){double t=j*.3927;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));Quill(j%2==0?b.tip:b.mid,b.mid,P(0,.668,.002)+o*.020,P(0,.600-.022*Math.Max(0,Math.Cos(t)),.002)+new Vector3D(o.X*.092,0,o.Z*.074),.024,o+new Vector3D(0,.6,0));}
            Bone(g,P(0,.36,-.04),X1,4,16,-18,10,14,b.lag+.5);
            int n=b.kind==2?2:7;
            for(int j=0;j<n;j++){double q=n==2?(j==0?-1:1):(j-3)/3.0;var e=n==2?P(.10*q,.360-tail*.75,-.055-tail*.95):P(.115*q*tail/.20,.360-tail*(.80-.10*q*q),-.050-tail*(.62-.12*q*q));Quill(b.tip,b.mid,P(.014*q,.385,-.045),e,n==2?.022:.030,new Vector3D(0,.5,-1));Quill(b.back,b.mid,P(.014*q,.392,-.050),P(.014*q,.392,-.050)+(e-P(.014*q,.392,-.050))*.55+new Vector3D(0,.004,-.012),.028,new Vector3D(0,.5,-1));}
            if(n==2)for(int j=-1;j<2;j++)Quill(b.back,b.mid,P(.016*j,.385,-.045),P(.030*j,.330-tail*.25,-.055-tail*.45),.026,new Vector3D(0,.5,-1));
            return chest;
        }
        void BirdHead(Seat chest,Bird b,double pitchUp,double yaw,double roll){
            const double k=.56,y=.790,z=.016;
            Bone(chest.g,P(0,.690,0),new Vector3D(1,.4,0),2.4,-10,10,-18,24,b.lag+.3);var bone=Here();
            Posed(bone.g,Turn(X1,pitchUp,P(0,.70,0)),Turn(Z1,roll,P(0,.70,0)),Turn(YAxis,yaw,P(0,.70,0)));var seat=Here();
            Tube(b.face,1,0,.650,.002,.026,.026,0,.735,.008,.024,.025);Visage(0,y,z,k,b.face,b.lip,b.iris,b.back,true,.94);
            HairCap(b.kind==0?b.tip:b.back,0,y,z,k);
            if(b.kind==0){
                // Eagle: pale mane swept back, gold beak set on the brow.
                for(int r=0;r<4;r++)for(int j=0;j<9;j++){double t=1.15+j*.505,sx=Math.Sin(t),cz=Math.Cos(t),yy=y+.088-.045*r;Quill((r+j)%3==0?Dim(b.tip,.88):b.tip,b.mid,P(.060*sx,yy,z-.018+.058*cz),P(.100*sx,yy-.075,z-.040+.110*cz),.026,new Vector3D(sx,.4,cz));}
                for(int j=0;j<7;j++){double q=(j-3)/3.0;Quill(b.tip,b.mid,P(.030*q,y+.092,z+.040),P(.062*q,y+.150-.030*q*q,z-.120),.022,new Vector3D(q*.6,1,0));}
                Tube(gold,1,-.074,y+.046,z+.016,.006,.007,-.046,y+.064,z+.056,.007,.007,0,y+.070,z+.074,.009,.008,.046,y+.064,z+.056,.007,.007,.074,y+.046,z+.016,.006,.007);
                Tube(gold,1,0,y+.086,z+.056,.017,.012,0,y+.082,z+.086,.013,.013,0,y+.066,z+.106,.008,.008,0,y+.048,z+.106,.001,.001);
            }else if(b.kind==1){
                // Owl: heart-shaped disc round the face, two tufts, spotted hood.
                for(int j=0;j<26;j++){double t=j*.24166,cx=Math.Sin(t),cy=Math.Cos(t),dip=.020*Math.Exp(-t*t*5)+.020*Math.Exp(-(t-6.2832)*(t-6.2832)*5);Quill(j%2==0?b.breast:b.tip,b.mid,P(.056*cx,y+.004+.076*cy-dip,z+.040),P(.116*cx,y+.004+.124*cy-dip*1.6,z+.030),.019,Z1);Quill(b.back,b.mid,P(.090*cx,y+.004+.100*cy-dip,z+.022),P(.128*cx,y+.004+.140*cy-dip*1.5,z+.006),.018,Z1);}
                foreach(int s in both){Quill(b.back,b.mid,P(.050*s,y+.090,z+.012),P(.108*s,y+.205,z-.020),.024,new Vector3D(0,.2,1));Quill(b.tip,b.mid,P(.050*s,y+.090,z+.022),P(.094*s,y+.170,z+.000),.014,new Vector3D(0,.2,1));}
                for(int r=0;r<4;r++)for(int j=0;j<7;j++){double t=1.75+j*.462,sx=Math.Sin(t),cz=Math.Cos(t),yy=y+.090-.050*r;Quill((r+j)%2==0?b.back:b.mid,b.mid,P(.064*sx,yy,z-.012+.064*cz),P(.090*sx,yy-.070,z-.018+.092*cz),.030,new Vector3D(sx,.3,cz));}
            }else{
                // Swallow: smooth cap, rust throat, long twin streamers.
                for(int r=0;r<3;r++)for(int j=0;j<9;j++){double t=1.15+j*.505,sx=Math.Sin(t),cz=Math.Cos(t),yy=y+.080-.050*r;Quill((r+j)%3==0?b.mid:b.back,b.mid,P(.064*sx,yy,z-.016+.062*cz),P(.082*sx,yy-.080,z-.026+.088*cz),.026,new Vector3D(sx,.2,cz));}
                for(int j=0;j<7;j++){double q=(j-3)/3.0;Quill(j%2==0?b.back:b.mid,b.back,P(.012*q,y+.100,z+.010),P(.062*q,y+.034+.012*Math.Abs(q),z+.074-.024*q*q),.018,new Vector3D(q*.6,.4,1));}
                foreach(int s in both){Quill(b.breast,b.breast,P(.064*s,y+.022,z+.040),P(.090*s,y+.050,z-.080),.011,new Vector3D(s,.3,0));Quill(b.back,b.mid,P(.030*s,y+.080,z-.040),P(.105*s,y+.120,z-.250),.020,new Vector3D(0,1,.2));Quill(b.mid,b.back,P(.020*s,y+.090,z-.040),P(.050*s,y+.170,z-.210),.018,new Vector3D(0,1,.2));}
                for(int j=0;j<7;j++){double q=(j-3)/3.0;Quill(b.breast,Dim(b.breast,.8),P(.022*q,.715,.026-.006*q*q),P(.060*q,.625,.074-.030*q*q),.018,new Vector3D(q*.4,.3,1));}
            }
            if(b.kind==0){headSeat=seat;headAt=P(0,y,z);}
        }
        void ThreeBirds(){
            string rock="#565B6E",pale="#7A8196",dark="#3E4254";
            // Basalt columns, tallest in the middle.
            double[] col={0,.030,.250, .105,-.075,.150, -.105,-.085,.130, .050,.050,.115, -.060,-.055,.170, .160,.025,.075, -.165,.010,.050, .215,-.070,.060, -.215,-.080,.075, .105,.125,.045, -.110,.120,.035, 0,.135,.060, 0,-.150,.085, .265,.040,.030, -.270,.020,.045};
            for(int j=0;j<col.Length/3;j++){double x=col[3*j],zz=col[3*j+1],y=col[3*j+2];Rod(j%3==0?rock:j%3==1?dark:Dim(rock,.88),P(x,0,zz),P(x,y-.008,zz),.066,.064,6);Rod(pale,P(x,y-.010,zz),P(x,y,zz),.063,.056,6);Egg(pale,x,y-.004,zz,.050,.006,.046);}
            // What is left of a tunneller: a snapped drill.
            Rod(steel,P(.080,.050,.170),P(.225,.062,.225),.040,.002,10);for(int j=0;j<4;j++){double t=j*.22;var p=P(.080+.145*t,.050+.012*t,.170+.055*t);Rod(brass,p,p+new Vector3D(.010,.001,.004),.044*(1-t)+.002,.042*(1-t)+.002,10);}Rod(ink,P(.052,.046,.160),P(.082,.050,.171),.026,.030,7);

            var eagle=new Bird{kind=0,back="#6B4226",mid="#B9803A",tip="#F3E8D0",breast="#D9A85A",face="#D9A078",leg="#E2A83A",claw="#2A2530",lip="#A8484A",iris="#D88A1E",lag=0};
            var owl=new Bird{kind=1,back="#8C6A48",mid="#C9A878",tip="#F1E4CC",breast="#FBF5E8",face="#F2CDB0",leg="#D8B48A",claw="#3A3038",lip="#B5585A",iris="#4A2C1A",lag=1.3};
            var swallow=new Bird{kind=2,back="#23407E",mid="#4F86CC",tip="#2C2F55",breast="#D2622E",face="#8E5A40",leg="#5A4A58",claw="#1E1C28",lip="#7E3A3E",iris="#3FA07A",lag=2.5};

            // Eagle: upright on the summit, wings lifted wide.
            var g=Posed(root,new ScaleTransform3D(.92,.92,.92),new TranslateTransform3D(-.010,.250,.022));
            foreach(int s in both)BirdLeg(eagle,s,P(.042*s,.365,0),P(.060*s,.235,.050),P(.060*s,.105,-.030),P(.050*s,.014,.004),0);
            var chest=BirdBody(g,eagle,.20);foreach(int s in both)ArmWing(chest.g,eagle,s,P(.066*s,.598,-.006),P(.165*s,.655,-.050),P(.250*s,.785,-.060),new Vector3D(.45*s,-1,-.10),new Vector3D(.62*s,1,-.12),.270,1.10,16,-44);
            BirdHead(chest,eagle,-3,6,0);chestAt=P(0,.76,.04);

            // Owl: crouched low on the left, wings mantled like a cloak.
            g=Posed(root,new ScaleTransform3D(.86,.86,.86),Turn(YAxis,-20,P(0,0,0)),new TranslateTransform3D(-.225,.048,.060));
            foreach(int s in both)BirdLeg(owl,s,P(.048*s,.260,-.010),P(.092*s,.205,.075),P(.080*s,.095,-.015),P(.072*s,.014,.030),0);
            g=Posed(g,Turn(X1,14,P(0,.36,0)),new TranslateTransform3D(0,-.105,-.010));
            chest=BirdBody(g,owl,.15);foreach(int s in both)ArmWing(chest.g,owl,s,P(.066*s,.598,-.004),P(.155*s,.610,.000),P(.190*s,.560,.070),new Vector3D(-.02*s,-1,-.18),new Vector3D(.55*s,-.75,.10),.235,1.28,28,-58);
            BirdHead(chest,owl,-10,8,-9);

            // Swallow: leaping off the right side, legs tucked, sickle wings.
            g=Posed(root,new ScaleTransform3D(.84,.84,.84),Turn(X1,24,P(0,.34,0)),Turn(Z1,-24,P(0,.34,0)),Turn(YAxis,24,P(0,0,0)),new TranslateTransform3D(.275,.130,.085));
            Bone(g,P(0,.36,0),X1,3,8,-26,8,16,2.5);
            foreach(int s in both)BirdLeg(swallow,s,P(.040*s,.365,0),P(.056*s,s>0?.275:.250,s>0?.085:.050),P(.054*s,s>0?.170:.130,s>0?.000:-.045),P(.052*s,s>0?.095:.040,s>0?.055:-.010),.85);
            chest=BirdBody(g,swallow,.24);foreach(int s in both)ArmWing(chest.g,swallow,s,P(.064*s,.598,-.006),s>0?P(.150,.650,-.030):P(-.150,.590,-.050),s>0?P(.205,.735,-.070):P(-.215,.600,-.120),s>0?new Vector3D(.55,-.75,-.45):new Vector3D(-.15,-.85,-.45),s>0?new Vector3D(1.0,.50,-.50):new Vector3D(-.80,-.25,-.85),.225,.82,22,-52);
            BirdHead(chest,swallow,-16,-6,8);
            Body();Drive(P(0,0,0),-2,4,-6);
        }
    }
}
