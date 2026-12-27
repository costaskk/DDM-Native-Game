using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Text;
using System.Security.Cryptography;

partial class Studio {
    const string Engine="Arena.dll";
    // A replay contains menu indices. Keep a suspended match on the rules
    // that issued them. Fresh duels and subsequent rounds use the new engine.
    static class CurrentRules {
    [DllImport(Engine)] internal static extern int arena_start(uint seed,int[] deck,int count);
    [DllImport(Engine)] internal static extern void arena_rival(int id);
    [DllImport(Engine)] internal static extern int arena_step(int command);
    [DllImport(Engine)] internal static extern void arena_level(int sharp);
    [DllImport(Engine)] internal static extern int arena_roll_odds([Out]int[] data,int size);
    [DllImport(Engine)] internal static extern int arena_read([Out]int[] data,int size);
    [DllImport(Engine)] internal static extern IntPtr arena_text(int command);
    }
    static class PreviousRules {
    [DllImport("RulesV2.dll")] internal static extern int arena_start(uint seed,int[] deck,int count);
    [DllImport("RulesV2.dll")] internal static extern void arena_rival(int id);
    [DllImport("RulesV2.dll")] internal static extern int arena_step(int command);
    [DllImport("RulesV2.dll")] internal static extern int arena_read([Out]int[] data,int size);
    [DllImport("RulesV2.dll")] internal static extern IntPtr arena_text(int command);
    }
    static class Release5 {
    [DllImport("RulesV5.dll")] internal static extern int arena_start(uint seed,int[] deck,int count);
    [DllImport("RulesV5.dll")] internal static extern void arena_rival(int id);
    [DllImport("RulesV5.dll")] internal static extern int arena_step(int command);
    [DllImport("RulesV5.dll")] internal static extern int arena_read([Out]int[] data,int size);
    [DllImport("RulesV5.dll")] internal static extern IntPtr arena_text(int command);
    }
    static class Release4 {
    [DllImport("RulesV4.dll")] internal static extern int arena_start(uint seed,int[] deck,int count);
    [DllImport("RulesV4.dll")] internal static extern void arena_rival(int id);
    [DllImport("RulesV4.dll")] internal static extern int arena_step(int command);
    [DllImport("RulesV4.dll")] internal static extern int arena_read([Out]int[] data,int size);
    [DllImport("RulesV4.dll")] internal static extern IntPtr arena_text(int command);
    }
    static class Release3 {
    [DllImport("RulesV3.dll")] internal static extern int arena_start(uint seed,int[] deck,int count);
    [DllImport("RulesV3.dll")] internal static extern void arena_rival(int id);
    [DllImport("RulesV3.dll")] internal static extern int arena_step(int command);
    [DllImport("RulesV3.dll")] internal static extern int arena_read([Out]int[] data,int size);
    [DllImport("RulesV3.dll")] internal static extern IntPtr arena_text(int command);
    }
    static int rulesAge;
    static bool priorRules{get{return rulesAge!=0;}}
    static int arena_start(uint seed,int[] deck,int count,int previous=0){
        rulesAge=previous;
        return previous==1?Release5.arena_start(seed,deck,count):previous==2?Release4.arena_start(seed,deck,count):previous==3?Release3.arena_start(seed,deck,count):previous>=4?PreviousRules.arena_start(seed,deck,count):CurrentRules.arena_start(seed,deck,count);
    }
    static void arena_rival(int id){
        if(rulesAge==1)Release5.arena_rival(id);else if(rulesAge==2)Release4.arena_rival(id);else if(rulesAge==3)Release3.arena_rival(id);else if(priorRules)PreviousRules.arena_rival(id);else CurrentRules.arena_rival(id);
    }
    static int arena_step(int cmd){return rulesAge==1?Release5.arena_step(cmd):rulesAge==2?Release4.arena_step(cmd):rulesAge==3?Release3.arena_step(cmd):priorRules?PreviousRules.arena_step(cmd):CurrentRules.arena_step(cmd);}
    static IntPtr arena_text(int cmd){return rulesAge==1?Release5.arena_text(cmd):rulesAge==2?Release4.arena_text(cmd):rulesAge==3?Release3.arena_text(cmd):priorRules?PreviousRules.arena_text(cmd):CurrentRules.arena_text(cmd);}
    static int arena_read(int[] data,int size){
        if(rulesAge==1)return Release5.arena_read(data,size);
        if(rulesAge==2)return Release4.arena_read(data,size);
        if(rulesAge==3)return Release3.arena_read(data,size);
        if(!priorRules)return CurrentRules.arena_read(data,size);
        int n=PreviousRules.arena_read(data,size);data[11]=data[15]=0;return n;
    }
    static string Msg(int i){
        var p=arena_text(i);int n=0;while(Marshal.ReadByte(p,n)!=0)n++;
        var buf=new byte[n];Marshal.Copy(p,buf,0,n);return Encoding.UTF8.GetString(buf);
    }
    const string Coral="#FF958D",FieldBg="#0A1322";
    static readonly string[] SideColors={Teal,Coral};
    static readonly string[] NativeCrests={"Move","Attack","Defense","Magic","Trap","Summon",""};
    static readonly string[] CrestsInk={"#70E3D0","#FF9488","#91B7FF","#DCA2FF","#FFD27F",Gold};
    static readonly string[] Schools={"Vanguard","Elemental","Sky fortress","Pyramid","Spellcraft","Magnet union","Toon parade","Forbidden","Workshop figures","Dragon court"};
    static readonly int[][] Presets={
        new[]{2,57,343,239,326,14,345,347,348,349,203,240,340,1,354},
        new[]{2,57,343,239,326,6,215,257,260,258,203,236,337,220,296},
        new[]{2,57,239,343,95,204,205,206,256,345,226,227,228,230,238},
        new[]{2,57,239,326,343,14,223,345,260,203,209,211,212,210,213},
        new[]{2,57,346,239,297,6,292,322,257,345,340,341,32,354,278},
        new[]{2,57,239,343,326,347,348,349,338,345,240,241,237,238,330},
        new[]{2,57,239,333,343,334,359,258,256,345,276,336,320,352,296},
        new[]{2,57,239,326,343,14,215,218,219,220,16,17,18,19,20},
        new[]{98,15,162,346,54,73,345,88,169,181,1,21,32,72,133},
        new[]{346,98,162,15,345,54,73,169,181,88,179,20,208,209,1}
    };
    static readonly Dictionary<int,string> NativeText=File.ReadAllLines(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Native.tsv")).Select(l=>l.Split('\t')).ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
    readonly Dictionary<int,BitmapImage> arenaIcons=new Dictionary<int,BitmapImage>();
    readonly int[] libraryIDs=NativeText.Keys.OrderBy(i=>i).ToArray();
    int[] state=new int[8192],deck=Presets[8].Concat(Presets[9]).ToArray();
    int[] schools={8,9};int editSide,slot,browse,setupRow,sel,choice,mask,rollCursor,clockAI,pausedRow;
    uint seed;
    bool native,setup,swapping,localTwo,paused,overwrite,testing;
    string notice="";
    readonly List<int> history=new List<int>();
    List<List<int>> groups=new List<List<int>>();
    int Phase{get{return state[3];}}
    bool CPU{get{return state[2]==1&&!localTwo&&Phase!=6;}}
    string ArenaFile{get{return testing?"../lab/arena-test.sav":"Saves/Native.sav";}}
    int Cmd(int i,int offset){return state[640+13*i+offset];}
    int Unit(int i,int offset){return state[320+13*i+offset];}
    int Current{get{return groups.Count==0?-1:groups[sel][choice];}}
    string Player(int i){return i==0?"Azure":rivalMatch?RivalName(rivalId):localTwo?"Crimson":"Crimson CPU";}
    static readonly int[] tokenIcons={237,6,66,291,224,309,318};
    static readonly string[] tokenNames={"Dyna Dude Token","Imp Token","Obstacle","Shelled Ground","Crystal Token","Disciple Token","Rose Token"};
    static int IconId(int id){return id==400?371:id==401?43:id==363?311:id>=364&&id<=370?tokenIcons[id-364]:id;}
    readonly Dictionary<int,Card> arenaCards=File.ReadAllLines("ArenaCards.tsv").Select(l=>new Card(l)).ToDictionary(q=>q.id);
    Card FindCard(int id){Card c;arenaCards.TryGetValue(IconId(id),out c);return c;}
    static int Wrap(int i,int total){return (i%total+total)%total;}
    static string Coord(int p){return ((char)('A'+p%19)).ToString()+(p/19+1);}
    static TextBlock Fit(Panel panel,string s,double x,double y,double size,string color,double w,bool bold=true){
        var t=Text(panel,s,x,y,size,color,w,bold);t.TextWrapping=TextWrapping.NoWrap;t.TextTrimming=TextTrimming.CharacterEllipsis;return t;
    }
    void Face(int id,double x,double y,double w,double h,int radius){
        int key=IconId(id);
        BitmapImage pic;
        if(!arenaIcons.TryGetValue(key,out pic)){
            var c=FindCard(key);
            var file=IconPath(c);
            pic=new BitmapImage();pic.BeginInit();pic.UriSource=new Uri(System.IO.Path.GetFullPath(file));
            pic.DecodePixelWidth=416;pic.CacheOption=BitmapCacheOption.OnLoad;pic.EndInit();pic.Freeze();arenaIcons[key]=pic;
        }
        var b=Box(stage,x,y,w,h,Dark,null,radius);
        b.Background=new ImageBrush(pic){Stretch=Stretch.UniformToFill};
        RenderOptions.SetBitmapScalingMode(b,BitmapScalingMode.HighQuality);
        b.IsHitTestVisible=false;
    }
    void NativeSetup(){
        Score(3);LoadFilmSpeed();LoadRealm();dressing=false;bannerTurn=-1;
        flatBoard=false;try{flatBoard=!testing&&File.Exists(ViewFile)&&File.ReadAllText(ViewFile).Trim()=="2D";}catch(IOException){}catch(UnauthorizedAccessException){}
        native=true;setup=true;swapping=paused=overwrite=false;setupRow=0;
        notice="";SetupDraw();
    }
    void SetupDraw(){
        if(homeward&&!testing){homeward=false;OpenHome();return;}
        if(swapping||library){LibraryDraw();return;}
        Score(3);
        stage.Children.Clear();Backdrop(stage,720,330);
        Text(stage,"F R E E    D U E L",42,28,14,Teal,0,true);
        Text(stage,"Dice pool",40,52,38,White,0,true,"Georgia");
        {Button(stage,"      Tournament  ·  D",852,39,190,45,OpenTour);Glyph(stage,"T",861,48);}
        Button(stage,"      Campaign  ·  C",412,39,176,45,Campaign);Button(stage,"Dice library",596,39,122,45,OpenLibrary);
        Button(stage,"Audio  ·  V",726,39,118,45,OpenSoundRoom);
        Button(stage,ExitLabel,1050,39,185,45,()=>CloseDuel());
        int side=editSide,offset=side*15;
        if(!swapping){
            Button(stage,"Azure",42,125,109,42,()=>{editSide=0;SetupDraw();},side==0);
            Button(stage,"Crimson",156,125,112,42,()=>{editSide=1;SetupDraw();},side==1);
            Button(stage,"‹",302,125,45,42,()=>School(-1));
            Button(stage,schools[side]>=0?Schools[schools[side]]:"Custom",352,125,222,42,()=>School(1),setupRow==1);
            Button(stage,"›",579,125,45,42,()=>School(1));
            Button(stage,localTwo?"Two players":"Versus CPU",645,125,170,42,()=>{localTwo=!localTwo;SetupDraw();},setupRow==2);
        }else{
            Button(stage,"‹",42,125,52,42,()=>Browse(-15));
            Text(stage,"Page "+(browse/15+1)+" of "+((libraryIDs.Length+14)/15)+"      •      "+libraryIDs.Length+" playable dice",119,134,18,Gold,0,true);
            Button(stage,"›",466,125,52,42,()=>Browse(15));
            Button(stage,"Cancel",645,125,170,42,()=>{swapping=false;SetupDraw();});
        }
        for(int i=0;i<15;i++){
            int t=i,idx=swapping?browse/15*15+i:offset+i;
            if(swapping&&idx>=libraryIDs.Length)break;
            int id=swapping?libraryIDs[idx]:deck[idx];
            var c=FindCard(id);int x=42+i%5*156,y=185+i/5*145;
            bool high=swapping?idx==browse:i==slot&&setupRow==3;
            Card3(x,y,149,137,high);
            Pictured(id,x+5,y+5,139,88,6);OriginChip(id,x+9,y+72);
            Box(stage,x+9,y+9,43,22,"#E30C1928",null,4);
            Text(stage,"LV "+c.r[3],x+15,y+11,12,Gold,0,true);
            var title=Text(stage,c.name,x+7,y+95,13,high?Gold:White,136,true);
            title.Height=39;title.TextTrimming=TextTrimming.CharacterEllipsis;
            var hit=Box(stage,x,y,149,137,"Transparent");hit.Cursor=Cursors.Hand;hit.ToolTip=NativeText[id];
            hit.MouseLeftButtonUp+=(s,e)=>{if(swapping){browse=idx;ReplaceDie();}else{slot=t;setupRow=3;Swap();}};
        }
        Plate2(842,125,393,487);
        int target=swapping?libraryIDs[browse]:deck[offset+slot];
        var selected=FindCard(target);
        Text(stage,"#"+target.ToString("000")+"    /    "+selected.r[4].ToUpper(),866,142,14,Gold,0,true);OriginChip(target,Original(target)?1086:1062,138,true);
        Fit(stage,selected.name,865,165,selected.name.Length>24?20:24,White,347).FontFamily=new FontFamily("Georgia");
        Box(stage,866,203,345,190,"#8C0A1526","#33506A",9);
        LivePreview(target,867,204,343,188);InspectButton(target,1042,259);
        Text(stage,"LIVE ATTACK",878,211,10.5,Teal,0,true);DieView(stage,selected,1130,206,74);Button(stage,"▶",876,352,36,32,()=>PlayAttack(target)).ToolTip="Play the full attack scene";
        Text(stage,selected.Stats,866,402,17,Teal,0,true);
        Fit(stage,AttackText(target),866,428,13,elements[MoveOf(target,false)[1]][1],345);
        AbilityText(stage,NativeText[target],866,453,15.5,345,82);
        var faces=selected.r[10].Split(',');
        for(int i=0;i<6;i++){
            string f=faces[i];int j=Array.FindIndex(NativeCrests,n=>f.StartsWith(n,StringComparison.OrdinalIgnoreCase));
            int x=865+58*i;
            CrestAmount(stage,selected,f,x,538);
            Text(stage,NativeCrests[j],x,569,12,CrestsInk[j],54,true).TextAlignment=TextAlignment.Center;
        }
        if(!swapping){
            Button(stage,overwrite?"Replace saved duel?":"Start duel",42,632,267,49,()=>BeginMatch(),setupRow==0,setupRow==0);
            if(File.Exists(ArenaFile))Button(stage,"Resume duel",322,632,192,49,()=>LoadMatch(),setupRow==4);
            Text(stage,notice!=""?notice:"Choose a die to replace it. Each side brings 15 dice.",540,643,16,notice==""?Muted:Gold,455);
            Button(stage,"Arena",1024,632,211,49,OpenArena,setupRow==5);
        }else Text(stage,"Choose a die to replace "+FindCard(deck[offset+slot]).name+".",42,644,18,Gold);
        Glyph(stage,"X",42,710,"Select");Glyph(stage,"O",173,710,"Back");if(!swapping)Glyph(stage,"L3",420,48,"",.9);
        Glyph(stage,"L1",305,710);Glyph(stage,"R1",351,710,swapping?"Page":"Edit side");
        Text(stage,swapping?"Q / E   Pages      •      Arrows   Browse      •      Enter   Replace":"Arrows   Browse     •     Q / E   Edit side     •     Space   Opponent     •     Enter   Select",590,713,15,Muted,649).TextAlignment=TextAlignment.Right;
    }
    void School(int delta){
        int k=schools[editSide]=Wrap(schools[editSide]+delta,Schools.Length);
        Array.Copy(Presets[k],0,deck,editSide*15,15);setupRow=1;SetupDraw();
    }
    void Swap(){swapping=true;source=kindPick=levelPick=0;hunt="";browse=Array.IndexOf(libraryIDs,deck[editSide*15+slot]);SetupDraw();}
    void Browse(int delta){
        // Move inside the filtered list. Fifteen means a whole page.
        var list=Shown();if(list.Length==0)return;int at=Math.Max(0,Array.IndexOf(list,browse));
        if(Math.Abs(delta)==15)at=Math.Min(list.Length-1,Shelfful*Wrap(at/Shelfful+Math.Sign(delta),(list.Length+Shelfful-1)/Shelfful)+at%Shelfful);
        else at=Wrap(at+delta,list.Length);
        browse=list[at];LibraryDraw();
    }
    void ReplaceDie(){schools[editSide]=-1;deck[editSide*15+slot]=libraryIDs[browse];swapping=false;SetupDraw();}
    void BeginMatch(){
        if(!testing&&!overwrite&&File.Exists(ArenaFile)){overwrite=true;setupRow=0;notice="Select again to start over. The previous save will be backed up.";SetupDraw();return;}
        BeginFresh();
    }
    void BeginFresh(){
        seed=(uint)Environment.TickCount;bannerTurn=-1;overwrite=false;
        if(arena_start(seed,deck,30)==0)throw new InvalidDataException("Invalid deck");
        history.Clear();setup=paused=hudLate=confirmLoss=false;notice="";ReadArena();hudSeen=null;ArenaDraw();if(!testing)Opening();
    }
    void SaveMatch(){
        if(!testing)Directory.CreateDirectory("Saves");
        var data=new List<int>{0x44444D06-rulesAge,unchecked((int)seed),localTwo?1:0};
        data.AddRange(deck);data.AddRange(history);
        WriteRecord(ArenaFile,data);Kept();
    }
    static void WriteRecord(string path,List<int> data){
        byte[] raw=new byte[data.Count*4];Buffer.BlockCopy(data.ToArray(),0,raw,0,raw.Length);
        using(var hash=SHA256.Create())File.WriteAllBytes(path+".tmp",raw.Concat(hash.ComputeHash(raw)).ToArray());
        // File scanners can hold a short-lived Windows lock across successive saves.
        for(int attempt=0;;attempt++){
            try{
                if(File.Exists(path))File.Replace(path+".tmp",path,path+".bak");
                else File.Move(path+".tmp",path);
                return;
            }catch(Exception e){
                if(!(e is IOException||e is UnauthorizedAccessException)||attempt>=6||!File.Exists(path+".tmp"))throw;
                System.Threading.Thread.Sleep(15<<attempt);
            }
        }
    }
    static int[] ReadRecord(string path){
            byte[] raw=File.ReadAllBytes(path);int n=raw.Length-32;
            if(n<132||n%4!=0||n>500000)throw new InvalidDataException();
            using(var h=SHA256.Create())if(!h.ComputeHash(raw,0,n).SequenceEqual(raw.Skip(n)))throw new InvalidDataException();
            int[] data=new int[n/4];Buffer.BlockCopy(raw,0,data,0,n);
            return data;
    }
    void LoadMatch(){
        try{
            var data=ReadSave(ArenaFile);bool older=recovered;
            var saved=data.Skip(3).Take(30).ToArray();
            if((data[0]!=0x44444D06&&data[0]!=0x44444D05&&data[0]!=0x44444D04&&data[0]!=0x44444D03&&data[0]!=0x44444D02&&data[0]!=0x44444D01)||arena_start((uint)data[1],saved,30,Math.Min(4,0x44444D06-data[0]))==0)throw new InvalidDataException();
            foreach(int cmd in data.Skip(33))if(arena_step(cmd)==0)throw new InvalidDataException();
            seed=(uint)data[1];deck=saved;localTwo=data[2]!=0;history.Clear();hudSeen=null;history.AddRange(data.Skip(33));
            schools[0]=schools[1]=-1;setup=paused=hudLate=false;notice="";Kept();ReadArena();ArenaDraw();
            if(older)Toast("The newest save was damaged. The one before it was opened.",5);
        }catch(UnauthorizedAccessException){notice="Windows did not allow this save to be opened.";SetupDraw();}
        catch(IOException){notice="Cannot read this native save. The backup is preserved.";SetupDraw();}
        catch(InvalidDataException){notice="Save is damaged or from a different rules version.";SetupDraw();}
    }
    void CloseDuel(){native=setup=paused=swapping=false;ExitArena();}
    void ReadArena(){
        if(!priorRules)CurrentRules.arena_level(sharpCpu||localTwo?1:0);
        int v=arena_read(state,state.Length);
        if(v<0){state=new int[-v];v=arena_read(state,state.Length);}
        if(v==0)throw new InvalidOperationException("Native session unavailable");
        clockAI=0;walkAim=false;sel=choice=0;groups.Clear();peek=false;
        if(Phase==0){
            verdictDue=false;lastOrder=-1;PrepareRoll();return;
        }
        if(Phase==6)return;verdictDue=false;
        // Placement groups share a summon square. Actions share a caster and verb.
        groups=Enumerable.Range(0,state[5]).GroupBy(i=>Phase==2?Cmd(i,3).ToString():
            Phase==3?Cmd(i,1)+"/"+Cmd(i,0)+"/"+(Cmd(i,0)==4?"":Msg(i)+"/"+Cmd(i,5)):i.ToString()).Select(g=>g.ToList()).ToList();
        if(Phase==2)PreviewNet(0);
        if(Phase==3){
            int end=groups.FindIndex(g=>Cmd(g[0],0)==7);
            if(end>=0){var row=groups[end];groups.RemoveAt(end);groups.Insert(0,row);sel=groups.Count>1?1:0;}
        }
    }
    void Execute(int i){
        if(i<0||i>=state[5]||InShot||(!CPU&&Phase==2&&Cmd(i,0)==2&&i!=legalNet))return;
        int verb=Cmd(i,0),a=Cmd(i,1),b=Cmd(i,2);var old=state.Take(640).ToArray();
        int[] layout=verb==2?NetOf(i):null;
        int previousActor=Phase==4||Phase==5?lastOrder:a;
        if(Phase==3)lastOrder=a;
        if(verb==7||verb==0)lastOrder=-1;
        if(arena_step(i)==0)return;
        history.Add(i);ReadArena();if(Phase==3&&!CPU&&previousActor>=0)FocusUnit(previousActor);Chronicle(old);Credit(old,verb,a,b);if(verb==4)Cue(18);else if(verb==6||verb==15||verb==17||verb==21)Cue(27);if(rivalMatch&&Phase==6&&!exhibition){
            if(career)RecordOutcome();else FinishRound(state[4]==0);
        }
        var hud=hudSeen;if(hud!=null)hud=(int[])hud.Clone();
        verdictDue=Phase==6;PlanGlide(old,verb==4?a:-1);ArenaDraw();
        // Header changes are shown after the scene that caused them.
        Capture(old,verb,a,b,layout);if(InShot&&hud!=null&&!testing){hudSeen=hud;hudLate=true;}if(!InShot){if(verdictDue)Verdict();else TurnBanner();}
    }
    int lastOrder=-1;
    void CpuTick(){
        if(InShot||InStory||home||setup||paused||opening!=null||Phase==6||inspecting)return;
        if(!CPU){
            if(state[5]!=1)return;
            int only=Cmd(0,0);
            if(only!=7&&only!=8&&only!=13&&only!=18)return;
            if(++clockAI<20)return;
            Execute(0);return;
        }
        if(++clockAI<16)return;
        int i=state[6];
        Execute(i);
    }
    void ToggleDie(int i){
        if(i<15){
            if(state[16+22*state[1]+7+i]!=0)return;
            customRoll=true;
            if((mask&(1<<i))!=0){mask^=1<<i;pickedOrder.Remove(i);}
            else{
                if(pickedOrder.Count==3){mask&=~(1<<pickedOrder[0]);pickedOrder.RemoveAt(0);}
                mask|=1<<i;pickedOrder.Add(i);
            }
            rollCursor=i;ArenaDraw();return;
        }
        for(int j=0;j<state[5];j++)if(Cmd(j,6)==mask){Execute(j);return;}
    }
    void PickGroup(int i){walkAim=false;if(sel==i||(Phase==3&&Cmd(groups[i][0],0)==7)){Execute(groups[i][i==sel?choice:0]);return;}sel=i;choice=0;ArenaDraw();}
    void CycleTarget(int dx){choice=Wrap(choice+dx,groups[sel].Count);ArenaDraw();}
    // A movable preview is UI state only. The six cells must match a command
    // issued by the active rules DLL before Enter, a click or Cross can commit.
    int[] netPreview;
    int legalNet;
    int[] NetOf(int cmd){return Enumerable.Range(7,6).Select(j=>Cmd(cmd,j)).ToArray();}
    int Anchor{get{return netPreview[0];}}
    bool Blocked{get{return Phase==2&&legalNet<0;}}
    string NetHint(){
        if(Phase!=2)return Msg(-1);
        if(!Blocked)return "Ready at "+Coord(Anchor)+"   •   The star marks the summon square. Blue dots show other possible squares.";
        if(netPreview.Any(p=>state[64+p]!=0))return "Path occupied   •   Move all six tiles onto empty spaces.";
        return "Path disconnected   •   Touch an edge of your own path or Monster Lord.";
    }
    void PreviewNet(int cmd){
        legalNet=cmd;netPreview=NetOf(cmd);
        sel=groups.FindIndex(g=>g.Contains(cmd));choice=groups[sel].IndexOf(cmd);
    }
    int NearestNet(){
        return groups.Where(g=>Cmd(g[0],0)==2).OrderBy(g=>{
            int p=Cmd(g[0],3);
            return Math.Abs(Anchor%19-p%19)+Math.Abs(Anchor/19-p/19);
        }).First()[0];
    }
    void MoveNet(int dx,int dy,int turn){
        int[] x=netPreview.Select(p=>p%19).ToArray(),y=netPreview.Select(p=>p/19).ToArray();
        if(turn!=0){
            int ax=x[0],ay=y[0];
            for(int i=0;i<6;i++){
                int oldX=x[i];x[i]=ax-turn*(y[i]-ay);y[i]=ay+turn*(oldX-ax);
            }
        }
        int nextX=x[0]+dx,nextY=y[0]+dy;
        dx=Math.Max(-x.Min(),Math.Min(18-x.Max(),dx));
        dy=Math.Max(-y.Min(),Math.Min(12-y.Max(),dy));
        if(turn==0&&dx==0&&dy==0){
            // A large net can hit the rim before its centre does. Permit a
            // neighbouring legal pattern there without wrapping across rows.
            if(nextX<0||nextX>=19||nextY<0||nextY>=13||nextX+19*nextY==Anchor)return;
            int edge=groups.FindIndex(g=>Cmd(g[0],3)==nextX+19*nextY);
            if(edge>=0){PreviewNet(groups[edge][0]);ArenaDraw();}
            return;
        }
        for(int i=0;i<6;i++)netPreview[i]=x[i]+dx+19*(y[i]+dy);
        // Same centre tie-break as placements() after rotation.
        netPreview=netPreview.OrderByDescending(p=>netPreview.Count(q=>Math.Abs(p%19-q%19)+Math.Abs(p/19-q/19)==1)).ThenBy(p=>p).ToArray();
        legalNet=-1;
        int n=groups.FindIndex(g=>Cmd(g[0],3)==Anchor);
        if(n>=0){
            sel=n;choice=0;
            foreach(int i in groups[n])if(NetOf(i).All(netPreview.Contains)){PreviewNet(i);break;}
        }
        ArenaDraw();
    }
    void Pattern(int direction){
        if(CPU)return;
        int n=groups.FindIndex(g=>Cmd(g[0],3)==Anchor);
        if(n<0)PreviewNet(NearestNet());
        else if(!Blocked&&groups[n].Count==1&&groups.Count>2){
            int near=groups.Where(g=>g.Count>1||Cmd(g[0],3)>=0&&Cmd(g[0],3)!=Anchor)
                .OrderBy(g=>g.Count>1?0:1)
                .ThenBy(g=>Math.Abs(Anchor%19-Cmd(g[0],3)%19)+Math.Abs(Anchor/19-Cmd(g[0],3)/19)).First()[0];
            PreviewNet(near);
        }else PreviewNet(groups[n][Blocked?0:Wrap(choice+direction,groups[n].Count)]);
        ArenaDraw();
    }
    void BoardClick(int p){
        if(CPU||paused||Phase==0||Phase==6)return;
        if(Phase==2){
            if(p==Anchor){if(!Blocked)Execute(legalNet);return;}
            int n=groups.FindIndex(g=>Cmd(g[0],3)==p);
            if(n>=0){PreviewNet(groups[n][0]);ArenaDraw();}
            else MoveNet(p%19-Anchor%19,p/19-Anchor/19,0);
            return;
        }
        if(Phase==3&&DirectClick(p))return;
        if(Current>=0&&Cmd(Current,3)==p){Execute(Current);return;}
        for(int t=0;t<groups.Count;t++){
            int j=(sel+t)%groups.Count;
            int idx=groups[j].FindIndex(i=>Cmd(i,3)==p);
            if(idx>=0){sel=j;choice=idx;ArenaDraw();return;}
        }
        int group=groups.FindIndex(g=>Cmd(g[0],1)>=0&&Unit(Cmd(g[0],1),2)==p);
        if(group>=0){sel=group;choice=0;ArenaDraw();}
    }
    void ArenaKeys(int keys){
        if(opening!=null){if(keys!=0)CloseOpening();return;}
        if(InShot){if((keys&256)!=0)Volume();else if((keys&3)!=0)EndShot(true);else if((keys&12)!=0)hurry=true;return;}
        if(InStory){StoryKeys(keys);return;}
        if(inspecting){ViewKeys(keys);return;}
        if(home){HomeKeys(keys);return;}
        if(setup&&(library||swapping)&&!soundRoom){
            if((keys&32)!=0)OpenViewer(libraryIDs[browse]);else if((keys&256)!=0)Volume();else if(keys!=0){Cue((keys&2)!=0?3:1);LibraryKeys(keys);}return;
        }
        if(setup&&!soundRoom&&!touring&&(keys&32)!=0){
            OpenViewer(shopOpen?Shelf()[shopCursor]:swapping?libraryIDs[browse]:deck[editSide*15+slot]);return;
        }
        if(!InShot&&(keys&256)!=0){Volume();return;}
        if(dressing){if(keys!=0){Cue((keys&2)!=0?3:1);DressKeys(keys);}return;}
        if(soundRoom){SoundKeys(keys);return;}
        if(setup&&!shopOpen&&!touring&&(keys&16)!=0){OpenSoundRoom();return;}
        if(setup&&keys!=0)Cue((keys&1)!=0?2:(keys&2)!=0?3:1);
        if(shopOpen){ShopKeys(keys);return;}
        if(!setup&&!paused&&Phase!=6&&(keys&16)!=0){SwitchTable();return;}
        if(!setup&&!paused&&Phase!=6&&(keys&32)!=0){ToggleOptions();return;}
        int dx=(keys&16384)!=0?1:(keys&8192)!=0?-1:0,dy=(keys&4096)!=0?1:(keys&2048)!=0?-1:0;
        int shoulder=(keys&512)!=0?-1:(keys&1024)!=0?1:0;
        bool ok=(keys&1)!=0,back=(keys&2)!=0;
        if(touring){TourKeys(dx,dy,shoulder,keys);return;}
        if(setup){
            if(!swapping&&(keys&128)!=0){Campaign();return;}
            if(!swapping&&(keys&8)!=0){OpenTour();return;}
            if(back){if(swapping||overwrite){swapping=overwrite=false;notice="";SetupDraw();}else CloseDuel();return;}
            if(swapping){if(ok)ReplaceDie();else Browse(shoulder!=0?shoulder*15:dx+dy*5);return;}
            if(shoulder!=0)editSide=1-editSide;
            else if((keys&4)!=0)localTwo=!localTwo;
            else if((keys&64)!=0){BeginMatch();return;}
            else if(ok){
                if(setupRow==0){BeginMatch();return;}
                if(setupRow==4){LoadMatch();return;}
                if(setupRow==5){OpenArena();return;}
                if(setupRow==3){Swap();return;}
                if(setupRow==1){School(1);return;}localTwo=!localTwo;
            }else if(dx!=0){
                if(setupRow==1){School(dx);return;}
                if(setupRow==2)localTwo=!localTwo;
                else if(setupRow==3)slot=Wrap(slot+dx,15);
                else{var row=File.Exists(ArenaFile)?new[]{0,4,5}:new[]{0,5};setupRow=row[Wrap(Array.IndexOf(row,setupRow)+dx,row.Length)];}
            }else if(dy!=0){
                if(setupRow==3&&slot+dy*5>=0&&slot+dy*5<15)slot+=dy*5;
                else {setupRow=Wrap((setupRow>=4?0:setupRow)+dy,4);if(setupRow==3)slot=dy>0?0:10;}
            }
            SetupDraw();return;
        }
        if(Phase==6&&!paused){ResultKeys(keys);return;}
        if(paused){
            if((keys&4)!=0&&CanReplay){Replay();return;}
            if(ok){PauseChoice(pausedRow);return;}
            if(back)paused=false;else pausedRow=Wrap(pausedRow+dy,5);confirmLoss=false;notice="";ArenaDraw();return;
        }
        if(!CPU&&Phase==3){
            if(walkAim&&(back||(keys&128)!=0)){walkAim=false;ArenaDraw();return;}
            if((keys&128)!=0){StartWalk();return;}
            if(walkAim&&(dx!=0||dy!=0)){AimWalk(dx,dy);return;}
        }
        if(back&&Phase==2&&!CPU){Execute(state[5]-1);return;}
        if(back||(keys&64)!=0){confirmLoss=false;notice="";paused=true;pausedRow=0;ArenaDraw();return;}
        if(CPU)return;
        if(Phase==2){
            if(ok){if(!Blocked)Execute(legalNet);return;}
            if((keys&4)!=0){Pattern(1);return;}
            if((keys&8)!=0){PreviewNet(state[6]);ArenaDraw();return;}
            MoveNet(dx,dy,shoulder);return;
        }
        if(Phase==0&&shoulder!=0){ChooseFocus(Priority+shoulder);return;}
        if(Phase==3&&shoulder!=0){NextUnit(shoulder);return;}
        if((keys&8)!=0){Execute(Phase==0&&rollScores!=null?recommended[Priority]:state[6]);return;}
        if(Phase==0){
            if(ok){ToggleDie(rollCursor);return;}
            if((keys&4)!=0){ToggleDie(15);return;}
            if(rollCursor==15)rollCursor=dy<0?15-RollCols:0;
            else{int k=rollCursor+dx+dy*RollCols;rollCursor=k<0||k>=15?15:k;}
        }else{
            if(ok){Execute(Current);return;}
            if((keys&4)!=0){Execute(Phase==3?groups[0][0]:state[5]-1);return;}
            if(Phase!=3&&groups[sel].Count==1&&dx+shoulder!=0)dy=dx+shoulder;
            else if(dx!=0||shoulder!=0){CycleTarget(dx+shoulder);return;}
            sel=Wrap(sel+dy,groups.Count);choice=0;
        }
        ArenaDraw();
    }
    void PauseChoice(int i){
        if(i==3){pausedRow=3;CycleFilms();ArenaDraw();return;}
        if(i==4){pausedRow=4;SetFull(!fullView);return;}
        if(rivalMatch&&i!=0){
            if(!exhibition&&i==2&&!confirmLoss){confirmLoss=true;notice="Select again to concede this event.";ArenaDraw();return;}
            if(!exhibition){if(i==1){replay=history.ToArray();if(!SaveTour())return;}else FinishRound(false);}
            ReturnTour();return;
        }
        if(i==1){
            try{SaveMatch();CloseDuel();}catch(Exception e){notice=e.Message;ArenaDraw();}
        }else if(i==2){
            if(Unsaved&&!confirmLoss){confirmLoss=true;pausedRow=2;notice="Select again to leave. This duel has not been saved.";ArenaDraw();return;}
            confirmLoss=false;CloseDuel();
        }else{paused=confirmLoss=false;notice="";ArenaDraw();}
    }
}
