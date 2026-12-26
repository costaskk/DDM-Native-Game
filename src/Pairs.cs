using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// The two elf pairs. Each partner has their own build, clothes, pose and tool.
// Original designs from name, type and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> pairs=new HashSet<int>{156,332};
        void Pair(int id){if(id==156)SunAndMoon();else DoubleAct();Body();}

        // Palm and fingers along d. Thumb points towards side.
        void Grip(string color,Point3D p,Vector3D d,Vector3D side,double k,bool closed){
            d.Normalize();side-=d*Vector3D.DotProduct(side,d);side.Normalize();var up=Vector3D.CrossProduct(d,side);
            var q=p+d*(.030*k);Tube(color,1,p.X,p.Y,p.Z,.017*k,.017*k,q.X,q.Y,q.Z,.025*k,.022*k);Egg(color,q.X,q.Y,q.Z,.025*k,.025*k,.025*k);
            for(int j=0;j<4;j++){
                double o=(j-1.5)*.013*k;var b=q+d*(.014*k)+side*o;var m=b+d*((closed?.014:.026)*k)+up*((closed?.022:.004)*k)+side*(o*.25);var e=closed?b+up*(.036*k)-d*(.010*k):m+d*(.026*k)+up*(.008*k)+side*(o*.35);
                Tube(color,1,b.X,b.Y,b.Z,.0085*k,.0085*k,m.X,m.Y,m.Z,.0080*k,.0080*k,e.X,e.Y,e.Z,.0055*k,.0055*k);
            }
            var t=q-d*(.006*k)+side*(.018*k);var n=t+side*(.020*k)+d*(.014*k)+up*(.010*k);var f=n+d*(.016*k)+up*((closed?.012:0)*k);Tube(color,1,t.X,t.Y,t.Z,.0095*k,.0095*k,n.X,n.Y,n.Z,.0085*k,.0085*k,f.X,f.Y,f.Z,.0055*k,.0055*k);
        }
        void Sleeve(string color,string trim,Point3D from,Point3D bend,Point3D to,double r,double cuff){
            var d=to-bend;d.Normalize();var m=bend+(to-bend)*.55;
            Tube(color,1,from.X,from.Y,from.Z,r*1.15,r*1.15,(from.X+bend.X)*.5,(from.Y+bend.Y)*.5,(from.Z+bend.Z)*.5,r*1.02,r*1.02,bend.X,bend.Y,bend.Z,r*.95,r*.95,m.X,m.Y,m.Z,(r*.9+cuff)*.5,(r*.9+cuff)*.5,to.X,to.Y,to.Z,cuff,cuff);
            var e=to-d*.006;var g=to+d*.010;Tube(trim,1,e.X,e.Y,e.Z,cuff*1.10,cuff*1.10,g.X,g.Y,g.Z,cuff*1.10,cuff*1.10);
        }
        void PointedEars(string color,double x,double y,double z,double k,double lift){
            foreach(int s in both){
                Tube(color,1,x+s*.100*k,y-.012*k,z-.005*k,.022*k,.034*k,x+s*.165*k,y+(.020+.03*lift)*k,z-.045*k,.013*k,.032*k,x+s*.240*k,y+(.050+.085*lift)*k,z-.085*k,.008*k,.018*k,x+s*.310*k,y+(.070+.160*lift)*k,z-.120*k,.001*k,.001*k);
                Tube(Dim(color,.82),1,x+s*.122*k,y+.002*k,z+.018*k,.006*k,.012*k,x+s*.175*k,y+(.024+.03*lift)*k,z-.020*k,.005*k,.014*k,x+s*.235*k,y+(.050+.080*lift)*k,z-.066*k,.001*k,.001*k);
            }
        }
        void HairCap(string color,double x,double y,double z,double k){
            Tube(color,1,x,y-.020*k,z-.055*k,.128*k,.110*k,x,y+.060*k,z-.040*k,.142*k,.142*k,x,y+.130*k,z-.030*k,.126*k,.138*k,x,y+.190*k,z-.032*k,.055*k,.065*k);
        }
        void Crescent(string light,string dark,Point3D at,Vector3D e1,Vector3D e2,double R,double w){
            Sheet(light,dark,4,24,(u,v)=>{double t=-2.05+4.1*u,g=w*Math.Max(.02,Math.Cos(t*.765));return at+(e1*Math.Cos(t)+e2*Math.Sin(t))*(R+(v-.5)*2*g);},.010);
        }
        // Open-fronted coat from the waist to the hem, with a contrasting edge.
        void Skirts(string color,string lining,string edge,double y0,double y1,double r0,double r1,double gap,int folds,double cut){
            Func<double,double,double,Point3D> hang=(u,v,o)=>{double t=6.28319-gap-u*(6.28319-2*gap),low=y1+cut*(1-Math.Cos(t))*.5,r=r0+(r1-r0)*Math.Pow(v,1.25)+.075*r1*Math.Cos(t*folds)*v+o;return P(r*Math.Sin(t),y0+(low-y0)*v,r*.92*Math.Cos(t));};
            Sheet(color,lining,12,48,(u,v)=>hang(u,v,0),.006);
            Sheet(edge,edge,2,48,(u,v)=>hang(u,.92+.085*v,.004),.012);
            foreach(int s in both)Sheet(edge,edge,12,1,(u,v)=>hang(s<0?.030*u:1-.030*u,v,.004),s<0?.010:-.010);
        }
        void Torso(string color,double lean){
            Tube(color,1,0,.430,0,.068,.056,0,.480,lean*.1,.061,.050,0,.540,lean*.4,.074,.056,0,.595,lean*.8,.086,.058,0,.640,lean,.070,.046,0,.662,lean,.036,.034);
        }

        // #156: one draws on the sun, the other on the moon. They fight back to back.
        void SunAndMoon(){
            string wine="#8A2F45",cream="#F0E2C4",amber="#F0B03C",night="#2C3A66",silver="#CBD6E8",sky="#7FA6D8",fair="#EFC09A",brown="#A46B4C",copper="#C8622E",black="#2B2A3A";
            flesh=brown;
            // Shared circle: half daylight, half moonlight.
            Bone(root,P(0,0,0),YAxis,12,40,120,10,40);
            for(int half=0;half<2;half++){var ring=new List<double>();for(int j=0;j<=18;j++){double t=half*3.14159+j*.17453;ring.AddRange(new[]{.335*Math.Sin(t),.012,.335*Math.Cos(t),.011,.008});}Tube(half==0?amber:sky,1,ring.ToArray());}
            for(int j=0;j<10;j++){double t=j*.62832+.31;Edge(j<5?amber:silver,j<5?Dim(amber,.7):sky,P(.335*Math.Sin(t),.012,.335*Math.Cos(t)),P(.400*Math.Sin(t),.012,.400*Math.Cos(t)),new Vector3D(.020*Math.Cos(t),0,-.020*Math.Sin(t)),new Vector3D(0,.010,0),.15);}

            // Sun: tall, long coat, braid to the knee, one hand lifting a small star.
            var sun=Posed(root,Turn(YAxis,-24,P(0,0,0)),new TranslateTransform3D(-.150,0,-.030));
            foreach(int s in both){Tube(cream,1,.040*s,.430,0,.046,.050,.048*s,.230,.010,.036,.040,.050*s,.060,.010+.03*s,.028,.030);Tube(copper,1,.050*s,.070,.008+.03*s,.032,.034,.052*s,.022,.030+.03*s,.030,.036,.054*s,.014,.080+.03*s,.020,.014);}
            pleat=.05;Tube(cream,1,0,.060,.004,.108,.100,0,.200,.004,.088,.082,0,.340,0,.070,.064,0,.440,0,.060,.052);pleat=0;
            Bone(sun,P(0,.44,0),new Vector3D(.3,1,0),1.4,-14,16,-10,12);var a0=Here();trunkSeat=a0;
            Skirts(wine,amber,amber,.468,.030,.066,.180,.42,7,-.010);
            Torso(wine,.004);
            foreach(int s in both)Tube(amber,1,.050*s,.640,.034,.007,.006,.030*s,.560,.062,.007,.006,.012*s,.470,.054,.007,.006);
            Tube(cream,1,0,.650,.030,.016,.010,0,.575,.056,.022,.010,0,.480,.050,.008,.008);
            Tube(amber,1,0,.452,.002,.070,.060,0,.476,.002,.068,.058);Egg("#D9483A",0,.464,.062,.016,.018,.010);foreach(int s in both)Sheet(amber,Dim(amber,.7),8,2,(u,v)=>P(.012*s+(u-.5)*.026+.020*s*v,.455-.190*v,.066+.030*v),.004);
            // Capelet cut into sun rays and a standing collar.
            Sheet(amber,wine,6,40,(u,v)=>{double t=-u*6.28319,r=.040+.090*Math.Pow(v,.8),ray=((int)(u*40+.5)%4==0?.026:(int)(u*40+.5)%4==2?-.016:.004)*v;return P((r+ray*.6)*1.06*Math.Sin(t),.672-.074*v*v-ray-.006,.004+(r+ray*.6)*.80*Math.Cos(t));},.006);
            Sheet(wine,amber,5,20,(u,v)=>{double t=6.28319-.95-u*4.38;return P((.038+.042*v)*Math.Sin(t),.660+.085*v*(1-.25*Math.Cos(t)),.002+(.036+.042*v)*Math.Cos(t));},.006);
            Bone(a0.g,P(-.080,.625,.004),new Vector3D(1,0,.5),2,24,-38,10,16,.6);
            Sleeve(wine,amber,P(-.078,.628,.004),P(-.185,.625,.010),P(-.255,.745,.045),.030,.044);Grip(fair,P(-.255,.747,.046),new Vector3D(-.20,1,.25),new Vector3D(1,0,.2),1,false);
            var star=P(-.285,.905,.085);Egg("#FFF1B8",star.X,star.Y,star.Z,.034,.034,.034);for(int j=0;j<12;j++){double t=j*.5236,len=j%2==0?.092:.064;var d=new Vector3D(Math.Cos(t),Math.Sin(t),0);Edge(j%2==0?amber:"#F0703A",Dim(amber,.75),star+d*.030,star+d*len,new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.013,new Vector3D(0,0,.010),.15);}
            Bone(a0.g,P(.080,.625,.004),new Vector3D(1,-.3,0),2,-10,20,10,16,1.2);
            Sleeve(wine,amber,P(.078,.628,.004),P(.125,.520,.030),P(.070,.470,.130),.030,.044);Grip(fair,P(.069,.469,.133),new Vector3D(-.5,.1,1),new Vector3D(.2,1,0),1,false);
            Bone(a0.g,P(0,.690,0),new Vector3D(1,.4,0),1.8,-10,8,-16,24,.5);var h0=Here();double k=.54,y=.795,z=.012;
            Tube(fair,1,0,.650,.002,.025,.025,0,.735,.006,.023,.024);Visage(0,y,z,k,fair,"#B5484A","#B87A22",copper,true,.92);PointedEars(fair,0,y,z,k*.88,.7);
            HairCap(copper,0,y,z,k);
            for(int j=0;j<9;j++){double q=(j-4)/4.0;Quill(j%2==0?copper:Dim(copper,1.18),Dim(copper,.7),P(.012+.030*q,y+.098,z+.030),P(.070*q+.004*Math.Sign(q),y+.030-.075*q*q,z+.076-.036*q*q),.017,new Vector3D(q*.6,.3,1));}
            foreach(int s in both)Tube(copper,1,.058*s,y+.060,z+.028,.016,.018,.068*s,y-.020,z+.022,.014,.014,.064*s,y-.100,z+.034,.011,.010,.074*s,y-.170,z+.052,.001,.001);
            Tube(gold,1,-.076,y+.040,z+.010,.004,.005,-.050,y+.042,z+.060,.004,.005,0,y+.034,z+.080,.005,.006,.050,y+.042,z+.060,.004,.005,.076,y+.040,z+.010,.004,.005);Egg("#D9483A",0,y+.036,z+.085,.008,.011,.005);
            Bone(h0.g,P(0,y-.02,z-.075),new Vector3D(.6,0,1),4,-12,20,-10,18,1);
            for(int j=0;j<11;j++){double q=j/10.0,x=.018*Math.Sin(q*4),v=y-.015-.500*q,w=z-.082-.075*Math.Sin(q*2.4);foreach(int s in both)Egg(j%2==(s>0?0:1)?copper:Dim(copper,1.18),x+.010*s,v,w,.021-.006*q,.030,.020-.006*q);}
            Tube(gold,1,-.014,y-.520,z-.130,.015,.015,-.014,y-.540,z-.132,.015,.015);Tube(copper,1,-.014,y-.540,z-.132,.014,.014,-.016,y-.580,z-.130,.018,.016,-.020,y-.640,z-.122,.001,.001);

            // Moon: lower and wider stance, short coat, cropped hair, crescent blade.
            var moon=Posed(root,new ScaleTransform3D(.96,.96,.96),Turn(YAxis,30,P(0,0,0)),new TranslateTransform3D(.155,-.012,.030));
            foreach(int s in both){
                double fz=s>0?.150:-.125,fx=.085*s;Bone(moon,P(.040*s,.435,0),X1,.4*s,3*s,-9*s,5,20);
                Tube(night,1,.040*s,.445,0,.050,.054,.066*s,.340,fz*.55,.043,.046,.078*s,.240,fz*(s>0?.95:.55),.033,.036);
                Tube(black,1,.077*s,.260,fz*(s>0?.95:.58),.040,.041,.080*s,.150,fz*(s>0?.98:.85),.034,.036,.084*s,.060,fz,.027,.030);Tube(silver,1,.077*s,.254,fz*(s>0?.95:.58),.043,.044,.077*s,.268,fz*(s>0?.95:.57),.043,.044);
                Tube(black,1,fx,.060,fz-.006,.028,.032,fx,.022,fz+.012,.029,.040,fx*1.05,.016,fz+.074,.021,.016);
            }
            Bone(moon,P(0,.42,0),new Vector3D(.4,1,0),1.6,16,-20,-10,14,.8);var b0=Here();
            Skirts(night,sky,silver,.470,.265,.068,.142,.55,6,-.075);Torso(night,.012);
            Tube(black,1,0,.446,.002,.072,.061,0,.480,.002,.066,.056);Crescent(silver,sky,P(0,.464,.066),X1,Y1,.017,.006);
            Tube(silver,1,-.066,.630,.036,.007,.006,-.010,.560,.070,.007,.006,.054,.480,.046,.007,.006);for(int j=0;j<4;j++)Egg(silver,-.046+.026*j,.602-.034*j,.064-.002*j,.0065,.0065,.005);
            Tube(night,1,0,.655,.010,.036,.034,0,.690,.010,.030,.030);Tube(silver,1,0,.690,.010,.032,.032,0,.697,.010,.032,.032);
            // Plated shoulder shaped like a waning moon.
            for(int j=0;j<3;j++)Sheet(j%2==0?silver:sky,night,5,10,(u,v)=>{double t=(u-.5)*2.5,p=.25+1.0*v;double r=.058-.004*j;return P(-.088-r*Math.Sin(p)*Math.Cos(t)*1.05-.006*j,.622-.026*j+r*Math.Cos(p),.012-r*Math.Sin(p)*Math.Sin(t)*1.2);},.006);
            Bone(b0.g,P(-.080,.620,.010),new Vector3D(1,-.2,0),2,24,-16,10,16,.3);var cast=Here();
            Sleeve(night,silver,P(-.078,.622,.010),P(-.115,.530,.100),P(-.080,.520,.215),.029,.025);Grip(brown,P(-.080,.521,.218),new Vector3D(.05,.25,1),new Vector3D(1,.2,0),1,false);
            var pearl=P(-.075,.570,.355);Egg("#EAF3FF",pearl.X,pearl.Y,pearl.Z,.036,.036,.036);Egg(glow,pearl.X,pearl.Y,pearl.Z,.040,.012,.040);Crescent(silver,sky,pearl,Y1,X1,.070,.018);Crescent(silver,sky,pearl,new Vector3D(0,-.5,.86),X1,.070,.012);
            headSeat=cast;headAt=P(pearl.X,pearl.Y,pearl.Z-.10);snout=.10;
            Bone(b0.g,P(.080,.620,.010),new Vector3D(.8,-.5,-.3),2,-22,46,10,16,.9);
            Sleeve(night,silver,P(.078,.622,.010),P(.170,.590,-.020),P(.235,.680,-.015),.029,.025);Grip(brown,P(.236,.682,-.015),new Vector3D(.6,.8,-.05),new Vector3D(.5,-.3,-.8),1,true);
            var haft=P(.258,.713,-.010);{var g0=haft-new Vector3D(.055,-.030,0);var g1=haft+new Vector3D(.055,-.030,0);var g2=haft+new Vector3D(.112,-.034,0);var g3=haft+new Vector3D(.146,.006,0);Rod(black,g0,g1,.011,.011);Egg(silver,g0.X,g0.Y,g0.Z,.015,.015,.015);Tube(silver,1,g1.X-.010,g1.Y+.005,g1.Z,.014,.014,g1.X,g1.Y,g1.Z,.014,.014,g2.X,g2.Y,g2.Z,.012,.011,g3.X,g3.Y,g3.Z,.009,.009);}Crescent("#E9F0FB",silver,haft+new Vector3D(.050,.090,0),new Vector3D(.50,.866,0),new Vector3D(-.866,.50,0),.125,.034);
            Bone(b0.g,P(0,.690,.010),new Vector3D(1,-.4,0),1.8,-9,8,-16,24,.9);y=.788;z=.022;
            Tube(brown,1,0,.660,.010,.025,.025,0,.735,.014,.023,.024);Visage(0,y,z,k,brown,"#8E3B46","#5E8FD0",black,true,.94);PointedEars(brown,0,y,z,k*.95,.4);
            HairCap(black,0,y,z,k);
            // Bob, longer on one side, with a pale streak.
            for(int j=0;j<15;j++){double t=1.05+j*.299,sx=Math.Sin(t),cz=Math.Cos(t),drop=.105+.050*(sx>0?sx:0);Tube(j==1||j==2?silver:j%2==0?black:"#3A3950",1,.050*sx,y+.070,z-.016+.056*cz,.021,.017,.078*sx,y+.010,z-.018+.076*cz,.021,.017,.082*sx,y-drop*.62,z-.012+.078*cz,.019,.015,.064*sx,y-drop,z-.006+.066*cz,.004,.004);}
            for(int j=0;j<7;j++){double q=j/6.0;Quill(j==1?silver:j%2==0?black:"#3A3950",black,P(-.036+.030*q,y+.096,z+.028),P(-.062+.128*q,y+.034+.010*Math.Sin(q*3),z+.064+.020*Math.Sin(q*3.1)),.019,new Vector3D(q-.5,.3,1));}
            foreach(int s in both)Rod(silver,P(.066*s,y-.022,z+.002),P(.067*s,y-.060,z+.004),.0035,.0055,6);
            chestAt=P(0,.56,.05);Drive(P(0,0,0),-3,5,-7);
        }

        // Cartoon head: joined eyes, round nose and one of two moods.
        void Comic(double x,double y,double z,double r,string face,string brow,bool merry){
            Egg(face,x,y,z,r,r*(merry?.96:1.22),r*.94);double low=y-r*(merry?.36:.62);Egg(face,x,low,z+r*.20,r*.82,r*.52,r*.76);
            foreach(int s in both){
                Egg("#FFFFFF",x+r*.32*s,y+r*.26,z+r*.66,r*.32,r*(merry?.46:.38),r*.32);Egg(ink,x+r*(.27*s+(merry?.05:0)),y+r*(merry?.27:.36),z+r*.945,r*.11,r*.17,r*.06);Egg("#FFFFFF",x+r*(.23*s+(merry?.05:0)),y+r*(merry?.35:.42),z+r*.995,r*.035,r*.045,r*.02);
                if(!merry)Tube(face,1,x+r*.04*s,y+r*.52,z+r*.90,r*.11,r*.10,x+r*.34*s,y+r*.52,z+r*.93,r*.16,r*.12,x+r*.64*s,y+r*.40,z+r*.68,r*.09,r*.09);
                Tube(brow,1,x+r*.10*s,y+r*(merry?.88:.74),z+r*.78,r*.06,r*.05,x+r*.36*s,y+r*(merry?1.02:.80),z+r*.70,r*.08,r*.06,x+r*.66*s,y+r*(merry?.84:.62),z+r*.60,r*.03,r*.03);
                Egg("#EE8E8A",x+r*.62*s,low+r*.14,z+r*.62,r*.17,r*.12,r*.14);
            }
            Egg(Dim(face,.93),x,y-r*.10,z+r*1.02,r*(merry?.15:.20),r*(merry?.14:.26),r*.20);
            if(merry){
                Sheet("#6E2036","#6E2036",6,14,(u,v)=>{double q=(u-.5)*2,e=1-q*q;return P(x+r*.52*q,low+r*(.10+.10*q*q)-r*.44*v*e,z+r*(.98-.30*q*q)-r*.06*v);},r*.04);
                Sheet("#FFFFFF","#FFFFFF",3,14,(u,v)=>{double q=(u-.5)*2,e=1-q*q;return P(x+r*.50*q,low+r*(.10+.10*q*q)-r*.15*v*e,z+r*(1.03-.30*q*q));},r*.02);Egg("#E8707E",x,low-r*.24,z+r*.97,r*.20,r*.09,r*.05);
            }else Tube("#6E2036",1,x-r*.34,low-r*.16,z+r*.80,r*.035,r*.035,x-r*.12,low-r*.04,z+r*.94,r*.045,r*.04,x+r*.12,low-r*.04,z+r*.94,r*.045,r*.04,x+r*.34,low-r*.18,z+r*.80,r*.035,r*.035);
        }
        void CurlShoe(string color,string bell,double x,double y,double z,double k,int s){
            Tube(color,1,x,y+.020*k,z-.030*k,.026*k,.022*k,x,y+.016*k,z+.040*k,.034*k,.024*k,x+.006*s*k,y+.022*k,z+.115*k,.022*k,.019*k,x+.010*s*k,y+.066*k,z+.150*k,.013*k,.013*k,x+.010*s*k,y+.090*k,z+.118*k,.007*k,.007*k);Egg(bell,x+.010*s*k,y+.090*k,z+.106*k,.013*k,.013*k,.013*k);
        }
        // Striped tube through points, one colour per segment.
        void Stripes(string one,string two,double r0,double r1,int n,params double[] p){
            var path=new List<double>();int m=p.Length/3;for(int i=0;i<m;i++){double r=r0+(r1-r0)*i/(m-1.0);path.AddRange(new[]{p[3*i],p[3*i+1],p[3*i+2],r,r});}var v=path.ToArray();
            for(int j=0;j<n;j++){var q=Along(v,j/(double)n);var e=Along(v,(j+1)/(double)n);Tube(j%2==0?one:two,1,q.Concat(e).ToArray());}
        }

        // #332: a stage act. The long one does the lifting, the round one takes the bow.
        void DoubleAct(){
            string leaf="#3E7A55",mint="#A8D8B0",plum="#8A3F86",rose="#F0A0B8",cream="#FBF1DC",peach="#F6C49C",tan="#D79A6E",straw="#F2C84B",red="#C8443A",wood="#8A5A36";flesh=tan;
            foreach(int s in both){
                double dz=s>0?.060:-.045;Bone(root,P(.045*s,.395,0),X1,1.2*s,6*s,-16*s,6,22);
                Stripes(cream,leaf,.021,.019,9,.042*s,.400,0,.060*s,.240,dz*.7+.012,.056*s,.045,dz);CurlShoe(red,straw,.058*s,.004,dz,1.15,s);
            }
            Bone(root,P(0,.38,0),new Vector3D(1,.5,0),2.2,-14,18,-14,18);var low=Here();trunkSeat=low;
            // Tail coat over a barrel-striped shirt.
            Tube(cream,1,0,.360,0,.058,.052,0,.440,0,.066,.058,0,.540,0,.064,.054,0,.615,0,.070,.052,0,.650,0,.034,.032);
            Sheet(leaf,Dim(leaf,.7),12,30,(u,v)=>{double t=6.28319-.50-u*5.283,back=(1-Math.Cos(t))*.5,y=.632-(.250+.200*back*back)*v,r=.062+.012*Math.Sin(v*3.1)+.030*v*back;return P(r*1.12*Math.Sin(t),y,r*.95*Math.Cos(t));},.007);
            foreach(int s in both){Sheet(mint,leaf,6,3,(u,v)=>P(s*(.012+.040*u*(1-.55*v)+.010*v),.632-.150*v,.057+.012*Math.Sin(v*3)-.014*u),s*-.006);Tube(red,1,.004*s,.628,.066,.007,.007,.040*s,.644,.066,.018,.010,.052*s,.626,.060,.012,.008);}
            Egg(red,0,.630,.070,.012,.013,.010);for(int j=0;j<3;j++)Egg(straw,0,.565-.050*j,.066,.009,.009,.006);
            {   // Mallet arm.
                Bone(low.g,P(.070,.610,0),X1,3,-34,78,14,20,.3);
                Sleeve(leaf,mint,P(.070,.612,0),P(.165,.520,.020),P(.225,.470,.110),.026,.028);Egg("#FFFFFF",.236,.466,.134,.034,.034,.034);for(int j=0;j<3;j++)Egg("#FFFFFF",.216,.482-.020*j,.150,.018,.012,.018);
                Stripes(wood,Dim(wood,1.25),.0135,.0135,7,.205,.330,.165,.300,.780,.055);
                var at=P(.312,.835,.042);var axis=new Vector3D(.30,-.02,1);axis.Normalize();var p=at-axis*.120;var q=at+axis*.120;
                Tube(red,.92,p.X,p.Y,p.Z,.078,.078,at.X,at.Y,at.Z,.070,.070,q.X,q.Y,q.Z,.078,.078);
                foreach(int s in both){var e=at+axis*(.104*s);var f=at+axis*(.128*s);Tube(straw,.92,e.X,e.Y,e.Z,.082,.082,f.X,f.Y,f.Z,.082,.082);var g=at+axis*(.142*s);Egg(wood,g.X,g.Y,g.Z,.056,.056,.012);}
                for(int j=0;j<4;j++){var g=at+axis*(-.060+.040*j);Tube(j%2==0?cream:red,.92,g.X-axis.X*.008,g.Y,g.Z-axis.Z*.008,.0745,.0745,g.X+axis.X*.008,g.Y,g.Z+axis.Z*.008,.0745,.0745);}
            }
            // Weary face, moustache-flat hair, ears drooping under the load.
            Bone(low.g,P(0,.655,.02),new Vector3D(1,.3,0),2,-8,8,-12,18,.5);
            Tube(tan,1,0,.640,.010,.024,.024,0,.690,.024,.024,.024);Comic(0,.745,.045,.072,tan,"#6E4A2E",false);PointedEars(tan,0,.745,.040,.62,-.55);
            for(int j=0;j<9;j++){double t=(j-4)*.40;Quill(j%2==0?"#8A6238":"#A3764A","#5E4226",P(.020*Math.Sin(t),.835,.030),P(.090*Math.Sin(t),.782-.012*Math.Abs(j-4)*.5,.040+.080*Math.Cos(t)),.030,new Vector3D(Math.Sin(t),.6,.5));}
            Tube("#8A6238",1,0,.715,-.004,.070,.050,0,.765,.010,.080,.066,0,.808,.030,.076,.070,0,.846,.036,.046,.044);

            // Passenger, legs over the shoulders and held by one ankle.
            Bone(low.g,P(0,.70,-.055),new Vector3D(.8,.2,.5),4.5,-16,20,-20,26,1);var top=Here();
            foreach(int s in both){Stripes(rose,cream,.026,.022,6,.045*s,.800,-.045,.092*s,.745,.020,.094*s,.665,.092,.088*s,.590,.100);CurlShoe(plum,straw,.088*s,.548,.104,.86,s);}
            {   Bone(low.g,P(-.070,.610,0),X1,1.5,6,-6,8,12,.7);Sleeve(leaf,mint,P(-.070,.612,0),P(-.175,.535,.030),P(-.150,.585,.105),.026,.028);Egg("#FFFFFF",-.122,.602,.118,.034,.030,.030);for(int j=0;j<3;j++)Egg("#FFFFFF",-.092,.618-.017*j,.128,.018,.010,.014);Sit(top);}
            Egg(plum,0,.880,-.055,.100,.108,.094);Egg(cream,0,.885,-.012,.066,.084,.058);for(int j=0;j<3;j++)Egg(straw,0,.930-.040*j,.045-.003*j,.011,.011,.008);
            Sheet(plum,rose,5,40,(u,v)=>{double t=-u*6.28319,r=.090+.052*v+.012*Math.Cos(t*10)*v;return P(r*Math.Sin(t),.840-.048*v,-.055+r*.94*Math.Cos(t));},.006);
            for(int r=0;r<2;r++)Sheet(cream,rose,3,40,(u,v)=>{double t=-u*6.28319,q=.034+(.050-.012*r)*v+.010*Math.Cos(t*11+r*1.5)*v;return P(q*Math.Sin(t),.980+.012*r-.018*v,-.040+q*Math.Cos(t));},.005);
            foreach(int s in both){
                bool wand=s<0;Bone(top.g,P(.085*s,.935,-.050),wand?new Vector3D(1,0,.3):Z1,7*s,wand?24:20*s,wand?-30:-34*s,12,20,s+.4);
                var hand=wand?P(-.235,1.050,.060):P(.240,1.015,.030);Sleeve(plum,rose,P(.082*s,.938,-.050),P(.175*s,.930,-.010),hand,.030,.032);
                Egg("#FFFFFF",hand.X+.012*s,hand.Y+.026,hand.Z+.014,.034,.034,.030);
                if(wand){for(int j=0;j<3;j++)Egg("#FFFFFF",hand.X+.014,hand.Y+.040-.018*j,hand.Z+.034,.017,.011,.015);var tip=hand+new Vector3D(-.055,.165,.050);Rod(ink,hand+new Vector3D(.008,-.025,0),tip,.009,.008);Egg("#FFFFFF",tip.X,tip.Y,tip.Z,.012,.012,.012);for(int j=0;j<5;j++){double t=j*1.25664+.314;Edge(straw,Dim(straw,.75),tip+new Vector3D(Math.Cos(t),Math.Sin(t),0)*.010,tip+new Vector3D(Math.Cos(t),Math.Sin(t),0)*.066,new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.022,new Vector3D(0,0,.012),.10);}}
                else for(int j=0;j<4;j++){double t=-.75+.45*j;Tube("#FFFFFF",1,hand.X+.012,hand.Y+.030,hand.Z+.014,.013,.013,hand.X+.012+.064*Math.Sin(t+.5),hand.Y+.030+.064*Math.Cos(t+.5),hand.Z+.026,.012,.012);}
            }
            Bone(top.g,P(0,.985,-.040),new Vector3D(.7,0,1),5,-12,14,-18,26,1.4);var head=Here();
            Comic(0,1.080,-.020,.104,peach,"#C08A2A",true);PointedEars(peach,0,1.085,-.030,.80,.6);
            Tube(straw,1,0,1.060,-.070,.092,.066,0,1.130,-.052,.103,.086,0,1.180,-.036,.074,.072,0,1.200,-.032,.030,.030);
            for(int j=0;j<7;j++){double t=(j-3)*.42;Egg(j%2==0?straw:Dim(straw,1.10),.080*Math.Sin(t),1.172-.010*Math.Abs(j-3),.000+.060*Math.Cos(t),.030,.026,.028);}
            foreach(int s in both){
                Bone(head.g,P(.095*s,1.130,-.060),Z1,9*s,-14*s,22*s,10*s,-18*s,s);Egg(red,.108*s,1.138,-.062,.020,.026,.022);
                var curl=new List<double>();for(int j=0;j<=22;j++){double t=j/22.0,q=t*15;curl.AddRange(new[]{(.135+.055*t)*s+.026*Math.Cos(q)*(1-.4*t),1.140-.190*t,-.062+.026*Math.Sin(q)*(1-.4*t),.016-.010*t,.016-.010*t});}Tube(straw,1,curl.ToArray());
            }
            // Tiny top bow keeps the outline ridiculous.
            Sit(head);foreach(int s in both)Tube(plum,1,.004*s,1.206,-.028,.008,.008,.050*s,1.244,-.028,.026,.012,.066*s,1.206,-.028,.018,.010);Egg(straw,0,1.208,-.024,.014,.014,.012);
            headAt=P(0,.74,.05);chestAt=P(0,.52,.06);Drive(P(0,0,0),-7,12,-10);
        }
    }
}
