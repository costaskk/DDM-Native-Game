using System;
using System.IO;
using System.Linq;

// Checks and stills for the menus, the library and the full board.
partial class Studio {
    void InterfaceTests(){
        var keep=(int[])deck.Clone();var pools=(int[])schools.Clone();setup=true;paused=false;home=false;source=kindPick=levelPick=sortPick=0;hunt="";
        // Every die has a live figure in the lists, and belongs to exactly one category.
        foreach(int id in libraryIDs){if(Miniature(id).model.Children.Count==0)throw new Exception("Model preview "+id);if(minis.Count>60)minis.Clear();}
        browse=0;OpenLibrary();int all=Shown().Length;Snapshot("arena-library");
        ArenaKeys(8);int own=Shown().Length;if(source!=1||Shown().Any(i=>!Original(libraryIDs[i])))throw new Exception("Original models filter");Snapshot("arena-originals");
        ArenaKeys(8);if(own+Shown().Length!=all||all!=libraryIDs.Length||own!=Directory.GetFiles("Art","*.mesh").Select(f=>int.Parse(Path.GetFileNameWithoutExtension(f))).Union(faithfulModels).Union(libraryIDs.Where(Carving.ImportedFang)).Union(libraryIDs.Where(Carving.ImportedKnight)).Count(libraryIDs.Contains)||Shown().Any(i=>Original(libraryIDs[i])))throw new Exception("Model categories");
        ArenaKeys(8);if(Shown().Length!=29)throw new Exception("Workshop filter");Snapshot("guest-library");source=2;Refilter();ArenaKeys(16);if(Shown().Any(i=>FindCard(libraryIDs[i]).r[4]!="Dragon"))throw new Exception("Type filter");
        ArenaKeys(128);if(Shown().Any(i=>FindCard(libraryIDs[i]).r[3]!="1")||Array.IndexOf(Shown(),browse)<0)throw new Exception("Level filter");
        source=kindPick=levelPick=0;hunt="no such die";Refilter();ArenaKeys(1024);ArenaKeys(16384);hunt="kuriboh";Refilter();if(!Shown().Contains(browse)||Shown().Length<2)throw new Exception("Search");
        hunt="";sortPick=3;Refilter();if(AttackOf(FindCard(libraryIDs[Shown()[0]]))<AttackOf(FindCard(libraryIDs[Shown()[5]])))throw new Exception("Sort");sortPick=0;
        ArenaKeys(4);if(InShot)throw new Exception("Library attack");ArenaKeys(1);if(!inspecting)throw new Exception("Library inspect");ArenaKeys(1024);ArenaKeys(2);if(inspecting||!library)throw new Exception("Library return");
        ArenaKeys(2);if(library||!setup)throw new Exception("Library exit");
        // Replacing a die touches one slot only, and backing out touches none.
        editSide=1;slot=4;Swap();ArenaKeys(1024);ArenaKeys(2);if(swapping||!deck.SequenceEqual(keep))throw new Exception("Replacement cancel");
        Swap();ArenaKeys(1024);int pick=libraryIDs[browse];ArenaKeys(1);if(swapping||deck[19]!=pick||deck.Where((v,i)=>i!=19).Zip(keep.Where((v,i)=>i!=19),(a,b)=>a==b).Any(q=>!q))throw new Exception("Replacement");
        deck=(int[])keep.Clone();editSide=0;slot=0;
        // Title and settings. Values return to where they started.
        native=home=true;starring=Array.IndexOf(libraryIDs,328);HomeDraw();Snapshot("arena-home");int rows=Doors().Count;
        for(int i=0;i<rows;i++)ArenaKeys(4096);if(homeRow!=0)throw new Exception("Home menu");ArenaKeys(16384);ArenaKeys(4);
        settingsOpen=true;settingRow=0;SettingsDraw();ArenaKeys(4096);ArenaKeys(1);if(!fullView)throw new Exception("Board setting");Snapshot("arena-settings");ArenaKeys(1);if(fullView)throw new Exception("Board setting back");
        ArenaKeys(4096);ArenaKeys(1);ArenaKeys(1);ArenaKeys(4096);ArenaKeys(1);if(!artLists)throw new Exception("Picture setting");ArenaKeys(1);
        ArenaKeys(2);if(settingsOpen||!home)throw new Exception("Settings exit");home=false;
        // The full board: dice screen, board, options and back, on the same commands as the classic layout.
        bool two=localTwo;localTwo=false;fullView=true;deck=Presets[0].Concat(Presets[1]).ToArray();seed=1234567;if(arena_start(seed,deck,30)==0)throw new Exception("Full board start");
        history.Clear();setup=false;ReadArena();ArenaDraw();if(!Hall)throw new Exception("Dice screen");Snapshot("arena-hall");
        ArenaKeys(4096);if(rollCursor!=0)throw new Exception("Dice cursor");ArenaKeys(4096);ArenaKeys(16384);if(rollCursor!=6)throw new Exception("Dice grid");
        ArenaKeys(32);if(Hall||!peek)throw new Exception("Board peek");Snapshot("arena-peek");ArenaKeys(32);if(!Hall)throw new Exception("Dice return");
        mask=Cmd(state[6],6);ArenaKeys(4);if(Phase!=1||Hall||history.Count!=1)throw new Exception("Full roll");
        ArenaKeys(1);if(Phase!=2)throw new Exception("Full pick");Snapshot("arena-fullnet");ArenaKeys(1);if(Phase!=3)throw new Exception("Full place");
        int steps=history.Count;ArenaKeys(32);if(!drawer)throw new Exception("Options open");Snapshot("arena-options");ArenaKeys(32);if(drawer||history.Count!=steps)throw new Exception("Options close");
        for(int t=0;t<160&&Phase!=6;t++){if(state[0]>=9&&Phase==3&&!CPU)break;arena_step(state[6]);ReadArena();}
        // Clicking a square lands where the table draws it.
        ArenaDraw();Snapshot("arena-full");flatBoard=true;ArenaDraw();Snapshot("arena-fullflat");flatBoard=false;
        paused=true;pausedRow=0;ArenaDraw();ArenaKeys(2048);ArenaKeys(1);if(fullView||!paused)throw new Exception("Pause board choice");
        paused=false;setup=true;history.Clear();localTwo=two;deck=keep;schools=pools;ReadArena();SetupDraw();
        File.AppendAllText("../lab/arena-ui.txt","");
    }
    // Plays seeded duels to the end and checks what the result screen is told.
    void ResultTests(bool stills=false){
        var keep=(int[])deck.Clone();bool two=localTwo,wide=fullView;var kinds=new System.Collections.Generic.HashSet<int>();localTwo=false;career=false;
        for(uint n=0;n<30&&kinds.Count<2;n++){
            deck=Presets[n%Presets.Length].Concat(Presets[(n*3+1)%Presets.Length]).ToArray();seed=7100+n;if(arena_start(seed,deck,30)==0)throw new Exception("Result start");
            history.Clear();setup=paused=false;ReadArena();if(verdictDue)throw new Exception("Early result");
            for(int t=0;t<900&&Phase!=6;t++){
                int i=state[6];bool last=Phase==4&&Cmd(i,2)<0&&state[16+22*state[2]]==1;
                if(last){Execute(i);continue;}
                var old=state.Take(640).ToArray();int verb=Cmd(i,0),a=Cmd(i,1),b=Cmd(i,2);arena_step(i);history.Add(i);ReadArena();Chronicle(old);Credit(old,verb,a,b);
            }
            if(Phase!=6||verdictDue||finisher<=0||!deeds.ContainsKey(state[4]*1000+finisher))throw new Exception("Result reveal");
            for(int s=0;s<2;s++){
                if(deeds.Where(q=>q.Key/1000==s).Sum(q=>q.Value[0])>tally[1-s,0]||deeds.Where(q=>q.Key/1000==s).Sum(q=>q.Value[1])>tally[1-s,1])throw new Exception("Result credit");
                if(deeds.Where(q=>q.Key/1000==s).Sum(q=>q.Value[2])>3)throw new Exception("Result hearts");
            }
            if(!kinds.Add(state[4]))continue;
            Snapshot(state[4]==0?"arena-victory":"arena-defeat");
            if(stills&&kinds.Count==1){localTwo=true;ArenaDraw();Snapshot("arena-localresult");localTwo=false;int w=state[4];state[4]=2;ArenaDraw();Snapshot("arena-draw");state[4]=w;}
        }
        if(kinds.Count<2)throw new Exception("Both results");
        ArenaKeys(16384);if(resultRow!=1)throw new Exception("Result row");ArenaKeys(8192);ArenaKeys(8192);if(resultRow!=2)throw new Exception("Result wrap");ArenaKeys(4);if(Phase!=6)throw new Exception("Result replay");
        Opening();ArenaKeys(4);if(opening!=null||Phase!=6)throw new Exception("Opening skip");
        ArenaKeys(16384);int[] pool=(int[])deck.Clone();ArenaKeys(1);if(Phase!=0||setup||history.Count!=0||state[0]!=1||!deck.SequenceEqual(pool))throw new Exception("Rematch");
        deck=keep;localTwo=two;fullView=wide;setup=true;history.Clear();ReadArena();SetupDraw();
    }
    // Lab stills without the full test run.
    void ScreenProof(){
        NativeSetup();ResultTests(true);deck=Presets[0].Concat(Presets[9]).ToArray();setup=false;arena_start(5,deck,30);ReadArena();ArenaDraw();Opening();Snapshot("arena-opening");CloseOpening();
        for(int i=0;i<Presets.Length;i++){deck=Presets[i].Concat(Presets[(i+3)%Presets.Length]).ToArray();Opening();Snapshot("opening"+i);CloseOpening();}setup=true;fullView=false;InterfaceTests();fullView=true;setup=false;
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();arena_start(seed,deck,30);ReadArena();
        for(int t=0;t<160&&Phase!=6;t++){if(state[0]>=9&&Phase==3&&!CPU)break;arena_step(state[6]);ReadArena();}
        for(int i=0;i<realms.Length;i++){SetRealm(i);ArenaDraw();Snapshot("table"+i);}SetRealm(0);
        paused=true;ArenaDraw();Snapshot("screen-pause");paused=false;fullView=false;ArenaDraw();Snapshot("screen-classic");
        setup=true;SetupDraw();Snapshot("screen-pool");OpenViewer(219);Snapshot("screen-viewer");
    }
    // Lab: the large preview for every die, twelve to a sheet.
    void PreviewProof(int part,int parts){
        for(int page=part;page*12<libraryIDs.Length;page+=parts){
            stage.Children.Clear();Box(stage,0,0,1280,760,"#0A1526");
            for(int i=0;i<12&&page*12+i<libraryIDs.Length;i++){int id=libraryIDs[page*12+i],x=i%4*320,y=i/4*253;LivePreview(id,x,y+18,320,232);Text(stage,id+"  "+FindCard(id).name,x+4,y,12,White,300);}
            Snapshot("preview"+page);
        }
    }
    // Lab: frame rate of a full page of live figures in a real window.
    void Pace(){
        Loaded+=(s,e)=>{
            OpenLibrary();home=false;int frames=0,step=0;var w=System.Diagnostics.Stopwatch.StartNew();var log=new System.Collections.Generic.List<string>();TimeSpan last=TimeSpan.Zero;
            System.Windows.Media.CompositionTarget.Rendering+=(a,b)=>{var t=((System.Windows.Media.RenderingEventArgs)b).RenderingTime;if(t!=last){last=t;frames++;}};
            var clock=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};
            clock.Tick+=(a,b)=>{
                log.Add("page "+step+"   "+(frames/w.Elapsed.TotalSeconds).ToString("0")+" fps");
                if(++step>6){log.Add("tier "+(System.Windows.Media.RenderCapability.Tier>>16)+"  triangles "+string.Join(" ",minis.Select(q=>q.Key+":"+Triangles(q.Value.model)).ToArray()));File.WriteAllLines("../lab/pace.txt",log);Close();return;}
                var d=System.Diagnostics.Stopwatch.StartNew();if(step==4){editSide=0;library=false;NativeSetup();}else if(step>4)LibraryDraw();else ArenaKeys(1024);log.Add("  redraw "+d.ElapsedMilliseconds+" ms");frames=0;w.Restart();
            };clock.Start();
        };
        System.Windows.Application.Current.Run(this);
    }
}
