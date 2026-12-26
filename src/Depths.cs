using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Sea monsters. #62 kraken and a wreck, #63 jellyfish, #53 breaching shark, #94 spined reef hunter,
// #335 cartoon mermaid on a pufferfish, #78 turtle with a siege engine.
// Original designs from name, type, traits and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> depths=new HashSet<int>{53,62,63,78,94,335};
        void Deep(int id){
            if(id==62)Wrecker();else if(id==63)BellJelly();else if(id==53)Breacher();else if(id==94)SpineHunter();else if(id==335)PufferRider();else SiegeTurtle();
            Body();
        }

        // Disc of sea with a rolling top and foam at the rim.
        void Water(double r,double swell){
            Rod("#173F6B",P(0,0,0),P(0,.030,0),r*.97,r,30);
            Sheet("#2F7FB5","#2F7FB5",9,48,(u,v)=>{double t=-u*6.28319;return P(r*v*Math.Sin(t),.032+swell*Math.Sin(t*3+v*7)*v*(1.15-v),r*v*Math.Cos(t));},.002);
            for(int j=0;j<22;j++){double t=j*.2856,k=.018+.008*(j%3);Egg(j%4==0?"#BFE3F2":"#EAF7FC",r*.97*Math.Sin(t),.030,r*.97*Math.Cos(t),k*1.4,k*.8,k*1.4);}
        }
        void Splash(double x,double z,double r,double tall,int n){
            for(int j=0;j<n;j++){double t=j*6.28319/n,h1=tall*(.65+.35*((j*5)%4)/3.0);var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var a0=P(x,.025,z)+o*r;Quill(j%2==0?"#D8F0FA":"#8CCBE8","#5FAAD2",a0,a0+o*(h1*.55)+new Vector3D(0,h1,0),.030,o);var d=a0+o*(h1*.62)+new Vector3D(0,h1*1.08,0);Egg("#EAF7FC",d.X,d.Y,d.Z,.011,.013,.011);Egg("#EAF7FC",a0.X,a0.Y,a0.Z,.030,.022,.030);}
        }
        void Coral(string color,double x,double z,double k,double lean){
            var p=P(x,0,z);Tube(color,1,x,0,z,.022*k,.022*k,x+.01*lean,.07*k,z,.017*k,.017*k,x+.03*lean,.15*k,z,.012*k,.012*k,x+.04*lean,.20*k,z,.009*k,.009*k);
            foreach(int s in both){Tube(color,1,x+.012*lean,.07*k,z,.012*k,.012*k,x+(.050*s+.02*lean)*k,.115*k,z+.012*s,.010*k,.010*k,x+(.060*s+.02*lean)*k,.175*k,z+.016*s,.008*k,.008*k);Tube(color,1,x+(.045*s+.02*lean)*k,.110*k,z+.010*s,.009*k,.009*k,x+(.090*s+.02*lean)*k,.150*k,z+.020*s,.006*k,.006*k);}
        }
        // Arm in three nested joints with suckers on the under side. d is the way it leaves the body.
        void Tentacle(Model3DGroup parent,Point3D[] p,Vector3D d,double r0,double r1,string skin1,string pale,int cups,double wave,double wind,double strike,double lag){
            d.Normalize();var side=Vector3D.CrossProduct(Y1,d);side.Normalize();var at=parent;
            for(int g=0;g<3;g++){
                double t0=g/3.0;at=Bone(at,Curve3(p,t0),side,wave*(1+.5*g),wind*(1+.4*g),strike*(1+.5*g),8,14,lag+g*.8);
                var v=new List<double>();for(int i=0;i<=6;i++){double t=Math.Min(1,t0+(i-.3)*.0625);if(t<0)t=0;var q=Curve3(p,t);double r=r0+(r1-r0)*Math.Pow(t,.8);v.AddRange(new[]{q.X,q.Y,q.Z,r,r});}Tube(skin1,1,v.ToArray());
                for(int i=0;i<cups/3;i++){
                    double t=t0+(i+.5)/cups,r=r0+(r1-r0)*Math.Pow(t,.8);if(t<.08)continue;var q=Curve3(p,t);var T=Curve3(p,Math.Min(1,t+.01))-Curve3(p,Math.Max(0,t-.01));T.Normalize();var n=d*T.Y-Y1*Vector3D.DotProduct(T,d);if(n.Length<.05)n=-Y1;n.Normalize();
                    foreach(int s in both){var c0=q+n*(r*.80)+side*(s*r*.46);double k=r*.40;Rod(pale,c0,c0+n*(r*.30),k,k*.85,9);Egg("#6E2C46",(c0+n*(r*.30)).X,(c0+n*(r*.30)).Y,(c0+n*(r*.30)).Z,k*.50,k*.50,k*.50);}
                }
            }
        }

        void Wrecker(){
            string hide="#8C2F4B",dark="#5E1D38",pale="#F0B9A8",wood="#7A5232",sail="#E8DEC6";
            Water(.385,.014);
            // Broken mast with a torn sail, crow's nest and a floating barrel.
            var mast=Posed(root,Turn(Z1,-13,P(.255,.0,.02)));
            Tube(wood,1,.255,.000,.020,.030,.030,.255,.300,.020,.026,.026,.255,.700,.020,.021,.021,.255,.780,.020,.019,.019);for(int j=0;j<4;j++)Edge(wood,Dim(wood,.7),P(.255,.775,.020),P(.242+.010*j,.835+.012*(j%2),.012+.006*j),new Vector3D(.007,0,0),new Vector3D(0,0,.006),.3);
            Tube(wood,1,.110,.665,.030,.013,.013,.255,.680,.030,.016,.016,.395,.640,.030,.012,.012);
            Sheet(sail,Dim(sail,.85),10,14,(u,v)=>{double x=.125+.255*u,len=(.20+.10*Math.Sin(u*9)+.05*Math.Sin(u*23));return P(x,.660-.03*u-len*v,.040+.050*Math.Sin(v*2.6)*Math.Sin(u*3.1));},.004);
            Rod(wood,P(.255,.560,.020),P(.255,.600,.020),.046,.058,10);
            Posed(root,Turn(Z1,72,P(-.27,.06,.20)));Tube(wood,1,-.27,.000,.20,.040,.040,-.27,.060,.20,.052,.052,-.27,.120,.20,.040,.040);foreach(double y in new[]{.022,.098})Tube(steel,1,-.27,y-.007,.20,.049,.049,-.27,y+.007,.20,.049,.049);

            Bone(root,P(0,.06,.05),new Vector3D(1,0,.2),2.2,-12,17,-12,16);var core=Here();trunkSeat=core;
            Tube(hide,1,0,.055,.050,.120,.115,0,.150,.055,.165,.155,0,.270,.060,.160,.150,0,.355,.050,.128,.122,0,.470,.030,.178,.165,0,.620,.015,.192,.178,0,.745,-.005,.142,.132,0,.830,-.030,.060,.056,0,.862,-.040,.006,.006);
            for(int j=0;j<30;j++){double t=j*2.39996,y=.42+.40*((j*7)%30)/30.0,r=.186*Math.Sqrt(Math.Max(.03,1-Math.Pow((y-.57)/.31,2)));Egg(j%3==0?"#C2566A":dark,r*Math.Sin(t),y,.018+r*.92*Math.Cos(t),.014+.010*(j%3),.013+.008*(j%4),.012);}
            foreach(int s in both){
                // Side fins, horns, eyes and heavy brows.
                Bone(core.g,P(.150*s,.640,0),Z1,8*s,-20*s,26*s,8*s,-20*s,.4);Sheet("#B04A62",dark,6,10,(u,v)=>P(s*(.150+.150*v*Math.Sin(3.14*Math.Pow(u,.7))),.760-.270*u+.02*v,-.010-.045*v+.014*Math.Sin(u*16)*v),.006);Sit(core);
                Tube(bone,1,.075*s,.345,.130,.028,.028,.135*s,.400,.160,.022,.022,.175*s,.485,.150,.013,.013,.160*s,.560,.120,.001,.001);
                Egg(dark,.082*s,.262,.180,.050,.044,.034);Egg("#FFC23E",.084*s,.262,.194,.039,.032,.028);Egg(ink,.085*s,.260,.216,.026,.0085,.010);Egg("#FFFFFF",.074*s,.272,.219,.006,.006,.003);
                Tube(hide,1,.020*s,.272,.212,.017,.018,.075*s,.306,.216,.023,.022,.140*s,.318,.165,.018,.020,.160*s,.290,.110,.010,.010);
            }
            Tube(ink,1,-.030,.182,.185,.014,.014,0,.172,.208,.030,.024,.030,.182,.185,.014,.014);Edge("#3B2A2E",ink,P(0,.198,.200),P(0,.146,.236),new Vector3D(.022,0,0),new Vector3D(0,.006,.014),.4);
            Jaw(core.g,P(0,.169,.181),39);
            Egg("#53343A",0,.149,.213,.039,.020,.035);
            Egg("#C75771",0,.161,.218,.027,.009,.030);
            Sit(core);
            // Eight arms; two threaten in front, one is wrapped round the mast.
            double[] spread={.40,-.46,1.12,-1.18,-1.85,2.45,-2.65};
            for(int j=0;j<7;j++){
                double t=spread[j];var d=new Vector3D(Math.Sin(t),0,Math.Cos(t));bool up=j==2||j==3;double hi=up?1.0:j<2?.02:.30+.18*(j%3),R=up?.30:.375;var b0=P(0,.110,.050);
                Point3D[] p={b0+d*.110,b0+d*(R*.62)+Y1*-.030,b0+d*(R*.92)+Y1*(.02+.13*hi),b0+d*(R*1.02)+Y1*(.06+.33*hi),b0+d*(R*.84)+Y1*(.09+.45*hi),b0+d*(R*.68)+Y1*(.05+.39*hi),b0+d*(R*.76)+Y1*(.05+.32*hi)};
                Tentacle(core.g,p,d,.050,.011,hide,pale,24,2.4,up?-9:-3,up?15:5,j*.7);
            }
            Body();var wrap=new List<double>();double[] lead={.110,.120,.080,.044,.170,.105,.120,.040,.225,.190,.105,.036};wrap.AddRange(new[]{lead[0],lead[1],lead[2],lead[3],lead[3],lead[4],lead[5],lead[6],lead[7],lead[7],lead[8],lead[9],lead[10],lead[11],lead[11]});
            for(int i=0;i<=18;i++){double q=i/18.0,t=1.1+q*13,y=.240+.330*q,x=.255+.225*y,r=.054-.014*q,k=.032-.022*q;wrap.AddRange(new[]{x+r*Math.Sin(t)*-1,y,.020+r*Math.Cos(t)+.010,k,k});}Tube(hide,1,wrap.ToArray());
            headSeat=core;headAt=P(0,.175,.18);chestAt=P(0,.30,.16);snout=.08;Drive(P(0,0,0),-3,6,-7);
        }

        void BellJelly(){
            string bell="#7FD3EE",rib="#D8F6FF",rose="#F08DB8",deep="#B4528F",sand="#D9C592";
            Rod(sand,P(0,0,0),P(0,.026,0),.300,.250,24);for(int j=0;j<7;j++){double t=j*.9;Egg(j%2==0?"#C7B07C":sand,.21*Math.Sin(t),.018,.20*Math.Cos(t),.060,.026,.050);}
            Coral("#E8735A",-.205,-.030,1.05,-1);Coral("#F2A65A",.215,-.060,.90,1);Coral("#B565C4",.165,.140,.60,1);
            Egg("#F3E3C8",-.120,.035,.175,.040,.022,.034);for(int j=0;j<5;j++){double t=1.5708+j*1.2566;Edge("#E8735A","#B84A3A",P(.040,.032,.200),P(.040+.052*Math.Cos(t),.030,.200+.052*Math.Sin(t)),new Vector3D(-.014*Math.Sin(t),0,.014*Math.Cos(t)),new Vector3D(0,.012,0),.3);}
            var lift=Posed(root,Turn(Z1,-9,P(0,.60,.03)),Turn(X1,7,P(0,.60,.03)),new TranslateTransform3D(0,.020,.035));
            Bone(lift,P(0,.88,0),new Vector3D(1,0,.4),3,-12,16,-14,18);var core=Here();trunkSeat=core;
            Func<double,double,double,Point3D> dome=(t,v,o)=>{double sc=1+.045*Math.Cos(t*16)*Math.Pow(v,5),r=(.278*Math.Pow(Math.Sin(Math.Min(1.5708,v*1.72)),.88)*(v>.86?1-.55*(v-.86):1)+o)*sc;return P(r*Math.Sin(t),.885-.325*Math.Pow(v,1.75)+o*(1-v)+.012*Math.Cos(t*16)*Math.Pow(v,6),r*Math.Cos(t));};
            Sheet(bell,rose,16,96,(u,v)=>dome(-u*6.28319,v,0),.010);
            for(int j=0;j<16;j++){double t=j*.3927;var q=new List<double>();for(int i=0;i<=7;i++){double v=.24+.105*i;var p=dome(t,v,.001);q.AddRange(new[]{p.X,p.Y,p.Z,.0065,.0065});}Tube(rib,1,q.ToArray());var e=dome(t,.985,.004);Egg("#FFF3A8",e.X,e.Y,e.Z,.0125,.0125,.0125);}
            // Four glowing rings under the crown.
            for(int j=0;j<4;j++){double t=.785+j*1.5708;var q=new List<double>();for(int i=0;i<=12;i++){double g=i*.5236;var p=dome(t+.36*Math.Sin(g),.34+.125*Math.Cos(g),.006);q.AddRange(new[]{p.X,p.Y,p.Z,.0125,.0125});}Tube(rose,1,q.ToArray());}
            Egg("#FFF3A8",0,.886,0,.034,.014,.034);
            // Frilled mouth arms.
            for(int j=0;j<5;j++){
                double t=j*1.2566+.3;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var w=new Vector3D(o.Z,0,-o.X);Bone(core.g,P(0,.640,0)+o*.050,w,5,-16,20,-10,12,j*.8);double ph=j*1.3;
                Sheet(rose,deep,22,8,(u,v)=>{double e=(u-.5)*2,wd=.062*(1-.72*v)+.012;var c0=P(0,.700-.490*v,0)+o*(.050+.055*Math.Sin(v*5+ph)*v)+w*(.030*Math.Sin(v*6+ph));return c0+w*(e*wd)+o*(.026*Math.Sin(v*34+ph+e*1.6)*Math.Abs(e));},.004);
            }
            for(int j=0;j<14;j++){
                double t=j*.4488+.1,len=.42+.10*((j*5)%4)/3.0;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var b0=dome(t,.97,-.010);var p=new Point3D[6];for(int i=0;i<6;i++){double v=i/5.0;p[i]=b0+o*(.030*Math.Sin(v*6+j)-.05*v)-Y1*(len*v);}
                Tentacle(core.g,p,o,.0085,.0035,j%2==0?rib:bell,rib,0,3.2,-10,16,j*.5);var tip=p[5];Egg("#FFF3A8",tip.X,tip.Y,tip.Z,.0085,.011,.0085);
            }
            // Small fish shelter under it.
            for(int j=0;j<4;j++){double t=j*1.62+.7;Bone(root,P(0,.3,.03),YAxis,14,20,-30,20,20,j*1.4);double x=.265*Math.Sin(t),z=.030+.225*Math.Cos(t),y=.200+.095*(j%3);var f=new Vector3D(Math.Cos(t),0,-Math.Sin(t));var c0=P(x,y,z);var n0=c0+f*.040;var m0=c0-f*.034;string col=j%2==0?"#FF9E3D":"#FFD94F";Tube(col,1,m0.X,m0.Y,m0.Z,.004,.005,c0.X,c0.Y,c0.Z,.016,.022,n0.X,n0.Y,n0.Z,.005,.006);Quill(col,Dim(col,.8),m0+f*.006,m0-f*.036+Y1*.020,.012,new Vector3D(Math.Sin(t),0,Math.Cos(t)));Quill(col,Dim(col,.8),m0+f*.006,m0-f*.036-Y1*.020,.012,new Vector3D(Math.Sin(t),0,Math.Cos(t)));foreach(int s in both)Egg(ink,c0.X+f.X*.022+s*.013*Math.Sin(t),y+.005,c0.Z+f.Z*.022+s*.013*Math.Cos(t),.005,.005,.005);}
            headSeat=core;headAt=P(0,.60,.05);chestAt=P(0,.62,.10);Drive(P(0,0,0),-2,3,-5);
        }

        void Breacher(){
            string back="#4F6478",belly="#F2F3F0",gum="#B8424E",mouth="#5A1420";
            Water(.385,.018);Splash(0,.010,.165,.150,16);
            // Built level, nose towards +z, then stood on its tail.
            Bone(root,P(0,.05,0),X1,2,-16,30,-14,20);var hold=Here();
            var g=Posed(hold.g,Turn(X1,-61,P(0,0,0)),Turn(YAxis,-8,P(0,0,0)),new ScaleTransform3D(1.16,1.16,1.16),new TranslateTransform3D(0,.395,-.010));var core=Here();trunkSeat=core;
            double[] ring={-.42,.020,.026,.000, -.30,.052,.058,.000, -.16,.104,.112,.000, -.02,.138,.146,.000, .10,.140,.142,.004, .20,.122,.112,.018, .30,.090,.070,.040, .38,.052,.038,.054, .435,.016,.014,.058, .445,.001,.001,.058};
            int rn=ring.Length/4;Func<double,int,double> get=(z,k)=>{int i=0;while(i<rn-2&&z>ring[4*i+4])i++;double f=Math.Max(0,Math.Min(1,(z-ring[4*i])/(ring[4*i+4]-ring[4*i])));Func<int,double> R=q=>ring[4*Math.Max(0,Math.Min(rn-1,q))+k];return Spline(R(i-1),R(i),R(i+1),R(i+2),f);};
            Func<double,double,double,Point3D> skin1=(z,t,o)=>{double rx=Math.Max(0,get(z,1))+o,ry=Math.Max(0,get(z,2))+o,y=ry*Math.Cos(t);if(z>.135&&y<0)y*=Math.Max(.16,1-(z-.135)*9);return P(rx*Math.Sin(t),get(z,3)+y,z);};
            Func<double,double> line=z=>1.78+.10*Math.Sin(z*26);
            Sheet(back,back,40,22,(u,v)=>{double z=.445-.765*v;return skin1(z,(u-.5)*2*line(z),0);},.004);Sheet(back,back,40,22,(u,v)=>{double z=.445-.765*v;return skin1(z,(.5-u)*2*line(z),0);},.004);
            Sheet(belly,belly,40,16,(u,v)=>{double z=.445-.765*v,q=line(z);return skin1(z,q+(6.28319-2*q)*u,0);},.004);Sheet(belly,belly,40,16,(u,v)=>{double z=.445-.765*v,q=line(z);return skin1(z,q+(6.28319-2*q)*(1-u),0);},.004);
            // Palate, throat and the upper teeth in two rows.
            Sheet(gum,gum,6,14,(u,v)=>{double z=.375-.225*v,t=1.9+(6.28319-3.8)*u;var p=skin1(z,t,-.010);return P(p.X,p.Y-.006,p.Z);},.004);Egg(mouth,0,-.030,.125,.098,.070,.050);
            for(int row=0;row<2;row++)for(int j=0;j<15;j++){double q=(j-7)/7.0,z=.372-.225*q*q-.022*row,x=(get(z,1)-.016-.010*row)*(q<0?-1:1)*Math.Pow(Math.Abs(q),.55);double y=get(z,3)-.010;Edge("#FFFFFF","#D9DDE0",P(x,y,z),P(x*.96,y-.046+.012*Math.Abs(q),z-.006),new Vector3D(.0115,0,.004*q),new Vector3D(0,0,.005),.2);}
            foreach(int s in both){
                Egg(ink,.092*s,.052,.268,.017,.017,.017);Egg("#FFFFFF",.106*s,.059,.274,.0035,.0035,.0035);Tube(back,1,.066*s,.080,.300,.008,.008,.092*s,.075,.268,.011,.010,.106*s,.062,.232,.006,.006);Egg(ink,.030*s,.052,.405,.007,.005,.007);
                for(int j=0;j<5;j++){double z=.090-.026*j;var q=new List<double>();for(int i=0;i<=4;i++){var p=skin1(z-.006*Math.Sin(i*.78),s*(1.05+.27*i),.0005);q.AddRange(new[]{p.X,p.Y,p.Z,.0050,.0050});}Tube("#26323E",1,q.ToArray());}
                Bone(core.g,P(.110*s,-.050,.030),new Vector3D(0,0,1),7*s,-26*s,34*s,14*s,-22*s,.5);Fin3(back,belly,P(.115*s,-.040,.060),P(.110*s,-.060,-.070),P(.375*s,-.165,-.130),.012);Sit(core);
                Fin3(back,belly,P(.070*s,-.075,-.120),P(.060*s,-.065,-.185),P(.150*s,-.130,-.200),.007);
            }
            Fin3(back,back,P(0,.130,.040),P(0,.118,-.115),P(0,.315,-.140),.012);
            // Notch, old scars and a snapped harpoon trailing rope.
            foreach(int j in new[]{0,1,2}){var a0=skin1(.200-.035*j,.75+.05*j,.001);var b0=skin1(.165-.035*j,1.35+.05*j,.001);Tube("#C9D2DA",1,a0.X,a0.Y,a0.Z,.0045,.0045,b0.X,b0.Y,b0.Z,.0045,.0045);}
            var h0=skin1(-.060,-.70,-.020);var hv=new Vector3D(-.62,.72,-.42);hv.Normalize();Rod("#8A6238",h0,h0+hv*.185,.0105,.0105,9);Rod(steel,h0+hv*.010,h0+hv*.052,.015,.012,9);for(int j=0;j<3;j++)Edge("#A57A48","#6B4A2A",h0+hv*.180,h0+hv*(.205+.010*j)+new Vector3D(.006*(j-1),0,0),new Vector3D(.004,0,0),new Vector3D(0,0,.004),.3);
            Path("#D9C49A",.0065,.0065,(h0+hv*.10).X,(h0+hv*.10).Y,(h0+hv*.10).Z,-.185,.120,-.120,-.200,.050,-.180,-.165,.030,-.225,-.150,.020,-.265);
            // Lower jaw.
            Jaw(core.g,P(0,-.060,.110),28);var jaw=Here();Posed(jaw.g,Turn(X1,10,P(0,-.060,.110)));
            Tube(belly,1,0,-.080,.060,.104,.052,0,-.088,.130,.098,.042,0,-.082,.210,.078,.030,0,-.070,.280,.046,.020,0,-.064,.312,.012,.010);Sheet(gum,gum,6,10,(u,v)=>P((u-.5)*2*(.082-.052*v*v),-.052+.004*Math.Sin(u*3.14),.120+.170*v),.003);
            for(int j=0;j<13;j++){double q=(j-6)/6.0,z=.294-.170*q*q,x=(.084-.045*Math.Pow((z-.120)/.18,2))*(q<0?-1:1)*Math.Pow(Math.Abs(q),.6);Edge("#FFFFFF","#D9DDE0",P(x,-.054,z),P(x*.95,-.012-.010*Math.Abs(q),z-.006),new Vector3D(.0105,0,0),new Vector3D(0,0,.005),.2);}
            headSeat=core;headAt=P(0,-.02,.24);chestAt=P(0,.42,.12);snout=.12;Drive(P(0,0,0),-2,5,-6);
        }
        // Curved triangular fin from leading root, trailing root and tip.
        void Fin3(string one,string two,Point3D lead,Point3D trail,Point3D tip,double thick){
            Func<double,double,Point3D> f=(u,v)=>{var a0=lead+(tip-lead)*v+(lead-trail)*(.16*Math.Sin(3.14159*v));var b0=trail+(tip-trail)*v+(lead-trail)*(.30*Math.Sin(3.14159*v));return a0+(b0-a0)*u;};
            Sheet(one,two,9,7,f,thick);var q=new List<double>();for(int i=0;i<=6;i++){var p=f(0,i/6.0);double r=thick*(.75-.6*i/6.0);q.AddRange(new[]{p.X,p.Y,p.Z,r,r});}Tube(one,1,q.ToArray());
        }

        void SpineHunter(){
            string red="#A8322E",cream="#F4E2C4",dark="#5A1A22",gold1="#F2B544",sand="#C9B07A";
            Rod(sand,P(0,0,0),P(0,.024,0),.330,.280,24);
            double[] rock={-.12,-.02,.110,.090, .10,.03,.120,.075, -.02,.12,.090,.055, .20,-.09,.080,.070, -.22,.08,.075,.050};for(int j=0;j<rock.Length/4;j++)Egg(j%2==0?"#6F6A86":"#585470",rock[4*j],.020,rock[4*j+1],rock[4*j+2],rock[4*j+3],rock[4*j+2]*.9);
            Coral("#E86A9A",-.235,-.060,1.15,-1);Coral("#58B7A8",.250,.050,.95,1);Coral("#F2A65A",-.060,.170,.62,-1);Coral("#9C6AD0",.090,-.130,1.0,1);
            foreach(int j in new[]{0,1,2,3})Tube("#5FA36B",1,.02+.05*j,.050,.060-.03*j,.010,.004,.03+.05*j,.120,.060-.03*j,.013,.004,.01+.05*j,.190,.060-.03*j,.009,.003,.03+.05*j,.250,.060-.03*j,.001,.001);
            Bone(root,P(0,.45,.05),new Vector3D(1,.25,0),3,-13,20,-14,16);var hold=Here();
            Posed(hold.g,Turn(X1,-8,P(0,.5,0)),new TranslateTransform3D(0,.035,.075));var core=Here();trunkSeat=core;
            double[] ring={-.205,.018,.050, -.160,.030,.058, -.090,.064,.108, .000,.098,.150, .080,.112,.158, .150,.106,.138, .215,.080,.100, .255,.045,.060};int rn=ring.Length/3;
            Func<double,int,double> get=(z,k)=>{int i=0;while(i<rn-2&&z>ring[3*i+3])i++;double f=Math.Max(0,Math.Min(1,(z-ring[3*i])/(ring[3*i+3]-ring[3*i])));Func<int,double> R=q=>ring[3*Math.Max(0,Math.Min(rn-1,q))+k];return Spline(R(i-1),R(i),R(i+1),R(i+2),f);};
            Func<double,double,double,Point3D> skin1=(z,t,o)=>P((get(z,1)+o)*Math.Sin(t),.50+(get(z,2)+o)*Math.Cos(t)+.012*Math.Cos(t),z+.020*Math.Cos(t*2)*(z>.05?1:0));
            // Body in raised bands.
            for(int j=0;j<13;j++){double z0=-.205+.0354*j,z1=z0+.0370;string col=j%2==0?red:j%4==1?cream:gold1;double o=j%2==0?.004:0;Sheet(col,col,3,34,(u,v)=>skin1(z0+(z1-z0)*v,u*6.28319,o),.003);Sheet(col,col,3,34,(u,v)=>skin1(z0+(z1-z0)*v,-u*6.28319,o),.003);}
            Egg(dark,0,.500,-.200,.022,.050,.018);
            // Back spines with webbing at the foot of each.
            for(int j=0;j<12;j++){
                double q=j/11.0,z=.150-.300*q,lean=.62-1.75*q,len=.250+.110*Math.Sin(q*2.7);var b0=skin1(z,0,-.012);var d=new Vector3D(.05*((j%2)*2-1),Math.Cos(lean),Math.Sin(lean));var e=b0+d*len;
                Bone(core.g,b0,X1,2.5,-9,-12+20*q,6,8,j*.35);for(int k=0;k<5;k++)Rod(k%2==0?cream:red,b0+d*(len*k/5.0),b0+d*(len*(k+1)/5.0),.0115-.0021*k,k==4?0:.0094-.0021*k,8);
                Quill(j%2==0?red:gold1,dark,b0,b0+d*(len*.62)-new Vector3D(0,0,.035),.030,X1);
            }
            // Side fans: long separate rays.
            foreach(int s in both){
                var at=P(.090*s,.480,.060);Bone(core.g,at,new Vector3D(.25,.6,1),6*s,-22*s,36*s,10*s,-26*s,.4);
                for(int j=0;j<9;j++){double t=-1.02+.255*j,len=.285+.075*Math.Sin(j*.42+.3);var d=new Vector3D(s*Math.Cos(t),Math.Sin(t),-.22+.03*j);d.Normalize();for(int k=0;k<4;k++){var a0=at+d*(len*k/4.0);var b0=at+d*(len*(k+1.25)/4.0);Quill(k%2==0?red:cream,k%2==0?dark:gold1,a0+new Vector3D(0,0,.002*k),b0,.034-.005*k,new Vector3D(0,.1,1));}Rod(cream,at,at+d*(len*1.12),.0062,.0008,6);}
                Sit(core);
                // Lower fins.
                for(int j=0;j<4;j++){var a0=skin1(.020-.020*j,s*2.6,-.004);Quill(j%2==0?red:cream,dark,a0,a0+new Vector3D(s*(.045+.012*j),-.150+.020*j,-.030-.028*j),.024,new Vector3D(s,0,.4));}
                // Face: hooded eye, brow streamer and whiskers.
                Egg(dark,.082*s,.560,.170,.034,.034,.034);Egg(gold1,.090*s,.560,.178,.028,.028,.028);Egg(ink,.108*s,.560,.188,.010,.017,.012);Egg("#FFFFFF",.113*s,.569,.194,.004,.004,.004);Tube(red,1,.050*s,.600,.205,.012,.012,.092*s,.598,.180,.016,.013,.112*s,.578,.140,.010,.010);
                Bone(core.g,P(.065*s,.605,.175),X1,8,-20,24,10,10,s);Tube(cream,1,.065*s,.600,.175,.010,.010,.090*s,.670,.185,.008,.008,.100*s,.730,.165,.010,.006,.115*s,.770,.130,.001,.001);
                Bone(core.g,P(.055*s,.440,.235),X1,9,-16,22,10,10,s+.7);Tube(gold1,1,.050*s,.445,.235,.011,.011,.110*s,.405,.290,.009,.009,.160*s,.330,.300,.007,.007,.175*s,.240,.265,.004,.004,.205*s,.200,.260,.001,.001);Tube(gold1,1,.030*s,.415,.225,.009,.009,.055*s,.350,.265,.007,.007,.060*s,.270,.260,.005,.005,.085*s,.225,.275,.001,.001);
                Sit(core);
            }
            for(int j=0;j<9;j++){double q=(j-4)/4.0;Quill(j%2==0?red:cream,dark,P(0,.500+.030*q,-.185),P(.004*(j%2),.500+.200*q,-.330+.050*q*q),.034,X1);}
            // Wide mouth with an underbite.
            Egg(dark,0,.478,.232,.068,.040,.046);Tube(red,1,-.082,.478,.190,.014,.014,-.050,.508,.250,.017,.016,0,.516,.276,.018,.018,.050,.508,.250,.017,.016,.082,.478,.190,.014,.014);
            for(int j=0;j<7;j++){double q=(j-3)/3.0;Rod(teeth,P(.058*q,.502-.010*q*q,.268-.050*q*q),P(.056*q,.470-.006*(j%2),.272-.050*q*q),.0080,0,6);}
            Jaw(core.g,P(0,.455,.170),30);Tube(red,1,-.080,.462,.185,.016,.016,-.054,.440,.258,.021,.020,0,.434,.292,.023,.022,.054,.440,.258,.021,.020,.080,.462,.185,.016,.016);Egg(cream,0,.424,.232,.064,.026,.054);
            for(int j=0;j<6;j++){double q=(j-2.5)/2.5;Rod(teeth,P(.056*q,.448,.284-.050*q*q),P(.055*q,.496+(j==0||j==5?.020:0),.292-.050*q*q),.0095,0,6);}
            Sit(core);headSeat=core;headAt=P(0,.48,.20);chestAt=P(0,.50,.10);snout=.10;Drive(P(0,0,0),-2,5,-6);
        }

        void PufferRider(){
            string puff="#F2C53D",tan="#C98A2E",white="#FBF4E2",tail="#2FA39A",tail2="#8FE0C8",navy="#2C4684",hair="#7B5CC9",skin2="#F3C6A0";flesh=skin2;
            Water(.350,.014);
            // Cross pufferfish, fully inflated.
            Bone(root,P(0,.05,.02),new Vector3D(1,0,.5),3,-9,14,-10,12);var fish=Here();var c0=P(0,.225,.030);
            Egg(puff,c0.X,c0.Y,c0.Z,.212,.196,.205);Egg(white,0,.180,.050,.196,.160,.196);
            for(int j=0;j<64;j++){double y=1-2*(j+.5)/64,t=j*2.39996,r=Math.Sqrt(1-y*y);var n=new Vector3D(r*Math.Sin(t),y,r*Math.Cos(t));if(n.Z>.80||n.Y>.86)continue;var a0=c0+new Vector3D(n.X*.205,n.Y*.190,n.Z*.200);Rod(n.Y<-.1?white:tan,a0,a0+n*.072,.0135,0,6);}
            for(int j=0;j<9;j++){double t=1.3+j*.46;Egg(tan,.190*Math.Sin(t),.305+.020*(j%3),.030+.180*Math.Cos(t),.030,.022,.030);}
            foreach(int s in both){
                Egg("#FFFFFF",.082*s,.290,.196,.046,.044,.034);Egg(ink,.072*s,.286,.226,.015,.019,.009);Egg("#FFFFFF",.067*s,.294,.234,.005,.005,.003);Tube(tan,1,.028*s,.300,.232,.013,.012,.075*s,.330,.222,.017,.014,.130*s,.336,.180,.012,.012);
                Bone(fish.g,P(.200*s,.220,.050),YAxis,18*s,24*s,-34*s,10*s,10*s,s);for(int j=0;j<4;j++)Quill(puff,tan,P(.198*s,.232-.010*j,.050),P(.290*s,.270-.040*j,.020),.022,Z1);Sit(fish);
            }
            Tube("#E8876B",1,-.034,.212,.226,.014,.014,0,.226,.240,.017,.016,.034,.212,.226,.014,.014,0,.196,.238,.018,.017,-.034,.212,.226,.013,.013);Egg("#6E2036",0,.211,.240,.018,.008,.008);
            for(int j=0;j<5;j++)Quill(j%2==0?puff:tan,tan,P(0,.220,-.160),P(0,.300-.040*j,-.265),.024,X1);

            // Rider sits side-saddle; one long tail in banded scales.
            Bone(root,P(0,.42,.03),new Vector3D(.5,0,1),3,-10,12,-12,20,.7);var rider=Here();trunkSeat=rider;
            Point3D[] tp={P(-.010,.455,.035),P(.085,.452,.110),P(.190,.400,.165),P(.255,.290,.185),P(.275,.185,.175),P(.300,.120,.165)};
            for(int j=0;j<14;j++){double t=j/14.0;var a0=Curve3(tp,t);var m0=Curve3(tp,t+.04);var b0=Curve3(tp,Math.Min(1,t+.082));double r=.068-.047*t;Tube(j%2==0?tail:Dim(tail,1.18),1,a0.X,a0.Y,a0.Z,r*1.05,r*1.05,m0.X,m0.Y,m0.Z,r*1.02,r*1.02,b0.X,b0.Y,b0.Z,r*.93,r*.93);}
            Bone(rider.g,tp[4],new Vector3D(0,0,1),14,20,-34,10,10,.3);foreach(int s in both)for(int j=0;j<3;j++)Quill(j%2==0?tail2:tail,Dim(tail,.8),P(.297,.125,.166),P(.297+s*(.095-.024*j)+.020,.050+.030*(s>0?1:0)-.012*j,.185+.030*j),.032,Z1);
            Sit(rider);for(int j=0;j<4;j++)Quill(tail2,tail,P(.050+.050*j,.500-.018*j*j*.4,.080+.020*j),P(.080+.055*j,.545-.030*j,.075+.020*j),.020,new Vector3D(0,.2,1));
            // Striped jersey, neckerchief.
            for(int j=0;j<7;j++){double y=.450+.030*j,r=.062+.010*Math.Sin(j*.55);Tube(j%2==0?white:navy,1,0,y,.030,r,r*.86,0,y+.031,.030,r+.001,r*.86);}Tube(navy,1,0,.655,.030,.058,.050,0,.675,.030,.030,.028);
            Sheet(navy,navy,4,8,(u,v)=>P((u-.5)*(.150-.02*v),.672-.075*v,-.022-.012*v),.006);Egg(hair,0,.640,.086,.016,.015,.012);foreach(int s in both)Tube(hair,1,0,.638,.086,.008,.007,.030*s,.600,.092,.015,.006,.036*s,.576,.090,.004,.003);
            // Slingshot arm up and out, drawing arm at the cheek.
            Bone(rider.g,P(-.060,.645,.035),new Vector3D(.3,0,1),3,8,-8,8,18,.4);Sleeve(white,navy,P(-.060,.645,.035),P(-.145,.680,.085),P(-.215,.755,.135),.027,.027);var fork=P(-.228,.785,.145);Egg("#FFFFFF",fork.X,fork.Y,fork.Z,.033,.034,.031);for(int j=0;j<3;j++)Egg("#FFFFFF",fork.X+.018,fork.Y+.014-.017*j,fork.Z+.022,.016,.011,.013);
            Rod("#8A6238",fork-Y1*.045,fork+Y1*.052,.012,.012,9);foreach(int s in both)Tube("#8A6238",1,fork.X,fork.Y+.045,fork.Z,.012,.012,fork.X+.030*s,fork.Y+.080,fork.Z+.012*s,.011,.011,fork.X+.040*s,fork.Y+.135,fork.Z+.018*s,.009,.009);
            Bone(rider.g,P(.060,.645,.035),new Vector3D(0,1,.3),3,-12,30,8,18,.4);Sleeve(white,navy,P(.060,.645,.035),P(.150,.675,.075),P(.085,.735,.150),.027,.027);Egg("#FFFFFF",.070,.752,.160,.031,.031,.030);
            var pouch=P(.040,.775,.170);foreach(int s in both)Rod("#E0C08A",fork+new Vector3D(.040*s,.132,.018*s),pouch,.0045,.0055,6);for(int j=0;j<5;j++){double t=1.5708+j*1.2566;Edge("#FF7F6A","#C94F44",pouch,pouch+new Vector3D(Math.Cos(t)*.044,Math.Sin(t)*.044,.004),new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.014,new Vector3D(0,0,.012),.25);}
            // Head turned to the shot, hair in a big wave, sailor cap.
            Bone(rider.g,P(0,.690,.030),new Vector3D(.5,0,1),4,-8,10,-14,18,1);var head=Here();Posed(head.g,Turn(YAxis,-14,P(0,.70,.03)),Turn(Z1,6,P(0,.70,.03)));head=Here();
            Tube(skin2,1,0,.665,.030,.022,.022,0,.720,.034,.022,.022);Comic(0,.800,.035,.096,skin2,"#A8382C",true);
            Tube(hair,1,0,.770,-.015,.100,.070,0,.840,.000,.106,.088,0,.885,.010,.080,.076,0,.905,.012,.030,.030);
            for(int j=0;j<6;j++){double q=j/5.0;Egg(j%2==0?hair:Dim(hair,1.15),-.075+.150*q,.876-.030*q*q,.092-.045*Math.Abs(q-.45),.032,.026,.028);}
            Bone(head.g,P(.05,.82,-.03),X1,6,12,-16,10,14,.6);foreach(int s in both)Tube(s>0?hair:Dim(hair,1.15),1,.070*s,.835,-.010,.040,.036,.125*s,.750,-.030,.044,.038,.115*s,.650,-.040,.038,.032,.150*s,.570,-.030,.028,.024,.200*s,.555,-.010,.014,.012,.205*s,.585,.000,.001,.001);
            Sit(head);foreach(int s in both)for(int j=0;j<3;j++)Quill(tail2,tail,P(.092*s,.795,.030),P((.165-.012*j)*s,.835-.040*j,-.005),.018,Z1);
            Tube(white,1,.020,.892,.010,.066,.064,.026,.915,.008,.076,.074,.030,.932,.006,.064,.062);Tube(navy,1,.021,.894,.010,.069,.067,.022,.902,.010,.070,.068);Tube(white,1,.030,.930,.006,.046,.044,.034,.956,.004,.040,.038,.035,.964,.004,.008,.008);
            headSeat=rider;headAt=P(-.21,.84,.10);chestAt=P(0,.55,.08);snout=.06;Drive(P(0,0,0),-3,5,-7);
        }

        void SiegeTurtle(){
            string hide="#6E8A5A",dark="#48613E",shell="#7A5A38",scute="#A57F4C",rim="#5A4028",wood="#94683C",rope="#D9C49A",stone="#8D8FA0";
            var hold=Posed(root,new TranslateTransform3D(0,0,.055));
            Bone(hold,P(0,.05,0),X1,1.2,-7,9,-7,12);var core=Here();trunkSeat=core;
            Tube("#D8C58E",1,0,.095,-.235,.120,.034,0,.100,-.100,.225,.050,0,.100,.080,.225,.050,0,.110,.215,.130,.038);
            Func<double,double,double,Point3D> dome=(x,z,o)=>{double q=Math.Max(0,1-x*x-z*z);return P((.262+o)*x,.135+(.190+o)*Math.Pow(q,.55),(.312+o)*z-.005);};
            Sheet(shell,shell,14,44,(u,v)=>{double t=-u*6.28319,r=Math.Sin(v*1.5708);return dome(r*Math.Sin(t),r*Math.Cos(t),0);},.006);
            // Raised scutes with growth rings.
            double[] plate={0,.66,.27, 0,.22,.29, 0,-.24,.29, 0,-.68,.27, .47,.45,.29, .54,-.02,.29, .47,-.48,.29, -.47,.45,.29, -.54,-.02,.29, -.47,-.48,.29};
            for(int j=0;j<plate.Length/3;j++)for(int k=0;k<3;k++){double px=plate[3*j],pz=plate[3*j+1],R=plate[3*j+2]*(1-.30*k);int lay=k;string col=k==0?rim:k==1?scute:Dim(scute,1.18);Sheet(col,col,3,6,(u,v)=>{double t=-u*6.28319+.5236,x=px+R*v*Math.Sin(t),z=pz+R*v*Math.Cos(t),m=Math.Sqrt(x*x+z*z);if(m>.985){x*=.985/m;z*=.985/m;}return dome(x,z,.006+.007*lay+.006*(1-v));},.006);}
            for(int j=0;j<20;j++){double t=j*.31416;var o=new Vector3D(Math.Sin(t),0,Math.Cos(t));var p=P(.262*o.X,.130,.312*o.Z-.005);Egg(j%2==0?rim:scute,p.X,p.Y,p.Z,.044,.024,.044);}
            for(int j=0;j<7;j++){double t=.8+j*1.9;var p=dome(.80*Math.Sin(t),.80*Math.Cos(t),0);Rod("#E9E2D2",p,p+new Vector3D(Math.Sin(t)*.012,.022,Math.Cos(t)*.012),.017,.010,8);Egg(ink,p.X+Math.Sin(t)*.012,p.Y+.022,p.Z+Math.Cos(t)*.012,.007,.004,.007);}
            foreach(int s in both){
                // Flippers, planted like legs.
                foreach(bool front in new[]{true,false}){
                    var at=front?P(.185*s,.120,.175):P(.175*s,.105,-.200);var el=front?P(.310*s,.085,.225):P(.265*s,.070,-.275);var end=front?P(.385*s,.012,.115):P(.300*s,.012,-.375);
                    Bone(core.g,at,new Vector3D(0,1,.3),3*s,front?14*s:0,front?-22*s:0,6*s,8*s,front?0:1);Tube(hide,1,at.X,at.Y,at.Z,.060,.046,el.X,el.Y,el.Z,.052,.036,(el.X+end.X)*.5,(el.Y+end.Y)*.5,(el.Z+end.Z)*.5,.054,.024,end.X,end.Y,end.Z,.014,.008);
                    for(int j=0;j<6;j++){double q=.25+.12*j;var p=at+(el-at)*q+Y1*.040;Egg(j%2==0?dark:"#8FAE72",p.X,p.Y-.010*j,p.Z+.018*((j%3)-1),.018,.012,.018);}
                    for(int j=0;j<3;j++){var p=el+(end-el)*(.45+.18*j);Rod(bone,p+new Vector3D(.024*s,0,front?.030:-.010),p+new Vector3D(.052*s,-.012,front?.044:-.024),.011,0,7);}
                }
            }
            Tube(hide,1,0,.105,-.290,.030,.026,.010,.070,-.350,.018,.016,.020,.040,-.395,.002,.002);
            // Old, patient head in a riveted iron cap.
            var hp=P(0,.245,.395);Bone(core.g,P(0,.150,.270),X1,2.4,16,-10,12,16,.6);var neck=Here();
            Tube(hide,1,0,.140,.225,.078,.070,0,.170,.300,.066,.064,0,.220,.360,.060,.060);for(int j=0;j<4;j++)Tube(dark,1,0,.148+.018*j,.262+.026*j,.073-.004*j,.068-.003*j,0,.152+.018*j,.268+.026*j,.073-.004*j,.068-.003*j);
            Egg(hide,0,hp.Y,hp.Z,.074,.066,.086);Tube("#D9B65C",1,0,hp.Y+.012,hp.Z+.055,.056,.036,0,hp.Y+.004,hp.Z+.095,.038,.030,0,hp.Y-.022,hp.Z+.122,.010,.014);
            foreach(int s in both){Egg("#F4E9C6",.056*s,hp.Y+.018,hp.Z+.046,.021,.020,.019);Egg(ink,.066*s,hp.Y+.016,hp.Z+.057,.009,.010,.008);Tube(dark,1,.030*s,hp.Y+.032,hp.Z+.070,.010,.010,.058*s,hp.Y+.036,hp.Z+.052,.014,.012,.078*s,hp.Y+.020,hp.Z+.022,.010,.010);Egg(ink,.013*s,hp.Y+.018,hp.Z+.096,.005,.005,.005);}
            Tube("#707A8C",1,0,hp.Y+.040,hp.Z-.016,.080,.080,0,hp.Y+.066,hp.Z-.020,.066,.066,0,hp.Y+.086,hp.Z-.022,.030,.030,0,hp.Y+.112,hp.Z-.022,.004,.004);for(int j=0;j<8;j++)Egg(gold,.080*Math.Sin(j*.785),hp.Y+.046,hp.Z-.016+.080*Math.Cos(j*.785),.007,.007,.007);
            Bone(neck.g,P(0,hp.Y-.030,hp.Z),X1,2,8,16,10,6,.5);Tube("#C9A24E",1,0,hp.Y-.040,hp.Z+.010,.060,.020,0,hp.Y-.042,hp.Z+.070,.044,.016,0,hp.Y-.036,hp.Z+.104,.012,.008);

            // Siege engine: deck, straps, braced frame and throwing arm.
            Sit(core);foreach(int s in both){
                Tube(wood,.35,.105*s,.345,-.175,.018,.018,.105*s,.345,.165,.018,.018);
                Tube(wood,.35,.105*s,.345,.010,.019,.019,.098*s,.600,.010,.016,.016);Tube(wood,.35,.105*s,.350,.150,.012,.012,.099*s,.560,.020,.012,.012);Tube(wood,.35,.105*s,.350,-.150,.012,.012,.099*s,.560,.000,.012,.012);
                Path("#6B3F26",.012,.006,.105*s,.350,.120,.190*s,.285,.125,.268*s,.150,.120,.235*s,.080,.110);Path("#6B3F26",.012,.006,.105*s,.350,-.130,.190*s,.275,-.135,.262*s,.150,-.130,.225*s,.080,-.120);
                Rod(steel,P(.120*s,.590,.010),P(.090*s,.590,.010),.026,.026,12);
            }
            foreach(double z in new[]{-.150,.0,.140})Tube(wood,.35,-.120,.352,z,.014,.014,.120,.352,z,.014,.014);Tube(wood,.35,-.098,.640,.045,.013,.013,.098,.640,.045,.013,.013);foreach(int s in both)Tube(wood,.35,.098*s,.595,.010,.013,.013,.098*s,.645,.045,.013,.013);
            for(int j=0;j<6;j++)Tube(rope,1,-.060+.024*j,.590,.010,.034,.034,-.044+.024*j,.590,.010,.034,.034);
            // Rests pulled back; swings over the top when it strikes.
            Bone(core.g,P(0,.590,.010),X1,.6,-9,104,-6,14);
            Tube(wood,.35,0,.622,.075,.020,.020,0,.590,.010,.021,.021,0,.505,-.150,.017,.017,0,.440,-.275,.014,.014);foreach(double q in new[]{.35,.65}){var p=P(0,.590-.150*q,.010-.285*q);Tube(rope,1,p.X,p.Y,p.Z,.024,.024,p.X,p.Y-.008,p.Z-.015,.024,.024);}
            Tube(wood,1,0,.418,-.300,.030,.030,0,.436,-.306,.060,.058,0,.462,-.314,.074,.072);Egg(stone,0,.492,-.322,.064,.060,.062);for(int j=0;j<7;j++){double t=j*.9;Egg(j%2==0?"#74768A":"#A6A8B8",.050*Math.Sin(t),.505+.018*(j%3),-.322+.050*Math.Cos(t),.022,.020,.022);}
            // Pennant.
            Sit(core);Rod(wood,P(.098,.600,-.010),P(.098,.860,-.010),.008,.006,8);Egg(gold,.098,.866,-.010,.013,.013,.013);Bone(core.g,P(.098,.80,-.010),YAxis,12,20,-30,10,20);Sheet("#C8443A","#8E2C2A",5,12,(u,v)=>P(.100+.165*u,.848-.100*v+.050*u*(v-.5)*1.6-.01*u,-.010+.020*Math.Sin(u*7)*u),.004);
            headSeat=core;headAt=P(0,.78,.02);chestAt=P(0,.25,.20);snout=.10;Drive(P(0,0,0),-3,5,-5);
        }
    }
}
