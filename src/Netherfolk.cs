using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media.Media3D;

// Original one-off sculpts. Every figure here has its own body plan, silhouette
// and colours, developed from its role on the board and not from a card print.
partial class Studio {
    static readonly HashSet<int> originals=new HashSet<int>{
        2,57,246,247,248,249,250,251,252,253,254,277,279,300,301,303,317,324,122,236,271,280,282,285,304,308
    };
    sealed partial class Carving {
        static readonly Vector3D X1=new Vector3D(1,0,0),Z1=new Vector3D(0,0,1);
        void Scheme(char finish,string main,string accent,string light){coat=finish;c=main;a=accent;h=light;}
        // Smooth limb through points, tapering from r0 to r1.
        void Path(string color,double r0,double r1,params double[] p){
            int n=p.Length/3;var v=new List<double>();
            for(int i=0;i<n;i++){double r=r0+(r1-r0)*i/(n-1.0);v.AddRange(new[]{p[3*i],p[3*i+1],p[3*i+2],r,r});}
            Tube(color,1,v.ToArray());
        }
        void Glare(double x,double y,double z,double r,string color){
            foreach(int s in both){Egg(ink,x*s,y,z,r*1.35,r*1.2,r);Egg(color,x*s,y,z+r*.55,r,r*.8,r*.75);Egg(ink,x*s,y,z+r*1.15,r*.28,r*.62,r*.3);}
        }
        void Flame(string color,string core,double x,double y,double z,double k){
            Tube(color,1,x,y,z,.030*k,.030*k,x+.012*k,y+.06*k,z,.052*k,.052*k,x-.012*k,y+.14*k,z,.032*k,.032*k,x+.015*k,y+.24*k,z,.001,.001);
            Tube(core,1,x,y+.01*k,z+.022*k,.018*k,.018*k,x,y+.06*k,z+.030*k,.028*k,.028*k,x,y+.14*k,z+.016*k,.001,.001);
        }
        void Pillar(int s,double x,double y,double z,double r,string color,string foot,double swing){
            Bone(root,P(x*s,y,z),X1,1.2*s,swing*.5*s,-swing*s,6,24,z);
            Tube(color,.85,x*s,y+.05,z,r*1.15,r*1.25,x*s*1.06,y*.55,z+.01,r*.85,r*.9,x*s*1.08,.045,z+.01,r,r);
            Tube(foot,.8,x*s*1.08,.006,z+.025,r*1.25,r*1.5,x*s*1.08,.050,z+.015,r*1.05,r*1.15);
        }
        void Original(int id){
            spec=new[]{id.ToString(),"","","wing","elf","hair"};kind=null;
            switch(id){
            case 2:Songweaver();break;case 57:Frostruff();break;
            case 246:RamBrute();break;case 247:StiltStalker();break;case 248:LivingGate();break;case 249:HollowKnight();break;
            case 250:SpringEye();break;case 251:Strategist();break;case 252:ToadMonk();break;case 253:HoodedNaga();break;
            case 254:LanternWyrm();break;case 277:ShrineSnail();break;case 279:DrillMole();break;case 300:Thicket();break;
            case 301:MothPrelate();break;case 303:LampTree();break;case 317:WalkingThrone();break;case 324:Candlebell();break;
            case 122:GraveMound();break;case 236:EmberRay();break;case 271:Percussion(0);break;case 280:Percussion(1);break;
            case 282:Percussion(2);break;case 285:BenchCrab();break;case 304:BoxJester();break;case 308:MaskTotem();break;
            }
            Body();TraitBase(id);Body();
        }
        // #57: a heavy-ruffed prowler with sabre teeth and a sickle tail.
        void Frostruff(){
            Scheme('f',"#8D99AB","#F0F3F4","#39445A");
            Bone(root,P(0,.33,0),X1,.9,9,-9,-8,12);var core=Here();trunkSeat=core;
            Tube(c,1,0,.36,-.33,.055,.065,0,.39,-.25,.095,.110,0,.36,-.10,.085,.095,0,.39,.05,.120,.140,0,.40,.16,.110,.130,0,.38,.24,.070,.085);
            for(int r=0;r<5;r++)for(int j=0;j<13;j++){
                double t=j*.483+r*.24,q=.105+.006*r,z=.24-.055*r;
                Quill((j+r)%3==0?h:r<2?a:c,a,P(q*Math.Sin(t),.39+q*Math.Cos(t),z),P((q+.115)*Math.Sin(t),.385+(q+.105)*Math.Cos(t),z-.10),.040,new Vector3D(Math.Sin(t),Math.Cos(t),.7));
            }
            for(int j=0;j<12;j++)Quill(h,c,P((j%3-1)*.035,.475,-.02-.022*j),P((j%3-1)*.055,.515,-.11-.024*j),.036,YAxis);
            foreach(int s in both)for(int f=0;f<2;f++){
                bool front=f==0;double z=front?.15:-.25,step=(front?.075:-.07)*s,lx=.085*s;
                Bone(root,P(lx,.36,z),X1,.6*s,front?18:-12,front?-40:30,7,28,f+s);var up=Here();
                if(front){
                    Path(c,.066,.034,lx*.9,.40,z,lx*1.1,.28,z-.025+step*.4,lx*1.15,.20,z+.01+step*.7);
                    Bone(up.g,P(lx*1.15,.20,z+.01+step*.7),X1,-.5*s,-24,30,-5,-24);
                    Path(a,.032,.024,lx*1.15,.205,z+.01+step*.7,lx*1.15,.11,z+.02+step,lx*1.15,.03,z+.03+step);
                }else{
                    Path(c,.080,.036,lx*.8,.40,z,lx*1.15,.30,z+.05+step*.3,lx*1.2,.20,z+.03+step*.5);
                    Bone(up.g,P(lx*1.2,.20,z+.03+step*.5),X1,-.5*s,20,-30,-5,-24);
                    Path(a,.034,.022,lx*1.2,.205,z+.03+step*.5,lx*1.2,.14,z-.05+step*.8,lx*1.2,.03,z-.005+step);
                }
                double foot=front?z+.045+step:z+.015+step;Egg(a,lx*1.17,.028,foot,.042,.030,.056);
                for(int j=-1;j<=1;j++)Tube(ink,1,lx*1.17+j*.021,.022,foot+.045,.008,.008,lx*1.17+j*.024,.004,foot+.082,.001,.001);
            }
            Bone(root,P(0,.38,-.32),YAxis,12,-16,30,-12,-16,.9);
            Tube(c,1,0,.38,-.31,.034,.034,.05,.41,-.41,.062,.062,.09,.53,-.48,.066,.066,.08,.66,-.45,.045,.045);
            Tube(a,1,.082,.62,-.46,.054,.054,.07,.72,-.42,.036,.036,.03,.80,-.33,.001,.001);
            // The head is carried low, below the shoulders.
            Bone(core.g,P(0,.40,.20),new Vector3D(1,.35,0),2.2,-20,26,-18,32,.4);headAt=P(0,.41,.37);
            Tube(c,1,0,.40,.18,.085,.095,0,.415,.27,.082,.084,0,.42,.34,.080,.074,0,.395,.40,.055,.046,0,.380,.47,.042,.034,0,.375,.51,.028,.024);
            Tube(a,1,0,.372,.40,.046,.026,0,.360,.48,.036,.020);Egg(ink,0,.392,.522,.018,.014,.012);
            Glare(.044,.435,.385,.014,"#E8954A");
            foreach(int s in both){
                Tube(h,1,.050*s,.475,.33,.034,.018,.085*s,.555,.30,.024,.012,.095*s,.630,.255,.001,.001);
                Path(h,.012,.006,.015*s,.460,.43,.050*s,.468,.39,.085*s,.440,.33);
                Tube(teeth,1,.026*s,.370,.475,.011,.011,.030*s,.310,.485,.008,.008,.026*s,.255,.465,.001,.001);
            }
            Bone(part,P(0,.365,.36),X1,1.5,13,24,12,8);
            Tube(c,1,0,.348,.35,.044,.024,0,.338,.43,.032,.018,0,.342,.49,.018,.010);
            headSeat=core;Body();
            for(int j=0;j<7;j++){double t=j*.9;Tube("#C6D9E6",.55,.27*Math.Sin(t),.0,.27*Math.Cos(t),.05,.045,.26*Math.Sin(t),.035+.012*(j%3),.26*Math.Cos(t),.028,.026);}
        }
        // #246: four pillar legs behind a hammer-faced siege prow.
        void RamBrute(){
            Scheme('h',"#2E6F73","#B8693A","#E8D9B4");
            foreach(int s in both){Pillar(s,.15,.27,.13,.060,c,a,24);Pillar(s,.13,.24,-.20,.052,c,a,-18);}
            Bone(root,P(0,.30,-.22),X1,1,12,-10,-10,12);var core=Here();trunkSeat=core;
            Tube(c,.92,0,.33,-.32,.09,.09,0,.38,-.20,.15,.14,0,.46,-.02,.19,.18,0,.47,.12,.17,.17,0,.42,.21,.11,.12);
            for(int j=0;j<5;j++)Tube(a,.7,0,.47+.018*j,-.27+.085*j,.10+.021*j,.095+.018*j,0,.49+.018*j,-.215+.085*j,.108+.021*j,.102+.018*j);
            Bone(core.g,P(0,.42,.16),X1,1.6,-22,18,-14,16,.4);headAt=P(0,.42,.42);
            Tube(c,.9,0,.43,.17,.10,.11,0,.41,.30,.085,.09);
            Tube(a,.42,0,.41,.29,.12,.13,0,.41,.36,.19,.17,0,.41,.46,.19,.17,0,.41,.49,.16,.14);
            for(int i=-1;i<=1;i++)for(int j=-1;j<=1;j+=2)Egg(gold,.10*i,.41+.09*j,.495,.022,.022,.016);
            Tube(h,.45,0,.41,.485,.075,.045,0,.41,.525,.060,.034);
            foreach(int s in both){Egg(ink,.115*s,.58,.36,.030,.026,.034);Egg("#FFB53A",.120*s,.585,.375,.018,.016,.024);}
        }
        // #247: a stilt-legged ambusher whose tail draws like a dart launcher.
        void StiltStalker(){
            Scheme('f',"#6F7F35","#D79A3E","#EFE6C4");
            foreach(int s in both){
                Bone(root,P(.05*s,.56,0),X1,1.4*s,10*s,-24*s,8,30);var up=Here();
                Path(c,.045,.018,.045*s,.58,0,.075*s,.44,.07,.085*s,.33,-.03);
                Bone(up.g,P(.085*s,.33,-.03),X1,-1*s,-10*s,26*s,-5,-28);
                Path(a,.017,.012,.085*s,.335,-.03,.085*s,.17,.0,.085*s,.02,.03);
                for(int j=-1;j<=1;j++)Path(a,.010,.002,.085*s,.018,.03,.085*s+.035*j,.014,.09,.085*s+.05*j,.004,.13);
            }
            Bone(root,P(0,.58,0),X1,1.5,-12,14,-10,18);var core=Here();trunkSeat=core;
            Tube(c,1,0,.57,-.17,.03,.03,0,.59,-.08,.085,.075,0,.62,.03,.095,.09,0,.67,.10,.05,.055);
            for(int r=0;r<4;r++)for(int j=-2;j<=2;j++)Quill((j+r)%2==0?a:c,h,P(.04*j,.675-.012*j*j,.05-.055*r),P(.055*j,.665-.012*j*j,-.09-.06*r),.036,new Vector3D(j*.3,1,0));
            foreach(int s in both){Bone(core.g,P(.085*s,.63,.04),Z1,4*s,-22*s,34*s,12*s,-30*s);for(int j=0;j<6;j++)Quill(j%2==0?c:a,h,P(.085*s,.64-.01*j,.05-.02*j),P((.20-.01*j)*s,.52-.02*j,-.10-.035*j),.030,new Vector3D(s,.5,0));}
            Bone(core.g,P(0,.58,-.15),X1,3,34,-58,10,-24,.7);
            Path(a,.026,.012,0,.58,-.15,0,.66,-.32,0,.86,-.36,0,.99,-.22,0,.98,-.08);
            Edge(bone,steel,P(0,.985,-.09),P(0,.95,.12),new Vector3D(.028,0,0),new Vector3D(0,.012,0),.25);
            Bone(core.g,P(0,.67,.09),X1,2.4,-18,24,-16,34,.4);headAt=P(0,.87,.17);
            Path(c,.044,.024,0,.65,.08,0,.72,.17,0,.79,.13,0,.86,.15);
            Egg(c,0,.875,.165,.045,.042,.055);Tube(h,1,0,.870,.20,.020,.018,0,.855,.33,.011,.010,0,.835,.47,.001,.001);
            Glare(.034,.888,.185,.012,"#F6D34A");
            for(int j=0;j<4;j++)Quill(a,h,P(0,.905,.14),P(0,1.0-.035*j,.02-.05*j),.018,X1);
        }
        // #248: a masonry arch that walks, with its own portcullis for a mouth.
        void LivingGate(){
            Scheme('s',"#59657F","#A4A08F","#E0B45A");
            foreach(int s in both){
                Bone(root,P(.23*s,.62,0),X1,.7*s,7*s,-13*s,4,18);
                for(int j=0;j<5;j++)Block(j%2==0?c:a,.25*s,.07+.115*j,0,.075+.006*(j%2),.053,.095+.006*(j%2));
                Block(a,.25*s,.025,.02,.095,.025,.125);
            }
            Bone(root,P(0,.62,0),X1,.8,-8,12,-7,14);var core=Here();trunkSeat=core;
            for(int j=0;j<=8;j++){double t=Math.PI*j/8;double x=.25*Math.Cos(t),y=.63+.21*Math.Sin(t);Tube(j%2==0?a:c,.45,x*.78,y-.05*Math.Sin(t),0,.055,.10,x*1.18,y+.06*Math.Sin(t),0,.062,.11);}
            for(int j=-2;j<=2;j++)Block(j%2==0?c:a,.105*j,.955,0,.036,.040,.090);Block(c,0,.905,0,.27,.020,.10);
            Egg(ink,0,.845,.105,.060,.050,.030);Egg(h,0,.845,.122,.042,.036,.026);Egg(ink,0,.845,.146,.010,.027,.008);headAt=P(0,.845,.10);
            foreach(int s in both){Path(gold,.010,.010,.27*s,.80,.10,.31*s,.76,.15,.31*s,.70,.15);Tube(h,.5,.31*s,.62,.15,.026,.026,.31*s,.69,.15,.030,.030);}
            Bone(core.g,P(0,.74,0),X1,1.5,-34,46,10,16,.5);
            for(int j=-2;j<=2;j++){Rod(steel,P(.066*j,.76-.015*j*j,.02),P(.066*j,.22,.02),.013,.013,8);Rod(steel,P(.066*j,.22,.02),P(.066*j,.15,.02),.018,0,6);}
            for(int j=0;j<3;j++)Rod(steel,P(-.15,.30+.14*j,.02),P(.15,.30+.14*j,.02),.011,.011,8);
        }
        // #249: empty armour kept upright by the blue fire inside it.
        void HollowKnight(){
            Scheme('m',"#7B2438","#D3A24B","#F0DFC0");
            Bone(root,P(0,.40,0),YAxis,4,-22,26,-10,12);var core=Here();trunkSeat=core;
            for(int j=0;j<9;j++){double t=j*.698;Edge(j%2==0?c:"#4B1626",a,P(.10*Math.Sin(t),.43,.08*Math.Cos(t)),P(.19*Math.Sin(t),.10+.05*(j%2),.16*Math.Cos(t)-.05),new Vector3D(Math.Cos(t),0,-Math.Sin(t))*.045,new Vector3D(Math.Sin(t),0,Math.Cos(t))*.010,.6);}
            Flame("#3FA9F5","#D8F6FF",0,.10,-.02,1.2);
            Tube(c,.8,0,.40,0,.085,.070,0,.47,0,.080,.066,0,.60,.01,.150,.110,0,.70,0,.140,.095,0,.74,0,.090,.070);
            Tube(a,.8,0,.42,0,.092,.077,0,.45,0,.092,.077);
            Edge(a,h,P(0,.47,.085),P(0,.70,.105),new Vector3D(.022,0,0),new Vector3D(0,0,.016),.6);
            Tube(a,1,0,.735,0,.095,.078,0,.79,-.005,.105,.088);Egg(ink,0,.79,0,.088,.010,.072);
            Bone(core.g,P(0,.78,0),Z1,4,-9,14,-22,20,.4);headAt=P(0,.88,.03);
            Flame("#3FA9F5","#D8F6FF",0,.77,0,1.45);foreach(int s in both)Egg(ink,.026*s,.875,.052,.012,.017,.012);
            foreach(int s in both){
                Bone(core.g,P(.17*s,.68,0),new Vector3D(1,.2*s,0),2*s,s>0?-112:-16,s>0?-34:12,-14,28,s);
                for(int j=0;j<3;j++)Tube(j==1?a:c,.8,(.155+.02*j)*s,.735-.03*j,0,.058,.074,(.185+.02*j)*s,.700-.03*j,0,.048,.072);
                Tube(c,.8,.215*s,.60,.0,.036,.036,.225*s,.54,.05,.040,.040,.215*s,.50,.14,.030,.030);Hand(s,.215*s,.495,.165,a,1.1,false);
                if(s<0){Tube(c,.7,-.235,.24,.19,.02,.02,-.235,.36,.20,.11,.022,-.235,.60,.20,.125,.022,-.235,.70,.19,.10,.02);Tube(a,.7,-.235,.33,.215,.02,.012,-.235,.48,.222,.055,.014,-.235,.62,.215,.02,.012);}
                else{Rod("#4A3530",P(.215,.40,.165),P(.215,.80,.165),.014,.014);Tube(a,.9,.215,.76,.165,.085,.085,.215,.80,.165,.075,.075,.215,.90,.165,.055,.055,.215,.93,.165,.02,.02);Egg(ink,.215,.755,.165,.070,.012,.070);}
            }
        }
        // #250: one great eye on three coiled spring legs.
        void SpringEye(){
            Scheme('h',"#E3C23B","#6A3FA0","#F7F1D8");
            for(int j=0;j<3;j++){
                double t=j*2.094+.52;double sx=Math.Sin(t),cz=Math.Cos(t);
                Bone(root,P(.09*sx,.46,.09*cz),new Vector3D(cz,0,-sx),3,16,-26,9,30,j);
                var v=new List<double>();for(int i=0;i<=22;i++){double q=i/22.0,w=q*25;double r=.13+.13*q;v.AddRange(new[]{r*sx+.040*Math.Cos(w)*cz,.46-.42*q,r*cz-.040*Math.Cos(w)*sx+.020*Math.Sin(w),.012,.012});}
                Tube(a,1,v.ToArray());Egg(c,.265*sx,.025,.265*cz,.050,.028,.050);
            }
            Bone(root,P(0,.50,0),new Vector3D(1,.6,0),3.5,-22,26,-18,30);var core=Here();trunkSeat=core;headAt=P(0,.62,.10);
            Egg(c,0,.62,0,.205,.195,.190);
            Egg(h,0,.63,.085,.150,.140,.125);Egg("#3FB6A8",0,.63,.150,.088,.088,.068);Egg(ink,0,.63,.192,.032,.062,.032);Egg("#FFFFFF",.035,.665,.208,.016,.016,.010);
            foreach(int v in both)Sheet(a,c,6,12,(p,q)=>{double t=(q-.5)*2.5,e=v*(.95-.42*p);return P(.212*Math.Sin(t)*Math.Cos(e),.62+.205*Math.Sin(e),.200*Math.Cos(t)*Math.Cos(e));},.010);
            foreach(int s in both){Path(a,.012,.007,.07*s,.79,.02,.12*s,.89,.05,.20*s,.95,.02);Egg(c,.20*s,.955,.02,.026,.026,.026);}
            for(int j=0;j<7;j++)Egg(a,.15*Math.Sin(j*2.4),.62+.15*Math.Cos(j*2.4),-.13,.026,.026,.020);
        }
        // #251: a great-headed octopus that never leaves its map table.
        void Strategist(){
            Scheme('h',"#D9694F","#F2E3CB","#2F6E77");
            Block("#6B4630",0,.315,.20,.28,.018,.15);Block("#E9DDB6",0,.336,.20,.24,.004,.12);
            foreach(int s in both)Rod("#6B4630",P(.22*s,0,.27),P(.20*s,.31,.25),.020,.018,8);
            for(int j=0;j<6;j++){double x=-.17+.068*j,z=.16+.07*(j%2);Tube(j%2==0?h:c,.9,x,.345,z,.020,.020,x,.375,z,.011,.011);Egg(j%2==0?h:c,x,.390,z,.014,.014,.014);}
            for(int j=0;j<6;j++){
                double t=1.35+j*.72,sx=Math.Sin(t),cz=Math.Cos(t);
                Bone(root,P(.08*sx,.28,-.08+.08*cz),new Vector3D(cz,.6,-sx),4,-12,18,8,20,j*.8);
                Path(c,.052,.006,.07*sx,.32,-.08+.07*cz,.20*sx,.14,-.08+.20*cz,.29*sx,.035,-.08+.27*cz,.36*sx,.05,-.08+.33*cz,.36*sx,.12,-.08+.36*cz);
            }
            Bone(root,P(0,.34,-.08),X1,2,-10,14,-14,22);var core=Here();trunkSeat=core;
            Tube(c,1,0,.27,-.08,.12,.11,0,.42,-.08,.105,.10,0,.53,-.07,.125,.115,0,.68,-.10,.195,.19,0,.83,-.14,.185,.185,0,.93,-.18,.09,.09);headAt=P(0,.56,.05);
            for(int j=0;j<8;j++)Egg(a,.13*Math.Sin(j*2.1),.80+.07*Math.Cos(j*1.7),.02-.02*(j%3),.018,.018,.012);
            Glare(.068,.55,.045,.024,"#F4D35E");Tube(gold,1,.068,.55,.082,.042,.042,.068,.55,.090,.042,.042);Path(gold,.004,.004,.108,.55,.08,.13,.46,.08,.09,.37,.06);
            for(int j=0;j<6;j++)Path(a,.013,.002,-.05+.02*j,.485,.035,-.065+.026*j,.42,.07,-.05+.02*j,.375+.01*(j%2),.06);
            foreach(int s in both){
                Bone(core.g,P(.10*s,.42,-.03),new Vector3D(1,.5*s,0),4*s,-50,44,12,20,s);
                Path(c,.042,.010,.09*s,.42,-.04,.24*s,.46,.06,.25*s,.55,.20,.15*s,.50,.29);
                if(s>0){Rod(gold,P(.15,.42,.29),P(.15,.72,.29),.008,.006,8);Sheet(h,a,6,4,(u,v)=>P(.15+.13*v,.71-.10*u,.29+.018*Math.Sin(v*6)),.004);}
            }
        }
        // #252: a broad four-armed toad in prayer beads, seated on a drum.
        void ToadMonk(){
            Scheme('h',"#3F8F62","#C98234","#F0E4B2");
            Tube("#8B2F2B",.95,0,.02,0,.25,.23,0,.13,0,.275,.255,0,.24,0,.25,.23);Tube(h,1,0,.235,0,.235,.215,0,.25,0,.235,.215);
            for(int j=0;j<16;j++){double t=j*.3927;foreach(int v in both)Egg(gold,.255*Math.Sin(t),.13+.085*v,.236*Math.Cos(t),.013,.013,.013);}
            foreach(int s in both){Path(c,.085,.045,.09*s,.33,-.02,.27*s,.35,.07,.22*s,.28,.20);Claws(.21*s,.268,.17,1.1,h,s);}
            Bone(root,P(0,.28,0),X1,1.4,-10,16,-12,14);var core=Here();trunkSeat=core;
            Tube(c,1,0,.25,-.01,.17,.15,0,.40,.01,.205,.185,0,.55,.0,.180,.155,0,.63,.0,.13,.115);Egg(h,0,.42,.055,.165,.155,.150);
            for(int j=0;j<13;j++){double t=(j-6)*.42;Egg(j==6?gold:"#8B2F2B",.165*Math.Sin(t),.575-.13*Math.Cos(t)*(Math.Cos(t)>0?1:.1),.03+.155*Math.Cos(t),.026,.026,.026);}
            foreach(int s in both)for(int f=0;f<2;f++){
                double y=.56-.13*f;Bone(core.g,P(.17*s,y,0),new Vector3D(1,.3*s,0),2*s,f==0?-70:24,f==0?-20:-58,14,24,f+s);
                Path(c,.050,.032,.15*s,y,0,.30*s,y-.05+.10*(1-f),.03,.33*s,y+.04+.13*(1-f),.13-.02*f);
                Tube(gold,1,.318*s,y+.0+.085*(1-f),.09,.042,.042,.326*s,y+.02+.10*(1-f),.11,.042,.042);Hand(s,.335*s,y+.06+.13*(1-f),.15,c,1.35,f==1);
            }
            Bone(core.g,P(0,.62,.0),X1,1.8,-10,14,-15,22,.4);headAt=P(0,.72,.12);
            Tube(c,1,0,.62,-.02,.13,.12,0,.68,.02,.185,.155,0,.735,.02,.170,.150,0,.79,-.01,.09,.09);
            Path(ink,.007,.007,-.165,.690,.08,-.08,.672,.158,.0,.668,.178,.08,.672,.158,.165,.690,.08);
            foreach(int s in both){Egg(c,.105*s,.815,.04,.058,.058,.055);Egg(gold,.112*s,.820,.066,.043,.043,.040);Egg(ink,.114*s,.820,.100,.030,.010,.010);}
            Tube(a,.8,0,.80,-.02,.055,.055,0,.86,-.02,.045,.045,0,.90,-.02,.012,.012);
        }
        // #253: a rearing hooded serpent with a glaive in each hand.
        void HoodedNaga(){
            Scheme('h',"#33407F","#E9E4F0","#E2542F");
            var v=new List<double>();for(int i=0;i<=20;i++){double t=i/20.0,q=t*9.2,r=.29*(1-.70*t);v.AddRange(new[]{r*Math.Sin(q),.05+.24*t*t,r*Math.Cos(q)-.02,.018+.062*Math.Min(1,t*2),.018+.060*Math.Min(1,t*2)});}
            Tube(c,1,v.ToArray());for(int i=2;i<20;i+=2)Egg(h,v[5*i],v[5*i+1]+v[5*i+4]*.75,v[5*i+2],.026,.018,.026);
            Bone(root,P(0,.28,-.03),X1,2,-14,18,-14,26);var core=Here();trunkSeat=core;
            Tube(c,1,v[100],.27,v[102],.080,.078,0,.40,-.05,.080,.075,0,.52,-.01,.105,.080,0,.61,0,.125,.080,0,.67,0,.055,.055);
            for(int j=0;j<7;j++)Egg(a,0,.35+.042*j,.035+.009*j,.060,.024,.034);
            foreach(int s in both){
                Bone(core.g,P(.12*s,.61,0),new Vector3D(1,.3*s,0),2*s,-78,-22,-14,26,s);var arm=Here();
                Path(c,.042,.026,.11*s,.62,0,.21*s,.54,.0,.25*s,.52,.12);Tube(h,.9,.10*s,.655,0,.055,.055,.17*s,.62,0,.048,.052);
                Hand(s,.25*s,.52,.145,c,1.05,false);Rod(ink,P(.25*s,.22,.10),P(.25*s,.74,.18),.013,.013);
                Sheet(a,steel,5,8,(p,q)=>P(.25*s+s*.095*p*Math.Sin(3.14*q),.72+.27*q,.178+.045*q-.03*p),.010);Egg(gold,.25*s,.725,.18,.022,.022,.022);
            }
            Bone(core.g,P(0,.65,0),X1,2.6,-20,30,-18,34,.5);headAt=P(0,.80,.09);
            Tube(c,1,0,.65,0,.055,.055,0,.74,-.01,.052,.050,0,.80,.03,.062,.056,0,.80,.10,.050,.036,0,.79,.15,.026,.020);
            Sheet(h,c,10,16,(p,q)=>{double t=(q-.5)*2,w=.20*Math.Sin(3.14*Math.Pow(p,.8))+.035;return P(w*t,.64+.27*p,-.045+.075*t*t-.02*Math.Sin(3.14*p));},.012);
            foreach(int s in both){Egg(a,.10*s,.80,-.022,.030,.044,.012);Egg(ink,.10*s,.80,-.010,.015,.026,.010);Rod(teeth,P(.018*s,.785,.135),P(.020*s,.735,.145),.007,0,6);}
            Glare(.040,.818,.085,.012,"#FFD24A");
        }
        // #254: a long sail-backed wyrm with candle horns and a lantern on its tail.
        void LanternWyrm(){
            Scheme('h',"#4C6B46","#C23C7C","#EFE4C2");
            Bone(root,P(0,.36,-.12),YAxis,7,-14,22,-9,22,1);
            Path(c,.095,.014,0,.36,-.12,.05,.29,-.32,.20,.24,-.46,.34,.34,-.42,.36,.52,-.32);
            Path(gold,.006,.006,.36,.52,-.32,.36,.47,-.27);Tube(gold,.7,.36,.34,-.27,.044,.044,.36,.355,-.27,.044,.044);Tube("#FFC95A",.8,.36,.355,-.27,.034,.034,.36,.44,-.27,.034,.034);Tube(gold,.7,.36,.44,-.27,.044,.044,.36,.475,-.27,.012,.012);
            foreach(int s in both){
                Bone(root,P(.09*s,.34,-.06),X1,.8*s,6*s,-16*s,6,30);
                Path(c,.080,.032,.07*s,.36,-.06,.15*s,.25,.02,.16*s,.13,-.07,.16*s,.03,-.02);Claws(.16*s,.024,-.01,1.15,h,s);
            }
            Bone(root,P(0,.36,-.08),X1,1.6,-11,16,-13,18);var core=Here();trunkSeat=core;
            Tube(c,1,0,.34,-.16,.09,.09,0,.40,-.06,.13,.125,0,.50,.03,.125,.115,0,.60,.05,.080,.080);
            for(int j=0;j<7;j++)Egg(h,0,.32+.045*j,.055+.018*j-.002*j*j,.075-.004*j,.028,.050);
            // Tall dorsal sail with ribs.
            Sheet(a,"#7E2453",10,14,(p,q)=>P(.012*Math.Sin(q*9),.38+.22*q+(.36*Math.Sin(3.14*Math.Min(1,.12+.86*q))-.02*Math.Abs(Math.Sin(q*18)))*p,-.20+.20*q-.12*p),.008);
            foreach(int s in both)WebWing(core.g,s,P(.085*s,.56,-.02),c,a,h,1.12,true);
            Sit(core);foreach(int s in both){Bone(core.g,P(.10*s,.48,.10),X1,2*s,22,-50,14,24);Path(c,.030,.016,.09*s,.49,.09,.15*s,.42,.15,.12*s,.42,.22);}
            Bone(core.g,P(0,.59,.06),X1,2.4,-24,30,-20,38,.6);headAt=P(0,.90,.24);
            Path(c,.078,.042,0,.57,.04,0,.68,.10,0,.79,.05,0,.88,.10,0,.90,.17);for(int j=0;j<6;j++)Egg(h,0,.63+.04*j,.14-.012*j*j+.05*j,.038,.022,.030);
            DrakeHead(0,.90,.23,1.15,c,h,h,"#FFC95A",false,0);headSeat=Here();
            for(int j=-2;j<=2;j++){double x=.036*j,y=.955-.006*j*j;Tube(h,1,x,y,.17,.013,.013,x*1.2,y+.07-.01*Math.Abs(j),.15,.012,.012);Flame("#FF8A3A","#FFF0B0",x*1.2,y+.072-.01*Math.Abs(j),.15,.28);}
        }
        // #277: a sage snail whose shell has grown into a tiered shrine.
        void ShrineSnail(){
            Scheme('h',"#D9B892","#2F8F93","#A8432F");
            Tube(c,1,0,.03,-.42,.012,.010,0,.055,-.28,.10,.050,0,.07,-.05,.145,.065,0,.08,.16,.125,.070,0,.10,.28,.075,.060);
            for(int j=0;j<11;j++)foreach(int s in both)Egg(h,(.10+.045*Math.Sin(j*.31))*s,.022,-.30+.055*j,.030,.018,.028);
            Bone(root,P(0,.12,-.08),X1,1.1,-8,10,-9,14);var core=Here();trunkSeat=core;
            Tube(a,.95,0,.11,-.10,.20,.20,0,.20,-.10,.225,.225,0,.29,-.10,.19,.19);
            for(int j=0;j<3;j++){
                double y=.29+.17*j,k=1-.24*j;
                Tube("#F2E6C8",.5,0,y,-.10,.125*k,.125*k,0,y+.10,-.10,.120*k,.120*k);
                Tube(h,.42,0,y+.095,-.10,.225*k,.225*k,0,y+.120,-.10,.19*k,.19*k,0,y+.175,-.10,.10*k,.10*k);
                foreach(int s in both)foreach(int q in both)Path(gold,.009,.002,.17*k*s,y+.105,-.10+.17*k*q,.21*k*s,y+.115,-.10+.21*k*q,.235*k*s,y+.155,-.10+.235*k*q);
                Egg(glow,0,y+.05,-.10+.125*k,.030*k,.036*k,.012);
            }
            Tube(gold,1,0,.79,-.10,.022,.022,0,.85,-.10,.030,.030,0,.95,-.10,.001,.001);
            Bone(root,P(0,.10,.20),X1,2.4,-22,26,-20,30,.4);headAt=P(0,.31,.32);
            Path(c,.080,.062,0,.10,.20,0,.20,.30,0,.30,.30);Egg(c,0,.315,.32,.070,.062,.070);
            foreach(int s in both){Path(c,.018,.011,.035*s,.35,.33,.065*s,.44,.36,.085*s,.52,.34);Egg(h,.085*s,.535,.345,.030,.030,.030);Egg(ink,.087*s,.537,.370,.013,.015,.010);Path("#F2E6C8",.014,.002,.022*s,.285,.385,.045*s,.21,.41,.030*s,.13,.40);}
        }
        // #279: a mole engineer, all shovel claws and drill snout.
        void DrillMole(){
            Scheme('f',"#7A4630","#F0B52E","#E9A6A0");
            foreach(int s in both){Bone(root,P(.10*s,.16,-.04),X1,.7*s,5*s,-14*s,5,22);Tube(c,1,.10*s,.20,-.05,.075,.085,.12*s,.09,0,.055,.06);Egg(h,.125*s,.03,.05,.055,.030,.085);}
            Bone(root,P(0,.20,-.04),X1,1.4,-14,22,-12,18);var core=Here();trunkSeat=core;
            Tube(c,1,0,.14,-.08,.16,.15,0,.30,-.05,.215,.195,0,.45,-.01,.195,.175,0,.57,.04,.13,.13);
            Tube(a,.9,0,.25,-.05,.219,.200,0,.29,-.05,.222,.202);Block(ink,0,.27,.150,.040,.032,.012);
            foreach(int s in both){
                Bone(core.g,P(.17*s,.44,.02),new Vector3D(1,.4*s,0),2.4*s,-58,48,14,26,s);
                Path(c,.070,.055,.15*s,.45,.0,.27*s,.38,.08,.27*s,.33,.18);Egg(h,.275*s,.32,.22,.085,.060,.070);
                for(int j=-2;j<=2;j++)Edge(bone,steel,P(.275*s+.034*j,.32,.27),P(.275*s+.050*j,.27-.006*j*j,.43),new Vector3D(.019,0,0),new Vector3D(0,.012,0),.5);
            }
            Bone(core.g,P(0,.54,.06),X1,2,-14,20,-15,24,.4);headAt=P(0,.58,.22);
            Tube(c,1,0,.54,.03,.13,.12,0,.58,.12,.120,.110,0,.565,.22,.070,.065);
            foreach(int s in both){Tube(ink,1,.055*s,.63,.185,.036,.036,.055*s,.63,.215,.036,.036);Egg("#8FE3FF",.055*s,.63,.218,.027,.027,.012);}
            Sheet(a,a,8,18,(p,q)=>{double t=q*6.283,r=.150*Math.Cos(p*1.5);return P(r*Math.Sin(t),.655+.105*Math.Sin(p*1.5),.09+r*Math.Cos(t));},.010);Tube(a,1,0,.652,.10,.170,.175,0,.665,.10,.168,.173);
            Tube(steel,1,0,.72,.225,.032,.032,0,.725,.262,.036,.036);Egg("#FFF0A8",0,.725,.265,.030,.030,.014);
            Bone(part,P(0,.56,.24),Z1,60,300,1400,0,80);
            Tube(steel,1,0,.56,.23,.070,.070,0,.56,.30,.058,.058,0,.56,.50,.001,.001);
            var w=new List<double>();for(int i=0;i<=24;i++){double q=i/24.0,r=.070*(1-q);w.AddRange(new[]{r*Math.Cos(q*22),.56+r*Math.Sin(q*22),.25+.23*q,.013*(1-q)+.002,.013*(1-q)+.002});}Tube(gold,1,w.ToArray());
        }
        // #300: a walking hedge. Only its eyes and two sickles leave cover.
        void Thicket(){
            Scheme('c',"#5E7034","#9DA84A","#C4572E");
            foreach(int s in both){Bone(root,P(.10*s,.16,0),X1,.8*s,8*s,-22*s,6,26);Path("#5B412D",.036,.026,.09*s,.20,0,.12*s,.10,.04,.12*s,.025,.0);for(int j=-1;j<=1;j++)Path("#5B412D",.018,.003,.12*s,.022,.02,.12*s+.05*j,.012,.10);}
            Bone(root,P(0,.20,0),new Vector3D(1,.5,0),1.5,-14,18,-14,24);var core=Here();trunkSeat=core;
            Egg(ink,0,.42,.0,.20,.23,.19);
            for(int r=0;r<8;r++)for(int j=0;j<18;j++){
                double t=(j+.5*(r%2))*.349,e=1.45-r*.36,sx=Math.Sin(t)*Math.Cos(e),sy=Math.Sin(e),cz=Math.Cos(t)*Math.Cos(e);
                if(cz>.62&&sy>-.12&&sy<.42)continue;var n=new Vector3D(sx,sy,cz);
                Quill((r*5+j)%4==0?a:c,a,P(.18*sx,.42+.21*sy,.17*cz),P(.18*sx,.42+.21*sy,.17*cz)+n*.12+new Vector3D(.03*Math.Sin(j*3),.05,0),.052,n);
            }
            for(int j=0;j<7;j++){double t=j*2.4;Egg(h,.20*Math.Sin(t),.46+.13*Math.Cos(j*1.9),.17*Math.Cos(t),.022,.022,.022);}
            Glare(.062,.455,.160,.024,"#FFE36A");headAt=P(0,.45,.18);
            for(int j=0;j<3;j++)Path("#5B412D",.015,.003,.05*(j-1),.60,-.02,.10*(j-1),.74,-.03,.15*(j-1)+.03,.86-.03*j,-.02);
            foreach(int s in both){
                Bone(core.g,P(.17*s,.40,.05),new Vector3D(1,.5*s,0),2.5*s,-70,56,14,24,s);
                Path("#5B412D",.030,.018,.15*s,.40,.05,.28*s,.36,.11,.29*s,.42,.23);Hand(s,.29*s,.43,.245,"#5B412D",.95,false);
                Rod(h,P(.29*s,.35,.25),P(.29*s,.52,.25),.013,.013);
                Sheet(steel,alloy,5,12,(p,q)=>{double t=q*3.3;double r=.115-.040*p*Math.Sin(3.14*q);return P(.29*s,.62-r*Math.Cos(t),.25+r*Math.Sin(t));},.008);
            }
        }
        // #301: a silk moth in vestments, swinging a censer.
        void MothPrelate(){
            Scheme('f',"#EFE3CF","#9C6BB0","#D9A441");
            Bone(root,P(0,.45,0),X1,2,-14,20,-14,24);var core=Here();trunkSeat=core;
            Tube("#6E4A80",1,0,.08,-.10,.02,.02,0,.20,-.05,.10,.09,0,.36,0,.115,.10,0,.50,.01,.10,.085);
            for(int j=0;j<5;j++)Tube(h,1,0,.15+.07*j,-.072+.018*j,.062+.014*j,.056+.012*j,0,.165+.07*j,-.068+.018*j,.066+.014*j,.060+.012*j);
            for(int r=0;r<3;r++)for(int j=0;j<14;j++){double t=j*.449+r*.2;Quill(c,h,P(.075*Math.Sin(t),.60-.03*r,.065*Math.Cos(t)),P(.165*Math.Sin(t),.555-.055*r,.150*Math.Cos(t)),.042,new Vector3D(Math.Sin(t),.7,Math.Cos(t)));}
            foreach(int s in both)for(int f=0;f<2;f++){
                Bone(core.g,P(.05*s,.54-.05*f,-.05),new Vector3D(0,1,.3*s),13*s,-30*s,46*s,14*s,-40*s,f*.4);
                double top=f==0?.98:.16,wide=f==0?.52:.38;
                Sheet(c,a,9,10,(p,q)=>{double k=Math.Sin(3.14*(.12+.76*q));return P(s*(.05+wide*p*(.55+.45*k)),.54-.05*f+(top-.52)*p*(f==0?.25+.75*q:1.0-.5*q)-(f==0?.22*p*(1-q):0),-.06-.10*p-.10*q*p);},.008);
                double ex=s*(.05+wide*.62),ey=.54-.05*f+(top-.52)*.40;Egg(a,ex,ey,-.115,.060,.060,.016);Egg(h,ex,ey,-.108,.038,.038,.016);Egg(ink,ex,ey,-.100,.018,.018,.016);
            }
            foreach(int s in both){
                Bone(core.g,P(.08*s,.52,.05),X1,3*s,-50,46,12,22,s);Path("#6E4A80",.022,.012,.07*s,.52,.05,.15*s,.44,.12,.10*s,.46,.22);
                if(s>0){Path(gold,.004,.004,.10,.46,.22,.10,.36,.25,.10,.27,.26);Tube(gold,1,.10,.19,.26,.022,.022,.10,.225,.26,.044,.044,.10,.265,.26,.020,.020);Egg(glow,.10,.226,.29,.022,.018,.016);}
            }
            Bone(core.g,P(0,.61,.02),X1,2,-12,16,-15,24,.4);headAt=P(0,.67,.08);
            Egg(c,0,.67,.03,.075,.068,.072);foreach(int s in both){Egg(ink,.045*s,.685,.075,.032,.036,.030);Egg(a,.050*s,.690,.082,.022,.026,.026);for(int j=0;j<7;j++)Quill(h,c,P((.03+.022*j)*s,.73+.020*j,.05+.006*j),P((.055+.028*j)*s,.715+.018*j,.10+.006*j),.010,YAxis);Path(h,.007,.003,.03*s,.72,.05,.10*s,.80,.07,.19*s,.86,.09);}
            // Split mitre.
            foreach(int s in both)Sheet(h,a,8,8,(p,q)=>P(.066*Math.Sin((q-.5)*2.7)*(1-.85*p*p),.72+.22*p,.02+s*(.055*Math.Cos((q-.5)*2.7)*(1-.5*p)+.01)),.010);
        }
        // #303: a dead tree in a robe of roots, hung with small lamps.
        void LampTree(){
            Scheme('s',"#24373D","#8FE0B8","#6C7F84");
            for(int j=0;j<9;j++){double t=j*.698;Bone(root,P(.08*Math.Sin(t),.14,.08*Math.Cos(t)),new Vector3D(Math.Cos(t),0,-Math.Sin(t)),1.2,-7,14,4,18,j);Path(c,.050,.006,.06*Math.Sin(t),.24,.06*Math.Cos(t),.15*Math.Sin(t),.08,.15*Math.Cos(t),.25*Math.Sin(t+.2),.03,.25*Math.Cos(t+.2),.34*Math.Sin(t+.3),.012,.34*Math.Cos(t+.3));}
            Bone(root,P(0,.20,0),X1,1.2,-11,15,-11,18);var core=Here();trunkSeat=core;
            Tube(c,.9,0,.16,0,.115,.11,0,.30,.01,.085,.08,0,.45,.0,.105,.09,0,.58,.01,.12,.10,0,.66,.02,.085,.08);
            for(int j=0;j<7;j++){double t=j*.9;Path(h,.012,.004,.09*Math.Sin(t),.22,.09*Math.Cos(t),.085*Math.Sin(t+.4),.40,.085*Math.Cos(t+.4),.11*Math.Sin(t+.7),.58,.10*Math.Cos(t+.7));}
            Egg(ink,0,.46,.085,.048,.070,.030);Egg(glow,0,.46,.095,.026,.040,.022);
            foreach(int s in both){
                Bone(core.g,P(.11*s,.57,0),new Vector3D(1,.3*s,0),2*s,-66,34,-12,24,s);
                Path(c,.036,.018,.10*s,.58,0,.23*s,.50,.03,.28*s,.40,.13);for(int j=-1;j<=1;j++)Path(c,.012,.002,.28*s,.40,.13,(.29+.03*j)*s,.36,.22,(.28+.05*j)*s,.27,.26);
            }
            Bone(core.g,P(0,.65,.02),X1,1.8,-10,14,-14,22,.4);headAt=P(0,.72,.10);
            Tube(c,.85,0,.63,.02,.062,.060,0,.71,.03,.075,.072,0,.78,.01,.058,.055);Glare(.032,.725,.088,.013,a);Path(ink,.006,.006,-.03,.68,.095,0,.672,.10,.03,.68,.095);
            foreach(int s in both){
                Path(c,.026,.006,.03*s,.77,.01,.14*s,.86,.0,.25*s,.90,-.02,.36*s,1.0,-.03);
                Path(c,.017,.003,.12*s,.85,0,.13*s,.95,.02,.09*s,1.05,.02);Path(c,.015,.003,.23*s,.89,-.02,.22*s,.99,-.03,.25*s,1.08,-.03);
                for(int j=0;j<3;j++){double x=(.14+.10*j)*s,y=.85+.032*j;Path(gold,.003,.003,x,y,.01,x,y-.05,.02,x,y-.08-.02*(j%2),.02);Egg(a,x,y-.11-.02*(j%2),.02,.024,.030,.024);}
            }
            Path("#D9F5E6",.004,.004,-.15,.60,-.10,-.21,.76,-.12,-.13,.92,-.13,0,.98,-.13);
            Path("#D9F5E6",.024,.010,0,.98,-.13,.13,.92,-.13,.21,.76,-.12,.15,.60,-.10);
        }
        // #317: a very small king on a very large walking throne.
        void WalkingThrone(){
            Scheme('m',"#A3263A","#D9B25A","#2B2433");
            foreach(int s in both)foreach(int f in both){
                Bone(root,P(.17*s,.30,.13*f),X1,1.4*s*f,12*s*f,-26*s*f,7,22);
                Path(a,.038,.026,.16*s,.32,.12*f,.25*s,.24,.18*f,.23*s,.11,.21*f,.25*s,.035,.24*f);Egg(a,.25*s,.030,.25*f,.050,.032,.055);Egg(c,.25*s,.24,.18*f,.036,.036,.036);
            }
            Bone(root,P(0,.30,0),X1,1,-9,13,-10,16);var core=Here();trunkSeat=core;
            Block(h,0,.335,0,.21,.045,.19);Block(c,0,.392,.01,.17,.020,.16);Block(a,0,.300,.0,.225,.012,.205);
            Tube(h,.42,0,.36,-.16,.19,.035,0,.70,-.19,.20,.035,0,.90,-.21,.15,.032);Tube(c,.42,0,.42,-.135,.145,.020,0,.68,-.160,.155,.020,0,.82,-.175,.115,.020);
            for(int j=-2;j<=2;j++)Edge(a,gold,P(.075*j,.88-.012*j*j,-.21),P(.10*j,1.06-.035*Math.Abs(j),-.23),new Vector3D(.026,0,0),new Vector3D(0,0,.016),.35);
            Egg(ink,0,.33,.196,.070,.040,.012);foreach(int s in both)Egg("#FFB53A",.10*s,.345,.194,.022,.018,.014);for(int j=-2;j<=2;j++)Rod(teeth,P(.024*j,.360,.200),P(.024*j,.325,.206),.010,0,6);
            foreach(int s in both){
                Bone(core.g,P(.21*s,.50,-.10),new Vector3D(1,.3*s,0),1.5*s,-44,58,12,18,s);
                Path(a,.034,.030,.20*s,.44,-.12,.24*s,.52,.0,.24*s,.51,.14);Hand(s,.24*s,.50,.19,a,1.9,s<0);
                if(s>0){Rod(h,P(.24,.36,.20),P(.24,.72,.20),.014,.014);Egg(a,.24,.76,.20,.055,.055,.055);Edge(c,a,P(.24,.80,.20),P(.24,.92,.20),new Vector3D(.022,0,0),new Vector3D(0,0,.022),.3);}
            }
            Bone(core.g,P(0,.42,-.02),X1,3,-14,18,-22,40,.6);headAt=P(0,.60,.04);
            Tube(c,1,0,.41,-.02,.085,.080,0,.50,-.03,.060,.055,0,.55,-.03,.035,.035);for(int j=0;j<10;j++){double t=j*.628;Egg("#F4EFE2",.072*Math.Sin(t),.535,-.03+.062*Math.Cos(t),.026,.020,.024);}
            Egg("#93A66B",0,.60,-.01,.062,.058,.058);Glare(.026,.610,.040,.012,"#FFE36A");Egg("#93A66B",0,.592,.058,.014,.022,.020);
            Tube(gold,1,0,.640,-.01,.055,.055,0,.665,-.01,.060,.060);for(int j=0;j<6;j++){double t=j*1.047;Edge(gold,brass,P(.057*Math.Sin(t),.66,-.01+.057*Math.Cos(t)),P(.070*Math.Sin(t),.725,-.01+.070*Math.Cos(t)),new Vector3D(Math.Cos(t),0,-Math.Sin(t))*.018,new Vector3D(Math.Sin(t),0,Math.Cos(t))*.005,.3);}
        }
        // #324: a drifting jelly lamp that burns with a dark flame.
        void Candlebell(){
            Scheme('e',"#CFE4F2","#E58FB4","#5C6FA8");
            for(int j=0;j<10;j++){double t=j*.628,r=.13+.03*(j%2);Bone(root,P(r*Math.Sin(t),.56,r*Math.Cos(t)),new Vector3D(Math.Cos(t),0,-Math.Sin(t)),7,18,-30,10,14,j*.7);
                Path(j%2==0?a:c,.018,.002,r*Math.Sin(t),.58,r*Math.Cos(t),(r+.05)*Math.Sin(t),.42,(r+.05)*Math.Cos(t),(r-.01)*Math.Sin(t),.27,(r-.01)*Math.Cos(t),(r+.05)*Math.Sin(t),.12+.05*(j%3),(r+.05)*Math.Cos(t));}
            Bone(root,P(0,.60,0),new Vector3D(1,0,.4),3,-16,20,-16,28);var core=Here();trunkSeat=core;headAt=P(0,.56,.12);
            Sheet(c,h,14,30,(p,q)=>{double t=q*6.2832,r=.265*Math.Sin(.10+1.62*p)*(1+.05*p*Math.Cos(t*10));return P(r*Math.Sin(t),.88-.30*(1-Math.Cos(1.62*p))-.02*p*Math.Cos(t*10),r*Math.Cos(t));},.012);
            for(int j=0;j<10;j++){double t=j*.628;Path(a,.010,.012,.05*Math.Sin(t),.885,.05*Math.Cos(t),.19*Math.Sin(t),.80,.19*Math.Cos(t),.268*Math.Sin(t),.61,.268*Math.Cos(t));}
            Tube(h,1,0,.40,0,.055,.055,0,.50,0,.095,.090,0,.60,0,.075,.070,0,.70,0,.05,.05);
            foreach(int s in both){Path(ink,.006,.005,.020*s,.522,.092,.042*s,.514,.088,.064*s,.524,.074);Path(a,.014,.004,.05*s,.44,.05,.10*s,.36,.12,.05*s,.30,.17);}Egg("#C24C7C",0,.482,.092,.012,.009,.008);
            Tube(gold,1,0,.875,0,.052,.052,0,.905,0,.060,.060);Flame("#3A1F55","#B07BE8",0,.90,0,.85);
        }
        // #122: a grave mound with several pairs of arms still digging.
        void GraveMound(){
            Scheme('s',"#5A4B3A","#A9B39A","#6F8F4E");
            Tube(c,1,0,.0,0,.33,.30,0,.10,0,.29,.26,0,.21,-.02,.20,.18,0,.29,-.04,.09,.08);
            for(int j=0;j<16;j++){double t=j*.41;Tube(j%3==0?a:c,.55,.29*Math.Sin(t),.02,.26*Math.Cos(t),.045,.04,.27*Math.Sin(t),.075,.24*Math.Cos(t),.026,.024);Quill(h,h,P(.22*Math.Sin(t*1.7),.17,.20*Math.Cos(t*1.7)),P(.25*Math.Sin(t*1.7),.27,.22*Math.Cos(t*1.7)),.012,X1);}
            Bone(root,P(0,.20,-.08),X1,1.4,-12,20,-12,30);var core=Here();trunkSeat=core;headAt=P(0,.62,.0);
            Tube(a,.5,0,.18,-.08,.135,.040,0,.56,-.07,.140,.040,0,.70,-.07,.115,.038,0,.77,-.07,.050,.030);
            foreach(int s in both){Egg(ink,.052*s,.60,-.030,.034,.040,.014);Egg("#B6F06A",.052*s,.60,-.020,.017,.020,.010);}
            Path(ink,.013,.013,-.07,.49,-.032,-.03,.465,-.030,.01,.49,-.030,.05,.462,-.030,.08,.49,-.032);Path(ink,.005,.003,.06,.74,-.035,.03,.68,-.032,.075,.64,-.032);
            for(int f=0;f<2;f++)foreach(int s in both){
                double x=(.17+.05*f)*s,z=.10-.16*f;Bone(root,P(x,.12,z),new Vector3D(1,.3*s,0),3*s,-44,50,12,40,f*1.3+s);
                Path(bone,.020,.014,x,.10,z,x*1.25,.29+.05*f,z+.02);Path(bone,.014,.013,x*1.25,.29+.05*f,z+.02,x*1.35,.42+.10*f,z+.14);Egg(bone,x*1.25,.29+.05*f,z+.02,.024,.024,.024);
                for(int j=-2;j<=2;j++)Path(bone,.009,.002,x*1.35,.43+.10*f,z+.15,x*1.35+.028*j,.49+.10*f,z+.18,x*1.35+.034*j,.48+.10*f,z+.24);
            }
        }
        // #236: a manta of cooling lava with a furnace mouth.
        void EmberRay(){
            Scheme('h',"#3A3036","#F0622B","#FFC65C");
            Bone(root,P(0,.50,0),X1,2.4,-14,18,-14,24);var core=Here();trunkSeat=core;headAt=P(0,.50,.27);
            Tube(c,1,0,.50,-.26,.03,.03,0,.52,-.12,.11,.075,0,.53,.06,.15,.10,0,.50,.20,.125,.075,0,.49,.27,.09,.045);
            foreach(int s in both){
                Bone(core.g,P(.10*s,.52,.0),Z1,11*s,-34*s,44*s,12*s,-46*s);
                Sheet(c,a,12,12,(p,q)=>P(s*(.09+.46*p),.52+.20*p*p+.02*Math.Sin(p*8),.22-.44*q*(1-.72*p)-.20*p),.016);
                for(int j=0;j<4;j++)Path(j%2==0?a:h,.012,.003,s*.11,.555,.12-.08*j,s*(.27-.01*j),.590,.03-.07*j,s*(.44-.03*j),.680,-.06-.03*j);
                Path(c,.030,.010,.08*s,.51,.24,.13*s,.53,.34,.10*s,.56,.42);
            }
            Sit(core);Egg(ink,0,.475,.27,.085,.040,.035);Egg(a,0,.472,.285,.068,.028,.028);Egg(h,0,.470,.300,.042,.016,.020);Glare(.085,.555,.225,.015,h);
            for(int j=0;j<5;j++)Tube(c,.6,0,.60,.10-.075*j,.040,.030,0,.655-.01*j,.085-.075*j,.012,.010);
            Bone(root,P(0,.50,-.24),YAxis,14,-24,40,-12,20,1);Path(c,.030,.008,0,.50,-.24,.05,.46,-.38,.16,.44,-.48,.27,.50,-.52);Flame(a,h,.27,.49,-.52,.75);
            Body();for(int j=0;j<6;j++){double t=j*1.05;Tube("#3A3036",.55,.15*Math.Sin(t),0,.15*Math.Cos(t),.055,.05,.14*Math.Sin(t),.05+.02*(j%2),.14*Math.Cos(t),.03,.028);}Tube(a,1,0,.0,0,.10,.10,0,.035,0,.085,.085);
        }
        // #271, #280, #282: instruments that play themselves.
        void Percussion(int n){
            if(n==0){
                Scheme('e',"#2B6C8A","#E9D8A6","#D98436");
                foreach(int s in both){Pillar(s,.20,.10,0,.028,h,a,10);Rod(h,P(.22*s,.06,0),P(.20*s,.86,0),.024,.022);Egg(a,.20*s,.88,0,.036,.036,.036);}
                Rod(h,P(-.24,.83,0),P(.24,.83,0),.022,.022);
                Bone(root,P(0,.83,0),X1,4,-26,34,16,20);trunkSeat=Here();headAt=P(0,.48,.06);
                Tube(a,1,0,.47,-.02,.02,.02,0,.47,-.01,.02,.02);for(int j=0;j<24;j++){double t=j*.2618;Egg(gold,.205*Math.Sin(t),.48+.205*Math.Cos(t),0,.032,.032,.026);}
                Egg(c,0,.48,0,.200,.200,.026);Egg(gold,0,.48,.018,.105,.105,.022);foreach(int s in both)Rod(ink,P(.08*s,.83,0),P(.08*s,.67,0),.005,.005,5);Glare(.045,.505,.040,.020,"#FFFFFF");Path(ink,.007,.007,-.045,.435,.040,0,.415,.043,.045,.435,.040);
                foreach(int s in both){Bone(root,P(.20*s,.60,.02),new Vector3D(1,.4*s,0),4*s,-60,40,12,24,s);Path(h,.020,.014,.20*s,.60,.02,.33*s,.50,.10,.29*s,.50,.25);Egg(a,.28*s,.50,.29,.045,.045,.045);}
            }else if(n==1){
                Scheme('m',"#B4552F","#5A2440","#F5C04E");
                foreach(int s in both){Bone(root,P(.07*s,.20,0),X1,2*s,10*s,-26*s,8,26);Path(a,.030,.024,.06*s,.25,0,.08*s,.12,.02,.08*s,.03,.0);Egg(a,.08*s,.028,.035,.045,.028,.068);}
                Bone(root,P(0,.72,0),Z1,6,-20,26,-14,18);var core=Here();trunkSeat=core;headAt=P(0,.50,.17);
                Tube(c,1,0,.20,0,.255,.245,0,.24,0,.225,.215,0,.40,0,.175,.165,0,.58,0,.150,.140,0,.68,0,.080,.080);Tube(h,1,0,.225,0,.244,.234,0,.25,0,.232,.222);Tube(h,1,0,.62,0,.132,.124,0,.64,0,.122,.116);
                Path(h,.022,.022,-.05,.68,0,-.06,.77,0,0,.82,0,.06,.77,0,.05,.68,0);
                Glare(.060,.50,.135,.024,h);for(int j=-3;j<=3;j++)Rod(teeth,P(.024*j,.405-.002*j*j,.166),P(.024*j,.365-.002*j*j,.176),.013,0,6);
                foreach(int s in both){Bone(core.g,P(.14*s,.50,0),X1,3*s,-72,44,12,22,s);Path(a,.028,.020,.14*s,.50,0,.27*s,.46,.04,.29*s,.54,.14);Hand(s,.29*s,.55,.16,a,1,false);if(s>0){Rod(bone,P(.29,.48,.16),P(.29,.78,.16),.011,.011);Egg(h,.29,.80,.16,.050,.050,.050);}}
            }else{
                Scheme('c',"#3C4A40","#C7B89A","#8C5FC0");
                for(int j=0;j<3;j++){double t=j*2.094;Bone(root,P(.12*Math.Sin(t),.24,.12*Math.Cos(t)),new Vector3D(Math.Cos(t),0,-Math.Sin(t)),2,9,-20,6,24,j);Path(c,.030,.018,.13*Math.Sin(t),.26,.13*Math.Cos(t),.24*Math.Sin(t),.18,.24*Math.Cos(t),.22*Math.Sin(t),.02,.22*Math.Cos(t));}
                Bone(root,P(0,.25,0),X1,2,-14,20,-12,22);var core=Here();trunkSeat=core;headAt=P(0,.42,.20);
                Tube(c,.95,0,.22,0,.12,.12,0,.34,0,.215,.21,0,.50,0,.225,.22,0,.54,0,.215,.21);Tube(a,1,0,.535,0,.218,.213,0,.555,0,.205,.20);
                for(int j=0;j<12;j++){double t=j*.5236;Path(h,.007,.007,.226*Math.Sin(t),.53,.221*Math.Cos(t),.200*Math.Sin(t+.26),.31,.196*Math.Cos(t+.26),.226*Math.Sin(t+.52),.53,.221*Math.Cos(t+.52));}
                Glare(.075,.43,.200,.026,"#B78BFF");Path(ink,.009,.009,-.06,.345,.205,0,.335,.215,.06,.345,.205);
                foreach(int s in both){Bone(core.g,P(.20*s,.45,0),X1,5*s,-40,46,12,20,s*1.5);Path(c,.030,.018,.20*s,.44,0,.36*s,.52,.02,.34*s,.68,.08);Rod(a,P(.35*s,.70,.10),P(.12*s,.86,.06),.011,.011);Egg(h,.11*s,.865,.06,.042,.042,.042);}
            }
        }
        // #285: a crab that wears its workbench and carries every tool it owns.
        void BenchCrab(){
            Scheme('e',"#B5533C","#5F7480","#E7C46B");
            foreach(int s in both)for(int j=0;j<3;j++){Bone(root,P(.16*s,.25,.08-.10*j),new Vector3D(.2,1,.3*s),2*(j%2==0?1:-1),-8*s,14*s,5,26*s,j);Path(c,.032,.006,.15*s,.26,.08-.10*j,.30*s,.33,.09-.14*j,.36*s,.16,.10-.17*j,.38*s,.005,.10-.18*j);}
            Bone(root,P(0,.26,0),X1,1.3,-9,13,-9,16);var core=Here();trunkSeat=core;headAt=P(0,.34,.22);
            Tube(c,1,0,.19,0,.16,.14,0,.27,0,.22,.19,0,.34,-.01,.19,.16);
            Block("#7B5233",0,.395,-.03,.25,.018,.15);foreach(int s in both)Block("#5C3B25",.20*s,.36,-.03,.018,.030,.13);
            Block(a,-.13,.445,-.04,.045,.030,.050);Rod(steel,P(-.13,.475,-.04),P(-.13,.535,-.04),.010,.010);Rod(steel,P(-.17,.53,-.04),P(-.09,.53,-.04),.007,.007);
            for(int j=0;j<3;j++)Tube(h,.8,.05+.06*j,.415,-.09,.022,.022,.05+.06*j,.46+.02*j,-.09,.018,.018);
            foreach(int s in both){Path(c,.016,.012,.055*s,.32,.16,.065*s,.39,.21,.065*s,.44,.22);Egg(bone,.065*s,.455,.22,.030,.030,.030);Egg(ink,.066*s,.457,.246,.012,.014,.010);}
            for(int f=0;f<2;f++)foreach(int s in both){
                Bone(core.g,P(.18*s,.30,.10),new Vector3D(1,.5*s,0),3*s,-52+20*f,40,12,24,f*1.4+s);
                double x=(.27+.05*f)*s,y=.42+.24*f,z=.24-.16*f;Path(c,.034,.020,.17*s,.30,.10,(.31+.06*f)*s,.36+.10*f,.15-.05*f,x,y,z);
                if(f==0){Tube(c,1,x,y-.01,z,.045,.040,x,y+.05,z+.06,.055,.045,x+.03,y+.10,z+.13,.002,.002);Tube(c,1,x-.04*s,y+.02,z+.04,.022,.022,x-.055*s,y+.06,z+.10,.016,.016,x-.03*s,y+.10,z+.13,.001,.001);}
                else if(s>0){Rod("#7B5233",P(x,y-.05,z),P(x,y+.20,z),.014,.014);Block(steel,x,y+.215,z+.01,.034,.034,.085);}
                else{Rod(a,P(x,y-.04,z),P(x,y+.18,z),.017,.014);foreach(int v in both)Path(steel,.015,.012,x,y+.17,z,x+.045*v,y+.21,z,x+.030*v,y+.28,z);}
            }
        }
        // #304: a grinning jester on a coil, fixed to its box.
        void BoxJester(){
            Scheme('c',"#6C2C8C","#F2A93B","#2FA58C");
            Block(a,0,.15,0,.20,.13,.20);foreach(int s in both)foreach(int q in both)Block(c,.19*s,.15,.19*q,.020,.145,.020);Block(c,0,.285,0,.215,.012,.215);Block(ink,0,.299,0,.17,.004,.17);
            foreach(int s in both)Edge(h,c,P(.07*s,.15,.205),P(.07*s,.23,.206),new Vector3D(.035,0,0),new Vector3D(0,0,.006),.05);Path(gold,.010,.010,.21,.15,0,.28,.15,0,.28,.22,0,.32,.22,0);Egg(h,.33,.22,0,.022,.022,.022);
            Bone(root,P(0,.28,-.21),X1,2,-16,-26,-8,20);Block(c,0,.42,-.215,.20,.14,.012);Block(h,0,.42,-.200,.15,.10,.006);
            Bone(root,P(0,.30,0),X1,5,-32,40,-22,36);var core=Here();trunkSeat=core;
            var v=new List<double>();for(int i=0;i<=30;i++){double q=i/30.0,w=q*28;v.AddRange(new[]{.085*Math.Cos(w),.30+.26*q,.085*Math.Sin(w),.013,.013});}Tube(steel,1,v.ToArray());
            Tube(c,1,0,.55,0,.10,.09,0,.62,0,.12,.10,0,.68,0,.05,.05);for(int j=0;j<12;j++){double t=j*.5236;Quill(j%2==0?a:h,c,P(.045*Math.Sin(t),.685,.045*Math.Cos(t)),P(.155*Math.Sin(t),.655,.14*Math.Cos(t)),.045,YAxis);}
            foreach(int s in both){Bone(core.g,P(.11*s,.63,0),Z1,8*s,-40*s,54*s,16*s,-30*s,s);Path(s>0?a:h,.028,.020,.10*s,.63,0,.23*s,.60,.05,.30*s,.69,.10);Hand(s,.31*s,.72,.11,"#F4EFE2",1.35,true);}
            Bone(core.g,P(0,.69,0),new Vector3D(.4,0,1),6,-16,20,-22,30,.7);headAt=P(0,.77,.08);
            Egg("#F4EFE2",0,.77,.01,.092,.092,.085);Glare(.036,.785,.080,.016,"#FF5A4A");Egg("#D6423C",0,.762,.100,.018,.018,.016);
            Path("#D6423C",.009,.009,-.060,.745,.070,-.03,.718,.086,.0,.708,.090,.03,.718,.086,.060,.745,.070);
            for(int j=-1;j<=1;j++){string q=j==0?c:j<0?a:h;Path(q,.056,.010,.05*j,.83,0,.12*j,.93+.05*(1-Math.Abs(j)),-.01,.22*j+.02,.92+.09*(1-Math.Abs(j)),.03);Egg(gold,.22*j+.03,.905+.09*(1-Math.Abs(j)),.035,.024,.024,.024);}
        }
        // #308: three carved faces that take turns speaking.
        void MaskTotem(){
            Scheme('s',"#8A5A36","#D8C9A3","#2E7E86");
            Tube(c,.7,0,0,0,.17,.15,0,.06,0,.15,.13);
            string[] paint={"#B5402F",h,"#D9A23A"};
            for(int j=0;j<3;j++){
                double y=.20+.255*j,k=1-.09*j;
                Bone(root,P(0,y,0),YAxis,(j%2==0?6:-6),j%2==0?-30:30,j%2==0?46:-46,j==1?-14:14,j%2==0?60:-60,j);if(j==2)headSeat=Here();if(j==0)trunkSeat=Here();
                Tube(c,.6,0,y-.13,0,.145*k,.125*k,0,y,0,.160*k,.140*k,0,y+.12,0,.145*k,.125*k);
                Tube(paint[j],.75,0,y-.11,.10*k,.06*k,.040,0,y,.115*k,.125*k,.050,0,y+.095,.10*k,.10*k,.040);
                foreach(int s in both){
                    if(j==1)Path(ink,.012,.012,.030*s,y+.030,.165*k,.055*s,y+.045,.165*k,.085*s,y+.030,.155*k);else{Egg(ink,.055*s,y+.032,.160*k,.032,.026,.014);Egg(j==0?"#FFE36A":"#FFFFFF",.055*s,y+.032,.170*k,.013,.013,.010);}
                    Edge(paint[j],a,P(.12*k*s,y+.02,.04),P((.25-.03*j)*s,y+.09-.07*j,.0),new Vector3D(0,.050,0),new Vector3D(0,0,.012),.4);
                    Path(a,.011,.008,.02*s,y+.070,.158*k,.06*s,y+(j==0?.088:.075),.160*k,.095*s,y+(j==0?.075:.085),.140*k);
                }
                Edge(a,c,P(0,y+.055,.155*k),P(0,y-.030,.200*k),new Vector3D(.018,0,0),new Vector3D(0,0,.012),.8);
                Egg(ink,0,y-.068,.155*k,.060*k,j==0?.014:j==1?.030:.022,.016);if(j!=1)for(int i=-2;i<=2;i++)Block(teeth,.021*i,y-.060,.166*k,.007,.009,.006);
            }
            headAt=P(0,.71,.13);Sit(headSeat);
            for(int j=-3;j<=3;j++)Quill(j%2==0?h:"#B5402F",a,P(.032*j,.82,0),P(.075*j,1.02-.014*j*j,-.03),.042,Z1);
        }
    }
}
