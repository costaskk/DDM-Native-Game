using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

// Title screen and one settings page for everything that is remembered.
partial class Studio {
    bool home,homeward,settingsOpen,leaveAsked;int homeRow,settingRow,starring=-1;
    sealed class Door{public string name,note,key;public Action go;}
    List<Door> Doors(){
        var list=new List<Door>();
        if(File.Exists(ArenaFile))list.Add(new Door{name="Continue duel",note="Pick up your saved Free Duel.",key="↻",go=()=>{home=homeward=false;LoadMatch();}});
        list.Add(new Door{name="Campaign",note="Win cups, earn gold and collect all 389 dice.",key="♛",go=()=>Leave(Campaign)});
        list.Add(new Door{name="Free duel",note="Build two pools and play the CPU or a friend.",key="⚔",go=()=>{home=homeward=false;SetupDraw();}});
        list.Add(new Door{name="Tournaments and rivals",note="24 cups and 102 opponents.",key="★",go=()=>Leave(OpenTour)});
        list.Add(new Door{name="Dice library",note="Every model, with live attacks.",key="◆",go=()=>Leave(OpenLibrary)});
        list.Add(new Door{name="Boards and statues",note="Choose the table and your Monster Lord.",key="▦",go=()=>Leave(OpenArena)});
        list.Add(new Door{name="Settings",note="Full screen, board view, scenes and sound.",key="⚙",go=()=>{settingsOpen=true;settingRow=0;SettingsDraw();}});
        return list;
    }
    // Screens opened from the title return to it instead of the pool.
    void Leave(Action screen){home=false;homeward=true;screen();}
    void OpenHome(){
        native=setup=home=true;homeward=swapping=library=paused=settingsOpen=leaveAsked=false;overlayReset();
        if(starring<0){var stars=new[]{14,35,203,215,245,272,328,351,118,224,339,225};starring=Array.IndexOf(libraryIDs,stars[new Random().Next(stars.Length)]);}
        HomeDraw();
    }
    void overlayReset(){films.Clear();displayBody=null;inspecting=false;}
    void HomeDraw(){
        Score(3);stage.Children.Clear();Backdrop(stage,900,360);
        var doors=Doors();homeRow=Math.Max(0,Math.Min(homeRow,doors.Count-1));
        Text(stage,"D U N G E O N",58,40,20,Teal,0,true);
        var title=Text(stage,"Dice Monsters",54,60,60,White,0,true,"Georgia");title.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=18,ShadowDepth=3,Opacity=.6,Color=Col("#04101C")};
        Line(stage,60,142,520,142,"#8CF6CE81",1.4);
        int step=doors.Count>6?70:76;
        for(int i=0;i<doors.Count;i++){
            int n=i,y=162+i*step;bool on=i==homeRow;var d=doors[i];
            var b=Box(stage,58,y,472,step-9,"#132337",on?Gold:"#2B435C",11);b.BorderThickness=new Thickness(on?2:1);
            b.Background=new LinearGradientBrush(Col(on?"#F02E5B70":"#D0152840"),Col(on?"#40173340":"#300D1A2C"),0);
            Center(d.key,68,y+(step-9)/2-19,54,24,on?Gold:Teal);
            Text(stage,d.name,132,y+8,21,on?Gold:White,0,true);Fit(stage,d.note,133,y+36,14,Muted,380,false);
            var hit=Box(stage,58,y,472,step-9,"Transparent");hit.Cursor=Cursors.Hand;
            hit.MouseEnter+=(s,e)=>{if(homeRow!=n){homeRow=n;HomeDraw();}};hit.MouseLeftButtonUp+=(s,e)=>{Cue(2);d.go();};
        }
        int id=libraryIDs[starring];var card=FindCard(id);
        Sigil(stage,900,336,286);LivePreview(id,600,62,600,524);
        Button(stage,"‹",590,300,46,62,()=>Star(-1));Button(stage,"›",1166,300,46,62,()=>Star(1));
        var name=Center2(card.name,600,590,600,30,White);name.FontFamily=new FontFamily("Georgia");
        Center("LV "+card.r[3]+"    "+card.r[4]+"      •      "+AttackText(id),600,632,600,14,Muted);
        OriginChip(id,Original(id)?836:824,658,true);
        Button(stage,wholeScreen?"Window   ·   F11":"Full screen   ·   F11",930,24,168,38,()=>FullScreen(!wholeScreen));
        Button(stage,leaveAsked?"Really exit?":"Exit",1108,24,130,38,AskLeave,leaveAsked);
        Line(stage,58,696,1238,696,"#33507088");
        Glyph(stage,"X",58,712,"Open");Glyph(stage,"S",156,712,"Attack");Glyph(stage,"T",264,712,"Summon");Glyph(stage,"O",388,712,"Exit");
        Text(stage,"↑ ↓  Menu     ← →  Figure     Space  Attack     F  Inspect     V  Sound room     M  Volume",620,716,14,Muted,618).TextAlignment=TextAlignment.Right;
    }
    TextBlock Center2(string s,double x,double y,double w,double size,string color){var t=Fit(stage,s,x,y,size,color,w);t.TextAlignment=TextAlignment.Center;return t;}
    void Star(int step){starring=Wrap(starring+step,libraryIDs.Length);HomeDraw();}
    void AskLeave(){if(!leaveAsked){leaveAsked=true;HomeDraw();}else QuitHome();}
    void HomeKeys(int keys){
        if(settingsOpen){SettingsKeys(keys);return;}
        if((keys&2)!=0){AskLeave();return;}
        leaveAsked=false;int id=libraryIDs[starring];
        if((keys&1)!=0){Cue(2);var d=Doors();d[Math.Min(homeRow,d.Count-1)].go();return;}
        if((keys&4)!=0){PlayAttack(id);return;}
        if((keys&8)!=0){PlayAttack(id,1);return;}
        if((keys&32)!=0){OpenViewer(id);return;}
        if((keys&16)!=0){Leave(OpenSoundRoom);return;}
        if((keys&256)!=0){Volume();return;}
        if((keys&(2048|4096))!=0){Cue(1);homeRow=Wrap(homeRow+((keys&2048)!=0?-1:1),Doors().Count);HomeDraw();}
        else if((keys&(8192|512))!=0)Star(-1);else if((keys&(16384|1024))!=0)Star(1);
    }
    // Settings: name, current value, explanation and what a step does.
    sealed class Knob{public string name,value,note;public Action<int> turn;}
    List<Knob> Knobs(){
        return new List<Knob>{
            new Knob{name="Display",value=wholeScreen?"Full screen":"Window",note="F11 or Alt + Enter switches at any time.",turn=d=>FullScreen(!wholeScreen)},
            new Knob{name="Duel board",value=fullView?"Full board":"Board with side panel",note=fullView?"The board fills the screen. Rolling opens the dice screen by itself. F shows every option.":"The classic layout. Options stay visible on the right.",turn=d=>SetFull(!fullView)},
            new Knob{name="Table",value=flatBoard?"2D":"3D",note="V switches during a duel.",turn=d=>{flatBoard=!flatBoard;if(!testing)try{Directory.CreateDirectory("Saves");File.WriteAllText(ViewFile,flatBoard?"2D":"3D");}catch(IOException){}catch(UnauthorizedAccessException){}}},
            new Knob{name="Dice pictures",value=artLists?"Card artwork":"3D models",note="What the dice lists show.",turn=d=>{artLists=!artLists;SaveLook();}},
            new Knob{name="Battle scenes",value=filmNames[filmSpeed],note="Speed of attack, summon and defeat scenes.",turn=d=>CycleFilms(d)},
            new Knob{name="Computer player",value=sharpCpu?"Sharp":"Relaxed",note=sharpCpu?"Plans each move, defends its Lord and spends crests with care.":"Plays the first good move it sees.",turn=d=>{sharpCpu=!sharpCpu;SaveLook();}},
            new Knob{name="Volume",value=(sound==null?60:sound.level)+"%",note="Music and effects. M changes it anywhere.",turn=d=>Volume(d)},
            new Knob{name="Boards and statues",value=realms[realm].name,note="Choose the table and both Monster Lords.",turn=d=>{settingsOpen=false;Leave(OpenArena);}},
            new Knob{name="Sound room",value="Open",note="Game music, effects and anime jukebox.",turn=d=>{settingsOpen=false;Leave(OpenSoundRoom);}},
            new Knob{name="Look",value=anime?"Anime":"Classic",note="Anime draws figures, boards and effects with ink lines and flat colour.",turn=d=>SetAnime(!anime)},
            new Knob{name="Character voices",value=callNames[callMode],note="Summons and signature attacks. Monster roars play independently.",turn=d=>{callMode=Wrap(callMode+d,3);SaveLook();Hush();if(callMode==1)Shout(libraryIDs[starring]);}},
            new Knob{name="Soundtrack",value=ScoreLabel(),note="Adaptive follows the scene. Playlist plays every track. Pin one in Sound room.",turn=d=>SetScore(Wrap((scoreMode>2?1:scoreMode)+d,3))},
            new Knob{name="Character language",value=speechNames[speechLanguage],note=speechLanguage==0?"Tries English, Japanese, Greek, then your unlabelled files.":"Only tagged "+speechNames[speechLanguage]+" lines. Missing lines stay silent.",turn=d=>{speechLanguage=Wrap(speechLanguage+d,4);SaveLook();Hush();}}
        };
    }
    void SettingsDraw(){
        stage.Children.Clear();Backdrop(stage,640,300);var knobs=Knobs();
        Text(stage,"S E T T I N G S",42,28,14,Teal,0,true);Text(stage,"Make it yours",40,52,36,White,0,true,"Georgia");Button(stage,"‹   Back",1106,39,132,45,()=>SettingsKeys(2));
        for(int i=0;i<knobs.Count;i++){
            int n=i,y=98+i*46;bool on=i==settingRow;var k=knobs[i];Card3(42,y,1196,44,on);
            Text(stage,k.name,66,y+5,17.5,on?Gold:White,0,true);Fit(stage,k.note,67,y+28,13,Muted,640,false);
            var hit=Box(stage,42,y,720,44,"Transparent");hit.MouseLeftButtonUp+=(s,e)=>{settingRow=n;SettingsDraw();};
            Button(stage,"‹",800,y+6,42,37,()=>Turn(n,-1));Center(k.value,850,y+13,318,17,on?Teal:White);Button(stage,"›",1176,y+6,42,37,()=>Turn(n,1));
        }
        Glyph(stage,"X",42,712,"Change");Glyph(stage,"O",164,712,"Back");Text(stage,"↑ ↓  Choose     ← →  Change     Esc  Back",690,716,14,Muted,548).TextAlignment=TextAlignment.Right;
    }
    void Turn(int row,int step){settingRow=row;Cue(1);Knobs()[row].turn(step);if(settingsOpen)SettingsDraw();}
    void SettingsKeys(int keys){
        if((keys&2)!=0){settingsOpen=false;HomeDraw();return;}
        if((keys&256)!=0){Volume();return;}
        if((keys&(2048|4096))!=0){settingRow=Wrap(settingRow+((keys&2048)!=0?-1:1),Knobs().Count);SettingsDraw();}
        else if((keys&(8192|16384|512|1024|1))!=0)Turn(settingRow,(keys&(8192|512))!=0?-1:1);
    }
    // Borderless full screen. The picture keeps its shape and is centred on wider monitors.
    bool wholeScreen;WindowState stateBefore;
    void FullScreen(bool on){
        if(!testing&&IsLoaded||!testing&&on!=wholeScreen){
            if(on){stateBefore=WindowState;WindowState=WindowState.Normal;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;WindowState=WindowState.Maximized;}
            else{WindowState=WindowState.Normal;WindowStyle=WindowStyle.SingleBorderWindow;ResizeMode=ResizeMode.CanResize;WindowState=stateBefore==WindowState.Maximized?WindowState.Maximized:WindowState.Normal;}
        }
        wholeScreen=on;SaveLook();
        if(InShot)return;if(settingsOpen)SettingsDraw();else if(home&&!inspecting)HomeDraw();
    }
    void StartScreen(){
        try{if(File.Exists(LookFile)&&File.ReadAllLines(LookFile).Contains("fullscreen=1"))FullScreen(true);}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    bool WindowKeys(KeyEventArgs e){
        if(e.Key==Key.F11||e.Key==Key.System&&e.SystemKey==Key.Enter){e.Handled=true;FullScreen(!wholeScreen);return true;}
        return false;
    }
}
