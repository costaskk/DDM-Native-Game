using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

partial class Studio {
    // Previews share the same model, camera conventions and film player as a duel.
    bool inspecting;
    int printGuest,displayIndex;
    double displayYaw,displayScale;
    Model3DGroup displayBody;
    void InspectButton(int id,int x,int y){
        var area=Box(stage,x,y,168,132,"Transparent");
        area.Cursor=Cursors.Hand;area.ToolTip="Inspect figure   •   F / Touch pad";
        area.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;OpenViewer(id);};
        var key=Box(stage,x+116,y+104,49,26,"#E1101B2A","#54707F",6);
        key.IsHitTestVisible=false;
        Text(stage,"3D · F",x+123,y+108,12,Teal,42,true).IsHitTestVisible=false;
    }
    void OpenViewer(int id){
        displayIndex=Array.IndexOf(libraryIDs,id);
        inspecting=true;FrameFigure(id);ViewerDraw();
    }
    void FrameFigure(int id){
        displayYaw=ShowStand(id)?-9:id==35?21:id==351?18:-24;
        displayScale=id==35||id==351?1.14:1;
    }
    void ViewKeys(int keys){
        if((keys&16)!=0&&HasStand(libraryIDs[displayIndex])){
            int target=libraryIDs[displayIndex];if(!standPrefs.Remove(target))standPrefs.Add(target);FrameFigure(libraryIDs[displayIndex]);SaveLook();ViewerDraw();return;
        }
        if((keys&16)!=0&&libraryIDs[displayIndex]>=371){
            printGuest=printGuest==libraryIDs[displayIndex]?0:libraryIDs[displayIndex];ViewerDraw();return;
        }
        if((keys&128)!=0){
            speechLanguage=speechLanguage==2?1:2;
            if(callMode==2)callMode=0;
            Hush();SaveLook();ViewerDraw();return;
        }
        if((keys&256)!=0){Volume();return;}
        if((keys&(2|32))!=0){
            displayBody=null;inspecting=false;
            if(home)HomeDraw();else if(library||swapping){browse=displayIndex;if(Array.IndexOf(Shown(),browse)<0){source=kindPick=levelPick=0;hunt="";}LibraryDraw();}else if(shopOpen)ShopDraw();else SetupDraw();
            return;
        }
        if((keys&1536)!=0){
            displayIndex=Wrap(displayIndex+((keys&512)!=0?-1:1),libraryIDs.Length);FrameFigure(libraryIDs[displayIndex]);ViewerDraw();return;
        }
        int id=libraryIDs[displayIndex];
        if((keys&13)!=0){
            bool summon=(keys&1)!=0,death=(keys&8)!=0;
            films.Enqueue(new Film{a=id,b=id==82?203:82,side=0,loss=20,summon=summon,death=death,
                title=FigureName(id)+(death||summon?"":"   •   Attack preview")});
            NextShot();return;
        }
        if((keys&8192)!=0)displayYaw-=15;
        if((keys&16384)!=0)displayYaw+=15;
        if((keys&2048)!=0)displayScale=Math.Min(1.45,displayScale+.075);
        if((keys&4096)!=0)displayScale=Math.Max(.65,displayScale-.075);
        ViewPose();
    }
    void ViewPose(){
        displayBody.Transform=FilmTransform(0,.026+.43*(1-displayScale),0,displayScale,displayYaw,0);
    }
    void ViewerDraw(){
        int id=libraryIDs[displayIndex];var card=FindCard(id);
        stage.Children.Clear();Backdrop(stage,841,333);
        Text(stage,"F I G U R E    V I E W E R",51,34,14,Teal,580,true);OriginChip(id,330,31,true);
        if(printGuest!=id){
        Fit(stage,"Nº   "+id.ToString("000")+"     •     LV "+card.r[3]+"     "+card.r[4].ToUpper(),50,85,16,Gold,446);
        Text(stage,card.name,48,119,card.name.Length>24?27:33,White,460,true,"Georgia");
        var art=Box(stage,50,211,415,239,"#172642","#567988",8);
        art.Background=new ImageBrush(Load(card.art+".art.jpg")){Stretch=Stretch.UniformToFill};
        Text(stage,card.Stats,50,464,20,Teal,435,true);
        Fit(stage,"Attack     "+AttackText(id),50,496,15,elements[MoveOf(id,false)[1]][1],446).ToolTip=NameNote(id);
        AbilityText(stage,NativeText[id],50,526,17,446,108);Fit(stage,NameNote(id)+"   ·   "+OriginNote(id),50,642,13,Muted,446,false);
        }
        var call=CallFile(id,true);var shout=CallFile(id);var soundFile=SoundFile(id);
        var available=new System.Collections.Generic.List<string>();
        if(call!=null)available.Add("Summon voice"+(call.Contains("/JA/")?" · JA":call.Contains("/EN/")?" · EN":call.Contains("/EL/")?" · EL":""));
        else if(callMode!=2&&speechLanguage>0)available.Add("No "+speechNames[speechLanguage]+" summon line");
        if(shout!=null)available.Add(shout.Contains("Announcer/")?"Announcer":"Attack voice");
        if(soundFile!=null)available.Add("Attack sound");
        if(available.Count>0)Fit(stage,string.Join("    •    ",available),533,642,14,Teal,645,true);
        Sigil(stage,866,337,274);
        var view=Put(stage,new Scene{Width=690,Height=533,ClipToBounds=true},521,70);
        view.Camera=new OrthographicCamera(new Point3D(0,1.52,5),new Vector3D(0,-1.06,-5),YAxis,1.82);
        var scene=Lit();
        Action<double,double> live;displayBody=Living(id,out live);ViewPose();
        if(live!=null&&!testing){
            var timer=System.Diagnostics.Stopwatch.StartNew();
            EventHandler frame=(s,e)=>{
                // Stand, then show the attack pose every few seconds.
                double t=timer.Elapsed.TotalSeconds,q=t%7;
                if(!InShot&&inspecting)live(t,Smooth((q-5.02)/.14)*(1-Smooth((q-5.5)/.5))-Smooth((q-4.4)/.45)*(1-Smooth((q-5.0)/.09)));
            };
            view.Loaded+=(s,e)=>CompositionTarget.Rendering+=frame;
            view.Unloaded+=(s,e)=>CompositionTarget.Rendering-=frame;
        }
        scene.Children.Add(Node(Plinth(0),0,-.165,0,.91));scene.Children.Add(displayBody);view.Set(scene);
        Text(stage,"ITS DIE",1050,438,11,Gold,140,true).TextAlignment=TextAlignment.Center;DieView(stage,card,1050,450,140);
        if(HasStand(id)){
            Button(stage,ShowStand(id)?"Use 3D model   V":"Use standee   V",504,30,209,43,()=>ViewKeys(16));
            Fit(stage,ShowStand(id)?"TABLETOP   /   MOD STANDEE":"ANIMATED   /   3D",730,44,13,Gold,345);
        }
        if(id>=371){
            bool printed=printGuest==id;
            if(printed){
                Box(stage,46,71,424,594,"#D90B172A","#465C75",9);
                var scan=Box(stage,58,78,400,580,FieldBg);
                scan.Background=new ImageBrush(Load("Prints/"+id+".png")){Stretch=Stretch.Uniform};
            }
            Button(stage,printed?"Show rules   V":"Printed card   V",504,30,205,43,()=>ViewKeys(16));
        }
        Button(stage,"‹   Back",1106,30,125,43,()=>ViewKeys(2));
        Button(stage,"‹",522,307,47,63,()=>ViewKeys(512));
        Button(stage,"›",1167,307,47,63,()=>ViewKeys(1024));
        string spoken=callMode==2?"Off":speechLanguage==0?"Auto":speechNames[speechLanguage];
        Button(stage,"Voice  "+spoken+"   C / L3",524,594,186,43,()=>ViewKeys(128));
        Button(stage,"↶",721,594,63,43,()=>ViewKeys(8192));
        Button(stage,"↷",793,594,63,43,()=>ViewKeys(16384));
        Button(stage,"−",877,594,63,43,()=>ViewKeys(4096));
        Button(stage,"+",949,594,63,43,()=>ViewKeys(2048));
        Line(stage,49,671,1232,671,"#455876");
        Button(stage,"     Summon   ·   Enter",50,690,214,44,()=>ViewKeys(1));Glyph(stage,"X",59,698);
        Button(stage,"      Attack   ·   Space",275,690,214,44,()=>ViewKeys(4));Glyph(stage,"S",284,698);
        Button(stage,"    Defeat   ·   D",500,690,182,44,()=>ViewKeys(8));Glyph(stage,"T",509,698);
        Glyph(stage,"L1",731,698);Glyph(stage,"R1",776,698,"Q / E   Browse");
        Text(stage,"← →   Rotate     ↑ ↓   Zoom",1001,701,16,Muted);
    }
}
