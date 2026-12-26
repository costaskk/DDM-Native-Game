using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Knights and heroes. Every die has its own proportions, helm, armour, weapon and
// feature. Original designs from type, traits and stats, not the printed characters.
partial class Studio {
    sealed partial class Carving {
        // Leg length, torso width, limb thickness, head size | chest | helm | shoulders | hips | boots | weapon | features | metal, cloth, trim
        static readonly Dictionary<int,string> champions=new Dictionary<int,string>{
            {14,"1.06 .98 .92 .66|lames|brazier|flare|tabard|greave|falchion|embers|3F3844,D9582A,F2C879"},
            {38,"1.12 .86 .78 .64|scale|circlet|leaf|kilt|boot|leafblade|braid quiver|B98A5A,6E3F33,EDE3CB"},
            {40,"0.86 1.10 1.08 .78|lames|bull|fur|kilt|boot|gladius|buckler|2F736C,A8573A,E8B64A"},
            {107,"0.98 1.04 .94 .66|lames|kasa|sode|hakama|sandal|katana|sheath|5E3450,D9CDB4,D0503C"},
            {131,"1.08 .92 .86 .66|plate|sallet|half|coat|greave|hooked|swords torn|5A6674,3A4636,9BC84A"},
            {141,"1.10 .96 .90 .64|plate|wingcap|tiered|tassets|greave|sabre|plumes|AEBBCB,A8396A,EFCB62"},
            {185,"1.02 .96 .92 .68|harness|halfmask|single|sash|greave|pair|scarf|2A7F90,D9572B,F0DEB8"},
            {215,"1.08 .88 .84 .66|scale|beak|tiered|none|talon|none|plumes tailfan|D08A34,5A3370,F5E8CF"},
            {216,"1.06 .84 .80 .66|lames|flamehair|flare|petals|greave|none|firefists|34506A,A3392E,FFB44A"},
            {218,"1.00 1.12 1.06 .62|plate|crescent|blades|tassets|sabaton|armblades|bladewings|73859A,7C2E3B,DCE7F0"},
            {219,"1.04 1.06 1.02 .64|scale|drake|skulls|loin|talon|none|webwings tail|8A3F2E,37456A,E6CFA0"},
            {220,"0.90 1.38 1.42 .60|barrel|dome|coils|tassets|sabaton|none|core bigfists|2B5F75,2A2E3E,E0A83E"},
            {235,"0.92 1.16 1.10 .72|lames|topknot|sode|hakama|sandal|jutte|rope|2C4D74,D8C9A2,B23A34"},
            {256,"1.08 .92 .88 .64|core|finvisor|tiered|none|greave|none|arcs|7B3C93,2B2742,C6EE52"},
            {257,"0.96 1.00 .94 .74|scale|dive|round|none|flipper|none|tank halfcape|D9705A,2F6F78,C4EFE6"},
            {276,"0.98 1.26 1.22 .62|plate|close|spikes|tassets|sabaton|cleaver|halfcape|8A3B2E,2F5A50,E6D8BC"},
            {290,"0.88 1.30 1.28 .72|barrel|bucket|round|kilt|sabaton|gladius|chains bigfists|B5823F,3C4F46,EADBB4"},
            {299,"0.98 1.16 1.08 .64|patch|patch|single|none|sabaton|none|bigfist exhaust scarf|C2692F,566270,93D6CA"},
            {321,"0.90 1.18 1.10 .66|plate|sallet|round|tassets|sabaton|spatha|towershield|567F50,8A3034,DCC68C"},
            {326,"1.18 .82 .76 .60|harness|sprint|fins|none|runner|dagger|scarf jets|DDE2E7,2B3A55,E1463F"},
            {337,"1.12 .82 .76 .64|plate|bud|petal|petals|greave|rapier|roses|6B9A7A,DB8FA0,5C3452"},
            {351,"1.00 1.00 .94 .66|coat|runic|flare|coat|boot|crystal|kite runes|3F80A0,EFE6D2,DE9440"},
            {354,"1.10 .98 .90 .64|plate|witch|upturn|coat|greave|starblade|halfcape orbit|A23C3C,2E2A44,EFD084"},
            {362,"1.06 1.06 .98 .70|ribs|hornskull|skulls|torn|talon|notched|cape|56634A,2F2A33,C85A34"}
        };
        readonly HashSet<string> fabric=new HashSet<string>();
        const string leather="#5B4131",weave="#2B2D3A";
        string cd,ad,hd;double rise,stride=1;
        static string Dim(string color,double f){
            var q=Col(color);Func<byte,int> k=v=>(int)Math.Max(0,Math.Min(255,v*f));
            return "#"+k(q.R).ToString("X2")+k(q.G).ToString("X2")+k(q.B).ToString("X2");
        }
        static readonly Vector3D Y1=new Vector3D(0,1,0);
        Model3DGroup Placed(Transform3D at){var g=Group();g.Transform=at;root.Children.Add(g);return g;}
        void Champion(int id){
            var row=champions[id].Split('|');var n=row[0].Split(' ').Select(q=>double.Parse(q,System.Globalization.CultureInfo.InvariantCulture)).ToArray();
            var hue=row[8].Split(',');c="#"+hue[0];a="#"+hue[1];h="#"+hue[2];cd=Dim(c,.62);ad=Dim(a,.62);hd=Dim(h,.66);
            foreach(var q in new[]{a,ad,leather,weave,"#241F27"})fabric.Add(q);
            string chest=row[1],helm=row[2],pads=row[3],hips=row[4],boots=row[5],arms=row[6];var extra=row[7].Split(' ');Func<string,bool> with=q=>extra.Contains(q);
            double L=n[0],W=n[1],G=n[2],K=n[3];person=true;stride=L;rise=.49*(L-1);
            PickStance(id,false,false);Plant(W,false);
            var low=Placed(new ScaleTransform3D(L,L,L));
            foreach(int s in both)ChampionLeg(low,s,W,G,boots,hips=="hakama");
            var lift=Placed(new TranslateTransform3D(0,rise,0));In(lift,900);
            Tube(weave,1,0,.455,0,.074*W,.062*W,0,.515,0,.102*W,.078*W,0,.565,0,.090*W,.069*W);
            Hips(lift,hips,W);
            Bone(lift,P(0,.55,0),new Vector3D(.42,1,0),1.1,-24,30,-10,9);Rest(P(0,.55,0),stance.trunk[0],stance.trunk[1],stance.trunk[2]);var trunk=Here();trunkSeat=trunk;chestAt=P(0,.72,.10);
            Chest(chest,W);Sit(trunk);
            foreach(var q in extra){Feature(q,trunk,W,G);Sit(trunk);}
            foreach(int s in both)ChampionArm(trunk.g,s,W,G,chest,pads,arms,with);
            Sit(trunk);
            Tube(helm=="hornskull"?bone:Bare(chest)||Open(helm)?skin:weave,1,0,.810,0,.042,.042,0,.890,.012,.037,.038);
            Bone(trunk.g,P(0,.855,0),new Vector3D(1,.45,0),1.8,-9,9,-17,26,.5);Rest(P(0,.855,0),stance.head[0],stance.head[1],stance.head[2]);
            headAt=P(0,.915+.10*K,.016);headSeat=Here();Headgear(helm,0,headAt.Y,headAt.Z,K);
            if(with("tail")){
                In(lift,901);Bone(lift,P(0,.52,-.06),YAxis,9,-18,32,-10,18,.9);
                Tube(c,1,0,.52,-.05,.052,.050,.03,.42,-.17,.042,.042,.13,.30,-.27,.032,.032,.26,.27,-.27,.022,.022,.34,.36,-.20,.012,.012);
                Edge(h,hd,P(.335,.35,-.205),P(.385,.47,-.150),new Vector3D(.036,0,.01),new Vector3D(0,.004,.012),.35);
            }
            Body();
        }
        // Surface of revolution without rounded ends, for brims, rims and cones.
        void Turned(string outer,string inner,double x,double y,double z,double k,double thick,params double[] v){
            int n=v.Length/3;
            Sheet(outer,inner,(n-1)*3,24,(u,t)=>{double q=t*(n-1);int i=Math.Min(n-2,(int)q);q-=i;double Y=v[3*i]+(v[3*i+3]-v[3*i])*q,rx=v[3*i+1]+(v[3*i+4]-v[3*i+1])*q,rz=v[3*i+2]+(v[3*i+5]-v[3*i+2])*q;return P(x+k*rx*Math.Sin(-u*6.28319),y+k*Y,z+k*rz*Math.Cos(-u*6.28319));},thick*k);
        }
        void Hoop(string color,double x,double y,double z,double r,double t){
            var l=new List<double>();for(int i=0;i<=16;i++){double q=i*Math.PI/8;l.AddRange(new[]{x+r*Math.Cos(q),y+r*Math.Sin(q),z,t,t});}Tube(color,1,l.ToArray());
        }
        static bool Bare(string chest){return chest=="harness";}
        static bool Open(string helm){return new[]{"circlet","halfmask","flamehair","topknot","bull","kasa","runic","witch","wingcap","bud"}.Contains(helm);}

        // Legs share one hinge layout. Shells and footwear change the outline.
        void ChampionLeg(Model3DGroup parent,int s,double W,double G,string boot,bool wide){
            double dz=-.052*s;var lg=stance.leg[Side(s)];var hip=P(.056*W*s,.49,0);var knee=P(.083*W*s,.28,.022+dz*.6);
            Bone(parent,hip,X1,.35*s,5*s,-17*s,8*s,s*26);Rest(hip,lg[0],0,lg[1]*s,s>0?-14:10);var thigh=Here();
            bool heavy=boot=="sabaton",slim=boot=="runner";
            Tube(wide?a:weave,1,.054*W*s,.505,0,.060*G,.066*G,.072*W*s,.41,.012+dz*.3,wide||slim||boot=="talon"||boot=="boot"||boot=="flipper"?.062*G:.050*G,wide||slim||boot=="talon"||boot=="boot"||boot=="flipper"?.066*G:.052*G,.083*W*s,.285,.022+dz*.6,.040*G,.044*G);
            if(wide){pleat=.10;Tube(a,1,.086*W*s,.250,.020+dz*.6,.088*G,.094*G,.070*W*s,.400,.010+dz*.3,.080*G,.084*G,.050*W*s,.520,0,.066*G,.070*G);pleat=0;}
            else if(heavy||boot=="greave"){
                Tube(c,.80,.060*W*s,.475,.010,.071*G,.078*G,.075*W*s,.350,.020+dz*.40,.061*G,.066*G);
                if(heavy)Edge(h,hd,P(.074*W*s,.480,.075*G),P(.080*W*s,.340,.085*G+dz*.4),new Vector3D(.018,0,0),new Vector3D(0,0,.010),.7);
            }else if(slim)Edge(h,hd,P(.100*W*s,.470,.02),P(.112*W*s,.320,.02+dz*.4),new Vector3D(0,0,.020),new Vector3D(.010*s,0,0),.6);
            Bone(thigh.g,knee,X1,-.3*s,-6*s,22*s,-5*s,-34*s);Rest(knee,lg[2],0,0,s>0?14:24);
            Func<double,double,double,Point3D> foot=(x,y,z)=>P((.092*W+x)*s,y,z+dz);
            Tube(boot=="sandal"?skin:weave,1,.083*W*s,.288,.022+dz*.6,.039*G,.042*G,.088*W*s,.205,-.004+dz*.8,.041*G,.049*G,.092*W*s,.085,-.004+dz,.024*G,.027*G);
            if(wide){pleat=.12;Tube(a,1,.092*W*s,.105,.004+dz*.9,.094*G,.100*G,.088*W*s,.190,.010+dz*.8,.080*G,.086*G,.083*W*s,.292,.020+dz*.6,.074*G,.080*G);pleat=0;}
            if(boot=="sandal"){
                Tube(skin,.85,.092*W*s,.040,-.035+dz,.024*G,.026*G,.094*W*s,.036,.040+dz,.030*G,.020*G,.096*W*s,.030,.095+dz,.026*G,.012*G);
                Tube(leather,.7,.094*W*s,.010,-.045+dz,.032,.010,.094*W*s,.010,.030+dz,.036,.010,.096*W*s,.010,.105+dz,.030,.009);foreach(double z in new[]{.02,.065})Tube(h,1,(.094*W-.030)*s,.030,z+dz,.007,.007,.094*W*s,.060,z+dz,.007,.007,(.094*W+.030)*s,.030,z+dz,.007,.007);
                return;
            }
            if(boot=="talon"){
                Tube(c,1,.092*W*s,.050,-.010+dz,.032*G,.036*G,.088*W*s,.165,0+dz*.9,.046*G,.050*G,.084*W*s,.270,.014+dz*.7,.042*G,.046*G);
                foreach(int j in new[]{-1,0,1}){Tube(c,1,(.092*W+.012*j)*s,.030,.015+dz,.018,.018,(.092*W+.032*j)*s,.026,.075+dz,.014,.014);Tube(h,1,(.092*W+.033*j)*s,.026,.078+dz,.012,.012,(.092*W+.042*j)*s,.010,.128+dz,.001,.001);}
                Tube(h,1,.092*W*s,.040,-.040+dz,.013,.013,.092*W*s,.012,-.090+dz,.001,.001);Egg(h,.083*W*s,.288,.050+dz*.6,.026,.034,.022);return;
            }
            if(slim){
                // Sprung running blade instead of a heel.
                Tube(c,.8,.090*W*s,.105,-.004+dz,.028,.032,.088*W*s,.190,-.004+dz*.8,.044*G,.050*G,.084*W*s,.265,.014+dz*.7,.040*G,.044*G);
                Tube(steel,.6,.091*W*s,.120,-.020+dz,.024,.012,.092*W*s,.070,-.052+dz,.024,.010,.093*W*s,.022,-.010+dz,.026,.009,.095*W*s,.014,.060+dz,.028,.008,.096*W*s,.030,.108+dz,.018,.006);
                Edge(h,hd,P(.090*W*s,.180,-.045+dz),P(.092*W*s,.235,-.140+dz),new Vector3D(0,.026,0),new Vector3D(.008,0,0),.4);return;
            }
            string shell=boot=="boot"?leather:c;double fat=heavy?1.22:1;
            Tube(shell,.82,.092*W*s,.034,-.042+dz,.030*G*fat,.032*G,.093*W*s,.038,.012+dz,.037*G*fat,.034*G,.096*W*s,.028,.066+dz,.039*G*fat,.024*G,.098*W*s,.020,.100+dz,.026*G*fat,.014*G);
            Tube(shell,heavy?.72:.86,.092*W*s,.060,0+dz,.037*G*fat,.041*G*fat,.089*W*s,.155,.002+dz*.9,.050*G,.054*G,.086*W*s,.250,.012+dz*.7,.047*G,.051*G);
            if(boot=="boot"){Tube(ad,1,.086*W*s,.235,.012+dz*.7,.054*G,.058*G,.085*W*s,.262,.014+dz*.7,.057*G,.061*G);for(int j=0;j<4;j++)Rod(h,foot(-.024,.09+.035*j,.046*G),foot(.018,.105+.035*j,.050*G),.0045,.0045,6);}
            else{
                Edge(h,hd,P(.091*W*s,.075,.047*G+dz),P(.086*W*s,.290,.062*G+dz*.7),new Vector3D(.017,0,0),new Vector3D(0,0,.011),.75);
                if(heavy){Edge(h,hd,P(.093*W*s,.062,.030+dz),P(.097*W*s,.040,.108+dz),new Vector3D(.016,0,0),new Vector3D(0,.012,.004),.8);Tube(cd,.7,.092*W*s,.012,-.045+dz,.044*G,.012,.093*W*s,.012,.030+dz,.050*G,.012,.096*W*s,.012,.095+dz,.034*G,.010);}
                Egg(h,.083*W*s,.290,.047+dz*.6,.036*G,.042*G,.030*G);if(heavy)Tube(h,1,.083*W*s,.295,.065+dz*.6,.018,.018,.085*W*s,.330,.110+dz*.6,.001,.001);
            }
            if(boot=="flipper")Sheet(h,c,5,8,(u,v)=>foot((u-.5)*(.05+.13*v),.020+.006*Math.Cos(u*18),.045+.165*v),.007);
        }

        void Hips(Model3DGroup parent,string style,double W){
            var seat=Here();
            Tube(leather,1,0,.552,0,.099*W,.077*W,0,.586,0,.097*W,.075*W);Egg(h,0,.569,.078*W,.026,.024,.011);Egg(c,0,.569,.088*W,.013,.012,.006);
            Func<double,double,double,double,Point3D> hang=(t,v,flare,drop)=>P((.100+flare*v)*W*Math.Sin(t),.560-drop*v,(.080+flare*v)*W*Math.Cos(t));
            Action<double,double,double,double,string,string> strip=(t,wide,flare,drop,front,back)=>Sheet(front,back,8,4,(u,v)=>{var p=hang(t+(u-.5)*wide*(1-.12*v),v,flare,drop);p.Z+=.010*Math.Sin(v*7+t*3)*v;return p;},.007);
            Bone(parent,P(0,.56,0),X1,1.6,9,-14,-7,10,.6);
            switch(style){
            case "tabard":strip(0,.86,.045,.40,a,ad);strip(3.14,1.05,.070,.42,a,ad);
                foreach(int s in both){Tube(h,1,.046*W*s,.545,.090*W,.006,.006,.060*W*s,.35,.112*W,.006,.006,.056*W*s,.175,.130*W,.006,.006);Edge(c,cd,P(.095*W*s,.560,.02),P(.142*W*s,.410,.03),new Vector3D(0,0,.050),new Vector3D(.012*s,0,0),.6);}
                Edge(h,hd,P(0,.44,.108*W),P(0,.33,.122*W),new Vector3D(.028,0,0),new Vector3D(0,0,.007),.4);break;
            case "tassets":for(int j=0;j<7;j++){double t=(j-3)*.80;for(int k=0;k<2;k++){int m=k;Sheet(k==0?c:cd,cd,3,3,(u,v)=>{var p=hang(t+(u-.5)*.70,.05+.42*m+.55*v,.085,.17);return p+new Vector3D(Math.Sin(t),0,Math.Cos(t))*(.010*(1-m));},.010);}var q=hang(t,.18,.10,.17);Egg(h,q.X,q.Y,q.Z,.010,.010,.010);}break;
            case "kilt":for(int j=0;j<11;j++){double t=j*.571;strip(t,.40,.055,.19+.02*(j%2),j%2==0?a:leather,ad);var q=hang(t,.92,.060,.19);Egg(h,q.X,q.Y,q.Z,.011,.013,.009);}break;
            case "coat":foreach(int s in both)for(int j=0;j<3;j++)strip(s*(.85+.78*j),.74,.075+.012*j,.40+.03*j,a,ad);
                foreach(int s in both)Tube(h,1,.062*W*s,.550,.080*W,.006,.006,.082*W*s,.35,.115*W,.006,.006,.100*W*s,.155,.140*W,.006,.006);break;
            case "torn":for(int j=0;j<10;j++){double t=.35+j*.60;strip(t,.36+.10*(j%2),.050,.20+.16*((j*7)%5)/5.0,j%3==0?ad:a,ad);}break;
            case "petals":for(int k=0;k<2;k++)for(int j=0;j<7;j++){double t=j*.898+k*.449;int m=k;Sheet(k==0?a:ad,ad,7,5,(u,v)=>{double w=Math.Sin(Math.PI*(.18+.80*v));return hang(t+(u-.5)*1.05*w,v*(m==0?.72:1),.165,.25)+new Vector3D(0,.022*v*v,0);},.006);}break;
            case "loin":strip(0,.62,.030,.30,a,ad);strip(3.14,.70,.040,.32,a,ad);foreach(int s in both)Tube(bone,1,.090*W*s,.552,.030,.018,.018,.120*W*s,.500,.060,.012,.012,.112*W*s,.450,.085,.001,.001);break;
            case "sash":Tube(a,1,0,.530,0,.106*W,.085*W,0,.566,0,.110*W,.088*W,0,.606,0,.104*W,.082*W);strip(1.25,.42,.060,.34,a,ad);strip(1.70,.36,.085,.27,ad,a);Egg(h,.100*W,.560,.040,.022,.022,.022);break;
            case "hakama":Tube(h,1,0,.536,0,.108*W,.086*W,0,.590,0,.106*W,.084*W);strip(0,.34,.02,.17,h,hd);break;
            }
            Sit(seat);
        }

        void Chest(string style,double W){
            bool bare=Bare(style);string under=bare?skin:style=="ribs"?"#241F27":weave;
            Tube(under,1,0,.535,0,.090*W,.069*W,0,.605,.002,.085*W,.066*W,0,.685,.006,.111*W,.082*W,0,.750,.004,.127*W,.086*W,0,.802,-.002,.107*W,.066*W,0,.832,0,.058*W,.050*W);
            switch(style){
            case "plate":
                Tube(c,.84,0,.622,.004,.096*W,.078*W,0,.690,.010,.122*W,.098*W,0,.755,.006,.137*W,.098*W,0,.812,-.002,.106*W,.070*W);
                Tube(h,.8,0,.628,.086*W,.007,.009,0,.690,.109*W,.009,.009,0,.755,.105*W,.009,.009,0,.808,.074*W,.007,.009);
                foreach(int s in both){Tube(cd,1,.016*s,.690,.110*W,.007,.009,.040*W*s,.690,.107*W,.007,.009,.074*W*s,.698,.094*W,.007,.009,.108*W*s,.722,.066*W,.004,.006);Tube(h,1,.020*s,.818,.062*W,.007,.007,.075*W*s,.800,.070*W,.007,.007,.128*W*s,.765,.040*W,.007,.007);}
                for(int j=0;j<2;j++)Tube(j==0?cd:c,.88,0,.582+.026*j,.003,(.093+.004*j)*W,.075*W,0,.606+.026*j,.004,(.096+.004*j)*W,.078*W);break;
            case "lames":
                for(int j=0;j<7;j++){double v=.575+.034*j,w=(.092+.047*Math.Sin(j*.33))*W;Tube(j%2==0?c:cd,.90,0,v,.004,w+.008,w*.76+.008,0,v+.030,.004,w,w*.74);for(int k=-2;k<=2;k++)Egg(h,k*.034*W,v+.016,(w*.76+.007)*Math.Sqrt(Math.Max(.1,1-Math.Pow(k*.034*W/(w+.012),2))),.0055,.0075,.005);}
                Tube(h,.9,0,.806,0,.092*W,.068*W,0,.836,.002,.064,.060);break;
            case "scale":
                for(int r=0;r<7;r++)for(int j=0;j<15;j++){double v=.805-.036*r,w=(.080+.052*Math.Sin(Math.Min(1.9,r*.42+.35)))*W,t=(j+(r%2)*.5)*.41888;var p=P(w*Math.Sin(t),v,w*.75*Math.Cos(t));var q=P((w+.013)*Math.Sin(t),v-.050,(w*.75+.013)*Math.Cos(t));Quill((j+r)%4==0?h:r%2==0?c:cd,cd,p,q,.028*W,new Vector3D(Math.Sin(t),.2,Math.Cos(t)));}
                Tube(h,1,0,.806,0,.092*W,.070*W,0,.828,0,.070*W,.058*W);break;
            case "barrel":
                Tube(c,.92,0,.575,.006,.108*W,.092*W,0,.640,.014,.136*W,.124*W,0,.715,.012,.146*W,.130*W,0,.785,.002,.126*W,.098*W,0,.825,0,.078*W,.066*W);
                for(int j=0;j<3;j++)Tube(h,.92,0,.610+.075*j,.012,(.127+.010*Math.Sin(j*1.5))*W,(.113+.012*Math.Sin(j*1.5))*W,0,.622+.075*j,.012,(.130+.010*Math.Sin(j*1.5))*W,(.116+.012*Math.Sin(j*1.5))*W);
                for(int j=0;j<12;j++){double t=j*.5236;Egg(hd,.140*W*Math.Sin(t),.725,.012+.126*W*Math.Cos(t),.010,.010,.010);}break;
            case "harness":
                foreach(int s in both)Egg(skin,.050*W*s,.752,.048*W,.058*W,.032*W,.036*W);Tube(cd,.86,0,.640,.004,.092*W,.073*W,0,.700,.007,.118*W,.090*W,0,.745,.005,.126*W,.092*W,0,.772,.002,.118*W,.084*W);
                foreach(int s in both)Tube(leather,.6,.100*W*s,.815,.030*W,.016,.008,.045*W*s,.755,.096*W,.016,.008,-.030*W*s,.680,.092*W,.016,.008,-.088*W*s,.610,.040*W,.016,.008);
                Egg(c,0,.722,.102*W,.034,.034,.012);Egg(h,0,.722,.112*W,.017,.017,.008);Tube(c,.9,0,.585,0,.096*W,.075*W,0,.630,.002,.094*W,.074*W);break;
            case "core":
                Tube(c,.80,0,.615,.004,.094*W,.076*W,0,.700,.010,.126*W,.096*W,0,.765,.004,.138*W,.096*W,0,.815,0,.100*W,.066*W);
                Egg(h,0,.722,.092*W,.052,.052,.018);Egg("#241F27",0,.722,.104*W,.040,.040,.014);Egg(glow,0,.722,.112*W,.028,.028,.014);
                for(int j=0;j<6;j++){double t=j*1.047+.52;Rod(h,P(.050*Math.Cos(t),.722+.050*Math.Sin(t),.094*W),P(.094*W*Math.Cos(t),.722+.080*Math.Sin(t),.078*W),.008,.004,6);}break;
            case "patch":
                Tube(cd,.66,0,.600,.004,.096*W,.080*W,0,.700,.008,.128*W,.100*W,0,.780,.002,.130*W,.092*W,0,.822,0,.086*W,.066*W);
                double[,] at={{-.055,.755,.078,.070},{.050,.760,.082,.058},{.030,.680,.090,.050},{-.045,.670,.070,.062}};for(int j=0;j<4;j++){Block(new[]{c,a,h,c}[j],at[j,0]*W,at[j,1],.094*W,at[j,2]*W,at[j,3],.022);foreach(int s in both)Egg(steel,(at[j,0]+s*at[j,2]*.40)*W,at[j,1]+at[j,3]*.33,.107*W,.006,.006,.004);}
                Tube(steel,1,-.080*W,.640,.070*W,.010,.010,-.020*W,.610,.102*W,.010,.010,.070*W,.650,.082*W,.010,.010);break;
            case "coat":
                Tube(a,1,0,.560,0,.100*W,.078*W,0,.690,.006,.120*W,.090*W,0,.765,.003,.134*W,.092*W,0,.822,0,.082*W,.066*W);
                Sheet(c,cd,8,6,(u,v)=>P((u-.5)*(.150-.070*v)*W,.810-.225*v,(.074+.028*Math.Sin(v*2.6))*W+.014*Math.Cos((u-.5)*3)),.010);
                foreach(int s in both){Tube(h,1,.078*W*s,.812,.070*W,.007,.007,.060*W*s,.700,.108*W,.007,.007,.042*W*s,.585,.090*W,.007,.007);Sheet(a,h,4,5,(u,v)=>P(s*(.035+.075*u)*W,.826+.055*u-.030*v,.050-.080*u+.020*v),.006);}
                Egg(h,0,.735,.112*W,.018,.026,.008);break;
            case "ribs":
                foreach(int s in both)for(int j=0;j<5;j++){double v=.625+.040*j,w=(.092+.034*Math.Sin(j*.6+.5))*W;Tube(bone,1,.004*s,v+.014,.092*W,.011,.012,w*.75*s,v+.006,.078*W,.012,.012,w*1.06*s,v+.010,0,.012,.012,w*.6*s,v+.030,-.074*W,.009,.009);}
                Tube(c,.8,0,.800,0,.112*W,.078*W,0,.832,0,.074*W,.060*W);Edge(bone,hd,P(0,.60,.096*W),P(0,.815,.090*W),new Vector3D(.018,0,0),new Vector3D(0,0,.010),.8);Egg("#FF8A4A",0,.700,.072*W,.030,.036,.020);break;
            }
        }

        void Shoulder(string style,int s,double x,double W,double G){
            Func<double,double,double,Point3D> at=(u,v,w)=>P((x+u)*s,v,w);double g=.5+.5*G;
            switch(style){
            case "flare":for(int j=0;j<3;j++)Edge(j%2==0?c:h,cd,at(-.045,.835-.030*j,-.010),at((.135-.030*j)*g,.905-.060*j,-.040),new Vector3D(0,0,.058*g),new Vector3D(0,.016,0),.45);break;
            case "leaf":for(int j=0;j<4;j++)Quill(j%2==0?c:h,cd,at(-.040+.010*j,.845-.018*j,-.040+.026*j),at(.090-.006*j,.745-.018*j,-.050+.034*j),.050*g,new Vector3D(s*.7,1,0));break;
            case "fur":for(int r=0;r<3;r++)for(int j=0;j<9;j++){double t=j*.698+r*.35;Quill((j+r)%2==0?leather:"#8A6A4E",leather,at(.004+.012*r,.850-.016*r,0),at(.012+(.064+.012*r)*Math.Cos(t),.800-.030*r-.012*Math.Sin(t),(.064+.012*r)*Math.Sin(t)),.024,new Vector3D(0,1,.2));}break;
            case "sode":for(int j=0;j<5;j++){int m=j;Sheet(j%2==0?c:cd,h,3,4,(u,v)=>at(.012+.013*m+.016*v,.838-.044*m-.048*v,(u-.5)*(.120+.006*m)*g),.010);}Tube(h,1,.0+(x-.02)*s,.846,-.060,.008,.008,(x+.012)*s,.852,0,.008,.008,(x-.02)*s,.846,.060,.008,.008);break;
            case "tiered":for(int j=0;j<3;j++)Tube(j%2==0?c:h,.88,(x-.034+.018*j)*s,.846-.026*j,0,.044*g,.060*g,(x+.014+.020*j)*s,.826-.034*j,0,.050*g,.066*g,(x+.044+.018*j)*s,.790-.040*j,0,.026*g,.052*g);break;
            case "round":Egg(c,(x+.014)*s,.806,0,.070*g,.066*g,.078*g);Tube(h,1,(x+.052)*s,.770,-.052*g,.009,.009,(x+.078*g)*s,.772,0,.009,.009,(x+.052)*s,.770,.052*g,.009,.009);for(int j=-1;j<2;j++)Egg(hd,(x+.030)*s,.862-.014*j*j,.034*j,.010,.010,.010);break;
            case "single":
                if(s<0){for(int j=0;j<3;j++)Tube(j%2==0?c:h,.70,(x-.040+.020*j)*s,.862-.034*j,0,.054*g,.080*g,(x+.050+.024*j)*s,.826-.046*j,0,.038*g,.074*g);Edge(h,hd,at(-.030,.870,.0),at(-.010,.970,-.03),new Vector3D(0,0,.050),new Vector3D(.010,0,0),.5);}
                else{Tube(leather,.8,(x-.030)*s,.830,0,.040,.052,(x+.036)*s,.794,0,.036,.050);Egg(h,(x+.010)*s,.834,.030,.011,.011,.011);}break;
            case "half":if(s>0)goto case "tiered";Tube(c,.86,(x-.02)*s,.826,0,.040,.052,(x+.030)*s,.796,0,.030,.046);break;
            case "blades":Tube(c,.7,(x-.030)*s,.838,0,.050*g,.066*g,(x+.046)*s,.800,0,.036*g,.062*g);for(int j=0;j<3;j++)Edge(h,c,at(-.010+.026*j,.835-.022*j,-.010),at(.050+.060*j,1.010-.070*j,-.070),new Vector3D(0,0,.034),new Vector3D(.009,0,0),.55);break;
            case "skulls":
                Egg(bone,(x+.016)*s,.828,.014,.056*g,.050*g,.066*g);Tube(bone,.8,(x+.018)*s,.812,.060,.034*g,.026*g,(x+.018)*s,.802,.100,.022*g,.017*g);
                foreach(int v in both){Egg(ink,(x+.018)*s+v*.024*g,.838,.056,.014,.013,.012);Egg("#FF8A4A",(x+.018)*s+v*.024*g,.838,.066,.006,.006,.006);Tube(h,1,(x+.018)*s+v*.030*g,.860,-.004,.015,.015,(x+.018)*s+v*.052*g,.915,-.040,.010,.010,(x+.018)*s+v*.044*g,.965,-.050,.001,.001);}break;
            case "coils":
                Egg(c,(x+.010)*s,.800,0,.082*g,.070*g,.088*g);for(int j=0;j<4;j++)Tube(j%2==0?h:"#3A3F55",1,(x+.012)*s,.858+.030*j,-.010,(.040-.004*j)*g,(.040-.004*j)*g,(x+.012)*s,.872+.030*j,-.010,(.040-.004*j)*g,(.040-.004*j)*g);Egg(glow,(x+.012)*s,1.000,-.010,.034,.034,.034);break;
            case "spikes":Tube(c,.80,(x-.044)*s,.850,0,.058*g,.076*g,(x+.030)*s,.822,0,.060*g,.080*g,(x+.074)*s,.770,0,.032*g,.066*g);for(int j=0;j<5;j++){double t=-.9+.45*j;Tube(h,1,(x+.012)*s,.858,.052*Math.Sin(t),.019,.019,(x+.060+.014*Math.Cos(t))*s,.930+.020*Math.Cos(t),.100*Math.Sin(t),.010,.010,(x+.090)*s,.975+.030*Math.Cos(t),.130*Math.Sin(t),.001,.001);}break;
            case "fins":Tube(c,.8,(x-.026)*s,.828,0,.036,.044,(x+.032)*s,.800,0,.028,.040);Edge(h,c,at(.004,.835,.030),at(.050,.880,-.150),new Vector3D(0,.024,0),new Vector3D(.009,0,0),.35);break;
            case "petal":for(int r=0;r<2;r++)for(int j=0;j<4;j++){int m=r;double t=-1.1+.73*j+.36*r;Sheet(r==0?a:ad,h,5,4,(u,v)=>{double w=Math.Sin(Math.PI*(.15+.80*v));return at(-.020+(.090+.018*m)*v*Math.Cos(t),.850-.060*v*v-.020*m,(.090+.018*m)*v*Math.Sin(t)+(u-.5)*.074*w);},.005);}break;
            case "upturn":for(int j=0;j<2;j++){int m=j;Sheet(j==0?c:a,h,8,6,(u,v)=>at(-.045+(.175-.05*m)*v,.835-.030*m+.110*v*v-.10*Math.Pow(u-.5,2)*4*(1-v)*.4,(u-.5)*(.145*(1-v)+.012)),.011);}Egg(h,(x-.006)*s,.846,.052,.013,.013,.010);break;
            }
        }

        void ChampionArm(Model3DGroup parent,int s,double W,double G,string chest,string pads,string arms,Func<string,bool> with){
            bool lead=s>0,shield=!lead&&(with("towershield")||with("kite")||with("buckler")),pair=arms=="pair"||arms=="armblades",armed=arms!="none"&&(lead||pair);
            double[] w={34,-34,0},k={-74,30,0};
            if(shield){w=new double[]{-22,-8,0};k=new double[]{8,0,0};}
            else if(armed){w=arms=="rapier"?new double[]{30,-24,74}:new double[]{-104,-26,-12};k=arms=="rapier"?new double[]{-66,28,122}:new double[]{-46,8,100};}
            else if(!lead){w=new double[]{-20,-14,0};k=new double[]{26,-10,0};}
            double x0=.137*W;Point3D sh=P(x0*s,.786,-.002),el=P((x0+.052)*s,.616,-.016),ha=P((x0+(shield?.020:.062))*s,.514,shield?.150:.130);
            var ps=stance.arm[Side(s)];
            Bone(parent,sh,new Vector3D(1,.10*s,.16*s),1.8*s,w[0],k[0],-15,34,s*.5);Rest(sh,ps[0],0,ps[1]*s);var upper=Here();
            string sleeve=Bare(chest)?skin:chest=="coat"?a:chest=="ribs"?"#241F27":weave;
            Tube(sleeve,1,x0*.93*s,.792,0,.044*G,.048*G,(x0+.022)*s,.740,-.002,.046*G,.049*G,(x0+.040)*s,.680,-.006,.037*G,.041*G,el.X,el.Y,el.Z,.030*G,.032*G);
            if(!Bare(chest)&&chest!="coat")Tube(cd,.85,(x0+.028)*s,.725,-.004,.046*G,.050*G,(x0+.044)*s,.660,-.008,.040*G,.043*G);
            Shoulder(pads,s,x0,W,G);
            Bone(upper.g,el,X1,1.2*s,w[1],k[1],-12,-22,.6+s*.4);Rest(el,ps[2],0,-ps[3]*s);var fore=Here();
            Func<double,Point3D> along=t=>el+(ha-el)*t;bool big=with("bigfists")||with("bigfist")&&lead;double f=big?1.75:1;
            var p0=along(.18);var p1=along(.55);var p2=along(.88);
            Tube(sleeve,1,el.X,el.Y,el.Z,.031*G,.033*G,p1.X,p1.Y,p1.Z,.035*G,.037*G,ha.X,ha.Y,ha.Z-.020,.021*G,.023*G);
            Tube(chest=="harness"&&arms!="none"?leather:c,big?.70:.84,p0.X,p0.Y,p0.Z,.040*G*Math.Sqrt(f),.042*G*Math.Sqrt(f),p1.X,p1.Y,p1.Z,.046*G*f,.048*G*f,p2.X,p2.Y,p2.Z,.036*G*f,.038*G*f);
            Tube(h,.86,p2.X,p2.Y,p2.Z,.040*G*f,.042*G*f,along(.95).X,along(.95).Y,along(.95).Z,.040*G*f,.042*G*f);Egg(h,el.X,el.Y,el.Z-.010,.036*G,.036*G,.034*G);
            if(pads=="flare"||pads=="fins")Edge(h,hd,along(.35)+new Vector3D(.030*s,.012,0),along(.05)+new Vector3D(.075*s,.030,-.075),new Vector3D(0,.022,.012),new Vector3D(.008,0,0),.4);
            if(big&&with("core"))for(int j=0;j<2;j++){var q=along(.35+.30*j);Egg(glow,q.X+.046*G*f*s,q.Y,q.Z,.012,.018,.018);}
            Bone(fore.g,ha,X1,.8*s,w[2],k[2],-8,12,1+s*.3);Rest(ha,ps[4],0,-ps[5]*s);
            Hand(s,ha.X,ha.Y,ha.Z,Bare(chest)&&!big&&arms!="none"?leather:chest=="ribs"?bone:big?c:cd,1.04*Math.Sqrt(G)*(big?2.05:1),false);
            if(big)for(int j=0;j<4;j++)Egg(h,ha.X+s*.036,ha.Y+.050-.034*j,ha.Z+.070,.022,.018,.026);
            if(with("firefists"))for(int j=0;j<6;j++){double t=j*1.047;Tube(j%2==0?"#F0541E":"#FFA22E",1,ha.X+.020*Math.Cos(t),ha.Y,ha.Z+.030*Math.Sin(t),.018,.018,ha.X+.052*Math.Cos(t),ha.Y+.070,ha.Z+.052*Math.Sin(t),.018,.018,ha.X+.018*Math.Cos(t),ha.Y+.150+.030*(j%3),ha.Z+.018*Math.Sin(t),.001,.001);}
            if(with("arcs"))for(int j=0;j<3;j++){double t=j*2.094;var l=new List<double>();for(int i=0;i<=6;i++){double u=i/6.0,r=.052+.020*(i%2);l.AddRange(new[]{ha.X+r*Math.Cos(t+u*1.8),ha.Y-.045+.12*u,ha.Z+r*Math.Sin(t+u*1.8),.0055,.0055});}Tube(glow,1,l.ToArray());}
            if(shield)Guard(with("towershield")?"tower":with("kite")?"kite":"round",ha.X,ha.Y,ha.Z+.045);
            else if(armed)Armament(arms,s,ha.X,ha.Y,ha.Z+.026);
        }

        void Guard(string style,double x,double y,double z){
            if(style=="round"){Tube(a,1,x,y,z,.118,.118,x,y,z+.014,.112,.112);Tube(h,1,x,y,z+.004,.126,.126,x,y,z+.012,.126,.126);Egg(c,x,y,z+.024,.046,.046,.032);for(int j=0;j<8;j++)Egg(h,x+.092*Math.Cos(j*.785),y+.092*Math.Sin(j*.785),z+.020,.009,.009,.008);return;}
            bool tower=style=="tower";double wide=tower?.165:.135,top=tower?.235:.165,bottom=tower?.300:.255;
            Func<double,double,double,Point3D> face=(u,v,o)=>{double q=(u-.5)*2,t=v,w=tower?1-.10*Math.Pow(Math.Abs(t-.5)*2,4):1-Math.Pow(Math.Max(0,t-.35)/.65,2.0);return P(x+q*wide*Math.Max(.02,w)*(1+o),y+top*(1+o)-(top+bottom)*(1+2*o)*t+(t<.2?.018*(1-q*q)*(1-t*5):0),z+.030-.055*q*q-(o>0?.008:0));};
            Sheet(h,hd,14,12,(u,v)=>face(u,v,.07),.014);Sheet(c,cd,14,12,(u,v)=>face(u,v,0),.012);
            Edge(h,hd,P(x,y+top*.90,z+.036),P(x,y-bottom*.82,z+.036),new Vector3D(.016,0,0),new Vector3D(0,0,.016),.8);
            if(tower){foreach(double v in new[]{.16,.50,.84})Sheet(a,ad,2,12,(u,w)=>{var p=face(u,v-.030+.060*w,0);p.Z+=.007;return p;},.006);Egg(h,x,y-.030,z+.048,.050,.050,.030);Tube(steel,1,x,y-.030,z+.070,.020,.020,x,y-.030,z+.130,.001,.001);}
            else{Egg(glow,x,y+.020,z+.050,.024,.034,.014);foreach(int s in both)for(int j=0;j<2;j++)Edge(glow,h,P(x+.034*s,y+.040-.070*j,z+.036),P(x+.090*s,y+.080-.080*j,z+.012),new Vector3D(0,.008,0),new Vector3D(0,0,.005),.6);}
        }

        // Every sword has its own profile. The grip sits at the hand and the blade runs upward.
        void Armament(string style,int s,double x,double y,double z){
            double k=might;Func<double,double,double,Point3D> at=(u,v,w)=>P(x+s*u*k,y+v*k,z+w*k);string edge="#E4ECFA";
            // Flat blade from a centre line, front and back half widths, thickest in the middle.
            Action<Func<double,double[]>,string,string> blade=(f,light,dark)=>{
                foreach(int side in both)Sheet(light,dark,16,4,(u,v)=>{var q=f(v);double w=q[1]+(-q[1]-q[2])*u;return at(side*.0085*Math.Max(.05,Math.Sin(Math.PI*(.06+.88*u)))*(1-.6*v),q[0],q[3]+w);},.0015);
            };
            Action<double,double> grip=(down,up)=>{Rod(leather,at(0,-down,0),at(0,up,0),.0155,.0155);for(int j=0;j<4;j++){double v=-down+(down+up)*(.15+.22*j);Rod(h,at(0,v,0),at(0,v+.007,0),.018,.018);}};
            Action<double,double> bar=(half,drop)=>Tube(h,.8,x,y+(.062-drop)*k,z-half*k,.011,.011,x,y+.066*k,z,.018,.020,x,y+(.062-drop)*k,z+half*k,.011,.011);
            double taper;
            switch(style){
            case "falchion":grip(.075,.055);bar(.060,-.012);blade(v=>new[]{.07+.56*v,.030+.052*Math.Sin(v*2.6)*(v>.86?(1-v)/.14:1),.026*(1-.8*v),.040*v*v},"#FFD9A0","#E8652A");for(int j=0;j<4;j++)Edge("#FFB14A","#F0541E",at(0,.24+.10*j,-.020),at(0,.33+.10*j,-.085),new Vector3D(0,.020,0),new Vector3D(.008,0,0),.3);Egg(a,x,y-.09*k,z,.022,.022,.022);break;
            case "leafblade":grip(.070,.050);foreach(int d in both)Quill(h,c,at(0,.055,0),at(0,.090,.085*d),.020,X1);blade(v=>new[]{.07+.60*v,.014+.036*Math.Sin(Math.PI*Math.Pow(v,.8)),.014+.036*Math.Sin(Math.PI*Math.Pow(v,.8)),0},edge,"#B9D8C4");Tube(c,1,x,y+.10*k,z,.005,.005,x,y+.55*k,z,.002,.002);Egg(h,x,y-.082*k,z,.016,.024,.016);break;
            case "gladius":grip(.060,.045);Tube(h,.6,x,y+.050*k,z,.026,.052,x,y+.068*k,z,.026,.052);blade(v=>{double q=v>.78?(1-v)/.22:1;return new[]{.07+.40*v,.046*q,.046*q,0};},edge,steel);Egg(h,x,y-.075*k,z,.026,.026,.026);break;
            case "spatha":grip(.065,.045);bar(.055,0);blade(v=>{double q=v>.86?(1-v)/.14:1;return new[]{.07+.52*v,.036*q,.036*q,0};},edge,steel);Tube(c,1,x,y+.09*k,z,.006,.008,x,y+.46*k,z,.005,.006);Egg(c,x,y-.082*k,z,.022,.022,.022);break;
            case "katana":grip(.115,.055);Tube(h,1,x,y+.055*k,z,.030,.040,x,y+.064*k,z,.030,.040);blade(v=>{double q=v>.93?(1-v)/.07:1;return new[]{.07+.64*v,.021*q,.019,-.080*v*v};},edge,"#8FA0B8");break;
            case "hooked":grip(.080,.055);bar(.045,.010);blade(v=>new[]{.07+.50*v-.10*Math.Max(0,v-.7)*3*v,.030+.012*v-(v>.9?.3*(v-.9):0),.028*(1-.4*v),.19*Math.Pow(v,3.2)},"#D9E6D0","#6F8F4A");for(int j=0;j<3;j++)Edge(h,cd,at(0,.20+.09*j,-.020),at(0,.24+.09*j,-.070),new Vector3D(0,.018,0),new Vector3D(.007,0,0),.4);break;
            case "sabre":grip(.065,.050);Tube(h,1,x,y+.058*k,z-.030*k,.009,.012,x,y+.050*k,z+.060*k,.009,.012,x,y-.020*k,z+.068*k,.008,.011,x,y-.070*k,z+.010*k,.008,.010);blade(v=>new[]{.06+.62*v,.026*(1-v*v),.022*(1-v*v),.110*Math.Sin(v*2.6)-.090*v},edge,"#C2CDE4");break;
            case "pair":
                if(s>0){grip(.085,.055);bar(.075,-.018);blade(v=>new[]{.07+.66*v,.032*(1-v*.75)*(v>.95?(1-v)*20:1),.032*(1-v*.75)*(v>.95?(1-v)*20:1),0},edge,steel);}
                else{grip(.060,.045);Tube(a,1,x,y+.052*k,z,.036,.044,x,y+.060*k,z,.036,.044);blade(v=>new[]{.06+.36*v,.044*Math.Sin(Math.PI*(.25+.75*v)),.020*(1-v),.050*v},"#FFE2C4","#D98A5A");}break;
            case "armblades":foreach(int d in both)Edge(edge,h,at(.022*d,.02,-.02),at(.040*d,.36,.13),new Vector3D(0,-.020,.036),new Vector3D(.008,0,0),.72);Tube(h,.7,x,y+.012*k,z-.02,.052,.038,x,y+.020*k,z+.030,.050,.036);break;
            case "cleaver":Rod(leather,at(0,-.19,0),at(0,.06,0),.018,.018);foreach(double v in new[]{-.15,-.08,-.01})Rod(h,at(0,v,0),at(0,v+.012,0),.022,.022);bar(.080,-.030);
                blade(v=>{double q=v>.88?1-(v-.88)*5:1;return new[]{.08+.74*v,(.072+.014*v)*q,.040,0};},edge,"#8D9BB4");Tube(c,.6,x,y+.10*k,z-.030*k,.013,.022,x,y+.62*k,z-.030*k,.012,.018);for(int j=0;j<3;j++)Egg(h,x,y+(.18+.15*j)*k,z+.018*k,.014,.014,.014);Egg(h,x,y-.205*k,z,.028,.028,.028);break;
            case "dagger":grip(.055,.040);blade(v=>new[]{.05+.34*v,.028*(1-v),.022*(1-v),.060*v*v},"#FFD9D4",h);Tube(steel,.7,x,y+.042*k,z,.022,.036,x,y+.054*k,z,.022,.036);break;
            case "rapier":grip(.060,.050);for(int j=0;j<5;j++){double t=j*1.2566;Quill(j%2==0?a:ad,h,at(0,.062,0),at(.050*Math.Cos(t),.045,.050*Math.Sin(t)),.028,Y1);}Tube(steel,1,x,y+.06*k,z,.010,.013,x,y+.40*k,z+.010,.006,.008,x,y+.72*k,z+.015,.001,.001);for(int j=0;j<5;j++)Tube(c,1,x,y+(.13+.06*j)*k,z,.006,.006,x+(j%2==0?.028:-.028),y+(.155+.06*j)*k,z+.010,.001,.001);break;
            case "crystal":grip(.070,.050);bar(.062,-.020);Edge("#C9FBFF","#6CCBE6",at(0,.07,0),at(0,.62,.01),new Vector3D(0,0,.040*k),new Vector3D(.015*k,0,0),.70);foreach(int d in both)Edge("#E6FDFF","#8AD8EC",at(0,.08,.030*d),at(0,.27,.085*d),new Vector3D(0,.006,.018*k),new Vector3D(.009*k,0,0),.5);Egg(glow,x,y+.068*k,z,.024,.022,.024);break;
            case "starblade":grip(.110,.055);for(int j=0;j<5;j++){double t=j*1.2566+1.57;Edge(h,hd,at(0,.075,0),at(0,.075+.080*Math.Sin(t),.080*Math.Cos(t)),new Vector3D(0,-Math.Cos(t),Math.Sin(t))*.020,new Vector3D(.011,0,0),.2);}Egg(glow,x,y+.075*k,z,.022,.024,.024);taper=1;blade(v=>new[]{.11+.62*v,.034*(taper-v)+.012*Math.Sin(v*9)*(1-v),.034*(taper-v)+.012*Math.Sin(v*9)*(1-v),0},"#F6E9FF","#8E7BC0");break;
            case "notched":grip(.090,.055);foreach(int d in both)Tube(bone,1,x,y+.060*k,z,.018,.018,x,y+.075*k,z+.060*k*d,.013,.013,x,y+.140*k,z+.090*k*d,.001,.001);blade(v=>{double q=v>.9?(1-v)/.1:1;return new[]{.07+.64*v,(.048-.016*(((int)(v*16))%3==1?1:0))*q,.034*q,.030*Math.Sin(v*3)};},"#D5DCC8","#5E6B55");Tube("#FF8A4A",1,x,y+.10*k,z,.009,.007,x,y+.56*k,z+.018*k,.007,.005);Egg(bone,x,y-.105*k,z,.024,.026,.024);break;
            case "jutte":Rod(a,at(0,-.09,0),at(0,.05,0),.019,.019);Tube(steel,.7,x,y+.05*k,z,.016,.016,x,y+.46*k,z+.01,.010,.010);Tube(h,1,x,y+.075*k,z,.013,.013,x,y+.085*k,z+.060*k,.012,.012,x,y+.180*k,z+.062*k,.008,.008);Tube("#B23A34",1,x,y-.095*k,z,.007,.007,x+.02,y-.15*k,z-.02,.007,.007,x+.01,y-.22*k,z-.01,.016,.016,x+.01,y-.27*k,z-.01,.005,.005);break;
            }
        }

        void Headgear(string style,double x,double y,double z,double k){
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+k*u,y+k*v,z+k*w);
            Action<string,double,double[]> tube=(color,sq,v)=>{var q=(double[])v.Clone();for(int i=0;i<q.Length;i+=5){q[i]=x+k*q[i];q[i+1]=y+k*q[i+1];q[i+2]=z+k*q[i+2];q[i+3]*=k;q[i+4]*=k;}Tube(color,sq,q);};
            Action<bool,string> person=(soft,brow)=>{flesh=skin;Visage(x,y,z,k,skin,soft?"#B8565A":"#9A5548",cd,brow,soft,soft?.92:1);if(style!="circlet")foreach(int s in both)Egg(skin,x+s*.120*k,y-.004*k,z-.006*k,.012*k,.032*k,.022*k);};
            // Closed steel head: skull cap, cheeks and a dark opening.
            Action shell=()=>{tube(c,.92,new[]{0,-.160,.010,.086,.092,0,-.090,.004,.122,.128,0,.010,-.004,.142,.152,0,.100,-.010,.142,.156,0,.170,-.014,.104,.120,0,.200,-.016,.050,.060});};
            Action<double,double,double> slit=(v,w,t)=>{tube(ink,.8,new[]{-w,v,.108,.030,t,-w*.5,v,.146,.030,t,0,v,.158,.030,t,w*.5,v,.146,.030,t,w,v,.108,.030,t});foreach(int s in both)Egg(glow,x+s*.050*k,y+v*k,z+.166*k,.020*k,t*.55*k,.016*k);};
            Action<double,double> cap=(low,size)=>{tube(c,.94,new[]{0,low,-.012,.146*size,.158*size,0,.100,-.012,.146*size,.160*size,0,.168,-.014,.106*size,.122*size,0,.202,-.016,.050*size,.060*size});};
            string hair="#4A3428";
            switch(style){
            case "brazier": // Open crown that burns.
                shell();slit(.010,.090,.020);Turned(h,hd,x,y,z-.012*k,k,.014,.100,.148,.162,.160,.168,.182,.225,.205,.218);for(int j=0;j<8;j++)Edge(h,hd,at(.198*Math.Sin(j*.785),.200,.212*Math.Cos(j*.785)-.012),at(.235*Math.Sin(j*.785),.300,.248*Math.Cos(j*.785)-.012),new Vector3D(Math.Cos(j*.785),0,-Math.Sin(j*.785))*.030*k,new Vector3D(Math.Sin(j*.785),0,Math.Cos(j*.785))*.007*k,.3);
                for(int j=0;j<9;j++){double t=j*.698,r=j==0?0:.085;Tube(j%3==0?"#FFE07A":j%2==0?"#F0541E":"#FFA22E",1,x+r*k*Math.Sin(t),y+.17*k,z+r*k*Math.Cos(t),.034*k,.034*k,x+r*1.4*k*Math.Sin(t+.3),y+.29*k,z+(r*1.3*Math.Cos(t+.3)-.03)*k,.036*k,.036*k,x+r*.7*k*Math.Sin(t),y+(.44+.05*(j%3))*k,z+(r*.6*Math.Cos(t)-.07)*k,.001,.001);}
                foreach(int s in both)Edge(h,hd,at(s*.10,-.02,.10),at(s*.05,-.18,.13),new Vector3D(.012*k*s,0,.030*k),new Vector3D(.010*k*s,0,0),.6);break;
            case "circlet":
                hair="#D8C49A";fabric.Add(hair);person(true,"#A88F62");tube(hair,1,new[]{0,.020,-.050,.138,.125,0,.090,-.028,.146,.150,0,.160,-.026,.108,.122,0,.198,-.030,.040,.050});
                for(int j=-3;j<=3;j++)Quill(hair,hair,at(.020*j,.180,.04),at(.050*j,.060-.012*Math.Abs(j),.150-.010*j*j),.028*k,new Vector3D(j*.12,.35,1));
                foreach(int s in both){Edge(skin,skin,at(s*.110,-.012,0),at(s*.250,.070,-.060),new Vector3D(0,.028*k,0),new Vector3D(0,0,.010*k),.28);tube(hair,1,new[]{s*.118,.05,.030,.026,.022,s*.140,-.08,.050,.024,.020,s*.128,-.24,.060,.004,.004});}
                tube(h,1,new[]{-.148,.085,-.010,.010,.012,-.090,.100,.120,.010,.012,0,.090,.160,.010,.012,.090,.100,.120,.010,.012,.148,.085,-.010,.010,.012});Quill(c,h,at(0,.088,.160),at(0,.190,.150),.022*k,Z1);break;
            case "bull":
                hair="#6B3A24";fabric.Add(hair);person(false,hair);cap(.050,1.05);tube(h,.94,new[]{0,.044,-.010,.158,.172,0,.074,-.010,.158,.172});Edge(h,hd,at(0,.070,.160),at(0,-.050,.182),new Vector3D(.016*k,0,0),new Vector3D(0,0,.010*k),.6);
                foreach(int s in both)tube(bone,1,new[]{s*.130,.090,-.01,.034,.034,s*.215,.080,0,.031,.031,s*.275,.135,.03,.022,.022,s*.285,.220,.05,.002,.002});
                for(int j=-4;j<=4;j++)Tube(hair,1,x+.022*j*k,y-.080*k,z+(.112-.004*j*j)*k,.022*k,.018*k,x+.026*j*k,y-.180*k,z+.130*k,.022*k,.018*k,x+.014*j*k,y-(.30-.014*Math.Abs(j))*k,z+.115*k,.002,.002);break;
            case "kasa": // Wide woven travel hat.
                fabric.Add(h);fabric.Add("#C9A968");person(false,"#2A2430");tube("#2A2430",1,new[]{0,.020,-.050,.134,.122,0,.110,-.030,.140,.144});
                for(int j=0;j<6;j++)Turned(j%2==0?"#C9A968":"#A8854C","#7E6236",x,y,z-.010*k,k,.008,.045+.048*j,.345-.058*j,.345-.058*j,.099+.048*j,.279-.058*j,.279-.058*j);Turned(h,h,x,y,z-.010*k,k,.010,.040,.352,.352,.058,.340,.340);
                foreach(int s in both)tube("#D0503C",1,new[]{s*.130,.070,.020,.008,.008,s*.110,-.080,.075,.008,.008,0,-.185,.095,.010,.010});break;
            case "sallet": // Long tail over the neck and a single slit.
                shell();slit(.020,.105,.013);tube(c,.9,new[]{0,.040,-.010,.156,.170,0,-.040,-.060,.158,.160,0,-.105,-.130,.150,.110});Edge(h,hd,at(0,.210,.120),at(0,.200,-.200),new Vector3D(0,.026*k,0),new Vector3D(.012*k,0,0),.7);
                tube(cd,.86,new[]{0,-.165,.050,.070,.070,0,-.100,.060,.105,.092,0,-.040,.050,.120,.104});break;
            case "wingcap":
                fabric.Add(hair);person(false,hair);cap(.055,1.02);tube(h,.94,new[]{0,.052,-.010,.152,.166,0,.078,-.010,.152,.166});Edge(h,c,at(0,.066,.158),at(0,.235,.130),new Vector3D(.030*k,0,0),new Vector3D(0,0,.012*k),.35);
                foreach(int s in both){tube(c,.9,new[]{s*.128,.050,.030,.018,.050,s*.112,-.110,.060,.014,.034});for(int j=0;j<5;j++)Quill(j%2==0?"#F4F1E6":h,c,at(s*.140,.075+.012*j,.02-.012*j),at(s*(.215+.012*j),.330-.060*j,-.15-.035*j),.032*k,new Vector3D(s,0,.4));}break;
            case "halfmask":
                hair="#2A3347";fabric.Add(hair);person(false,hair);tube(hair,1,new[]{0,.020,-.050,.138,.125,0,.100,-.028,.146,.150,0,.170,-.026,.100,.116});for(int j=0;j<7;j++)Quill(hair,hair,at(-.09+.03*j,.150,.03),at(-.16+.055*j,.265-.02*Math.Abs(j-2),-.02+.03*(j%2)),.040*k,new Vector3D(0,.6,1));
                tube(c,.9,new[]{0,-.185,.070,.060,.054,0,-.120,.062,.098,.090,0,-.055,.058,.112,.106});for(int j=-2;j<=2;j++)Rod(h,at(.026*j,-.075,.158-.006*j*j),at(.022*j,-.140,.140-.006*j*j),.006*k,.006*k,6);
                foreach(int s in both)tube(a,1,new[]{s*.10,-.06,-.03,.020,.016,s*.13,-.10,-.16,.022,.010,s*.17,-.22,-.24,.004,.004});break;
            case "beak": // Hawk visor.
                shell();slit(.030,.095,.016);tube(h,.9,new[]{0,.070,.120,.070,.050,0,.040,.190,.046,.040,0,-.020,.245,.020,.022,0,-.070,.250,.001,.001});for(int j=0;j<7;j++){double t=(j-3)*.30;Quill(j%2==0?h:a,c,at(.09*Math.Sin(t),.170,-.02),at(.17*Math.Sin(t),.310-.02*Math.Abs(j-3),-.18),.040*k,new Vector3D(0,1,.6));}break;
            case "flamehair":
                person(true,"#8A3A1E");for(int r=0;r<3;r++)for(int j=0;j<8;j++){double t=(j-3.5)*.44+r*.2,sx=Math.Sin(t);string f=(j+r)%3==0?"#FFE07A":(j+r)%2==0?"#F0541E":"#FFA22E";tube(f,1,new[]{.100*sx,.110+.030*r,-.030-.03*r,.042,.036,.150*sx,.215+.045*r,-.080-.03*r,.036,.030,.165*sx+.02,.330+.060*r-.03*Math.Abs(j-3.5),-.130-.03*r,.001,.001});}
                tube("#F0541E",1,new[]{0,.030,-.050,.136,.122,0,.110,-.030,.142,.142,0,.170,-.030,.090,.100});tube(c,.9,new[]{-.140,.070,.020,.012,.016,0,.080,.156,.014,.018,.140,.070,.020,.012,.016});Egg(h,x,y+.086*k,z+.172*k,.022*k,.026*k,.012*k);break;
            case "crescent": // Twin moon blades meet over a narrow visor.
                shell();slit(.010,.080,.014);foreach(int s in both)Sheet(h,c,10,4,(u,v)=>{double t=-.35+2.15*v,g=.050*Math.Sin(Math.PI*Math.Min(1,.15+.85*v));return at(s*(.125+(.150+g*(u-.5)*2)*Math.Sin(t)*.85),.080+.235*(1-Math.Cos(t))*.75+g*(u-.5)*Math.Cos(t),-.020);},.012*k);
                Edge(h,hd,at(0,.150,.140),at(0,-.150,.150),new Vector3D(.018*k,0,0),new Vector3D(0,0,.030*k),.5);break;
            case "drake": // Face looks out of open jaws.
                shell();slit(-.005,.085,.018);tube(c,.9,new[]{0,.150,-.060,.130,.080,0,.160,.060,.110,.066,0,.130,.170,.074,.044,0,.105,.250,.042,.026});foreach(int s in both){Egg(ink,x+s*.076*k,y+.205*k,z+.095*k,.024*k,.020*k,.026*k);Egg(gold,x+s*.084*k,y+.208*k,z+.104*k,.016*k,.014*k,.018*k);tube(h,1,new[]{s*.080,.200,-.040,.026,.026,s*.125,.270,-.130,.020,.020,s*.110,.330,-.230,.001,.001});for(int j=0;j<4;j++)Rod(teeth,at(s*(.076-.012*j),.095,.110+.038*j),at(s*(.074-.012*j),.050,.115+.038*j),.010*k,0,6);}
                tube(cd,.9,new[]{0,-.165,.030,.100,.080,0,-.150,.120,.074,.034,0,-.135,.190,.036,.020});break;
            case "dome": // Low armoured head behind a high collar.
                tube(c,.90,new[]{0,-.120,0,.150,.150,0,.020,0,.170,.170,0,.110,-.006,.140,.146,0,.160,-.010,.060,.066});slit(.015,.110,.020);Turned(h,hd,x,y,z-.020*k,k,.018,-.300,.215,.200,-.090,.262,.245);for(int j=0;j<3;j++)tube("#3A3F55",1,new[]{0,.150+.045*j,-.010,.050-.008*j,.050-.008*j,0,.172+.045*j,-.010,.050-.008*j,.050-.008*j});Egg(glow,x,y+.300*k,z-.010*k,.040*k,.040*k,.040*k);break;
            case "topknot":
                hair="#23202A";fabric.Add(hair);person(false,hair);tube(hair,1,new[]{0,.040,-.060,.134,.110,0,.120,-.040,.132,.130,0,.172,-.040,.080,.090});tube(hair,1,new[]{0,.170,-.050,.030,.030,0,.240,-.070,.022,.022,0,.270,-.030,.034,.026,0,.265,.030,.012,.010});tube(h,1,new[]{0,.196,-.058,.030,.030,0,.212,-.062,.030,.030});
                tube(c,.92,new[]{-.145,.060,-.010,.016,.030,-.090,.080,.125,.016,.032,0,.082,.156,.018,.036,.090,.080,.125,.016,.032,.145,.060,-.010,.016,.030});foreach(int s in both)Edge(h,hd,at(s*.020,.100,.165),at(s*.120,.245,.130),new Vector3D(.018*k,-.008*k,0),new Vector3D(0,0,.008*k),.5);
                foreach(int s in both)tube(hair,1,new[]{s*.012,-.070,.150,.012,.010,s*.045,-.082,.142,.010,.008,s*.080,-.125,.125,.001,.001});break;
            case "finvisor":
                shell();tube("#241F27",.9,new[]{-.125,.010,.070,.030,.040,-.070,.010,.138,.030,.044,0,.005,.158,.030,.046,.070,.010,.138,.030,.044,.125,.010,.070,.030,.040});tube(glow,1,new[]{-.120,.030,.100,.007,.007,-.050,-.010,.178,.007,.007,.020,.035,.186,.007,.007,.060,-.005,.172,.007,.007,.125,.025,.098,.007,.007});
                Edge(h,hd,at(0,.150,.120),at(.0,.420,-.230),new Vector3D(0,.030*k,.060*k),new Vector3D(.010*k,0,0),.35);foreach(int s in both)Edge(h,hd,at(s*.135,.030,.010),at(s*.225,.190,-.170),new Vector3D(0,.030*k,.012*k),new Vector3D(.008*k,0,0),.4);break;
            case "dive": // Round brass diving helm with side fins.
                Egg(c,x,y+.010*k,z,.195*k,.200*k,.195*k);Hoop(h,x,y+.010*k,z+.168*k,.112*k,.018*k);Egg("#15303A",x,y+.010*k,z+.150*k,.106*k,.106*k,.062*k);foreach(int s in both){Egg(glow,x+s*.036*k,y+.020*k,z+.204*k,.018*k,.024*k,.010*k);Sheet(h,a,6,7,(u,v)=>at(s*(.180+.165*u),(.110-.24*v)*(.40+.75*u),-.020-.10*u+.018*Math.Cos(v*14)*u));Egg(h,x+s*.180*k,y+.010*k,z+.060*k,.026*k,.044*k,.044*k);}
                Turned(h,hd,x,y,z,k,.014,-.215,.200,.190,-.150,.155,.145);Edge(h,a,at(0,.180,.060),at(0,.330,-.140),new Vector3D(0,.020*k,.060*k),new Vector3D(.010*k,0,0),.35);break;
            case "close": // T-slot helm with forward-swept horns.
                shell();tube(ink,.7,new[]{-.085,.020,.128,.020,.020,0,.020,.158,.024,.020,.085,.020,.128,.020,.020});tube(ink,.7,new[]{0,.020,.158,.016,.014,0,-.130,.134,.014,.014});foreach(int s in both){Egg("#FFB14A",x+s*.048*k,y+.022*k,z+.166*k,.016*k,.010*k,.012*k);tube(h,1,new[]{s*.120,.120,-.040,.036,.036,s*.205,.190,-.060,.031,.031,s*.235,.280,.020,.021,.021,s*.190,.350,.110,.002,.002});}
                for(int j=0;j<4;j++)Edge(a,ad,at(0,.190-.02*j,.02-.06*j),at(0,.330-.05*j,-.06-.10*j),new Vector3D(0,.010*k,.040*k),new Vector3D(.014*k,0,0),.4);break;
            case "bucket": // Flat-topped great helm.
                tube(c,.90,new[]{0,-.185,.010,.140,.140,0,0,.004,.156,.162,0,.150,-.004,.150,.156,0,.185,-.006,.140,.146});Turned(h,hd,x,y,z-.006*k,k,.012,.150,.158,.164,.206,.154,.160);Turned(cd,cd,x,y,z-.006*k,k,.006,.196,.152,.158,.216,.080,.084,.222,.002,.002);tube(ink,.7,new[]{-.090,.040,.138,.034,.010,0,.040,.168,.034,.010,.090,.040,.138,.034,.010});
                Edge(h,hd,at(0,.180,.160),at(0,-.180,.150),new Vector3D(.020*k,0,0),new Vector3D(0,0,.016*k),.9);foreach(int s in both){tube(h,1,new[]{s*.020,.040,.182,.010,.010,s*.110,.072,.140,.010,.010});for(int j=0;j<6;j++)Egg(ink,x+s*(.040+.024*(j%3))*k,y-(.060+.036*(j/3))*k,z+(.158-.010*(j%3))*k,.008*k,.008*k,.010*k);}break;
            case "patch": // Scrap helm, one big lens and one small.
                tube(cd,.66,new[]{0,-.150,.010,.105,.110,0,-.020,.004,.142,.150,0,.120,-.008,.140,.150,0,.180,-.012,.095,.105});tube(c,.6,new[]{-.030,.080,.010,.120,.150,-.030,.150,0,.112,.140});
                Hoop(steel,x+.056*k,y+.020*k,z+.150*k,.052*k,.014*k);Egg(ink,x+.056*k,y+.020*k,z+.140*k,.050*k,.050*k,.024*k);Egg(glow,x+.056*k,y+.020*k,z+.158*k,.022*k,.022*k,.012*k);Egg(glow,x-.060*k,y+.012*k,z+.150*k,.018*k,.014*k,.014*k);tube(h,.7,new[]{0,-.150,.090,.060,.040,0,-.090,.120,.070,.034});
                tube(steel,1,new[]{-.130,.090,-.020,.012,.012,-.170,.260,-.060,.008,.008,-.165,.400,-.080,.005,.005});Egg(a,x-.165*k,y+.410*k,z-.080*k,.020*k,.020*k,.020*k);Edge(h,hd,at(.12,.10,-.02),at(.21,.27,-.13),new Vector3D(0,.028*k,.030*k),new Vector3D(.012*k,0,0),.7);break;
            case "sprint": // Teardrop racing helm.
                tube(c,1,new[]{0,.020,-.340,.010,.010,0,.050,-.220,.070,.072,0,.040,-.060,.138,.146,0,.010,.060,.130,.136,0,-.030,.140,.078,.084});tube(h,.9,new[]{-.118,.030,.050,.026,.036,-.070,.030,.140,.026,.038,0,.025,.172,.026,.040,.070,.030,.140,.026,.038,.118,.030,.050,.026,.036});foreach(int s in both)tube(ink,1,new[]{s*.020,.030,.206,.008,.008,s*.095,.055,.130,.008,.008,s*.140,.080,-.050,.006,.006});Edge(h,hd,at(0,.150,.030),at(0,.200,-.380),new Vector3D(0,.046*k,0),new Vector3D(.010*k,0,0),.4);break;
            case "bud": // Helm opens like a flower around the face.
                hair="#5A3A2E";fabric.Add(hair);person(true,hair);tube(hair,1,new[]{0,.020,-.050,.134,.120,0,.100,-.030,.138,.140});for(int r=0;r<2;r++)for(int j=0;j<6;j++){double t=(j+.5*r)*1.047+3.14;int m=r;if(m==0&&Math.Cos(t)>.80)continue;Sheet(m==0?a:ad,h,6,5,(u,v)=>{double w=Math.Sin(Math.PI*(.18+.80*v)),q=t+(u-.5)*1.15*w,rr=(.150-.012*m)*(1-.55*v*v);return at(rr*Math.Sin(q),.040+.290*v+(m==1?.030*v:0),rr*Math.Cos(q)-.010);},.006*k);}
                tube(c,.9,new[]{-.145,.050,-.010,.012,.020,0,.075,.158,.012,.020,.145,.050,-.010,.012,.020});foreach(int s in both)tube(hair,1,new[]{s*.105,-.02,-.050,.040,.030,s*.120,-.20,-.090,.034,.026,s*.100,-.40,-.110,.004,.004});break;
            case "runic": // Browed half-helm with a glowing mark.
                hair="#7A7F8C";fabric.Add(hair);person(false,hair);cap(.060,1.03);tube(h,.94,new[]{0,.052,-.010,.154,.168,0,.076,-.010,.154,.168});for(int j=-2;j<=2;j++)Edge(j%2==0?h:c,hd,at(.040*j,.090,.150-.010*j*j),at(.075*j,.310-.035*Math.Abs(j),.060),new Vector3D(.020*k,0,0),new Vector3D(0,0,.010*k),.4);Egg(glow,x,y+.105*k,z+.170*k,.018*k,.030*k,.010*k);
                foreach(int s in both)tube(c,.85,new[]{s*.132,.050,.010,.016,.060,s*.122,-.120,.040,.012,.040});for(int j=-2;j<=2;j++)tube(hair,1,new[]{.026*j,-.085,.118-.005*j*j,.022,.016,.018*j,-.190,.122,.004,.004});break;
            case "witch": // Steel-banded pointed hat with a wide brim.
                fabric.Add("#E9E2EE");person(false,"#C9BDD4");tube("#E9E2EE",1,new[]{0,.020,-.055,.138,.122,0,-.140,-.090,.120,.080,0,-.300,-.110,.060,.040});
                Turned(a,ad,x,y,z-.010*k,k,.010,.085,.310,.295,.118,.230,.220,.122,.130,.135);tube(a,1,new[]{0,.110,-.010,.152,.156,0,.220,-.020,.110,.114,.020,.350,-.060,.070,.072,.060,.470,-.140,.034,.034,.070,.520,-.240,.003,.003});tube(c,.94,new[]{0,.124,-.010,.158,.162,0,.166,-.014,.142,.146});for(int j=-2;j<=2;j++)Edge(h,hd,at(.045*j,.130,.152-.012*j*j),at(.062*j,.250-.03*Math.Abs(j),.130-.012*j*j),new Vector3D(.018*k,0,0),new Vector3D(0,0,.008*k),.3);Turned(h,hd,x,y,z-.010*k,k,.012,.076,.316,.301,.094,.306,.291);break;
            case "hornskull":
                tube(bone,1,new[]{0,-.055,.030,.085,.085,0,.015,.006,.122,.135,0,.085,-.012,.140,.158,0,.160,-.018,.095,.115,0,.185,-.018,.040,.050});tube(bone,.8,new[]{0,-.185,.085,.048,.036,0,-.145,.062,.080,.066,0,-.105,.030,.094,.080});
                foreach(int s in both){Egg(ink,x+s*.054*k,y+.016*k,z+.120*k,.040*k,.034*k,.036*k);Egg("#FF8A4A",x+s*.054*k,y+.014*k,z+.146*k,.015*k,.015*k,.013*k);tube(h,1,new[]{s*.100,.110,-.020,.036,.036,s*.190,.120,-.090,.032,.032,s*.250,.210,-.100,.024,.024,s*.225,.350,-.040,.014,.014,s*.165,.430,.010,.001,.001});}
                for(int j=-3;j<=3;j++){Rod(teeth,at(j*.017,-.072,.120-.0022*j*j),at(j*.017,-.100,.120-.0022*j*j),.0085*k,.0075*k,6);Rod(teeth,at(j*.016,-.136,.120-.002*j*j),at(j*.016,-.108,.120-.0022*j*j),.0075*k,.007*k,6);}
                tube(c,.92,new[]{0,.070,-.030,.152,.166,0,.140,-.030,.136,.150,0,.200,-.034,.070,.080});break;
            }
        }

        // One or more signature details per die, attached to the chest.
        void Feature(string name,Seat trunk,double W,double G){
            switch(name){
            case "embers":for(int j=0;j<5;j++){double t=(j-2)*.42;Tube("#FF9A3D",1,.118*W*Math.Sin(t),.700+.02*(j%2),.098*W*Math.Cos(t),.006,.006,.090*W*Math.Sin(t),.640,.094*W*Math.Cos(t),.006,.006);}
                for(int j=-2;j<=2;j++){Bone(trunk.g,P(j*.05,.78,-.09),new Vector3D(.3,0,1),5,-10,16,-10,25,j);Tube(j%2==0?"#F0541E":"#FFA22E",1,j*.045*W,.770,-.080*W,.022,.018,j*.075*W,.880,-.125,.026,.016,j*.090*W+.01,1.000-.03*Math.Abs(j),-.120,.001,.001);Sit(trunk);}break;
            case "braid":Bone(trunk.g,P(0,.86,-.09),X1,3,14,22,-9,14,.8);for(int j=0;j<8;j++)Egg(j%2==0?"#D8C49A":"#BFA878",.012*(j%2==0?1:-1),.850-.038*j,-.108-.006*j,.022-.0012*j,.026,.020);Egg(h,0,.545,-.158,.018,.012,.018);break;
            case "quiver":Tube(leather,1,-.080*W,.590,-.115,.034,.034,-.020*W,.800,-.125,.042,.042);for(int j=0;j<4;j++){double q=(j-1.5)*.018;Rod("#A8854C",P(-.018*W+q,.79,-.125),P(.004*W+q*1.3,.915,-.130),.004,.004,6);Quill(h,a,P(-.002*W+q*1.2,.875,-.129),P(.010*W+q*1.4,.945,-.132),.014,Z1);}break;
            case "sheath":Tube(a,.8,.100*W,.600,.060,.014,.022,.125*W,.560,-.060,.014,.022,.140*W,.470,-.260,.013,.020,.145*W,.400,-.370,.010,.014);Tube(h,.8,.104*W,.596,.045,.017,.025,.110*W,.588,.015,.017,.025);break;
            case "swords":foreach(int s in both){var p=P(.120*W*s,.930,-.120);var q=P(-.085*W*s,.560,-.130);Tube(leather,.7,p.X,p.Y,p.Z,.020,.012,q.X,q.Y,q.Z,.014,.009);var d=p-q;d.Normalize();Rod(leather,p,p+d*.085,.012,.012,8);Tube(h,.8,p.X-.030,p.Y+.010*s,p.Z,.010,.010,p.X+.030,p.Y-.010*s,p.Z,.010,.010);Egg(h,p.X+d.X*.095,p.Y+d.Y*.095,p.Z,.015,.015,.015);}break;
            case "torn":case "cape":case "halfcape":{
                Bone(trunk.g,P(0,.81,-.05),X1,3.2,17,28,-9,14,.7);bool half=name=="halfcape",rag=name!="halfcape";double len=name=="torn"?.42:half?.60:.70;
                Sheet(ad,a,16,16,(u,v)=>{double q=half?-1+1.25*u:(u-.5)*2,cut=rag?1-.22*Math.Abs(Math.Sin(u*11))*v:1;return P(q*(.128+.100*Math.Pow(v,.8))*W,.826-.030*q*q*(1-v)-len*v*cut+.010*Math.Sin(q*8)*v,-.064-.030*Math.Cos(q*1.5)-.125*Math.Pow(v,1.4)+.080*q*q*(1-v*.45)+.026*Math.Cos(q*10)*v);},.008);
                foreach(int s in both)if(!half||s<0)Egg(h,.085*W*s,.820,.040,.021,.021,.013);
                if(half)Tube(h,1,-.085*W,.818,.046,.006,.006,0,.775,.108*W,.006,.006,.100*W,.690,.075*W,.006,.006);break;}
            case "plumes":foreach(int s in both){PlumeWing(trunk.g,s,P(.052*s,.755,-.070*W),h,a,c,.98);Sit(trunk);}break;
            case "webwings":foreach(int s in both){WebWing(trunk.g,s,P(.052*s,.755,-.070*W),c,a,bone,.96,false);Sit(trunk);}break;
            case "bladewings":foreach(int s in both){Bone(trunk.g,P(.05*s,.76,-.09),Z1,s*1.5,s*-14,s*24,s*9,s*-38);for(int j=0;j<5;j++){double t=.95-.34*j;var p=P(.050*s*W,.780-.028*j,-.090*W);Edge(j%2==0?h:c,cd,p,p+new Vector3D(s*(.40-.030*j)*Math.Cos(t),(.40-.030*j)*Math.Sin(t),-.110),new Vector3D(-Math.Sin(t)*s,Math.Cos(t),0)*.034,new Vector3D(0,0,.010),.68);}Egg(h,.055*s*W,.725,-.095*W,.034,.034,.026);Sit(trunk);}break;
            case "tailfan":for(int j=-3;j<=3;j++)Quill(j%2==0?h:a,c,P(.014*j,.580,-.066*W),P(.052*j,.330+.012*Math.Abs(j),-.190),.036,new Vector3D(0,.5,-1));break;
            case "scarf":
                Tube(a,1,0,.812,.004,.080*W,.070*W,0,.852,.006,.060,.058);Bone(trunk.g,P(-.03,.835,-.04),YAxis,9,-20,34,-18,-20,.8);
                foreach(int s in both)Sheet(a,ad,12,4,(u,v)=>P(-.03-.06*s*v-.02+(u-.5)*(.055+.03*v),.835-.12*v+.040*Math.Sin(v*6+s),-.045-.38*v),.005);break;
            case "tank":foreach(int s in both){Tube(h,1,.042*W*s,.600,-.120*W,.038,.038,.042*W*s,.780,-.120*W,.038,.038);Egg(steel,.042*W*s,.815,-.120*W,.016,.016,.016);}Tube(a,1,.042*W,.820,-.120*W,.010,.010,.110*W,.890,-.080,.010,.010,.090,.930,.060,.010,.010,.030,.925,.140,.010,.010);
                for(int j=0;j<6;j++)Egg("#D8F6FF",-.110-.035*(j%3),.900+.055*j,-.090+.030*(j%2),.016+.004*(j%3),.016+.004*(j%3),.016+.004*(j%3));break;
            case "chains":for(int j=0;j<16;j++){double t=j*.3927;Tube(j%2==0?steel:alloy,1,.146*W*Math.Sin(t),.700-.045*Math.Sin(t+.6),.012+.134*W*Math.Cos(t),.016,.010,.148*W*Math.Sin(t),.720-.045*Math.Sin(t+.6),.012+.136*W*Math.Cos(t),.016,.010);}break;
            case "exhaust":for(int j=0;j<3;j++){double q=.050+.034*j;Tube(steel,1,q*W,.700,-.115*W,.017,.017,q*W,.860+.030*j,-.135*W,.018,.018,(q+.040)*W,.930+.035*j,-.165*W,.022,.022);Egg("#FF9A3D",(q+.042)*W,.938+.035*j,-.168*W,.014,.010,.014);}break;
            case "jets":foreach(int s in both){Tube(c,.8,.060*W*s,.630,-.105,.034,.034,.066*W*s,.790,-.115,.024,.026);Egg(glow,.060*W*s,.610,-.105,.024,.020,.024);}break;
            case "roses":foreach(int s in both){a="#F2C3CE";Flower(.088*W*s,.800,.070*W,.30);a="#"+champions[figure].Split('|')[8].Split(',')[1];}Tube(c,1,-.100*W,.600,.060*W,.008,.008,-.020*W,.690,.112*W,.008,.008,.070*W,.780,.090*W,.008,.008);break;
            case "runes":Bone(trunk.g,P(0,.70,0),YAxis,60,120,220,30,90);for(int j=0;j<6;j++){double t=j*1.047;var p=P(.265*Math.Sin(t),.66+.05*(j%2),.265*Math.Cos(t));Edge(glow,h,p,p+new Vector3D(0,.085,0),new Vector3D(.020*Math.Cos(t),0,-.020*Math.Sin(t)),new Vector3D(.007*Math.Sin(t),0,.007*Math.Cos(t)),.5);}break;
            case "orbit":Bone(trunk.g,P(0,.92,-.10),Z1,20,60,150,20,60);for(int j=0;j<8;j++){double t=j*.785;Edge(j%2==0?h:glow,hd,P(.150*Math.Cos(t),.92+.150*Math.Sin(t),-.135),P(.205*Math.Cos(t),.92+.205*Math.Sin(t),-.135),new Vector3D(-Math.Sin(t),Math.Cos(t),0)*.020,new Vector3D(0,0,.007),.4);}break;
            case "rope":for(int j=0;j<4;j++){var l=new List<double>();for(int i=0;i<=12;i++){double t=i*.5236;l.AddRange(new[]{-.118*W+.012*j-.010*Math.Cos(t),.500+.056*Math.Sin(t),.020+.056*Math.Cos(t)+.008*j,.008,.008});}Tube(j%2==0?"#C9A968":"#A8854C",1,l.ToArray());}break;
            case "core":Egg(h,0,.715,.128*W,.050,.050,.018);Egg(glow,0,.715,.140*W,.034,.034,.018);break;
            }
        }
    }
}
