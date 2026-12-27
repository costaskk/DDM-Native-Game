// Entry point for the game. Play.exe and NativeDuel.exe are both built from here.
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using System.Collections.Generic;

partial class Studio : Window {
    const string ExitLabel="‹   Main menu";
    readonly Canvas stage=new Canvas{Width=1280,Height=760,ClipToBounds=true};
    readonly List<Card> cards=File.ReadAllLines("Codex.tsv").Select(l=>new Card(l)).ToList();
    readonly Pad pad=new Pad();
    readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(28)};
    void QuitHome(){if(IsLoaded)Close();}
    void ExitArena(){if(IsLoaded)OpenHome();}
    Studio(){
        Title="Dungeon Dice Monsters   •   Native Duel";
        MinWidth=720;MinHeight=470;WindowStartupLocation=WindowStartupLocation.CenterScreen;Background=B(FieldBg);
        Width=Math.Min(1296,SystemParameters.WorkArea.Width*.94);Height=Math.Min(Width*.59375+40,SystemParameters.WorkArea.Height*.94);
        Content=new Viewbox{Child=stage};
        KeyDown+=(s,e)=>{
            if(WindowKeys(e)||Typing)return;
            if(!e.IsRepeat&&e.Key>=Key.D1&&e.Key<=Key.D7&&!setup&&!home&&!inspecting&&!paused&&opening==null&&!InStory&&!InShot&&Phase==0&&!CPU){
                e.Handled=true;ChooseFocus((int)e.Key-(int)Key.D1);return;
            }
            var keys=new[]{Key.Enter,Key.Escape,Key.Space,Key.D,Key.V,Key.F,Key.P,Key.C,Key.M,Key.Q,Key.E,Key.Up,Key.Down,Key.Left,Key.Right};
            int k=Array.IndexOf(keys,e.Key);
            if(k>=0){e.Handled=true;if(!e.IsRepeat||k>=11)ArenaKeys(1<<k);}
        };
        timer.Tick+=(s,e)=>{if(IsActive&&native){int keys=pad.Read();if(keys!=0)ArenaKeys(keys);CpuTick();}};
        Loaded+=(s,e)=>{timer.Start();Score(3);if(testing)SetupDraw();else OpenHome();};Closed+=(s,e)=>{leaving=true;EndShot(true);Silence();timer.Stop();pad.Stop();};Closing+=AskBeforeClosing;
        LoadLook();NativeSetup();
    }
    void FilmPace(double seconds){
        ShowActivated=false;driven=true;filmSpeed=0;var pairs=new[]{new[]{66,3},new[]{65,82},new[]{77,24},new[]{159,12},new[]{3,95}};int at=0;
        var times=new List<double>();var clock=System.Diagnostics.Stopwatch.StartNew();TimeSpan stamp=TimeSpan.Zero;double last=-1,open=0;int made=0;var busy=new System.Diagnostics.Stopwatch();
        EventHandler frame=(s,e)=>{
            var now=((System.Windows.Media.RenderingEventArgs)e).RenderingTime;if(now==stamp)return;stamp=now;double t=clock.Elapsed.TotalMilliseconds;
            if(InShot){if(last>=0)times.Add(t-last);last=t;return;}last=-1;
            if(clock.Elapsed.TotalSeconds>seconds){times.Sort();File.WriteAllText("../lab/filmpace.txt",(1000/times.Average()).ToString("0.0")+" fps average, median "+times[times.Count/2].ToString("0.0")+" ms, 95% "+times[times.Count*95/100].ToString("0.0")+" ms, scenes "+made+", opening "+(open/made).ToString("0")+" ms");Close();return;}
            var p=pairs[at++%pairs.Length];films.Enqueue(new Film{a=p[0],b=p[1],loss=20,title=FigureName(p[0])});busy.Restart();NextShot();open+=busy.Elapsed.TotalMilliseconds;made++;
        };
        Loaded+=(s,e)=>{timer.Stop();setup=true;home=false;System.Windows.Media.CompositionTarget.Rendering+=frame;};
    }
    void Live(double seconds,uint start,bool pictures,int pace){
        ShowActivated=false;driven=true;filmSpeed=pace;
        var log=new List<string>();var times=new[]{new List<double>(),new List<double>()};var kinds=new Dictionary<string,int>();
        var clock=System.Diagnostics.Stopwatch.StartNew();double last=-1,shotAt=0;int count=0,wait=0,duels=0,shots=0;Film seen=null;TimeSpan stamp=TimeSpan.Zero;
        Action begin=()=>{seed=start+(uint)duels;deck=Presets[(start+duels)%Presets.Length].Concat(Presets[(start*3+duels*5+1)%Presets.Length]).ToArray();
            if(arena_start(seed,deck,30)==0)throw new Exception("Live duel");history.Clear();setup=paused=home=false;notice="";ReadArena();hudSeen=null;ArenaDraw();Opening();duels++;};
        EventHandler frame=(s,e)=>{
            var now=((System.Windows.Media.RenderingEventArgs)e).RenderingTime;if(now==stamp)return;stamp=now;
            double t=clock.Elapsed.TotalMilliseconds;if(last>=0)times[InShot?1:0].Add(t-last);last=t;
        };
        var drive=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(28)};
        drive.Tick+=(s,e)=>{
            try{
                if(clock.Elapsed.TotalSeconds>seconds&&!InShot){
                    foreach(var q in times)q.Sort();
                    Func<List<double>,string> sum=q=>q.Count==0?"none":(1000/q.Average()).ToString("0")+" fps average, median "+q[q.Count/2].ToString("0.0")+" ms, 95% "+q[q.Count*95/100].ToString("0.0")+" ms, worst "+q[q.Count-1].ToString("0")+" ms";
                    log.Insert(0,"films "+count+"  duels "+duels+"\nboard "+sum(times[0])+"\nfilm  "+sum(times[1])+"\n"+string.Join("\n",kinds.OrderBy(q=>q.Key).Select(q=>q.Value+"  "+q.Key)));
                    File.WriteAllLines("../lab/live-"+start+".txt",log);drive.Stop();Close();return;
                }
                if(opening!=null)return;
                if(InShot){
                    if(showing!=seen){
                        seen=showing;count++;shotAt=clock.Elapsed.TotalSeconds;shots=0;var f=seen;
                        string kind=f.summon?"summon":f.death?"death":(f.b<=0?"direct":f.skill?"ability":"attack")+(f.blocked?" guard":"")+(f.selfLoss>0?" counter":"")+(f.captured?" capture":"")+(f.lethal?" kill":"")+(f.fallen?" attacker falls":"")+(f.finale?" finale":"")+(f.foeLoss==0&&!f.blocked&&!f.captured&&f.selfLoss==0&&!f.death?" no loss":"");
                        int n;kinds.TryGetValue(kind,out n);kinds[kind]=n+1;
                    }
                    double p=filmClock/duration;
                    if(pictures&&(shots==0&&p>.30||shots==1&&p>.52||shots==2&&p>.80)){shots++;Snapshot("live-"+start+"-"+count.ToString("00")+"-"+shots);}
                    // Exercise both controls: hurry every fifth film, skip every seventh.
                    if(count%5==0&&!hurry)ArenaKeys(4);else if(count%7==0&&p>.2)ArenaKeys(1);
                    return;
                }
                if(Phase==6){if(verdictDue)throw new Exception("Result never opened");if(++wait>70){if(pictures)Snapshot("live-"+start+"-end"+duels);wait=0;begin();}return;}
                if(CPU){if(state[0]>1)clockAI+=2;CpuTick();return;}
                if(++wait<7||gliding>=0)return;wait=0;
                if(pictures&&state[0]%4==0&&Phase==3)Snapshot("live-"+start+"-board"+state[0]);
                if(Phase==2&&Cmd(state[6],0)==2){PreviewNet(state[6]);ArenaDraw();}
                Execute(state[6]);
            }catch(Exception x){File.WriteAllText("native-error.log",x.ToString());drive.Stop();Environment.Exit(1);}
        };
        Loaded+=(s,e)=>{timer.Stop();begin();System.Windows.Media.CompositionTarget.Rendering+=frame;drive.Start();};
    }
    public static int Run(string[] args){
        Studio main=null;
        try{
            var app=new Application();
            if(args.Contains("--arena-test")){var test=new Studio();test.ArenaTest(!args.Contains("core"));return 0;}
            // Lab strip: --film attacker target mode. Eight evenly chosen instants go to ../lab/film-*.png.
            if(Environment.GetEnvironmentVariable("DDM_ANIME")=="1")Studio.anime=true;
            if(args.Contains("--flow-check")){new Studio{testing=true}.FlowProof();return 0;}
            if(args.Contains("--motion-check")){new Studio{testing=true}.MotionChecks();return 0;}
            if(args.Contains("--film")){var view=new Studio{testing=true};int q=Array.IndexOf(args,"--film");view.FilmStrip(int.Parse(args[q+1]),int.Parse(args[q+2]),args[q+3]);return 0;}
            // Lab only: a real window plays both sides with live timing. --live seconds seed pictures(0/1). No saves are touched.
            if(args.Contains("--live")){int q=Array.IndexOf(args,"--live");var view=new Studio();view.Live(double.Parse(args[q+1]),uint.Parse(args[q+2]),args[q+3]=="1",args.Length>q+4?int.Parse(args[q+4]):0);app.Run(view);return 0;}
            // Lab only: frame rate of repeated attack scenes in a real window. --filmpace seconds
            if(args.Contains("--filmpace")){int q=Array.IndexOf(args,"--filmpace");var view=new Studio();view.FilmPace(double.Parse(args[q+1]));app.Run(view);return 0;}
            // Lab only: do clips in Voices and Sounds really play? --clip number
            if(args.Contains("--clip")){int q=Array.IndexOf(args,"--clip");var view=new Studio();view.ClipProof(int.Parse(args[q+1]),args.Contains("summon"));app.Run(view);return 0;}
            if(args.Contains("--cost")){
                var view=new Studio{testing=true};var w=System.Diagnostics.Stopwatch.StartNew();var rows=new List<string>();
                Action<string,Action> time=(n,f)=>{w.Restart();f();rows.Add(n+"\t"+w.Elapsed.TotalMilliseconds.ToString("0.0"));};
                foreach(int k in new[]{0,1})foreach(int id in new[]{14,14,95,57,203,1,4,23,292,66}){int n=id;
                    if(k==0){time("carve "+n,()=>{if(Sculpted(n))new Carving(n);});time("perform "+n,()=>view.Perform(n));time("board piece "+n,()=>{view.Sculpture(n);view.Cutout(n,35);});}
                    else time("film open "+n,()=>{view.SummonShot(new Film{a=n,title="x"});view.EndShot(true);});
                }
                File.WriteAllLines("../lab/cost.txt",rows);return 0;}
            if(args.Contains("--framing")){int q=Array.IndexOf(args,"--framing");var view=new Studio{testing=true};view.FramingAudit(int.Parse(args[q+1]),int.Parse(args[q+2]));return 0;}
            if(args.Contains("--previews")){int q=Array.IndexOf(args,"--previews");new Studio{testing=true}.PreviewProof(int.Parse(args[q+1]),int.Parse(args[q+2]));return 0;}
            if(args.Contains("--pace")){new Studio().Pace();return 0;}
            if(args.Contains("--minis")){new Studio{testing=true}.MiniAudit();return 0;}
            if(args.Contains("--screens")){var view=new Studio{testing=true};view.ScreenProof();return 0;}
            if(args.Contains("--dice")){var view=new Studio{testing=true};view.DiceProof();return 0;}
            if(args.Contains("--realms")){var view=new Studio{testing=true};view.RealmProof();return 0;}
            if(args.Contains("--board")){var view=new Studio{testing=true};view.BoardProof();return 0;}
            if(args.Contains("--figures")){var view=new Studio{testing=true};int at=Array.IndexOf(args,"--figures");
                if(args.Length>at+2&&args[at+1]=="part")view.ModelChecks(int.Parse(args[at+2]),int.Parse(args[at+3]));
                else if(args.Length>at+1)view.ModelChecks(0,1,args.Skip(at+1).Select(int.Parse).ToArray());
                else view.ModelChecks();
                return 0;}
            bool primary;
            using(var guard=new System.Threading.Mutex(true,@"Local\DDM_Workshop_Studio_AYDE",out primary)){
                if(!primary){MessageBox.Show("Close the other Dungeon Dice window first to keep your save in sync.");return 0;}
                main=new Studio();main.Loaded+=(s,e)=>main.StartScreen();app.Run(main);
            }
            return 0;
        }catch(Exception e){
            File.WriteAllText("native-error.log",e.ToString());
            if(!args.Any(q=>q.StartsWith("--"))){
                bool safe=main!=null&&main.Rescue();
                MessageBox.Show("The game had to stop.\n\n"+e.Message+(safe?"\n\nYour duel was saved. Start the game again to carry on.":"")+"\n\nDetails are in native-error.log in the game folder.","Dungeon Dice Monsters",MessageBoxButton.OK,MessageBoxImage.Warning);
            }
            return 1;
        }
    }
}
// Set the working folder before Studio loads its tables, whatever folder the game was started from.
static class Entry {
    [STAThread] static int Main(string[] args){
        Environment.CurrentDirectory=AppDomain.CurrentDomain.BaseDirectory;
        return Studio.Run(args);
    }
}
