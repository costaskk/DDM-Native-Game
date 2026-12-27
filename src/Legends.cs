using System;
using System.Collections.Generic;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        // Creased, two-tone plates. The ridge follows the long axis.
        void Plate(string top,string shade,Point3D a,Point3D b,Vector3D width,Vector3D relief,double shoulder=.43){
            var m=a+(b-a)*shoulder;
            var l=m-width;var r=m+width;var peak=m+relief;var back=m-relief*.3;
            Facet(top,a,l,peak);Facet(top,l,b,peak);Facet(shade,b,r,peak);Facet(shade,r,a,peak);
            Facet(shade,a,back,l);Facet(shade,l,back,b);Facet(top,b,back,r);Facet(top,r,back,a);
        }
        void Fin(string t,string d,Point3D from,Point3D to,double w,double z,double shoulder=.43){
            var axis=to-from;
            var across=new Vector3D(axis.Y,-axis.X,0);
            if(across.Length<.001)across=new Vector3D(1,0,0);
            across.Normalize();
            Plate(t,d,from,to,across*w,new Vector3D(0,0,z),shoulder);
        }
        void Curve(string color,double a,double b,params Point3D[] pts){
            // One continuous spline replaces the former chain of cylinders.
            var v=new List<double>();
            for(int j=0;j<pts.Length;j++){double r=Math.Max(.0008,a+(b-a)*j/(pts.Length-1));v.AddRange(new[]{pts[j].X,pts[j].Y,pts[j].Z,r,r});}
            Sweep(color,1,12,v.ToArray());
        }
        const string brass="#BC6519",sun="#FCDC75",fire="#EF451A",sky="#72CCE5";
        void DragonFace(Point3D p,double size,string hide,string shadow,string horn,bool slifer,bool bird){
            double x=p.X,y=p.Y,z=p.Z;
            Func<double,double,double,Point3D> at=(u,v,w)=>P(x+size*u,y+size*v,z+size*w);
            Egg(hide,x,y,z,.097*size,.093*size,.135*size);
            var crown=at(0,.085,-.063);
            Plate(hide,shadow,crown,at(0,-.045,.26),new Vector3D(.076*size,0,0),new Vector3D(0,.047*size,0));
            Egg(ink,x,y-.046*size,z+.123*size,.066*size,.04*size,.112*size);
            if(!slifer){
                var skullSeat=Here();
                Jaw(part,at(0,-.047,.015),bird?26:31);
                Rod(hide,at(0,-.058,.017),at(0,-.082,.222),.057*size,.021*size,7);
                Rod("#8B2441",at(0,-.03,.057),at(0,-.063,.209),.043*size,.014*size);
                foreach(int h in both)for(int j=0;j<4;j++)Rod(teeth,at(.043*h,-.056,.087+.029*j),at(.038*h,-.032,.094+.029*j),.008*size,0,5);
                Sit(skullSeat);
            }
            if(bird)Rod(horn,at(0,.021,.154),at(0,-.089,.247),.051*size,0,6);
            else if(!slifer)Rod(horn,at(0,-.015,.19),at(0,.016,.377),.026*size,0,7);
            foreach(int s in both){
                Curve(horn,.027*size,0,at(.048*s,.067,-.043),at(.082*s,.161,-.138),at(.103*s,.28,-.20));
                for(int j=0;j<3;j++)
                    Fin(hide,shadow,at(.057*s,.048-.044*j,0),at((.162-.016*j)*s,.099-.074*j,-.153),.034*size,.032*size);
                Rod(ink,at(s*.092,.04,.018),at(s*.061,.014,.134),.023*size,.014*size);
                Rod(slifer?sky:"#BDEEFF",at(s*.097,.041,.045),at(s*.072,.014,.134),.011*size,.006*size);
                Rod(hide,at(s*.105,.078,-.01),at(s*.076,.034,.149),.028*size,.008*size,5);
                if(!bird)for(int j=0;j<6;j++){
                    double f=.07+.027*j;
                    Rod(teeth,at(s*(.069-.004*j),-.017,f),at(s*(.069-.004*j),-.048-.011*(j%2),f+.012),.011*size,0,5);
                }
                if(slifer){
                    Curve(horn,.019*size,0,at(s*.088,-.03,.026),at(s*.146,-.113,.13),at(s*.117,-.258,.186));
                    Rod(hide,at(s*.063,.088,-.034),at(s*.039,.19,.175),.046*size,.017*size);
                    for(int j=0;j<4;j++)Rod(teeth,at(s*.046,.106+.018*j,.062+.03*j),at(s*.044,.068+.016*j,.085+.03*j),.012*size,0,5);
                }
            }
            if(slifer){
                // The second mouth opens above the brow, independently of the neck.
                Egg("#351432",x,y+.09*size,z+.075*size,.069*size,.048*size,.096*size);
                foreach(int s in both){
                    Curve(hide,.045,.001,at(.065*s,.038,.081),at(.191*s,.057,.049),at(.262*s,.164,-.045));
                    Curve(hide,.034,.001,at(.045*s,.124,.006),at(.147*s,.157,-.059),at(.197*s,.217,-.123));
                    Rod(teeth,at(.041*s,-.023,.196),at(.033*s,-.133,.239),.017,0);
                }
                foreach(int s in both){
                    Fin(hide,shadow,at(s*.09,-.019,.043),at(s*.175,-.243,.247),.029,.025);
                    Fin("#FF5549",hide,at(s*.079,.031,.066),at(s*.046,.003,.242),.026,.018);
                    Rod(sky,at(s*.082,.026,.092),at(s*.052,.003,.166),.012,.003);
                    Rod(teeth,at(s*.049,-.083,.165),at(s*.044,-.029,.18),.013,0);
                }
                var skull=part;
                Jaw(skull,at(0,-.055,.046),28);
                Plate(hide,shadow,at(0,-.07,.04),at(0,-.155,.24),new Vector3D(.061,0,0),new Vector3D(0,-.026,0));
                foreach(int s in both)for(int j=0;j<5;j++)
                    Rod(teeth,at(s*.049,-.084-.015*j,.097+.029*j),at(s*.041,-.044-.015*j,.108+.028*j),.009,0);
                Jaw(skull,at(0,.104,-.041),-32);
                Rod(hide,at(0,.103,-.021),at(0,.181,.199),.083*size,.052*size,7);
                Fin(hide,shadow,at(0,.164,.063),at(0,.383,-.112),.047,.042);
                Jewel(at(0,.202,.139),.041,shadow,sky);
                foreach(int s in both)for(int j=0;j<6;j++)
                    Rod(teeth,at(s*.049,.1+.011*j,.058+.026*j),at(s*.047,.063+.011*j,.062+.026*j),.009,0,6);
            }
            if(bird){
                Plate(sun,brass,at(0,.073,.06),at(0,-.044,.307),new Vector3D(.067,0,0),new Vector3D(0,.029,0));
                Curve(gold,.036,.001,at(0,-.018,.238),at(0,-.063,.31),at(0,-.147,.279));
                foreach(int s in both){
                    Fin(sun,brass,at(s*.068,.048,.045),at(s*.214,.295,-.143),.035,.034);
                    Rod("#220F21",at(s*.105,.036,.084),at(s*.048,.008,.176),.022,.009);
                    Rod("#FA3348",at(s*.108,.039,.096),at(s*.055,.012,.175),.011,.005);
                }
                Jewel(at(0,.074,.129),.036,brass,glow);
                Fin(sun,brass,at(0,.086,.108),at(0,.27,-.015),.037,.044);
                foreach(int s in both){
                    Vane(sun,gold,at(.057*s,.002,.132),at(.213*s,.183,-.132),.039,.014,.026);
                    Fin(sun,brass,at(.053*s,.041,.067),at(.102*s,-.235,-.039),.035,.035);
                }
            }
        }
        // Segmented body and a separately hinged neck, jaw assembly and wing spars.
        void Serpent(int id){
            bool red=id==243,ice=id==203,crystal=!ice&&!red;
            string hide=red?"#BF1832":ice?"#C9E2F8":"#DEF3FF";
            string ridge=red?"#800F29":ice?"#799DC6":"#787EAF";
            string ventral=red?"#CD8A3B":ice?"#FACA82":"#9396BB";
            string edge=red?"#55203A":ice?"#B1D7FF":"#F3CE69";
            string[] gems={"#FB4460","#FC8846","#ECCD2B","#21DC96","#5CECFF","#2F6DD4","#B252E8"};
            Func<double,Point3D> path=t=>{
                if(red){
                    // Coiling tail rises into an S neck beneath the two jaws.
                    double a=t*12.3-7.12,r0=.83-.48*t;
                    double lift=Smooth((t-.47)/.53);
                    return P(Math.Sin(a)*r0*(1-lift),.14+.91*lift+.103*Math.Sin(t*13+.8),Math.Cos(a)*r0-.135+.36*lift);
                }
                double angle=(t-.55)*(ice?6.6:9.55);
                double r=(ice?.35:.49)*Math.Pow(1-t,.56);
                return P(Math.Sin(angle)*r*(1-.83*t*t),.112+.92*t*t*t+.076*Math.Sin(8*t),Math.Cos(angle)*r-.073+.245*t*t*t*t);
            };
            var last=path(0);
            for(int j=1;j<=46;j++){
                double t=j/46.0;
                var cur=path(t);
                if(red&&j==1)Joint(P(0,.41,-.09),YAxis,6,-14,31);
                if(red&&j==33)Hinge(part,last,new Vector3D(1,.34,0),2.3,12,22);
                if(red&&j==43)Hinge(part,last,new Vector3D(1,.31,0),3,14,27);
                if(!red&&j==33)Joint(last,new Vector3D(1,.34,0),2.3,17,42);
                if(!red&&j==43)Joint(last,new Vector3D(1,.31,0),3,18,53);
                double r=red?.009+.104*Math.Sin(t*2.39):.01+.106*Math.Sin(t*2.52);
                Rod(hide,last,cur,r*.99,r,14);
                Egg(hide,cur.X,cur.Y,cur.Z,r,r,r);
                if(j%2==0){
                    var dir=cur-last;dir.Normalize();
                    Rod(crystal?edge:ridge,cur-dir*.006,cur+dir*.006,r*1.03,r*1.016,13);
                    if(red||crystal)Rod(ridge,cur,cur+new Vector3D(.018,r*1.69,-r*.55),r*.375,0,5);
                    if(j>=34||red)Egg(ventral,cur.X,cur.Y-r*.26,cur.Z+r*.71,r*.69,r*.87,r*.41);
                }
                if(red&&j<27){
                    var tangent=cur-last;tangent.Normalize();
                    Rod("#E5AD5D",last-YAxis*(.74*r),cur-YAxis*(.74*r),r*.59,r*.63,10);
                    if(j%2==1)Fin(ridge,edge,cur,cur+new Vector3D(0,r*1.94,-r*.52),r*.43,.016);
                }
                if(red&&j>=27){
                    // Overlapping belly plates follow each link, including the moving neck.
                    var tangent=cur-last;tangent.Normalize();
                    var front=new Vector3D(0,-tangent.Z,tangent.Y);front.Normalize();
                    var blade=cur+front*(r*.94);
                    Plate("#E9B35B","#784125",blade+tangent*.042,blade-tangent*.047,new Vector3D(r*.68,0,0),front*.017);
                    foreach(int h in both){
                        var side=cur+new Vector3D(r*.78*h,0,0);
                        Fin(hide,ridge,side+tangent*.043,side-tangent*.055+front*.025,.026,.018);
                        if(j%3==0)Fin(ridge,edge,side,side+new Vector3D(.063*h,.078,-.084),.024,.025);
                    }
                }
                if(crystal&&j>=13&&j%5==0){
                    var gem=gems[(j/5-3+7)%7];
                    Egg(gold,cur.X,cur.Y+.016,cur.Z+r,.041,.045,.023);
                    Egg(gem,cur.X,cur.Y+.016,cur.Z+r+.015,.03,.032,.018);
                }
                last=cur;
            }
            headAt=last;headSeat=Here();snout=red?.295:.226;
            if(red)SkyHead(last);else DragonFace(last,.96,hide,ridge,gold,false,false);
            var rootPoint=path(red?.83:.81);
            foreach(int s in both){
                Joint(rootPoint,new Vector3D(0,1,.29),s*10,s*29,s*59);
                double length=red?1.36:ice?.628:.74;
                var elbow=red?P(.63*s,1.177,-.119):P(s*.413,.945,-.119);
                if(red){
                    Curve(hide,.078,.024,rootPoint,elbow,P(s*.769,1.259,-.192));
                    Egg(hide,elbow.X,elbow.Y,elbow.Z,.079,.075,.082);
                    for(int j=0;j<3;j++){
                        var a=elbow+new Vector3D(.02*s*j,-.025,.032*j);
                        Curve(ridge,.027,.001,a,a+new Vector3D(-.064*s,.047,.061),a+new Vector3D(-.101*s,-.042,.125));
                    }
                    Fin("#FF6753",hide,P(.401*s,.956,-.093),P(.674*s,1.125,-.152),.024,.018);
                    Curve(hide,.044,.001,elbow,P(.459*s,1.055,-.113),P(.54*s,1.11,-.108));
                    Egg(ridge,.306*s,.809,-.086,.092,.073,.092);
                }
                var tip=P(s*length,red?1.419:ice?1.315:1.266,-.294);
                Curve(hide,.054,.013,rootPoint,elbow,tip);
                if(crystal){
                    for(int j=0;j<12;j++){
                        double t=j/11.0;
                        var a=elbow+(tip-elbow)*t;
                        var b=P(s*(.309+.524*t),.342+.649*t*t,-.26);
                        Fin(id==224?"#84DFE9":"#BEE1F3",id==224?"#267C91":"#608593",a,b,.066,.032);
                        Fin(bone,hide,a,a+(b-a)*.53+new Vector3D(0,0,.048),.073,.04);
                    }
                    for(int j=0;j<3;j++){
                        var a=path(.691+j*.064);
                        Curve(gold,.041,0,a,a+new Vector3D(.16*s,.065,.018),a+new Vector3D(.236*s,-.067,.106),a+new Vector3D(.206*s,-.278,.145));
                    }
                }else{
                    string mem=red?"#410D20":"#7197BF";
                    var start=tip;
                    for(int j=0;j<5;j++){
                        double q=(j+1)/5.0;
                        var end=j==4?rootPoint:red?P(s*new[]{1.368,1.135,.814,.426}[j],new[]{1.04,.761,.532,.412}[j],-.282+.036*j):P(s*(length*(1-q)+.259),.963-.591*Math.Sin(q*2.41),-.245);
                        var mid=start+(end-start)*.46+new Vector3D(-.043*s,.086,.029);
                        if(red){
                            var a0=start;var a1=end;var joint=elbow;
                            Sheet(j%2==0?"#721027":"#550B1B",mem,11,15,(u,v)=>{
                                double scallop=Math.Sin(Math.PI*u);
                                return joint+((a0-joint)*(1-u)+(a1-joint)*u)*v+
                                    new Vector3D(-s*.088*scallop*v,.151*scallop*v*v,-.095*scallop*Math.Sin(Math.PI*v));
                            },.006);
                            Curve(hide,.028,.004,elbow,elbow+(end-elbow)*.41+new Vector3D(.038*s,.072,.022),end);
                            Curve("#FF5149",.007,.001,elbow+Z1*.028,elbow+(end-elbow)*.41+new Vector3D(.038*s,.072,.044),end);
                            var webbing=Here();
                            Flex(part,end,X1,.36*j,5,21,29);
                            Curve(edge,.022,0,end,end+new Vector3D(.017*s,-.056,.018),end+new Vector3D(.014*s,-.092,.047));Sit(webbing);
                        }else{Facet(mem,elbow,start,mid);Facet("#97BBDC",elbow,mid,end);}
                        Rod(hide,elbow,end,.021,.008);
                        Curve(ridge,.012,.008,start,mid,end);start=end;
                    }
                    if(ice)for(int j=0;j<6;j++)
                        Fin(hide,ridge,rootPoint,P(s*(.537-.045*j),.934-.088*j,-.083),.048,.03);
                }
                if(red||ice){
                    var palm=rootPoint+new Vector3D(s*(red?.28:.196),-.154,.18);
                    Joint(rootPoint,new Vector3D(1,.1*s,0),4,-25,19);
                    Curve(hide,.041,.036,rootPoint,rootPoint+new Vector3D(.181*s,.026,.008),palm);
                    for(int j=-1;j<2;j++)Rod(teeth,palm+new Vector3D(j*.028,0,0),palm+new Vector3D(.04*j,-.094,.068),.021,0);
                }
            }
        }
        // Secondary summon motion is additive to the normal stance and attack.
        void ArrivalJoint(Point3D pivot,Vector3D axis,double folded,double recoil){
            var hinge=new AxisAngleRotation3D(axis,0);
            var prior=part.Transform;
            part.Transform=new Transform3DGroup{Children={new RotateTransform3D(hinge,pivot),prior}};
            joints.Add(q=>hinge.Angle=folded*q.fold+recoil*q.impact);
        }
        void SunGod(bool phoenix){
            string shell=phoenix?"#FFAA26":sun, trim=phoenix?fire:brass;
            Joint(P(0,.64,0),new Vector3D(1,0,0),4,22,55);
            var collar=Here();
            if(!phoenix)ArrivalJoint(P(0,.64,0),X1,28,-19);
            Curve(shell,.086,.061,P(0,.584,0),P(0,.804,-.06),P(0,.949,.102));
            if(!phoenix){
                for(int i=0;i<6;i++){
                    var a=P(0,.728+.043*i,-.058+.171*Math.Pow(i*.2,2));
                    foreach(int h in both)Fin(sun,brass,a+new Vector3D(.051*h,0,0),a+new Vector3D(.128*h,.047,-.128),.022,.025);
                }
                headAt=P(0,.942,.125);headSeat=Here();snout=.19;}
            if(!phoenix)SolarHead(headAt);else DragonFace(P(0,.942,.125),.814,shell,trim,bone,false,true);
            Body();
            if(!phoenix){
                Sit(collar);
                for(int j=0;j<7;j++){
                    double t=j/6.0;var neck=P(0,.681+.218*t,-.012+.086*t*t);
                    Rod(brass,neck,neck+new Vector3D(0,.024,.01),.086-.015*t,.084-.018*t,10);
                    Fin(sun,gold,neck+new Vector3D(0,.041,.067),neck+new Vector3D(0,-.029,.102),.068,.022);
                }
                Body();Loop(brass,P(0,.816,-.185),Z1,.298,.061,40);
                Loop(sun,P(0,.816,-.137),Z1,.298,.026,40);
                for(int i=-5;i<=5;i++){
                    double a=i*.23;
                    var m=P(.298*Math.Sin(a),.816+.298*Math.Cos(a),-.125);
                    Rod(gold,m,m+new Vector3D(0,0,.024),.014,.011);
                }
                foreach(int s in both){
                    Fin(sun,brass,P(.112*s,.599,0),P(.378*s,.95,.011),.103,.131);
                    for(int j=0;j<4;j++)Fin(gold,brass,P(.061*s,.79-j*.032,.074),P(.223*s,.715-j*.063,.108),.052,.042);
                }
            }
            Egg(trim,0,.532,0,.156,.232,.119);
            if(!phoenix)foreach(int s in both){
                Egg(brass,.148*s,.674,.011,.147,.152,.136);
                Loop(sun,P(.208*s,.682,.098),new Vector3D(.58*s,.11,.82),.099,.02,28);
                for(int j=0;j<4;j++){
                    var a=P(.045*s,.446+.069*j,.149);
                    Plate(sun,brass,a-YAxis*.073,a+YAxis*.08+X1*(s*.076),new Vector3D(.073,.017,0),Z1*.045);
                }
                Fin(sun,brass,P(.137*s,.461,.057),P(.318*s,.183,.141),.102,.071,.61);
            }
            for(int j=0;j<6;j++){
                double w=.103+.012*j,y=.369+.066*j;
                Fin(shell,trim,P(0,y+.112,.087),P(0,y-.045,.136),w,.054);
            }
            if(!phoenix){
                foreach(int s in both){
                    Vane(sun,brass,P(0,.637,.179),P(.284*s,.795,.041),.073,.008,.051);
                    for(int j=0;j<4;j++)Fin(gold,brass,P(.093*s,.618-.053*j,.121),P((.235-.023*j)*s,.675-.063*j,.044),.036,.022);
                }
                Jewel(P(0,.662,.201),.061,brass,"#BD2521");
            }else Egg(bone,0,.663,.156,.043,.063,.029);
            foreach(int s in both){
                Joint(P(.107*s,.66,0),new Vector3D(.12,1,.29),s*11,s*44,s*75);
                if(!phoenix)ArrivalJoint(P(.107*s,.66,0),YAxis,s*73,-s*27);
                var elbow=P(.38*s,.841,-.049);
                var wingBase=Here();var tip=phoenix?P(.787*s,1.31,-.224):P(1.034*s,1.387,-.189);
                Curve(trim,.076,.026,P(.093*s,.66,0),elbow,tip);
                if(!phoenix){
                    Plate(sun,brass,elbow,tip,new Vector3D(.052*s,-.057,0),new Vector3D(0,0,.078));
                    Jewel(elbow+new Vector3D(0,0,.093),.058,brass,sun);
                    Curve(gold,.046,.001,tip,tip+new Vector3D(.103*s,-.085,.024),tip+new Vector3D(.126*s,-.22,.04));
                }
                if(!phoenix){
                    // Broad interlocking tiers of articulated gold flight plates.
                    var spar=Here();
                    for(int row=0;row<8;row++){
                        double t=row/7.0;
                        var hinge=P((.228+.269*t)*s,.601+.311*t,-.101);
                        Flex(spar.g,hinge,Z1,.35+t*1.14,s*(2.5-t),s*(t-1)*12,-s*(19-8*t));
                        ArrivalJoint(hinge,Z1,s*(1-t)*32,-s*(10-6*t));
                        var end=P((.574+.613*t)*s,.505+.91*t,-.28);
                        for(int layer=0;layer<3;layer++){
                            var a=hinge+(end-hinge)*(.274*layer)+Z1*(.073-.016*layer);
                            var b=hinge+(end-hinge)*(.425+.284*layer)+Z1*(.069-.016*layer);
                            Sheet(layer==2?"#FFCE4A":"#E99D14",brass,10,9,(u,v)=>a+(b-a)*v+
                                new Vector3D(.047*s*(2*u-1)*v,(.087-.017*v)*(2*u-1),.027*Math.Sin(Math.PI*u)+.011*Math.Sin(Math.PI*v)),.017);
                            Curve("#FFE78B",.007,.003,a+YAxis*.058,b+YAxis*.041+X1*(s*.043));
                        }
                    }
                }
                if(!phoenix)Sit(wingBase);
                if(phoenix)for(int j=0;j<11;j++){
                    double t=j/10.0;
                    var a=elbow+(tip-elbow)*t;
                    var b=P(s*(.339+(phoenix?.617:.788)*t),.413+.735*t*t,-.28);
                    b+=new Vector3D(s*.059*(j%3),-.088*(j%2),0);
                    var web=P(s*(.339+.617*t),.55+.692*t*t,-.295);
                    Facet(phoenix?fire:brass,elbow,tip,web);
                    if(j>0){
                        double v=(j-1)/10.0;
                        Facet(phoenix?gold:brass,elbow,web,P(s*(.339+.617*v),.55+.692*v*v,-.295));
                    }
                    for(int layer=0;layer<3;layer++){
                        var shift=new Vector3D(0,0,.041*layer);
                        Fin(layer==2?shell:gold,trim,a+shift,a+(b-a)*(1-.218*layer)+shift,.067,.041);
                    }
                    if(phoenix)Fin(fire,sun,b,b+new Vector3D(.073*s,-.211,.045),.039,.02);
                }
                Fin(gold,brass,P(.15*s,.706,0),P(.81*s,1.37,-.173),.055,.049);
                Body();
                Egg(gold,.162*s,.64,0,.088,.106,.1);
                Fin(sun,trim,P(.095*s,.413,.041),P(.241*s,.16,.173),.078,.04);
                Joint(P(.127*s,.626,0),new Vector3D(1,.17*s,0),6,-38,26);
                var fist=P(.369*s,.485+.045*s,.227);
                Curve(shell,.052,.034,P(.135*s,.633,.041),P(.298*s,.52,.061),fist);
                Egg(gold,fist.X,fist.Y,fist.Z,.059,.047,.061);
                for(int f=-1;f<=1;f++){
                    var knuckle=fist+new Vector3D(f*.041,0,.034);
                    Curve(sun,.019,.002,knuckle,knuckle+new Vector3D(.024*s,.018,.064),knuckle+new Vector3D(.019*s,-.068,.107));
                }

                if(!phoenix){
                    Joint(P(.083*s,.36,0),new Vector3D(1,.19*s,0),s*3,-19*s,34);
                    var knee=P(.182*s,.205,.117);
                    Curve(gold,.094,.044,P(.083*s,.358,0),knee,P(.196*s,.099,-.059),P(.21*s,.023,.046));
                    Egg(sun,knee.X,knee.Y,knee.Z,.083,.086,.084);
                    Fin(sun,brass,knee+YAxis*.087,knee+new Vector3D(.039*s,-.042,.136),.062,.04);
                    for(int j=-1;j<=1;j++)Rod(sun,P(.21*s,.026,.046),P(.21*s+.059*j,0,.19),.032,0);
                }
            }
            Joint(P(0,.38,-.068),new Vector3D(0,1,.27),8,28,40);
            if(!phoenix){
                var last=P(0,.344,-.048);
                for(int i=1;i<=21;i++){
                    double a=i/21.0;
                    if(i==6||i==11||i==16)Flex(part,last,YAxis,i*.27,7,(i==6?-19:14),15);
                    var p=P(.496*Math.Sin(a*4.32),.326-.281*Math.Sin(a*3.48),-.497*Math.Sin(a*2.99));
                    Rod(sun,last,p,.061-.041*a,.063-.04*a,10);
                    var d=p-last;d.Normalize();
                    Rod(brass,p-d*.013,p,.064-.039*a,.063-.039*a);
                    last=p;
                }
                Fin(gold,brass,last,last+new Vector3D(-.082,.182,.067),.068,.046);
                return;
            }
            for(int j=-4;j<=4;j++){
                double t=j*.25;
                var end=P(.34*t,(phoenix?-.34:.028)+.22*Math.Abs(t)+.031*Math.Sin(8*t),-.45+.114*t*t);
                Fin(shell,trim,P(0,.418,-.08),end,.074,.042);
                if(phoenix)Fin(fire,gold,P(.21*t,.028,-.286),end-new Vector3D(.031,.158,.06),.039,.021);
            }
        }
        void Titan(){
            const string armor="#3E4F87",shine="#8295C8",core="#151A35";
            // Faceted abdominal plates and the pointed seal below the sternum.
            Fin(armor,core,P(0,.349,.185),P(0,.104,.176),.173,.066);
            Fin(shine,core,P(0,.304,.236),P(0,.149,.209),.074,.039);
            Jewel(P(0,.248,.273),.035,core,"#955EDC");
            Rod(core,P(0,.22,0),P(0,.744,0),.127,.31,8);
            for(int j=0;j<5;j++){
                double y=.254+.077*j;
                foreach(int s in both)
                    Fin(armor,core,P(0,y,.155+.032*j),P(s*(.127+.025*j),y+.108,.13+.022*j),.059,.078);
            }
            Joint(P(0,.751,0),new Vector3D(1,0,0),2,18,40);
            Rod(core,P(0,.733,.063),P(0,.89,.142),.102,.087,8);
            var neck=Group();part.Children.Add(neck);
            neck.Transform=new TranslateTransform3D(0,.107,.101);
            Hinge(neck,P(0,.81,.1),YAxis,4,-12,27);
            ArrivalJoint(P(0,.81,.1),X1,24,-14);
            StoneMask();
            foreach(int s in both){
                Body();
                for(int j=0;j<3;j++)
                    Egg(armor,.074*s,.391+.079*j,.223+.023*j,.079,.053,.047);
                Fin(armor,core,P(0,.786,.291),P(.307*s,.699,.159),.118,.124);
                Plate(armor,core,P(.035*s,.731,.295),P(.328*s,.736,.163),new Vector3D(0,.086,.009),new Vector3D(0,0,.065));
                Fin(shine,armor,P(.018*s,.759,.31),P(.282*s,.683,.203),.024,.03);
                Fin(armor,core,P(.27*s,.72,.193),P(.228*s,.377,.069),.063,.077);
                for(int v=0;v<3;v++)Fin(shine,armor,P(.062*s,.593-.071*v,.27-.021*v),P(.174*s,.636-.065*v,.218-.02*v),.022,.026);
                Fin(shine,armor,P(.062*s,.284,.071),P(.189*s,.132,.086),.079,.054);
                Rod(armor,P(.097*s,.242,0),P(.15*s,.029,.041),.108,.066,6);
                Egg(core,.157*s,.042,.095,.089,.056,.127);
                Joint(P(s*.204,.742,-.071),new Vector3D(0,1,.2),s*5,s*27,s*47);
                ArrivalJoint(P(s*.204,.742,-.071),YAxis,44*s,-29*s);
                var high=P(s*.503,1.341,-.256);
                Func<double,double,Point3D> vane=(u,v)=>{
                    double w=.175*Math.Sin(Math.PI*v)+.054*v;
                    return P(s*(.503-.159*v+.228*Math.Sin(3.14*v)+w*(2*u-1)),1.341-1.21*v-.14*Math.Sin(6.28*v)*(1-u),-.251-.041*Math.Sin(3.14*u));
                };
                Sheet(armor,core,14,9,vane,.034);
                for(int j=0;j<4;j++){
                    var rib=new Point3D[12];
                    for(int i=0;i<rib.Length;i++)rib[i]=vane(.15+.23*j,.085*i)+Z1*.018;
                    Curve("#5D71B3",.015,.003,rib);
                }
                Fin(shine,armor,high,P(.469*s,.472,-.23),.042,.061);
                for(int j=0;j<4;j++){
                    var a=P(s*(.209+.073*j),.136+.083*j,-.269);
                    Facet(core,high,P(.18*s,.784,-.11),a);
                    Fin(armor,core,high,a,.097,.043);
                }
                Joint(P(s*.27,.73,0),new Vector3D(1,.226*s,0),s*3,-41-22*s,37);

                ArrivalJoint(P(s*.27,.73,0),X1,-58,29);
                var shoulder=P(.327*s,.723,0);
                var elbow=P(.49*s,s<0?.684:.481,.134);
                var hand=P(.509*s,s<0?.727:.374,.415);
                Tube(armor,.77,shoulder.X,.725,.01,.139,.14,elbow.X,elbow.Y,elbow.Z,.117,.127);
                Egg(armor,elbow.X,elbow.Y,elbow.Z,.119,.128,.118);
                Egg(armor,shoulder.X,.727,0,.164,.158,.152);
                Rod(core,shoulder,elbow,.128,.088,7);
                var upperArm=Here();Hinge(part,elbow,X1,1.8,-19,34);
                Rod(armor,elbow,hand,.107,.166,12);
                Rod(shine,elbow+(hand-elbow)*.67,elbow+(hand-elbow)*.76,.154,.159,8);
                var forearm=Here();
                ArrivalJoint(elbow,X1,-22,14);
                Sit(upperArm);
                Rod(armor,shoulder,P(.42*s,.831,.015),.157,.195,9);
                Plate(armor,core,P(.225*s,.798,.014),P(.624*s,.856,.007),YAxis*.079,Z1*.196,.61);
                Fin(shine,armor,P(.247*s,.82,.16),P(.619*s,.857,.119),.031,.034);
                for(int j=-1;j<=1;j++){
                    var spike=P((.415+.088*j)*s,.832,.051-.079*j);
                    Fin(armor,core,spike,spike+new Vector3D(s*(.116+.069*j),j==0?.212:.139,-.078),.063,.052,.23);
                }
                Rod(core,shoulder,elbow,.116,.093,10);
                Sit(forearm);
                Rod(shine,elbow+(hand-elbow)*.3,elbow+(hand-elbow)*.34,.138,.143);
                foreach(int v in both)Fin(armor,core,hand,elbow+new Vector3D(.145*s,.038,.101*v),.062,.062);
                Hinge(part,hand,new Vector3D(1,.25,s*.7),4,-21,46);
                Block(armor,hand.X,hand.Y-.028,hand.Z+.041,.137,.103,.086);
                if(s>0){
                    var wristRig=Here();
                    for(int digit=-1;digit<=2;digit++){
                        var kn=hand+new Vector3D(.061*digit-.026,.006,.121);
                        Flex(wristRig.g,kn,X1,.44*digit,4,36,22);
                        ArrivalJoint(kn,X1,21,30);
                        var mid=kn+new Vector3D(.031*digit,-.078,.101);
                        var end=mid+new Vector3D(-.018,-.095,.019);
                        Rod(core,kn,mid,.037,.033,8);Rod(armor,kn,mid,.035,.031,8);
                        Egg(shine,mid.X,mid.Y,mid.Z,.031,.029,.03);
                        Flex(part,mid,X1,.65*digit,3,33,18);
                        ArrivalJoint(mid,X1,20,19);
                        Rod(armor,mid,end,.032,.026,8);
                        Fin(armor,core,end+YAxis*.023,end-Z1*.064-YAxis*.061,.031,.027);
                    }
                    Sit(wristRig);Curve(armor,.052,.024,hand,hand+new Vector3D(-.162,-.021,.096),hand+new Vector3D(-.162,-.122,.18));
                    continue;
                }
                for(int j=-1;j<=2;j++){
                    var knuckle=hand+new Vector3D(.065*j-.028,.009,.118);
                    Block(core,knuckle.X,knuckle.Y,knuckle.Z,.033,.049,.043);
                    Block(armor,knuckle.X,knuckle.Y+.007,knuckle.Z+.006,.03,.046,.044);
                    Fin(shine,armor,knuckle+new Vector3D(0,.047,.015),knuckle+new Vector3D(0,.043,.05),.022,.01);
                    var a=hand+new Vector3D(.063*j,-.043,.051);
                    Curve(armor,.045,.02,a,a+new Vector3D(.016,-.022,.106),a+new Vector3D(0,-.116,.114),a+new Vector3D(0,-.138,.061));
                }
                Curve(armor,.059,.03,hand,hand+new Vector3D(-.142*s,0,.072),hand+new Vector3D(-.118*s,-.042,.133));
            }
        }
        void Orb(){
            Egg("#EBA621",0,.5,0,.429,.429,.429);
            for(int j=0;j<12;j++){
                double a=j*Math.PI/6;
                var side=new Vector3D(Math.Sin(a),0,Math.Cos(a));
                var last=P(0,.932,0);
                for(int k=1;k<=14;k++){
                    double b=k*Math.PI/14;
                    var v=P(0,.5+.433*Math.Cos(b),0)+side*(.433*Math.Sin(b));
                    Rod(j%2==0?sun:brass,last,v,.007,.007,6);last=v;
                }
            }
            for(int j=0;j<12;j++){
                double t=j*Math.PI/6;
                var r=new Vector3D(Math.Cos(t),0,Math.Sin(t));
                var w=new Vector3D(Math.Sin(t),0,-Math.Cos(t));
                foreach(int s in both){
                    var mid=P(0,.5,0);
                    Plate(sun,gold,mid+new Vector3D(0,.453*s,0),mid+.425*r,w*.109,r*.107+new Vector3D(0,.103*s,0),.52);
                }
            }
            Rod(gold,P(0,.468,0),P(0,.532,0),.44,.44,24);
            Egg(ink,0,.5,.421,.139,.092,.032);Egg(sun,0,.5,.451,.114,.064,.021);
            Egg(brass,0,.50,.467,.026,.062,.015);
        }
        void Mounted(int id){
            bool gaia=id==35;
            string hide=gaia?"#764697":"#93442C",edge=gaia?"#A878BB":"#BF7658";
            string trim=gaia?"#C83145":gold,armor=gaia?"#214F9F":"#2756BF";
            Egg(hide,0,.423,-.041,.168,.184,.324);
            Egg(hide,0,.427,-.261,.161,.173,.169);
            Curve(edge,.061,0,P(0,.485,-.39),P(0,.511,-.541),P(.018,.335,-.604),P(-.056,.174,-.568));
            if(gaia){
                Joint(P(0,.467,.123),new Vector3D(1,0,0),4,16,42);
                Curve(hide,.148,.085,P(0,.471,.106),P(0,.611,.211),P(0,.705,.277));
                Rod(hide,P(0,.71,.26),P(0,.543,.458),.093,.052,9);
                Egg(edge,0,.541,.452,.061,.061,.069);
                Rod(gold,P(0,.586,.411),P(0,.567,.434),.072,.067);
                foreach(int s in both){
                    for(int j=0;j<7;j++){
                        double y=.576+.034*j;
                        Fin(sun,gold,P(.03*s,y,.252),P((.11+.019*Math.Sin(j))*s,y-.12+.023*j,.036),.052,.049);
                    }
                    Rod(hide,P(.05*s,.756,.248),P(.076*s,.861,.269),.03,0);
                    Egg(ink,.071*s,.677,.346,.019,.018,.022);
                    Egg(sun,.08*s,.677,.35,.013,.012,.014);
                    Fin(trim,armor,P(.025*s,.695,.368),P(.083*s,.837,.286),.033,.026);
                    Curve(gold,.009,.006,P(.061*s,.579,.425),P(.18*s,.51,.189),P(.26*s,.636,.046));
                }
            }
            foreach(int s in both){
                for(int n=0;n<2;n++){
                    var hip=P(.109*s,.412,n==0?.161:-.267);
                    bool rise=s==1&&n==0;
                    var knee=P(.135*s,rise?.37:.239,hip.Z+(rise?.228:n==0?.066:-.083));
                    var foot=P(.138*s,rise?.163:.037,knee.Z+(rise?-.078:.052*s));
                    Joint(hip,new Vector3D(1,0,0),s*2,(n==0?-1:1)*s*29,43);
                    Rod(hide,hip,knee,.086,.041);Rod(edge,knee,foot,.044,.023);
                    Egg(ink,foot.X,foot.Y,foot.Z,.044,.038,.057);
                }
            }
            if(!gaia){
                bool rabid=id==81;
                string flesh=rabid?"#B53E26":"#D79268",vest=rabid?armor:flesh;
                Joint(P(0,.471,.156),new Vector3D(1,0,0),3,18,53);
                Rod(flesh,P(0,.412,.153),P(0,.65,.19),.139,.104,10);
                Rod(vest,P(0,.592,.19),P(0,.804,.214),.102,.165,9);
                Egg(flesh,0,.914,.208,.083,.101,.091);
                Egg(rabid?armor:gold,0,.977,.194,.096,.072,.097);
                if(rabid){
                    Rod(gold,P(0,.602,.192),P(0,.627,.192),.119,.123);
                    Fin(gold,brass,P(0,.603,.301),P(0,.832,.383),.043,.021);
                    Egg(ink,0,.916,.266,.09,.062,.047);
                }else{
                    for(int j=-2;j<3;j++)
                        Fin(sun,gold,P(.027*j,.992,.248),P(.036*j,.916+.014*Math.Abs(j),.302),.026,.018);
                }
                foreach(int s in both){
                    Egg(rabid?fire:ink,.032*s,.918,rabid?.309:.294,.014,.009,.007);
                    Egg(vest,.074*s,.771,.303,.104,.073,.052);
                    if(rabid){
                        Fin(gold,brass,P(.047*s,.974,.255),P(.182*s,1.08,.184),.031,.021);
                        Fin(gold,brass,P(.138*s,.834,.221),P(.105*s,.666,.296),.038,.047);
                    }
                }
                foreach(int s in both){
                    var shoulder=P(.152*s,.784,.219);
                    Joint(shoulder,new Vector3D(1,.21*s,0),s*4,rabid?-43:-26,55);
                    var elbow=P(.254*s,.671,.217);
                    var hand=P(.332*s,rabid&&s<0?.824:.558,.318);
                    Egg(rabid?gold:flesh,shoulder.X,shoulder.Y,shoulder.Z,.082,.075,.087);
                    Curve(flesh,.066,.037,shoulder,elbow,hand);
                    Egg(flesh,hand.X,hand.Y,hand.Z,.044,.048,.045);
                    if(s<0||!rabid){
                        var top=hand+new Vector3D(.063*s,.296,-.072);
                        Rod(rabid?brass:ink,hand+new Vector3D(-.026*s,-.202,.013),top,.017,.024);
                        Fin(steel,ink,top+new Vector3D(.079*s,.088,0),top+new Vector3D(.093*s,-.125,0),.087,.041);
                    }else{
                        Rod(gold,hand,hand+new Vector3D(0,0,.052),.138,.139,9);
                        Rod(armor,hand+new Vector3D(0,0,.05),hand+new Vector3D(0,0,.079),.117,.089,9);
                    }
                }
                return;
            }
            Joint(P(0,.537,-.055),new Vector3D(1,0,0),2,17,56);
            Rod(armor,P(0,.523,-.063),P(0,.853,-.098),.078,.124,7);
            Egg(armor,0,.932,-.073,.092,.111,.099);
            Egg(ink,0,.914,-.002,.068,.071,.047);
            Fin(trim,armor,P(0,.913,.054),P(0,1.116,-.086),.041,.046);
            foreach(int s in both){
                Egg(fire,.028*s,.923,.041,.016,.009,.009);
                Fin(gold,trim,P(.053*s,.958,-.021),P(.131*s,1.112,-.158),.026,.018);
                Fin(armor,ink,P(0,.741,.023),P(.158*s,.855,-.063),.071,.054);
                Egg(trim,.144*s,.828,-.064,.074,.054,.077);
                Curve(armor,.062,.032,P(0,.559,-.094),P(.188*s,.44,.02),P(.192*s,.292,-.083));
                var shoulder=P(.122*s,.818,-.069);
                Joint(shoulder,new Vector3D(1,.17*s,.06),s*4,gaia?-21:-49,37);
                var palm=P(.347*s,.604,.044);
                Curve(steel,.053,.031,shoulder,P(.263*s,.724,-.094),palm);
                Egg(ink,palm.X,palm.Y,palm.Z,.046,.054,.047);
                Rod(steel,P(.271*s,.76,-.265),palm,.015,.022);
                Rod(trim,palm,P(.47*s,.299,.708),.079,.001,8);
                Rod(sun,palm,P(.354*s,.587,.08),.09,.076,8);
            }
        }
        void BlackLuster(){
            const string lapis="#273567",line="#647BBD",dark="#101831",trim="#E6AD43";
            Rod(dark,P(0,.334,0),P(0,.681,0),.089,.154,9);
            for(int j=0;j<4;j++){
                double y=.422+j*.057;
                Fin(trim,brass,P(0,y+.104,.07),P(0,y-.012,.112),.116,.034);
                Fin(lapis,dark,P(0,y+.114,.084),P(0,y,.128),.109,.031);
            }
            Joint(P(0,.713,0),new Vector3D(1,0,0),3,14,24);
            Egg(steel,0,.794,0,.087,.116,.094);
            Egg(lapis,0,.846,-.023,.098,.097,.106);
            Fin(sun,trim,P(0,.831,.105),P(0,1.091,-.057),.036,.026);
            foreach(int s in both){
                Rod(ink,P(s*.012,.811,.095),P(s*.067,.83,.068),.012,.011);
                Fin(gold,brass,P(s*.002,.849,.09),P(.18*s,1.027,-.094),.031,.02);
                Fin(lapis,dark,P(.077*s,.883,.063),P(.104*s,.699,.038),.04,.046);
                Curve(lapis,.023,0,P(.023*s,.927,-.019),P(.198*s,1.032,-.147),P(.214*s,1.133,-.185));
            }
            foreach(int s in both){
                Body();
                var heel=P(.159*s,.047,.016+s*.072);
                var knee=P(.131*s,.247,.057);
                Rod(dark,P(s*.061,.413,0),knee,.065,.053);
                Rod(lapis,knee,heel,.066,.037,7);
                Egg(ink,heel.X,.033,heel.Z+.054,.057,.036,.088);
                Fin(sun,brass,knee+new Vector3D(0,.077,.037),heel+new Vector3D(0,0,.061),.052,.031);
                Fin(lapis,line,knee+new Vector3D(0,.042,.058),heel+new Vector3D(0,.037,.081),.036,.024);
                Fin(trim,brass,P(.078*s,.468,.036),P(.218*s,.235,.093),.079,.054);
                Fin(lapis,line,P(.089*s,.451,.065),P(.211*s,.249,.121),.06,.044);
                Fin("#B61E45","#501C40",P(.04*s,.427,-.05),P(.316*s,.109,-.217),.087,.049);
                var shoulder=P(.152*s,.675,0);
                Joint(shoulder,new Vector3D(s*.28,1,.43),s*3,s<0?66:-29,24);
                var hand=s<0?P(-.266,.493,.224):P(.281,.519,.23);
                Curve(lapis,.051,.035,shoulder,P(.234*s,.54,.028),hand);
                Egg(lapis,hand.X,hand.Y,hand.Z,.047,.049,.051);
                Egg(gold,shoulder.X,.671,.006,.094,.093,.092);
                Egg(lapis,shoulder.X,.689,.03,.086,.093,.091);
                Fin(sun,gold,shoulder,P(.287*s,.936,-.113),.041,.033);
                Egg("#CC384B",shoulder.X,.683,.123,.021,.029,.012);
                if(s<0){
                    var h=P(-.199,.57,.239);var tip=P(.446,.809,.38);
                    Rod(gold,P(-.409,.493,.189),h,.017,.024);
                    Rod(trim,P(-.258,.693,.235),P(-.153,.45,.239),.017,.017);
                    Fin(sun,brass,h,tip,.074,.021,.28);
                    Fin(bone,steel,h+new Vector3D(.018,0,.016),tip,.057,.022,.28);
                }else{
                    var center=hand+new Vector3D(0,0,.058);
                    for(int j=0;j<10;j++){
                        double t=2*Math.PI*j/10;
                        var rim=center+new Vector3D(.167*Math.Cos(t),.223*Math.Sin(t),0);
                        Fin(gold,brass,center,rim,.061,.027,.75);
                        Fin(lapis,line,center+new Vector3D(0,0,.041),center+.866*(rim-center)+new Vector3D(0,0,.026),.043,.022,.78);
                    }
                    Fin(sun,gold,center+new Vector3D(0,-.268,.079),center+new Vector3D(0,.291,.079),.044,.036);
                    Egg("#D83339",center.X,center.Y,center.Z+.117,.041,.054,.03);
                }
            }
        }
        void DarkRuler(){
            const string ruby="#BC174C",wine="#551434",jade="#10C4BD",shade="#241428";
            Rod(shade,P(0,.003,0),P(0,.727,0),.33,.217,14);
            Egg(steel,0,.309,.242,.193,.176,.057);
            for(int j=-3;j<=3;j++)Rod(teeth,P(j*.032,.26,.277),P(j*.023,.138,.294),.019,.011,5);
            foreach(int s in both){
                Egg(ink,s*.081,.345,.283,.071,.061,.026);
                Egg(fire,s*.077,.349,.304,.029,.024,.016);
                for(int j=0;j<5;j++)Fin("#B55776",wine,P(.194*s,.561-j*.082,.025),P(.486*s,.326-j*.051,.082),.107,.097);
                Fin(gold,brass,P(0,.422,.263),P(.439*s,.819,0),.159,.099);
                Fin(wine,shade,P(0,.438,.28),P(.417*s,.805,.023),.141,.089);
                for(int j=0;j<3;j++){
                    double x=s*(.166+.08*j),y=.553+.064*j,z=.287-.061*j;
                    Egg(sun,x,y,z,.035,.048,.025);Egg(jade,x,y,z+.016,.021,.029,.019);
                }
                Joint(P(.286*s,.509,.139),new Vector3D(1,.34*s,0),4,-37,32);
                var hand=P(.322*s,.383,.252);
                Rod(ink,P(.313*s,.549,.015),hand,.089,.058);
                Egg(jade,hand.X,hand.Y,hand.Z,.06,.053,.044);
                for(int j=-1;j<3;j++)Rod(jade,hand+new Vector3D(.022*j,0,0),hand+new Vector3D(.031*j,.086,.041),.016,.005);
                if(s==1){
                    Rod(gold,hand,P(.322,.524,.245),.009,.01);
                    Rod(ruby,P(.322,.496,.245),P(.322,.574,.245),.025,.063,10);
                }
            }
            Joint(P(0,.602,.022),new Vector3D(1,.3,0),3,19,55);
            Egg(wine,0,.799,0,.145,.208,.125);
            Egg(jade,0,.754,.101,.091,.108,.086);
            Egg(ink,0,.723,.177,.055,.048,.024);
            for(int j=-2;j<=2;j++)Rod(teeth,P(j*.018,.751,.198),P(j*.018,.729,.198),.008,0,6);
            Fin(ink,shade,P(0,.702,.174),P(0,.565,.174),.031,.042);
            Fin(gold,brass,P(0,.839,.141),P(0,1.023,.033),.044,.028);
            foreach(int s in both){
                Rod(ink,P(.013*s,.789,.187),P(.077*s,.815,.153),.016,.012);
                Egg(fire,.044*s,.793,.186,.018,.009,.008);
                Curve(ruby,.078,.057,P(.107*s,.914,0),P(.22*s,.984,0),P(.323*s,.886,0),P(.288*s,.775,.046),P(.197*s,.738,.069));
                Curve(gold,.057,0,P(.197*s,.738,.069),P(.143*s,.781,.079),P(.182*s,.873,.094));
            }
        }
        void Treasure(int id){
            string red="#E6384C",purple="#7657AD",dark="#34334D";
            if(id==192){
                Block(steel,0,.259,0,.43,.239,.282);Block(ink,0,.503,0,.433,.014,.286);
                Block(bone,0,.599,0,.454,.085,.30);
                Curve(steel,.031,.031,P(-.157,.686,0),P(-.157,.798,0),P(.157,.798,0),P(.157,.686,0));
                Block(steel,0,.501,.319,.071,.072,.022);
                Block(red,0,.243,.29,.055,.137,.021);Block(red,0,.243,.29,.127,.05,.021);
            }else if(id==193||id==195){
                Rod(id==193?ink:gold,P(0,.01,0),P(0,.183,0),.459,.497,32);
                Rod(id==193?dark:sun,P(0,.183,0),P(0,.249,0),.49,.403,32);
                for(int j=0;j<8;j++){
                    double a=Math.PI*j/4;
                    var r=new Vector3D(Math.Sin(a),0,Math.Cos(a));
                    var w=new Vector3D(r.Z,0,-r.X);
                    Plate(id==193?ink:j%2==1?sun:fire,id==193?dark:gold,P(0,.253,0),P(0,.251,0)+.417*r,.133*w,new Vector3D(0,.043,0),.75);
                }
                Egg(id==193?dark:red,0,.281,0,.113,.054,.113);
            }else if(id==194){
                Rod(brass,P(0,0,0),P(0,.171,0),.419,.387,16);
                Rod("#BC3629",P(0,.092,0),P(0,.669,0),.29,.29,16);
                Egg("#CC4A31",0,.66,0,.31,.324,.31);
                for(int j=0;j<3;j++){
                    Egg(brass,0,.421+j*.183,.293,.074,.076,.038);
                    Egg(sky,0,.421+j*.183,.317,.052,.054,.032);
                }
                Block(ink,0,.231,.284,.048,.077,.034);
            }else if(id==196||id==197||id==199){
                string edge=id==199?"#376756":id==197?purple:gold;
                string page=id==199?"#E2C391":id==197?bone:ink;
                Block(page,0,.5,0,.337,.448,.025);
                foreach(int s in both){
                    Rod(edge,P(.337*s,.023,0),P(.337*s,.982,0),.046,.045);
                    Rod(edge,P(-.341,.5+s*.447,0),P(.341,.5+s*.447,0),.018,.018);
                }
                if(id==196){
                    Egg(gold,0,.688,0,.188,.181,.126);
                    Egg(ink,0,.638,.048,.154,.147,.117);
                    foreach(int s in both)Egg(red,.059*s,.679,.152,.025,.02,.021);
                    for(int i=-3;i<=3;i++)Egg(teeth,.025*i,.595,.157,.01,.021,.014);
                }
                if(id==197){
                    Egg(purple,0,.5,0,.211,.211,.049);
                    for(int j=0;j<6;j++){
                        double a=j*Math.PI/3;
                        Rod(bone,P(.174*Math.Cos(a),.5+.174*Math.Sin(a),.062),P(.174*Math.Cos(a+2.094),.5+.174*Math.Sin(a+2.094),.062),.01,.01);
                    }
                }
                for(int j=0;j<(id==199?7:2);j++)
                    Block(id==199?ink:edge,0,.177+.085*j,.035,.194-.027*(j%3),.012,.011);
            }else if(id==198){
                Egg(ink,0,.413,0,.291,.32,.233);
                Egg(dark,0,.797,0,.166,.206,.149);
                foreach(int s in both){
                    Curve(dark,.081,.099,P(.201*s,.533,0),P(.422*s,.339,0),P(.427*s,.121,.136));
                    Egg(steel,.392*s,.092,.152,.154,.115,.152);
                    Block(s<0?red:"#3B52F7",s*.261,.491,.152,.107,.116,.066);
                    Egg(sky,.067*s,.806,.133,.037,.016,.018);
                }
            }else if(id==200){
                Egg("#485494",0,.503,0,.451,.458,.444);
                for(int j=0;j<7;j++){
                    var a=P(0,.5,.456);
                    for(int k=1;k<=14;k++){
                        double t=k/14.0,phi=j*.8976+2.39*t;
                        var b=P(.43*t*Math.Cos(phi),.5+.43*t*Math.Sin(phi),.458*Math.Sqrt(1-.91*t*t));
                        Rod(steel,a,b,.044-.028*t,.043-.028*t);a=b;
                    }
                }
            }else{
                Egg(dark,0,.366,0,.268,.368,.268);
                Rod(dark,P(0,.53,0),P(0,.914,0),.243,.086);
                foreach(int s in both)Fin(purple,ink,P(0,.655,0),P(.277*s,.986,0),.124,.043);
                Egg(gold,0,.388,.251,.107,.107,.021);
            }
        }
    }
}
