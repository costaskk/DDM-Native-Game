using System;
using System.Collections.Generic;
using System.Windows.Media.Media3D;

// Sculpted human face shared by every figure with human features. The face is
// one continuous surface: sockets, nose, lips, cheeks and chin are relief on it.
partial class Studio {
    sealed partial class Carving {
        string flesh="";
        static double Bump(double x,double y,double sx,double sy){return Math.Exp(-(x*x)/(2*sx*sx)-(y*y)/(2*sy*sy));}
        // Relief height at a point of the face, in head units.
        static double Relief(double x,double y,bool soft){
            double u=Math.Abs(x),z=0;
            double run=Math.Max(0,Math.Min(1,(.040-y)/.078));
            z+=(.007+.030*run*run)*Math.Exp(-x*x/(2*Math.Pow(.0085+.0045*run,2)))*(y>-.040?1:Math.Exp(-Math.Pow((y+.040)/.0085,2)))*(y<.04?1:Math.Exp(-Math.Pow((y-.04)/.02,2)));
            z+=.009*Bump(u-.0145,y+.041,.0065,.0075);
            z-=.019*Bump(u-.045,y-.012,.022,.0145);
            z+=(soft?.004:.010)*Bump(u-.046,y-.042,.030,.009);
            z+=(soft?.009:.007)*Bump(u-.064,y+.030,.022,.018);
            z-=(soft?.004:.008)*Bump(u-.070,y+.078,.018,.024);
            z+=.011*Bump(x,y+.079,.021,.0065)+.013*Bump(x,y+.097,.018,.0075)-.007*Bump(x,y+.0875,.026,.0030);
            z-=.004*Bump(x,y+.112,.022,.006);z+=(soft?.012:.017)*Bump(x,y+.136,.024,.016);
            return z;
        }
        void Visage(double x,double y,double z,double k,string face,string lip,string iris,string brow,bool soft,double broad){
            Func<double,double> width=v=>(v>0?.118:.118*(1-(soft?.40:.30)*Math.Pow(Math.Min(1,-v/.172),1.7)))*broad;
            const double H=.176,D=.130;
            Func<double,double,double,Point3D> at=(px,py,lift)=>{
                double cl=Math.Sqrt(Math.Max(0,1-py*py/(H*H))),w=width(py)*Math.Max(.05,cl),q=Math.Max(-1,Math.Min(1,px/w)),cp=Math.Sqrt(1-q*q);
                return P(x+k*px,y+k*py,z+k*(.006+D*cl*cp+Relief(px,py,soft)*Math.Min(1,cp*1.6)+lift));
            };
            Sheet(face,face,52,46,(u,v)=>{
                double lat=(u-.5)*3.02,ph=(v-.5)*3.1,py=H*Math.Sin(lat);return at(width(py)*Math.Cos(lat)*Math.Sin(ph),py,0);
            },.004*k);
            Egg(face,x,y+.030*k,z-.020*k,.121*k*broad,.146*k,.136*k);
            // Painted lips follow the relief.
            Sheet(lip,lip,8,16,(u,v)=>{double q=(v-.5)*2,e=Math.Sqrt(Math.Max(0,1-q*q)),top=-.0875+(.0135-.0030*Math.Exp(-q*q*40))*e,low=-.0875-.0165*e;return at(.030*q,low+(top-low)*u,.0016);},.001*k);
            foreach(int side in both){
                int s=side;Func<double,double,double,Point3D> e=(px,py,lift)=>at(s*px,py,lift);
                var c0=e(.045,.012,0);double cz=c0.Z-.0065*k;
                Egg("#F4EEE6",c0.X,c0.Y,cz,.0215*k,.0145*k,.0135*k);
                Egg(iris,c0.X-s*.001*k,c0.Y,cz+.0068*k,.0108*k,.0112*k,.0075*k);Egg(ink,c0.X-s*.001*k,c0.Y,cz+.0112*k,.0050*k,.0058*k,.0034*k);
                Egg("#FFFFFF",c0.X+.0030*k,c0.Y+.0035*k,cz+.0132*k,.0017*k,.0017*k,.0012*k);
                // Lids, lash line and brow.
                Sheet(face,face,5,12,(u,v)=>{double q=(v-.5)*2,b=1-q*q;var p=e(.045+.0235*q,.0135+.0125*b+.0085*u,.0);double r=.0085*b*(1-u*.75);return P(p.X,p.Y,p.Z+k*r);},.0015*k);
                Sheet(face,face,4,12,(u,v)=>{double q=(v-.5)*2,b=1-q*q;var p=e(.045+.0225*q,.0095-.0095*b-.006*u,0);return P(p.X,p.Y,p.Z+k*.0055*b*(1-u));},.0015*k);
                var l=new double[25];for(int i=0;i<5;i++){double q=(i-2)*.5,b=1-q*q;var p=e(.045+.0245*q,.0130+.0125*b+.001*i,.0075*b+.002);l[5*i]=p.X;l[5*i+1]=p.Y;l[5*i+2]=p.Z;l[5*i+3]=l[5*i+4]=(soft?.0022:.0015)*k;}Tube(ink,1,l);
                var w=new double[25];for(int i=0;i<5;i++){double q=i/4.0;var p=e(.017+.060*q,.040+.013*Math.Sin(q*2.4)-.004*q,.002);w[5*i]=p.X;w[5*i+1]=p.Y;w[5*i+2]=p.Z;w[5*i+3]=(soft?.0030:.0046)*(1-.65*q)*k;w[5*i+4]=.0026*k;}Tube(brow,1,w);
                var n=e(.0095,-.0455,.0005);Egg(ink,n.X,n.Y,n.Z,.0034*k,.0021*k,.0022*k);
            }
        }
        // #2: a floating singer with a harp of light and three orbiting rune stones.
        void Songweaver(){
            Scheme('c',"#355E4B","#D98B4A","#E9DDBE");flesh="#B8775A";const string locks="#6B2F3A",shine="#8A4450";
            Bone(root,P(0,.40,0),YAxis,3,-10,12,-8,10);var core=Here();trunkSeat=core;
            // Folded legs beneath two layers of pleated cloth.
            // One set of folds shapes both layers, so the overskirt always lies on top.
            Func<double,double,double,Point3D> drape=(e,t,lift)=>{
                double fold=(.62*Math.Sin(t*13)+.38*Math.Sin(t*7+1.3))*.022*Math.Pow(e,1.3),knee=.030*Math.Exp(-Math.Pow((Math.Abs(Math.IEEERemainder(t,6.2832))-.85)/.42,2))*Math.Sin(3.14*Math.Min(1,e*1.1));
                double R=.066+.205*Math.Pow(e,.58)+fold+knee+lift;return P(R*Math.Sin(t),.435-.275*Math.Pow(e,1.75)+lift*.8,R*.94*Math.Cos(t)+.025*e);
            };
            Sheet(a,"#8E5128",22,96,(u,v)=>drape(u,(v-.5)*6.2832,0),.004);
            Sheet(c,"#24412F",18,84,(u,v)=>{double t=.42+v*5.44,e=u*(.74+.05*Math.Sin(t*6.5));return drape(e,t,.017);},.004);
            {var hem=new List<double>();for(int i=0;i<=60;i++){double t=.42+i/60.0*5.44;var q=drape(.74+.05*Math.Sin(t*6.5),t,.019);hem.AddRange(new[]{q.X,q.Y,q.Z,.0045,.0045});}Tube(gold,1,hem.ToArray());}
            Tube(c,1,0,.385,0,.094,.078,0,.44,0,.074,.058,0,.485,.002,.064,.050,0,.545,.010,.080,.062,0,.585,.010,.084,.060,0,.625,.002,.074,.046);
            for(int j=0;j<5;j++)Path(j%2==0?a:h,.0045,.0045,-.074,.452+.006*j,.0,-.04,.446+.006*j,.052,0,.444+.006*j,.062,.04,.446+.006*j,.052,.074,.452+.006*j,0);
            // Collarbones, throat and shoulders.
            Tube(flesh,1,0,.610,.002,.078,.044,0,.640,-.002,.052,.036,0,.662,-.002,.026,.025,0,.725,.006,.022,.023);
            foreach(int s in both)Path(flesh,.0055,.004,.010*s,.634,.036,.045*s,.640,.030,.078*s,.636,.008);
            foreach(int s in both){
                Bone(core.g,P(.084*s,.615,0),X1,2*s,-40,34,-14,24,s);
                Tube(flesh,1,.074*s,.622,0,.026,.026,.100*s,.600,.002,.0275,.028,.125*s,.545,.004,.0215,.023,.142*s,.490,.010,.0165,.018);
                Tube(flesh,1,.142*s,.493,.010,.0165,.018,.128*s,.480,.065,.0190,.0185,.100*s,.482,.130,.0135,.0125,.078*s,.488,.176,.0100,.0110);
                Tube(gold,1,.112*s,.572,.003,.0265,.0270,.115*s,.562,.0035,.0265,.0270);
                Tube(gold,1,.086*s,.486,.158,.0125,.0130,.081*s,.487,.168,.0125,.0130);
                Hand(s,.074*s,.496,.198,flesh,.50,true);
            }
            Sit(core);
            Path(gold,.011,.008,-.13,.37,.235,-.165,.50,.25,-.09,.615,.26,.03,.59,.26,.13,.655,.25);
            Path(gold,.011,.008,-.13,.37,.235,0,.345,.26,.095,.45,.26,.13,.655,.25);
            for(int j=0;j<9;j++)Rod(glow,P(-.112+.026*j,.372+.011*j,.25),P(-.105+.027*j,.595-.006*j+.0018*j*j,.257),.0020,.0020,5);
            Bone(core.g,P(0,.70,0),new Vector3D(.5,1,0),2.5,-9,12,-14,24,.5);headSeat=Here();
            double y=.800,z=.010,k=.54;headAt=P(0,y,z);
            Visage(0,y,z,k,flesh,"#9A4A48","#5FA67F",locks,true,1);
            foreach(int s in both)Tube(flesh,1,.060*s,y-.008,z-.004,.007,.016,.082*s,y+.010,z-.018,.006,.016,.112*s,y+.036,z-.034,.004,.009,.142*s,y+.062,z-.046,.0008,.0008);
            // Centre-parted hair: a close cap, then individual locks.
            Sheet(locks,locks,14,40,(u,v)=>{double t=(v-.5)*4.6+3.14159,e=1.57-u*1.75;return P(.0715*Math.Cos(e)*Math.Sin(t),y+.012+.091*Math.Sin(e),z-.012+.083*Math.Cos(e)*Math.Cos(t));},.004);
            for(int j=0;j<58;j++){
                int s=j%2==0?1:-1;double q=(j/2)/28.0,t=.52+2.55*q,wob=Math.Sin(j*2.399),sx=s*Math.Sin(t),cz=Math.Cos(t),end=.56-.16*q+.035*wob;
                Path(j%5==0?shine:locks,.0088,.0014,.004*s,y+.101,z+.022-.060*q,.052*sx,y+.079,z-.010+.066*cz,.079*sx,y+.010,z-.012+.080*cz,(.088+.010*wob)*sx,y-.090,z-.022+.074*cz,(.082+.018*wob)*sx,(y+end)*.5-.04,z-.045+.060*cz,(.094-.012*wob)*sx,end-.05,z-.055+.055*cz);
            }
            Path(gold,.0030,.0030,-.070,y+.040,z+.024,-.040,y+.052,z+.066,0,y+.045,z+.082,.040,y+.052,z+.066,.070,y+.040,z+.024);Egg(glow,0,y+.041,z+.084,.0060,.0085,.0050);
            for(int j=0;j<3;j++){
                Joint(P(0,.5,0),YAxis,22,130,40);double t=j*2.094+.5;double x=.38*Math.Sin(t),w=.38*Math.Cos(t),v=.42+.13*j;
                Tube("#6F7F78",.5,x,v-.046,w,.018,.024,x,v,w,.036,.029,x,v+.050,w,.017,.019);Egg(glow,x*1.07,v,w*1.07,.013,.020,.013);
            }
        }
    }
}
