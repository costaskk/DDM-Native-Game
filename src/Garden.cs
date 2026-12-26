using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Five flowers, two mushrooms and three penguins. Original designs from name,
// type, traits and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> garden=new HashSet<int>{8,115,159,288,307,310,311,318,320,327};
        void Garden(int id){
            switch(id){
            case 8:CapBoxer();break;
            case 159:CapLancer();break;
            case 288:SnapPod();break;
            case 311:FireLily();break;
            case 318:SecondBloom();break;
            case 320:RoseHydra();break;
            case 327:RosePeacock();break;
            case 115:Aviator();break;
            case 307:IceTyrant();break;
            case 310:DrillDiver();break;
            }
            Body();
        }

        // Shared parts.
        Model3DGroup Posed(Model3DGroup parent,params Transform3D[] moves){
            var g=Group();var all=new Transform3DGroup();foreach(var m in moves)all.Children.Add(m);g.Transform=all;parent.Children.Add(g);In(g,extra++);return g;
        }
        static Transform3D Turn(Vector3D axis,double angle,Point3D at){return new RotateTransform3D(new AxisAngleRotation3D(axis,angle),at);}
        // One petal around the axis n. It leaves at angle lean and bends by curl radians along its length.
        void Petal(string front,string back,Point3D at,Vector3D n,double phi,double half,double len,double r0,double lean,double curl,bool sharp,int mesh=7){
            n.Normalize();var e1=Vector3D.CrossProduct(Y1,n);if(e1.Length<.05)e1=X1;e1.Normalize();var e2=Vector3D.CrossProduct(n,e1);
            if(Math.Abs(curl)<.05)curl=.05;
            Sheet(front,back,mesh,mesh,(u,v)=>{
                double k=(u-.5)*2,t=sharp?v:v*(1-.15*k*k),w=sharp?Math.Pow(Math.Sin(Math.PI*Math.Min(.985,.12+.88*v)),.85):Math.Pow(Math.Sin(Math.PI*(.18+.62*v)),.6);
                double r=r0+len*(Math.Cos(lean)-Math.Cos(lean+curl*t))/curl,y=len*(Math.Sin(lean+curl*t)-Math.Sin(lean))/curl+len*.035*Math.Sin(k*4.4+phi*3)*v*v*v;
                double q=phi+k*half*w;return at+(e1*Math.Cos(q)+e2*Math.Sin(q))*r+n*y;
            },len*.014);
        }
        // Layered rose. Rim radius is about .58 k at open=1.
        void Rose(Point3D at,Vector3D n,double k,string outer,string inner,double open,int layers,bool sepals,int mesh=7){
            n.Normalize();int[] count={3,4,5,6,8};if(layers==4)count=new[]{3,5,6,8};
            for(int i=0;i<layers;i++){
                double o=i/Math.Max(1,layers-1.0);string shell=i%2==0?outer:Dim(outer,1.14);
                for(int j=0;j<count[i];j++)Petal(shell,i%2==0?inner:Dim(inner,.90),at+n*(k*(.045-.045*o)),n,j*6.28319/count[i]+i*.55,3.14159/count[i]*1.42,k*(.40+.06*o),k*(.075+.130*o),.02+.32*o*open,i==0?-.75:(-.55+2.05*o)*open,false,mesh);
            }
            if(sepals)for(int j=0;j<5;j++)Petal(c,Dim(c,1.25),at-n*(k*.03),n,j*1.2566,.30,k*.40,k*.08,.95,.95,true,5);
            if(sepals){var b=at-n*(k*.10);var m=at+n*(k*.03);Tube(c,1,b.X,b.Y,b.Z,k*.06,k*.06,at.X,at.Y,at.Z,k*.13,k*.13,m.X,m.Y,m.Z,k*.11,k*.11);}
        }
        void Thorns(double[] path,double from,double to,int n,double len,string color){
            for(int j=0;j<n;j++){
                double t=from+(to-from)*j/Math.Max(1,n-1.0);var q=Along(path,t);var r=Along(path,Math.Min(1,t+.02));var o=Along(path,Math.Max(0,t-.02));
                var run=new Vector3D(r[0]-o[0],r[1]-o[1],r[2]-o[2]);run.Normalize();var side=Vector3D.CrossProduct(run,Math.Abs(run.Y)<.9?Y1:X1);side.Normalize();var up=Vector3D.CrossProduct(side,run);
                var d=side*Math.Cos(j*2.4)+up*Math.Sin(j*2.4);double g=len*(.55+q[3]*9);var p=P(q[0],q[1],q[2])+d*(q[3]*.75);var m=p+d*(g*.5)+run*(g*.08);var e=p+d*g+run*(g*.42);
                Tube(color,1,p.X,p.Y,p.Z,g*.24,g*.24,m.X,m.Y,m.Z,g*.13,g*.13,e.X,e.Y,e.Z,.001,.001);
            }
        }
        // Strap leaf from a to b, arched by lift and drooping at the end.
        void Strap(string front,string back,Point3D from,Vector3D run,double len,double w,double droop,Vector3D face){
            run.Normalize();var side=Vector3D.CrossProduct(run,face);side.Normalize();
            Sheet(front,back,9,4,(u,v)=>{double k=(u-.5)*2,g=w*Math.Pow(Math.Sin(Math.PI*Math.Min(.985,.16+.84*v)),.7);return from+run*(len*v)-Y1*(droop*v*v*v)+side*(k*g)+face*((1-k*k)*w*.30);},.005);
        }
        // Mushroom cap with a curled rim and gills. Returns its surface for warts and spots.
        Func<double,double,double,Point3D> Cap(double x,double y,double z,double R,double H,double cone,double lip,string outer,string under){
            Func<double,double,double,Point3D> top=(t,v,o)=>{
                double p=v*1.80,round=R*Math.Sin(p),flat=R*Math.Sign(v)*Math.Min(1,Math.Pow(Math.Abs(v),.92)*1.03),r=round+(flat-round)*cone,q=H*Math.Cos(p)*(p>1.5708?.55:1),w=Math.Abs(v),s=H*(1.02-1.12*w+.16*Math.Sin(w*6.28)*(1-w)),wave=v*v*v;
                double g=r*(1+lip*Math.Sin(5*t+1)*wave)+o*Math.Sin(Math.Min(1.57,p));
                return P(x+g*Math.Sin(t),y+q+(s-q)*cone-lip*R*.55*Math.Sin(3*t+.7)*wave+o*Math.Cos(Math.Min(1.57,p)),z+g*Math.Cos(t));};
            Sheet(outer,outer,14,36,(u,v)=>top(-u*6.28319,v,0),.008);
            var rim=top(0,1,0);double low=y-.10*H*(cone>.5?1:0);string deep=Dim(under,.66);
            Sheet(deep,deep,2,30,(u,v)=>P(x+R*(.22+.74*v)*Math.Sin(u*6.28319),low+.030-.030*v,z+R*(.22+.74*v)*Math.Cos(u*6.28319)),.006);
            for(int j=0;j<30;j++){double t=j*.20944;var d=new Vector3D(Math.Sin(t),0,Math.Cos(t));Sheet(under,under,1,4,(u,v)=>P(x,low+.026-.030*u-(.012+.034*Math.Sin(Math.PI*(.15+.8*u)))*v,z)+d*(R*(.28+.66*u)),.004);}
            return top;
        }
        void Wart(Func<double,double,double,Point3D> top,double t,double v0,double size,string color,double tall){
            Sheet(color,color,5,12,(u,v)=>{double b=u*6.28319,g=size*v*(1+.12*Math.Sin(b*3+t*5));return top(t+g*Math.Cos(b)/Math.Max(.30,Math.Sin(v0*1.8)),v0+g*Math.Sin(b)*.56,.004+tall*(1-Math.Pow(v,5)));},.004);
        }

        // #8: a squat brawler with its fists up.
        void CapBoxer(){
            Scheme('k',"#E6D3AC","#B23A30","#C98B5A");string warts="#F3E8CF";double wide=1.10;
            foreach(int s in both){
                Bone(root,P(.09*s,.25,0),X1,.7*s,4*s,-15*s,6,24);double dz=.055*s;
                Tube(c,1,.085*s,.260,0,.082,.084,.125*s,.150,dz*.6,.064,.066,.135*s,.060,dz,.060,.062);
                Tube(h,1,.135*s,.030,dz-.045,.055,.030,.140*s,.036,dz+.030,.072,.038,.145*s,.030,dz+.115,.056,.028);
                for(int j=0;j<3;j++)Egg(Dim(h,.75),(.108+.034*j)*s,.030,dz+.140,.018,.018,.016);
            }
            Bone(root,P(0,.22,0),new Vector3D(1,.6,0),1.8,-12,13,-13,18);var core=Here();trunkSeat=core;
            Tube(c,1,0,.185,0,.125,.120,0,.255,0,.192,.182,0,.350,0,.198,.188,0,.455,0,.170,.160,0,.560,0,.150,.144,0,.660,0,.138,.134,0,.750,-.010,.112,.108);
            for(int j=0;j<14;j++){double t=j*.4488;Rod(Dim(c,.84),P(.186*Math.Sin(t),.245,.177*Math.Cos(t)),P(.150*Math.Sin(t),.560-.03*(j%3),.143*Math.Cos(t)),.0075,.004,6);}
            // The ring left by the veil hangs like a champion's belt.
            Sheet("#DDBE8E",h,5,36,(u,v)=>{double t=-u*6.28319,r=.180+.085*v+.010*Math.Sin(t*9)*v;return P(r*Math.Sin(t),.405-.085*v*v+.012*Math.Sin(t*9+1)*v,r*.95*Math.Cos(t));},.010);
            foreach(int s in both){
                Bone(core.g,P(.150*s,.470,.02),X1,3*s,s>0?34:-8,s>0?-78:10,14,18,s);
                Tube(c,1,.135*s,.480,.0,.050,.052,.245*s,.430,.045,.052,.054,.285*s,.375,.115,.046,.046);
                Tube(c,1,.285*s,.375,.110,.046,.046,.285*s,.405,.185,.048,.048,.250*s,.445,.235,.040,.040);
                Egg(c,.232*s*wide,.465,.262,.066,.062,.062);for(int j=0;j<4;j++)Egg(Dim(c,.90),(.200+.022*j)*s*wide,.490-.012*j,.314,.019,.030,.020);
                Egg(c,.190*s,.448,.290,.022,.026,.030);Tube(a,1,.278*s,.413,.200,.051,.051,.262*s,.432,.220,.051,.051);
            }
            // Stubborn face, half in the shade of the cap.
            foreach(int s in both){
                Egg(bone,.056*s,.575,.122,.030,.036,.022);Egg(ink,.052*s,.570,.139,.016,.024,.010);Egg("#FFFFFF",.046*s,.580,.148,.006,.007,.004);
                Tube(Dim(c,.66),1,.016*s,.600,.153,.014,.012,.060*s,.622,.146,.016,.012,.106*s,.632,.110,.009,.009);
                Egg("#D98A72",.098*s,.525,.108,.024,.017,.016);
            }
            Egg(c,0,.535,.150,.030,.026,.030);Tube(ink,1,-.045,.488,.144,.005,.005,0,.498,.156,.007,.007,.045,.488,.144,.005,.005);
            Bone(core.g,P(0,.640,0),new Vector3D(1,.25,0),2.4,-9,13,-17,24,.6);headSeat=Here();
            var top=Cap(0,.715,-.030,.360,.285,0,.030,a,h);
            Wart(top,0,.02,.30,warts,.024);for(int j=0;j<6;j++)Wart(top,.35+j*1.047,.40+.05*(j%2),.21-.04*(j%2),warts,.022);for(int j=0;j<10;j++)Wart(top,j*.628,.72+.05*(j%3),.115+.03*(j%2),warts,.018);
            headAt=P(0,.520,.02);chestAt=P(0,.36,.19);Drive(P(0,0,0),-9,13,-12);
        }

        // #159: the second one is a lean poisoner with a thorn lance.
        void CapLancer(){
            Scheme('k',"#A58A79","#41619A","#CDB9DC");string drip="#B7E067",wood="#5E4536";
            foreach(int s in both){
                Bone(root,P(.05*s,.40,0),X1,.5*s,5*s,-18*s,7,26);double dz=s>0?.150:-.150;
                Tube(c,1,.045*s,.420,0,.058,.060,.095*s,.270,dz*.95,.043,.046,.100*s,.120,dz*.80,.032,.034,.105*s,.040,dz,.036,.036);
                for(int j=-1;j<=1;j++)Tube(c,1,.105*s,.040,dz,.026,.024,(.105+.045*j)*s,.026,dz+.060,.019,.017,(.105+.075*j)*s,.004,dz+.125,.003,.003);
            }
            Bone(root,P(0,.38,0),new Vector3D(1,.7,0),1.8,-14,15,-13,20);var core=Here();trunkSeat=core;
            double[] body={0,.350,0,.085,.080,0,.420,0,.108,.100,0,.530,.010,.088,.082,.0,.640,.025,.082,.078,0,.760,.035,.070,.068};
            Tube(c,1,body);
            for(int r=0;r<2;r++)Sheet(h,Dim(h,.7),5,32,(u,v)=>{double t=-u*6.28319,q=.078+(.105+.030*r)*v,rag=((int)(u*32+.5)%2==0?.030:-.012)*v;return P(q*Math.Sin(t),.660-.120*r-(.070+.030*r)*v*v-rag,.020+q*Math.Cos(t));},.006);
            // Offspring grow on one shoulder.
            for(int j=0;j<3;j++){double x=-.100-.045*j,y=.690+.030*(j%2),z=-.020-.030*(j%2);Rod(c,P(-.055,.640,.0),P(x,y,z),.014,.010);Tube(j==1?h:a,1,x,y-.006,z,.036-.006*j,.036-.006*j,x,y+.020,z,.030-.005*j,.030-.005*j,x,y+.044,z,.006,.006);}
            {   // Lance arm.
                Bone(core.g,P(.085,.600,.02),X1,2,-16,56,12,20);
                Tube(c,1,.070,.610,.015,.036,.036,.190,.555,.0,.031,.031,.255,.480,.075,.027,.027,.245,.500,.170,.026,.026);
                Egg(c,.245,.500,.185,.038,.042,.034);for(int j=0;j<3;j++)Egg(Dim(c,.88),.245-.010*j,.522-.020*j,.216,.026,.011,.012);
                double[] pole={.300,.130,.060,.017,.017,.262,.350,.130,.018,.018,.240,.560,.200,.017,.017,.205,.800,.275,.015,.015};
                Tube(wood,1,pole);Thorns(pole,.05,.80,9,.036,wood);
                Edge(h,Dim(h,.55),P(.205,.790,.272),P(.165,1.040,.350),new Vector3D(.036,.006,0),new Vector3D(0,-.006,.016),.22);
                foreach(int s in both)Edge(h,Dim(h,.55),P(.205,.810,.276),P(.205+.095*s,.875,.300),new Vector3D(0,.018,.004),new Vector3D(0,0,.010),.3);
                Egg(drip,.182,.935,.330,.016,.024,.012);Egg(drip,.196,.850,.306,.020,.018,.014);
            }
            {   // A shed cap makes the shield.
                Bone(core.g,P(-.085,.600,.02),X1,2,-10,18,14,20,1);
                Tube(c,1,-.070,.610,.015,.036,.036,-.175,.540,.050,.031,.031,-.185,.480,.160,.027,.027);
                Sheet(Dim(a,.80),wood,8,28,(u,v)=>{double t=u*6.28319,r=.150*Math.Sin(v*1.62);return P(-.190+r*Math.Sin(t),.490+r*1.10*Math.Cos(t),.200+.034*Math.Cos(v*1.62));},.012);Hoop(wood,-.190,.490,.198,.156,.013);Tube(h,1,-.190,.490,.230,.034,.034,-.190,.490,.258,.022,.022,-.190,.490,.310,.001,.001);
                for(int j=0;j<12;j++){double t=j*.5236;Tube(j%2==0?h:Dim(h,.75),1,-.190+.045*Math.Sin(t),.490+.048*Math.Cos(t),.232,.006,.006,-.190+.100*Math.Sin(t),.490+.108*Math.Cos(t),.227,.011,.007,-.190+.138*Math.Sin(t),.490+.150*Math.Cos(t),.206,.007,.006);}
            }
            Bone(core.g,P(0,.740,.03),new Vector3D(1,.3,0),2.6,-12,14,-18,28,.5);headSeat=Here();
            Egg("#33283A",0,.752,.045,.088,.070,.078);Glare(.036,.752,.112,.017,drip);
            Tube(c,1,0,.690,.040,.072,.070,0,.722,.045,.090,.084);
            var top=Cap(0,.790,.020,.290,.310,.90,.070,a,h);
            Tube(a,1,0,1.060,.018,.052,.052,-.018,1.120,.004,.034,.034,-.062,1.165,-.026,.018,.018,-.110,1.150,-.044,.001,.001);
            for(int j=0;j<13;j++)Wart(top,j*2.4,.30+.045*(j%12),.100-.020*(j%3),j%3==0?drip:h,.010);
            for(int j=0;j<7;j++){var p=top(j*.8976+.3,.97,0);Tube(drip,1,p.X,p.Y+.006,p.Z,.010,.010,p.X,p.Y-.026-.012*(j%3),p.Z,.007,.007,p.X,p.Y-.044-.018*(j%3),p.Z,.010,.010);}
            headAt=P(0,.735,.06);chestAt=P(0,.56,.10);Drive(P(0,0,-.08),-7,13,-10);
        }

        // #288: a thorny seed pod that walks on its roots and snaps.
        void SnapPod(){
            Scheme('h',"#5B7440","#7A4386","#E6D8A2");string flesh="#C2496E",thorn="#D9C48E";
            for(int j=0;j<7;j++){
                double t=.45+j*.8976,x=Math.Sin(t),z=Math.Cos(t);double[] r={x*.03,.180,z*.03,.050,.050,x*.150,.255,z*.140,.042,.042,x*.265,.165,z*.250,.031,.031,x*.320,.050,z*.300,.022,.022,x*.400,.006,z*.375,.006,.006};
                Bone(root,P(x*.05,.19,z*.05),new Vector3D(z,0,-x),2.2,-8,10,-6,12,j*1.7);Tube(j%2==0?c:Dim(c,.80),1,r);Thorns(r,.22,.78,4,.034,thorn);
            }
            Bone(root,P(0,.15,0),new Vector3D(1,.3,0),2.2,-14,16,-14,20);var core=Here();trunkSeat=core;
            Tube(c,1,0,.130,0,.095,.095,0,.230,-.010,.085,.085,0,.330,-.030,.100,.095);
            for(int j=0;j<8;j++)Petal(Dim(c,1.2),c,P(0,.235,-.010),Y1,j*.7854,.36,.210,.075,.95,1.05,true,6);
            foreach(int s in both){
                double[] whip={.060*s,.200,-.060,.028,.028,.200*s,.320,-.130,.026,.026,.300*s,.500,-.120,.022,.022,.290*s,.680,-.040,.017,.017,.200*s,.740,.030,.012,.012,.170*s,.670,.070,.005,.005};
                Bone(core.g,P(.06*s,.20,-.06),new Vector3D(1,.3*s,.4*s),5,-26,20,12,22,s);Tube(c,1,whip);Thorns(whip,.15,.90,8,.034,thorn);
            }
            // Two jaws on one hinge.
            var hinge=P(0,.470,-.220);const double X=.250,Y=.215,Z=.300;
            Bone(core.g,P(0,.330,-.03),X1,2.4,-8,-4,-10,18,.4);var head=Here();headSeat=head;
            foreach(int s in both){
                Jaw(head.g,hinge,s>0?-23:19);var jaw=Here();
                Posed(jaw.g,Turn(X1,s>0?-6:4,hinge));double yy=.470;double tall=s>0?Y:Y*.72;string hide=s>0?a:Dim(a,.80);
                Sheet(hide,flesh,10,30,(u,v)=>{double t=-s*u*6.28319,p=v*1.5708,rib=1+.022*Math.Cos(t*9)*Math.Sin(p);return P(X*rib*Math.Sin(p)*Math.Sin(t),yy+s*tall*Math.Cos(p),.030+Z*rib*Math.Sin(p)*Math.Cos(t));},.014);
                for(int j=0;j<17;j++){
                    double t=(j-8)*.255+(s>0?0:.12);var p=P(X*.97*Math.Sin(t),yy,.030+Z*.97*Math.Cos(t));double len=(.105-.004*Math.Abs(j-8))*(j%2==0?1:.70);
                    Tube(thorn,1,p.X,p.Y+.010*s,p.Z,.016,.016,p.X*1.03,p.Y-len*.5*s,p.Z+.012,.011,.011,p.X*.98,p.Y-len*s,p.Z-.004,.001,.001);
                }
                for(int r=0;r<(s>0?3:1);r++)for(int j=0;j<7;j++){
                    double t=j*.8976+r*.45,p=.45+.38*r;var d=new Vector3D(X*Math.Sin(p)*Math.Sin(t),s*tall*Math.Cos(p),Z*Math.Sin(p)*Math.Cos(t));if(s>0&&r==2&&Math.Abs(Math.Sin(t))<.6&&Math.Cos(t)>0)continue;var b=P(0,yy,.030)+d;d.Normalize();var e=b+d*.085;
                    Tube(thorn,1,b.X,b.Y,b.Z,.018,.018,b.X+d.X*.035,b.Y+d.Y*.035,b.Z+d.Z*.035,.011,.011,e.X,e.Y,e.Z-.012,.001,.001);
                }
                if(s>0)foreach(int m in both){
                    Egg(ink,.092*m,yy+.112,.262,.046,.034,.030);Egg("#F4C64A",.092*m,yy+.110,.276,.036,.026,.026);Egg(ink,.088*m,yy+.110,.299,.009,.022,.010);
                    Tube(hide,1,.030*m,yy+.112,.312,.019,.016,.090*m,yy+.146,.288,.022,.018,.158*m,yy+.166,.215,.011,.011);
                }else{
                    Tube(flesh,1,0,yy-.060,-.060,.075,.030,0,yy-.055,.100,.070,.024,.010,yy-.020,.230,.052,.018,.040,yy-.030,.345,.034,.013,.075,yy-.100,.390,.004,.004);
                }
            }
            headAt=P(0,.450,.140);chestAt=P(0,.36,.10);Drive(P(0,0,-.05),-7,4,-10);
        }

        // Trumpet with six swept petals and long stamens.
        void Trumpet(Point3D at,Vector3D n,double k){
            n.Normalize();
            for(int j=0;j<6;j++)Petal(j%2==0?a:Dim(a,.82),j%2==0?"#F0803A":"#E8632E",at,n,j*1.0472+.52,.56,k*.42,k*.045,.12,j%2==0?1.30:1.55,true,7);
            var e1=Vector3D.CrossProduct(Y1,n);if(e1.Length<.05)e1=X1;e1.Normalize();var e2=Vector3D.CrossProduct(n,e1);
            for(int j=0;j<6;j++){var d=e1*Math.Cos(j*1.0472)+e2*Math.Sin(j*1.0472);var p=at+n*(k*.05);var m=at+n*(k*.26)+d*(k*.045)-Y1*(k*.03);var e=at+n*(k*.40)+d*(k*.085)+Y1*(k*.015);Tube(h,1,p.X,p.Y,p.Z,k*.011,k*.011,m.X,m.Y,m.Z,k*.010,k*.010,e.X,e.Y,e.Z,k*.008,k*.008);Egg("#FFE59A",e.X,e.Y,e.Z,k*.022,k*.018,k*.022);}
            var b=at-n*(k*.10);Tube(c,1,b.X,b.Y,b.Z,k*.030,k*.030,at.X,at.Y,at.Z,k*.062,k*.062,at.X+n.X*k*.06,at.Y+n.Y*k*.06,at.Z+n.Z*k*.06,k*.060,k*.060);
        }
        // #311: amaryllis with a firebird rising out of the cluster.
        void FireLily(){
            Scheme('c',"#4E7440","#CF3F2A","#F5B04C");string husk="#8E5636",hot="#FF9A3D";
            Tube(husk,1,0,.004,0,.110,.110,0,.070,0,.190,.185,0,.150,0,.185,.180,0,.225,0,.110,.108,0,.275,0,.078,.078);
            for(int j=0;j<9;j++){double t=j*.698;Tube(j%2==0?hot:"#E8481F",1,.140*Math.Sin(t),.018,.136*Math.Cos(t),.004,.004,.199*Math.Sin(t+.10),.085,.194*Math.Cos(t+.10),.013,.010,.187*Math.Sin(t-.06),.150,.183*Math.Cos(t-.06),.010,.008,.112*Math.Sin(t+.05),.226,.110*Math.Cos(t+.05),.002,.002);Tube(husk,1,.09*Math.Sin(t+.3),.020,.09*Math.Cos(t+.3),.022,.022,.215*Math.Sin(t+.3),.010,.21*Math.Cos(t+.3),.010,.010,.270*Math.Sin(t+.4),.002,.265*Math.Cos(t+.4),.001,.001);}
            // Strap leaves open like wings, green at the root and burning at the tip.
            foreach(int s in both)for(int j=0;j<6;j++){
                double t=(20+16*j)*Math.PI/180,len=.66-.035*Math.Abs(j-2);var run=new Vector3D(s*Math.Sin(t),Math.Cos(t),-.20);run.Normalize();var from=P(.050*s,.245-.012*j,-.050-.006*j);var face=new Vector3D(0,.12*s*s,1);face-=run*Vector3D.DotProduct(face,run);face.Normalize();
                Bone(root,from,Z1,2.2*s,-9*s,20*s,-6*s,-14*s,j*.35);
                Strap(j%2==0?c:Dim(c,1.22),Dim(c,.74),from,run,len,.046,.10,face);
                Strap(a,Dim(a,.70),from+run*(len*.42)-Y1*(.10*.074)-face*.007,run,len*.68,.056,.13,face);
                Strap(h,hot,from+run*(len*.72)-Y1*(.10*.373)-face*.014,run,len*.50,.040,.10,face);
            }
            double[] stalk={0,.240,0,.062,.060,0,.380,-.010,.050,.050,0,.540,0,.046,.046,0,.640,.010,.055,.055};
            Bone(root,P(0,.24,0),new Vector3D(1,.35,0),2,-11,13,-13,18);var core=Here();trunkSeat=core;Tube(c,1,stalk);
            var bed=P(0,.625,.010);
            foreach(var d in new[]{new Vector3D(-.95,.10,.62),new Vector3D(.95,.10,.62),new Vector3D(0,-.18,1)}){d.Normalize();var at=bed+d*.105;Bone(core.g,bed,new Vector3D(.4,1,0),3,-9,9,-10,12,d.X*2);Tube(c,1,bed.X,bed.Y,bed.Z,.030,.030,at.X,at.Y,at.Z,.024,.024);Trumpet(at,d,.60);}
            // The bird: a long bud with a hooked beak and a crest of petals.
            Bone(core.g,bed,new Vector3D(1,.2,0),2.4,-19,22,-18,28,.6);var bird=Here();headSeat=bird;
            double[] neck={0,.630,-.020,.050,.048,0,.735,-.065,.047,.050,0,.840,-.045,.042,.046,0,.915,.010,.044,.046};
            Tube(a,1,neck);for(int j=0;j<16;j++){var q=Along(neck,.06+.056*j);double t=(j%3-1)*1.05;var p=P(q[0]+q[3]*Math.Sin(t),q[1],q[2]+(j%2==0?-1:1)*q[4]*.9*Math.Cos(t));Quill(j%3==0?h:Dim(a,1.15),a,p,p+new Vector3D(.045*Math.Sin(t),-.055,(j%2==0?-1:1)*.022),.026,new Vector3D(Math.Sin(t),.2,j%2==0?-1:1));}
            Egg(a,0,.945,.040,.058,.056,.076);
            Tube(h,1,0,.950,.095,.034,.030,0,.948,.150,.022,.020,0,.922,.190,.010,.012,0,.892,.196,.001,.001);Tube(Dim(h,.78),1,0,.925,.090,.026,.012,0,.915,.135,.016,.008,0,.905,.165,.002,.002);
            foreach(int s in both){Egg(ink,.050*s,.962,.066,.012,.015,.016);Egg("#FFE59A",.054*s,.963,.069,.008,.011,.012);Egg(ink,.059*s,.963,.071,.005,.007,.006);}
            for(int j=0;j<7;j++){double k=(j-3)/3.0;Quill(j%2==0?h:a,hot,P(.018*k,.980,.020-.010*Math.Abs(k)),P(.135*k,1.160-.060*k*k,-.110-.020*Math.Abs(k)),.026,new Vector3D(0,.3,1));}
            headAt=P(0,.925,.050);snout=.15;chestAt=P(0,.45,.06);Drive(P(0,0,0),-6,8,-9);
        }

        // #318: the old rose has withered. A new one wakes in its roots.
        void SecondBloom(){
            Scheme('c',"#5C8248","#B83A62","#E88FA2");string dead="#6E5C4E",grey="#8D7A68",spark="#FFE59A";
            for(int j=0;j<8;j++){double t=j*.785+.2,r=.27+.04*(j%2);Tube(j%2==0?dead:grey,1,.05*Math.Sin(t),.080,.05*Math.Cos(t),.055,.050,r*.55*Math.Sin(t),.065,r*.55*Math.Cos(t),.038,.036,r*Math.Sin(t+.12),.022,r*Math.Cos(t+.12),.020,.020,r*1.25*Math.Sin(t+.2),.002,r*1.25*Math.Cos(t+.2),.002,.002);}
            double[] old={0,.060,-.040,.085,.080,-.070,.220,-.110,.060,.060,-.150,.430,-.150,.047,.047,-.150,.680,-.150,.040,.040,-.070,.880,-.110,.034,.034,.090,.960,-.050,.029,.029,.235,.900,.010,.024,.024};
            Bone(root,P(0,.08,-.05),new Vector3D(.5,0,1),1.6,-7,9,-9,14);var husk=Here();Tube(dead,1,old);Thorns(old,.12,.86,11,.040,grey);
            Bone(husk.g,P(.235,.90,.01),new Vector3D(.6,0,1),5,-14,20,-12,18,.8);
            string was=c;c=dead;Rose(P(.262,.850,.028),new Vector3D(.22,-1,.42),.400,"#8A6558","#5B4640",.50,4,true,6);c=was;
            Quill(grey,dead,P(-.140,.560,-.14),P(-.300,.450,-.08),.040,new Vector3D(0,.4,1));Quill(dead,grey,P(-.150,.390,-.14),P(-.270,.240,-.06),.036,new Vector3D(0,.4,1));
            // Split root with light inside.
            Egg(spark,.015,.120,.055,.055,.050,.050);foreach(int s in both)Tube(dead,1,.030*s+.015,.030,.110,.030,.028,.085*s+.015,.120,.095,.026,.026,.070*s+.015,.215,.075,.010,.010);
            double[] stem={.015,.090,.040,.034,.034,.050,.220,.085,.031,.031,.030,.340,.080,.030,.030,0,.440,.075,.034,.034};
            Bone(root,P(.015,.10,.04),new Vector3D(1,.4,0),3.2,-18,20,-17,26,.5);var core=Here();trunkSeat=core;Tube(c,1,stem);
            foreach(int s in both){
                // Leaves held out like small arms.
                Bone(core.g,P(.040,.290,.085),new Vector3D(.5,.2*s,1),7*s,24*s,-34*s,12*s,-22*s,s);
                Tube(c,1,.040,.290,.080,.018,.018,.040+.090*s,.300,.110,.015,.015,.040+.150*s,.345,.140,.013,.013);
                var hold=P(.040+.145*s,.342,.138);for(int j=-1;j<=1;j++)Quill(j==0?Dim(c,1.25):c,Dim(c,.8),hold,hold+new Vector3D((.110+.02*j)*s,.090+.055*j,.050-.02*j),.040,new Vector3D(0,.4,1));
            }
            Bone(core.g,P(0,.440,.075),new Vector3D(1,.3,0),3.4,-13,10,-18,26,.9);headSeat=Here();
            var at=P(0,.475,.085);var look=new Vector3D(0,.42,1);look.Normalize();
            string outer=a;for(int i=1;i<4;i++){int n=new[]{0,6,7,9}[i];for(int j=0;j<n;j++)Petal(i%2==0?outer:Dim(outer,1.12),i==3?Dim(outer,1.22):h,at-look*(.012*i),look,j*6.28319/n+i*.4,3.14159/n*1.40,.112+.030*i,.060+.015*i,.08+.14*i,.20+.42*i,false,7);}
            for(int j=0;j<5;j++)Petal(c,Dim(c,1.25),at-look*.045,look,j*1.2566,.32,.215,.05,1.0,.9,true,5);
            // Sleepy face at the heart of the flower.
            Egg("#FBE7D3",0,.500,.150,.082,.078,.068);
            foreach(int s in both){Egg(ink,.031*s,.516,.209,.013,.019,.010);Egg("#FFFFFF",.028*s,.523,.217,.005,.006,.004);Egg("#EE9AA6",.052*s,.490,.200,.014,.009,.009);}
            Tube("#A8435C",1,-.012,.488,.216,.0035,.0035,0,.482,.218,.004,.004,.012,.488,.216,.0035,.0035);
            for(int j=0;j<3;j++)Petal(outer,h,P(0,.566,.140),new Vector3D(0,1,.25),j*2.094+.5,.9,.062,.012,.2,1.0,false,5);
            for(int j=0;j<9;j++){double t=j*2.4,r=.20+.05*(j%3);Bone(root,P(0,.4,0),YAxis,14,20,60,20,30,j);Egg(j%3==0?"#FFFFFF":spark,r*Math.Sin(t),.18+.075*j,r*Math.Cos(t)+.02,.011,.011,.011);}
            headAt=P(0,.500,.080);chestAt=P(.02,.30,.11);Drive(P(0,0,0),-5,8,-8);
        }

        // #320: arms reach for the sky around a toothed bloom.
        void RoseHydra(){
            Scheme('h',"#3E6549","#8E2446","#C4506F");string thorn="#E2D3A4";
            for(int j=0;j<7;j++){
                double t=(j-3)*.80+3.14159,x=Math.Sin(t),z=Math.Cos(t);bool tall=j>0&&j<6;double g=tall?1.14-.07*Math.Abs(j-3):.74,w=j%2==0?1:.88,sd=x<0?-1:1;if(j==3)sd=1;
                double[] arm={x*.05,.060,z*.05,.082*w,.082*w,x*.230,.085*g,z*.215,.074*w,.074*w,x*.350,.250*g,z*.300,.062*w,.062*w,x*.390,.480*g,z*.290,.052*w,.052*w,x*.340,.700*g,z*.250,.043*w,.043*w,x*.370+.04*sd,.880*g,z*.250,.034*w,.034*w,x*.470+.07*sd,.960*g,z*.270,.026*w,.026*w,x*.540+.07*sd,.880*g,z*.285,.018*w,.018*w,x*.470+.05*sd,.810*g,z*.280,.006,.006};
                Bone(root,P(x*.15,.07,z*.15),new Vector3D(z,.25,-x),3.4,-13,18,8,16,j*1.1);Tube(j%2==0?c:Dim(c,.82),1,arm);Thorns(arm,.16,.86,12,.040,thorn);
                if(j%2==1){var q=Along(arm,.62);Rose(P(q[0]+x*q[3],q[1],q[2]+z*q[3]+.01),new Vector3D(x*.7,.4,z*.5+.6),.15,a,h,.8,3,true,4);}
            }
            double[] trunk={0,.030,0,.150,.145,0,.150,0,.135,.130,0,.300,-.010,.098,.095,0,.430,0,.085,.082,0,.520,.020,.090,.088};
            Bone(root,P(0,.10,0),new Vector3D(1,.3,0),2,-15,17,-14,20);var core=Here();trunkSeat=core;Tube(c,1,trunk);Thorns(trunk,.20,.85,9,.034,thorn);
            for(int r=0;r<2;r++)for(int j=0;j<7;j++)Petal(r==0?c:Dim(c,1.24),Dim(c,.76),P(0,.330-.150*r,0),Y1,j*.8976+r*.45,.36,.200+.05*r,.085,.95,1.05,true,6);
            Bone(core.g,P(0,.500,.0),X1,3,-15,12,-18,26,.6);headSeat=Here();
            var at=P(0,.565,.055);var look=new Vector3D(0,.30,1);look.Normalize();
            for(int i=1;i<4;i++){int n=new[]{0,6,7,8}[i];for(int j=0;j<n;j++)Petal(i%2==0?a:Dim(a,.80),i==3?h:i==2?a:Dim(a,.72),at-look*(.014*i),look,j*6.28319/n+i*.45,3.14159/n*1.42,.120+.034*i,.088+.017*i,.10+.16*i,.15+.42*i,false,8);}
            for(int j=0;j<6;j++)Petal(c,Dim(c,1.2),at-look*.060,look,j*1.0472,.30,.270,.07,1.05,.85,true,6);
            // Throat with two rings of thorn teeth.
            var e2=Vector3D.CrossProduct(look,X1);Egg("#3A1224",at.X,at.Y,at.Z+.025,.112,.106,.050);Egg(ink,at.X,at.Y+.010,at.Z+.064,.066,.062,.022);
            for(int r=0;r<2;r++)for(int j=0;j<12-3*r;j++){double t=j*6.28319/(12-3*r);var d=X1*Math.Cos(t)+e2*Math.Sin(t);var p=at+look*(.075+.010*r)+d*(.106-.033*r);var m=at+look*(.128-.026*r)+d*(.094-.030*r);var e=at+look*(.160-.040*r)+d*(.050-.018*r);Tube(thorn,1,p.X,p.Y,p.Z,.014,.014,m.X,m.Y,m.Z,.010,.010,e.X,e.Y,e.Z,.001,.001);}
            headAt=P(0,.580,.060);chestAt=P(0,.34,.09);Drive(P(0,0,0),-5,8,-8);
        }

        // #327: a peacock grown from one rose bush.
        void RosePeacock(){
            Scheme('c',"#5A8A62","#BE2A52","#E97F98");string plume="#2C6F78",dark=Dim(c,.72),wood="#6B4B3C";
            // Fan of stems, each with its own bloom.
            Bone(root,P(0,.34,-.12),X1,1.6,8,-13,8,34);var fan=Here();
            for(int j=0;j<11;j++){
                double t=(j-5)*.292;Quill(j%2==0?dark:c,dark,P(.05*Math.Sin(t),.36+.05*Math.Cos(t),-.185),P(.555*Math.Sin(t),.36+.590*Math.Cos(t),-.300),.098,new Vector3D(0,.15,1));
            }
            for(int j=0;j<9;j++){
                double t=(j-4)*.345,r=j%2==0?.560:.455,x=Math.Sin(t),y=Math.Cos(t);var end=P(r*x,.36+r*y,-.225);
                Bone(fan.g,P(0,.36,-.15),new Vector3D(.3,0,1),1.8,-5*x,9*x,4,0,j*.6);
                Tube(c,1,0,.36,-.140,.022,.022,r*.5*x,.36+r*.5*y,-.200,.014,.014,end.X,end.Y,end.Z,.010,.010);
                foreach(int s in both)for(int i=0;i<2;i++){double q=r*(.45+.22*i);var p=P(q*x,.36+q*y,-.205);Quill(Dim(c,1.22),c,p,p+new Vector3D(.085*(x*.6+s*y),.085*(y*.6-s*x),.030),.026,new Vector3D(0,.1,1));}
                Rose(end,new Vector3D(x*.25,.10,1),.215-.025*(j%2),j%2==0?a:"#E8B7A8",j%2==0?Dim(a,1.18):"#F7DCCB",.92,4,true,5);
            }
            foreach(int s in both){
                Bone(root,P(.070*s,.30,.0),X1,.4*s,5*s,-16*s,6,24);double dz=.035*s;
                double[] shin={.065*s,.300,.005,.040,.042,.080*s,.190,-.020+dz,.021,.021,.085*s,.050,.015+dz,.017,.017};Tube(c,1,.060*s,.330,0,.062,.070,.068*s,.250,-.005,.036,.040);Tube(wood,1,shin);Thorns(shin,.35,.85,4,.024,wood);
                for(int j=-1;j<=2;j++){double t=j==2?3.14159:j*.55;Tube(wood,1,.085*s,.040,.015+dz,.016,.016,.085*s+.055*Math.Sin(t),.024,.015+dz+.055*Math.Cos(t),.013,.012,.085*s+.115*Math.Sin(t),.003,.015+dz+.115*Math.Cos(t),.002,.002);}
            }
            Bone(root,P(0,.32,0),new Vector3D(1,.3,0),1.7,-12,14,-12,18);var core=Here();trunkSeat=core;
            Tube(c,1,0,.390,-.200,.060,.056,0,.375,-.120,.118,.112,0,.375,0,.140,.140,0,.430,.105,.115,.120,0,.510,.140,.075,.080);
            for(int r=0;r<5;r++)for(int j=0;j<9;j++){double t=(j-4)*.38+(r%2)*.19,z=.115-.070*r,rad=.128+.012*Math.Sin(r*.8);var p=P(rad*Math.Sin(t),.392+rad*Math.Cos(t)*.96,z);Quill((r+j)%3==0?Dim(c,1.25):c,dark,p,p+new Vector3D(.030*Math.Sin(t),.012*Math.Cos(t),-.115),.040,new Vector3D(Math.Sin(t),Math.Cos(t),.2));}
            Rose(P(0,.405,.215),new Vector3D(0,.16,1),.235,a,Dim(a,1.18),.95,5,true,6);
            foreach(int s in both)for(int j=0;j<5;j++)Quill(j%2==0?a:Dim(a,.80),h,P(.120*s,.430-.020*j,.070-.025*j),P((.215-.012*j)*s,.345-.024*j,-.130-.022*j),.048,new Vector3D(s,.35,0));
            Bone(core.g,P(0,.490,.125),new Vector3D(1,.35,0),2.4,-19,-6,-18,28,.6);var head=Here();headSeat=head;
            double[] neck={0,.480,.130,.076,.080,0,.580,.165,.052,.056,0,.680,.150,.043,.046,0,.765,.140,.043,.046};Tube(plume,1,neck);
            for(int j=0;j<22;j++){double t=j*2.4,q0=.06+.040*j;var q=Along(neck,q0);var d=new Vector3D(Math.Sin(t),0,Math.Cos(t));var p=P(q[0],q[1]+.015,q[2])+d*(q[3]*.92);Quill(j%3==0?Dim(plume,1.45):Dim(plume,1.15),plume,p,p+d*.010-Y1*.066,.030,d+Y1*.2);}
            Egg(plume,0,.795,.160,.054,.054,.066);foreach(int s in both){Egg("#F2E3CF",.036*s,.800,.190,.022,.020,.026);Egg(ink,.046*s,.803,.198,.012,.014,.013);Egg("#FFFFFF",.051*s,.808,.206,.004,.005,.004);}
            Tube(gold,1,0,.796,.212,.024,.020,0,.788,.258,.014,.013,0,.768,.290,.001,.001);
            for(int j=-1;j<=1;j++){var tip=P(.058*j,.935-.016*Math.Abs(j),.110);Tube(c,1,0,.835,.145,.007,.007,.024*j,.890,.120,.006,.006,tip.X,tip.Y,tip.Z,.005,.005);Rose(tip,new Vector3D(.3*j,1,.35),.080,a,h,.35,2,true,4);}
            headAt=P(0,.785,.165);snout=.13;chestAt=P(0,.41,.20);Drive(P(0,0,0),-7,10,-9);
        }

        // Penguins. Belly follows the body line, feet are webbed.
        void Belly(double[] body,double from,double to,double half,string color){
            Sheet(color,color,16,12,(u,v)=>{var q=Along(body,from+(to-from)*v);double t=(u-.5)*2*half*Math.Pow(Math.Sin(Math.PI*(.07+.86*v)),.45);return P(q[0]+(q[3]+.011)*Math.Sin(t),q[1],q[2]+(q[4]+.011)*Math.Cos(t));},.012);
        }
        void Web(double x,double y,double z,double k,double yaw,string color,string claw){
            Func<double,double,double,Point3D> at=(t,r,up)=>P(x+r*k*Math.Sin(yaw+t),y+up*k,z+r*k*Math.Cos(yaw+t));
            Sheet(color,Dim(color,.8),5,10,(u,v)=>{double t=(u-.5)*1.15;return at(t,.02+v*(.150-.022*Math.Abs(Math.Cos(u*6.28319))),.026-.018*v);},.010);
            for(int j=-1;j<=1;j++){var p=at(j*.55,0,.030);var m=at(j*.55,.085,.028);var e=at(j*.55,.160,.014);var n=at(j*.55,.205,-.002);Tube(color,1,p.X,p.Y,p.Z,.030*k,.028*k,m.X,m.Y,m.Z,.022*k,.020*k,e.X,e.Y,e.Z,.017*k,.016*k);Tube(claw,1,e.X,e.Y,e.Z,.012*k,.012*k,n.X,n.Y,n.Z,.001,.001);}
        }

        // #115: goggles down, scarf out, already leaving the ice.
        void Aviator(){
            Scheme('f',"#3B5080","#F5F1E6","#E8962E");string hat="#7A4B30",scarf="#C23B3B",ice="#BFE4F0",glass="#8FD0E6";
            fabric.Add(scarf);
            // Ramp of ice it has just run up.
            Tube(ice,.62,0,.004,-.060,.235,.215,0,.030,-.060,.215,.195,0,.050,-.060,.185,.165);
            Tube("#DDF3FA",.60,0,.050,-.200,.150,.018,0,.070,-.080,.140,.034,0,.112,.050,.122,.036,0,.182,.170,.098,.026,0,.228,.230,.080,.010);
            foreach(int s in both)for(int j=0;j<3;j++)Edge(j%2==0?"#E9F8FC":ice,"#8FC3D8",P((.165+.015*j)*s,.010,-.140+.090*j),P((.215+.012*j)*s,.150-.035*j,-.170+.100*j),new Vector3D(.004,0,.040),new Vector3D(.026,0,0),.5);
            var tilt=Posed(root,Turn(X1,24,P(0,.12,.05)));
            foreach(int s in both){
                Bone(tilt,P(.075*s,.250,-.02),X1,2*s,-6,s>0?22:12,8,24,s);bool push=s<0;
                if(push){Tube(h,1,-.075,.270,.0,.045,.045,-.080,.170,-.030,.028,.028);Web(-.080,.130,-.045,1,0,h,ink);}
                else{Tube(h,1,.075,.270,-.02,.045,.045,.082,.215,-.110,.028,.028);var up=Here();Posed(up.g,Turn(X1,58,P(.082,.200,-.125)));Web(.082,.180,-.125,1,.1,h,ink);}
            }
            Bone(tilt,P(0,.25,0),new Vector3D(1,.2,0),1.8,-10,8,-12,16);var core=Here();trunkSeat=core;
            double[] body={0,.200,-.035,.090,.095,0,.255,-.010,.158,.155,0,.330,.005,.186,.178,0,.410,.008,.188,.176,0,.490,.002,.166,.156,0,.565,-.004,.130,.124,0,.625,-.002,.104,.102};
            Tube(c,1,body);Belly(body,.08,.90,1.12,a);
            for(int j=-2;j<=2;j++)Quill(c,Dim(c,.7),P(.030*j,.240,-.130),P(.060*j,.150,-.250+.01*Math.Abs(j)),.034,new Vector3D(0,1,-.4));
            foreach(int s in both){
                // Flippers spread flat, trailing edge feathered.
                Bone(core.g,P(.120*s,.545,-.01),Z1,9*s,26*s,-38*s,14*s,-30*s,.2);
                Tube(c,1,.105*s,.545,0,.040,.060,.215*s,.590,-.010,.066,.026,.340*s,.650,-.035,.060,.020,.450*s,.690,-.075,.040,.014,.520*s,.700,-.115,.010,.006);
                Tube(a,1,.150*s,.548,.006,.034,.018,.250*s,.592,-.004,.048,.018,.350*s,.638,-.030,.042,.014,.440*s,.674,-.066,.024,.010);
                for(int j=0;j<7;j++){double t=j/6.0,x=(.190+.300*t)*s,y=.578+.115*t,z=-.040-.060*t;Quill(j%2==0?Dim(c,1.3):c,Dim(c,.7),P(x,y,z),P(x+(.040+.075*t)*s,y-.004+.01*t,z-.115+.020*t),.030,Y1);}
            }
            // Scarf knot and two streaming tails.
            Tube(scarf,1,0,.600,0,.124,.120,0,.628,.002,.130,.126,0,.655,.004,.112,.110);Egg(scarf,-.045,.612,-.118,.034,.032,.030);
            for(int j=0;j<2;j++){Bone(core.g,P(-.045,.612,-.125),new Vector3D(1,.4,0),7,14,-20,8,20,j*1.2);double b=j*.07;Sheet(scarf,Dim(scarf,.72),10,3,(u,v)=>P(-.045-.06*v*(1+j)+.012*Math.Sin(v*5),.612+(u-.5)*.062+.035*Math.Sin(v*6.5+j)-.02*v-b*v,-.125-(.33-.05*j)*v),.006);}
            Bone(core.g,P(0,.630,0),new Vector3D(1,.35,0),2.8,-15,8,-18,26,.7);headSeat=Here();
            Posed(headSeat.g,Turn(X1,-20,P(0,.64,0)));var head=Here();headSeat=head;
            double y0=.745;Egg(c,0,y0,0,.142,.134,.136);
            foreach(int s in both)Egg(a,.070*s,y0-.020,.072,.070,.072,.066);Egg(a,0,y0-.070,.060,.078,.050,.070);
            // Leather flying cap with ear flaps and brass goggles.
            Sheet(hat,Dim(hat,.7),8,28,(u,v)=>{double t=-u*6.28319,p=v*(1.36+.42*(Math.Cos(t)<0?-Math.Cos(t):0)-.12*Math.Max(0,Math.Cos(t)));return P(.150*Math.Sin(p)*Math.Sin(t),y0+.142*Math.Cos(p),.144*Math.Sin(p)*Math.Cos(t));},.008);
            Tube(brass,1,-.150,y0+.038,.010,.012,.014,-.105,y0+.046,.108,.012,.014,0,y0+.052,.146,.012,.014,.105,y0+.046,.108,.012,.014,.150,y0+.038,.010,.012,.014);
            foreach(int s in both){
                Tube(hat,1,.140*s,y0+.010,-.010,.018,.044,.146*s,y0-.060,.0,.016,.038,.130*s,y0-.115,.014,.010,.018);Egg(brass,.156*s,y0-.030,.0,.010,.014,.014);
                Tube(brass,1,.060*s,y0+.020,.110,.054,.052,.062*s,y0+.022,.150,.052,.050);Egg(glass,.062*s,y0+.022,.152,.043,.041,.018);Egg(ink,.056*s,y0+.018,.164,.019,.023,.010);Egg("#FFFFFF",.048*s,y0+.032,.173,.008,.009,.004);
            }
            Tube(h,1,0,y0-.030,.120,.040,.028,0,y0-.036,.180,.028,.019,0,y0-.046,.232,.004,.004);Tube(Dim(h,.80),1,0,y0-.056,.115,.030,.013,0,y0-.064,.165,.020,.009,0,y0-.062,.200,.003,.003);
            headAt=P(0,y0-.040,.080);snout=.16;chestAt=P(0,.42,.18);Drive(P(0,.12,.05),-14,20,-12);
        }

        // #307: a gaunt king of the ice shelf. Its presence drives the others on.
        void IceTyrant(){
            Scheme('f',"#2E3248","#B9BFD2","#7FD3E6");string frost="#E4F7FC",deep="#4E8FB0",eye="#FF5A4A",horn="#5A5148";
            var rnd=new Random(307);
            for(int j=0;j<15;j++){double t=j*.4189+.2,r=.235+.05*rnd.NextDouble(),q=.09+.12*rnd.NextDouble();if(Math.Cos(t)>.55)q*=.5;var b=P(r*Math.Sin(t),-.01,r*Math.Cos(t));Edge(j%3==0?frost:h,deep,b,b+new Vector3D(.40*q*Math.Sin(t),q,.40*q*Math.Cos(t)),new Vector3D(.032*Math.Cos(t),0,-.032*Math.Sin(t)),new Vector3D(.022*Math.Sin(t),0,.022*Math.Cos(t)),.55);}
            foreach(int s in both){Bone(root,P(.085*s,.16,0),X1,.4*s,4*s,-14*s,6,22);Tube(horn,1,.085*s,.180,-.01,.050,.050,.095*s,.075,.010,.032,.032);Web(.095*s,.010,.020+.03*s,1.12,.22*s,horn,frost);}
            Bone(root,P(0,.14,0),new Vector3D(1,.4,0),1.4,-12,13,-12,18);var core=Here();trunkSeat=core;
            double[] body={0,.110,-.045,.110,.110,0,.190,-.030,.178,.172,0,.310,-.025,.188,.182,0,.440,-.040,.172,.166,0,.560,-.050,.158,.150,0,.665,-.020,.132,.122,0,.735,.030,.092,.090};
            Tube(c,1,body);Belly(body,.10,.84,.92,a);
            for(int j=0;j<5;j++)foreach(int s in both)Tube(Dim(a,.70),1,.010*s,.545-.055*j,.100+.012*j,.004,.004,.060*s,.555-.055*j,.088+.010*j,.0065,.006,.105*s,.580-.055*j,.055+.012*j,.002,.002);
            // Cloak of long, broken feathers.
            for(int r=0;r<5;r++)for(int j=0;j<11;j++){
                double t=3.14159+(j-5)*.36+(r%2)*.18,y=.680-.105*r;var q=Along(body,Math.Min(1,(y-.110)/.625));var p=P((q[3]+.010)*Math.Sin(t),y,q[2]+(q[4]+.010)*Math.Cos(t));double len=.150+.030*r+.035*((j*7+r*3)%4)/3.0;
                Quill((j+r)%4==0?Dim(c,1.55):c,Dim(c,.65),p,p+new Vector3D((.050+.018*r)*Math.Sin(t),-len,(.050+.022*r)*Math.Cos(t)),.044,new Vector3D(Math.Sin(t),.25,Math.Cos(t)));
            }
            foreach(int s in both){
                bool up=s>0;
                Bone(core.g,P(.130*s,.620,-.02),X1,2.4*s,up?-30:-10,up?70:24,12,20,s);var arm=Here();
                if(up)Tube(c,1,.110,.625,-.020,.050,.070,.235,.640,.020,.062,.036,.310,.720,.090,.056,.024,.325,.810,.160,.044,.020);
                else Tube(c,1,-.110,.625,-.020,.050,.070,-.235,.540,.010,.036,.066,-.290,.420,.060,.024,.060,-.285,.320,.120,.020,.046);
                var w=up?P(.325,.805,.155):P(-.285,.325,.118);
                for(int j=-1;j<=1;j++){var b=w+new Vector3D((up?.034:.010)*j*s,up?.010:0,up?.0:.034*j);var e=b+(up?new Vector3D(.050*j,.110-.015*Math.Abs(j),.105):new Vector3D(-.020,-.110+.012*j,.080+.050*j));Edge(frost,deep,b,e,up?new Vector3D(.017,0,0):new Vector3D(0,.006,.017),up?new Vector3D(0,-.008,.010):new Vector3D(.010,0,0),.35);}
                for(int j=0;j<5;j++){double t=j/4.0;var p=up?P(.190+.120*t,.640+.090*t,.010+.090*t):P(-.200-.085*t,.560-.170*t,0+.070*t);Quill(j%2==0?Dim(c,1.4):c,Dim(c,.65),p,p+(up?new Vector3D(.050,-.120,-.045):new Vector3D(-.055,-.115,-.055)),.034,new Vector3D(s,.2,.3));}
            }
            Bone(core.g,P(0,.700,.02),new Vector3D(1,.45,0),2,-18,17,-17,30,.7);headSeat=Here();
            double y0=.800,z0=.085;Tube(c,1,0,.700,.015,.094,.092,0,.755,.050,.096,.098);Egg(c,0,y0,z0,.116,.104,.128);
            foreach(int s in both){
                Tube(a,1,.112*s,y0-.030,z0-.020,.012,.030,.094*s,y0-.075,z0-.005,.018,.034,.055*s,y0-.120,z0+.020,.012,.020);
                Egg(ink,.066*s,y0+.012,z0+.088,.042,.030,.030);Egg(eye,.068*s,y0+.010,z0+.104,.026,.015,.018);Egg("#FFE0A0",.066*s,y0+.010,z0+.119,.008,.010,.006);
                Tube(c,1,.012*s,y0+.022,z0+.128,.018,.016,.066*s,y0+.048,z0+.112,.022,.018,.128*s,y0+.075,z0+.040,.008,.008);
            }
            // Long hooked beak, jaws parted, serrated.
            Tube(horn,1,0,y0-.018,z0+.095,.046,.034,0,y0-.012,z0+.170,.032,.024,0,y0-.026,z0+.240,.019,.018,0,y0-.075,z0+.275,.001,.001);
            Tube(Dim(horn,.75),1,0,y0-.062,z0+.085,.038,.015,0,y0-.085,z0+.155,.026,.011,0,y0-.092,z0+.215,.003,.003);Tube("#8A2D45",1,0,y0-.052,z0+.080,.026,.010,0,y0-.060,z0+.165,.012,.006);
            foreach(int s in both)for(int j=0;j<5;j++)Rod(teeth,P((.036-.005*j)*s,y0-.030,z0+.110+.025*j),P((.034-.005*j)*s,y0-.054,z0+.114+.025*j),.0065,0,6);
            for(int j=0;j<9;j++){double t=j*.698+.35,r=.082,tall=.135+.075*Math.Max(0,-Math.Cos(t))+(j%2)*.030;var b=P(r*Math.Sin(t),y0+.070,z0-.015+r*Math.Cos(t));Edge(j%2==0?frost:h,deep,b,b+new Vector3D(.055*Math.Sin(t),tall,.055*Math.Cos(t)),new Vector3D(.022*Math.Cos(t),0,-.022*Math.Sin(t)),new Vector3D(.012*Math.Sin(t),0,.012*Math.Cos(t)),.35);}
            Tube(h,1,0,y0+.066,z0-.015,.100,.104,0,y0+.086,z0-.015,.093,.097);
            headAt=P(0,y0-.040,z0+.060);snout=.20;chestAt=P(0,.45,.13);Drive(P(0,0,-.05),-8,14,-10);
        }

        // #310: a living torpedo bursting out of the ground, drill first.
        void DrillDiver(){
            Scheme('f',"#2F6076","#F3EFE2","#DE9A35");string suit="#8A4A2E",soil="#5E4C3E",glass="#A5DCE8";
            Tube(soil,.8,0,-.010,-.05,.200,.190,0,.070,-.07,.150,.140,0,.170,-.10,.105,.100,0,.275,-.12,.070,.070);Stones(.215,12,310);
            for(int j=0;j<8;j++){double t=j*.785,r=.12+.03*(j%2);Tube(j%2==0?soil:"#8C7458",.55,r*Math.Sin(t),.090+.022*(j%4),r*Math.Cos(t)-.07,.026,.024,r*1.05*Math.Sin(t),.130+.022*(j%4),r*1.05*Math.Cos(t)-.07,.016,.015);}
            var pivot=P(0,.36,0);var tilt=Posed(root,Turn(X1,-42,pivot),new TranslateTransform3D(0,.085,.02));
            Bone(tilt,pivot,new Vector3D(1,.25,.2),2,-9,11,-10,18);var core=Here();trunkSeat=core;
            double y=.40;double[] hull={0,y,-.330,.055,.055,0,y,-.260,.105,.105,0,y,-.150,.150,.148,0,y,-.020,.168,.165,0,y,.110,.158,.155,0,y,.215,.128,.128,0,y,.280,.112,.112};
            Tube(c,1,hull);
            Sheet(a,a,16,12,(u,v)=>{var q=Along(hull,.10+.84*v);double t=(u-.5)*2.3*Math.Pow(Math.Sin(Math.PI*(.07+.86*v)),.45);return P((q[3]+.010)*Math.Sin(t),q[1]-(q[4]+.010)*Math.Cos(t),q[2]);},-.012);
            // Harness with twin screws.
            foreach(double z in new[]{-.110,.060})Tube(suit,1,0,y,z-.020,.172-.004,.170,0,y,z+.020,.172,.170);
            foreach(int s in both){
                In(core.g,core.id);Tube(brass,1,.085*s,y+.165,-.260,.040,.040,.085*s,y+.180,-.180,.060,.060,.085*s,y+.185,-.020,.060,.060,.085*s,y+.170,.070,.030,.030);foreach(double z in new[]{-.150,-.040})Tube(steel,1,.085*s,y+.183,z-.008,.063,.063,.085*s,y+.184,z+.008,.063,.063);
                Tube(ink,1,.085*s,y+.165,-.300,.016,.016,.085*s,y+.165,-.250,.020,.020);
                Bone(core.g,P(.085*s,y+.165,-.300),Z1,160,-300,1100*s,60,90);for(int j=0;j<4;j++){double t=j*1.5708;Quill(steel,alloy,P(.085*s,y+.165,-.300),P(.085*s+.092*Math.Cos(t),y+.165+.092*Math.Sin(t),-.290),.030,new Vector3D(-Math.Sin(t)*.7,Math.Cos(t)*.7,1));}Egg(brass,.085*s,y+.165,-.312,.018,.018,.022);
                // Flippers swept back like fins.
                Bone(core.g,P(.145*s,y,.120),Z1,5*s,-14*s,18*s,10*s,-24*s,s);Tube(c,1,.120*s,y+.010,.150,.034,.050,.215*s,y+.000,.075,.052,.020,.300*s,y-.015,-.045,.046,.016,.345*s,y-.025,-.165,.008,.006);
                // Feet trail as rudders.
                Bone(core.g,P(.060*s,y-.030,-.290),X1,8*s,-16,24,8,16,s);Tube(h,1,.050*s,y-.020,-.270,.034,.034,.075*s,y-.030,-.350,.024,.024);var foot=Here();Posed(foot.g,Turn(X1,180,P(.075*s,y-.030,-.350)),Turn(Z1,28*s,P(.075*s,y-.030,-.350)));Web(.075*s,y-.055,-.350,.80,-.12*s,h,ink);
            }
            In(core.g,core.id);Edge(suit,Dim(suit,.7),P(0,y+.150,-.060),P(0,y+.330,-.200),new Vector3D(0,.02,.075),new Vector3D(.012,0,0),.5);
            // Head turns level so the diver can see where it is going.
            Bone(core.g,P(0,y,.250),new Vector3D(1,.3,0),2,-8,6,-12,18,.6);headSeat=Here();
            Posed(headSeat.g,Turn(X1,24,P(0,y,.25)));headSeat=Here();double z1=.345;
            Egg(c,0,y+.010,z1,.134,.130,.130);foreach(int s in both)Egg(a,.074*s,y-.022,z1+.050,.066,.066,.070);
            Tube(suit,1,0,y,.262,.128,.126,0,y,.290,.134,.132);
            Tube(brass,1,-.142,y+.052,z1,.013,.015,-.098,y+.060,z1+.092,.013,.015,0,y+.066,z1+.128,.013,.015,.098,y+.060,z1+.092,.013,.015,.142,y+.052,z1,.013,.015);
            foreach(int s in both){Tube(brass,1,.060*s,y+.040,z1+.085,.053,.050,.063*s,y+.042,z1+.128,.050,.048);Egg(glass,.063*s,y+.042,z1+.130,.042,.040,.017);Egg(ink,.056*s,y+.038,z1+.141,.018,.022,.010);Egg("#FFFFFF",.049*s,y+.050,z1+.149,.007,.008,.004);}
            // Steel drill strapped over the beak.
            Tube(h,1,0,y-.030,z1+.095,.058,.046,0,y-.034,z1+.150,.050,.042);Tube(brass,1,0,y-.034,z1+.140,.062,.060,0,y-.034,z1+.165,.066,.064);
            Bone(headSeat.g,P(0,y-.034,z1+.16),Z1,140,-320,1400,60,90);
            Tube(steel,1,0,y-.034,z1+.160,.060,.060,0,y-.034,z1+.230,.044,.044,0,y-.034,z1+.310,.022,.022,0,y-.034,z1+.375,.002,.002);
            for(int k=0;k<2;k++){var screw=new List<double>();for(int j=0;j<=20;j++){double t=j/20.0,q=t*12.6+k*3.14159,r=.061*(1-t)+.004;screw.AddRange(new[]{r*Math.Cos(q),y-.034+r*Math.Sin(q),z1+.170+.190*t,.010*(1-t*.6),.010*(1-t*.6)});}Tube(k==0?brass:alloy,1,screw.ToArray());}
            headAt=P(0,y-.034,z1+.180);snout=.19;chestAt=P(0,y-.16,.05);Drive(P(0,.05,-.10),12,-9,8);
        }
    }
}
