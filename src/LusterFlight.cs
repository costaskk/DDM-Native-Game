using System;
using System.IO;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        public static bool ImportedKnight(int id){
            if(id!=118&&id!=171)return false;
            string path=id==118?"Prints/soldier":"Prints/black-chaos";
            return File.Exists(path+".mesh")&&File.Exists(path+".skin.png");
        }
        static GeometryModel3D soldierSource;
        void LusterFlight(){
            skyImported=true;
            if(soldierSource==null)soldierSource=(GeometryModel3D)FigureArt("Prints/soldier").Children[0];
            var src=(MeshGeometry3D)soldierSource.Geometry;
            var mesh=new MeshGeometry3D{TriangleIndices=src.TriangleIndices,TextureCoordinates=src.TextureCoordinates,Positions=src.Positions};
            root.Children.Add(new GeometryModel3D(mesh,soldierSource.Material){BackMaterial=soldierSource.BackMaterial});
            var rest=new Point3D[src.Positions.Count];src.Positions.CopyTo(rest,0);
            var posed=new Point3D[rest.Length];
            // The archive captures the soldier mid-leap with the sword on his right.
            joints.Add(q=>{
                double swing=.49+.07*Math.Sin(q.clock*2.7)+1.55*q.wind-.41*q.strike-.46*q.fall;
                double guard=.24+.05*Math.Sin(q.clock*2.7+.6)+.52*q.hit-.38*q.strike;
                double twist=.08*Math.Sin(q.clock*1.9)-.65*q.wind+.67*q.strike;
                for(int i=0;i<posed.Length;i++){
                    var p=rest[i];double x=p.X,y=p.Y,z=p.Z;
                    double arm=Smooth((-x-.066)/.065)*Smooth((.706-y)/.085);
                    double shield=Smooth((x-.063)/.048)*Smooth((.68-y)/.105)*Smooth((y-.18)/.095);
                    if(z>.11&&x<-.13)arm=1;
                    TurnJoint(ref z,ref y,-.056,.626,swing,arm);
                    TurnJoint(ref z,ref y,-.05,.628,guard,shield);
                    TurnJoint(ref x,ref z,0,0,twist,Smooth((p.Y-.25)/.29+arm+shield));
                    TurnJoint(ref z,ref y,0,.47,.11*q.wind-.24*q.strike+.22*q.hit-1.18*q.fall,1);
                    posed[i]=P(x,y,z);
                }
                var live=new Point3DCollection(posed);live.Freeze();mesh.Positions=live;
            });
            Pose(new Beat());
        }
    }
}
