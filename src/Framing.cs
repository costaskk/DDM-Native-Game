using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Media3D;

// Camera framing from the measured outline of each figure. Presentation only.
partial class Studio {
    static readonly Vector3D[] Compass=MakeCompass();
    static Vector3D[] MakeCompass(){
        var list=new List<Vector3D>();
        for(int x=-1;x<=1;x++)for(int y=-1;y<=1;y++)for(int z=-1;z<=1;z++)if(x!=0||y!=0||z!=0)list.Add(new Vector3D(x,y,z));
        return list.ToArray();
    }
    // The outermost points of a figure across a few poses, in its own space.
    static Point3D[] Outline(Actor actor,params Beat[] poses){
        var best=new double[Compass.Length];var hull=new Point3D[Compass.Length];
        for(int i=0;i<best.Length;i++)best[i]=double.MinValue;
        foreach(var b in poses){
            actor.pose(b);var piles=new Dictionary<Material,Pile>();
            foreach(var part in actor.root.Children)Gather(part,Matrix3D.Identity,piles);
            foreach(var pile in piles.Values)foreach(var p in pile.p)for(int i=0;i<best.Length;i++){
                var c=Compass[i];double q=p.X*c.X+p.Y*c.Y+p.Z*c.Z;if(q>best[i]){best[i]=q;hull[i]=p;}
            }
        }
        actor.pose(new Beat());return hull;
    }
    static Point3D[] Placed(Point3D[] hull,Transform3D at){return hull.Select(p=>at.Transform(p)).ToArray();}
    static Rect Seen(Shot s,double[] key,Point3D[] pts){
        s.eye=new Point3D(key[1],key[2],key[3]);s.look=new Point3D(key[4],key[5],key[6])-s.eye;s.look.Normalize();s.cam.FieldOfView=key[7]*1.38;
        double x0=1e9,y0=1e9,x1=-1e9,y1=-1e9;
        foreach(var p in pts){var q=s.Project(p);x0=Math.Min(x0,q.X);x1=Math.Max(x1,q.X);y0=Math.Min(y0,q.Y);y1=Math.Max(y1,q.Y);}
        return new Rect(x0,y0,x1-x0,y1-y0);
    }
    // Pull back and re-aim one camera key until the points sit inside the safe picture area.
    static void Hold(Shot s,int key,Point3D[] pts,double left,double top,double right,double bottom){
        var k=s.track[key];
        for(int n=0;n<26;n++){
            var r=Seen(s,k,pts);
            bool fits=r.Left>=left-1&&r.Right<=right+1&&r.Top>=top-1&&r.Bottom<=bottom+1;if(fits)return;
            double over=Math.Max(r.Width/(right-left),r.Height/(bottom-top));
            var eye=new Point3D(k[1],k[2],k[3]);var aim=new Point3D(k[4],k[5],k[6]);var back=eye-aim;
            if(over>1){back*=Math.Min(1.35,1+(over-1)*.85+.01);eye=aim+back;if(eye.Y<.35)eye.Y=.35;}
            double unit=back.Length*Math.Tan(k[7]*1.38*Math.PI/360)/640;
            double dx=r.Width>right-left?(r.Left+r.Right-left-right)/2:r.Left<left?r.Left-left:r.Right>right?r.Right-right:0;
            double dy=r.Height>bottom-top?(r.Top+r.Bottom-top-bottom)/2:r.Top<top?r.Top-top:r.Bottom>bottom?r.Bottom-bottom:0;
            var look=aim-eye;look.Normalize();var side=Vector3D.CrossProduct(look,YAxis);side.Normalize();
            aim+=side*(dx*unit*.8);aim.Y-=dy*unit*.8;
            k[1]=eye.X;k[2]=eye.Y;k[3]=eye.Z;k[4]=aim.X;k[5]=aim.Y;k[6]=aim.Z;
        }
    }
    // Move in on a very small figure until it has some presence in the picture.
    static void Near(Shot s,int key,Point3D[] pts,double least){
        var k=s.track[key];
        for(int n=0;n<8;n++){
            var r=Seen(s,k,pts);if(r.Height>=least-3||r.Width>=980)return;
            var mid=new Point3D(pts.Average(p=>p.X),pts.Average(p=>p.Y),pts.Average(p=>p.Z));
            double near=Math.Max(.80,r.Height/least);var step=(mid-new Point3D(k[1],k[2],k[3]))*(1-near);
            k[1]+=step.X;k[2]+=step.Y;k[3]+=step.Z;k[4]+=(mid.X-k[4])*(1-near);k[5]+=(mid.Y-k[5])*(1-near);k[6]+=(mid.Z-k[6])*(1-near);
        }
    }
    // Lab: play every die's attack, summon and defeat, and list the ones that leave the picture.
    Shot filmed;Actor filmSelf,filmFoe;
    Rect Now(Actor actor){
        var piles=new Dictionary<Material,Pile>();Gather(actor.root,Matrix3D.Identity,piles);
        double x0=1e9,y0=1e9,x1=-1e9,y1=-1e9;
        foreach(var pile in piles.Values)foreach(var p in pile.p){var q=filmed.Project(p);x0=Math.Min(x0,q.X);x1=Math.Max(x1,q.X);y0=Math.Min(y0,q.Y);y1=Math.Max(y1,q.Y);}
        return new Rect(x0,y0,x1-x0,y1-y0);
    }
    void FramingAudit(int part,int parts){
        var rows=new List<string>();
        for(int i=part;i<libraryIDs.Length;i+=parts){
            int id=libraryIDs[i];
            foreach(int kind in new[]{0,1,2}){
                var f=new Film{a=id,b=82,side=i%2,loss=20,summon=kind==1,death=kind==2,title="x"};stage.Children.Clear();
                if(kind==1)SummonShot(f);else if(kind==2)DefeatShot(f);else StrikeShot(f);
                foreach(double t in kind==0?new[]{.10,.20,.32,.45,.52,.60}:kind==1?new[]{1.35,1.45,1.6,1.8,2.0,2.3}:new[]{.10,.25,.40}){
                    pose(t/duration);var r=Now(filmSelf);
                    rows.Add(string.Join("\t",id,FigureName(id),new[]{"attack","summon","defeat"}[kind],t,(int)r.Left,(int)r.Top,(int)r.Right,(int)r.Bottom));
                }
                EndShot(true);
            }
        }
        File.WriteAllLines("../lab/framing."+part+".tsv",rows);
    }
}
