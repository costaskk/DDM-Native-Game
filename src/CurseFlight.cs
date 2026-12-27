using System;
using System.IO;
using System.Windows.Media.Media3D;

partial class Studio {
    sealed partial class Carving {
        const string cursePath="Prints/curse";
        public static bool ImportedCurse(int id){
            return (id==34||id==36)&&File.Exists(cursePath+".mesh")&&File.Exists(cursePath+".skin.png");
        }
        static GeometryModel3D curseSource;
        // Weights in the supplied ZBrush coordinate system, before the tail uncurls.
        struct CursePoint {
            public Point3D p;
            public double wing,tail,neck,jaw;
            public CursePoint(Point3D point){
                p=point;
                wing=Smooth((Math.Abs(p.X)-.058)/.103)*Smooth((p.Z-.181)/.06);
                tail=Smooth((.17-p.Z)/.19);
                neck=Smooth((p.Z-.45)/.15);
                jaw=Smooth((p.Z-.615)/.054)*Smooth((-.058-p.Y)/.047);
            }
            public Point3D Fly(double flap,double sweep,double curl,double lift,double bite){
                double x=p.X,y=p.Y,z=p.Z;
                if(wing>0){
                    double s=Math.Sign(x);
                    TurnJoint(ref x,ref y,.08*s,.01,s*flap,wing);
                }
                if(tail>0){
                    TurnJoint(ref z,ref y,.165,.06,curl,tail);
                    TurnJoint(ref z,ref x,.165,0,sweep,tail);
                }
                if(jaw>0)TurnJoint(ref z,ref y,.674,-.059,bite,jaw);
                if(neck>0)TurnJoint(ref z,ref y,.48,-.035,lift,neck);
                return new Point3D(x,y,z-.30);
            }
        }
        void CurseFlight(bool mounted){
            skyImported=true;
            if(curseSource==null)curseSource=(GeometryModel3D)FigureArt(cursePath).Children[0];
            var src=(MeshGeometry3D)curseSource.Geometry;
            var mesh=new MeshGeometry3D{TriangleIndices=src.TriangleIndices,TextureCoordinates=src.TextureCoordinates,Positions=src.Positions};
            Bone(root,P(0,0,0),X1,2,-7,8,-9,34);
            var torso=Here();trunkSeat=headSeat=torso;
            part.Children.Add(new GeometryModel3D(mesh,curseSource.Material){BackMaterial=curseSource.BackMaterial});
            var rest=new CursePoint[src.Positions.Count];
            for(int i=0;i<rest.Length;i++)rest[i]=new CursePoint(src.Positions[i]);
            var posed=new Point3D[rest.Length];
            var tip=new CursePoint(P(0,-.116,.855));
            snout=0;jawCount++;
            joints.Add(q=>{
                double t=q.clock,flap=.14+.36*Math.Sin(3.2*t)+.56*q.wind-.6*q.strike-.9*q.fall;
                double sweep=.32*Math.Sin(2*t-.7)+.4*q.hit,curl=.94+.09*Math.Sin(3.2*t-1)+.21*q.wind-.24*q.strike;
                double lift=.27+.06*Math.Sin(3.2*t+.45)+.20*q.wind-.23*q.strike-.4*q.fall,bite=.38-.53*JawOpen(q);
                for(int i=0;i<posed.Length;i++)posed[i]=rest[i].Fly(flap,sweep,curl,lift,bite);
                mesh.Positions=new Point3DCollection(posed);
                headAt=tip.Fly(0,0,0,lift,0);
            });
            if(mounted){
                Egg("#673628",0,.055,.01,.078,.04,.108);
                var seat=Group();torso.g.Children.Add(seat);
                seat.Transform=new Transform3DGroup{Children={new ScaleTransform3D(.9,.9,.9),new TranslateTransform3D(0,-.44,.07)}};
                MountGaia(seat);
            }
            Body();Pose(new Beat());
        }
    }
}
