using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Media.Media3D;

// Original anatomy kit for the native sculpts. The designs table chooses a body
// plan, three colours and equipment. Card level and stats set bulk, weapon size
// and plating. Nothing here is traced from a print.
partial class Studio {
    static readonly Dictionary<int,int[]> vitals=File.ReadAllLines("ArenaCards.tsv").Select(l=>l.Split('\t'))
        .ToDictionary(r=>int.Parse(r[0]),r=>new[]{int.Parse(r[3]),int.Parse(r[5]),int.Parse(r[6]),int.Parse(r[7]),r[8]=="Flying"?1:r[8].StartsWith("Tunnel")?2:0});
    sealed partial class Carving {
        double bulk=1,might=1;int guardPlates;
        sealed class Seat{public Model3DGroup g;public int id;}
        Seat Here(){return new Seat{g=part,id=serial};}
        void Sit(Seat s){part=s.g;serial=s.id;}
        int figure;
        void ReadVitals(int id){
            figure=id;
            int[] v;if(!vitals.TryGetValue(id,out v))return;
            bulk=Math.Max(.94,Math.Min(1.14,1+(v[1]-20)*.0045))*(1+(id*37%9-4)*.005);
            might=Math.Max(.90,Math.Min(1.26,1+(v[2]-20)*.0085));
            guardPlates=v[3]>=30?2:v[3]>=20?1:0;
        }
        // Tapered double-edged blade with a raised centre line.
        void Edge(string light,string dark,Point3D a,Point3D b,Vector3D width,Vector3D thick,double shoulder=.8){
            var m=a+(b-a)*shoulder;var k=width*.82;
            Point3D[] p={a+width,a+thick,a-width,a-thick},q={m+k,m+thick*.8,m-k,m-thick*.8};
            for(int i=0;i<4;i++){
                int j=(i+1)%4;string c=i%2==0?light:dark;
                Facet(c,p[i],p[j],q[j]);Facet(c,p[i],q[j],q[i]);Facet(c,q[i],q[j],b);
            }
        }
        void Tool(int s,double x,double y,double z){
            double k=might;Func<double,double,double,Point3D> at=(u,v,w)=>P(x+s*u*k,y+v*k,z+w*k);
            if(s==-1&&Has("shield")){
                Tube(a,1,x,y,z-.004,.155,.175,x,y,z+.014,.16,.18,x,y,z+.026,.145,.165);
                Tube(c,1,x,y,z+.018,.135,.155,x,y,z+.036,.11,.128,x,y,z+.048,.05,.06);
                for(int j=0;j<8;j++){double t=j*Math.PI/4;Egg(gold,x+.148*Math.Cos(t),y+.168*Math.Sin(t),z+.026,.012,.012,.01);}
                Badge(x,y,z+.05,.042);return;
            }
            if(s<0&&!Has("twin")&&!Has("dual"))return;
            if(Has("gun")||Has("dragon")){
                Tube(ink,.7,x,y+.02,z-.12,.034,.045,x,y+.03,z+.05,.036,.05,x,y+.032,z+.13,.026,.032);
                Tube(steel,1,x,y+.036,z+.10,.022,.022,x,y+.036,z+.36*k,.019,.019);
                Tube(a,1,x,y+.036,z+.33*k,.027,.027,x,y+.036,z+.37*k,.027,.027);
                Egg(glow,x,y+.036,z+.385*k,.013,.013,.007);
                Rod(a,P(x,y-.01,z-.03),P(x,y-.085,z-.055),.02,.016);return;
            }
            if(Has("orb")||Has("star")||Has("thunder")){
                Egg(h,x,y+.115,z+.02,.062*k,.062*k,.062*k);
                Egg(glow,x,y+.115,z+.02,.03*k,.03*k,.066*k);
                for(int j=0;j<6;j++){
                    double t=j*1.047;var tip=P(x+.112*k*Math.Cos(t),y+.115+.112*k*Math.Sin(t),z+.02);
                    Edge(gold,brass,P(x+.066*k*Math.Cos(t),y+.115+.066*k*Math.Sin(t),z+.02),tip,new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.017,new Vector3D(0,0,.011),.1);
                }
                return;
            }
            if(Has("bow")){
                foreach(int v in both){
                    Tube(brass,1,x,y,z+.03,.017,.02,x,y+.12*v,z+.06,.015,.018,x,y+.25*v,z+.01,.011,.013,x,y+.305*v,z+.035,.006,.007);
                    Rod(bone,P(x,y+.30*v,z+.03),P(x,y,z-.10),.0035,.0035,5);
                }
                Rod(steel,P(x,y,z-.10),P(x,y,z+.20),.006,.006,6);Edge(steel,alloy,P(x,y,z+.19),P(x,y,z+.26),new Vector3D(.018,0,0),new Vector3D(0,.009,0),.15);
                return;
            }
            if(Has("whip")){
                var v=new List<double>();
                for(int i=0;i<15;i++){double t=i/14.0;v.AddRange(new[]{x+s*(.02+.17*Math.Sin(t*5.4)*t),y+.06-.46*t+.20*Math.Sin(t*4.2),z+.05+.23*t,.014*(1.1-t),.014*(1.1-t)});}
                Tube(h,1,v.ToArray());Rod(ink,at(0,-.05,0),at(0,.06,0),.017,.02);return;
            }
            if(Has("claw")){
                for(int i=-1;i<=1;i++)Edge(steel,alloy,P(x+i*.024,y+.01,z+.02),P(x+i*.034,y+.03,z+.21*k),new Vector3D(0,.017,0),new Vector3D(.007,0,0),.35);
                Tube(a,.7,x,y+.012,z-.02,.047,.034,x,y+.014,z+.035,.045,.032);return;
            }
            if(!new[]{"blade","lance","spear","axe","scythe","staff","club","hammer","fork","jutte"}.Any(Has))return;
            var X=new Vector3D(.036*k,0,0);var Z=new Vector3D(0,0,.036*k);
            if(Has("jutte")){
                Rod(ink,at(0,-.08,0),at(0,.05,0),.017,.017);Rod(steel,at(0,.05,0),at(0,.42,.02),.015,.008,6);
                Tube(gold,1,x,y+.06*k,z,.012,.012,x,y+.07*k,z+.05*k,.011,.011,x,y+.15*k,z+.052*k,.008,.008);return;
            }
            if(Has("blade")){
                bool hot=Has("fire");
                Rod(ink,at(0,-.075,0),at(0,.055,0),.0155,.0155);Egg(gold,x,y-.085*k,z,.021,.021,.021);
                Tube(gold,.8,x-.004,y+.058*k,z-.075*k,.012,.012,x,y+.068*k,z,.018,.018,x+.004,y+.058*k,z+.075*k,.012,.012);
                Egg(h,x,y+.066*k,z,.021,.019,.021);
                Edge(hot?"#FFD98A":"#E4ECFA",hot?a:steel,at(0,.07,0),at(.012,.60,.035),Z*1.02,X*.24,.82);
                if(hot)for(int j=0;j<5;j++)Edge("#FF9A3D","#E8481F",at(0,.14+.085*j,.02),at(.02,.23+.09*j,j%2==0?.095:-.06),Z*.5,X*.3,.3);
                return;
            }
            double low=Has("club")||Has("hammer")?-.14:-.36,high=Has("club")?.10:.42;
            Tube(Has("staff")||Has("scythe")?h:"#6B4530",1,x,y+low*k,z,.013,.013,x,y,z,.0145,.0145,x+s*.004,y+high*k,z+.01,.0125,.0125);
            foreach(int v in both)Rod(gold,at(0,.055*v,0),at(0,.055*v+.014,0),.019,.019);
            Egg(gold,x,y+low*k,z,.02,.024,.02);
            if(Has("staff")){
                for(int j=0;j<3;j++){
                    double t=j*2.094;double u=Math.Cos(t),w=Math.Sin(t);
                    Tube(gold,1,x,y+.41*k,z+.01,.011,.011,x+.062*u,y+.45*k,z+.01+.062*w,.012,.012,x+.058*u,y+.53*k,z+.01+.058*w,.009,.009,x+.02*u,y+.595*k,z+.01+.02*w,.003,.003);
                }
                Egg(h,x,y+.495*k,z+.01,.042,.046,.042);Egg(glow,x,y+.495*k,z+.01,.022,.024,.046);
            }else if(Has("club")){
                Tube("#7A4E35",.9,x,y+.06*k,z,.022,.022,x,y+.24*k,z+.01,.052,.052,x,y+.40*k,z+.02,.068,.068,x,y+.47*k,z+.02,.046,.046);
                for(int j=0;j<11;j++){double t=j*2.4,v=(.24+.02*j)*k;Rod(steel,P(x+.05*Math.Cos(t),y+v,z+.015+.05*Math.Sin(t)),P(x+.096*Math.Cos(t),y+v+.008,z+.015+.096*Math.Sin(t)),.013,0,6);}
            }else if(Has("hammer")){
                Tube("#6B4530",1,x,y,z,.0145,.0145,x,y+.42*k,z,.014,.014);
                Tube(steel,.55,x,y+.40*k,z-.11*k,.062,.062,x,y+.40*k,z-.07*k,.056,.056,x,y+.40*k,z+.07*k,.056,.056,x,y+.40*k,z+.11*k,.062,.062);
                Tube(gold,.55,x,y+.40*k,z-.018,.064,.064,x,y+.40*k,z+.018,.064,.064);
            }else if(Has("axe")){
                foreach(int v in both)Sheet("#DCE5F5",alloy,6,6,(u,w)=>{
                    double r=(.028+.135*Math.Pow(u,.8))*k,t=(w-.5)*(1.0+1.15*u);
                    return P(x+(.006-.004*u)*(v),y+.345*k+r*Math.Sin(t),z+.01+v*r*Math.Cos(t));
                },.010);
                Tube(gold,.8,x,y+.29*k,z+.008,.024,.026,x,y+.40*k,z+.01,.024,.026);
                Edge(steel,alloy,at(0,.42,.01),at(0,.53,.01),Z*.5,X*.4,.2);
            }else if(Has("scythe")){
                Sheet("#DCE5F5",alloy,5,12,(u,w)=>{
                    double t=u*1.75,r=.36*k;double g=.075*k*Math.Sin(Math.PI*Math.Min(1,.24+.76*u))*(1-u*.35);
                    return P(x,y+.42*k-r*(1-Math.Cos(t))*.62-(w-.5)*g,z+.01+r*Math.Sin(t));
                },.009);
                Egg(gold,x,y+.42*k,z,.027,.034,.03);
            }else if(Has("fork")){
                for(int j=-1;j<=1;j++)Edge(gold,brass,at(0,.40,j*.05),at(0,(j==0?.62:.56),j*.066),Z*.4,X*.3,.55);
                Tube(gold,1,x,y+.40*k,z-.06*k,.012,.012,x,y+.385*k,z,.015,.015,x,y+.40*k,z+.06*k,.012,.012);
            }else if(Has("lance")){
                Tube(steel,1,x,y+.02*k,z,.056,.056,x,y+.10*k,z,.050,.050,x,y+.42*k,z+.005,.026,.026,x,y+.78*k,z+.01,.003,.003);
                Tube(a,1,x,y,z,.074,.074,x,y+.03*k,z,.062,.062);
                for(int j=0;j<4;j++)Rod(gold,at(0,.14+j*.10,.002),at(0,.152+j*.10,.002),.050-j*.0085,.049-j*.0085,14);
            }else{
                Edge("#E4ECFA",steel,at(0,.40,.01),at(0,.63,.015),Z*.95,X*.3,.3);
                Tube(gold,1,x,y+.385*k,z+.01,.019,.019,x,y+.42*k,z+.01,.022,.022);
                for(int j=0;j<4;j++)Quill(a,h,at(0,.385,.01),at(.02*Math.Cos(j*1.57),.27-.012*j,.01+.045*Math.Sin(j*1.57)),.016,new Vector3D(Math.Cos(j),0,Math.Sin(j)));
            }
        }
        void Mane(double x,double y,double z,double k){
            for(int row=0;row<3;row++)for(int j=0;j<15;j++){
                double v=(j+row*.5)*Math.PI*2/15,r=k*(.30-.045*row),i=k*.10;
                var up=new Vector3D(Math.Cos(v)*.4,Math.Sin(v)*.4,1);
                Quill((j+row)%3==0?a:h,h,P(x+i*Math.Cos(v),y+i*Math.Sin(v),z+.03*k*row),P(x+r*Math.Cos(v),y+r*Math.Sin(v)-(Math.Sin(v)<0?.05*k:0),z-.10*k+.055*k*row),k*.052,up);
            }
        }
        // Hinged reptilian head: brow, cheeks, separate jaw, teeth and swept horns.
        void DrakeHead(double x,double y,double z,double k,string hide,string belly,string horn,string eye,bool young,int horns=2,bool beak=false){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            double snout=young?.74:1;
            var skull=Here();
            Tube(hide,.92,x,y-.012*k,z-.075*k,.040*k,.046*k,x,y+.010*k,z-.022*k,.074*k,.066*k,x,y+.014*k,z+.045*k,.070*k,.058*k,
                x,y-.002*k,z+.11*k*snout,.047*k,.036*k,x,y-.010*k,z+.18*k*snout,.039*k,.030*k,x,y-.014*k,z+.225*k*snout,.028*k,.020*k);
            if(beak)Tube(gold,.9,x,y+.006*k,z+.15*k,.040*k,.034*k,x,y-.004*k,z+.23*k,.028*k,.028*k,x,y-.05*k,z+.29*k,.007*k,.010*k);
            foreach(int s in both){
                Tube(hide,1,x+s*.030*k,y+.050*k,z+.108*k*snout,.012*k,.012*k,x+s*.057*k,y+.062*k,z+.045*k,.020*k,.017*k,x+s*.074*k,y+.050*k,z-.015*k,.018*k,.020*k);
                Egg(ink,x+s*.057*k,y+.030*k,z+.055*k,.024*k,(young?.026:.018)*k,.026*k);
                Egg(eye,x+s*.062*k,y+.030*k,z+.061*k,.020*k,(young?.022:.0125)*k,.021*k);
                Egg(ink,x+s*.075*k,y+.030*k,z+.070*k,.006*k,(young?.013:.011)*k,.007*k);
                Egg(bone,x+s*.076*k,y+.037*k,z+.066*k,.004*k,.004*k,.004*k);
                Egg(ink,x+s*.017*k,y+.010*k,z+.213*k*snout,.007*k,.006*k,.008*k);
                if(horns>0)Tube(horn,1,x+s*.040*k,y+.058*k,z-.020*k,.022*k,.022*k,x+s*.073*k,y+.105*k,z-.085*k,.018*k,.018*k,x+s*.088*k,y+.125*k,z-.17*k,.011*k,.011*k,x+s*.080*k,y+.165*k,z-.245*k,.0015*k,.0015*k);
                if(horns>1)Tube(horn,1,x+s*.066*k,y+.012*k,z-.045*k,.014*k,.014*k,x+s*.105*k,y+.015*k,z-.10*k,.010*k,.010*k,x+s*.118*k,y+.032*k,z-.165*k,.001*k,.001*k);
                if(horns>2)Tube(horn,1,x+s*.024*k,y+.032*k,z+.165*k,.011*k,.011*k,x+s*.028*k,y+.082*k,z+.16*k,.0015*k,.0015*k);
                for(int j=0;j<3;j++)Edge(hide,belly,at(s*.064,.018-.026*j,-.028),at(s*(.128-.014*j),.035-.040*j,-.098),new Vector3D(0,.015*k,0),new Vector3D(0,0,.006*k),.3);
                if(!beak)for(int j=0;j<5;j++)Rod(teeth,at(s*(.040-.0035*j),-.030,(.085+.028*j)*snout),at(s*(.040-.004*j),-.030-(j==3?.036:.020),(.088+.028*j)*snout),.0075*k,0,6);
            }
            Jaw(skull.g,at(0,-.035,-.008),34);
            Tube(hide,.92,x,y-.044*k,z-.030*k,.052*k,.024*k,x,y-.056*k,z+.045*k,.050*k,.022*k,x,y-.054*k,z+.125*k*snout,.034*k,.016*k,x,y-.049*k,z+.200*k*snout,.022*k,.012*k);
            Tube("#8A2D45",1,x,y-.040*k,z,.030*k,.008*k,x,y-.037*k,z+.09*k*snout,.022*k,.007*k,x,y-.031*k,z+.165*k*snout,.010*k,.004*k);
            if(!beak)foreach(int s in both)for(int j=0;j<4;j++)Rod(teeth,at(s*(.036-.004*j),-.044,(.092+.028*j)*snout),at(s*(.035-.004*j),-.022,(.095+.028*j)*snout),.006*k,0,6);
            Sit(skull);
        }
        void Claws(double x,double y,double z,double k,string claw,int s,int n=3){
            for(int j=0;j<n;j++){
                double u=(j-(n-1)*.5),splay=u*.034*k;
                Tube(c,1,x+splay*.7,y+.012*k,z+.01*k,.021*k,.019*k,x+splay*1.5,y+.018*k,z+.062*k-.008*k*u*u,.017*k,.017*k,x+splay*1.9,y+.004*k,z+.098*k-.01*k*u*u,.014*k,.013*k);
                Tube(claw,1,x+splay*1.9,y+.008*k,z+.104*k-.01*k*u*u,.0105*k,.0115*k,x+splay*2.1,y-.002*k,z+.142*k-.012*k*u*u,.005*k,.006*k,x+splay*2.15,y-.014*k,z+.16*k-.012*k*u*u,.001*k,.001*k);
            }
        }
        // Generic dragon. Heads share a chest and receive their own neck and jaw.
        void Dragon(int id,string hide,string belly,string lining,int heads){
            if(spec==null){var q=Livery(id,hide);hide=q[0];belly=q[1];lining=q[2];}
            if(elders.Contains(id)){string old1=c,old2=a,old3=h;c=hide;a=belly;h=lining;Elder(id);c=old1;a=old2;h=old3;return;}
            if(wyrmkin.ContainsKey(id)){string was=c,wasA=a,wasH=h;c=hide;a=belly;h=lining;Wyrmkin(id);c=was;a=wasA;h=wasH;return;}
            bool young=id==4||id==274,wingless=id==96;
            string old=c;c=hide;string horn=young?bone:heads>2?gold:a!=null&&a!=hide?a:bone;if(horn==belly&&belly==c)horn=bone;
            double g=id==274?1.20:young?1.06:bulk;
            var tail=Bone(root,P(0,.27,-.14),YAxis,7,-12,20,-9,26,1.2);
            var v=new List<double>();
            for(int i=0;i<=11;i++){double t=i/11.0;v.AddRange(new[]{-.40*Math.Sin(t*2.5)*t-.02*t,.27-.215*Math.Sin(Math.Min(1,t*1.5)*1.57)+.14*t*t*t,-.10-.42*Math.Sin(t*2.35),.105*g*Math.Pow(1-t,.85)+.006,.100*g*Math.Pow(1-t,.85)+.006});}
            Tube(hide,1,v.ToArray());
            for(int i=1;i<11;i++){int o=5*i;double t=i/11.0;Edge(horn,lining,P(v[o],v[o+1]+v[o+4]*.7,v[o+2]),P(v[o],v[o+1]+v[o+4]+.075*(1.15-t),v[o+2]-.045),new Vector3D(0,0,.024*(1.2-t)),new Vector3D(.008,0,0),.2);}
            {int o=5*11;Edge(horn,lining,P(v[o],v[o+1],v[o+2]),P(v[o]+.07,v[o+1]+.12,v[o+2]+.05),new Vector3D(.035,0,.035),new Vector3D(0,.012,0),.35);}
            foreach(int s in both){
                var hip=Bone(root,P(.095*s,.29,-.09),new Vector3D(1,0,0),.6*s,4*s,-11*s,5,34);
                Tube(hide,1,.075*s,.315,-.10,.062*g,.082*g,.125*s,.26,-.035,.074*g,.090*g,.150*s,.185,.045,.050*g,.054*g);
                Tube(hide,1,.150*s,.190,.050,.046*g,.048*g,.158*s,.125,-.015,.034*g,.040*g,.158*s,.075,-.050,.026*g,.030*g,.158*s,.030,.000,.034*g,.024*g);
                Claws(.158*s,.024,.005,1.05*g,bone,s);
                Edge(horn,bone,P(.158*s,.085,-.06),P(.158*s,.105,-.115),new Vector3D(.013,0,0),new Vector3D(0,.013,0),.2);
            }
            var trunk=Bone(root,P(0,.33,-.08),new Vector3D(1,.35,0),1.5,-9,15,-13,16);var core=Here();
            Tube(hide,1,0,.225,-.165,.080*g,.082*g,0,.285,-.115,.125*g,.122*g,0,.375,-.050,.130*g,.126*g,0,.475,.000,.132*g,.118*g,0,.555,.018,.104*g,.090*g,0,.610,.022,.064*g,.062*g);
            for(int j=0;j<9;j++){double t=j/8.0,y=.235+.35*t,z=-.045+.128*Math.Sin(t*2.0)-.012*t;Egg(belly,0,y,z+.020*g,(.088+.022*Math.Sin(t*3.14)-.036*t*t)*g,.030,.058*g);}
            foreach(int s in both){
                Bone(core.g,P(.100*s,.50,.035),new Vector3D(1,.3*s,0),2.2*s,25,-52,18,26,s);
                Tube(hide,1,.092*s,.515,.025,.044*g,.048*g,.158*s,.445,.055,.038*g,.042*g,.176*s,.385,.105,.027*g,.028*g);
                Tube(hide,1,.176*s,.387,.105,.027*g,.029*g,.170*s,.405,.165,.029*g,.030*g,.160*s,.415,.210,.020*g,.019*g);
                for(int j=-1;j<=1;j++){Tube(hide,1,.160*s+j*.015,.415,.212,.011,.011,.162*s+j*.026,.412,.250,.010,.010);Tube(bone,1,.162*s+j*.027,.412,.252,.009,.009,.162*s+j*.030,.386,.290,.001,.001);}
                if(!wingless)WebWing(core.g,s,P(.070*s,.545,-.055),hide,lining,horn,id==274?.58:young?.72:id==203?1.1:1,Has2("torn"));
            }
            headAt=P(0,.86,.14);chestAt=P(0,.50,.115);
            for(int j=0;j<heads;j++){
                double t=j-(heads-1)*.5,x=t*(heads==2?.21:.155),y=(young?.80:.865)-.045*t*t,z=.165-.03*Math.Abs(t);
                double k=(heads>=3?.80:heads==2?1.0:id==274?1.78:young?1.52:1.18)*(heads>1?1:g);
                string face=heads==5?new[]{"#3E7C84","#B98A4A","#5A4C74","#A7A38B","#8A4A5C"}[j]:hide;
                Bone(core.g,P(x*.25,.59,.02),new Vector3D(1,t*.35,0),2.6,-24,31,-21,40,j*.9);
                double r=(heads>=3?.72:heads==2?.86:1)*g;
                Tube(face,1,x*.2,.555,.012,.082*r,.074*r,x*.45,.655,.018,.066*r,.064*r,x*.78,.735,-.002,.054*r,.055*r,x*.97,y-.060,.035,.048*r,.050*r,x,y-.012,z-.075,.045*r,.046*r);
                for(int q=0;q<7;q++){double f=q/6.0;double yy=.60+(y-.67)*f,zz=.066-.060*Math.Sin(f*2.4)+.062*f*f;Egg(belly,x*(.3+.68*f),yy,zz,(.050-.014*f)*r,.021,.035*r);}
                for(int q=0;q<5;q++){double f=q/4.0;Edge(horn,lining,P(x*(.3+.65*f),.60+(y-.63)*f,-.045-.012*Math.Sin(f*3)),P(x*(.3+.65*f),.645+(y-.63)*f,-.115+.018*f),new Vector3D(0,.020,0),new Vector3D(.006,0,0),.2);}
                if(heads==1)headAt=P(x,y,z);
                DrakeHead(x,y,z,k,face,belly,horn,young?"#36A8E0":gold,young,young?1:heads>1?2:id==61?3:guardPlates>1||Has2("horn")?3:2,Has2("beak"));
                if(id==61){foreach(int s in both)Tube(bone,1,x+s*.035,y-.04,z+.20,.013,.013,x+s*.07,y-.055,z+.245,.010,.010,x+s*.065,y+.01,z+.285,.001,.001);}
                if(id==274){
                    // Comic proportions: huge head, crest sail and stubby wings.
                    for(int q=0;q<5;q++)Edge(lining,hide,P(0,y+.12-.03*q,z-.02-.055*q),P(0,y+.30-.045*q,z-.10-.075*q),new Vector3D(0,.010,.036),new Vector3D(.010,0,0),.3);
                    foreach(int s in both)Edge(lining,belly,P(s*.13,y-.01,z-.02),P(s*.30,y+.07,z-.12),new Vector3D(0,.050,0),new Vector3D(0,0,.010),.3);
                }
                headSeat=Here();
            }
            Sit(core);trunkSeat=core;c=old??hide;
        }
        bool Has2(string f){return spec!=null&&Has(f);}
        public Point3D headAt,chestAt;Seat headSeat,trunkSeat;
        // Bat wing: hinged arm, bent wrist and billowing membrane between fingers.
        void WebWing(Model3DGroup parent,int s,Point3D at,string arm,string web,string claw,double reach,bool torn){
            Bone(parent,at,new Vector3D(.15,.55,1),s*5,s*-17,s*30,s*14,s*-52,.4);var inner=Here();
            var elbow=P(at.X+.135*s*reach,at.Y+.155*reach,at.Z-.085);var wrist=P(at.X+.235*s*reach,at.Y+.415*reach,at.Z-.10);
            Tube(arm,1,at.X,at.Y,at.Z,.036,.036,at.X+.075*s*reach,at.Y+.075*reach,at.Z-.055,.030,.030,elbow.X,elbow.Y,elbow.Z,.024,.024,wrist.X,wrist.Y,wrist.Z,.017,.017);
            Tube(claw,1,wrist.X,wrist.Y,wrist.Z,.013,.013,wrist.X+.012*s,wrist.Y+.055,wrist.Z+.018,.008,.008,wrist.X-.02*s,wrist.Y+.092,wrist.Z+.032,.001,.001);
            var root1=P(at.X-.012*s,at.Y-.14*reach,at.Z-.03);
            Func<int,double,Point3D> finger=(i,u)=>{
                double[] fx={.52,.545,.455,.305},fy={.30,.035,-.115,-.165},bend={.085,.085,.05,.02};
                if(i==4)return at+(root1-at)*u;
                return P(wrist.X+(at.X+fx[i]*s*reach-wrist.X)*u,wrist.Y+(at.Y+fy[i]*reach-wrist.Y)*u+bend[i]*Math.Sin(u*Math.PI)*reach,wrist.Z-.075*u-.035*Math.Sin(u*2.6));
            };
            // Hand panel flexes a beat behind the arm.
            Bone(inner.g,wrist,new Vector3D(.1,.65,1),s*4,s*-12,s*20,s*10,s*-34,1.15);
            for(int i=0;i<4;i++){
                int n=i;if(i==3)Sit(inner);
                Sheet(web,web,7,6,(u,w)=>{
                    double scallop=1-(torn?.30:.17)*Math.Sin(w*Math.PI)*u*u;if(torn&&u>.8)scallop-=.10*Math.Abs(Math.Sin(w*14));
                    var p=finger(n,u*scallop);
                    var q=n==3?elbowEdge(elbow,wrist,at,root1,u*scallop):finger(n+1,u*scallop);
                    var r=p+(q-p)*w;r.Z+=.045*Math.Sin(w*Math.PI)*Math.Sin(Math.Min(1,u*1.2)*2.4);return r;
                },.004);
                var f=new List<double>();
                for(int k=0;k<=5;k++){var p=finger(i,k/5.0);f.AddRange(new[]{p.X,p.Y,p.Z+.003,.0125*(1.12-k/5.0),.0125*(1.12-k/5.0)});}
                Tube(arm,1,f.ToArray());
            }
        }
        static Point3D elbowEdge(Point3D elbow,Point3D wrist,Point3D shoulder,Point3D low,double u){
            var top=wrist+(elbow-wrist)*Math.Min(1,u*2);if(u>.5)top=elbow+(shoulder-elbow)*(u*2-1);
            return top+(low-top)*(u*u);
        }
        void PlumeWing(Model3DGroup parent,int s,Point3D at,string lead,string mid,string tip,double reach){
            Bone(parent,at,new Vector3D(.15,.55,1),s*5,s*-16,s*28,s*13,s*-50,.4);var inner=Here();
            var elbow=P(at.X+.13*s*reach,at.Y+.15*reach,at.Z-.07);var wrist=P(at.X+.27*s*reach,at.Y+.32*reach,at.Z-.085);
            Tube(lead,1,at.X,at.Y,at.Z,.036,.034,elbow.X,elbow.Y,elbow.Z,.030,.028,wrist.X,wrist.Y,wrist.Z,.021,.02);
            for(int j=0;j<7;j++){
                double t=j/6.0;var from=at+(elbow-at)*Math.Min(1,t*2);if(t>.5)from=elbow+(wrist-elbow)*(t*2-1);
                var end=P(at.X+(.10+.27*t)*s*reach,at.Y+(-.20+.09*t)*reach,at.Z-.12);
                Quill(tip,mid,from,end,.032*reach,new Vector3D(0,0,1));
                Quill(mid,lead,from+new Vector3D(0,0,.016),from+(end-from)*.60+new Vector3D(0,0,.026),.030*reach,new Vector3D(0,0,1));
                Quill(lead,mid,from+new Vector3D(0,.01,.026),from+(end-from)*.33+new Vector3D(0,0,.036),.028*reach,new Vector3D(0,0,1));
            }
            Bone(inner.g,wrist,new Vector3D(.1,.65,1),s*4,s*-12,s*20,s*10,s*-34,1.15);
            Tube(lead,1,wrist.X,wrist.Y,wrist.Z,.022,.021,wrist.X+.07*s*reach,wrist.Y+.075*reach,wrist.Z-.02,.011,.011);
            for(int j=0;j<8;j++){
                double t=j/7.0,ang=-.50+1.55*t;
                var from=wrist+new Vector3D(.066*s*t*reach,.07*t*reach,-.018*t);
                var end=from+new Vector3D(s*(.12+.21*Math.Cos(ang-.55))*reach,(-.24+.46*t)*reach,-.055);
                Quill(tip,mid,from,end,.030*reach,new Vector3D(0,0,1));
                Quill(mid,lead,from+new Vector3D(0,0,.016),from+(end-from)*.52+new Vector3D(0,0,.026),.027*reach,new Vector3D(0,0,1));
            }
        }
        void Wings(Model3DGroup parent,double y,double z,double reach){
            bool web=(Is("fiend","imp","wyrm","undead")||Has("bat"))&&!Has("feather")&&!Has("fur")&&!Has("moth");
            foreach(int s in both){
                var at=P(.052*s,y,z);
                if(Is("insect"))BugWing(parent,s,at,reach);
                else if(Is("robot","machine"))JetWing(parent,s,at,reach);
                else if(web)WebWing(parent,s,at,c,a==c?h:a,bone,reach,Has("torn"));
                else PlumeWing(parent,s,at,a,h==a?c:h,Is("bird","beast")?c:h,reach);
            }
        }
        void BugWing(Model3DGroup parent,int s,Point3D at,double reach){
            bool moth=Has("moth");string film=moth?h:"#CFE9F2";
            for(int row=0;row<2;row++){
                int n=row;Bone(parent,at,new Vector3D(.1,.3,1),s*(moth?9:15),s*-14,s*26,s*8,s*-48,row*.7);
                double w=(row==0?.50:.36)*reach,up=(row==0?.36:-.08)*reach;
                Sheet(film,moth?c:film,10,8,(u,v)=>{
                    double r=Math.Pow(Math.Sin(Math.PI*Math.Min(1,.06+.86*v)),.6)*(moth?.155:.078)*reach*(n==0?1:.95);
                    return P(at.X+s*(w*v+(moth?.02:.0)*Math.Sin(v*3)),at.Y+up*v+(u-.5)*2*r*(n==0?.9:1),at.Z-.05-.05*v-.03*Math.Cos((u-.5)*3));
                });
                for(int j=0;j<3;j++)Tube(moth?a:ink,1,at.X,at.Y,at.Z-.045,.006,.006,at.X+s*w*.5,at.Y+up*.5+(j-1)*.05,at.Z-.055,.0045,.0045,at.X+s*w*.92,at.Y+up*.92+(j-1)*.07,at.Z-.085,.002,.002);
                if(moth){Egg(a,at.X+s*w*.66,at.Y+up*.66,at.Z-.052,.052*reach,.055*reach,.008);Egg(ink,at.X+s*w*.67,at.Y+up*.66,at.Z-.046,.03*reach,.032*reach,.008);Egg(gold,at.X+s*w*.68,at.Y+up*.67,at.Z-.041,.012*reach,.013*reach,.007);}
            }
        }
        void JetWing(Model3DGroup parent,int s,Point3D at,double reach){
            Bone(parent,at,new Vector3D(0,0,1),s*1.5,s*-10,s*16,s*9,s*-38);
            for(int j=0;j<3;j++){
                var from=P(at.X+.03*s,at.Y+.03-.05*j,at.Z-.02);var to=P(at.X+(.50-.09*j)*s*reach,at.Y+(.27-.17*j)*reach,at.Z-.13);
                Edge(j%2==0?c:a,h,from,to,new Vector3D(-.012*s,.050,.02),new Vector3D(0,0,.014),.62);
                Edge(glow,glow,from+(to-from)*.3+new Vector3D(0,-.03,.012),from+(to-from)*.8+new Vector3D(0,-.03,.010),new Vector3D(0,.006,0),new Vector3D(0,0,.004),.7);
            }
            Tube(steel,1,at.X+.05*s,at.Y-.10,at.Z-.055,.040,.040,at.X+.05*s,at.Y+.06,at.Z-.055,.036,.036);
            Egg(glow,at.X+.05*s,at.Y-.125,at.Z-.055,.026,.02,.026);
        }
        void Hand(int s,double x,double y,double z,string color,double k,bool open){
            Tube(color,.85,x,y+.032*k,z-.012*k,.023*k,.027*k,x,y,z,.028*k,.034*k,x,y-.030*k,z+.006*k,.022*k,.028*k);
            for(int j=0;j<4;j++){
                double v=.024-.017*j;
                if(open)Tube(color,1,x+(j-1.5)*.013*k,y-.030*k,z+.010*k,.0095*k,.0095*k,x+(j-1.5)*.019*k,y-.062*k,z+.032*k,.0085*k,.0085*k,x+(j-1.5)*.021*k,y-.082*k,z+.060*k,.0025*k,.0025*k);
                else Tube(color,1,x+s*.024*k,y+v*k,z+.010*k,.0105*k,.0105*k,x+s*.012*k,y+v*k,z+.040*k,.0105*k,.0105*k,x-s*.018*k,y+v*k,z+.034*k,.009*k,.009*k);
            }
            Tube(color,1,x-s*.020*k,y+.020*k,z,.011*k,.011*k,x-s*.028*k,y+.004*k,z+.030*k,.0095*k,.0095*k,x-s*.010*k,y-.004*k,z+.046*k,.008*k,.008*k);
        }
        string Garb(){return c==a?h:a;}
        void Person(){
            bool beast=Is("beast"),large=Is("giant","golem")||Has("giant"),imp=Is("imp"),fiend=Is("fiend");
            bool robe=Is("witch","wizard","monk","priest","spirit"),robot=Is("robot"),stone=Is("golem");
            bool plate=Is("robot","knight","hero")||Has("armor"),slim=Is("girl","priest","ninja","witch");
            bool bones=Is("undead")&&!Has("giant"),digi=beast||fiend||imp,skull=Has("skull");
            bool flesh=beast||fiend||imp||Is("giant","undead");
            double W=(large?1.36:beast?1.18:imp?.95:slim?.82:robot?1.12:plate?1.06:1)*bulk,G=(large?1.48:beast?1.16:imp?.86:fiend?1.0:slim?.74:bones?.48:robot?1.06:1)*bulk;
            double K=large?.68:beast?.86:imp?1.10:robot?.68:slim?.69:.70;
            double sq=robot?.58:stone?.72:plate?.88:1;
            string garb=Garb(),face=skull?bone:robot||stone||flesh||Is("spirit")?c:skin;
            string limb=flesh||stone?c:plate?"#3A3F55":slim?skin:Is("fighter","clown")?skin:c;
            cloth=robe||plate?a:garb;if(robe)cloth=c;
            string metal=c;
            person=true;PickStance(figure,robe,digi);if(!robe)Plant(W,digi);
            foreach(int s in both){
                double dz=-.052*s;var lg=stance.leg[Side(s)];
                Bone(root,P(.056*W*s,.49,0),new Vector3D(1,0,0),.35*s,5*s,-17*s,8*s,s*26);Rest(P(.056*W*s,.49,0),lg[0],0,lg[1]*s,robe?0:s>0?-14:10);var thigh=Here();
                if(digi){
                    Tube(limb,1,.052*W*s,.505,0,.066*G,.072*G,.080*W*s,.41,.045,.068*G,.078*G,.092*W*s,.315,.085+dz*.4,.044*G,.048*G);
                    Bone(thigh.g,P(.092*W*s,.31,.085+dz*.4),new Vector3D(1,0,0),-.3*s,-6*s,20*s,-5*s,-30*s);Rest(P(.092*W*s,.31,.085+dz*.4),lg[2],0,0,robe?0:s>0?14:24);
                    Tube(limb,1,.092*W*s,.318,.085+dz*.4,.043*G,.046*G,.096*W*s,.235,.025+dz*.7,.041*G,.050*G,.098*W*s,.155,-.040+dz,.024*G,.028*G,.100*W*s,.085,-.005+dz,.024*G,.026*G,.100*W*s,.030,.022+dz,.034*G,.022*G);
                    if(Has("bull")||Has("horse"))Tube(ink,.9,.100*W*s,.002,.030+dz,.038*G,.046*G,.100*W*s,.050,.018+dz,.028*G,.034*G);
                    else Claws(.100*W*s,.020,.025+dz,.92*G,bone,s);
                    if(beast&&!Has("reptile"))for(int j=0;j<4;j++)Quill(c,h,P(.096*W*s,.17+.012*j,-.03+dz),P((.096*W+.02*(j-1.5))*s,.10+.01*j,-.085+dz),.018,new Vector3D(0,.3,-1));
                }else{
                    string leg=plate?"#30354A":slim||robe?Is("girl","ninja")?garb:c:bones?bone:Is("fighter","clown")?garb:limb;
                    Tube(leg,sq,.054*W*s,.505,0,.062*G,.068*G,.072*W*s,.41,.012+dz*.3,.062*G,.066*G,.083*W*s,.285,.022+dz*.6,.040*G,.044*G);
                    Bone(thigh.g,P(.083*W*s,.28,.022+dz*.6),new Vector3D(1,0,0),-.3*s,-6*s,22*s,-5*s,-34*s);Rest(P(.083*W*s,.28,.022+dz*.6),lg[2],0,0,robe?0:s>0?14:24);
                    Tube(leg,sq,.083*W*s,.288,.022+dz*.6,.039*G,.042*G,.088*W*s,.205,-.004+dz*.8,.041*G,.049*G,.092*W*s,.085,-.004+dz,.024*G,.027*G);
                    string boot=plate?metal:bones?bone:robe?ink:garb;
                    Tube(boot,.82,.092*W*s,.034,-.042+dz,.028*G,.030*G,.093*W*s,.036,.012+dz,.034*G,.032*G,.096*W*s,.026,.066+dz,.036*G,.022*G,.098*W*s,.020,.100+dz,.024*G,.014*G);
                    if(!plate&&!bones)Tube(boot,1,.092*W*s,.045,-.006+dz,.030*G,.034*G,.090*W*s,.135,-.006+dz*.95,.036*G,.041*G,.089*W*s,.150,-.006+dz*.93,.041*G,.045*G);
                    if(plate){
                        Tube(metal,.80,.092*W*s,.060,.000+dz,.036*G,.040*G,.089*W*s,.155,.002+dz*.9,.049*G,.053*G,.086*W*s,.250,.012+dz*.7,.045*G,.049*G);
                        Edge(a,h,P(.091*W*s,.075,.045+dz),P(.086*W*s,.285,.058+dz*.7),new Vector3D(.017,0,0),new Vector3D(0,0,.011),.75);
                        Egg(a,.083*W*s,.288,.045+dz*.6,.036*G,.040*G,.030*G);
                        Sit(thigh);Tube(metal,.80,.060*W*s,.480,.010,.073*G,.080*G,.075*W*s,.350,.020+dz*.40,.064*G,.068*G);
                    }
                    if(large&&!plate)Egg(limb,.083*W*s,.288,.045+dz*.6,.042*G,.044*G,.030*G);
                }
            }
            Body();
            if(robe){
                pleat=.075;Tube(c,1,0,.012,-.012,.205,.185,0,.10,-.010,.180,.160,0,.27,-.006,.130,.115,0,.44,0,.100,.088,0,.55,0,.090,.074);pleat=0;
                Tube(a,1,0,.008,-.012,.214,.194,0,.034,-.012,.207,.187);
                Sheet(a,a,10,5,(u,v)=>P((u-.5)*(.085+.07*v),.545-.51*v,.083+.108*v+.016*Math.Cos((u-.5)*3)),.006);
                foreach(int s in both)Tube(h,1,.043*s,.54,.092,.005,.005,.060*s,.28,.148,.005,.005,.079*s,.045,.199,.005,.005);
            }
            // Pelvis stays with the legs. Chest, head and arms twist together.
            Tube(bones?bone:plate?"#30354A":flesh?c:Is("girl","ninja")?garb:c,sq,0,.455,0,.074*W,.062*W,0,.515,0,.102*W,.078*W,0,.565,0,.090*W,.069*W);
            if(!robe&&!robot)Loin(W,garb);
            Bone(root,P(0,.55,0),new Vector3D(.42,1,0),1.1,-24,30,-10,9);Rest(P(0,.55,0),stance.trunk[0],stance.trunk[1],stance.trunk[2]);var trunk=Here();trunkSeat=trunk;
            double lean=large?.018:0;
            if(bones)Ribs(W);
            else{
                double waist=slim?.80:large?1.08:1;
                string shirt=c;
                Tube(shirt,sq,0,.535,0,.092*W,.070*W,0,.605,.002,.086*W*waist,.066*W*waist,0,.685,.006+lean,.112*W,.082*W,0,.750,.004+lean,.128*W,.086*W,0,.802,-.002+lean,.108*W,.066*W,0,.832,lean,.058*W,.050*W);
                if(large||beast||fiend||Is("fighter"))foreach(int s in both){
                    Egg(shirt,.052*W*s,.742,.052*W+lean,.062*W,.042*W,.040*W);
                    for(int j=0;j<3;j++)Egg(stone?a:shirt,.026*W*s,.650-.036*j,.056*W+lean*.6,.026*W,.018*W,.022*W);
                    Tube(shirt,1,.018*s,.862,-.02,.026*W,.026*W,.075*W*s,.822,-.018,.040*W,.034*W,.130*W*s,.792,-.010,.040*W,.040*W);
                }
                if(slim&&!robe)Tube(a,1,0,.60,.002,.073*W,.059*W,0,.67,.007,.100*W,.080*W,0,.735,.012,.117*W,.091*W,0,.765,.010,.110*W,.082*W);
            }
            Tube(garb==c?h:garb,1,0,.560,0,.094*W,.073*W,0,.582,0,.093*W,.072*W);Badge(0,.571,.074*W,.022);
            if(plate&&!bones)Cuirass(W,robot,metal);
            if(robe||Is("clown")){
                foreach(int s in both)Sheet(a,h,5,6,(u,v)=>P(s*(.018+.142*W*u),.838-.042*u-.075*v+.02*u*v,.040+.052*Math.Cos(u*1.5)+.020*v-.050*u));
                Badge(0,.79,.094*W,.024);
            }
            if(Is("clown"))for(int j=0;j<9;j++){double t=j*.698;Quill(j%2==0?h:bone,a,P(.05*Math.Sin(t),.838,.045*Math.Cos(t)),P(.115*Math.Sin(t),.815,.105*Math.Cos(t)),.030,YAxis);}
            if(Has("rock")||Has("stone"))Boulders(W);
            if(Has("many"))for(int i=0;i<4;i++)Eye((i%2-.5)*.09*W,.665+i*.030,.080*W,.018,gold);
            if(Has("stack"))for(int i=0;i<3;i++)Tube(new[]{h,c,a}[i],.6,0,.60+i*.075,0,.118*W,.092*W,0,.655+i*.075,0,.118*W,.092*W);
            if(Has("mono")&&stone)Eye(0,.735,.082*W,.030,h);
            if(Has("magnet"))for(int j=0;j<7;j++){double t=-.2+j*.59;Rod(j<4?"#DA4048":"#3D63C4",P(.05*Math.Cos(t),.74-.05*Math.Sin(t),.105*W),P(.05*Math.Cos(t+.59),.74-.05*Math.Sin(t+.59),.105*W),.014,.014,8);}
            if(Has("jet"))foreach(int s in both){Tube(steel,.8,.075*s,.62,-.105,.042,.042,.075*s,.80,-.110,.036,.036);Egg(glow,.075*s,.585,-.105,.027,.024,.027);}
            if(Has("wing"))Wings(trunk.g,.755,-.062*W,.92);
            Sit(trunk);
            if(Has("cloak")||Has("hood")||Is("wizard")||Has("scarf")&&!Is("ninja"))Cape(trunk.g,W);
            Sit(trunk);
            if(Has("scarf")||Is("ninja")){
                Tube(a,1,0,.815,.004,.076*W,.066*W,0,.850,.006,.056,.054);
                Bone(trunk.g,P(-.03,.835,-.04),YAxis,9,-20,34,-18,-20,.8);
                foreach(int s in both)Sheet(a,h,10,3,(u,v)=>P(-.03-.05*s*v-.02+(u-.5)*(.045+.02*v),.835-.10*v+.035*Math.Sin(v*6+s),-.045-.30*v));
                Sit(trunk);
            }
            Gear(W,robe,robot,stone,bones,large);
            foreach(int s in both)Arm(trunk.g,s,W,G,sq,limb,metal,flesh,plate,robe,robot,bones,slim,large);
            Sit(trunk);
            Tube(bones?bone:robot?"#30354A":face==bone?bone:face,1,0,.815,lean,.040*(large?1.5:slim?.76:1),.040*(large?1.4:slim?.8:1),0,.895,.012+lean,.036*(large?1.5:slim?.74:1),.037*(large?1.4:slim?.78:1));
            Bone(trunk.g,P(0,.855,lean),new Vector3D(1,.45,0),1.8,-9,9,-17,26,.5);Rest(P(0,.855,lean),stance.head[0],stance.head[1],stance.head[2]);
            double hy=.915+.10*K,hz=.016+lean+(beast?.03:0);
            headAt=P(0,hy,hz);
            Head(0,hy,hz,K,face,beast||Has("mask")||Has("wolf")||Has("horse")||Has("ears")&&imp);headSeat=Here();
            Sit(trunk);
            if(Has("doll")){Tube(a,1,-.15,.56,.155,.035,.03,-.15,.62,.155,.026,.024);Egg(skin,-.15,.66,.155,.030,.030,.028);Egg(h,-.15,.672,.148,.033,.030,.030);}
            Body();
        }
        void Loin(double W,string garb){
            string rim=garb==h?a:h;
            foreach(int face in both){
                int n=face;double d=n*.076*W;
                Sheet(garb,garb,7,5,(u,v)=>P((u-.5)*(.090-.012*v)*W*1.25,.560-.185*v+(v>.95?.018*Math.Sin(u*9):0),d*(1+.28*v)+.010*Math.Sin(u*6+v*2)),.005);
                Tube(rim,1,-.044*W,.395,d*1.24,.005,.006,0,.388,d*1.29,.005,.006,.044*W,.395,d*1.24,.005,.006);
            }
        }
        void Ribs(double W){
            Tube(bone,1,0,.50,-.028,.018,.020,0,.62,-.036,.016,.018,0,.75,-.040,.017,.019,0,.86,-.012,.015,.016);
            for(int j=0;j<6;j++){
                double y=.655+.029*j,r=(.076+.026*Math.Sin(j*.55))*W;
                foreach(int s in both)Tube(bone,1,0,y+.018,-.038,.010,.008,r*.80*s,y+.014,-.022,.009,.0075,r*s,y,.022,.009,.0075,r*.55*s,y-.012,.066,.008,.007,.012*s,y-.010,.074,.006,.006);
            }
            Tube(bone,1,0,.660,.074,.010,.007,0,.79,.070,.016,.008);
            foreach(int s in both){Tube(bone,1,.01*s,.805,.055,.010,.009,.13*W*s,.800,-.005,.012,.010);Egg(bone,.045*s,.515,0,.052,.036,.030);}
            Egg("#5C1F3A",0,.72,.012,.034,.044,.028);
            foreach(int s in both)Sheet(c,h,8,4,(u,v)=>P(s*(.035+.10*u*W),.812-.27*v-(u>.5?.05*Math.Sin(v*5+u*8):0),-.052-.035*v+.015*Math.Sin(u*7)),.006);
        }
        void Cuirass(double W,bool robot,string metal){
            double sq=robot?.52:.80;
            Tube(metal,sq,0,.625,.004,.095*W,.077*W,0,.690,.008,.121*W,.094*W,0,.755,.006,.137*W,.098*W,0,.808,-.002,.112*W,.074*W);
            foreach(int s in both){
                Edge(a,h,P(.014*s,.655,.088*W),P(.105*W*s,.790,.074*W),new Vector3D(.007*s,.017,0),new Vector3D(0,0,.011),.7);
                Edge(metal,a,P(.045*W*s,.565,.066*W),P(.082*W*s,.430,.092*W),new Vector3D(.034*W,0,0),new Vector3D(0,0,.012),.62);
                Edge(metal,a,P(.092*W*s,.565,.010),P(.128*W*s,.440,.012),new Vector3D(0,0,.044*W),new Vector3D(.012*s,0,0),.62);
            }
            Badge(0,.735,.099*W,.026);
            if(robot){
                Tube("#30354A",.6,0,.545,0,.076*W,.062*W,0,.630,0,.078*W,.064*W);
                foreach(int s in both){for(int j=0;j<3;j++)Block("#30354A",.066*W*s,.700+.018*j,.098*W,.024,.005,.006);Egg(glow,.066*W*s,.774,.088*W,.015,.010,.010);}
                Block(metal,0,.735,-.098*W,.078*W,.070,.030);
            }else{
                Tube(a,.9,0,.806,0,.090*W,.070*W,0,.846,.002,.062,.058);
                if(guardPlates>0)for(int j=0;j<guardPlates;j++)Tube(a,.84,0,.628+.040*j,.006,(.100+.013*j)*W,(.081+.008*j)*W,0,.640+.040*j,.006,(.103+.013*j)*W,(.083+.008*j)*W);
            }
        }
        void Boulders(double W){
            var rnd=new Random((int)(c.GetHashCode()&0x7fff));
            for(int j=0;j<16;j++){
                double t=j*2.39996,y=.60+.215*((j*7)%16)/16.0,r=(.088+.034*Math.Sin((y-.58)*9))*W;
                double x=r*Math.Sin(t),z=r*.72*Math.Cos(t),q=.026+.020*rnd.NextDouble();
                Tube(j%4==0?a:c,.5,x,y-q*.7,z,q*W,q*.95*W,x+.004,y+q*.7,z+.004,q*.82*W,q*.80*W);
            }
            foreach(int s in both)for(int j=0;j<4;j++)Tube(j%2==0?c:a,.5,(.135+.018*j)*W*s,.795+.022*(j%2),-.030+.022*j,.040*W,.036*W,(.142+.020*j)*W*s,.842+.020*(j%2),-.034+.022*j,.026*W,.024*W);
        }
        void Cape(Model3DGroup parent,double W){
            Bone(parent,P(0,.81,-.05),new Vector3D(1,0,0),3.2,17,28,-9,14,.7);
            string inner=h==c?a:h,outer=Is("wizard")?a:c==a?h:a;
            Sheet(inner,outer,14,14,(u,v)=>{
                double q=(u-.5)*2,wide=(.128+.125*Math.Pow(v,.8))*W;
                return P(q*wide,.822-.030*q*q*(1-v)-.735*v+.010*Math.Sin(q*8)*v,-.060-.030*Math.Cos(q*1.5)-.135*Math.Pow(v,1.4)+.090*q*q*(1-v*.45)+.026*Math.Cos(q*11)*v);
            },.008);
            foreach(int s in both)Egg(gold,.085*W*s,.808,.035,.017,.017,.012);
            Tube(gold,1,-.085*W,.806,.040,.005,.005,0,.785,.090*W,.005,.005,.085*W,.806,.040,.005,.005);
            if(Has("hood"))Tube(outer,1,0,.815,-.030,.092*W,.060,0,.855,-.060,.075,.045);
        }
        void Arm(Model3DGroup parent,int s,double W,double G,double sq,string limb,string metal,bool flesh,bool plate,bool robe,bool robot,bool bones,bool slim,bool large){
            bool lead=s>0,armed=lead||Has("twin")||Has("dual");
            bool gun=Has("gun")||Has("bow")||Has("dragon"),thrust=Has("lance")||Has("spear")||Has("fork"),cast=Has("staff")||Has("orb")||Has("star")||Has("thunder")||robe;
            bool swing=!thrust&&!cast&&!gun&&(Has("blade")||Has("axe")||Has("club")||Has("hammer")||Has("scythe")||Has("whip")||Has("jutte"));
            bool shield=!lead&&Has("shield");
            // Shoulder, elbow and wrist angles for preparation and release.
            double[] w={34,-34,0},k={-74,30,0};
            if(!armed&&!shield){w=new double[]{-20,-14,0};k=new double[]{26,-10,0};}
            else if(shield){w=new double[]{-22,-8,0};k=new double[]{8,0,0};}
            else if(swing){w=new double[]{-104,-26,-12};k=new double[]{-46,8,100};}
            else if(thrust){w=new double[]{30,-24,74};k=new double[]{-66,28,122};}
            else if(cast){w=new double[]{-62,-24,18};k=new double[]{-84,14,52};}
            else if(gun){w=new double[]{-8,-6,0};k=new double[]{-22,-10,0};}
            double x0=.137*W,len=large?1.10:1;
            Point3D sh=P(x0*s,.786,-.002),el=P((x0+.052)*s,.786-.170*len,-.016),ha=P((x0+(shield?.020:.062))*s,.786-.272*len,shield?.150:.130);
            Bone(parent,sh,new Vector3D(1,.10*s,.16*s),1.8*s,w[0],k[0],-15,34,s*.5);var ps=stance.arm[Side(s)];Rest(sh,ps[0],0,ps[1]*s);var upper=Here();
            if(bones)Tube(bone,1,sh.X,sh.Y,sh.Z,.020,.020,(sh.X+el.X)/2,(sh.Y+el.Y)/2,-.010,.0125,.0125,el.X,el.Y,el.Z,.019,.019);
            else{
                string sleeve=robe?c:Is("clown")?h:limb;
                Tube(sleeve,sq,x0*.93*s,.792,0,.044*G,.048*G,(x0+.022)*s,.740,-.002,.047*G,.050*G,(x0+.040)*s,.680,-.006,.037*G,.041*G,el.X,el.Y,el.Z,.030*G,.032*G);
                if(!robot)Egg(limb==skin&&slim?c:limb,(x0+.004)*s,.782,0,.050*G,.052*G,.052*G);
            }
            if(plate&&!bones){
                for(int j=0;j<2+guardPlates/2;j++){
                    double y=.822-.036*j,o=.010+.017*j;
                    Tube(j%2==0?metal:a,robot?.55:.85,(x0-.030+o)*s,y+.018,-.002,.050*W,.062*W,(x0+.020+o)*s,y-.004,-.002,.056*W,.070*W,(x0+.050+o)*s,y-.040,-.002,.030*W,.060*W);
                }
                if(!robot)Edge(a,gold,P((x0-.03)*s,.845,.02),P((x0+.085)*s,.885,-.01),new Vector3D(0,0,.034),new Vector3D(0,.014,0),.55);
            }
            if(Has("spike")||Has("horn")&&(flesh||guardPlates>1)||Has("thorn")||Has("rock"))for(int j=0;j<2;j++)Tube(Has("rock")?a:bone,1,(x0+.012+.022*j)*s,.815-.014*j,-.012+.028*j,.017*G,.017*G,(x0+.050+.034*j)*s,.868-.026*j,-.020+.032*j,.009*G,.009*G,(x0+.066+.044*j)*s,.915-.04*j,-.032+.036*j,.001,.001);
            Bone(upper.g,el,new Vector3D(1,0,0),1.2*s,w[1],k[1],-12,-22,.6+s*.4);Rest(el,ps[2],0,-ps[3]*s);var fore=Here();
            double f=Has("fist")?1.5:1;
            if(bones){Tube(bone,1,el.X,el.Y,el.Z,.017,.017,ha.X,ha.Y,ha.Z,.013,.013);Rod(bone,el+new Vector3D(.014*s,.01,0),ha+new Vector3D(.012*s,0,0),.008,.007);}
            else{
                string sleeve=robe?c:limb;
                Tube(sleeve,sq,el.X,el.Y,el.Z,.031*G,.033*G,el.X+(ha.X-el.X)*.35,el.Y+(ha.Y-el.Y)*.32,el.Z+(ha.Z-el.Z)*.30,.036*G,.039*G,ha.X,ha.Y,ha.Z-.020,.021*G,.023*G);
                if(robe){pleat=.05;Tube(c,1,ha.X,ha.Y-.045,ha.Z-.022,.050,.066,ha.X+(el.X-ha.X)*.4,ha.Y+.028,ha.Z-.052,.040,.044,el.X,el.Y,el.Z,.033,.034);pleat=0;
                    Tube(a,1,ha.X,ha.Y-.048,ha.Z-.020,.054,.070,ha.X,ha.Y-.036,ha.Z-.025,.052,.067);}
                else if(plate){
                    double fa=.045*G*f,fb=.034*G*f;
                    Tube(metal,robot?.55:.82,el.X+(ha.X-el.X)*.22,el.Y+(ha.Y-el.Y)*.22,el.Z+(ha.Z-el.Z)*.22,fa,fa,ha.X,ha.Y,ha.Z-.022,fb,fb*1.05);
                    Egg(a,el.X,el.Y,el.Z-.008,.036*G,.036*G,.034*G);Tube(a,.8,ha.X,ha.Y+.004,ha.Z-.040,fb*1.16,fb*1.16,ha.X,ha.Y+.002,ha.Z-.026,fb*1.18,fb*1.18);
                }else if(!flesh||large)Tube(garbTrim(),1,el.X+(ha.X-el.X)*.52,el.Y+(ha.Y-el.Y)*.52,el.Z+(ha.Z-el.Z)*.52,.036*G,.037*G,ha.X,ha.Y,ha.Z-.026,.028*G,.029*G);
            }
            Bone(fore.g,ha,new Vector3D(1,0,0),.8*s,w[2],k[2],-8,12,1+s*.3);Rest(ha,ps[4],0,-ps[5]*s);
            bool claws=flesh&&!Has("giant")&&!Is("giant");
            bool open=bones&&!armed||claws&&!(armed&&(swing||thrust||cast||gun));
            Hand(s,ha.X,ha.Y,ha.Z,bones||Has("skull")&&!plate?bone:plate?a:flesh||Is("golem","spirit")?c:slim&&!robe?garbTrim():skin,(Has("fist")?1.95:large?1.38:slim?.86:1.04)*Math.Sqrt(bulk),open);
            if(open)for(int j=0;j<4;j++)Tube(bone,1,ha.X+(j-1.5)*.021,ha.Y-.080,ha.Z+.058,.0075,.0075,ha.X+(j-1.5)*.024,ha.Y-.100,ha.Z+.094,.0008,.0008);
            if(Has("fist"))for(int j=0;j<4;j++)Egg(h,ha.X+s*.030,ha.Y+.045-.030*j,ha.Z+.075,.020,.017,.022);
            if(Has("magnet"))foreach(int v in both)Tube(v==1?"#DA4048":"#3D63C4",.5,ha.X+v*.030,ha.Y+.012,ha.Z+.045,.016,.018,ha.X+v*.030,ha.Y+.012,ha.Z+.115,.016,.018);
            if(armed||shield)Tool(s,ha.X,ha.Y,ha.Z+(shield?.045:.026));
            if(Has("cannon")&&(lead||Has("twin"))){Sit(new Seat{g=parent,id=joints.Count+900+s});ShoulderGun((x0+.015)*s,.900,-.030);}
        }
        string garbTrim(){return a==c?h:a;}
        void ShoulderGun(double x,double y,double z){
            Tube("#30354A",.6,x,y-.060,z,.028,.034,x,y,z,.034,.042);
            Tube(c,.7,x,y+.012,z-.120,.044,.044,x,y+.014,z,.052,.052,x,y+.014,z+.080,.042,.042);
            Tube(steel,1,x,y+.014,z+.070,.031,.031,x,y+.014,z+.240,.028,.028);
            Tube(a,1,x,y+.014,z+.225,.040,.040,x,y+.014,z+.262,.040,.040);
            Egg(ink,x,y+.014,z+.285,.028,.028,.006);Egg(glow,x,y+.014,z+.288,.017,.017,.006);
        }
        // Head built around a jaw, brow and nose. Scale 1 spans about 0.36 units.
        void Head(double x,double y,double z,double k,string face,bool muzzle){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            bool robot=Is("robot","machine","tank"),helm=!muzzle&&!Has("skull")&&(Is("knight")||Has("armor")||Has("helmet")||Is("hero")&&!Has("hair"));
            bool monster=Is("undead","golem","fiend","giant","spirit","idol","imp"),skull=Has("skull"),hood=Has("hood");
            bool hair=!helm&&!hood&&!muzzle&&!skull&&!robot&&(Has("hair")||Has("elf")||Is("witch","priest","girl","clown","fighter","hero","knight")||Has("flower"));
            if(Has("mane"))Mane(x,y,z-.03*k,k*1.05);
            if(hood){
                Tube(c,1,x,y-.19*k,z-.03*k,.155*k,.140*k,x,y-.02*k,z-.045*k,.185*k,.185*k,x,y+.13*k,z-.055*k,.150*k,.160*k,x,y+.235*k,z-.085*k,.040*k,.055*k);
                Egg(ink,x,y-.01*k,z+.055*k,.140*k,.165*k,.105*k);
                Tube(a,1,x-.150*k,y-.13*k,z+.075*k,.014*k,.016*k,x-.135*k,y+.08*k,z+.105*k,.014*k,.016*k,x,y+.185*k,z+.085*k,.014*k,.016*k,x+.135*k,y+.08*k,z+.105*k,.014*k,.016*k,x+.150*k,y-.13*k,z+.075*k,.014*k,.016*k);
                foreach(int s in both)Egg(glow,x+s*.052*k,y+.01*k,z+.158*k,.024*k,.013*k,.010*k);
                return;
            }
            if(muzzle){Snout(x,y,z,k,face);Ornaments(x,y,z,k,face,true,false);return;}
            if(robot){
                Tube("#30354A",.6,x,y-.13*k,z,.095*k,.10*k,x,y+.02*k,z,.115*k,.12*k,x,y+.09*k,z,.10*k,.11*k);
                Tube(c,.52,x,y-.04*k,z-.022*k,.138*k,.125*k,x,y+.06*k,z-.012*k,.150*k,.150*k,x,y+.15*k,z-.014*k,.115*k,.125*k,x,y+.18*k,z-.015*k,.07*k,.08*k);
                Tube(ink,.6,x-.105*k,y+.012*k,z+.105*k,.030*k,.032*k,x,y+.010*k,z+.138*k,.034*k,.034*k,x+.105*k,y+.012*k,z+.105*k,.030*k,.032*k);
                if(Has("mono"))Egg(glow,x,y+.012*k,z+.165*k,.038*k,.026*k,.016*k);
                else foreach(int s in both)Tube(glow,.8,x+s*.025*k,y+.006*k,z+.166*k,.012*k,.012*k,x+s*.085*k,y+.022*k,z+.140*k,.012*k,.011*k);
                Tube(a,.6,x,y-.15*k,z+.065*k,.052*k,.050*k,x,y-.075*k,z+.088*k,.070*k,.050*k);
                foreach(int s in both){Tube(a,.7,x+s*.135*k,y+.02*k,z,.016*k,.050*k,x+s*.172*k,y+.02*k,z,.014*k,.040*k);Edge(a,h,at(s*.16,.03,-.01),at(s*.185,.26,-.08),new Vector3D(0,0,.026*k),new Vector3D(.009*k,0,0),.4);}
                Edge(h,a,at(0,.10,.13),at(0,.245,-.02),new Vector3D(.020*k,0,0),new Vector3D(0,.012*k,.012*k),.4);
                Ornaments(x,y,z,k,face,false,true);return;
            }
            double broad=Is("giant","golem")?1.16:Is("girl","witch","priest")?.90:1;
            if(skull){
                Tube(bone,1,x,y-.055*k,z+.030*k,.085*k,.085*k,x,y+.015*k,z+.006*k,.122*k,.135*k,x,y+.085*k,z-.012*k,.140*k,.158*k,x,y+.160*k,z-.018*k,.095*k,.115*k,x,y+.185*k,z-.018*k,.04*k,.05*k);
                Tube(bone,.8,x,y-.175*k,z+.080*k,.050*k,.038*k,x,y-.140*k,z+.062*k,.080*k,.066*k,x,y-.105*k,z+.030*k,.094*k,.080*k);
                foreach(int s in both){
                    Egg(ink,x+s*.054*k,y+.016*k,z+.118*k,.038*k,.036*k,.034*k);Egg(glow,x+s*.054*k,y+.014*k,z+.140*k,.013*k,.013*k,.013*k);
                    Tube(bone,1,x+s*.020*k,y+.060*k,z+.142*k,.012*k,.012*k,x+s*.085*k,y+.056*k,z+.115*k,.016*k,.015*k,x+s*.118*k,y+.010*k,z+.070*k,.014*k,.014*k,x+s*.085*k,y-.036*k,z+.092*k,.015*k,.014*k);
                }
                Edge(ink,ink,at(0,-.050,.134),at(0,-.005,.146),new Vector3D(.017*k,0,0),new Vector3D(0,0,.006*k),.3);
                for(int j=-3;j<=3;j++){Rod(teeth,at(j*.017,-.072,.118-.0022*j*j),at(j*.017,-.098,.118-.0022*j*j),.0085*k,.0075*k,6);Rod(teeth,at(j*.016,-.130,.114-.002*j*j),at(j*.016,-.105,.116-.0022*j*j),.0075*k,.007*k,6);}
                Ornaments(x,y,z,k,face,false,helm);return;
            }
            string lip=monster?ink:Is("girl","witch","priest")?"#C4505C":"#9A5548";
            bool human=!monster&&!Has("mono");
            if(human){bool soft=Is("girl","witch","priest")||Has("elf");flesh=face;Visage(x,y,z,k,face,lip,a==skin?h:a,hair?h:"#4A3428",soft,broad);if(!Has("elf"))foreach(int s in both)Egg(face,x+s*.120*k*broad,y-.004*k,z-.006*k,.012*k,.032*k,.022*k);}
            else{
            Tube(face,1,x,y-.172*k,z+.062*k,.036*k*broad,.030*k,x,y-.140*k,z+.045*k,.070*k*broad,.070*k,x,y-.080*k,z+.024*k,.100*k*broad,.106*k,x,y,z+.006*k,.120*k*broad,.134*k,x,y+.080*k,z-.008*k,.126*k*broad,.144*k,x,y+.150*k,z-.014*k,.090*k*broad,.108*k,x,y+.178*k,z-.016*k,.036*k,.045*k);
            foreach(int s in both){
                if(!helm&&!Has("elf"))Egg(face,x+s*.124*k*broad,y-.012*k,z-.004*k,.016*k,.034*k,.024*k);
                Tube(face,1,x+s*.010*k,y+.036*k,z+.142*k,.013*k,.012*k,x+s*.055*k,y+(monster?.036:.045)*k,z+.133*k,.016*k,(monster?.017:.010)*k,x+s*.100*k*broad,y+.034*k,z+.090*k,.012*k,.011*k);
                Egg(face,x+s*.066*k,y-.052*k,z+.096*k,.034*k,.026*k,.030*k);
                if(!Has("mono")){
                    if(monster&&!Is("giant")){Egg(ink,x+s*.050*k,y+.004*k,z+.126*k,.032*k,.018*k,.018*k);Egg(gold,x+s*.050*k,y+.004*k,z+.134*k,.022*k,.0105*k,.012*k);Egg(ink,x+s*.050*k,y+.004*k,z+.144*k,.0055*k,.010*k,.005*k);}
                    else{
                        Eye(x+s*.050*k,y+.004*k,z+.120*k,.0235*k,a==skin?h:a);
                        Tube(ink,1,x+s*.022*k,y+.018*k,z+.140*k,.004*k,.004*k,x+s*.052*k,y+.030*k,z+.139*k,.0055*k,.0055*k,x+s*.082*k,y+.018*k,z+.118*k,.004*k,.004*k);
                    }
                    Tube(hair?h:ink,1,x+s*.018*k,y+.044*k,z+.150*k,.0055*k,.006*k,x+s*.055*k,y+.062*k,z+.140*k,.0065*k,.007*k,x+s*.092*k,y+.052*k,z+.107*k,.0035*k,.004*k);
                }
            }
            if(Has("mono"))Eye(x,y+.012*k,z+.105*k,.056*k,h);
            else Tube(face,1,x,y+.030*k,z+.138*k,.0105*k,.010*k,x,y-.012*k,z+.156*k,.0135*k,.013*k,x,y-.036*k,z+.158*k,.0215*k*broad,.0145*k,x,y-.050*k,z+.140*k,.0150*k,.009*k);
            Tube(lip,1,x-.040*k,y-.090*k,z+.106*k,.004*k,.004*k,x-.014*k,y-.086*k,z+.130*k,.0065*k,.006*k,x+.014*k,y-.086*k,z+.130*k,.0065*k,.006*k,x+.040*k,y-.090*k,z+.106*k,.004*k,.004*k);
            if(monster)foreach(int s in both){Rod(teeth,at(s*.030,-.092,.118),at(s*.032,Is("giant","imp")?-.052:-.126,.128),.0095*k,0,6);Rod(teeth,at(s*.013,-.090,.126),at(s*.013,-.110,.128),.006*k,0,6);}
            }
            if(helm)Helm(x,y,z,k);
            if(hair)Hair(x,y,z,k);
            Ornaments(x,y,z,k,face,false,helm);
        }
        void Helm(double x,double y,double z,double k){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            Tube(c,.94,x,y+.050*k,z-.006*k,.146*k,.158*k,x,y+.110*k,z-.010*k,.142*k,.156*k,x,y+.170*k,z-.014*k,.104*k,.120*k,x,y+.198*k,z-.016*k,.050*k,.062*k);
            Tube(a,.94,x,y+.044*k,z-.004*k,.151*k,.164*k,x,y+.064*k,z-.005*k,.151*k,.163*k);
            Tube(c,.94,x,y-.135*k,z-.050*k,.112*k,.080*k,x,y-.030*k,z-.045*k,.136*k,.115*k,x,y+.050*k,z-.030*k,.142*k,.130*k);
            foreach(int s in both)Edge(c,a,at(s*.122,.050,.060),at(s*.066,-.150,.112),new Vector3D(.010*k*s,.004*k,.036*k),new Vector3D(.013*k*s,0,.004*k),.55);
            Edge(a,gold,at(0,.062,.152),at(0,-.045,.182),new Vector3D(.015*k,0,0),new Vector3D(0,0,.010*k),.6);
            if(!Has("crest")&&!Has("horn"))for(int j=0;j<7;j++){double t=j/6.0;Quill(h,a,at(0,.19-.02*t,.05-.15*t),at(0,.30-.11*t,-.06-.25*t),.030*k,new Vector3D(1,0,0));}
        }
        void Hair(double x,double y,double z,double k){
            bool lengthy=Is("witch","priest","girl")||Has("elf");
            Tube(h,1,x,y+.030*k,z-.045*k,.136*k,.128*k,x,y+.090*k,z-.028*k,.146*k,.150*k,x,y+.160*k,z-.026*k,.108*k,.122*k,x,y+.200*k,z-.030*k,.04*k,.05*k);
            for(int j=0;j<13;j++){
                double t=(j-6)*.40,drop=lengthy?.40+.05*Math.Cos(j*2.1):.16+.03*Math.Cos(j*2.1);
                double sx=Math.Sin(t),cz=-Math.Cos(t);
                if(cz>.30)continue;
                Tube(h,1,x+.105*k*sx,y+.120*k,z+(.110*cz-.022)*k,.040*k,.026*k,x+.146*k*sx,y+.010*k,z+(.140*cz-.022)*k,.040*k,.024*k,x+.150*k*sx,y+(.03-drop*.6)*k,z+(.150*cz-.03)*k,.030*k,.020*k,x+.165*k*sx,y+(.02-drop)*k,z+(.170*cz-.05)*k,.006*k,.006*k);
            }
            for(int j=-3;j<=3;j++)Quill(h,h,P(x+.025*j*k,y+.175*k,z+.055*k),P(x+(.041*j+.012)*k,y+(.050+.007*Math.Abs(j))*k,z+(.148-.0065*j*j)*k),.026*k,new Vector3D(j*.12,.35,1));
            if(!lengthy)for(int j=0;j<7;j++){double t=(j-3)*.42;Quill(h,h,P(x+.06*k*Math.Sin(t),y+.165*k,z-.03*k),P(x+.17*k*Math.Sin(t),y+(.25-.03*Math.Abs(j-3))*k,z-(.10+.02*(j%2))*k),.036*k,new Vector3D(0,1,.5));}
        }
        // Beast skulls vary the muzzle, ears and teeth by trait.
        void Snout(double x,double y,double z,double k,string face){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            if(Has("reptile")||Is("rex","wyrm","worm","fish")){
                DrakeHead(x,y,z+.02*k,k*1.28,face,a,bone,gold,false,Has("horn")?2:0);return;
            }
            bool bull=Has("bull"),horse=Has("horse"),mam=Has("mammoth"),rodent=Has("buck"),longer=horse||bull;
            string nose=bull||rodent?a:face;double n=horse?1.45:bull?1.18:Has("wolf")?1.22:rodent?.88:1,wd=bull||mam?1.22:1;
            var skull=Here();
            Tube(face,.95,x,y+.010*k,z-.120*k,.085*k*wd,.090*k,x,y+.038*k,z-.035*k,.130*k*wd,.125*k,x,y+.030*k,z+.045*k,.112*k*wd,.105*k,x,y-.016*k,z+.110*k*n,.066*k*wd,.060*k,x,y-.034*k,z+.185*k*n,.054*k*wd,.046*k,x,y-.038*k,z+.215*k*n,.040*k*wd,.034*k);
            if(bull||rodent)Tube(nose,.9,x,y-.040*k,z+.140*k*n,.064*k*wd,.048*k,x,y-.044*k,z+.205*k*n,.064*k*wd,.046*k,x,y-.044*k,z+.228*k*n,.044*k*wd,.034*k);
            if(!mam)Egg(ink,x,y-.012*k,z+.232*k*n,(bull?.036:.024)*k,.017*k,.014*k);
            foreach(int s in both){
                Tube(face,1,x+s*.030*k,y+.082*k,z+.078*k,.015*k,.014*k,x+s*.070*k*wd,y+.092*k,z+.050*k,.019*k,.016*k,x+s*.108*k*wd,y+.066*k,z+.004*k,.015*k,.015*k);
                Egg(ink,x+s*.070*k*wd,y+.052*k,z+.070*k,.026*k,.021*k,.026*k);Egg(Has("skull")?glow:gold,x+s*.074*k*wd,y+.052*k,z+.077*k,.019*k,.0155*k,.021*k);Egg(ink,x+s*.082*k*wd,y+.052*k,z+.092*k,.0065*k,.0115*k,.007*k);
                if(bull)Egg(ink,x+s*.030*k,y-.030*k,z+.240*k*n,.013*k,.010*k,.008*k);
                double ey=horse?.255:bull?.075:Has("mammoth")?.05:Has("wolf")?.265:Has("ears")?.245:.215,ex=bull||mam?.245:.125;
                Tube(face,1,x+s*.078*k*wd,y+.105*k,z-.050*k,.036*k,.020*k,x+s*(ex*.92)*k,y+(ey*.72+.03)*k,z-.055*k,.032*k,.014*k,x+s*ex*k,y+ey*k,z-.070*k,.003*k,.003*k);
                Edge(a==face?h:a,h,at(s*.088*wd,.115,-.026),at(s*(ex*.98),ey*.90,-.046),new Vector3D(.017*k,.004*k,0),new Vector3D(0,0,.004*k),.4);
                if(!horse&&!bull&&!mam)for(int j=0;j<3;j++)Quill(face,h,at(s*.095,-.005-.035*j,-.01),at(s*(.175-.012*j),-.055-.045*j,-.085),.026*k,new Vector3D(s*.6,0,1));
                if(!bull&&!horse&&!mam&&!rodent){Rod(teeth,at(s*.036,-.066,.170*n),at(s*.036,-.112,.178*n),.0095*k,0,6);for(int j=0;j<3;j++)Rod(teeth,at(s*.045,-.064,(.090+.024*j)*n),at(s*.044,-.084,(.092+.024*j)*n),.006*k,0,6);}
                if(rodent)Tube(teeth,.6,x+s*.012*k,y-.066*k,z+.205*k*n,.0105*k,.006*k,x+s*.012*k,y-.122*k,z+.204*k*n,.0095*k,.004*k);
                if(mam)Tube(bone,1,x+s*.066*k,y-.062*k,z+.120*k,.026*k,.026*k,x+s*.112*k,y-.160*k,z+.210*k,.022*k,.022*k,x+s*.125*k,y-.130*k,z+.330*k,.014*k,.014*k,x+s*.080*k,y-.040*k,z+.390*k,.001*k,.001*k);
            }
            if(mam)Tube(face,1,x,y-.030*k,z+.160*k,.056*k,.052*k,x,y-.150*k,z+.225*k,.044*k,.044*k,x,y-.290*k,z+.225*k,.035*k,.035*k,x,y-.375*k,z+.265*k,.028*k,.028*k,x,y-.360*k,z+.330*k,.020*k,.020*k);
            Jaw(skull.g,at(0,-.050,-.010),25);
            Tube(nose,.95,x,y-.078*k,z-.010*k,.062*k*wd,.030*k,x,y-.092*k,z+.080*k,.048*k*wd,.026*k,x,y-.084*k,z+.180*k*n,.034*k*wd,.018*k);
            Tube("#9A3B4D",1,x,y-.066*k,z+.05*k,.030*k,.007*k,x,y-.062*k,z+.165*k*n,.018*k,.005*k);
            if(!bull&&!horse&&!mam)foreach(int s in both)Rod(teeth,at(s*.027,-.074,.160*n),at(s*.028,-.040,.166*n),.0075*k,0,6);
            Sit(skull);
        }
        void Ornaments(double x,double y,double z,double k,string face,bool muzzle,bool helm){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            string horn=a==face?bone:a;
            foreach(int s in both){
                if(Has("bull"))Tube(bone,1,x+s*.095*k,y+.110*k,z-.03*k,.034*k,.034*k,x+s*.205*k,y+.140*k,z-.02*k,.029*k,.029*k,x+s*.285*k,y+.215*k,z+.02*k,.018*k,.018*k,x+s*.275*k,y+.320*k,z+.07*k,.0015*k,.0015*k);
                else if(Has("horn")||Has("claw")&&Is("fiend")){
                    if(!(muzzle&&(Has("reptile")||Is("rex","wyrm"))))Tube(horn,1,x+s*.068*k,y+.115*k,z+.015*k,.029*k,.029*k,x+s*.140*k,y+.205*k,z-.025*k,.024*k,.024*k,x+s*.172*k,y+.310*k,z-.080*k,.015*k,.015*k,x+s*.130*k,y+.400*k,z-.085*k,.0015*k,.0015*k);
                }
                if(Has("elf"))Edge(face,face,at(s*.112,-.012,0),at(s*.255,.075,-.060),new Vector3D(0,.030*k,0),new Vector3D(0,0,.010*k),.28);
                if(Has("ears")&&!muzzle)Tube(helm?c:face,1,x+s*.085*k,y+.120*k,z-.02*k,.034*k,.018*k,x+s*.125*k,y+.215*k,z-.03*k,.024*k,.012*k,x+s*.145*k,y+.300*k,z-.05*k,.002*k,.002*k);
                if(Has("fins"))Sheet(h,a,6,6,(u,v)=>at(s*(.110+.150*u),(.115-.23*v)*(.35+.75*u),-.02-.12*u+.018*Math.Cos(v*14)*u));
                if(Has("feather")&&!Is("drake"))for(int j=0;j<4;j++)Quill(j%2==0?h:a,c,at(s*.095,.10-.03*j,-.03),at(s*(.215-.012*j),.245-.085*j,-.150),.026*k,new Vector3D(0,.3,1));
                if(Has("snake"))for(int j=0;j<4;j++){
                    double t=.35+.52*j;double ex=Math.Sin(t)*.27*s,ey=.09+Math.Cos(t)*.21;
                    Tube(a,1,x+ex*.35*k,y+(.08+ey*.3)*k,z-.03*k,.026*k,.026*k,x+ex*.75*k,y+(ey*.85+.05)*k,z+.02*k,.023*k,.023*k,x+ex*k,y+ey*k,z-.02*k,.020*k,.020*k,x+ex*1.12*k,y+(ey+.03)*k,z+.055*k,.024*k,.019*k,x+ex*1.12*k,y+(ey+.025)*k,z+.10*k,.010*k,.008*k);
                    Egg(gold,x+(ex*1.12+.014)*k,y+(ey+.045)*k,z+.066*k,.006*k,.006*k,.006*k);Egg(gold,x+(ex*1.12-.014)*k,y+(ey+.045)*k,z+.066*k,.006*k,.006*k,.006*k);
                }
            }
            if(Has("chick"))for(int j=-1;j<2;j++)Quill(h,a,at(0,.15,-.01),at(j*.055,.30-.03*Math.Abs(j),-.04),.024*k,new Vector3D(0,0,1));
            if(Has("beard"))for(int j=-3;j<=3;j++)Tube(steel,1,x+.022*j*k,y-.075*k-.004*j*j*k,z+.110*k-.004*j*j*k,.022*k,.018*k,x+.020*j*k,y-.20*k,z+.130*k,.022*k,.018*k,x+.008*j*k,y-(.36-.022*Math.Abs(j))*k,z+.120*k,.002*k,.002*k);
            if(Has("hat")){
                Tube(a,1,x,y+.098*k,z-.01*k,.265*k,.255*k,x,y+.106*k,z-.01*k,.262*k,.252*k,x,y+.118*k,z-.01*k,.16*k,.16*k);
                Tube(c,1,x,y+.110*k,z-.01*k,.146*k,.150*k,x,y+.200*k,z-.02*k,.112*k,.115*k,x-.012*k,y+.315*k,z-.050*k,.070*k,.072*k,x-.055*k,y+.415*k,z-.105*k,.036*k,.036*k,x-.130*k,y+.445*k,z-.165*k,.003*k,.003*k);
                Tube(h,1,x,y+.128*k,z-.012*k,.146*k,.150*k,x,y+.158*k,z-.014*k,.136*k,.140*k);Badge(x,y+.142*k,z+.138*k,.022*k);
            }
            if(Has("triple"))Eye(x,y+.082*k,z+.128*k,.022*k,h);
            if(Has("crown")||Has("turban")){
                if(Has("turban"))for(int j=0;j<4;j++)Tube(j%2==0?a:h,1,x-.13*k,y+(.09+.03*j)*k,z+.03*k,.028*k,.030*k,x,y+(.12+.03*j)*k,z+(.135-.02*j)*k,.032*k,.032*k,x+.13*k,y+(.09+.03*j)*k,z+.03*k,.028*k,.030*k);
                else{
                    Tube(gold,1,x,y+.098*k,z-.01*k,.148*k,.158*k,x,y+.128*k,z-.01*k,.150*k,.160*k);
                    for(int j=0;j<9;j++){double t=j*.698;Edge(j%2==0?gold:a,brass,at(.147*Math.Sin(t),.118,.157*Math.Cos(t)-.01),at(.172*Math.Sin(t),.215+(j==0?.075:j%2==0?.025:0),.180*Math.Cos(t)-.01),new Vector3D(Math.Cos(t),0,-Math.Sin(t))*.026*k,new Vector3D(Math.Sin(t),0,Math.Cos(t))*.007*k,.25);}
                    Egg(h,x,y+.118*k,z+.153*k,.017*k,.020*k,.010*k);
                }
            }
            if(Has("crest"))for(int j=0;j<6;j++){double t=j/5.0;Edge(h,a,at(0,.165-.02*t,.105-.23*t),at(0,.34-.10*t,.02-.31*t),new Vector3D(0,.012*k,.034*k),new Vector3D(.010*k,0,0),.35);}
            if(Has("visor"))foreach(int s in both){Tube(a,1,x+s*.052*k,y+.055*k,z+.120*k,.047*k,.040*k,x+s*.052*k,y+.055*k,z+.152*k,.043*k,.036*k);Egg(glow,x+s*.052*k,y+.055*k,z+.166*k,.033*k,.026*k,.010*k);}
            if(Has("band"))Tube(a,1,x,y+.062*k,z-.006*k,.142*k,.156*k,x,y+.092*k,z-.008*k,.142*k,.156*k);
            if(Has("flower"))Flower(x-.120*k,y+.105*k,z+.085*k,k*.42);
        }
        void Rider(double y,double z){
            var seat=Here();Bone(seat.g,P(0,y,z),new Vector3D(1,0,0),1.4,-12,20,-16,46);
            Tube(a,.9,0,y-.02,z,.060,.055,0,y+.09,z,.070,.052,0,y+.16,z,.050,.040);
            Egg(h,0,y+.225,z+.006,.046,.056,.052);Egg(ink,0,y+.215,z+.040,.034,.018,.018);
            Edge(gold,brass,P(0,y+.26,z+.04),P(0,y+.355,z-.05),new Vector3D(.012,0,0),new Vector3D(0,.006,.01),.4);
            foreach(int s in both){
                Tube(ink,1,.040*s,y+.005,z,.036,.040,.105*s,y-.035,z+.055,.030,.032,.115*s,y-.130,z+.020,.020,.022);
                Tube(a,.9,.070*s,y+.140,z,.030,.030,.115*s,y+.075,z+.015,.022,.022,.095*s,y+.060,z+.085,.018,.018);
                Egg(gold,.080*s,y+.150,z,.036,.028,.034);
            }
            Tube(steel,1,.095,y+.050,z+.03,.030,.030,.080,y+.095,z+.14,.026,.026,.030,y+.215,z+.44,.002,.002);
            Sit(seat);
        }
        void Animal(){
            if(Is("fish")){Shark();return;}
            if(Is("bird")){Raptor();return;}
            if(Is("rex")){Theropod();return;}
            bool horse=Has("horse"),mam=Has("mammoth"),rep=Has("reptile")||Has("shell"),sphinx=Has("sphinx");
            double H=horse?.40:mam?.34:rep?.185:.30,g=(mam?1.45:rep?1.08:horse?.98:1)*bulk;
            // Haunch, loin, ribcage and chest with a clear tuck.
            Bone(root,P(0,H,0),new Vector3D(1,.25,0),.7,6,-7,-7,10);var core=Here();
            Tube(c,1,0,H+.030,-.300,.060*g,.066*g,0,H+.050,-.235,.105*g,.118*g,0,H+.032,-.100,.092*g,.098*g,0,H+.038,.040,.112*g,.132*g,0,H+.062,.150,.104*g,.128*g,0,H+.100,.225,.066*g,.082*g);
            if(!rep&&!mam)for(int j=0;j<9;j++)Quill(a,h,P((j%3-1)*.040*g,H+.01+.025*(j/3),.235),P((j%3-1)*.052*g,H-.085+.030*(j/3),.262+.012*(j%2)),.030*g,new Vector3D(0,.2,1));
            if(Has("stripe"))for(int j=0;j<6;j++)foreach(int s in both)Tube(h==c?ink:h,1,.012*s,H+.158*g-.004*j,.10-.066*j,.010,.013,.070*g*s,H+.115*g,.095-.066*j,.0085,.013,.104*g*s,H+.040,.09-.066*j,.002,.003);
            if(Has("spike")||Has("wolf")||Has("rock")||rep)for(int j=0;j<8;j++)Edge(a,h,P(0,H+.125*g+.020*Math.Sin(j*.5),.15-.058*j),P(0,H+.215*g+.030*Math.Sin(j*.45),.095-.062*j),new Vector3D(0,0,.026),new Vector3D(.009,0,0),.25);
            if(Has("shell")||Has("armor"))for(int j=0;j<5;j++)Tube(a,.9,0,H+.075,-.235+.088*j,(.108+.022*Math.Sin(j*.8))*g,(.112+.022*Math.Sin(j*.8))*g,0,H+.082,-.165+.088*j,(.118+.022*Math.Sin(j*.8))*g,(.122+.020*Math.Sin(j*.8))*g);
            if(Has("wing"))Wings(core.g,H+.13,.02,.95);
            if(Has("rider")){Sit(core);Rider(H+.150*g,-.02);}
            Sit(core);if(Has("cannon"))ShoulderGun(0,H+.23*g,0);
            Body();
            foreach(int s in both)for(int f=0;f<2;f++){
                bool front=f==0;double stride=s*(front?1:-1),z=front?.150:-.225,lx=(rep?.150:.080)*g,step=.028*stride;
                Bone(root,P(lx*.85*s,H+.03,z),new Vector3D(1,0,0),.5*stride,front?14:-9,front?-34-9*s:26+6*s,7,30);var upper=Here();
                double r=front?1:1.18;
                if(front)Tube(c,1,lx*.72*s,H+.065,z-.005,.046*g,.066*g,lx*s,H*.90,z-.018,.047*g,.058*g,lx*1.05*s,H*.60,z-.040+step*.4,.030*g,.034*g);
                else Tube(c,1,lx*.70*s,H+.060,z-.010,.050*g,.078*g,lx*s,H*.92,z+.020,.056*g,.078*g,lx*1.08*s,H*.62,z+.055+step*.4,.033*g,.038*g);
                double kz=front?z-.040+step*.4:z+.055+step*.4;
                Bone(upper.g,P(lx*1.06*s,H*.60,kz),new Vector3D(1,0,0),-.4*stride,front?-18:10,front?28:-24,-6,-26);
                double ho=front?z+.010+step*.8:z-.062+step*.8;
                Tube(c,1,lx*1.06*s,H*.61,kz,.029*g*r,.033*g*r,lx*1.08*s,H*.34,ho,.021*g*r,.024*g*r,lx*1.08*s,H*.12+.012,z+.004+step,.019*g*r,.021*g*r,lx*1.08*s,.026,z+.016+step,.030*g,.022*g);
                if(horse||mam)Tube(ink,.9,lx*1.08*s,.004,z+.020+step,(mam?.050:.036)*g,(mam?.050:.040)*g,lx*1.08*s,(mam?.030:.046),z+.014+step,(mam?.044:.026)*g,(mam?.044:.028)*g);
                else Claws(lx*1.08*s,.020,z+.018+step,.86*g,Has("wolf")||rep?bone:a,s);
                if(horse)for(int j=0;j<4;j++)Quill(a,h,P(lx*1.08*s,.12,z+step),P((lx*1.08+.02*(j-1.5))*s,.040,z-.045+step),.016,new Vector3D(0,0,-1));
            }
            Bone(root,P(0,H+.06,-.285),new Vector3D(.35,1,0),11,-14,26,-10,-18,.9);
            if(rep)Tube(c,1,0,H+.045,-.270,.078*g,.080*g,.03,H-.02,-.40,.056*g,.056*g,.11,H*.45,-.50,.036,.036,.21,.06,-.53,.020,.020,.30,.07,-.47,.003,.003);
            else if(horse||mam){Tube(c,1,0,H+.09,-.285,.020,.020,0,H+.06,-.345,.016,.016);for(int j=0;j<9;j++)Quill(j%2==0?a:h,h,P((j-4)*.004,H+.075,-.340),P((j-4)*.016,H-.17-.02*(j%3),-.40-.012*(j%2)),mam?.012:.024,new Vector3D(0,.2,-1));}
            else{
                bool bushy=Has("wolf")||Has("mane");
                Tube(c,1,0,H+.07,-.280,.030,.030,.04,H+.05,-.38,bushy?.046:.022,bushy?.046:.022,.08,H+.15,-.46,bushy?.052:.019,bushy?.052:.019,.09,H+.27,-.46,bushy?.030:.018,bushy?.030:.018,.07,H+.34,-.42,.004,.004);
                if(!bushy)Egg(h,.075,H+.335,-.425,.028,.040,.028);
            }
            foreach(int t in Has("twin")?both:new[]{0}){
                double hy=H+(horse?.40:mam?.17:rep?.13:.235),hz=horse?.36:mam?.31:.335,x=t*.115;
                Bone(core.g,P(x*.3,H+.09,.165),new Vector3D(1,.35+t,0),2.4,-14,22,-17,30,.3+t);
                Tube(c,1,x*.2,H+.085,.150,.086*g,.100*g,x*.6,H+.085+(hy-H)*.45,.225+(horse?.02:.03),(horse?.060:.076)*g,(horse?.082:.080)*g,x,hy-.015,hz-.075,(horse?.048:.066)*g,(horse?.058:.066)*g);
                if(horse)for(int j=0;j<9;j++){double q=j/8.0;Quill(j%2==0?a:h,h,P(x,H+.17+(hy-H-.10)*q,.145+.13*q),P(x+.055*(j%2==0?1:-1),H+.10+(hy-H-.12)*q,.045+.11*q),.030,new Vector3D(1,.3,0));}
                headAt=P(x,hy,hz);
                Head(x,hy,hz,(mam?1.02:sphinx?.74:horse?.80:rep?.84:.86)*Math.Sqrt(g),sphinx?skin:c,!sphinx);headSeat=Here();
                if(Has("gem"))Badge(x,hy+.095,hz+.055,.022);
            }
            if(Has("gem")){Sit(core);Badge(0,H+.115,.282,.034);}
            trunkSeat=core;Body();
        }
        void Theropod(){
            double g=1.1*bulk;person=true;
            Bone(root,P(0,.44,-.06),new Vector3D(1,.22,0),.9,8,-9,-10,12);var rx=RexPose();Rest(P(0,.44,-.06),rx[0],rx[1],0);Drive(P(0,.02,-.05),-9,13,-7);var core=Here();trunkSeat=core;
            Tube(c,1,0,.455,-.270,.058*g,.064*g,0,.470,-.170,.098*g,.114*g,0,.475,-.040,.108*g,.128*g,0,.520,.090,.100*g,.112*g,0,.590,.170,.066*g,.076*g);
            for(int j=0;j<7;j++)Egg(a==c?h:a,0,.385+.017*j,-.085+.040*j,(.070-.004*Math.Abs(j-3))*g,.026,.034);
            for(int j=0;j<8;j++)Edge(h,a,P(0,.565+.012*j,-.22+.052*j),P(0,.640+.014*j+(Has("spike")||Has("fins")?.075:0),-.275+.050*j),new Vector3D(0,0,.026),new Vector3D(.009,0,0),.25);
            if(Has("armor"))for(int j=0;j<4;j++)Tube(a,.85,0,.485+.006*j,-.19+.080*j,(.112+.008*Math.Sin(j))*g,.128*g,0,.492+.006*j,-.125+.080*j,.118*g,.134*g);
            if(Has("wing"))Wings(core.g,.60,-.02,1);
            Sit(core);if(Has("cannon"))ShoulderGun(0,.72,0);
            Bone(core.g,P(0,.455,-.24),YAxis,8,-14,25,-12,-15,.8);
            Tube(c,1,0,.455,-.220,.084*g,.092*g,.02,.415,-.360,.064*g,.068*g,.08,.355,-.470,.044*g,.045*g,.17,.330,-.540,.024*g,.024*g,.26,.375,-.560,.003,.003);
            foreach(int s in both){
                double dz=.045*s;
                Bone(root,P(.085*g*s,.42,-.06),new Vector3D(1,0,0),.5*s,6*s,-20*s,7,30);var thigh=Here();
                Tube(c,1,.070*g*s,.455,-.070,.064*g,.092*g,.108*g*s,.355,-.030+dz*.4,.066*g,.080*g,.112*g*s,.255,.045+dz*.6,.040*g,.044*g);
                Bone(thigh.g,P(.112*g*s,.255,.045+dz*.6),new Vector3D(1,0,0),-.4*s,-8*s,24*s,-7,-26);
                Tube(c,1,.112*g*s,.262,.045+dz*.6,.039*g,.043*g,.114*g*s,.175,-.020+dz*.8,.034*g,.042*g,.114*g*s,.110,-.055+dz,.022*g,.026*g,.114*g*s,.035,-.005+dz,.032*g,.024*g);
                Claws(.114*g*s,.026,0+dz,1.12*g,bone,s);
                bool tool=Has("blade");
                Bone(core.g,P(.085*g*s,.545,.125),new Vector3D(1,.2*s,0),2*s,tool?-62:20,tool?-30:-46,14,24);var arm=Here();
                Tube(c,1,.078*g*s,.555,.120,.030*g,.034*g,.118*g*s,.495,.135,.026*g,.028*g,.122*g*s,.465,.180,.019*g,.020*g,.112*g*s,.480,.225,.016*g,.016*g);
                if(tool){Bone(arm.g,P(.112*g*s,.48,.225),new Vector3D(1,0,0),1,-10,78,-6,10);Hand(s,.112*g*s,.48,.235,c,1,false);Tool(s,.112*g*s,.48,.255);if(s<0)Edge("#E4ECFA",steel,P(-.112*g,.49,.24),P(-.13*g,.55,.60),new Vector3D(0,.034,0),new Vector3D(.009,0,0),.7);}
                else for(int j=-1;j<=1;j+=2)Tube(bone,1,(.112*g+.011*j)*s,.480,.228,.008,.008,(.112*g+.016*j)*s,.462,.268,.001,.001);
            }
            foreach(int t in Has("twin")?both:new[]{0}){
                double x=t*.125;
                Bone(core.g,P(x*.3,.575,.13),new Vector3D(1,.25+t,0),2.6,-20,27,-20,34,.4+t);Rest(P(x*.3,.575,.13),rx[2],rx[3]*(Has("twin")?.3:1),0);
                Tube(c,1,x*.2,.555,.105,.084*g,.092*g,x*.7,.655,.165,.068*g,.072*g,x,.735,.205,.062*g,.062*g);
                headAt=P(x,.775,.26);
                DrakeHead(x,.775,.26,(t==0?1.62:1.28)*Math.Sqrt(g),c,a==c?h:a,h==c?bone:h,gold,false,Has("horn")&&!rexCrown.ContainsKey(figure)?2:0);headSeat=Here();
                if(rexCrown.ContainsKey(figure))Antlers(rexCrown[figure],x,.775,.26,(t==0?1.5:1.2)*Math.Sqrt(g),h==c?bone:h,a==c?h:a);
                Ornaments(x,.785,.245,.92,c,true,false);
            }
            Body();
        }
        void Raptor(){
            double g=bulk;
            Bone(root,P(0,.42,0),new Vector3D(1,.2,0),1.2,-12,14,-13,20);var core=Here();trunkSeat=core;
            Tube(c,1,0,.300,-.170,.050*g,.050*g,0,.360,-.095,.098*g,.092*g,0,.460,-.010,.122*g,.120*g,0,.565,.040,.104*g,.104*g,0,.650,.055,.066*g,.070*g);
            for(int r=0;r<4;r++)for(int j=-2;j<=2;j++)Quill((j+r)%2==0?a:h,h,P((.034*j)*g,.605-.055*r,(.120-.012*j*j)*g),P((.042*j)*g,.525-.055*r,(.140-.015*j*j-.014*r)*g),.028,new Vector3D(j*.15,.2,1));
            Wings(core.g,.570,-.035,1.12);
            Bone(core.g,P(0,.33,-.14),new Vector3D(1,.6,0),6,-10,20,-9,22,.8);
            for(int j=-3;j<=3;j++){Quill(j%2==0?c:h,a,P(.008*j,.33,-.14),P(.062*j,.130+.012*Math.Abs(j),-.36),.036,new Vector3D(0,1,-.4));Quill(a,h,P(.008*j,.335,-.13),P(.040*j,.230,-.25),.030,new Vector3D(0,1,-.4));}
            foreach(int s in both){
                Bone(root,P(.055*s,.34,-.02),new Vector3D(1,0,0),.5*s,16,-46,12,30);
                Tube(c,1,.048*s,.370,-.020,.050*g,.058*g,.068*s,.285,.005,.042*g,.050*g,.074*s,.205,-.005,.018,.020);
                Tube(gold,1,.074*s,.215,-.005,.016,.017,.076*s,.120,-.025,.012,.013,.076*s,.040,.004,.016,.015);
                string old=c;c=gold;Claws(.076*s,.022,.004,.92,ink,s);c=old;
                Tube(gold,1,.076*s,.028,0,.011,.011,.076*s,.018,-.055,.008,.008,.076*s,.004,-.075,.001,.001);
            }
            Bone(core.g,P(0,.640,.05),new Vector3D(1,.35,0),2.8,-17,26,-19,34,.4);
            Tube(c,1,0,.625,.045,.074*g,.078*g,0,.715,.065,.060*g,.062*g,0,.780,.085,.052,.054);
            double y=.805,z=.098;headAt=P(0,y,z);
            if(Has("skull"))Tube(bone,1,0,y-.035,z-.02,.052,.060,0,y+.02,z-.01,.068,.078,0,y+.07,z-.02,.034,.040);
            else Tube(c,1,0,y-.050,z-.02,.056,.062,0,y+.010,z-.008,.070,.080,0,y+.060,z-.018,.044,.052);
            Tube(gold,.9,0,y+.004,z+.050,.032,.034,0,y,z+.105,.022,.027,0,y-.018,z+.145,.012,.018,0,y-.052,z+.158,.001,.002);
            foreach(int s in both){
                Egg(ink,.050*s,y+.016,z+.040,.018,.017,.018);Egg(gold,.054*s,y+.016,z+.045,.013,.012,.014);Egg(ink,.061*s,y+.016,z+.053,.0055,.006,.006);
                Tube(c,1,.024*s,y+.030,z+.070,.008,.008,.055*s,y+.036,z+.040,.011,.009,.070*s,y+.024,z,.007,.007);
            }
            for(int j=0;j<(Has("crest")||Has("crown")||Has("feather")||Has("chick")?7:4);j++)Quill(j%2==0?h:a,c,P(0,y+.055-.006*j,z-.03-.006*j),P((j%2==0?.018:-.018),y+.175-.040*j,z-.125-.012*j),.024,new Vector3D(1,.2,0));
            if(Has("gem"))Badge(0,y+.058,z+.045,.017);
            Bone(part,P(0,y-.020,z+.03),new Vector3D(1,0,0),1,16,24,14,8);
            Tube(gold,.9,0,y-.026,z+.045,.025,.012,0,y-.026,z+.105,.015,.009,0,y-.028,z+.125,.003,.003);
            Body();
        }
        void Shark(){
            Bone(root,P(0,.45,0),new Vector3D(.3,1,0),4,-13,16,-14,40);var core=Here();trunkSeat=core;
            double g=bulk;
            Tube(c,1,0,.450,-.300,.030*g,.045*g,0,.455,-.180,.074*g,.090*g,0,.460,-.020,.112*g,.130*g,0,.465,.140,.108*g,.120*g,0,.470,.270,.074*g,.078*g,0,.468,.350,.030*g,.034*g);
            Tube(bone,1,0,.395,-.200,.045*g,.040*g,0,.380,-.020,.080*g,.062*g,0,.392,.140,.078*g,.058*g,0,.415,.235,.050*g,.036*g);
            Sheet(a,c,8,6,(u,v)=>P(.010*(1-v),.565+.200*v,.035-.125*u*(1-.45*v)-.115*v),.010);
            foreach(int s in both){
                Bone(core.g,P(.085*g*s,.42,.09),new Vector3D(.2,.2,1),s*7,s*-12,s*20,s*8,s*-28,.4);
                Sheet(a,c,8,6,(u,v)=>P((.080*g+.265*v)*s,.415-.135*v,.125-.125*u*(1-.5*v)-.130*v),.009);Sit(core);
                for(int j=0;j<4;j++)Tube(ink,1,.101*g*s,.505,.110-.026*j,.003,.004,.110*g*s,.455,.104-.026*j,.003,.004,.096*g*s,.410,.110-.026*j,.002,.003);
                Egg(ink,.074*g*s,.500,.245,.015,.016,.017);Egg(gold,.079*g*s,.503,.250,.010,.010,.012);
                for(int j=0;j<6;j++)Rod(teeth,P((.066-.007*j)*g*s,.432,.225+.018*j),P((.063-.007*j)*g*s,.404,.227+.018*j),.0085,0,6);
            }
            Bone(core.g,P(0,.40,.12),new Vector3D(1,0,0),1.6,14,24,12,8);
            Tube(bone,1,0,.385,.115,.062*g,.028*g,0,.372,.210,.048*g,.020*g,0,.380,.285,.022*g,.012*g);
            foreach(int s in both)for(int j=0;j<5;j++)Rod(teeth,P((.052-.007*j)*g*s,.390,.205+.018*j),P((.052-.007*j)*g*s,.414,.207+.018*j),.0075,0,6);
            Bone(core.g,P(0,.45,-.27),YAxis,13,-22,34,-14,24,1);
            Tube(c,1,0,.450,-.270,.030*g,.045*g,0,.450,-.360,.014,.030);
            foreach(int v in both)Sheet(a,c,8,6,(u,w)=>P(.006*(1-w),.450+v*(.018+(v>0?.215:.150)*w),-.335-.095*u*(1-.55*w)-.115*w),.009);
            if(Has("feeler")){Sit(core);foreach(int s in both)Tube(h,1,.045*s,.43,.31,.010,.010,.10*s,.36,.38,.007,.007,.13*s,.27,.36,.002,.002);}
            headAt=P(0,.45,.30);Body();
            for(int j=0;j<3;j++){Bone(root,P(0,.05,0),YAxis,0,20,60,0,40);Tube(j==0?bone:"#7FC9E8",1,.0,.02+.025*j,-.21+.015*j,.022,.020,.17,.05+.02*j,-.05,.026,.024,.12,.035+.025*j,.15,.024,.022,-.10,.06+.02*j,.17,.024,.022,-.18,.03+.025*j,-.02,.020,.018);}
            Body();
        }
        void Coil(){
            bool worm=Is("worm");string scute=a==c?h:a;
            var v=new List<double>();int n=20;double g=bulk*(worm?1.12:1);
            for(int i=0;i<=n;i++){double t=i/(double)n,q=t*8.6+2.2,r=.275*(1-.62*t);v.AddRange(new[]{r*Math.Sin(q),.055+.235*t*t+.05*t,r*Math.Cos(q)-.03,(.028+.066*Math.Sin(Math.Min(1.57,t*2.2)))*g,(.026+.060*Math.Sin(Math.Min(1.57,t*2.2)))*g});}
            Tube(c,1,v.ToArray());
            for(int i=3;i<n;i+=worm?2:1){int o=5*i;double w=v[o+3];if(worm)Tube(scute,1,v[o]-.001,v[o+1]-.008,v[o+2],w*1.04,w*1.04,v[o]+.001,v[o+1]+.008,v[o+2],w*1.04,w*1.04);else Edge(h,scute,P(v[o],v[o+1]+w*.72,v[o+2]),P(v[o]*1.12,v[o+1]+w*1.7,v[o+2]*1.12-.02),new Vector3D(.012,0,.014),new Vector3D(.005,.002,-.005),.25);}
            double bx=v[5*n],by=v[5*n+1],bz=v[5*n+2];
            foreach(int s in Has("twin")?both:new[]{0}){
                double x=s*.150;
                Bone(root,P(bx,by,bz),new Vector3D(1,.3,.2),3,-24,31,-24,58,s);var neck=Here();trunkSeat=neck;
                Tube(c,1,bx,by-.03,bz,.096*g,.088*g,bx*.6+x*.4,by+.13,bz-.05,.088*g,.082*g,x*.85,.60,-.085,.080*g,.078*g,x,.730,-.015,.070*g,.072*g,x,.800,.050,.060*g,.062*g);
                for(int j=0;j<9;j++){double t=j/8.0;Egg(scute,bx*(1-t)+x*t,by+.02+(.76-by)*t,bz+.045-.075*Math.Sin(t*2.6)+.10*t*t*t,(.066-.018*t)*g,.030,.042);}
                if(!worm)for(int j=0;j<7;j++){double t=j/6.0;Edge(h,scute,P(x*t,.42+.34*t,-.12+.06*t),P(x*t,.48+.35*t,-.20+.06*t),new Vector3D(0,.024,0),new Vector3D(.007,0,0),.25);}
                if(Has("wing"))Wings(neck.g,.60,-.09,1.05);
                Bone(neck.g,P(x,.775,.01),new Vector3D(1,.35,0),2.4,-12,17,-16,30,.6);headAt=P(x,.825,.095);
                if(worm){
                    Tube(c,1,x,.800,.02,.074*g,.076*g,x,.825,.09,.092*g,.094*g,x,.825,.145,.080*g,.082*g);
                    Egg("#5A1830",x,.825,.176,.060,.062,.022);
                    var mouthRing=Here();
                    for(int j=0;j<12;j++){double t=j*.5236;
                        Jaw(mouthRing.g,P(x+.060*Math.Cos(t),.825+.062*Math.Sin(t),.172),31,new Vector3D(-Math.Sin(t),Math.Cos(t),0));
                        Rod(teeth,P(x+.060*Math.Cos(t),.825+.062*Math.Sin(t),.172),P(x+.032*Math.Cos(t),.825+.034*Math.Sin(t),.205),.011,0,6);Sit(mouthRing);}
                    foreach(int q in both)for(int j=0;j<2;j++){Egg(ink,x+q*(.062+.016*j),.880-.030*j,.115-.03*j,.015,.016,.015);Egg(glow,x+q*(.068+.016*j),.883-.030*j,.122-.03*j,.009,.009,.009);}
                }else DrakeHead(x,.825,.095,1.32,c,scute,h==c?bone:h,gold,false,Has("horn")?3:Has("jaw")?1:2);
                headSeat=Here();
                if(Has("fins")||Has("feeler"))foreach(int q in both){
                    if(Has("fins"))Sheet(h,a,7,7,(u,w)=>P(x+q*(.066+.155*u),.830+(.095-.20*w)*(.35+.8*u),.055-.13*u+.014*Math.Cos(w*15)*u));
                    else Tube(h,1,x+q*.034,.905,.09,.010,.010,x+q*.075,.985,.12,.007,.007,x+q*.13,1.02,.16,.012,.012);
                }
                if(Has("leaf"))for(int j=0;j<6;j++){double t=j*1.047;Quill(h,c,P(x+.04*Math.Cos(t),.885,.05+.04*Math.Sin(t)),P(x+.15*Math.Cos(t),.955,.05+.13*Math.Sin(t)),.034,YAxis);}
                if(Has("thunder"))for(int j=0;j<4;j++)foreach(int q in both)Edge(gold,h,P(q*.07,.45+.09*j,-.08),P(q*(.20-.02*j),.53+.095*j,-.14),new Vector3D(0,.020,0),new Vector3D(0,0,.008),.3);
            }
            Body();
        }
        void Insect(){
            if(swarm.ContainsKey(figure)){Swarm(figure);return;}
            double g=1.5*bulk;bool spider=Has("spider");string shell=Has("shell")||Has("beetle")||spider?a:c;
            Bone(root,P(0,.33,-.04),new Vector3D(1,.3,0),1.8,-9,12,-10,22);var core=Here();trunkSeat=core;
            // Abdomen, thorax and a hinged head read as three clear masses.
            if(spider)Tube(shell,1,0,.360,-.330,.060,.060,0,.400,-.240,.150*g,.130*g,0,.375,-.110,.110*g,.095*g);
            else Tube(c,1,0,.300,-.440,.014,.014,0,.325,-.350,.066*g,.064*g,0,.345,-.210,.108*g,.098*g,0,.350,-.090,.078*g,.074*g);
            for(int j=0;j<6;j++)Tube(Has("bee")?ink:h,1,0,.318+.007*j,-.340+.042*j,(.074+.020*Math.Sin(j*.55)*1.6)*g,(.068+.018*Math.Sin(j*.55)*1.6)*g,0,.320+.007*j,-.326+.042*j,(.075+.020*Math.Sin(j*.55)*1.6)*g,(.069+.018*Math.Sin(j*.55)*1.6)*g);
            if(Has("bee"))Tube(ink,1,0,.285,-.415,.014,.014,0,.265,-.50,.001,.001);
            Tube(c,1,0,.350,-.110,.070*g,.066*g,0,.370,-.020,.098*g,.094*g,0,.370,.070,.066*g,.068*g);
            if((Has("shell")||Has("beetle"))&&!spider)foreach(int s in both)Sheet(shell,h,8,8,(u,v)=>P(s*(.004+.128*g*Math.Sin(u*1.75)*Math.Sin(Math.PI*Math.Min(1,.22+.70*v))),.368+.092*g*Math.Cos(u*1.6)*Math.Sin(Math.PI*Math.Min(1,.24+.68*v)),.035-.40*v),.012);
            if(Has("wing"))Wings(core.g,.440,-.035,1);
            Sit(core);if(Has("cannon"))ShoulderGun(0,.56,-.03);
            int pairs=spider?4:3;
            foreach(int s in both)for(int j=0;j<pairs;j++){
                double z=(spider?.055:.050)-.055*j,fan=(j-(pairs-1)*.5)*-.20;bool rear=Has("flea")&&j==pairs-1;
                Bone(root,P(.07*s,.345,z),new Vector3D(.25,1,.35*s),1.6*(j%2==0?1:-1),(j==0?-16:4)*s,(j==0?24:-9)*s,5*s,s*28,j);
                Tube(h,1,.060*s,.345,z,.028,.028,.150*s,rear?.60:.455,z+fan*.36,.017,.017);
                Tube(h,1,.150*s,rear?.60:.455,z+fan*.36,.018,.018,.215*s,.225,z+fan*.70,.017,.017);
                Tube(a==c?ink:a,1,.215*s,.230,z+fan*.70,.0175,.0175,.240*s,.075,z+fan*.84,.011,.011,.255*s,.006,z+fan*.92,.003,.003);
                Egg(h,.150*s,rear?.60:.455,z+fan*.36,.022,.022,.022);
            }
            if(Has("blade")||Has("claw")||Has("star"))foreach(int s in both){
                Bone(core.g,P(.07*s,.39,.07),new Vector3D(1,.35*s,0),2*s,-48,26,10,18);
                Tube(c,1,.066*s,.390,.065,.024,.024,.150*s,.450,.130,.022,.022,.140*s,.430,.210,.018,.018);
                if(Has("claw")||!Has("blade")){Tube(h,1,.140*s,.43,.21,.030,.026,.150*s,.450,.285,.022,.018,.115*s,.455,.340,.001,.001);Tube(h,1,.135*s,.415,.22,.018,.016,.120*s,.395,.29,.012,.012,.112*s,.420,.335,.001,.001);}
                else Edge("#E4ECFA",steel,P(.140*s,.43,.21),P(.115*s,.64,.40),new Vector3D(0,-.026,.026),new Vector3D(.008,0,0),.6);
            }
            Bone(core.g,P(0,.365,.075),new Vector3D(1,.3,0),2.4,-10,17,-15,24,.5);headSeat=Here();
            double y=.385,q0=.155;headAt=P(0,y,q0);
            Tube(c,1,0,y-.005,q0-.055,.046,.044,0,y+.005,q0-.010,.074,.064,0,y-.010,q0+.045,.050,.044,0,y-.025,q0+.070,.026,.022);
            foreach(int s in both){
                Egg(ink,.058*s,y+.022,q0+.010,.032,.036,.036);Egg(Has("bee")?"#7A1F2E":h==c?gold:h,.064*s,y+.026,q0+.014,.027,.031,.031);Egg(bone,.076*s,y+.042,q0+.030,.007,.007,.007);
                Tube(a==c?h:a,1,.026*s,y-.036,q0+.050,.013,.013,.052*s,y-.050,q0+.090,.011,.011,.020*s,y-.055,q0+.130,.001,.001);
                if(!spider)Tube(ink,1,.026*s,y+.055,q0+.030,.008,.008,.055*s,y+.135,q0+.075,.006,.006,.110*s,y+.175,q0+.135,.004,.004);
                if(Has("feeler")||Has("moth"))for(int j=0;j<6;j++){double t=j/5.0;Quill(h,a,P((.045+.055*t)*s,y+.11+.06*t,q0+.06+.06*t),P((.085+.065*t)*s,y+.105+.07*t,q0+.05+.075*t),.008,new Vector3D(0,1,0));}
                if(spider)for(int j=0;j<2;j++)Egg(glow,.022*s+.012*s*j,y+.052-.014*j,q0+.034+.008*j,.009,.009,.009);
            }
            if(Has("beetle"))Tube(h,1,0,y+.03,q0+.030,.027,.027,0,y+.120,q0+.110,.021,.021,0,y+.245,q0+.150,.014,.014,0,y+.325,q0+.105,.002,.002);
            if(Has("horn"))foreach(int s in both)Tube(h,1,.03*s,y+.05,q0+.02,.018,.018,.08*s,y+.14,q0+.05,.012,.012,.06*s,y+.22,q0+.12,.001,.001);
            Body();
        }
        // Round familiars keep a fur or leaf body with visible paws.
        void Puffball(){
            double g=1.04*bulk;
            Bone(root,P(0,.30,0),new Vector3D(1,.3,0),2.2,-12,17,-14,30);var core=Here();trunkSeat=core;
            Egg(c,0,.38,0,.225*g,.225*g,.205*g);
            for(int r=0;r<6;r++)for(int j=0;j<17;j++){
                double t=(j+.5*(r%2))*Math.PI*2/17,p=.28+.45*r,sp=Math.Sin(p),cp=Math.Cos(p),x=Math.Sin(t)*sp,z=Math.Cos(t)*sp;
                if(z>.55&&cp>-.35&&cp<.70)continue;
                var n=new Vector3D(x,cp,z);var from=P(0,.38,0)+new Vector3D(x*.195*g,cp*.195*g,z*.178*g);
                var tip=from+n*(.082*g)+new Vector3D(x*.02,-.075*g,z*.02);
                Quill((r+j)%3==0?a:Has("leaf")?h:c,h,from,tip,(Has("leaf")?.044:.034)*g,n);
            }
            foreach(int s in both){
                Bone(core.g,P(.15*s,.33,.09),new Vector3D(1,.2*s,0),3*s,24,-58,14,24,s);
                Tube(c,1,.150*s,.330,.090,.038,.038,.200*s,.290,.150,.032,.032,.185*s,.280,.205,.026,.026);
                for(int j=-1;j<=1;j++)Tube(bone,1,.185*s+.018*j,.280,.215,.009,.009,.185*s+.024*j,.250,.268,.001,.001);
                Body();Tube(h,1,.095*s,.135,-.02,.044,.044,.100*s,.065,.035,.050,.040,.105*s,.035,.110,.044,.026);
                for(int j=-1;j<=1;j++)Tube(bone,1,.105*s+.026*j,.026,.135,.010,.010,.105*s+.030*j,.010,.178,.001,.001);
            }
            Sit(core);
            foreach(int s in both){Eye(.074*s,.430,.172*g,.046,gold);Tube(c,1,.018*s,.462,.208*g,.014,.012,.075*s,.492,.200*g,.017,.013,.135*s,.470,.150*g,.012,.012);}
            if(Has("triple"))Eye(0,.515,.150*g,.030,h);
            Tube(ink,1,-.075,.345,.190*g,.008,.010,0,.325,.212*g,.010,.013,.075,.345,.190*g,.008,.010);
            for(int j=-2;j<=2;j++)Rod(teeth,P(.026*j,.340-.002*j*j,.205*g),P(.026*j,.312,.215*g),.009,0,6);
            if(Has("horn")||Has("spike"))foreach(int s in both)Tube(bone,1,.09*s,.555,.02,.024,.024,.14*s,.64,.01,.014,.014,.13*s,.70,.03,.001,.001);
            if(Has("wing"))Wings(core.g,.47,-.08,.86);
            headAt=P(0,.42,.15);headSeat=core;
            foreach(int s in both){Sit(core);if(s>0)Tool(1,.185,.28,.225);}
            Body();
        }
        // Card traits stay readable on the table: tunnellers break through rubble
        // and wingless flyers ride a glowing updraft.
        // Films leave the rubble out: a pouncing tunneller must not carry its ground along.
        public static bool bare;
        void TraitBase(int id){
            int[] v;if(!vitals.TryGetValue(id,out v)||v[4]==0)return;
            if(bare&&v[4]==2)return;
            Body();
            if(v[4]==2){
                var rnd=new Random(id*7);
                for(int j=0;j<15;j++){double t=j*.4189+rnd.NextDouble()*.2,r=.235+.055*rnd.NextDouble(),q=.022+.026*rnd.NextDouble();Tube(j%3==0?"#8C7458":"#5E4C3E",.55,r*Math.Sin(t),q*.3,r*Math.Cos(t),q*1.3,q*1.2,r*Math.Sin(t)*.97,q*1.6,r*Math.Cos(t)*.97,q*.8,q*.7);}
            }else if(spec!=null&&!Has("wing")&&!Has("moth")&&!Has("jet")&&!Is("drake","bird")){
                Bone(root,P(0,0,0),YAxis,25,50,120,30,60);
                for(int j=0;j<3;j++){double o=j*2.094;var l=new List<double>();for(int i=0;i<=8;i++){double t=i/8.0,r=.16+.10*t;l.AddRange(new[]{r*Math.Sin(o+t*2.4),-.11+.10*t,r*Math.Cos(o+t*2.4),.012*Math.Sin(t*2.9)+.002,.012*Math.Sin(t*2.9)+.002});}Tube(glow,1,l.ToArray());}
                Body();
            }
        }
    }
}
