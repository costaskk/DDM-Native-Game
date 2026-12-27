using System;
using System.IO;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        static readonly GeometryModel3D[] gods=new GeometryModel3D[2];
        static string GodPath(int id){return id==244?"Prints/obelisk":"Prints/ra";}
        public static bool ImportedGod(int id){
            if(id==243)return HasSkyMesh();
            return (id==244||id==245)&&File.Exists(GodPath(id)+".mesh")&&File.Exists(GodPath(id)+".skin.png");
        }
        // Keep shared bind geometry frozen. Every instance owns its pose and shadow.
        void DivineMesh(int id){
            skyImported=true;
            var model=gods[id-244];
            if(model==null){
                model=(GeometryModel3D)FigureArt(GodPath(id)).Children[0];
                model.Freeze();gods[id-244]=model;
            }
            var src=(MeshGeometry3D)model.Geometry;
            var mesh=new MeshGeometry3D{TriangleIndices=src.TriangleIndices,TextureCoordinates=src.TextureCoordinates,Normals=src.Normals,Positions=src.Positions};
            root.Children.Add(new GeometryModel3D(mesh,model.Material){BackMaterial=model.BackMaterial});
            var rest=new Point3D[src.Positions.Count];src.Positions.CopyTo(rest,0);
            var posed=new Point3D[rest.Length];snout=0;jawCount++;
            Action<Beat> sample=id==244?BindTitan(rest,posed):BindSun(rest,posed);
            joints.Add(q=>{
                sample(q);
                var points=new Point3DCollection(posed);points.Freeze();mesh.Positions=points;
            });
            Pose(new Beat());
        }
        sealed class TitanRig {
            public int[] parent,offset;
            public string[] name;
            public Point3D[] pivot;
            public int[] bone;
            public double[] weight;
            public TitanRig(int count){
                using(var rd=new BinaryReader(File.OpenRead(GodPath(244)+".mesh"))){
                    int n=rd.ReadInt32(),ix=rd.ReadInt32();
                    rd.BaseStream.Position+=20*n+4*ix;
                    int k=rd.ReadInt32();
                    parent=new int[k];name=new string[k];pivot=new Point3D[k];
                    for(int i=0;i<k;i++){
                        parent[i]=rd.ReadInt32();
                        pivot[i]=P(rd.ReadSingle(),rd.ReadSingle(),rd.ReadSingle());
                        name[i]=rd.ReadString();
                    }
                    var ids=new System.Collections.Generic.List<int>();
                    var w=new System.Collections.Generic.List<double>();
                    offset=new int[count+1];
                    for(int i=0;i<n;i++){
                        int size=rd.ReadByte();double sum=0;
                        for(int j=0;j<size;j++){ids.Add(rd.ReadByte());double a=rd.ReadSingle();sum+=a;w.Add(a);}
                        for(int j=offset[i];j<w.Count;j++)w[j]/=sum;
                        offset[i+1]=ids.Count;
                    }
                    bone=ids.ToArray();weight=w.ToArray();
                }
            }
        }
        static TitanRig titanRig;
        Action<Beat> BindTitan(Point3D[] rest,Point3D[] posed){
            var rig=titanRig??(titanRig=new TitanRig(rest.Length));
            var world=new Matrix3D[rig.name.Length];
            int head=Array.IndexOf(rig.name,"Head");
            return q=>{
                double t=q.clock,breath=Math.Sin(2.16*t),swing=Math.Sin(1.42*t),hit=q.hit,fall=q.fall;
                double drive=q.strike-.46*q.wind;
                for(int i=0;i<world.Length;i++){
                    string label=rig.name[i];double s=label.StartsWith("R_",StringComparison.Ordinal)?-1:1;
                    var m=Matrix3D.Identity;var p=rig.pivot[i];
                    double x=0,y=0,z=0;
                    switch(label){
                    case "UpperBody":x=2*breath+9*drive+13*q.impact-8*hit+36*fall;y=4*swing-18*drive;break;
                    case "Head":x=-3*breath-6*drive-12*q.impact+19*fall;y=6*Math.Sin(t*1.07)+14*drive;break;
                    case "Jaw":x=23*JawOpen(q)+1.2*breath;break;
                    case "L_Wing":case "R_Wing":y=-s*(33+5*breath+14*drive-24*q.fold+22*q.impact-19*fall);break;
                    case "L_Wing1":case "R_Wing1":y=-s*(6+4*Math.Sin(t*2.16-.7));break;
                    case "L_Arm":case "R_Arm":
                        z=-s*(57+3*breath-(s>0?45:12)*drive-74*q.fold+-6*q.impact+17*fall);
                        y=-s*(18+(s>0?55:9)*drive+11*q.fold-12*hit);break;
                    case "L_ShoulderAromor":case "R_ShoulderAromor":z=s*(34-37*q.fold-17*drive);break;
                    case "L_ForeArm":case "R_ForeArm":
                        y=-s*(53+(s>0?-43:9)*drive+6*breath-26*fall);
                        x=-19+14*s-41*q.fold+25*q.impact+12*fall;break;
                    case "L_Hand":case "R_Hand":x=9+4*swing-10*q.wind;break;
                    case "L_UpLeg":case "R_UpReg":z=s*12;x=-8+s*4-13*q.impact-23*fall;break;
                    case "L_Leg":case "R_Reg":x=12+24*q.impact+39*fall;z=-s*9;break;
                    case "L_Foot":case "R_Foot":x=-4-s*4-11*q.impact;y=s*14;break;
                    default:
                        if(label.EndsWith("_a")||label.EndsWith("_b")||label.EndsWith("_c")){
                            double curl=label.Contains("Thumb")?27:52+12*drive+13*q.impact-15*fall+3*breath;
                            z=-s*curl;
                        }
                        break;
                    }
                    if(z!=0)m.RotateAt(new Quaternion(Z1,z),p);
                    if(y!=0)m.RotateAt(new Quaternion(YAxis,y),p);
                    if(x!=0)m.RotateAt(new Quaternion(X1,x),p);
                    if(rig.parent[i]>=0)m.Append(world[rig.parent[i]]);
                    world[i]=m;
                }
                for(int i=0;i<rest.Length;i++){
                    var a=new Point3D();
                    for(int j=rig.offset[i];j<rig.offset[i+1];j++){
                        var b=world[rig.bone[j]].Transform(rest[i]);double w=rig.weight[j];
                        a.X+=w*b.X;a.Y+=w*b.Y;a.Z+=w*b.Z;
                    }
                    posed[i]=a;
                }
                headAt=world[head].Transform(P(0,2.61,.268));
            };
        }
        struct SolarWeight {
            public double wing,tail,head,jaw,arm,side;
            public SolarWeight(Point3D p){
                double x=p.X,y=p.Y,z=p.Z,w=Math.Abs(x);
                side=x<0?-1:1;
                wing=Smooth((w-.082)/.226)*Smooth((.231-z)/.163)*Smooth((y+.22+.53*w)/.221);
                tail=Smooth((-x-.211)/.242)*Smooth((-.074-y)/.167);
                wing*=1-tail;
                head=Smooth((y-.104)/.19)*Smooth((z-.026)/.189)*(1-wing);
                jaw=head*Smooth((z-.286)/.093)*Smooth((.329-y)/.043);
                arm=Smooth((z-.184)/.184)*Smooth((y+.242)/.18)*(1-head);
            }
        }
        Action<Beat> BindSun(Point3D[] rest,Point3D[] posed){
            var weights=Array.ConvertAll(rest,p=>new SolarWeight(p));
            var face=P(-.062,.314,.466);
            var aim=new SolarWeight(face);aim.head=1;aim.jaw=0;
            return q=>{
                double t=q.clock,fall=q.fall,move=q.strike-.52*q.wind;
                double yaw=.37+.076*Math.Sin(1.7*t)-.18*move;
                double open=.17*Math.Sin(t*2.7)-.16*move-1.08*q.fold-.16*q.impact+.55*fall;
                double sweep=.14*Math.Sin(t*2.7-.85)+.19*q.wind-.16*q.strike-.56*q.fold+.21+.11*q.impact;
                double curl=.32*Math.Sin(t*1.94)+.36*move;
                double nod=.093*Math.Sin(t*2.34)+.24*q.wind-.22*q.strike-.41*q.fold+.17*q.impact-.61*fall;
                double gape=.42*JawOpen(q);
                double lift=.031*Math.Sin(t*2.7-.72)-.23*fall-.057*q.hit;
                for(int i=0;i<=rest.Length;i++){
                    var a=i==rest.Length?face:rest[i];var w=i==rest.Length?aim:weights[i];
                    double x=a.X,y=a.Y,z=a.Z,s=w.side;
                    TurnJoint(ref x,ref z,.14*s,.01,-s*open,w.wing);
                    TurnJoint(ref x,ref y,.14*s,.23,s*sweep,w.wing);
                    TurnJoint(ref z,ref y,-.16,-.18,curl,w.tail);
                    TurnJoint(ref z,ref y,.286,.319,-gape,w.jaw);
                    TurnJoint(ref z,ref y,.109,.177,nod,w.head);
                    TurnJoint(ref z,ref y,.204,.039,.41*q.wind-.63*move+.11*s*Math.Sin(t*2),w.arm);
                    TurnJoint(ref z,ref x,0,0,yaw,1);
                    y+=lift*Smooth((a.Y+.61)/.68);
                    z+=.128*move*w.head;
                    if(i==rest.Length)headAt=P(x,y,z);else posed[i]=P(x,y,z);
                }
            };
        }
    }
}
