using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        const string gatePath="Prints/gate";
        public static bool ImportedGate(int id){
            return id>=124&&id<=127&&File.Exists(gatePath+".mesh")&&File.Exists(gatePath+".skin.png");
        }
        sealed class JointRig {
            public GeometryModel3D model;
            public byte[] bone,joint;
            public float[] weight;
            public int[] parent;
            public Vector3D[] shift,scale;
            public Matrix3D[] bind;
            public Quaternion[][,] clips;
            public JointRig(string path,int vertices,int indices,int nodes,int joints,int[] lengths,bool weighted=false){
                parent=new int[nodes];shift=new Vector3D[nodes];scale=new Vector3D[nodes];
                bind=new Matrix3D[joints];clips=new Quaternion[lengths.Length][,];
                model=(GeometryModel3D)FigureArt(path).Children[0];model.Freeze();
                using(var r=new BinaryReader(File.OpenRead(path+".mesh"))){
                    int n=r.ReadInt32(),ix=r.ReadInt32();
                    if(n!=vertices||ix!=indices)throw new InvalidDataException(path+" mesh");
                    r.BaseStream.Position+=20*n+4*ix;
                    if(weighted){
                        joint=r.ReadBytes(joints);bone=new byte[n*4];weight=new float[n*4];
                        for(int i=0;i<n;i++){
                            for(int k=0;k<4;k++)bone[i*4+k]=r.ReadByte();
                            for(int k=0;k<4;k++)weight[i*4+k]=r.ReadSingle();
                        }
                    }else bone=r.ReadBytes(n);
                    for(int i=0;i<nodes;i++){
                        parent[i]=r.ReadInt32();
                        shift[i]=new Vector3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                        scale[i]=new Vector3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    }
                    for(int i=0;i<joints;i++)bind[i]=new Matrix3D(
                        r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),
                        r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),
                        r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),
                        r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                    for(int k=0;k<lengths.Length;k++){
                        int length=r.ReadInt32();
                        if(length!=lengths[k])throw new InvalidDataException(path+" track");
                        clips[k]=new Quaternion[length,nodes];
                        for(int f=0;f<length;f++)for(int j=0;j<nodes;j++){
                            var q=new Quaternion(r.ReadSingle(),r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                            q.Normalize();clips[k][f,j]=q;
                        }
                    }
                }
            }
            public void Apply(Matrix3D[] world,int i,Quaternion rot,Vector3D? position=null){
                var local=Matrix3D.Identity;local.Scale(scale[i]);local.Rotate(rot);local.Translate(position??shift[i]);
                if(parent[i]>=0)local.Append(world[parent[i]]);
                world[i]=local;
            }
            public Quaternion Sample(int k,int j,double frame){
                var clip=clips[k];int last=clip.GetLength(0)-1;
                frame=Math.Max(0,Math.Min(last,frame));int a=(int)frame;
                return Quaternion.Slerp(clip[a,j],clip[Math.Min(last,a+1),j],frame-a);
            }
        }
        static JointRig gateRig;
        static int GateSection(byte joint){return joint>=8?124:joint==7?125:126;}
        void GateFigure(int id){
            skyImported=true;
            var rig=gateRig??(gateRig=new JointRig(gatePath,6776,14994,17,15,new[]{62,493,191,91,21}));
            var src=(MeshGeometry3D)rig.model.Geometry;
            var mesh=new MeshGeometry3D();
            var map=new int[rig.bone.Length];
            var bones=new byte[map.Length];
            for(int i=0;i<map.Length;i++){
                if(id!=127&&GateSection(rig.bone[i])!=id){map[i]=-1;continue;}
                map[i]=mesh.Positions.Count;bones[map[i]]=rig.bone[i];
                mesh.Positions.Add(src.Positions[i]);mesh.TextureCoordinates.Add(src.TextureCoordinates[i]);
                mesh.Normals.Add(src.Normals[i]);
            }
            for(int i=0;i<src.TriangleIndices.Count;i+=3){
                int a=map[src.TriangleIndices[i]],b=map[src.TriangleIndices[i+1]],c=map[src.TriangleIndices[i+2]];
                if(a<0&&b<0&&c<0)continue;
                if(a<0||b<0||c<0)throw new InvalidDataException("Gate Guardian section seam");
                mesh.TriangleIndices.Add(a);mesh.TriangleIndices.Add(b);mesh.TriangleIndices.Add(c);
            }
            root.Children.Add(new GeometryModel3D(mesh,rig.model.Material){BackMaterial=rig.model.BackMaterial});
            var rest=new Point3D[mesh.Positions.Count];mesh.Positions.CopyTo(rest,0);
            var positions=new Point3D[rest.Length];
            var world=new Matrix3D[17];var skin=new Matrix3D[15];
            int face=id==125?7:id==126?0:8;
            var focus=id==125?P(0,10,-3):id==126?P(0,-7,-8):P(0,33,8);
            double unit=id==125?.021:id==126?.012:.01;
            var center=id==125?P(0,10,-14):id==124?P(0,31,-10):P(0,0,-13);
            var origin=id==125?P(0,.32,0):new Point3D();
            snout=0;
            var trim=new MatrixTransform3D();
            joints.Add(q=>{
                double idle=(q.clock*30)%61,wind=Sat(q.wind),strike=Sat(q.strike);
                // The long track named Defeat is a raised-arm flourish. Short
                // Reaction actually ends on the floor. Remove world travel.
                for(int i=0;i<17;i++){
                    var rot=rig.Sample(0,i,idle);
                    if(q.gateRise>0){
                        double u=q.gateRise;
                        rot=Quaternion.Slerp(rot,rig.Sample(1,i,105+320*u),Smooth(u*7)*Smooth((1-u)*7));
                    }else{
                        if(wind>0)rot=Quaternion.Slerp(rot,rig.Sample(3,i,18),wind);
                        if(strike>0)rot=Quaternion.Slerp(rot,rig.Sample(1,i,310),strike);
                    }
                    if(q.hit>0)rot=Quaternion.Slerp(rot,rig.Sample(4,i,9),Sat(q.hit));
                    if(q.fall>0)rot=Quaternion.Slerp(rot,rig.Sample(2,i,56+134*q.fall),Smooth(q.fall*3));
                    rig.Apply(world,i,rot);
                }
                var anchor=rig.bind[face]*world[face+2];
                var pivot=id<=125?anchor.Transform(center):center;
                var offset=(Vector3D)origin-(Vector3D)pivot*unit;
                if(id==125)offset.Y+=.165*wind+.027*Math.Sin(q.clock*2.7)+.043*q.hit;
                if(id==124)offset.Y+=.032*Math.Sin(q.clock*2.7)+.07*wind-.10*q.fall;
                for(int i=0;i<15;i++){
                    var m=rig.bind[i]*world[i+2];
                    m.Scale(new Vector3D(unit,unit,unit));m.Translate(offset);
                    if(id==127&&q.gateRise>0){
                        double h=1-Smooth((q.gateRise-.035)/.31);
                        m.Translate(YAxis*(i>=8?.52*h:i==7?.23*h:0));
                    }
                    skin[i]=m;
                }
                double bottom=double.PositiveInfinity;
                for(int i=0;i<rest.Length;i++){
                    positions[i]=skin[bones[i]].Transform(rest[i]);
                    bottom=Math.Min(bottom,positions[i].Y);
                }
                headAt=skin[face].Transform(focus);
                if(id>=126){
                    for(int i=0;i<positions.Length;i++)positions[i].Y-=bottom;
                    headAt.Y-=bottom;
                }
                if(id==125||id==126){
                    // Local accessories follow the imported core, including recoil.
                    var mount=Matrix3D.Identity;
                    mount.Translate(-(Vector3D)origin);
                    mount.Scale(new Vector3D(1/unit,1/unit,1/unit));
                    mount.Translate((Vector3D)center);
                    mount.Append(skin[face]);
                    if(id==126)mount.Translate(-YAxis*bottom);
                    trim.Matrix=mount;
                }
                var posed=new Point3DCollection(positions);posed.Freeze();mesh.Positions=posed;
            });
            Pose(new Beat());
            if(id==125){
                // The waist contains only the green core. Retain the native
                // articulated arms for the standalone wind spirit.
                Joint(origin,YAxis,0,0);part.Transform=trim;
                var core=Here();
                foreach(int s in both){
                    Egg("#BC8723",.202*s,.405,-.006,.086,.093,.083);
                    Curve("#FFD956",.014,.008,P(.102*s,.404,.18),P(.077*s,.469,.155),P(.042*s,.511,.106));
                }
                Jewel(P(0,.468,.165),.036,"#D99022","#A81329");
                WindArms(core,false,true);Body();
            }else if(id==126){
                Joint(origin,YAxis,0,0);part.Transform=trim;
                Egg("#263E99",0,.028,-.081,.143,.061,.118);
                Loop("#699DEF",P(0,.042,-.076),YAxis,.105,.012,24);
                Egg("#547CDB",0,.052,-.076,.099,.051,.098);
                foreach(int s in both){
                    for(int i=0;i<3;i++){
                        var start=P(.105*s,.028-.044*i,-.095);
                        var end=P((.292-.015*i)*s,.111-.11*i,-.174);
                        Fin("#3949BC","#192C76",start,end,.063,.056);
                    }
                }
                Body();
            }
        }
    }
}
