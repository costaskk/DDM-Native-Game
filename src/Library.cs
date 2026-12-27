using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Dice library: a rendered picture and a live attack preview for every die,
// sorted into the supplied original models and the AI-made interpretations.
partial class Studio {
    const string Violet="#BFA2FF";
    // Presentation grouping only. Card.mesh remains the disk-format check.
    static readonly HashSet<int> faithfulModels=new HashSet<int>{
        55,124,125,126,127,138,171,175,176,180,276,334,
        34,36,61,99,178,213,289,290,352,354,356,243,244,245,
        215,216,217,218,219,220,256,257,258
    };
    bool Original(int id){return Carving.ImportedFang(id)||Carving.ImportedKnight(id)||FindCard(id).mesh||faithfulModels.Contains(id);}
    string OriginText(int id){return (Carving.ImportedFang(id)||(Carving.ImportedCurse(id)||Carving.ImportedKnight(id))&&!ShowStand(id))?"IMPORTED 3D":HasStand(id)?(ShowStand(id)?"MOD STANDEE":(Carving.ImportedGate(id)||Carving.ImportedGod(id))?"IMPORTED 3D":"REBUILT 3D"):Original(id)?"ORIGINAL MODEL":"AI INTERPRETATION";}
    string OriginInk(int id){return Original(id)?Gold:Violet;}
    string OriginNote(int id){return Carving.ImportedFang(id)?"Supplied Silver Fang mesh and motion.":ShowStand(id)?"Illustrated tabletop figure from the mod.":Carving.ImportedKnight(id)?(id==118?"Forbidden Memories mesh with native motion.":"Supplied Black Chaos mesh and motion."):Carving.ImportedCurse(id)?(id==34?"Workshop Gaia riding the supplied dragon.":"Supplied Curse of Dragon sculpt."):Carving.ImportedGate(id)?(id==127?"Supplied Gate Guardian mesh and motion.":"From the supplied Gate Guardian mesh."):Carving.ImportedGod(id)?"Supplied 3D mesh with native animation.":id==171?"Dark Magician mesh adapted for Black Chaos.":FindCard(id).mesh?"Supplied with the Workshop files.":id==55||id==334||id==34?"Adapted from a Workshop mesh.":faithfulModels.Contains(id)?"Rebuilt from the supplied artwork.":FindCard(id).r[4]=="Item"?"Item designed by AI from the die's name and effect.":"Designed by AI from the die's name, type and ability.";}
    static bool artLists; // false shows the 3D models, true the card artwork
    // List tile: the live 3D figure, or the artwork when asked for.
    void Pictured(int id,double x,double y,double w,double h,int radius,Panel into=null){
        if(FindCard(id)==null||artLists){if(into==null)Face(id,x,y,w,h,radius);return;}
        if(ShowStand(id)){Pic(into??stage,StandPath(id),x,y,w,h).IsHitTestVisible=false;return;}
        MiniView(into??stage,id,x,y,w,h,radius);
    }
    void OriginChip(int id,double x,double y,bool full=false,Panel into=null){
        string words=full?OriginText(id):Original(id)?"ORIGINAL":"AI";double w=full?Original(id)?128:152:Original(id)?64:26;
        var chip=Box(into??stage,x,y,w,full?24:18,"#EA0A1424",OriginInk(id),full?6:5);chip.IsHitTestVisible=false;chip.ToolTip=OriginNote(id);
        chip.Child=new TextBlock{Text=words,FontFamily=new FontFamily("Segoe UI Semibold"),FontSize=full?12:10,Foreground=B(OriginInk(id)),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
    }
    static string Capital(string s){return char.ToUpper(s[0])+s.Substring(1);}
    // "Feather Gale  •  Dive, wind"
    string AttackText(int id){
        var move=MoveOf(id,false);string own=SignatureOf(id);
        return (own==null?"":own+"     •     ")+Capital(move[0])+",  "+move[1]+(Melee(move[0])?"     •     close":"     •     ranged");
    }
    // A breathing figure that repeats its own attack, with a puff of its element at the blow.
    void LivePreview(int id,double x,double y,double w,double h,bool attack=true,Panel into=null,double face=double.NaN){
        var view=Put(into??stage,new Scene{Width=w,Height=h,ClipToBounds=true,Background=Brushes.Transparent,Cursor=Cursors.SizeWE,ToolTip="Drag to turn the figure"},x,y);double turned=0,grip=0,began=0;
        view.MouseLeftButtonDown+=(s,e)=>{grip=e.GetPosition(view).X;began=turned;view.CaptureMouse();e.Handled=true;};
        view.MouseMove+=(s,e)=>{if(view.IsMouseCaptured)turned=began+(e.GetPosition(view).X-grip)*.8;};
        view.MouseLeftButtonUp+=(s,e)=>{view.ReleaseMouseCapture();e.Handled=true;};
        var from=new Point3D(0,1.63,5);var look=new Vector3D(0,-1.17,-5);
        view.Camera=new OrthographicCamera(from,look,YAxis,Math.Max(1.72,1.42*w/h));
        var scene=Lit();scene.Children.Add(Node(Plinth(editSide),0,-.17,0,.92));
        Action<double,double> live;var body=Living(id,out live);double aim=double.IsNaN(face)?(id==35||id==351?20:-30):face;var spin=new AxisAngleRotation3D(YAxis,aim);
        body.Transform=new RotateTransform3D(spin);scene.Children.Add(body);
        var ink=elements[MoveOf(id,false)[1]];var sparks=new Swarm(false,ink[0],ink[1]);var r=new Random(id);
        const double cycle=4.6,blow=3.05;
        if(attack){
            double a=spin.Angle*Math.PI/180;var ahead=new Vector3D(Math.Sin(a),0,Math.Cos(a));var at=new Point3D(0,.56,0)+ahead*.52;
            sparks.Add(new Mote{born=blow-.02,life=.34,at=at,from=.10,to=.52,sprite=3,tint=0});sparks.Add(new Mote{born=blow-.05,life=.24,at=at,from=.42,to=.08,sprite=2,tint=1});
            for(int i=0;i<26;i++){var v=Spread(r);sparks.Add(new Mote{born=blow+.03*r.NextDouble(),life=.35+.45*r.NextDouble(),at=at,speed=(v+ahead*.9)*(.5+1.1*r.NextDouble()),drag=2.6,fall=.5,from=.026+.02*r.NextDouble(),to=.006,stretch=2.6,sprite=1,tint=i%2});}
            sparks.Seal();sparks.Update(-1,from,look);scene.Children.Add(sparks.model);
        }
        var clock=System.Diagnostics.Stopwatch.StartNew();
        Action<double> show=t=>{
            double q=t%cycle,wind=Smooth((q-2.35)/.45)*(1-Smooth((q-2.93)/.09)),strike=Smooth((q-2.94)/.14)*(1-Smooth((q-3.38)/.5));
            if(live!=null)live(t,attack?strike-wind:0);
            if(attack)sparks.Update(Math.Abs(turned)>25?-1:q,from,look);
            spin.Angle=aim+turned+7*Math.Sin(t*.8);
        };
        if(testing){show(blow+.09);view.Set(scene);return;}
        EventHandler frame=(s,e)=>{if(!InShot)show(clock.Elapsed.TotalSeconds);};
        view.Loaded+=(s,e)=>CompositionTarget.Rendering+=frame;view.Unloaded+=(s,e)=>CompositionTarget.Rendering-=frame;
        view.Set(scene);
    }
    void PlayAttack(int id,int keys=4){
        films.Clear();
        films.Enqueue(new Film{a=id,b=id==82?203:82,side=0,loss=20,summon=(keys&1)!=0,death=(keys&8)!=0,title=FigureName(id)+((keys&9)!=0?"":"   •   Attack preview")});
        NextShot();
    }
    // Library state. The same screen browses the collection and replaces a die in a pool.
    bool library;int source,kindPick,levelPick,sortPick;string hunt="";TextBox huntBox;
    static readonly string[] kinds={"All types","Dragon","Spellcaster","Undead","Beast","Warrior","Divine","Item"};
    static readonly string[] sorts={"Number","Name","Level","Attack"};
    static bool Typing{get{return Keyboard.FocusedElement is TextBox;}}
    const int Shelfful=18;
    int[] Shown(){
        IEnumerable<int> q=Enumerable.Range(0,libraryIDs.Length);
        q=q.Where(i=>{
            int id=libraryIDs[i];var c=FindCard(id);
            return (source==0||(source==3?id>=371:Original(id)==(source==1)))&&(kindPick==0||c.r[4]==kinds[kindPick])&&(levelPick==0||c.r[3]==levelPick.ToString())
                &&(hunt==""||c.name.IndexOf(hunt,StringComparison.OrdinalIgnoreCase)>=0||id.ToString("000")==hunt||id.ToString()==hunt);
        });
        if(sortPick==1)q=q.OrderBy(i=>FindCard(libraryIDs[i]).name,StringComparer.OrdinalIgnoreCase);
        if(sortPick==2)q=q.OrderBy(i=>int.Parse(FindCard(libraryIDs[i]).r[3])).ThenBy(i=>i);
        if(sortPick==3)q=q.OrderByDescending(i=>AttackOf(FindCard(libraryIDs[i]))).ThenBy(i=>i);
        return q.ToArray();
    }
    static int AttackOf(Card c){
        var m=System.Text.RegularExpressions.Regex.Match(c.Stats,@"(\d+)\s*ATK");return m.Success?int.Parse(m.Groups[1].Value):-1;
    }
    void OpenLibrary(){library=true;swapping=false;browse=Math.Max(0,Math.Min(browse,libraryIDs.Length-1));LibraryDraw();}
    void CloseLibrary(){library=swapping=false;hunt="";SetupDraw();}
    // Keep the cursor on something visible after a filter changes.
    void Refilter(){var list=Shown();if(list.Length>0&&!list.Contains(browse))browse=list[0];LibraryDraw();}
    void LibraryDraw(){
        Score(3);stage.Children.Clear();Backdrop(stage,1010,300);
        int side=editSide,offset=side*15;var list=Shown();int at=Array.IndexOf(list,browse);
        Text(stage,swapping?"D I C E    P O O L    /    "+Player(side).ToUpper():"D I C E    L I B R A R Y",42,24,14,Teal,0,true);
        Text(stage,swapping?"Choose a replacement":"Every die and its model",40,47,34,White,0,true,"Georgia");
        Button(stage,"‹   Back",1106,36,132,45,CloseLibrary);
        int originals=libraryIDs.Count(Original);
        string[] tabs={"All dice   "+libraryIDs.Length,"Original   "+originals,"AI   "+(libraryIDs.Length-originals),"Workshop   29"};int[] wide3={137,157,122,163};
        for(int i=0,x=42;i<4;x+=wide3[i]+8,i++){int t=i;Button(stage,tabs[i],x,106,wide3[i],40,()=>{source=t;Refilter();},source==i);}
        // Search box
        Box(stage,662,106,168,40,"#D60A1524","#394962",7);
        huntBox=Put(stage,new TextBox{Width=140,Height=26,Text=hunt,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=B(White),CaretBrush=B(Teal),FontFamily=new FontFamily("Segoe UI"),FontSize=15},676,114);
        huntBox.ToolTip="Search by name or number";
        var tip=Text(stage,hunt==""?"Search…":"",680,116,15,Muted);tip.IsHitTestVisible=false;
        huntBox.GotKeyboardFocus+=(s,e)=>tip.Visibility=Visibility.Hidden;
        var box=huntBox;Action look=()=>{if(box.Text.Trim()!=hunt){hunt=box.Text.Trim();Refilter();}else tip.Visibility=Visibility.Visible;};
        box.KeyDown+=(s,e)=>{if(e.Key==Key.Enter||e.Key==Key.Escape){e.Handled=true;if(e.Key==Key.Escape)box.Text="";Keyboard.ClearFocus();Focus();look();}};
        Button(stage,kinds[kindPick]+"   ▾",42,156,146,34,()=>{kindPick=Wrap(kindPick+1,kinds.Length);Refilter();},kindPick>0).ToolTip="Type   •   V";
        for(int i=0;i<5;i++){int t=i;Button(stage,i==0?"Any level":i.ToString(),i==0?196:292+(i-1)*42,156,i==0?90:36,34,()=>{levelPick=t;Refilter();},levelPick==i);}
        Button(stage,"Sort   "+sorts[sortPick],468,156,142,34,()=>{sortPick=Wrap(sortPick+1,sorts.Length);Refilter();});
        Button(stage,artLists?"Showing artwork":"Showing models",618,156,212,34,()=>{artLists=!artLists;SaveLook();LibraryDraw();},!artLists).ToolTip="Switch every list between the 3D models and the card artwork";
        if(list.Length==0){Center("No dice match these filters.",42,360,788,20,Muted);Button(stage,"Clear filters",350,404,170,42,()=>{source=kindPick=levelPick=0;hunt="";Refilter();},true);}
        int page=Math.Max(0,at)/Shelfful,pages=Math.Max(1,(list.Length+Shelfful-1)/Shelfful);
        for(int i=0;i<Shelfful&&page*Shelfful+i<list.Length;i++){
            int idx=list[page*Shelfful+i],id=libraryIDs[idx];var c=FindCard(id);int x=42+i%6*133,y=202+i/6*151;bool on=idx==browse;
            Card3(x,y,125,143,on,OriginInk(id));
            Pictured(id,x+4,y+4,117,88,6);
            Box(stage,x+8,y+8,36,19,"#E30C1928",null,4);Text(stage,"LV "+c.r[3],x+12,y+9,11,Gold,0,true);
            OriginChip(id,x+8,y+71);
            var name=Text(stage,c.name,x+8,y+97,12.5,on?Gold:White,110,true);name.Height=36;name.TextTrimming=TextTrimming.CharacterEllipsis;
            var hit=Box(stage,x,y,125,143,"Transparent");hit.Cursor=Cursors.Hand;hit.ToolTip=c.name+"\n"+OriginText(id)+"\n"+NativeText[id];
            hit.MouseLeftButtonUp+=(s,e)=>{if(browse==idx){if(swapping)ReplaceDie();else OpenViewer(id);}else{browse=idx;LibraryDraw();}};
        }
        Button(stage,"‹",42,660,48,38,()=>Browse(-15));Button(stage,"›",782,660,48,38,()=>Browse(15));
        Center("Page  "+(page+1)+" / "+pages+"      •      "+list.Length+" dice",100,669,672,15,Gold);
        if(list.Length>0)LibraryDetail(libraryIDs[browse]);
        Glyph(stage,"X",42,716,swapping?"Replace":"Inspect");Glyph(stage,"O",170,716,"Back");Glyph(stage,"S",270,716,"Attack");
        Text(stage,"Q / E  Page    D  Models    V  Type    C  Level    F  Inspect",372,719,13.5,Muted,458).TextAlignment=TextAlignment.Right;
    }
    void LibraryDetail(int id){
        var c=FindCard(id);
        Plate2(850,104,388,594);
        Text(stage,"#"+id.ToString("000")+"    /    LV "+c.r[3]+"    "+c.r[4].ToUpper(),872,120,13,Gold,0,true);OriginChip(id,1086-(Original(id)?0:24),116,true);
        var title=Fit(stage,c.name,870,143,c.name.Length>24?20:25,White,350);title.FontFamily=new FontFamily("Georgia");
        Box(stage,868,184,352,222,"#8C0A1526","#33506A",9);LivePreview(id,869,185,350,220);InspectButton(id,1052,274);
        Text(stage,"LIVE ATTACK",880,192,10.5,Teal,0,true).Opacity=.85;DieView(stage,c,874,318,82);
        Face(id,868,416,86,66,6);
        Fit(stage,c.Stats,966,418,16,Teal,256);
        Fit(stage,AttackText(id).Replace("     •     ","  •  "),966,445,12,elements[MoveOf(id,false)[1]][1],256);
        Fit(stage,OriginNote(id),966,465,11.5,Muted,256,false).ToolTip=NameNote(id);
        AbilityText(stage,NativeText[id],868,494,14.5,352,60);
        var faces=c.r[10].Split(',');
        for(int i=0;i<6;i++){
            string f=faces[i];int j=Array.FindIndex(NativeCrests,n=>f.StartsWith(n,StringComparison.OrdinalIgnoreCase)),x=866+59*i;
            Box(stage,x,560,56,38,"#7A0A1526","#2C435C",6);
            CrestAmount(stage,c,f,x,564);
        }
        Button(stage,"▶   Attack",868,608,112,38,()=>PlayAttack(id));Button(stage,"Summon",988,608,112,38,()=>PlayAttack(id,1));Button(stage,"Defeat",1108,608,112,38,()=>PlayAttack(id,8));
        if(swapping)Button(stage,"Use this die",868,652,352,38,ReplaceDie,true,true);
        else Button(stage,"Inspect the figure     ·     F",868,652,352,38,()=>OpenViewer(id),true,true);
    }
    void LibraryKeys(int keys){
        if((keys&2)!=0){CloseLibrary();return;}
        if((keys&4)!=0){PlayAttack(libraryIDs[browse]);return;}
        if((keys&1)!=0){if(swapping)ReplaceDie();else OpenViewer(libraryIDs[browse]);return;}
        if((keys&8)!=0){source=Wrap(source+1,4);Refilter();return;}
        if((keys&16)!=0){kindPick=Wrap(kindPick+1,kinds.Length);Refilter();return;}
        if((keys&128)!=0){levelPick=Wrap(levelPick+1,5);Refilter();return;}
        int dx=(keys&16384)!=0?1:(keys&8192)!=0?-1:0,dy=(keys&4096)!=0?1:(keys&2048)!=0?-1:0,shoulder=(keys&512)!=0?-1:(keys&1024)!=0?1:0;
        Browse(shoulder!=0?shoulder*15:dx+dy*6);
    }
    // Cards and panels share one look.
    void Card3(double x,double y,double w,double h,bool on,string ink=null){
        var b=Box(stage,x,y,w,h,"#132337",on?Gold:"#34506C",9);b.BorderThickness=new Thickness(on?2:1);
        b.Background=new LinearGradientBrush(Col(on?"#2C5468":"#1A2E47"),Col(on?"#17323F":"#0F1C2F"),90);
    }
    void Plate2(double x,double y,double w,double h){
        var b=Box(stage,x,y,w,h,"#0B1829","#3E5A78",12);b.Background=new LinearGradientBrush(Col("#F0142740"),Col("#F00A1525"),90);
        Line(stage,x+14,y+1.5,x+w-14,y+1.5,"#5594B8D0",1);
    }
    const string LookFile="Saves/Look.txt";
    void LoadLook(){
        if(testing)return;
        try{
            if(!File.Exists(LookFile))return;
            foreach(var line in File.ReadAllLines(LookFile)){var q=line.Split('=');if(q.Length!=2)continue;bool on=q[1]=="1";if(q[0]=="standees")foreach(int s in standIds)if(q[1].Split(',').Contains(s.ToString()))standPrefs.Add(s);if(q[0]=="artwork")artLists=on;if(q[0]=="fullboard")fullView=on;if(q[0]=="sharpcpu")sharpCpu=on;if(q[0]=="anime")anime=on;int pick;if(q[0]=="voices"&&int.TryParse(q[1],out pick)&&pick>=0&&pick<3)callMode=pick;if(q[0]=="language"&&int.TryParse(q[1],out pick)&&pick>=0&&pick<4)speechLanguage=pick;}
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void SaveLook(){
        if(testing)return;
        try{Directory.CreateDirectory("Saves");File.WriteAllLines(LookFile,new[]{"standees="+string.Join(",",standPrefs.OrderBy(s=>s)),"artwork="+(artLists?1:0),"fullboard="+(fullView?1:0),"fullscreen="+(wholeScreen?1:0),"sharpcpu="+(sharpCpu?1:0),"anime="+(anime?1:0),"voices="+callMode,"language="+speechLanguage});}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
}
