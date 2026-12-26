using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

// Batching, shadows, movement and readouts for the dungeon table.
partial class Studio {
    sealed class Pile {
        public readonly List<Point3D> p=new List<Point3D>();public readonly List<Vector3D> n=new List<Vector3D>();
        public readonly List<Point> uv=new List<Point>();public readonly List<int> ids=new List<int>();public Material back;public bool hollow;
        public MeshGeometry3D Bake(){
            var m=new MeshGeometry3D{Positions=new Point3DCollection(p),Normals=new Vector3DCollection(n),TextureCoordinates=new PointCollection(uv),TriangleIndices=new Int32Collection(ids)};
            m.Freeze();return m;
        }
    }
    static void Gather(Model3D node,Matrix3D matrix,Dictionary<Material,Pile> piles,Material only=null){
        if(node.Transform!=null)matrix.Prepend(node.Transform.Value);
        var group=node as Model3DGroup;
        if(group!=null){foreach(var child in group.Children)Gather(child,matrix,piles,only);return;}
        var body=node as GeometryModel3D;if(body==null||body.Geometry==null||Math.Abs(matrix.Determinant)<1e-12)return;
        if(only!=null&&(body.Material==null||body.Material is EmissiveMaterial||veils.Contains(body.Material)))return;
        Pile pile;var key=only??body.Material??body.BackMaterial;if(!piles.TryGetValue(key,out pile))piles[key]=pile=new Pile{back=body.BackMaterial,hollow=only==null&&body.Material==null};
        var geo=(MeshGeometry3D)body.Geometry;int start=pile.p.Count;var pts=geo.Positions.ToArray();var ids=geo.TriangleIndices.ToArray();
        Vector3D[] normals=geo.Normals.ToArray();
        if(normals.Length!=pts.Length){
            normals=new Vector3D[pts.Length];
            for(int i=0;i+2<ids.Length;i+=3){var q=Vector3D.CrossProduct(pts[ids[i+1]]-pts[ids[i]],pts[ids[i+2]]-pts[ids[i]]);for(int j=0;j<3;j++)normals[ids[i+j]]+=q;}
        }
        var uv=geo.TextureCoordinates.ToArray();
        for(int i=0;i<pts.Length;i++){
            pile.p.Add(matrix.Transform(pts[i]));var q=matrix.Transform(normals[i]);if(q.Length>1e-12)q.Normalize();else q=YAxis;pile.n.Add(q);
            pile.uv.Add(i<uv.Length?uv[i]:new Point());
        }
        foreach(int i in ids)pile.ids.Add(start+i);
    }
    // Collapse a posed figure to one mesh per material for the table.
    static Model3DGroup Flatten(Model3D source){
        var piles=new Dictionary<Material,Pile>();Gather(source,Matrix3D.Identity,piles);var g=new Model3DGroup();
        foreach(var q in piles)g.Children.Add(new GeometryModel3D(q.Value.Bake(),q.Value.hollow?null:q.Key){BackMaterial=q.Value.back});
        return g;
    }
    readonly Dictionary<string,Model3DGroup> cutouts=new Dictionary<string,Model3DGroup>();
    // Shadow of a standing figure, laid flat on its tile. Yaw is baked in so
    // every shadow falls away from the same key light.
    Model3DGroup Cutout(int id,double yaw){
        string key=(id<=0?"L"+LordOf(-id)+"/"+id:id.ToString())+":"+yaw;Model3DGroup g;if(cutouts.TryGetValue(key,out g))return g;
        Shade(new GeometryModel3D(new MeshGeometry3D(),Mute));
        var m=Yaw(yaw).Value;m.Append(new Matrix3D(1,0,0,0,.27,.0006,-.32,0,0,0,1,0,0,0,0,1));
        var piles=new Dictionary<Material,Pile>();Gather(Sculpture(id),m,piles,gloom);g=new Model3DGroup();
        foreach(var q in piles)g.Children.Add(new GeometryModel3D(q.Value.Bake(),gloom){BackMaterial=gloom});
        g.Freeze();cutouts[key]=g;return g;
    }
    static readonly Material Mute=new DiffuseMaterial(Brushes.Black);
    string floorKey;Model3DGroup floorMesh;
    // The 247 tiles become one mesh per enamel and are rebuilt only when the path changes.
    Model3DGroup DungeonFloor(int[] index){
        string key=string.Join("",index);if(key==floorKey)return floorMesh;
        var piles=new Dictionary<Material,Pile>();var paint=new Dictionary<string,Material>();var holder=new Model3DGroup();
        for(int s=0;s<6;s++){
            if(!index.Contains(s))continue;
            piles.Clear();
            for(int p=0;p<247;p++)if(index[p]==s){var m=Matrix3D.Identity;m.Translate(new Vector3D(p%19-9,0,p/19-6));Gather(TileMesh(s),m,piles);}
            foreach(var q in piles)holder.Children.Add(new GeometryModel3D(q.Value.Bake(),q.Value.hollow?null:q.Key){BackMaterial=q.Value.back});
        }
        holder.Freeze();floorKey=key;floorMesh=holder;return holder;
    }
    // Movement glides along the walked path. The rules have already committed it.
    int gliding=-1;List<int> glidePath;
    void PlanGlide(int[] old,int unit){
        gliding=-1;if(unit<0||testing||flatBoard||filmSpeed==3||Unit(unit,0)==0||old[320+unit*13]!=Unit(unit,0))return;
        int a=old[322+unit*13],b=Unit(unit,2);if(a==b||a<0||b<0)return;
        var from=new Dictionary<int,int>();var queue=new Queue<int>();queue.Enqueue(a);from[a]=-1;
        while(queue.Count>0&&!from.ContainsKey(b)){
            int p=queue.Dequeue(),x=p%19,y=p/19;
            foreach(int q in new[]{x>0?p-1:-1,x<18?p+1:-1,y>0?p-19:-1,y<12?p+19:-1})if(q>=0&&!from.ContainsKey(q)&&state[64+q]>0){from[q]=p;queue.Enqueue(q);}
        }
        var path=new List<int>{b};
        if(from.ContainsKey(b)){for(int p=b;p!=a;){p=from[p];path.Add(p);}path.Reverse();}else path.Insert(0,a);
        gliding=unit;glidePath=path;
    }
    Transform3D Glide(){
        // Offsets are relative to the destination square.
        int end=glidePath[glidePath.Count-1];double seconds=Math.Min(.95,.20+.13*(glidePath.Count-1))/filmRates[filmSpeed];
        var move=new TranslateTransform3D();var span=TimeSpan.FromSeconds(seconds);
        var x=new DoubleAnimationUsingKeyFrames{Duration=span};var z=new DoubleAnimationUsingKeyFrames{Duration=span};var y=new DoubleAnimationUsingKeyFrames{Duration=span};
        for(int i=0;i<glidePath.Count;i++){
            var at=KeyTime.FromTimeSpan(TimeSpan.FromSeconds(seconds*i/(glidePath.Count-1)));int p=glidePath[i];
            x.KeyFrames.Add(new LinearDoubleKeyFrame(p%19-end%19,at));z.KeyFrames.Add(new LinearDoubleKeyFrame(p/19-end/19,at));
            if(i>0)y.KeyFrames.Add(new LinearDoubleKeyFrame(.17,KeyTime.FromTimeSpan(TimeSpan.FromSeconds(seconds*(i-.5)/(glidePath.Count-1)))));
            y.KeyFrames.Add(new LinearDoubleKeyFrame(0,at));
        }
        move.BeginAnimation(TranslateTransform3D.OffsetXProperty,x);move.BeginAnimation(TranslateTransform3D.OffsetYProperty,y);move.BeginAnimation(TranslateTransform3D.OffsetZProperty,z);
        clockAI=-(int)(seconds*1000/28);return move;
    }
    // Health tag under a figure: a bar, the number and markers for flight and tunnelling.
    void HealthTag(int k,int px,int py){
        string ink=SideColors[Unit(k,1)];int hp=Unit(k,3),max=Math.Max(hp,Math.Max(1,Unit(k,12)));
        Box(stage,px-17,py,34,17,"#F0061122",ink,4).IsHitTestVisible=false;
        Center(hp.ToString(),px-17,py-1,34,11,White);
        Box(stage,px-14,py+12,28,3,"#33445C",null,1).IsHitTestVisible=false;
        Box(stage,px-14,py+12,Math.Max(1,28*hp/max),3,hp*3<=max?"#FF7A70":hp*3<=2*max?"#FFD070":"#79E3A1",null,1).IsHitTestVisible=false;
        if(Unit(k,8)==1||Unit(k,9)==1){Box(stage,px+13,py-7,13,13,Dark,ink,3).IsHitTestVisible=false;Center(Unit(k,8)==1?"↑":"↓",px+13,py-8,13,10,White);}
    }
    // Build the shared film set while the board is idle so the first scene opens without a hitch.
    static bool warmed;
    void Warm(){
        if(warmed||testing)return;warmed=true;
        Dispatcher.BeginInvoke(new Action(()=>{if(!InShot){var f=new Film{a=14,title=""};SummonShot(f);CompositionTarget.Rendering-=PlayShot;if(overlay!=null)stage.Children.Remove(overlay);overlay=null;pose=null;}}),System.Windows.Threading.DispatcherPriority.ApplicationIdle);
    }
    int bannerTurn=-1,bannerSide=-1;
    void TurnBanner(){
        if(testing||setup||paused||Phase==6||Hall||state[0]==bannerTurn&&state[2]==bannerSide)return;
        Warm();bannerTurn=state[0];bannerSide=state[2];string ink=SideColors[state[2]];
        var strip=Put(stage,new Canvas{Width=882,Height=74,IsHitTestVisible=false},(VW-880)/2,318);
        strip.Background=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Col("#00061122"),0),new GradientStop(Col("#EE061122"),.28),new GradientStop(Col("#EE061122"),.72),new GradientStop(Col("#00061122"),1)},0);
        Line(strip,130,1,752,1,ink,2);Line(strip,130,73,752,73,ink,2);
        Text(strip,"T U R N    "+state[0],0,11,13,Gold,882,true).TextAlignment=TextAlignment.Center;
        Text(strip,Player(state[2]),0,28,28,ink,882,true,"Georgia").TextAlignment=TextAlignment.Center;
        strip.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimationUsingKeyFrames{KeyFrames={new LinearDoubleKeyFrame(0,TimeSpan.Zero),new LinearDoubleKeyFrame(1,TimeSpan.FromSeconds(.16)),new LinearDoubleKeyFrame(1,TimeSpan.FromSeconds(.85)),new LinearDoubleKeyFrame(0,TimeSpan.FromSeconds(1.15))}});
    }
    [DllImport(Engine)] static extern int arena_forecast(int command,int guard,out int result);
    // Suspended duels on older rules keep their own arithmetic, so no estimate is offered there.
    string Forecast(int command){
        int open,guarded;
        if(rulesAge!=0||command<0||arena_forecast(command,0,out open)==0||arena_forecast(command,1,out guarded)==0)return "";
        if(Cmd(command,0)==5&&Cmd(command,6)==5)return "Estimate   "+open+" damage   •   cannot be guarded";
        return "Estimate   "+open+" damage   •   guarded "+(guarded<0?"counter "+-guarded:guarded.ToString());
    }
    // Lab proof of a busy table, the orders panel, both views and the pause menu, with redraw cost.
    void BoardProof(){
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();arena_start(seed,deck,30);setup=false;ReadArena();
        for(int t=0;t<160&&Phase!=6;t++){if(state[0]>=9&&Phase==3)break;arena_step(state[6]);ReadArena();}
        ArenaDraw();var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<10;i++)ArenaDraw();double cost=clock.ElapsedMilliseconds/10.0;Snapshot("proof-board");
        for(int g=0;g<groups.Count;g++)if(Cmd(groups[g][0],0)==5){sel=g;choice=0;ArenaDraw();Snapshot("proof-strike");break;}
        for(int t=0;t<300&&Phase!=6&&Phase!=4;t++){arena_step(state[6]);ReadArena();}
        ArenaDraw();Snapshot("proof-defend");flatBoard=true;ArenaDraw();Snapshot("proof-flat");flatBoard=false;paused=true;ArenaDraw();Snapshot("proof-pause");
        System.IO.File.WriteAllText("../lab/proof-board.txt","redraw "+cost+" ms");
    }
}
