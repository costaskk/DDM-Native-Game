using System;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// #64 a chrysalis about to open, #224 a serpent of cut gems in its geode,
// #225 a serpent whose body is the arch of a rainbow.
// Original designs from name, type and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        static readonly HashSet<int> prisms=new HashSet<int>{64,224,225};
        static readonly string[] hues={"#E8485A","#F28C38","#F5CC45","#58C472","#3FB0DC","#4C68D8","#9A5AD0"};
        void Prism(int id){if(id==64)Hatching();else if(id==224)GemSerpent();else SkyArch();Body();}

        // Smooth path through points.
        static Point3D Curve3(Point3D[] p,double t){
            int n=p.Length-1;double q=Math.Max(0,Math.Min(1,t))*n;int i=Math.Min(n-1,(int)q);double f=q-i;
            var a0=p[Math.Max(0,i-1)];var b0=p[i];var c0=p[i+1];var d0=p[Math.Min(n,i+2)];
            return new Point3D(Spline(a0.X,b0.X,c0.X,d0.X,f),Spline(a0.Y,b0.Y,c0.Y,d0.Y,f),Spline(a0.Z,b0.Z,c0.Z,d0.Z,f));
        }
        // Six-sided cut stone from a to b, widest at the girdle.
        void Gem(string color,Point3D a0,Point3D b0,double ra,double rm,double rb,double waist=.45){
            var d=b0-a0;d.Normalize();var u=Vector3D.CrossProduct(d,Math.Abs(d.Y)>.9?X1:Y1);u.Normalize();var w=Vector3D.CrossProduct(u,d);var mid=a0+(b0-a0)*waist;
            string[] tone={Dim(color,1.22),color,Dim(color,.78)};
            for(int j=0;j<6;j++){
                double t=j*1.0472,q=t+1.0472;var e=u*Math.Cos(t)+w*Math.Sin(t);var f=u*Math.Cos(q)+w*Math.Sin(q);string one=tone[(j*2)%3],two=tone[(j*2+1)%3];
                Face(one,a0+e*ra,a0+f*ra,mid+f*rm,mid+e*rm,mid);Face(two,mid+e*rm,mid+f*rm,b0+f*rb,b0+e*rb,mid);
                if(ra>.002)Outward(two,a0,a0+f*ra,a0+e*ra,mid);if(rb>.002)Outward(one,b0,b0+e*rb,b0+f*rb,mid);
            }
        }
        void Outward(string color,Point3D p,Point3D q,Point3D r,Point3D core0){
            if(Vector3D.CrossProduct(q-p,r-p).Length<1e-10)return;
            if(Vector3D.DotProduct(Vector3D.CrossProduct(q-p,r-p),p-core0+(q-core0)+(r-core0))<0)Facet(color,p,r,q);else Facet(color,p,q,r);
        }
        void Face(string color,Point3D p,Point3D q,Point3D r,Point3D s,Point3D core0){Outward(color,p,q,r,core0);Outward(color,p,r,s,core0);}
        void Shard(string color,Point3D at,Vector3D dir,double r,double len){dir.Normalize();Gem(color,at,at+dir*len,r*.80,r,0,.62);}

        void Hatching(){
            string shell="#4F8F74",plate="#2F6353",pad="#A9C46C",gilt="#D9A93E",silk="#EFE9D8",bark="#6B4A34",dark="#2A1B26",light="#FFB648";
            // Moss, roots and a hooked branch.
            Rod("#2F4630",P(0,0,0),P(0,.016,0),.325,.315,28);Rod("#3E5A38",P(0,.014,0),P(0,.034,0),.315,.245,28);for(int j=0;j<9;j++){double t=j*.698;Egg(j%2==0?"#557A42":"#3E5A38",.235*Math.Sin(t),.030,.205*Math.Cos(t),.062,.026,.052);}
            Tube(bark,1,-.250,.000,-.130,.070,.066,-.262,.120,-.145,.048,.046,-.290,.340,-.150,.040,.040,-.235,.600,-.125,.036,.036,-.110,.800,-.070,.032,.032,.040,.865,-.010,.027,.027,.175,.815,.030,.018,.018,.215,.735,.045,.004,.004);
            foreach(int s in both)Tube(bark,1,-.250,.060,-.130,.034,.034,-.250+.090*s,.030,-.080,.024,.024,-.250+.150*s,.004,-.040,.006,.006);
            Tube(bark,1,-.285,.400,-.150,.022,.022,-.360,.520,-.130,.015,.015,-.390,.640,-.110,.003,.003);Tube(bark,1,-.170,.720,-.100,.020,.020,-.200,.860,-.120,.013,.013,-.170,.960,-.110,.002,.002);
            double[] leaf={-.390,.640,-.110,-.46,.70,-.02, -.375,.560,-.120,-.47,.52,-.04, -.170,.950,-.110,-.10,1.03,-.04, -.195,.850,-.120,-.28,.92,-.05, .205,.745,.045,.30,.70,.10, .120,.840,.020,.22,.92,.06, -.330,.480,-.140,-.36,.38,-.03};
            for(int j=0;j<leaf.Length/6;j++)Quill(j%3==0?"#7FA648":"#5F8C3E","#3F6630",P(leaf[6*j],leaf[6*j+1],leaf[6*j+2]),P(leaf[6*j+3],leaf[6*j+4],leaf[6*j+5]),.040,new Vector3D(0,.6,1));
            // Chrysalis swings from the silk button.
            const double cx=.045,cz=.020;var hang=P(cx,.855,-.008);
            Egg(silk,cx,.852,-.008,.044,.030,.044);
            Bone(root,hang,new Vector3D(1,0,.15),3,-15,27,-16,10);trunkSeat=Here();
            for(int j=0;j<7;j++){double t=j*.8976;Tube(silk,1,cx+.030*Math.Sin(t),.862,-.008+.030*Math.Cos(t),.006,.006,cx+.020*Math.Sin(t+.7),.815,.004+.020*Math.Cos(t+.7),.005,.005,cx+.034*Math.Sin(t+1.2),.772,.012+.034*Math.Cos(t+1.2),.004,.004);}
            Func<double,double> R=y=>.052+.148*Math.Pow(Math.Sin(3.14159*Math.Max(0,Math.Min(1,(.815-y)/.735))*.94),.72)*(y>.52?1:1-.10*(.52-y));
            Func<double,double,double,Point3D> on=(y,t,o)=>P(cx+(R(y)+o)*Math.Sin(t),y,cz+(R(y)+o)*.92*Math.Cos(t));
            var v=new List<double>();for(int i=0;i<=11;i++){double y=.800-.0645*i;v.AddRange(new[]{cx,y,cz,R(y),R(y)*.92});}v.AddRange(new[]{cx,.068,cz+.010,.030,.030,cx,.052,cz+.012,.004,.004});Tube(shell,1,v.ToArray());
            // Overlapping rings over the abdomen, each with gold studs.
            for(int r=0;r<5;r++){
                double y=.775-.052*r;Tube(r%2==0?plate:shell,1,cx,y+.012,cz,R(y+.012)+.004,(R(y+.012)+.004)*.92,cx,y-.018,cz,R(y-.018)+.014,(R(y-.018)+.014)*.92,cx,y-.040,cz,R(y-.040)+.017,(R(y-.040)+.017)*.92,cx,y-.046,cz,R(y-.046)+.004,(R(y-.046)+.004)*.92);
                for(int j=0;j<10;j++){var p=on(y-.026,j*.6283+r*.314,.018);Egg(gilt,p.X,p.Y,p.Z,.0085,.0085,.0085);}
            }
            // Folded wing cases with raised veins, and a keeled back.
            foreach(int s in both){
                Sheet(pad,Dim(pad,.7),12,10,(u,w)=>{double y=.545-.430*w,lo=.74-.36*w,hi=2.10-1.10*w*w;return on(y,s*(lo+(hi-lo)*u),.013+.012*Math.Sin(3.14*u));},s*.010);
                for(int j=0;j<4;j++){var q=new List<double>();for(int i=0;i<=6;i++){double w=.04+.145*i,u=.12+.25*j,y=.545-.430*w,lo=.74-.36*w,hi=2.10-1.10*w*w;var p=on(y,s*(lo+(hi-lo)*u),.026);q.AddRange(new[]{p.X,p.Y,p.Z,.0055*(1.1-w*.7),.0055*(1.1-w*.7)});}Tube(plate,1,q.ToArray());}
                for(int j=0;j<3;j++){var p=on(.470-.090*j,s*(1.25-.13*j),.026);Egg(gilt,p.X,p.Y,p.Z,.017-.003*j,.022-.004*j,.012);}
            }
            for(int j=0;j<6;j++){var p=on(.520-.075*j,3.14159,.0);Edge(plate,Dim(plate,.7),p,P(p.X,p.Y+.020,p.Z-.062+.006*j),new Vector3D(0,.030,0),new Vector3D(.012,0,0),.4);}
            // The split: dark gap, light inside, one eye awake.
            Func<double,double> gap=w=>.56*Math.Pow(Math.Sin(3.14159*Math.Min(1,.03+.95*w)),.75);
            Func<int,double,double> tooth=(k,w)=>1+.17*((k%2)*2-1)*(w>.08&&w<.92?1:0);
            Sheet(dark,dark,16,8,(u,w)=>on(.560-.400*w,(u-.5)*2*gap(w),.006),.004);
            Sheet(light,light,14,8,(u,w)=>on(.520-.320*w,(u-.5)*2*gap(w)*.70,.010),.004);Sheet(dark,dark,12,8,(u,w)=>on(.480-.240*w,(u-.5)*2*gap(w)*.60,.014),.004);
            foreach(int s in both){var q=new List<double>();for(int k=0;k<=12;k++){double w=k/12.0;var p=on(.566-.412*w,s*gap(w)*tooth(k,w),.012);q.AddRange(new[]{p.X,p.Y,p.Z,.0135,.0125});}Tube(shell,1,q.ToArray());}
            var eye=on(.362,0,.012);Egg("#FFF1CC",eye.X,eye.Y,eye.Z,.058,.052,.026);Egg("#E8832A",eye.X,eye.Y,eye.Z+.013,.041,.042,.020);Egg(ink,eye.X,eye.Y,eye.Z+.026,.012,.034,.011);Egg("#FFFFFF",eye.X-.014,eye.Y+.016,eye.Z+.034,.008,.009,.004);
            Sheet(dark,dark,3,10,(u,w)=>P(eye.X+(u-.5)*.122,eye.Y+.056-.024*w-.090*(u-.5)*(u-.5)*2.4,eye.Z+.022-.075*(u-.5)*(u-.5)*3+.006*w),.006);
            // Two hooked feet are already pushing the shell apart.
            foreach(int s in both){double y=s>0?.440:.255;Bone(trunkSeat.g,on(y,s*.15,.010),Z1,5*s,14*s,-24*s,10*s,6*s,s);var a0=on(y,s*.12,.012);var b0=on(y+.018,s*.34,.050);var c0=on(y+.004,s*.56,.036);var d0=on(y-.020,s*.66,.016);Tube("#7B3F5C",1,a0.X,a0.Y,a0.Z,.017,.017,b0.X,b0.Y,b0.Z,.016,.016,c0.X,c0.Y,c0.Z,.011,.011);Tube(bone,1,c0.X,c0.Y,c0.Z,.011,.011,(c0.X+d0.X)*.5,(c0.Y+d0.Y)*.5,(c0.Z+d0.Z)*.5+.008,.008,.008,d0.X,d0.Y,d0.Z,.001,.001);}
            // Guy lines of silk to the branch and the moss.
            Body();double[] guy={-.270,.500,-.130,-.100,.560,-.030, -.285,.360,-.140,-.110,.430,-.030, .240,.030,.080,.130,.180,.040, .150,.030,-.180,.090,.200,-.080, -.150,.040,.160,-.040,.190,.090};
            for(int j=0;j<guy.Length/6;j++){Rod(silk,P(guy[6*j],guy[6*j+1],guy[6*j+2]),P(guy[6*j+3],guy[6*j+4],guy[6*j+5]),.0045,.0035,6);Egg(silk,guy[6*j],guy[6*j+1],guy[6*j+2],.013,.009,.013);}
            headSeat=trunkSeat;headAt=P(cx,.362,.03);chestAt=P(cx,.36,.12);Drive(P(0,0,0),-2,3,-6);
        }

        void GemSerpent(){
            string stone="#5A5468",rind="#3E3A4C",ice="#D8F2FA";
            // Broken geode: rough rind outside, crystals inside.
            Rod(rind,P(0,0,0),P(0,.034,0),.335,.315,13);
            for(int j=0;j<13;j++){
                double t=j*.4833+.2;bool front=Math.Cos(t)>.55;double hgt=front?.060:.100+.045*(j%3),x=.335*Math.Sin(t),zz=.310*Math.Cos(t);
                Gem(j%2==0?stone:rind,P(x*.96,-.004,zz*.96),P(x*1.10,hgt,zz*1.10),.080,.086,.040,.40);
                if(!front)Shard(hues[(j*3)%7],P(x*.84,.030,zz*.84),new Vector3D(-x*.35,1,-zz*.35),.030,.120+.050*(j%3));Shard(ice,P(x*.72,.025,zz*.72),new Vector3D(x*.5,1,zz*.5),.018,.065+.025*(j%2));
            }
            // Coil, then a rearing neck, all in graded stones.
            Func<double,Point3D> coil=t=>{double q=2.55+t*6.1,r=.120+.105*Math.Min(1,t*1.8)-.075*Math.Max(0,t-.72)/.28;return P(r*1.08*Math.Sin(q),.070+.115*Math.Max(0,t-.35)/.65,r*Math.Cos(q)*.95);};
            Func<double,double> fat=t=>.020+.052*Math.Pow(t,.75);
            const int N=22;
            for(int j=0;j<N;j++){
                double t=j/(double)N,q=(j+1.12)/N;var a0=coil(t);var b0=coil(q);double r=fat(t);string hue=hues[(j/2+1)%7];
                Gem(hue,a0,b0,r*.80,r*1.10,r*.84);if(j%2==1&&j>3)Shard(ice,a0+(b0-a0)*.5+new Vector3D(0,r*.70,0),new Vector3D((a0.X)*.8,1,(a0.Z)*.8),.013,.052);
            }
            var foot=coil(1.0);
            Point3D[] path={foot,P(.080,.265,.010),P(.035,.385,-.010),P(-.010,.510,.000),P(-.005,.620,.060),P(0,.690,.125)};
            Bone(root,foot,new Vector3D(1,.25,0),2.4,-15,20,-14,22);var neck=Here();trunkSeat=neck;
            const int M=11;for(int j=0;j<M;j++){
                double t=j/(double)M,q=(j+1.12)/M;var a0=Curve3(path,t);var b0=Curve3(path,q);double r=.080-.026*t;string hue=hues[(j+5)%7];Gem(hue,a0,b0,r*.80,r*1.10,r*.82);
                var d=b0-a0;d.Normalize();var back=Vector3D.CrossProduct(d,X1);if(back.Z>0&&t<.6||back.Y<0&&t>=.6)back=-back;Shard(ice,a0+(b0-a0)*.5+back*(r*.75),back*1.0-d*.7,.018,.085-.025*t);
                var bel=a0+(b0-a0)*.5-back*(r*.82);Gem(ice,bel-d*.020,bel+d*.020,.020,.034*(1-.35*t),.020);
            }
            // Wings: separate blades of crystal, one for each hue.
            foreach(int s in both){
                var at=P(.045*s,.470,-.030);Bone(neck.g,at,new Vector3D(.15,.55,1),6*s,-18*s,34*s,12*s,-44*s,.4);var wing=Here();
                var el=P(.190*s,.610,-.095);Gem(stone,at,el,.026,.034,.022);Gem(ice,el,P(.300*s,.730,-.115),.022,.028,.012);
                for(int j=0;j<7;j++){
                    double t=j/6.0;var f=t<.5?at+(el-at)*(.35+1.3*t):el+(P(.300*s,.730,-.115)-el)*((t-.5)*1.9);double ang=-.62+1.72*t,l=.215+.165*Math.Sin(.6+t*2.0);var d=new Vector3D(s*Math.Cos(ang),Math.Sin(ang),-.14);d.Normalize();var side=new Vector3D(-s*Math.Sin(ang),Math.Cos(ang),0);
                    var tip=f+d*l;Edge(Dim(hues[j],1.22),hues[j],f,tip,side*.034,new Vector3D(0,0,.017),.62);
                }
                Shard(ice,P(.300*s,.725,-.115),new Vector3D(.35*s,1,0),.016,.075);
            }
            // Cut-stone head, open jaw, crown of shards.
            var hd=P(0,.690,.125);Bone(neck.g,hd,X1,2,-14,10,-14,16,.5);var head=Here();
            string face="#7FD4E8",jaw="#4C9CC8";double y0=hd.Y,z0=hd.Z;
            Gem(face,P(0,y0-.004,z0-.060),P(0,y0+.022,z0+.105),.050,.082,.056,.50);Gem(ice,P(0,y0+.026,z0+.070),P(0,y0-.004,z0+.265),.050,.046,.022,.35);
            foreach(int s in both){
                Gem(hues[5],P(.026*s,y0+.052,z0+.120),P(.074*s,y0+.082,z0-.010),.010,.022,.010);
                Egg(ink,.060*s,y0+.036,z0+.085,.020,.016,.024);Egg("#FFE27A",.064*s,y0+.036,z0+.092,.016,.0115,.018);Egg(ink,.074*s,y0+.036,z0+.100,.005,.010,.006);
                Shard(hues[2],P(.044*s,y0+.066,z0-.020),new Vector3D(.35*s,.75,-1),.022,.215);Shard(hues[4],P(.070*s,y0+.034,z0-.030),new Vector3D(.85*s,.45,-1),.018,.150);Shard(hues[6],P(.066*s,y0-.020,z0-.015),new Vector3D(1.0*s,-.10,-.8),.015,.110);
                for(int j=0;j<4;j++)Rod("#FFFFFF",P((.036-.005*j)*s,y0-.018,z0+.130+.034*j),P((.037-.005*j)*s,y0-.050+(j==2?-.014:0),z0+.134+.034*j),.0085,0,6);
                Egg(ink,.013*s,y0+.014,z0+.255,.006,.005,.006);
            }
            Shard(ice,P(0,y0+.070,z0+.020),new Vector3D(0,1,-.9),.022,.130);
            Jaw(head.g,P(0,y0-.040,z0-.010),33);Gem(jaw,P(0,y0-.052,z0-.030),P(0,y0-.092,z0+.215),.040,.044,.014,.35);foreach(int s in both)for(int j=0;j<3;j++)Rod("#FFFFFF",P((.030-.006*j)*s,y0-.060-.009*j,z0+.105+.036*j),P((.030-.006*j)*s,y0-.030-.009*j,z0+.110+.036*j),.0075,0,6);
            headSeat=head;headAt=P(0,y0,z0+.06);chestAt=P(0,.50,.05);snout=.20;Drive(P(0,0,0),-2,4,-6);
        }

        void SkyArch(){
            string pearl="#F2EEF6",under="#D9CFE6",cloud="#EDF2FA",shade="#C3D0E6",sun="#FFD766";
            // Held forward so the summoning beam stays behind the arch.
            var sky=Posed(root,new TranslateTransform3D(.020,0,.110));
            // Two banks of cloud.
            double[] puff={-.330,.060,-.100,.115, -.215,.045,-.040,.095, -.425,.040,-.020,.085, -.330,.035,.070,.090, -.240,.110,-.130,.080, -.415,.110,-.140,.075, -.110,.030,.020,.075, .020,.028,-.060,.070, .150,.035,.030,.085, .275,.050,-.030,.100, .385,.035,.030,.080, .300,.030,.105,.080, .210,.080,-.080,.070, .060,.020,.110,.060, -.120,.020,.130,.055};
            for(int j=0;j<puff.Length/4;j++)Egg(j%3==1?shade:cloud,puff[4*j]*.92,puff[4*j+1],puff[4*j+2]*.85-.085,puff[4*j+3]*1.12,puff[4*j+3]*.80,puff[4*j+3]);
            Point3D[] path={P(-.345,.040,-.105),P(-.385,.240,-.120),P(-.330,.480,-.135),P(-.190,.690,-.140),P(.010,.770,-.130),P(.210,.700,-.105),P(.325,.540,-.055),P(.315,.390,.010),P(.230,.325,.065),P(.160,.345,.120)};
            var hub=P(-.03,.33,-.11);
            Func<double,double> fat=t=>(t<.12?.066+.09*t:.077+.016*Math.Sin((t-.12)/.88*3.14159))*(t>.72?1-.95*(t-.72):1);
            Func<double,double,double,Point3D> skin0=(t,th,o)=>{
                var p=Curve3(path,t);var d=Curve3(path,Math.Min(1,t+.01))-Curve3(path,Math.Max(0,t-.01));d.Normalize();var up=t<.70?p-hub:new Vector3D(p.X-hub.X,(p.Y-hub.Y)*(1-(t-.70)*3.2)+(t-.70)*.9,(p.Z-hub.Z)-(t-.70)*.55);
                up-=d*Vector3D.DotProduct(up,d);up.Normalize();var side=Vector3D.CrossProduct(d,up);double r=fat(t)+o;return p+up*(r*Math.Cos(th))+side*(r*Math.Sin(th));
            };
            Action<double,double> stretch=(t0,t1)=>{
                int rows=Math.Max(4,(int)((t1-t0)*46));
                Sheet(pearl,pearl,rows,20,(u,w)=>skin0(t0+(t1-t0)*w,u*6.28319,0),.002);Sheet(pearl,pearl,rows,20,(u,w)=>skin0(t0+(t1-t0)*w,-u*6.28319,-.002),.002);
                for(int k=0;k<7;k++){int b0=k;Sheet(hues[k],hues[k],rows,3,(u,w)=>skin0(t0+(t1-t0)*w,-1.33+.38*(b0+u),.0055),.004);Sheet(hues[k],hues[k],rows,3,(u,w)=>skin0(t0+(t1-t0)*w,-1.33+.38*(b0+1-u),.0055),.004);}
                // Belly scutes on the inside of the arch.
                for(double t=t0+.010;t<t1-.006;t+=.0205){double q=t;Sheet(under,under,2,8,(u,w)=>skin0(q+.0165*w,2.35+1.58*u,.004+.007*w),.003);Sheet(under,under,2,8,(u,w)=>skin0(q+.0165*w,2.35+1.58*(1-u),.004+.007*w),.003);}
            };
            Action<double,double> crest=(t0,t1)=>{for(double t=t0;t<t1;t+=.034){var p=skin0(t,0,-.004);var d=skin0(t-.045,0,.060+.020*Math.Sin(t*3.14));Quill("#FFF6DC",sun,p,d,.020,skin0(t,1.57,0)-skin0(t,-1.57,0));}};
            Bone(sky,P(-.36,.08,-.11),new Vector3D(.25,.2,1),1.5,4,-5,4,9);var arch=Here();trunkSeat=arch;stretch(0,.64);crest(.10,.62);
            // Two forelegs hang from the arch where it turns down.
            foreach(int s in both){
                double t=.37;var p=skin0(t,s*2.0,-.020);var k0=skin0(t,s*1.95,.050);var w0=P(-.108,.560,-.128+.066*s);Bone(arch.g,p,X1,5*s,-10,26,8,14,s);
                Tube(pearl,1,p.X,p.Y,p.Z,.036,.036,k0.X,k0.Y,k0.Z,.027,.027,w0.X,w0.Y,w0.Z,.019,.019);
                for(int j=0;j<4;j++){var d=new Vector3D(-.66+.44*j,-.75,.30*s);d.Normalize();var m=w0+d*.034;var e=m+new Vector3D(d.X*.3,-.9,-.1)*.036;Tube(pearl,1,w0.X,w0.Y,w0.Z,.012,.012,m.X,m.Y,m.Z,.010,.010);Tube(gold,1,m.X,m.Y,m.Z,.010,.010,e.X,e.Y,e.Z,.001,.001);}
            }
            var bend=Curve3(path,.64);Bone(arch.g,bend,new Vector3D(1,.35,0),2.4,-13,17,-12,18,.6);var neck=Here();stretch(.625,1);crest(.62,.93);
            // Head: pearl drake with antlers, whiskers and a mane in seven streams.
            var hp=P(.160,.365,.135);Bone(neck.g,hp,X1,2,-15,8,-12,14,.9);var head=Here();const double K=1.32;
            Posed(head.g,Turn(YAxis,-9,hp));head=Here();
            DrakeHead(hp.X,hp.Y,hp.Z,K,pearl,under,sun,"#4FB6E8",false,0);
            for(int j=0;j<14;j++){double t=-1.75+j*.269;int k=j%7;var o=new Vector3D(Math.Sin(t),Math.Cos(t),0);var f=hp+new Vector3D(o.X*.095,.020+o.Y*.085,-.055);var e=hp+new Vector3D(o.X*(.205+.030*(j%2)),.040+o.Y*(.200+.030*(j%3)),-.215);Quill(hues[k],Dim(hues[k],.75),f,e,.030,o);}
            foreach(int s in both){
                Tube(sun,1,hp.X+.060*s,hp.Y+.085,hp.Z-.020,.020,.020,hp.X+.110*s,hp.Y+.180,hp.Z-.075,.016,.016,hp.X+.165*s,hp.Y+.270,hp.Z-.085,.011,.011,hp.X+.160*s,hp.Y+.350,hp.Z-.050,.001,.001);
                Tube(sun,1,hp.X+.120*s,hp.Y+.198,hp.Z-.078,.012,.012,hp.X+.190*s,hp.Y+.215,hp.Z-.030,.008,.008,hp.X+.215*s,hp.Y+.265,hp.Z+.005,.001,.001);
                Bone(head.g,P(hp.X+.040*s,hp.Y-.020,hp.Z+.245),YAxis,9*s,-10*s,18*s,8*s,-6*s,s);Tube(sun,1,hp.X+.038*s,hp.Y-.014,hp.Z+.245,.008,.008,hp.X+.120*s,hp.Y+.010,hp.Z+.270,.006,.006,hp.X+.180*s,hp.Y-.050,hp.Z+.270,.005,.005,hp.X+.235*s,hp.Y-.070,hp.Z+.190,.001,.001);Sit(head);
            }
            // The sun it guards, framed by the arch.
            var orb=P(-.105,.470,-.128);Bone(sky,orb,Z1,16,40,-90,12,30,.4);Egg("#FFF3C4",orb.X,orb.Y,orb.Z,.062,.062,.062);
            for(int j=0;j<14;j++){double t=j*.4488;var d=new Vector3D(Math.Sin(t),Math.Cos(t),0);Edge(j%2==0?sun:hues[(j/2)%7],j%2==0?Dim(sun,.8):Dim(hues[(j/2)%7],.8),orb+d*.074,orb+d*(j%2==0?.138:.110),new Vector3D(d.Y,-d.X,0)*.015,new Vector3D(0,0,.010),.12);}
            headSeat=head;headAt=P(hp.X,hp.Y,hp.Z+.10);chestAt=P(.05,.50,-.02);snout=.26;Drive(P(0,0,0),-2,4,-6);
        }
    }
}
