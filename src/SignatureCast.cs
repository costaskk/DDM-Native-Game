using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        // The mounted Gaia sculpt has separate rider, horse, lance and base islands.
        void MountGaia(Model3DGroup parent){
            var original=(GeometryModel3D)FigureArt("Art/35").Children[0];
            var mesh=(MeshGeometry3D)original.Geometry;
            if(mesh.Positions.Count!=4862)throw new InvalidOperationException("Rebind mounted Gaia after changing the Workshop mesh");
            var foot=mesh.Positions.Skip(4668).ToArray();
            double cx=(foot.Min(p=>p.X)+foot.Max(p=>p.X))/2,cz=(foot.Min(p=>p.Z)+foot.Max(p=>p.Z))/2,k=.94/mesh.Bounds.SizeY;
            Hinge(parent,P(0,.603,-.08),X1,3,14,24);
            var saddle=Here();
            for(int j=0;j<3;j++){
                int start=j==0?0:4572+(j-1)*48,n=j==0?2636:48;
                if(j>0)Hinge(saddle.g,P(j==1?-.169:.169,.646,-.035),X1,4,36,-26);
                var g=new MeshGeometry3D();
                for(int i=start;i<start+n;i++){
                    var p=mesh.Positions[i];
                    g.Positions.Add(P((p.X-cx)*k-.062,(p.Y-mesh.Bounds.Y)*k+.044,(p.Z-cz)*k-.131));
                    g.TextureCoordinates.Add(mesh.TextureCoordinates[i]);g.Normals.Add(mesh.Normals[i]);
                }
                var tris=mesh.TriangleIndices;
                for(int i=0;i<tris.Count;i+=3){
                    if(tris[i]<start||tris[i+1]<start||tris[i+2]<start||tris[i]>=start+n||tris[i+1]>=start+n||tris[i+2]>=start+n)continue;
                    for(int t=0;t<3;t++)g.TriangleIndices.Add(tris[i+t]-start);
                }
                g.Freeze();part.Children.Add(new GeometryModel3D(g,original.Material){BackMaterial=original.Material});
            }
        }

        void HeraldDragon(int id){
            bool rider=id==34,curse=rider||id==36,old=id==61,skull=id==99,metal=id==178,shine=id==213,chaos=id==352;
            string hide=curse?"#C69320":old?"#B34713":skull?"#292034":metal?"#454059":shine?"#B6D7F3":"#105054";
            string trim=curse?"#FFE570":old?"#F68B26":skull?"#E2CE95":metal?"#88829E":shine?"#EBF8FF":"#D7AF5C";
            string web=curse?"#DBA722":old?"#522023":skull?"#161224":metal?"#242236":shine?"#486EB3":"#102339";
            string belly=old?"#ED5B56":curse?"#EEE093":shine?"#638CCC":metal?"#2D2942":skull?"#AA2161":"#2A7872";
            string gem=shine?"#1264EC":chaos?"#4BDFD6":skull?"#FF36A6":"#FC242C";
            c=hide;
            Hinge(root,P(0,.26,-.12),YAxis,8,-24,36);
            double[] tail={0,.28,-.11,.1,.095,.03,.146,-.28,.084,.082,.2,.08,-.32,.061,.056,.355,.065,-.208,.047,.046,.414,.075,.016,.033,.031,.396,.145,.16,.022,.021,.325,.215,.23,.012,.012};
            Tube(hide,1,tail);Ridge(tail,.14,.95,curse?15:8,curse?.046:.029,trim,web,t=>YAxis);
            if(!old)TailTip("blade",Along(tail,1),new Vector3D(-.6,.6,.7),trim,web);
            Joint(P(0,.25,-.08),X1,2.4,12,41);var core=Here();trunkSeat=core;
            double w=old?.225:skull?.188:curse?.115:.145;
            double[] body={0,.19,-.12,w*.61,.091,0,.316,-.062,w*.94,w*.86,0,.45,-.03,w,w,0,.53,0,w*1.1,w*.92,0,.6,.032,w*.58,w*.58};
            Tube(hide,1,body);
            for(int i=0;i<6;i++){
                double p=i/5.0;
                Egg(belly,0,.266+.274*p,w*(.43+.4*p),w*(.57+.17*p),.043,.05);
            }
            if(rider)MountGaia(core.g);
            foreach(int s in both){
                Sit(core);
                if(curse||skull){
                    for(int i=0;i<5;i++){
                        double ribY=.535-i*.049,r=w*(1-.069*i);
                        Curve(trim,.027,.007,P(.41*s*r,ribY,-.089),P(1.09*s*r,ribY+.024,.022),P(.76*s*r,ribY-.014,r*.85),P(.1*s*r,ribY-.05,r*1.18));
                    }
                }
                if(!curse){
                    Leg(core.g,s,old?.119:.076,s,.105,.313,-.092,old?.246:.178,.203,.083,.192,.082,-.04,.18,.04,.091);
                    var sh=P(w*s,.513,.006);var elbow=P((w+.127)*s,old?.554:.379,.049);
                    var wrist=P((w+.113)*s,old?.637:.345,.21);
                    Hinge(core.g,sh,X1,6,-44,32);
                    Rod(hide,sh,elbow,.068,.045);Egg(hide,elbow.X,elbow.Y,elbow.Z,.053,.05,.058);
                    if(!old)Fin(trim,web,sh,P((w+.14)*s,.649,-.08),.068,.038);
                    Hinge(part,elbow,YAxis,5*s,-21*s,41*s);
                    Rod(hide,elbow,wrist,.067,.041);Egg(hide,wrist.X,wrist.Y,wrist.Z,.059,.046,.052);
                    for(int j=-1;j<2;j++)Curve(old?bone:trim,.024,.002,wrist,P(wrist.X+.046*j,wrist.Y+.011,.295),P(wrist.X+.052*j,wrist.Y-.069,.33));
                    if(shine||chaos)Jewel(P(w*s,.52,.082),.046,trim,gem);
                }
                var pin=P(w*.67*s,.52,-.082);
                if(shine||metal){
                    Hinge(core.g,pin,YAxis,8*s,-33*s,49*s);
                    var tip=P(.449*s,.914,-.154);
                    Fin(hide,web,pin,tip,.091,.045);
                    for(int j=0;j<6;j++){
                        double q=j*.056;
                        var start=P((.434-q*.75)*s,.879-q,-.149);
                        var end=P((.74-.95*q)*s,.978-1.91*q,-.243);
                        Fin(trim,web,start,end,.061,.026,.64);
                        Fin(hide,web,start,P(end.X*.98,end.Y-.025,end.Z+.013),.036,.022);
                    }
                    Jewel(P(.419*s,.87,-.11),.063,web,gem);
                }else Span(core.g,s,pin,old?.66:curse?1.38:1.16,old?15:-16,6,curse||chaos?trim:hide,web,trim,skull);
            }
            Sit(core);
            if(shine||chaos)Jewel(P(0,.43,w+.042),.073,trim,gem);
            double y0=rider?.67:old?.693:skull?.743:chaos?.934:.841,z0=rider?.303:old?.223:.132;
            double k=old?1.69:skull?1.46:curse?.99:1.18;
            double[] neck={0,.51,.035,.092,.09,0,.589,z0*.43,.08,.08,0,.58+(y0-.58)*.6,z0*.41,.062,.065,0,y0,z0,.057,.063};
            var head=Neck(core.g,neck,k,hide,belly,old?bone:trim,web,old?"ram":skull?"nose":"swept",old?"#8FE6FF":gem,0,old?7:-4,.52,false,0,.82);
            Sit(head);if(shine||metal)return;
            double y=headAt.Y,z=headAt.Z;
            foreach(int s in both){
                if(old){
                    Curve(bone,.014,.002,P(.095*s,y-.02,z+.227),P(.219*s,y+.012,z+.18),P(.245*s,y-.064,z+.161),P(.233*s,y-.142,z+.233));
                    Egg("#F5872F",.08*s,y+.042,z+.078,.078,.045,.089);
                }else{
                    Fin(trim,web,P(.047*s,y+.021,z),P((chaos?.24:.144)*s,y+(rider?.093:.16),z-.202),.042,.024);
                    Fin(trim,hide,P(.039*s,y-.017,z+.096),P(.138*s,y-.067,z-.026),.029,.023);
                    if(chaos)for(int j=0;j<6;j++)Vane(j%2==0?"#563671":"#36345F",web,P(.061*s,y-.022*j,z-.032),P((.11+j*.024)*s,y+.09-j*.042,z-.353),.046,.029,.03);
                }
            }
            if(!old){
                Fin(skull?belly:trim,web,P(0,y+.031,z+.17*k),P(0,y+.119*k,z-.092),.056*k,.033);
                Jewel(P(0,y+.073*k,z+.069*k),.023*k,trim,gem);
            }
        }
        void SwordBearer(int id){
            bool wizard=id==354,free=id==356;
            string plate=wizard?"#71359B":free?"#BF7437":"#28274D",edge=wizard?"#CB89EC":free?"#F2AB60":"#8687C9";
            string under=wizard?"#351E51":free?"#482131":"#131328",rim=wizard?"#F6CB74":"#C8C9DA";
            c=under;
            Joint(P(0,.35,0),new Vector3D(.8,.35,0),2,17,49);
            var torso=Here();trunkSeat=torso;
            Tube(under,1,0,.298,-.05,.087,.07,0,.448,0,.081,.061,0,.597,.015,.151,.093,0,.673,0,.091,.065,0,.72,.01,.047,.046);
            for(int j=0;j<4;j++)Egg(plate,0,.405+j*.051,.019,.092+.007*j,.045,.066);
            Loop(rim,P(0,.397,0),YAxis,.093,.017,24);
            Jewel(P(0,.397,.09),.032,rim,red);
            foreach(int s in both){
                Sit(torso);
                Egg(plate,s*.064,.606,.059,.095,.074,.071);
                if(!free)Fin(edge,plate,P(.16*s,.663,.048),P(.018*s,.51,.119),.051,.022);
                else for(int i=0;i<3;i++)Egg(edge,s*.034,.526-i*.045,.082,.036,.03,.021);
                Fin(plate,under,P(.079*s,.438,.005),P(.185*s,wizard?.149:.29,-.064),.078,.04);
                var hip=P(.068*s,.342,-.04);var knee=P(.157*s,.203,s*.112);
                var heel=P(.17*s,.059,s*.14-.044);
                Hinge(torso.g,hip,X1,.8*s,-7*s,23);
                Rod(under,hip,knee,.082,.051);
                Rod(plate,knee,heel,.063,.036);
                Egg(plate,heel.X,.035,heel.Z+.038,.054,.035,.092);
                Fin(edge,plate,P(knee.X,knee.Y+.061,knee.Z+.035),P(heel.X,.053,heel.Z+.045),.052,.028);
                Loop(rim,heel,YAxis,.044,.008,16);
                if(wizard||free){
                    Hinge(torso.g,P(.064*s,.64,-.051),X1,5,21,-40);
                    for(int j=0;j<4;j++)Vane(wizard?"#9F1834":under,"#370E26",P(.035*s*j,.61,-.045),P((.065+.093*j)*s,.065+.027*j,-.347),.096,.051,.041);
                }
                var sh=P(.158*s,.622,0);var elbow=P((free?.267:.239)*s,.477,.092);
                var wrist=P(s<0?-.134:.127,s<0?.531:.432,s<0?.286:.264);
                Hinge(torso.g,sh,X1,3,s<0?53:-26,55);
                Rod(plate,sh,elbow,.067,.044);Egg(plate,sh.X,sh.Y,0,.079,.085,.078);
                if(!free){
                    Fin(plate,under,P(.102*s,.592,0),P((wizard?.363:.393)*s,wizard?.851:.751,-.091),.128,.074);
                    Fin(edge,plate,P(.11*s,.599,.064),P(.353*s,wizard?.807:.747,-.042),.028,.018);
                    if(!wizard){
                        for(int j=0;j<3;j++)Fin(plate,edge,P((.192+j*.037)*s,.717-j*.03,-.013),P((.319+j*.049)*s,.59-j*.058,.033),.063,.043);
                        Jewel(P(.227*s,.642,.066),.046,rim,red);
                    }
                }
                Hinge(part,elbow,YAxis,4*s,s<0?43:-37,-31*s);
                Rod(free?rim:plate,elbow,wrist,.069,.037);
                for(int j=0;j<5;j++){
                    var p=elbow+(wrist-elbow)*(.16+.173*j);
                    Loop(free?"#89828A":rim,p,wrist-elbow,.061-.004*j,.008,14);
                }
                Hand(s,wrist.X,wrist.Y,wrist.Z,free?plate:under,1.22,false);
                if(s==-1&&(wizard||free)){
                    var dir=new Vector3D(.935,.185,.21);
                    var base0=wrist+dir*.103;
                    Rod(under,wrist-dir*.143,base0,.018,.018);
                    Rod(gold,base0+new Vector3D(-.064,.099,0),base0+new Vector3D(.064,-.099,0),.021,.021);
                    Jewel(base0+new Vector3D(0,0,.023),.036,gold,red);
                    Fin(wizard?"#BDFFF2":rim,steel,base0,base0+dir*.675,free?.073:.042,.019,.18);
                }else if(!wizard&&!free){
                    Fin(rim,plate,elbow,wrist+new Vector3D(.104*s,-.035,.308),.066,.037);
                }
            }
            Hinge(torso.g,P(0,.697,.006),YAxis,6,-18,-33);
            Egg(free?edge:under,0,.763,.019,.08,.105,.086);
            if(!free){
                Tube(plate,1,0,.735,0,.086,.084,0,.817,0,.097,.097,0,.868,-.02,.067,.067,0,wizard?1.063:.942,wizard?-.138:-.069,.004,.005);
                Fin(edge,plate,P(0,.789,.102),P(0,wizard?1.045:.92,-.059),.034,.015);
                Jewel(P(0,.83,.093),.022,rim,red);
            }
            foreach(int s in both){
                Rod(free?ink:red,P(.012*s,.764,.106),P(.052*s,.779,.091),.005,.009);
                if(free){
                    for(int j=0;j<8;j++)Vane(j%2==0?"#161620":"#262433",under,P(.033*s,.824,.054-.016*j),P((.08+.035*j)*s,1.044-.035*j,-.128-.018*j),.051,.02,.025);
                }else{
                    Fin(edge,plate,P(.058*s,.69,.059),P(.135*s,.91,-.071),.037,.023);
                    Fin(rim,plate,P(.069*s,.754,.071),P(.014*s,.686,.095),.029,.017);
                }
            }
        }
    }
}
