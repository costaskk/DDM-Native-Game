using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

partial class Studio {
    // These are Figurine_Custom assets in the saves, with artwork on both sides.
    static readonly int[] standIds={36,124,125,126,127,171,243,244,245};
    readonly HashSet<int> standPrefs=new HashSet<int>();
    static readonly Dictionary<int,Model3DGroup> stands=new Dictionary<int,Model3DGroup>();
    static string StandPath(int id){
        return "Prints/stand-"+id+(id==36||id==124||id==171?".jpg":".png");
    }
    static bool HasStand(int id){return Array.IndexOf(standIds,id)>=0&&File.Exists(StandPath(id));}
    bool ShowStand(int id){return standPrefs.Contains(id)&&HasStand(id);}
    static Model3DGroup Stand(int id){
        Model3DGroup result;
        if(stands.TryGetValue(id,out result))return result;
        BitmapSource pic=Load(StandPath(id));
        // Keep the original file intact. The game already displays the stat strip separately.
        if(id>=125&&id<=127)pic=new CroppedBitmap(pic,new Int32Rect(0,0,pic.PixelWidth,270));
        var print=new ImageBrush(pic){Stretch=Stretch.Fill};print.Freeze();
        double ratio=(double)pic.PixelWidth/pic.PixelHeight;
        double w=Math.Min(1.19,ratio*1.04),h=w/ratio,top=.105+h;
        var body=new Model3DGroup();
        Action<Point3D,Point3D,Point3D,Point3D,Brush> panel=(a,b,c,d,brush)=>{
            var mesh=new MeshGeometry3D{
                Positions=new Point3DCollection{a,b,c,d},
                TextureCoordinates=new PointCollection{new Point(0,1),new Point(1,1),new Point(1,0),new Point(0,0)},
                TriangleIndices=new Int32Collection{0,1,2,0,2,3}};
            body.Children.Add(Solid(mesh,brush));
        };
        double r=w/2,l=-r;
        var brass=B("#EAC279");
        foreach(int s in new[]{1,-1}){
            double z=s*.027;
            panel(new Point3D(s*l,.105,z),new Point3D(s*r,.105,z),new Point3D(s*r,top,z),new Point3D(s*l,top,z),print);
            double x=s*r;
            panel(new Point3D(x,.105,-.027),new Point3D(x,.105,.027),new Point3D(x,top,.027),new Point3D(x,top,-.027),brass);
            body.Children.Add(Node(Metal(.09,top+.012,.012,.012,"#D6A75F",8),x,0,0));
        }
        panel(new Point3D(l,top,-.027),new Point3D(r,top,-.027),new Point3D(r,top,.027),new Point3D(l,top,.027),brass);
        body.Children.Add(Metal(0,.068,.34,.31,"#16263D",24));
        body.Children.Add(Metal(.068,.112,.31,.26,"#D6A75F",24));
        body.Freeze();stands[id]=body;return body;
    }
    void FlowProof(){
        testing=true;setup=true;home=false;
        foreach(int id in standIds){
            if(!HasStand(id)||Stand(id).Bounds.IsEmpty)throw new Exception("Missing standee "+id);
        }
        if(!Carving.HasSkyMesh())throw new Exception("Missing Slifer model");
          var sky=new Carving(243);
          var dragon=(MeshGeometry3D)((GeometryModel3D)sky.root.Children[0]).Geometry;
          if(dragon.Positions.Count!=10329||dragon.TriangleIndices.Count!=29982)throw new Exception("Unexpected Slifer geometry");
          sky.Move(.3,0,0);var rest=sky.CurrentMuzzle();var pose=dragon.Positions;
          sky.Move(.3,1,0);
          if((rest-sky.CurrentMuzzle()).Length<.02||pose==dragon.Positions)throw new Exception("Stationary Slifer");
          foreach(int dragonID in new[]{34,36,118,171}){
              if(!Carving.ImportedCurse(dragonID)&&!Carving.ImportedKnight(dragonID))throw new Exception("Missing imported figure "+dragonID);
              var mount=new Carving(dragonID);
              var restTip=mount.CurrentMuzzle();
              if(dragonID>=100){
                  var geom=(MeshGeometry3D)((GeometryModel3D)mount.root.Children[0]).Geometry;
                  var restPoints=geom.Positions;
                  if(!Original(dragonID)||geom.TriangleIndices.Count!=(dragonID==118?3594:14988))throw new Exception("Imported knight geometry");
                  foreach(var motion in new[]{new Beat{wind=1},new Beat{strike=1},new Beat{fall=1},new Beat{ritual=.4,clock=.3}}){
                      mount.Pose(motion);
                      if(geom.Positions.Any(v=>double.IsNaN(v.Y))||geom.Positions.SequenceEqual(restPoints))throw new Exception("Imported knight pose");
                  }
              }
              mount.Pose(new Beat{wind=1});
              if(dragonID<100&&(mount.CurrentMuzzle()-restTip).Length<.02)throw new Exception("Dragon socket "+dragonID);
              OpenViewer(dragonID);Snapshot("import-"+dragonID);ViewKeys(2);
          }
          if(!Carving.ImportedFang(57)||!Original(57))throw new Exception("Missing Silver Fang");
          var wolf=new Carving(57);
          var fur=(MeshGeometry3D)((GeometryModel3D)wolf.root.Children[0]).Geometry;
          if(fur.Positions.Count!=5216||fur.TriangleIndices.Count!=11070)throw new Exception("Silver Fang geometry");
          var nose=wolf.CurrentMuzzle();
          foreach(var action in new[]{new Beat{howl=.5},new Beat{wind=1},new Beat{strike=1},new Beat{hit=1},new Beat{fall=1}}){
              wolf.Pose(action);
              if((wolf.CurrentMuzzle()-nose).Length<.015||fur.Positions.Any(v=>double.IsNaN(v.Y)||v.Y<-.001))throw new Exception("Silver Fang pose");
          }
          OpenViewer(57);Snapshot("import-57");ViewKeys(2);
          foreach(int piece in new[]{124,125,126,127}){
              var guardian=new Carving(piece);
              var panel=(MeshGeometry3D)((GeometryModel3D)guardian.root.Children[0]).Geometry;
              if(!Carving.ImportedGate(piece)||panel.TriangleIndices.Count!=3*new[]{2680,342,1976,4998}[piece-124])throw new Exception("Guardian geometry "+piece);
              var still=panel.Positions;
              guardian.Pose(new Beat{clock=.4,gateRise=.4});
              if(still==panel.Positions||guardian.root.Bounds.IsEmpty)throw new Exception("Guardian motion "+piece);
              var before=panel.Positions;
              guardian.Pose(new Beat{clock=1.3,wind=1});
              var moving=panel.Positions;
              if(!Enumerable.Range(0,moving.Count).Any(j=>(moving[j]-before[j]).Length>.002))throw new Exception("Static section "+piece);
              guardian.Pose(new Beat{clock=1.6,strike=1});
              guardian.Pose(new Beat{clock=2,fall=1});
              if(guardian.root.Bounds.IsEmpty||double.IsNaN(guardian.root.Bounds.SizeY))throw new Exception("Invalid defeat pose "+piece);
              OpenViewer(piece);Snapshot("import-"+piece);ViewKeys(2);
          }
          foreach(int god in new[]{244,245}){
              var creature=new Carving(god);
              var mesh=(MeshGeometry3D)((GeometryModel3D)creature.root.Children[0]).Geometry;
              if(!Carving.ImportedGod(god)||mesh.TriangleIndices.Count!=(god==244?42282:29997))throw new Exception("Missing divine geometry "+god);
              var idle=mesh.Positions;var start=creature.CurrentMuzzle();
              creature.Pose(new Beat{clock=.6,wind=1,fold=1});
              var folded=mesh.Positions;
              creature.Pose(new Beat{clock=1.2,strike=1,impact=1,gape=1});
              if((start-creature.CurrentMuzzle()).Length<.02||folded==idle||folded==mesh.Positions)throw new Exception("Static divine model "+god);
              OpenViewer(god);Snapshot("import-"+god);ViewKeys(2);
          }
          OpenViewer(243);Snapshot("slifer-import");ViewKeys(2);
          OpenViewer(171);Snapshot("chaos-3d");ViewKeys(16);Snapshot("chaos-print");
        if(!ShowStand(171)||ShowStand(36))throw new Exception("Independent model selector");
        ViewKeys(16);ViewKeys(2);
        foreach(int yaw in new[]{0,55,155,-35}){
            stage.Children.Clear();Backdrop(stage,600,300);
            int i=0;
            foreach(int id in standIds){
                int x=i%3*424,y=i/3*251;
                var view=Put(stage,new Scene{Width=420,Height=222},x,y);
                var scene=Lit();var live=new Carving(id);
                live.Move(.3,yaw==-35?1:0,0);
                scene.Children.Add(Node(live.root,0,0,0,1,yaw));
                scene.Children.Add(Node(Plinth(0),0,-.17,0,.92));
                view.Camera=new OrthographicCamera(new Point3D(0,1.3,5),new Vector3D(0,-.88,-5),YAxis,2.38);
                view.Set(scene);
                Center(FigureName(id),x,y+222,420,15,Teal);i++;
            }
            Snapshot("workshop-angles"+yaw);
        }
        stage.Children.Clear();Backdrop(stage,600,300);
        for(int i=0;i<3;i++){
            var view=Put(stage,new Scene{Width=420,Height=622},i*424,62);
            var scene=Lit();var live=new Carving(171);live.Move(0,0,0);
            scene.Children.Add(Node(live.root,0,0,0,1,(i-1)*49));
            double top=live.root.Bounds.SizeY*.785;
            view.Camera=new OrthographicCamera(new Point3D(0,top,5),new Vector3D(0,0,-5),YAxis,.405);
            view.Set(scene);
        }
        Snapshot("chaos-study");
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();
        setup=false;fullView=true;localTwo=true;history.Clear();
        if(arena_start(seed,deck,30)==0)throw new Exception("Quick controls start");
        ReadArena();
        for(int c=0;c<6;c++){
            ArenaKeys(1024);
            int index=Array.FindIndex(Enumerable.Range(0,state[5]).ToArray(),i=>Cmd(i,6)==mask);
            if(Priority!=c+1||index<0||rollScores[6*index+c]!=Enumerable.Range(0,state[5]).Max(i=>rollScores[i*6+c]))
                throw new Exception("Incorrect roll focus "+c);
            if(c==1){
                Snapshot("quick-roll");fullView=false;ArenaDraw();Snapshot("quick-panel");
                fullView=true;ArenaDraw();
            }
        }
        int first=pickedOrder[0];ToggleDie(Enumerable.Range(0,15).First(i=>(mask&(1<<i))==0));
        if((mask&(1<<first))!=0||pickedOrder.Count!=3||history.Count!=0)throw new Exception("Manual swap");
        ChooseFocus(0);ArenaKeys(4);Snapshot("quick-pick");ArenaKeys(1);ArenaKeys(1);
        if(Phase!=3)throw new Exception("Manual roll and legal summon");
        QuickEnd();if(Phase!=0||Priority!=0)throw new Exception("Quick end");
        bool moved=false,attacked=false;
        for(int step=0;step<200&&Phase!=6;step++){
            if(Phase==3){
                int i=Enumerable.Range(0,state[5]).FirstOrDefault(j=>Cmd(j,0)==5);
                if(Cmd(i,0)!=5)i=Enumerable.Range(0,state[5]).FirstOrDefault(j=>Cmd(j,0)==4);
                int verb=Cmd(i,0);
                if(verb==4||verb==5){
                    int actor=Cmd(i,1);FocusUnit(actor);int previous=history.Count;
                    if(!moved&&verb==4){
                        ArenaKeys(128);
                        if(!walkAim||Cmd(Current,0)!=4)throw new Exception("Movement mode");
                        ArenaKeys(16384);ArenaKeys(2048);ArenaKeys(2);
                        if(walkAim||paused||history.Count!=previous)throw new Exception("Movement cancel");
                    }
                    if(!moved||verb==5&&!attacked){ArenaDraw();Snapshot(verb==4?"quick-move":"quick-strike");}
                    BoardClick(Cmd(i,3));
                    if(history.Count!=previous+1)throw new Exception("Direct board order");
                    moved|=verb==4;attacked|=verb==5;
                    if(moved&&attacked)break;
                    continue;
                }
            }
            int next=state[6];
            if(arena_step(next)==0)throw new Exception("Invalid command");
            history.Add(next);ReadArena();
        }
        if(!moved||!attacked)throw new Exception("Missing direct actions");
        File.WriteAllText("../lab/flow-ok.txt","9 models, 4 views, 6 priorities, manual replacement, legal summon, end turn, move and strike passed.");
    }
    // Each seat keeps its preference between rolls. The menu index comes from
    // the engine so duplicate dice, spent dice and banished dice stay distinct.
    readonly int[] rollFocus={0,0};
    readonly int[] recommended=new int[7];
    readonly string[] focusNames={"Auto","Move","Attack","Defense","Magic","Trap","Summon"};
    int[] rollScores;
    int Priority{get{return rollFocus[state[1]];}}
    bool customRoll;
    readonly List<int> pickedOrder=new List<int>();
    void RememberPicks(){
        pickedOrder.Clear();
        for(int i=0;i<15;i++)if((mask&(1<<i))!=0)pickedOrder.Add(i);
    }
    void PrepareRoll(){
        rollScores=null;customRoll=false;
        recommended[0]=state[6];
        if(!priorRules&&!CPU){
            var scores=new int[6*state[5]];
            if(CurrentRules.arena_roll_odds(scores,scores.Length)!=0){
                rollScores=scores;
                for(int c=0;c<6;c++){
                    int best=state[6],rank=-1;
                    for(int i=0;i<state[5];i++){
                        int value=scores[6*i+c]*100000;
                        if(c!=5)value+=scores[6*i+5]*100;
                        for(int k=0;k<5;k++)value+=scores[6*i+k];
                        if(value>rank){rank=value;best=i;}
                    }
                    recommended[c+1]=best;
                }
            }
        }
        mask=Cmd(recommended[rollScores==null?0:Priority],6);
        RememberPicks();rollCursor=15;
    }
    void ChooseFocus(int which){
        if(Phase!=0||CPU||paused||InShot||rollScores==null)return;
        rollFocus[state[1]]=Wrap(which,7);customRoll=false;
        mask=Cmd(recommended[Priority],6);RememberPicks();rollCursor=15;
        peek=false;Cue(1);ArenaDraw();
    }
    string RollEstimate(){
        if(rollScores==null)return "";
        int j=0;while(j<state[5]&&Cmd(j,6)!=mask)j++;
        if(j==state[5])return "Select three dice";
        int c=Priority-1;
        string chance=(rollScores[j*6+5]/216.0).ToString("0.#%")+" summon";
        string crest=c<0||c==5?"":(rollScores[j*6+c]/6.0).ToString("0.##")+" "+NativeCrests[c]+" avg   ·   ";
        return (customRoll?"Manual   ·   ":"")+crest+chance;
    }
    void FocusBar(){
        if(rollScores==null)return;
        for(int i=0;i<7;i++){
            int p=i;
            var button=Button(stage,focusNames[i],30+114*i,681,108,33,()=>ChooseFocus(p),Priority==i&&!customRoll);
            button.ToolTip=(i+1)+"   ·   "+(i==0?"Balanced computer pick":i==6?"Best chance of a legal summon":"Highest average "+focusNames[i]+" per roll");
        }
        Fit(stage,RollEstimate(),850,686,16,Teal,404,true);
    }
    bool walkAim;
    bool StartWalk(){
        int unit=Cmd(Current,1);
        int row=groups.FindIndex(g=>Cmd(g[0],1)==unit&&Cmd(g[0],0)==4);
        if(row<0)return false;
        sel=row;choice=0;walkAim=true;
        int from=Unit(unit,2);
        int distance=100;
        for(int j=0;j<groups[row].Count;j++){
            int b=Cmd(groups[row][j],3);
            int cost=Math.Abs(b%19-from%19)+Math.Abs(b/19-from/19);
            if(cost<distance){distance=cost;choice=j;}
        }
        ArenaDraw();return true;
    }
    void AimWalk(int dx,int dy){
        int pos=Cmd(Current,3),best=9999,pick=choice;
        for(int j=0;j<groups[sel].Count;j++){
            int p=Cmd(groups[sel][j],3);
            int x=p%19-pos%19,y=p/19-pos/19;
            int forward=x*dx+y*dy,side=Math.Abs(y*dx-x*dy);
            if(forward<=0)continue;
            int rank=forward+side*4;
            if(rank<best){best=rank;pick=j;}
        }
        choice=pick;ArenaDraw();
    }
    void QuickOrders(){
        if(Phase==3){
            int unit=Cmd(Current,1);
            if(unit<0)return;
            int x=391;
            Button(stage,"‹  Unit",x,635,85,32,()=>NextUnit(-1));x+=93;
            foreach(int kind in new[]{4,5,6}){
                var rows=Enumerable.Range(0,groups.Count).Where(j=>{
                    int i=groups[j][0],v=Cmd(i,0);
                    return Cmd(i,1)==unit&&(kind==6?v==6||v==15:v==kind);
                }).ToList();
                bool chosen=rows.Contains(sel);
                string label=kind==4?(walkAim?"Moving":"Move  ·  C"):kind==5?"Attack":"Ability";
                if(rows.Count>1)label+="   "+(chosen?(rows.IndexOf(sel)+1)+"/":"")+rows.Count;
                var hit=Button(stage,label,x,635,142,32,()=>{
                    if(kind==4){if(walkAim){walkAim=false;ArenaDraw();}else StartWalk();return;}
                    walkAim=false;sel=rows[Wrap(rows.IndexOf(sel)+1,rows.Count)];choice=0;ArenaDraw();
                },chosen);
                if(rows.Count==0){hit.Opacity=.43;hit.IsHitTestVisible=false;}
                x+=150;
            }
            Button(stage,"Unit  ›",x,635,85,32,()=>NextUnit(1));
            return;
        }
        // Expose short summon / reaction menus without a second confirmation.
        if(Phase!=1&&Phase!=4&&Phase!=5)return;
        int n=Math.Min(state[5],5),start=Math.Min(Math.Max(0,Current-2),state[5]-n);
        int width=Math.Min(226,1150/n);
        for(int j=0;j<n;j++){
            int i=start+j,x=640-width*n/2+width*j;
            string label=Msg(i)+(Cmd(i,5)>0?"   ·   "+Cmd(i,5)+" "+NativeCrests[Cmd(i,4)]:"");
            var hit=Button(stage,"",x,634,width-6,34,()=>Execute(i),i==Current);
            hit.ToolTip=label;
            var text=Fit(stage,label,x+9,642,13,i==Current?Teal:White,width-24,true);
            text.TextAlignment=TextAlignment.Center;text.IsHitTestVisible=false;
        }
    }
    void QuickEnd(){
        if(CPU||paused||InShot||Phase!=3)return;
        int end=groups.FindIndex(g=>Cmd(g[0],0)==7);
        if(end>=0)Execute(groups[end][0]);
    }
    int MainOrder(int actor){
        int best=-1,rank=10;
        for(int j=0;j<groups.Count;j++){
            int i=groups[j][0];if(Cmd(i,1)!=actor)continue;
            int verb=Cmd(i,0),score=verb==5?0:verb==4?1:2;
            if(score<rank){rank=score;best=j;}
        }
        return best;
    }
    void FocusUnit(int actor){
        walkAim=false;int row=MainOrder(actor);
        if(row<0)return;
        sel=row;choice=0;
        if(groups[row].Contains(state[6]))choice=groups[row].IndexOf(state[6]);
    }
    void NextUnit(int dir){
        var units=groups.Select(g=>Cmd(g[0],1)).Where(x=>x>=0).Distinct().ToList();
        if(units.Count==0)return;
        int j=units.IndexOf(Cmd(Current,1));
        FocusUnit(units[Wrap((j<0&&dir<0?0:j)+dir,units.Count)]);
        ArenaDraw();
    }
    void DirectTargets(HashSet<int> targets){
        if(Phase!=3||CPU||Current<0)return;
        int actor=Cmd(Current,1);if(actor<0)return;
        for(int i=0;i<state[5];i++)
            if(Cmd(i,1)==actor&&(Cmd(i,0)==4||Cmd(i,0)==5)&&Cmd(i,3)>=0)targets.Add(Cmd(i,3));
    }
    bool DirectClick(int p){
        walkAim=false;int actor=Cmd(Current,1);
        // A selected special action takes precedence over a regular move.
        int rowIndex=groups[sel].FindIndex(i=>Cmd(i,3)==p);
        if(rowIndex>=0&&(Cmd(Current,0)==4||Cmd(Current,0)==5)&&
            (actor<0||Unit(actor,2)!=p)){Execute(groups[sel][rowIndex]);return true;}
        if(rowIndex>=0&&Cmd(Current,0)!=7&&Cmd(Current,3)==p&&(actor<0||Unit(actor,2)!=p)){Execute(Current);return true;}
        for(int i=0;i<22;i++)if(Unit(i,0)>0&&Unit(i,1)==state[1]&&Unit(i,2)==p&&MainOrder(i)>=0){
            if(actor==i){
                int next=sel;
                do{next=Wrap(next+1,groups.Count);}while(Cmd(groups[next][0],1)!=i);
                sel=next;choice=0;
            }else FocusUnit(i);
            ArenaDraw();return true;
        }
        if(actor<0)return false;
        int move=-1,attack=-1;
        for(int i=0;i<state[5];i++)if(Cmd(i,1)==actor&&Cmd(i,3)==p){
            if(Cmd(i,0)==4)move=i;
            if(Cmd(i,0)==5&&(attack<0||Cmd(i,5)<Cmd(attack,5)))attack=i;
        }
        if(move<0&&attack<0)return false;
        Execute(attack<0?move:attack);return true;
    }
}
