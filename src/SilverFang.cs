using System;
using System.IO;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        const string fangPath="Prints/silver-fang";
        public static bool ImportedFang(int id){
            return id==57&&File.Exists(fangPath+".mesh")&&File.Exists(fangPath+".skin.png");
        }
        static JointRig fangRig,chaosRig;
        static Vector3D[] ritualStaff;
        static Vector3D StaffShift(JointRig rig,double t){
            if(ritualStaff==null){
                const int frames=513;
                var keys=new Vector3D[frames];
                using(var r=new BinaryReader(File.OpenRead("Prints/black-chaos.mesh"))){
                    r.BaseStream.Seek(-frames*12,SeekOrigin.End);
                    for(int i=0;i<frames;i++)keys[i]=new Vector3D(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());
                }
                ritualStaff=keys;
            }
            double f=512*Sat(t);int a=Math.Min(511,(int)f);
            var pos=ritualStaff[a]+(ritualStaff[a+1]-ritualStaff[a])*(f-a);
            return rig.shift[50]+(pos-rig.shift[50])*Smooth(t*9)*Smooth((1-t)*9);
        }
        void ChaosRig(){
            var rig=chaosRig??(chaosRig=new JointRig("Prints/black-chaos",7438,14988,76,48,new[]{65,513,61,96,21},true));
            WeightedFigure(rig,false);
        }
        void SilverFang(){
            var rig=fangRig??(fangRig=new JointRig(fangPath,5216,11070,48,32,new[]{81,191,72,106,21},true));
            WeightedFigure(rig,true);
        }
        void WeightedFigure(JointRig rig,bool wolf){
            skyImported=true;
            var src=(MeshGeometry3D)rig.model.Geometry;
            var mesh=new MeshGeometry3D{TriangleIndices=src.TriangleIndices,TextureCoordinates=src.TextureCoordinates,Normals=src.Normals,Positions=src.Positions};
            root.Children.Add(new GeometryModel3D(mesh,rig.model.Material){BackMaterial=rig.model.BackMaterial});
            var rest=new Point3D[src.Positions.Count];src.Positions.CopyTo(rest,0);
            var positions=new Point3D[rest.Length];
            var world=new Matrix3D[rig.parent.Length];var skin=new Matrix3D[rig.bind.Length];
            if(wolf){snout=0;jawCount++;}
            joints.Add(q=>{
                double idle=(q.clock*30)%(wolf?80:64),wind=Sat(q.wind),strike=Sat(q.strike);
                // The authored Attack is a raised-head howl. Long Action
                // supplies the crouch and snap for the game's moving pounce.
                for(int i=0;i<world.Length;i++){
                    var rot=rig.Sample(0,i,idle);
                    if(!wolf){
                        if(q.ritual>0)rot=Quaternion.Slerp(rot,rig.Sample(1,i,512*q.ritual),Smooth(q.ritual*9)*Smooth((1-q.ritual)*9));
                        else{
                            if(wind>0)rot=Quaternion.Slerp(rot,rig.Sample(3,i,27),wind);
                            if(strike>0)rot=Quaternion.Slerp(rot,rig.Sample(3,i,40+34*Sat(q.act)),strike);
                        }
                    }else if(q.howl>0){
                        double t=Sat(q.howl);
                        rot=Quaternion.Slerp(rot,rig.Sample(3,i,105*t),Smooth(t*9)*Smooth((1-t)*9));
                    }else{
                        if(wind>0)rot=Quaternion.Slerp(rot,rig.Sample(1,i,32),wind);
                        if(strike>0)rot=Quaternion.Slerp(rot,rig.Sample(1,i,80+42*Sat(q.act)),strike);
                    }
                    if(q.hit>0)rot=Quaternion.Slerp(rot,rig.Sample(4,i,10),Sat(q.hit));
                    if(q.fall>0)rot=Quaternion.Slerp(rot,rig.Sample(2,i,(wolf?71:60)*Sat(q.fall)),Smooth(q.fall*6));
                    if(!wolf&&i==50&&q.ritual>0)rig.Apply(world,i,rot,StaffShift(rig,q.ritual));
                    else rig.Apply(world,i,rot);
                }
                // Root travel is controlled by the board and cinematic director.
                // Recenter each rig around its authored root offset.
                for(int j=0;j<skin.Length;j++){
                    var m=rig.bind[j]*world[rig.joint[j]];
                    m.Translate(new Vector3D(0,0,wolf?5.75:2.8));
                    m.Scale(new Vector3D(.09,.09,.09));skin[j]=m;
                }
                double floor=double.PositiveInfinity;
                for(int i=0;i<rest.Length;i++){
                    var a=new Point3D();
                    for(int j=4*i;j<4*i+4;j++){
                        double w=rig.weight[j];if(w==0)continue;
                        var p=skin[rig.bone[j]].Transform(rest[i]);
                        a.X+=w*p.X;a.Y+=w*p.Y;a.Z+=w*p.Z;
                    }
                    positions[i]=a;floor=Math.Min(floor,a.Y);
                }
                for(int i=0;i<positions.Length;i++)positions[i].Y-=floor;
                if(wolf){headAt=skin[15].Transform(P(0,2.77,.67));headAt.Y-=floor;}
                var live=new Point3DCollection(positions);live.Freeze();mesh.Positions=live;
            });
            Pose(new Beat());
        }
    }
}
