using System;
using System.Windows.Media.Media3D;
partial class Studio {
    sealed partial class Carving {
        // Curved overlapping vanes, with a folded central ridge and swept tip.
        void Vane(string light,string dark,Point3D start,Point3D end,double width,double bend,double curl){
            var n=new Vector3D(start.Y-end.Y,end.X-start.X,0);n.Normalize();
            Sheet(light,dark,8,6,(u,v)=>{
                double f=Math.Sin(Math.PI*(.025+.963*v));
                return start+(end-start)*v+n*((u*2-1)*width*Math.Pow(f,.68))+
                    new Vector3D(0,bend*f,curl*f+width*.52*(1-Math.Abs(2*u-1))*f);
            },.005);
        }
        void Jewel(Point3D p,double r,string rim,string inside){
            Egg(rim,p.X,p.Y,p.Z,r,r,r*.44);
            Egg(inside,p.X,p.Y,p.Z+r*.28,r*.76,r*.76,r*.4);
            Egg(bone,p.X-r*.22,p.Y+r*.32,p.Z+r*.64,r*.137,r*.111,r*.06);
        }
        void SkyPlumes(int s,bool fused){
            var baseP=P(.095*s,.724,-.046);
            Joint(baseP,new Vector3D(0,1,.41),s*13,37*s,-48*s);
            var pivot=P(.355*s,.94,-.155);
            Curve(fused?steel:"#2C9961",.056,.017,baseP,pivot,P(s*.686,.75,-.216));
            if(fused)for(int j=0;j<3;j++)
                Curve(ink,.031,0,P(s*(.29+.082*j),.94-j*.024,-.15),P(s*(.237+.085*j),.998-j*.026,-.175),P(s*(.22+.088*j),1.066-j*.033,-.18));
            else{
                Plate("#38AB6C","#104736",baseP,pivot,new Vector3D(.044*s,-.042,0),new Vector3D(0,0,.058));
                Vane("#259665","#123F30",pivot,P(.801*s,.778,-.221),.065,-.076,.04);
                Jewel(pivot+new Vector3D(0,0,.068),.042,ink,red);
            }
            Hinge(part,pivot,Z1,5*s,-19*s,26*s);
            for(int j=0;j<10;j++){
                double q=j/9.0;
                var tip=P(s*(.826-.49*q*q),.74-.603*q,-.184-.135*q);
                var from=P(s*(.352-.235*q),.929-.203*q,-.156+.075*q);
                Vane("#EFF7FF","#8EA2C5",from,tip,.059,.093,-.055);
                Vane("#CEDFFC","#7086AE",from,from+(tip-from)*.68+new Vector3D(0,.026,.067),.05,.062,-.035);
            }
            Body();
        }
        // Each cowl is built around the character's own silhouette and sightline.
        // Chin to hairline. The eye sockets, cheek planes and lips share one facial surface.
        void HeroPortrait(int id,double y0,string tone){
            bool wild=id==258,lady=id==216,hawk=id==215;
            string plane=wild?"#805038":lady?"#91A3A6":"#CB8960";
            string line=wild?"#27151A":"#311923";
            Func<double,double,double,Point3D> p=(x,y,z)=>P(x,y0+y,z);
            Tube(tone,.76,0,y0-.078,.07,.009,.017,0,y0-.066,.061,.033,.036,0,y0-.037,.044,.058,.061,0,y0-.007,.038,.071,.071,0,y0+.034,.026,.072,.077,0,y0+.071,.008,.063,.071,0,y0+.091,0,.026,.031);
            // Faceted nose with a separate bridge, nostrils, and a narrow lower lip.
            var tip=p(0,-.024,.129);
            Facet(tone,p(-.012,-.028,.108),tip,p(0,.014,.11));
            Facet(plane,p(0,.014,.11),tip,p(.012,-.028,.108));
            Facet(plane,p(-.012,-.028,.108),p(.012,-.028,.108),tip);
            Curve(line,.0026,.001,p(-.023,-.046,.099),p(-.009,-.043,.105),p(.005,-.044,.106),p(.023,-.045,.098));
            Rod(plane,p(-.009,-.051,.103),p(.009,-.051,.103),.002,.001);
            foreach(int s in both){
                var inner=p(.009*s,.002,.111);var outer=p(.056*s,.016,.088);
                var high=p(.036*s,.016,.105);var low=p(.031*s,-.003,.106);
                Fin(line,line,p(.004*s,0,.114),p(.063*s,.018,.087),.014,.007,.51);
                var front=Z1*.01;
                Facet(bone,inner+front,low+front,outer+front);
                Facet(bone,inner+front,outer+front,high+front);
                Egg(hawk?"#A90D26":line,.028*s,y0+.006,.119,.006,.008,.003);
                Egg(bone,.027*s,y0+.008,.122,.0015,.002,.001);
                Curve(hawk?"#B40F24":line,.005,.001,p(.006*s,.009,.119),p(.036*s,.024,.109),p(.065*s,.029,.08));
                if(wild){
                    Curve(line,.009,.002,p(.008*s,.011,.115),p(.039*s,.035,.105),p(.072*s,.049,.05));
                    Curve("#5D392A",.004,.001,p(.022*s,-.019,.108),p(.051*s,-.009,.095),p(.066*s,-.033,.061));
                    Rod(plane,p(.018*s,-.025,.108),p(.029*s,-.049,.095),.003,.001);
                    Rod(line,p(.005*s,.028,.108),p(.028*s,.053,.096),.003,.001);
                }
            }
        }

        void HeroCowl(int id,double y0,string suit,string armor){
            Func<double,double,double,Point3D> p=(x,y,z)=>P(x,y0+y,z);
            const string midnight="#111129",pale="#D3EAFA",teal="#006044",amber="#E2AD43",sepia="#604120";
            bool wild=id==258,bird=id==215,flame=id==216;
            if(id==217){
                // Clayman's face sits inside the front disk.
                foreach(int s in both){
                    Rod(ink,P(.008*s,.708,.305),P(.044*s,.734,.294),.009,.003);
                    Rod(bone,P(.012*s,.705,.311),P(.037*s,.723,.304),.005,.002);
                }
                Fin(ink,armor,P(0,.698,.309),P(0,.66,.29),.014,.006);
                return;
            }
            string skinTone=wild?"#A16B48":flame?"#D6E4DC":bird?"#FCD6A0":id==220?"#AC6957":id==257?"#EBBC88":midnight;
            Rod(suit,p(0,-.142,0),p(0,-.008,.005),.052,.049);
            if(wild||flame||bird||id==220||id==257)HeroPortrait(id,y0,skinTone);
            else{
                Tube(midnight,.85,0,y0-.077,.063,.026,.034,0,y0-.055,.035,.057,.063,0,y0+.012,.021,.076,.085,0,y0+.067,.006,.064,.073,0,y0+.091,0,.026,.031);
                foreach(int s in both){
                    Rod(midnight,p(.006*s,.001,.114),p(.068*s,.028,.079),.014,.009);
                    Rod(id==218?"#FFE596":"#FA264C",p(.014*s,.003,.126),p(.051*s,.022,.104),.006,.002);
                }
            }
            if(wild){
                Egg(midnight,0,y0+.067,-.014,.081,.069,.079);
                Fin(midnight,ink,p(0,.022,.112),p(0,.141,-.036),.069,.037,.31);
                foreach(int s in both)Fin(midnight,ink,p(.049*s,.054,.084),p(.071*s,-.028,.046),.017,.014);

                Fin(midnight,ink,p(0,-.05,.098),p(0,-.092,.082),.022,.013);
                foreach(int s in both){
                    
                    Rod("#431F1A",p(.025*s,-.013,.103),p(.066*s,-.027,.073),.004,.002);
                    for(int j=0;j<4;j++)Fin(midnight,ink,p(.017*s*j,.036,.082),p(s*(.012+.054*j),.18-.014*j,-.086),.037,.028);
                    Egg(suit,.072*s,y0-.002,.025,.014,.026,.014);
                }
                Hinge(part,p(0,.098,-.056),YAxis,6,36,22);
                Rod(sepia,p(0,.088,-.036),p(.058,.136,-.145),.032,.03);
                for(int j=0;j<8;j++)Vane(j%2==0?midnight:"#302939",ink,p(.043,.124,-.124),p(.262+j*.032,.054+.019*j,-.331),.062,.056*Math.Sin(j),.046);
                return;
            }
            if(flame){
                Fin(amber,sepia,p(0,.022,.119),p(0,.259,-.029),.043,.044,.27);
                Jewel(p(0,.049,.145),.015,sepia,"#58C1A0");
                foreach(int s in both){
                    for(int j=0;j<6;j++)Vane(j%2==0?"#191A28":"#323247",ink,p(.031*s,.056-.017*j,.012),p((.54-.023*j)*s,-.088-.026*j,-.135),.069,-.021,.038);
                    Plate(amber,sepia,p(.005*s,.071,.104),p(.483*s,-.064,-.127),YAxis*.029,Z1*.037,.25);
                    Fin(amber,sepia,p(.005*s,.019,.121),p(.159*s,.073,.047),.041,.025);
                    Fin(amber,sepia,p(.018*s,.041,.117),p(.263*s,.002,.023),.036,.016);
                }
                return;
            }
            Egg(id==220?steel:armor,0,y0+.048,-.006,.083,.073,.087);
            if(bird||id==219){
                string high=bird?"#40B976":"#2E8653",shade=bird?teal:midnight;
                Fin(high,shade,p(0,.007,.122),p(0,.219,-.071),.053,.052,.39);
                foreach(int s in both){
                    Fin(high,shade,p(.013*s,.029,.115),p(.173*s,.169,-.031),.041,.037);
                    Fin(high,shade,p(.079*s,.043,.041),p(.04*s,-.067,.087),.029,.025);
                    if(bird)for(int j=0;j<4;j++)Vane(pale,alloy,p(.067*s,.041-.018*j,.002),p((.133+.006*j)*s,.125-j*.044,-.111),.023,.014,.02);
                    else Curve(red,.008,.002,p(.024*s,.028,.141),p(.035*s,.08,.102),p(.014*s,.145,.035));
                }
                if(!bird){
                    Fin(teal,midnight,p(0,-.015,.122),p(0,-.09,.07),.034,.022);
                    foreach(int h in both)Fin(teal,midnight,p(.014*h,-.049,.112),p(.083*h,-.002,.079),.018,.012);
                }else{
                    foreach(int h in both){
                        Fin("#B61E33",midnight,p(.016*h,-.007,.118),p(.074*h,.027,.083),.009,.003);
                        Fin("#D5F5E9",teal,p(.042*h,.048,.118),p(.135*h,.141,-.017),.009,.005);
                    }
                }
            }else if(id==218){
                Jewel(p(0,.079,.084),.028,sepia,jade);
                Fin(amber,sepia,p(0,.089,.092),p(0,.01,.129),.021,.018);
                foreach(int h in both)for(int j=0;j<3;j++)Rod(sun,p(.017*h,-.012-.012*j,.131),p(.052*h,-.004-.011*j,.109),.004,.003);

                Fin(amber,sepia,p(0,.021,.126),p(0,-.067,.092),.038,.017);
                foreach(int s in both){
                    Curve(amber,.037,.001,p(.061*s,.059,.002),p(.187*s,.073,-.03),p(.33*s,.157,-.102));
                    for(int j=0;j<6;j++)Loop(sepia,p((.082+j*.027)*s,.058+.007*j,-.009-j*.009),new Vector3D(s,.28,-.32),.036-.003*j,.005,12);
                    Fin(amber,sepia,p(.022*s,.022,.111),p(.123*s,.068,.039),.031,.021);
                    Fin(gold,sepia,p(.088*s,.039,.032),p(.052*s,-.068,.094),.031,.019);
                }
            }else if(id==220){
                Egg(steel,0,y0+.052,.033,.092,.068,.102);
                Fin(navy,alloy,p(0,.026,.148),p(0,.124,-.031),.041,.023);
                foreach(int h in both)Rod(steel,p(.076*h,.021,.104),p(.089*h,.013,.012),.029,.026);
                Fin(bone,alloy,p(0,.017,.138),p(0,.119,-.033),.08,.031);
                Egg(ink,0,y0-.043,.106,.028,.013,.008);
                Rod(bone,p(-.022,-.038,.115),p(.022,-.038,.115),.004,.004);
                foreach(int s in both){
                    Rod(midnight,p(0,.012,.141),p(.086*s,.011,.109),.019,.016);
                    Rod("#69DEFF",p(.013*s,.012,.16),p(.068*s,.013,.134),.006,.004);
                    Fin(pale,alloy,p(.083*s,.043,.061),p(.077*s,-.068,.042),.028,.018);
                }
            }else if(id==256){
                Visage(p(0,0,0),"#88B4BA","#44657E",8,-.091,.082,.013,.013,.019,.08,.096,.083,.11,.053,.068,.066,.155,.029,.032,.048,.17,.004,.002,.007);
                Plate("#90BFC3","#446B85",p(0,-.022,.177),p(0,.163,-.043),X1*.089,Z1*.045,.46);
                foreach(int s in both){
                    Rod(gold,p(.041*s,.061,.113),p(.113*s,.179,-.014),.018,.002,7);
                    Curve(amber,.009,.002,p(.015*s,-.016,.138),p(.067*s,.043,.103),p(.082*s,.086,.049));
                    Fin(navy,midnight,p(.069*s,.023,.077),p(.025*s,-.075,.097),.021,.021);
                }
            }else{
                Block(navy,0,y0+.059,.058,.078,.049,.064);
                Fin("#6387BF",navy,p(0,-.006,.134),p(0,.098,.127),.094,.012,.29);
                foreach(int s in both){
                    Fin(steel,alloy,p(.07*s,-.021,.067),p(.121*s,.158,-.016),.029,.029);
                    Block(steel,.073*s,y0-.001,.041,.018,.038,.045);
                    Rod(navy,p(.004*s,.016,.144),p(.081*s,.027,.12),.021,.012,6);
                    Rod("#D5EBFF",p(.009*s,.012,.162),p(.056*s,.017,.144),.006,.003);
                }
            }
        }

        void InfernalGauntlet(){
            var upper=Here();var o=P(-.411,.652,.207);
            Func<double,double,double,Point3D> p=(x,y,z)=>o+new Vector3D(x,y,z);
            const string scale="#CC3544",low="#73182D",bright="#FB6871",coal="#17182A";
            Visage(o,scale,low,10,-.087,.015,.033,.044,.058,.033,.129,.117,.185,.029,.119,.099,.302,.058,.092,.057,.339,.062,.015,.01);
            Plate(coal,ink,p(0,.205,.168),p(0,.003,.349),X1*.137,YAxis*.044,.51);
            foreach(int s in both){
                Curve(coal,.038,.001,p(.096*s,.083,.086),p(.168*s,.144,.126),p(.202*s,.246,.197));
                Curve(bright,.029,.005,p(.106*s,.03,.044),p(.137*s,.096,.118),p(.094*s,.122,.243));
                Rod(coal,p(.104*s,.038,.219),p(.142*s,.074,.102),.025,.013);
                Rod("#FFDF42",p(.113*s,.044,.211),p(.149*s,.078,.115),.012,.003);
                Fin(low,coal,p(.089*s,.022,.038),p(.209*s,-.141,-.006),.062,.037);
                for(int j=0;j<8;j++){
                    double z=.107+.026*j;
                    Rod("#FFDB70",p(.09*s,-.026+.004*j,z),p(.081*s,-.09+.004*j,z+.014),.012,.001,5);
                }
            }
            Jaw(upper.g,p(0,-.071,.016),38);
            Visage(o,low,scale,8,.01,-.061,.069,.061,.14,-.132,.109,.064,.276,-.156,.067,.039,.334,-.103,.004,.004);
            Rod("#FF6E12",p(0,-.07,.091),p(0,-.136,.266),.061,.034);
            Egg("#FFCE37",o.X,o.Y-.083,o.Z+.185,.049,.048,.075);
            foreach(int s in both)for(int j=0;j<7;j++)Rod("#FFDF89",p(.078*s,-.134,.135+.023*j),p(.077*s,-.079,.144+.023*j),.009,.001,5);
            Sit(upper);snout=.335;
        }
        void HeroSuit(int id){
            const string shell="#D3E5FD",burnished="#AA6F28",shade="#452B21";
            if(id==216){
                Tube("#86152C",1,0,.409,0,.089,.078,0,.545,.012,.066,.059,0,.683,0,.106,.091,0,.761,0,.094,.069);
                foreach(int s in both){
                    Fin("#D24A47",wine,P(.073*s,.447,.041),P(.171*s,.552,-.038),.042,.024);
                    Curve(gold,.007,.003,P(.042*s,.465,.081),P(.083*s,.49,.06),P(.171*s,.552,-.038));
                    Fin(bone,alloy,P(.063*s,.745,.057),P(.167*s,.729,-.02),.037,.018);
                }
            }
            if(id==219){
                foreach(int s in both){
                    Egg(s<0?red:"#248355",.069*s,.698,.077,.082,.062,.048);
                    Fin(ink,navy,P(.108*s,.522,.031),P(.067*s,.387,.09),.041,.033);
                }
            }
            if(id==218){
                for(int k=0;k<3;k++){
                    double y=.456+.078*k;
                    Jewel(P(0,y,.145+k*.029),.043+k*.009,shade,k==2?jade:burnished);
                    Loop(sun,P(0,y,.167+k*.029),Z1,.041+k*.008,.009,18);
                }
                foreach(int s in both)for(int j=0;j<3;j++){
                    Curve(gold,.014,.006,P(.014*s,.571+.058*j,.182),P(.129*s,.59+.059*j,.156),P(.179*s,.653+.048*j,.072));
                }
            }
            if(id==220){
                for(int j=0;j<12;j++){
                    double t=j*Math.PI/6;
                    Rod("#53F4FF",P(.034*Math.Cos(t),.613+.034*Math.Sin(t),.342),P(.08*Math.Cos(t+.28),.613+.08*Math.Sin(t+.28),.323),.003,.001);
                }
                Fin(gold,brass,P(0,.515,.281),P(0,.323,.152),.066,.022);
            }
            if(id==256){
                foreach(int s in both){
                    Fin("#ECE6BE",burnished,P(.156*s,.76,.062),P(0,.623,.173),.066,.027);
                    Rod(burnished,P(.068*s,.474,.065),P(.129*s,.653,.103),.021,.031);
                    for(int j=0;j<4;j++)Jewel(P((.078+.014*j)*s,.509+j*.041,.091+.008*j),.021,gold,navy);
                    Fin(gold,brass,P(0,.637,.159),P(.138*s,.709,.109),.015,.02);
                }
            }
            if(id==257){
                Rod(shell,P(0,.557,.006),P(0,.756,0),.108,.163,12);
                foreach(int s in both){
                    for(int j=0;j<7;j++){
                        double a=j*.24;
                        Egg(alloy,.164*s*Math.Cos(a),.624-.167*Math.Sin(a),.068+.076*Math.Sin(a),.027,.023,.024);
                    }
                    Jewel(P(.109*s,.439,.104),.037,alloy,"#74789C");
                }
            }
            if(id==258){
                for(int j=0;j<5;j++)Rod(j%2==0?bone:"#CBBA99",P(0,.392+.022*j,0),P(0,.413+.022*j,0),.128,.134);
                Curve("#482930",.019,.015,P(-.164,.79,.05),P(-.059,.677,.174),P(.114,.547,.132),P(.156,.43,.015));
                for(int j=0;j<6;j++)Rod("#654739",P(-.199+j*.014,1.022-j*.027,-.091),P(-.19+j*.014,1.005-j*.027,-.09),.039,.039,10);
                foreach(int s in both)for(int j=0;j<3;j++)Fin("#703538","#542538",P(.051*s,.692+.024*j,.163),P((.114+.02*j)*s,.724+.024*j,.119),.015,.009);
            }
        }

        void HeroArm(int id,int s,Point3D sh,Point3D elbow){
            if(id==216||id==215||id==219){
                string color=id==216?"#91112D":id==215?"#137A51":"#167744";
                Rod(color,sh,elbow,.054,.041);
                Egg(color,sh.X,sh.Y,sh.Z,.066,.059,.067);
                if(id!=216)for(int j=0;j<4;j++)Vane(id==215?"#4EAB6A":"#368255",color,sh+new Vector3D(.024*s,-.022*j,.052),elbow+new Vector3D(.076*s,.087-.044*j,.018),.029,.021,.022);
            }
            if(id==217){
                Rod("#464541",sh,elbow,.113,.1,8);
                var cap=sh+new Vector3D(.099*s,.073,.014);
                Rod("#5D5C54",sh,cap,.144,.151,9);
                Rod("#B5A67C",cap,cap+new Vector3D(.031*s,.014,0),.154,.148,9);
            }
            if(id==218){
                Egg("#995C21",sh.X,.736,0,.126,.112,.129);
                Jewel(P(.206*s,.737,.127),.073,brass,gold);
                Loop(sun,P(.206*s,.737,.163),Z1,.056,.008,18);
                Plate(gold,brass,P(.177*s,.744,-.021),P(.745*s,.454,-.126),YAxis*.084,Z1*.037,.64);
                Rod(sun,P(.244*s,.759,-.009),P(.745*s,.454,-.126),.018,.001,6);
                Fin(gold,brass,P(.14*s,.676,.057),P(.355*s,.579,.071),.062,.056);
            }
            if(id==220){
                Egg("#EEF0EC",sh.X,.723,.021,.131,.105,.127);
                Fin(bone,alloy,P(.223*s,.72,.061),P(.343*s,.889,.022),.05,.047);
                Rod("#762569",sh,elbow,.107,.099);
                Egg(gold,elbow.X,elbow.Y,elbow.Z,.124,.113,.113);
            }
            if(id==256){
                Rod("#253D82",sh,elbow,.067,.053);
                Egg("#CFB360",sh.X,.717,.021,.098,.078,.099);
                Jewel(sh+new Vector3D(.018*s,.045,.112),.047,gold,"#8A4F15");
                Fin("#27689F",navy,sh,P(.29*s,.91,-.129),.057,.029);
            }
            if(id==257){
                Egg("#BACFE8",sh.X,.712,.006,.11,.094,.115);
                Rod(navy,sh,elbow,.068,.059);
            }
            if(id==258){
                var mid=sh+(elbow-sh)*.58;
                Egg("#9D6946",mid.X,mid.Y,mid.Z,.08,.102,.079);
                Egg("#612E33",.181*s,.722,.096,.023,.024,.009);
                Curve("#763438",.012,.003,P(.138*s,.738,.097),P(.201*s,.786,.062),P(.25*s,.764,.029));
            }
        }
        void HeroFigure(int id){
            bool bird=id==215,flame=id==216,rock=id==217,blade=id==218,fused=id==219,
                giant=id==220,spark=id==256,bubble=id==257,wild=id==258;
            string suit=bird?"#21955C":flame?"#8D1632":rock?"#56524C":blade?"#926630":fused?"#147549":giant?"#862D76":spark?"#153382":bubble?"#385495":"#A87150";
            string edge=bird?steel:flame?"#FFD58B":rock?"#BCA580":blade?sun:fused?ink:giant||spark?gold:bubble?"#BBDBFF":"#602A2C";
            string armor=giant?"#F5BB3B":rock?"#484747":blade?brass:suit;
            bool heavy=rock||giant||blade;
            double w=rock?.24:giant?.224:blade?.178:wild?.155:flame?.097:.128;
            double k=w/.127;
            double hy=rock?.735:giant?.864:.854;
            coat=wild?'h':rock?'s':'m';
            if(bird||fused)SkyPlumes(1,fused);
            if(bird)SkyPlumes(-1,false);
            if(fused){
                Joint(P(0,.444,-.049),YAxis,8,29,53);
                Point3D last=P(0,.444,-.049);
                for(int j=1;j<=20;j++){
                    double t=j/20.0;
                    var tip=P(.40*Math.Sin(4.44*t)-t*.074,.407-.403*Math.Sin(2.94*t),-.14-.125*Math.Sin(5*t));
                    Rod(ink,last,tip,.064-.039*t,.065-.042*t);
                    var top=tip+new Vector3D(.07*Math.Cos(4.44*t),-.07*Math.Sin(t*3),0);
                    Fin(red,wine,last,top,.048-.021*t,.045-.02*t);
                    Rod(ink,tip,top+new Vector3D(0,.047,-.053),.019,0);
                    last=tip;
                }
                foreach(int v in both)Fin(red,wine,last,last+new Vector3D(.052*v,.125,.02),.033,.021);
                Body();
            }
            if(bubble||flame)foreach(int s in both){
                Joint(P(.078*s,.745,-.047),X1,5,28,-27);
                Sheet(flame?ink:steel,flame?"#53142C":cobalt,12,10,(u,v)=>P(s*(.013+.09*u+v*(.18+.23*u)),.764-v*(flame?.29:.605)+.053*Math.Sin(u*6)*v,-.054-.26*v+.045*Math.Cos(10*u)*v));
                if(bubble){
                    var tank=P(.148*s,.896,-.096);
                    Rod(steel,P(.103*s,.44,-.103),tank,.078,.084,18);
                    Egg(alloy,tank.X,tank.Y,tank.Z,.086,.073,.085);
                    Rod(navy,tank-YAxis*.03,tank,.087,.089,18);
                    Loop(steel,tank,YAxis,.081,.009,18);
                    Curve(ink,.017,.017,P(.1*s,.461,-.099),P(.185*s,.399,.054),P(.143*s,.517,.102));
                }
                Body();
            }
            foreach(int s in both){
                double spread=(rock?.215:heavy?.157:fused?.065:.128)*s;
                var hip=P(.063*s,.436,0);
                var knee=P(spread*.84,.242,.067+.064*s);
                var foot=P(spread,.058,.044*s);
                Joint(hip,X1,.7*s,-13*s,28*s);
                double thigh=heavy?.088:wild?.076:.058;
                Rod(rock?armor:fused?ink:suit,hip,knee,thigh*1.14,thigh*.68,rock?6:14);
                Fin(rock?armor:suit,rock?ink:armor,hip+new Vector3D(0,0,.051),knee+new Vector3D(0,0,.032),thigh*.85,.044);
                Hinge(part,knee,X1,.4,10,35);
                if(rock){
                    Rod(armor,foot,knee,.125,.094,6);Rod(edge,foot,P(spread,.117,foot.Z),.141,.135,6);
                    Block(armor,spread,.052,foot.Z+.037,.103,.052,.125);
                }else{
                    Rod(fused?ink:suit,foot,knee,thigh*.59,thigh,12);
                    Egg(armor,spread,.043,foot.Z+.035,thigh*.84,.042,.084);
                    Fin(bubble?edge:armor,heavy?edge:ink,knee+new Vector3D(0,.046,.054),foot+new Vector3D(0,0,.058),thigh,.043);
                    Egg(suit,knee.X,knee.Y,knee.Z,.81*thigh,.05,thigh*.94);
                    if(!wild)Fin(edge,suit,knee+new Vector3D(0,.059,.04),knee+new Vector3D(0,-.04,.081),.034,.024);
                    if(bird||fused)for(int j=-1;j<2;j++)Rod(ink,P(spread+.021*j,.04,foot.Z+.072),P(spread+.034*j,.013,foot.Z+.17),.014,0);
                }
                Body();
            }
            Egg(fused||blade?ink:suit,0,.433,0,.102*k,.093,.083*k);
            Tube(rock||blade||fused?ink:suit,.88,0,.43,0,.098*k,.075*k,0,.533,0,.082*k,.067*k,0,.665,0,w,.091*k,0,.733,0,w,.079*k,0,.787,0,.045,.053);
            if(!flame&&!rock)foreach(int s in both)for(int j=0;j<3;j++){
                Egg(bird?steel:blade?brass:suit,s*.032*k,.506+.046*j,.069*k,.033*k,.029,.022);
            }
            if(!fused)Rod(wild?bone:edge,P(0,.425,0),P(0,.467,0),.103*k,.099*k,14);
            foreach(int s in both){
                string breast=bird?"#C5CCDE":armor;
                if(!flame&&!rock)Egg(breast,w*.48*s,.697,.065*k,w*.58,heavy?.078:.058,.047*k);
                if(!flame&&!rock)Fin(breast,rock?ink:edge,P(.003*s,.637,.097*k),P(w*1.03*s,.755,.076*k),.057,.042*k,.41);
                if(!wild&&!flame&&!rock)Curve(edge,.009,.006,P(.004*s,.636,.109*k),P(.077*k*s,.648,.112*k),P(w*s,.681,.083*k));
                if(wild||spark)Fin(edge,edge,P(s*w,.77,.1*k),P(0,.636,.13*k),.012,.013);
                if(blade)Jewel(P(s*w*.72,.722,.124*k),.031,sun,blade?jade:"#124B69");
                if(wild){
                    Curve(edge,.012,.007,P(.021*s,.717,.146),P(.116*s,.662,.137),P(.147*s,.716,.117));
                    Loop(edge,P(s*.16,.732,.092),Z1,.028,.009);
                }
                if(bird)for(int j=0;j<4;j++)Fin(suit,ink,P(w*s,.735-j*.023,.01),P((w+.127)*s,.782-.066*j,-.141),.031,.034);
            }
            if(rock){
                Egg("#433F3E",0,.686,.114,.216,.164,.132);
                Rod("#27272C",P(0,.703,.224),P(0,.703,.254),.109,.091,10);
                Egg("#A23145",0,.709,.261,.067,.064,.043);
                for(int s=-1;s<=1;s+=2){
                    Fin(armor,ink,P(.085*s,.684,.211),P(.22*s,.782,.088),.071,.058);
                    Curve(ink,.006,.003,P(0,.62,.244),P(.031*s,.558,.196),P(.087*s,.508,.137));
                }
            }
            if(giant){
                Egg("#D39D26",0,.637,.123,.281,.157,.132);
                foreach(int s in both){
                    Plate(bone,alloy,P(.011*s,.714,.243),P(.241*s,.788,.071),new Vector3D(0,.016,.006),new Vector3D(0,0,.02));
                    Curve(bone,.025,.02,P(.106*s,.624,.235),P(.214*s,.635,.194),P(.277*s,.687,.109));
                }
                Jewel(P(0,.613,.26),.125,bone,"#0984A6");
                foreach(int s in both){
                    Curve(bone,.012,.009,P(.022*s,.716,.254),P(.115*s,.77,.226),P(.185*s,.789,.153));
                    Curve(bone,.013,.007,P(.09*s,.65,.267),P(.185*s,.682,.237),P(.229*s,.656,.207));
                }
                Loop("#78F8FF",P(0,.613,.317),Z1,.081,.008,24);
            }
            if(blade){
                foreach(int s in both){
                    for(int t=0;t<3;t++)Loop(sun,P(s*(.065+.053*t),.681+.025*t,.168-.019*t),Z1,.038,.011,14);
                    Curve("#5EF3ED",.009,.008,P(.091*s,.631,.14),P(.121*s,.739,.159),P(.192*s,.745,.104));
                }
                Jewel(P(0,.636,.182),.048,sun,jade);
            }
            if(blade||spark||bubble)Jewel(P(0,.446,.102*k),.036,gold,sky);
            if(blade||spark||giant){
                for(int s=-1;s<=1;s+=2){
                    Vane(giant?bone:sun,brass,P(0,.633,.118*k),P((w+.033)*s,.791,.048*k),.029,-.014,.045);
                    if(blade)for(int j=0;j<3;j++)Fin(gold,brass,P(.023*s,.607-.047*j,.122),P(.124*s,.577-.043*j,.076),.039,.028);
                    if(giant)Fin(bone,gold,P(.154*s,.619,.197),P(.315*s,.334,-.069),.062,.039);
                }
            }
            if(wild){
                for(int j=-5;j<=5;j++)Rod(bone,P(j*.022,.768,.102),P(j*.023,.708+.009*Math.Abs(j),.167),.014,0);
                Curve(ink,.031,.024,P(-.208,1.04,-.088),P(0,.645,-.132),P(.286,.104,-.172));
                Vane(steel,ink,P(-.087,.815,-.114),P(.37,.008,-.193),.084,0,.016);
                Rod(gold,P(-.215,.754,-.115),P(.041,.899,-.115),.019,.02);
            }
            HeroSuit(id);
            foreach(int s in both){
                var shoulder=P(w*s,.696,0);
                Joint(shoulder,new Vector3D(1,.125*s,.22*s),s*2,fused&&s<0?14:bubble&&s<0?-9:flame||rock||spark?-27:-52,41);
                var elbow=P((w+(giant?.166:flame?.085:.116))*s,giant?.624:flame?.57:.532,bubble?.112:.056);
                var palm=P((w+(giant?.231:flame?.213:rock?.145:spark?.177:bubble?.048:.138))*s,giant?.835:flame?.587:bubble?.632:blade?.387:.48,bubble?.284:.235);
                if(fused&&s<0){
                    Egg(red,-.213,.716,.03,.105,.104,.11);
                    for(int j=0;j<3;j++)Fin(red,wine,P(-.162-.046*j,.752,.049),P(-.211-.078*j,.914-.028*j,-.021),.032,.051);
                    Curve(red,.084,.098,shoulder,P(-.261,.71,.036),P(-.398,.665,.162));
                    Hinge(part,P(-.398,.665,.162),X1,4,-21,56);
                    Hinge(part,P(-.398,.665,.162),YAxis,4,-26,14);
                    headAt=P(-.411,.65,.207);headSeat=Here();snout=.292;
                    InfernalGauntlet();
                    Body();continue;
                }
                double r=rock?.102:giant?.093:blade?.076:wild?.065:.048;
                Egg(armor,shoulder.X,.701,0,r*1.29,r*1.21,r*1.29);
                Rod(flame?bone:suit,shoulder,elbow,r,r*.76,rock?6:14);
                if(bird||fused){
                    var crest=shoulder+new Vector3D(.126*s,.076,-.049);
                    Vane(suit,ink,shoulder+new Vector3D(-.05*s,.016,.063),crest,.068,.017,.046);
                    
                    if(bird||fused)for(int j=0;j<4;j++)Fin(suit,ink,shoulder+new Vector3D(.054*s,-.037*j,.018),
                        shoulder+new Vector3D((.164-.012*j)*s,-.093-.06*j,-.051),.041,.033);
                }
                if(wild){
                    Egg(suit,shoulder.X,.708,.012,.098,.076,.085);
                    Loop("#592333",P(.181*s,.722,.096),Z1,.043,.012);
                    Curve("#692343",.013,.004,P(.19*s,.733,.097),P(.214*s,.696,.096),P(.262*s,.681,.039));
                }
                if(blade){
                    Rod(armor,shoulder,P((w+.094)*s,.783,0),r*1.04,r*1.51,8);
                    Egg(gold,(w+.084)*s,.768,0,.087,.088,.098);
                }
                HeroArm(id,s,shoulder,elbow);
                Hinge(part,elbow,X1,2,-14,31);
                Rod(flame?bone:bubble?steel:armor,elbow,palm,r*.79,r*1.24,rock?6:14);
                if(blade){
                    Jewel(elbow+new Vector3D(0,0,.088),.071,brass,gold);
                    Fin(sun,brass,elbow+new Vector3D(.038*s,.072,0),palm+new Vector3D(.056*s,-.072,.048),.06,.049);
                }
                if(giant){
                    Rod("#C39226",elbow,palm,.116,.103,12);
                    Rod(bone,elbow+new Vector3D(0,0,.114),palm+new Vector3D(0,0,.091),.016,.01,6);
                    Jewel(palm+new Vector3D(0,0,.094),.058,bone,"#78D8FF");
                }
                if(spark)Loop(gold,palm,elbow-palm,.069,.015,18);
                if(bird)for(int n=0;n<4;n++)Vane("#388955",ink,palm+new Vector3D(0,.049,.004),elbow+new Vector3D((.052+n*.027)*s,.025+n*.022,.06),.032,.021,.01);
                if(fused)for(int n=0;n<4;n++)Rod(steel,palm+new Vector3D((n-1.5)*.021,0,.015),palm+new Vector3D((n-1.5)*.046,-.139,.093),.014,.001);

                if(wild)for(int j=0;j<5;j++)Rod(j%2==0?bone:"#B3A58F",elbow+(palm-elbow)*(.38+.12*j),elbow+(palm-elbow)*(.51+.12*j),.063,.068,10);
                if(spark)for(int j=-1;j<2;j++)Fin("#4F9BDA",navy,palm+new Vector3D(.017*j,0,0),elbow+new Vector3D(.097*s,.135+j*.084,-.127),.026,.018);
                if(bubble){
                    Rod(steel,elbow,palm,.083,.073,14);
                    Rod(navy,elbow,elbow+(palm-elbow)*.19,.088,.09,14);
                }
                Rod(edge,elbow+(palm-elbow)*.79,palm,r*1.3,r*1.18,10);
                if(rock){
                    Rod(armor,elbow,palm,.149,.182,8);
                    for(int j=-1;j<=2;j++)Block("#57544C",palm.X+.065*j-.031,palm.Y-.063,palm.Z+.093,.031,.047,.045);
                    for(int i=-1;i<=2;i++)Rod(ink,palm+new Vector3D(i*.051,0,0),palm+new Vector3D(i*.051,-.072,.079),.032,.036,7);
                }else Hand(s,palm.X,palm.Y,palm.Z,giant?bone:suit,r*22,flame||fused||spark||giant);
                if(bubble&&s<0){
                    var gun=palm+new Vector3D(.019,.031,.011);
                    Hinge(part,gun,X1,1,7,21);
                    headAt=gun;headSeat=Here();snout=.312;
                    Rod(navy,gun-Z1*.128,gun+Z1*.164,.088,.062,12);
                    for(int i=0;i<5;i++)Loop(alloy,gun+Z1*(.032*i),Z1,.084-i*.004,.009,14);
                    Rod(steel,gun+Z1*.246,gun+Z1*.311,.029,.017,12);
                    Loop(ink,gun+Z1*.31,Z1,.019,.005,16);
                    Rod(steel,gun,gun+Z1*.192,.075,.05,16);
                    Rod(steel,gun+Z1*.215,gun+Z1*.277,.037,.036,16);
                    Rod(alloy,gun+Z1*.157,gun+Z1*.256,.032,.027,16);
                    Rod(navy,gun+Z1*.277,gun+Z1*.283,.027,.027,12);
                    for(int j=0;j<3;j++)Rod(ink,gun+Z1*(.072+.035*j),gun+Z1*(.081+.035*j),.046,.044,16);
                }
                if(flame){
                    Hinge(part,palm,new Vector3D(.3,0,1),12*s,22*s,49*s);
                    Egg(gold,palm.X,palm.Y+.037,palm.Z+.067,.039,.061,.041);
                }
                if(flame)for(int j=-2;j<=2;j++){
                    var b=palm+new Vector3D(j*.014,0,.037);
                    Curve(j%2==0?red:fire,.025,0,b,b+new Vector3D(.018*j-.021,.088,.061),b+new Vector3D(.032*j+.016,.161-.024*Math.Abs(j),.068),b+new Vector3D(.021*j-.032,.295-.052*Math.Abs(j),.082));
                }
                if(fused)Fin(steel,alloy,palm,palm+new Vector3D(.105*s,.26,-.32),.041,.033);
                if(s>0&&(spark||flame)){headAt=palm;headSeat=Here();snout=.08;}
                if(spark)for(int j=-1;j<=1;j++)Curve(glow,.008,.001,palm,palm+new Vector3D(j*.084,.05,.077),palm+new Vector3D(j*.051,.084,.13),palm+new Vector3D(j*.093,.13,.199));
                Body();
            }
            if(giant){headAt=P(0,.613,.235);snout=.076;}
            Joint(P(0,.764,0),new Vector3D(1,.67,0),2,11,45);
            HeroCowl(id,hy,suit,armor);
            Body();
        }
        void Synchro(bool rose){
            string shell=rose?"#302035":"#D7F2FF",dark=rose?"#100F20":"#537AA1",
                light=rose?"#DE315C":"#FBFBFF",scale=rose?"#94153A":"#8BD8E8",stone=rose?"#FCDD58":"#7754C5";
            coat=rose?'h':'m';
            if(rose){
                // Concentric petals wrap up around the stem, with a second layer at the throat.
                for(int tier=0;tier<3;tier++){
                    int n=13-tier*3;
                    for(int i=0;i<n;i++){
                        double a=i*Math.PI*2/n+tier*.434;
                        var radial=new Vector3D(Math.Sin(a),0,Math.Cos(a));
                        var side=new Vector3D(Math.Cos(a),0,-Math.Sin(a));
                        double reach=.569-.126*tier;
                        Sheet(tier==1?scale:light,wine,8,9,(u,t)=>{
                            double w=2*u-1;
                            return P(0,.058,0)+radial*(.072+reach*t-.061*w*w*t)+side*(w*(.04+.154*Math.Sin(t*2.08)))+
                                YAxis*(t*(.213+.105*tier)+.069*w*w-.057*Math.Sin(6*t)+.024*Math.Sin(a*4));
                        },.009);
                    }
                }
            }
            Joint(P(0,.345,-.062),YAxis,6,24,-29);
            var prior=P(0,.401,-.043);
            for(int j=1;j<=23;j++){
                double t=j/23.0;
                var cur=P(.674*Math.Sin(t*4.44),.353-.31*Math.Sin(3.21*t)+.292*t*t,-.587*Math.Sin(4.05*t));
                Rod(shell,prior,cur,.091-.075*t,.088-.076*t,10);
                var dir=cur-prior;dir.Normalize();
                Rod(scale,cur-dir*.011,cur,.093-.072*t,.092-.076*t);
                if(j%2==1)Rod(rose?ink:steel,cur,cur+new Vector3D(.048,.115,-.04),.024,0,6);
                prior=cur;
            }
            Body();
            Fin(light,dark,prior,prior+new Vector3D(-.09,.188,.118),.051,.042);
            Egg(shell,0,.487,0,.166,.243,.166);
            for(int j=0;j<7;j++){
                double t=j/6.0;
                Fin(shell,dark,P(0,.32+t*.321,.138),P(0,.45+t*.32,.121),.093+.024*t,.044);
            }
            foreach(int s in both){
                var shoulder=P(.117*s,.641,-.039);
                Joint(shoulder,new Vector3D(.12,1,.29),s*11,s*39,-s*52);
                var wrist=P(.443*s,1.055,-.214);
                Curve(shell,.077,.022,shoulder,P(.329*s,.877,-.123),wrist,rose?P(.688*s,1.168,-.208):P(.708*s,1.492,-.297));
                for(int i=0;i<6;i++){
                    double q=i/6.0;
                    var m=shoulder+(wrist-shoulder)*q;
                    Fin(shell,scale,m+new Vector3D(-.045*s,-.067,.024),m+new Vector3D(.126*s,.091,.022),.077,.058);
                    Rod(shell,m,m+new Vector3D(-.051*s,.135,-.051),.029,0);
                }
                Hinge(part,wrist,Z1,5*s,-17*s,32*s);
                if(rose){
                    Curve(wine,.042,.002,wrist,P(.575*s,1.121,-.209),P(.833*s,1.169,-.222),P(.941*s,1.282,-.254));
                }
                for(int i=0;i<12;i++){
                    double t=i/11.0;
                    var end=rose?P(s*(1.015-.557*t*t),1.168-.834*t+.052*Math.Sin(i*2.7),-.212+.139*t):
                        P(s*(.708+.324*Math.Sin(t*2.65)-.176*t),1.492-1.026*t-(i%3)*.039,-.359+.158*t);
                    var start=P(s*(.456-.294*t),1.041-.355*t,-.179);
                    Vane(rose?scale:steel,dark,start,end,rose?.132:.09,.038,-.057);
                    if(rose){
                        var petal=start+(end-start)*.68+new Vector3D(.045*s,-.073,.117);
                        Vane(i%2==0?"#F03468":"#B7224C",wine,start,petal,.108,.053,.041);
                    }
                    Vane(rose?"#F83A68":shell,scale,start,end+new Vector3D(-.054*s,.008,.063),rose?.091:.061,.028,.039);
                    if(rose){
                        Curve(wine,.012,.002,start,start+(end-start)*.55+new Vector3D(0,.028,.081),end);
                    }else if(i%3==0){
                        Rod(shell,start,end+new Vector3D(.07*s,.043,.033),.022,.001);
                        Jewel(start+(end-start)*.387+new Vector3D(0,.036,.079),.031,dark,sky);
                    }
                }
                Body();
                if(rose){
                    Joint(P(.11*s,.316,-.152),YAxis,s*8,39*s,36);
                    var prev=P(.11*s,.316,-.152);
                    for(int j=1;j<=15;j++){
                        double a=j*.219;
                        var p=P(s*(.114+.624*Math.Sin(a)),.363+.631*(1-Math.Cos(a))*.5,-.226+.214*Math.Sin(a*2));
                        Rod(dark,prev,p,.032-.0017*j,.032-.0018*j);
                        if(j<14)Rod(shell,p,p+new Vector3D(.086*s*Math.Sin(a),-.09*Math.Cos(a),.02),.022,0);
                        prev=p;
                    }
                    Body();
                }else{
                    Joint(P(s*.124,.353,0),X1,s*2,-s*21,34);
                    Curve(shell,.088,.035,P(.117*s,.363,0),P(s*.24,.235,.143),P(s*.206,.129,-.069),P(s*.231,.035,.038));
                    Fin(light,dark,P(.199*s,.331,.089),P(.284*s,.14,.164),.08,.067);
                    for(int j=-1;j<2;j++)Rod(steel,P(.23*s,.048,.045),P(.238*s+.057*j,.008,.175),.024,0);
                    Body();
                }
                Joint(P(.112*s,.602,.044),new Vector3D(1,.26*s,0),s*3,-49,55);
                var elbow=P(.295*s,.429,.113);var palm=P(.362*s,.51,.334);
                Rod(dark,P(.112*s,.602,.044),elbow,.067,.041);
                Egg(shell,.173*s,.604,.051,.109,.106,.106);
                Jewel(P(.181*s,.632,.149),.071,shell,rose?scale:stone);
                Hinge(part,elbow,X1,4,-21,23);
                Rod(shell,elbow,palm,.074,.04);
                Fin(shell,dark,elbow+new Vector3D(.064*s,.014,-.131),palm,.062,.047);
                for(int j=-1;j<=2;j++){
                    var b=palm+new Vector3D(.024*j,.006*j,0);
                    Curve(light,.016,.002,b,b+new Vector3D(.014*j,.043,.064),b+new Vector3D(.025*j,-.006,.099));
                }
                Body();
            }
            Joint(P(0,.599,0),new Vector3D(1,.32,0),3,rose?21:7,48);
            var last=P(0,.612,.009);
            for(int j=1;j<=10;j++){
                double t=j*.1;
                var p=P(-.068*Math.Sin(3.14*t),.622+(rose?.362:.277)*Math.Sin(t*1.95),-.135*Math.Sin(3.14*t)+.261*t*t);
                Rod(dark,last,p,.099-.035*t,.087-.028*t);
                foreach(int s in both)
                    Fin(shell,rose?scale:steel,p+new Vector3D(0,-.041,.053),p+new Vector3D(.148*s,.105,-.095),.051,.045);
                last=p;
            }
            Hinge(part,last,X1,3,14,24);
            headAt=last;headSeat=Here();snout=.245;
            DragonFace(last,.925,shell,dark,rose?scale:steel,false,false);
            foreach(int s in both){
                for(int j=0;j<3;j++)
                    Vane(rose?light:shell,scale,P(.071*s,last.Y+.003,.289),P(s*(.177+j*.054),1.18-.064*j,.094),.039,.016,.013);
                Jewel(P(s*.064,last.Y+.046,.343),.022,dark,stone);
            }
            Fin(light,scale,P(0,last.Y+.02,.359),P(0,1.224,.301),.047,.062);
            Jewel(P(0,last.Y+.083,.38),.032,steel,stone);
            Body();
        }
    }
}
