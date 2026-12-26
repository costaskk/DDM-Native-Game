using System;
using System.Linq;
using System.Diagnostics;
using System.Windows.Media.Imaging;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

partial class Studio {
    // All text is imported offline. Rows 236 and 237 keep the two original pages.
    static readonly string[][] script=ReadList("Scenes.tsv");
    enum Chapter { None,Draw,Arrival,Opponent,Round,Credits,Counter,Advance }
    int[] previousDraw;
    Chapter chapter;
    int pageCount,page,featured,received,goldWon;
    bool wonRound,wonCup,titleMatch,creditsPaused;
    bool InStory{get{return chapter!=Chapter.None;}}
    int OpponentId{get{return exhibition?rivalId:Opponent;}}
    readonly Stopwatch chapterTime=new Stopwatch();
    Action<double> animateStory;
    void StopStory(){
        CompositionTarget.Rendering-=StoryFrame;
        chapterTime.Reset();animateStory=null;chapter=Chapter.None;
    }
    void StoryFrame(object sender,EventArgs e){
        if(!IsLoaded||!native){StopStory();return;}
        double t=chapterTime.Elapsed.TotalSeconds;
        if(chapter==Chapter.Draw&&t>=3.8){AdvanceStory();return;}
        if(chapter==Chapter.Advance&&t>=3.8){FinishStory();return;}
        if(chapter==Chapter.Credits&&t>=PageTime){AdvanceStory();return;}
        if(animateStory!=null)animateStory(t);
    }
    void ShowChapter(Chapter next,int n=0){
        if(next==Chapter.Credits&&n==0)castSeed=testing?8201:Environment.TickCount;
        if(next==Chapter.Counter)shopChoice=0;
        StopStory();chapter=next;page=n;creditsPaused=false;
        StoryDraw();
        if(testing){animateStory(next==Chapter.Credits?PageTime*.44:2.7);return;}
        chapterTime.Restart();CompositionTarget.Rendering+=StoryFrame;
    }
    void StoryKeys(int keys){
        if((keys&256)!=0){Volume();return;}
        if(chapter==Chapter.Counter){
            if((keys&2)!=0)CounterChoice(2);
            else if((keys&1)!=0)CounterChoice(shopChoice);
            else if((keys&4)!=0)CounterChoice(0);
            else if((keys&30720)!=0){
                shopChoice=Wrap(shopChoice+((keys&(2048|8192))!=0?-1:1),3);
                CounterDraw();animateStory(testing?2:chapterTime.Elapsed.TotalSeconds);
            }
            return;
        }
        if((keys&2)!=0){
            if(chapter==Chapter.Opponent||chapter==Chapter.Draw){StopStory();briefing=false;TourDraw();}
            else FinishStory();
        }else if((keys&4)!=0&&chapter==Chapter.Credits){
            creditsPaused=!creditsPaused;
            if(creditsPaused)chapterTime.Stop();else chapterTime.Start();
            StoryDraw();animateStory(chapterTime.Elapsed.TotalSeconds);
        }else if((keys&4)!=0&&chapter==Chapter.Opponent){
            StopStory();TourAction();
        }else if((keys&1)!=0)AdvanceStory();
    }
    void AdvanceStory(){
        if(chapter==Chapter.Draw){ShowChapter(Chapter.Opponent);return;}
        if(chapter!=Chapter.Credits&&page+1<pageCount){ShowChapter(chapter,page+1);return;}
        if(chapter==Chapter.Credits&&page<script.Length-3){ShowChapter(chapter,page+1);return;}
        if(chapter==Chapter.Round&&!exhibition&&wonRound&&!titleMatch&&!wonCup){ShowChapter(Chapter.Advance);return;}
        if(chapter==Chapter.Round&&!exhibition&&rollStaff&&wonRound){ShowChapter(Chapter.Credits);return;}
        FinishStory();
    }
    void FinishStory(){
        var old=chapter;
        StopStory();
        if(old==Chapter.Opponent)TourAction();
        else if(old==Chapter.Arrival||shopOpen)ShopDraw();
        else if(old==Chapter.Round&&!exhibition&&kingDue){
            ChallengeKing();
            if(finalChallenge)TourAction();
        }
        else ReturnTour();
    }
    void RecordOutcome(){
        int g=bank;
        titleMatch=finalChallenge;wonCup=bracket.Length==2;
        wonRound=state[4]==0;
        // 080326AE checks first circuit clears before incrementing the
        // four-win counter. A title duel is separate from the event record.
        kingDue=false;rollStaff=wonRound&&titleMatch;
        if(wonRound&&wonCup&&!titleMatch){
            rollStaff=activeCup%6==5&&won[activeCup]==0;
            if(!rollStaff&&won[5]>0&&won[11]>0&&won[17]>0){
                titleCycle=(titleCycle+1)&3;kingDue=titleCycle==0;
            }
        }
        previousDraw=bracket;
        FinishRound(wonRound);
        goldWon=bank-g;received=latestReward;
    }
    void ViewOutcome(){
        if(career&&exhibition){
            wonRound=state[4]==0;wonCup=titleMatch=false;
            ShowChapter(Chapter.Round);
        }else if(career)ShowChapter(Chapter.Round);
        else ReturnTour();
    }
    int FeaturedDie(int foe){
        // Use the rival's own pool. Prefer an actual supplied sculpt, then its strongest monster.
        var pool=exhibition?RivalPool(foe,new Random(foe)):tourDeck.Skip(15).ToArray();
        return pool.Where(i=>FindCard(i).r[4]!="Item").OrderByDescending(i=>
            (FindCard(i).mesh?1000:0)+int.Parse(FindCard(i).r[3])*100+int.Parse(FindCard(i).r[6])).FirstOrDefault();
    }
    // Rebuild the draw on the Workshop circuit plate. Entrants come from the saved round.
    void DrawPairings(){
        stage.Children.Clear();Backdrop(stage,670,387);Score(eventIndex>=18?22:26);
        int n=bracket.Length,half=n/2,player=Array.IndexOf(bracket,0);
        string accent=eventIndex>=12?"#F2ADF4":eventIndex>=6?"#ABCFFF":Gold;
        var left=Put(stage,new Canvas{Width=644,Height=550,ClipToBounds=true},54,125);
        left.Background=new ImageBrush(Load("Court"+Math.Min(eventIndex/6,2)+".png")){
            Stretch=Stretch.Fill,ViewboxUnits=BrushMappingMode.Absolute,Viewbox=new Rect(0,0,384,328)};
        Box(left,0,0,644,550,"#6A04081E",accent,5);
        var reveal=Put(left,new Canvas{Width=644,Height=550},0,0);
        var path=Put(reveal,new Canvas{Width=644,Height=550},0,0);
        double stride=508.0/half;
        for(int side=0;side<2;side++){
            double edge=side==0?63:581,dir=side==0?1:-1;
            double gap=stride;
            for(int count=half;count>1;count/=2){
                double end=edge+dir*73;
                for(int j=0;j<count;j+=2){
                    double y=21+(j+.5)*gap;
                    Line(path,edge,y,end,y,"#DBCDD9E8",3);Line(path,end,y,end,y+gap,"#DBCDD9E8",3);
                    Line(path,end,y+gap,edge,y+gap,"#DBCDD9E8",3);
                }
                gap*=2;edge=end;
            }
            Line(path,edge,275,322,275,accent,4);
        }
        var frames=new System.Collections.Generic.List<Border>();
        for(int i=0;i<n;i++){
            int id=bracket[i];bool you=i==player,foe=i==(player^1);
            double x=i<half?12:575,y=21+(i%half+.5)*stride-27;
            var frame=Box(reveal,x,y,55,55,"#122137",you?Teal:foe?Gold:"#8499B1",5);
            frame.BorderThickness=new Thickness(you||foe?3:1);
            if(id==0)frame.Child=new System.Windows.Controls.TextBlock{Text="YOU",FontSize=14,
                VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center,
                FontWeight=FontWeights.Bold,Foreground=B(Teal)};
            else frame.Background=new ImageBrush(Load("Rivals/"+id+".png"));
            frames.Add(frame);
            if(you||foe)Line(path,x+27,y+27,x+(i<half?124:-68),y+27,you?Teal:Gold,5);
        }
        Text(stage,seriesNames[eventIndex/6].ToUpper()+"    /    "+RoundName.ToUpper(),56,46,16,accent,550,true);
        Fit(stage,eventsList[eventIndex][0],53,68,31,White,1121);
        var intro=Put(stage,new Canvas{Width=480,Height=440},752,177);
        Text(intro,"Y O U R    O P P O N E N T",0,6,16,accent,420,true);
        var frameRival=Box(intro,1,63,134,134,"#14273D",accent,6);
        frameRival.Background=new ImageBrush(Load("Rivals/"+Opponent+".png"));
        Fit(intro,RivalName(Opponent),153,82,28,White,314);
        Text(intro,"Azure    /    "+RoundName,155,140,17,Teal,293,true);
        Line(intro,0,230,450,230,"#6B8091");
        Text(intro,quotes[Opponent-1][8],0,257,17,Muted,455);
        Button(stage,"Continue",752,617,226,53,AdvanceStory,true,true);
        Button(stage,"Back",995,617,131,53,()=>StoryKeys(2));
        Glyph(stage,"X",757,694,"Continue");Glyph(stage,"O",938,694,"Back");
        var shift=new TranslateTransform();intro.RenderTransform=shift;
        animateStory=t=>{
            double introTime=Smooth((t-.58)/.46);intro.Opacity=introTime;shift.X=32*(1-introTime);
            path.Opacity=Smooth((t-.23)/.48);
            for(int i=0;i<n;i++)frames[i].Opacity=Smooth((t-.44*i/n)/.24);
            double beat=3+1.6*Math.Sin(t*5);
            frames[player].BorderThickness=frames[player^1].BorderThickness=new Thickness(beat);
            left.Opacity=.32+.68*Smooth(t/.31);
        };
        animateStory(0);
    }
    const double StoryRate=59.7275;
    static readonly int[][] staffCues=ReadList("Staff.tsv").Select(row=>row.Select(int.Parse).ToArray()).ToArray();
    int castSeed,shopChoice;
    bool rollStaff,kingDue;
    double PageTime{get{return (staffCues[page][1]+staffCues[page][2])/StoryRate;}}
    void ScenePlate(string path,double opacity){
        var art=Pic(stage,path,0,0,1280,760);
        art.Stretch=Stretch.UniformToFill;art.Opacity=opacity;
    }
    Action<double> Speaker(bool king,int length){
        string prefix=king?"King":"Grandpa";
        var poses=Enumerable.Range(0,4).Select(i=>Load(prefix+i+".png")).ToArray();
        var portrait=Pic(stage,prefix+"0.png",king?410:383,65,876,584);
        var slide=new TranslateTransform();portrait.RenderTransform=slide;
        if(king){
            var mask=new LinearGradientBrush(Colors.Transparent,Colors.White,0);
            mask.GradientStops[1].Offset=.33;portrait.OpacityMask=mask;
        }
        RenderOptions.SetBitmapScalingMode(portrait,BitmapScalingMode.NearestNeighbor);
        int last=0;
        return t=>{
            double start=Smooth(t/.48);
            int f=(int)(t*StoryRate);
            int pose=((f+43)%193<9?1:0)+(f>26&&f<28+length*2&&((f/6)%3==1)?2:0);
            if(last!=pose){portrait.Source=poses[pose];last=pose;}
            slide.X=(1-start)*90;
            portrait.Opacity=start;
        };
    }
    void CounterChoice(int choice){
        StopStory();ShopTab(choice==0?1:choice==1?3:0);
    }
    void CounterDraw(){
        Score(18);stage.Children.Clear();Backdrop(stage,820,320);ScenePlate("Counter.png",.69);
        var speak=Speaker(false,25);
        var shadow=Box(stage,0,0,1280,760,"Transparent");
        shadow.Background=new LinearGradientBrush(Col("#FF071124"),Col("#00071124"),0);
        Box(stage,0,649,1280,111,"#EF081123");
        Line(stage,0,649,1280,649,Gold);
        Text(stage,"D O M I N O    /    D I C E    S H O P",68,89,16,Gold,520,true);
        Text(stage,"Grandpa",65,148,52,White,511,true,"Georgia");
        Text(stage,"“Yes? What would you like?”",68,235,29,White,540,true,"Georgia");
        Text(stage,bank.ToString("N0")+" G     /     Shop tier "+Tier,69,298,19,Teal,448,true);
        string[] labels={"Buy dice","Sell dice","Exit"};
        for(int i=0;i<3;i++){
            int choice=i;
            Button(stage,labels[i],68,367+70*i,309,54,()=>CounterChoice(choice),i==shopChoice,i==shopChoice);
        }
        Glyph(stage,"X",68,691,"Select");Glyph(stage,"O",226,691,"Exit");
        animateStory=speak;animateStory(0);
    }
    void StaffDraw(){
        Score(30);stage.Children.Clear();Backdrop(stage,913,300);ScenePlate("Credits.png",.13);
        var cue=staffCues[page];
        var random=new Random(castSeed+page);
        int direction=cue[3]>3?random.Next(4):cue[3];
        int[] pair={cue[4],cue[5]};
        if(pair[0]==0){
            var pool=libraryIDs.Where(i=>i<=124&&FindCard(i).r[4]!="Item").ToArray();
            pair[0]=pool[random.Next(pool.Length)];
            do{pair[1]=pool[random.Next(pool.Length)];}while(pair[0]==pair[1]);
        }
        Text(stage,"O R I G I N A L    G A M E    /    C R E D I T S",65,59,16,Gold,720,true);
        Fit(stage,(page+1).ToString("00")+"    /    12",1010,56,17,Muted,200).TextAlignment=TextAlignment.Right;
        Line(stage,64,103,1216,103,"#807A9EB5");
        var clip=Put(stage,new Canvas{Width=1152,Height=535,ClipToBounds=true},64,106);
        var panel=Put(clip,new Canvas{Width=508,Height=530},0,0);
        var slide=new TranslateTransform();panel.RenderTransform=slide;
        var lines=script[2+page].Skip(1).ToArray();
        int y=265-25*lines.Length;
        foreach(string role in lines){
            bool label=role.StartsWith("*");
            Text(panel,role.TrimStart('*'),0,y,label?21:30,label?Gold:White,492,true,label?"Segoe UI":"Georgia");
            y+=50;
        }
        Sigil(clip,823,256,217);
        var view=Put(clip,new Scene{Width=695,Height=435,IsHitTestVisible=false},463,34);
        view.Camera=new OrthographicCamera(new Point3D(0,1.56,5),new Vector3D(0,-1.13,-5),YAxis,2.52);
        var scene=Lit();
        var actors=new Action<double,double>[2];
        for(int i=0;i<2;i++){
            int id=pair[i],s=i==0?-1:1;
            Action<double,double> moving;var body=Living(id,out moving);
            scene.Children.Add(Node(Plinth(i),.58*s,-.136,0,.76));scene.Children.Add(body);
            Fit(clip,FindCard(id).name,502+315*i,468,17,White,296).TextAlignment=TextAlignment.Center;
            actors[i]=(t,p)=>{
                double strike=Math.Pow(Math.Max(0,Math.Sin((p-(s<0?.21:.50))*Math.PI*4)),3);
                if(p<(s<0?.21:.50)||p>(s<0?.46:.75))strike=0;
                if(moving!=null)moving(t,strike);
                body.Transform=FilmTransform(s*(.58-.206*strike),.024+.018*Math.Sin(3*t+s)+.06*strike,0,.88,
                    -s*(41+14*Math.Sin(t*1.6)+23*strike),-9*strike);
            };
        }
        view.Set(scene);
        Line(stage,64,648,1216,648,"#557A9EB5");
        var track=Box(stage,64,647,1152,3,Gold);
        Button(stage,page==11?"Finish":"Next",64,674,190,49,AdvanceStory,true,true);
        Button(stage,"Skip",268,674,130,49,()=>StoryKeys(2));
        Button(stage,creditsPaused?"Resume":"Pause",412,674,163,49,()=>StoryKeys(4));
        Glyph(stage,"X",716,684,"Enter");Glyph(stage,"O",842,684,"Skip");Glyph(stage,"S",968,684,creditsPaused?"Resume":"Pause");
        animateStory=t=>{
            double f=t*StoryRate,hold=cue[1]+(page==11?cue[2]:0);
            double distance=Math.Min(f,hold-f);
            double a=Math.Sin(Math.PI*.5*Math.Max(0,Math.Min(1,distance/32)));
            double sign=direction<2?1:-1;
            slide.Y=direction%2==0?sign*(1-a)*470:0;
            slide.X=direction%2!=0?sign*(1-a)*500:0;
            panel.Opacity=a;
            clip.Opacity=Smooth(Math.Min(f,PageTime*StoryRate-f)/21);
            track.Width=1152*Math.Min(1,t/PageTime);
            foreach(var actor in actors)actor(t,t/PageTime);
        };
        animateStory(0);
    }
    void AdvanceDraw(){
        pageCount=1;
        stage.Children.Clear();Backdrop(stage,800,285);
        ScenePlate("Court"+Math.Min(eventIndex/6,2)+".png",.17);
        Text(stage,"T O U R N A M E N T    /    "+eventsList[eventIndex][0].ToUpper(),64,44,16,Gold,1100,true);
        Fit(stage,RoundName+" draw",62,76,37,White,1030);
        Line(stage,64,139,1216,139,"#697993");
        var motion=new System.Collections.Generic.List<Action<double>>();
        int n=bracket.Length;
        for(int i=0;i<n;i++){
            int side=i<n/2?1:-1;
            double x=side==1?65:1145,y=146+(i%(n/2)+.5)*488/(n/2),end=x+side*202;
            int id=bracket[i],index=i;
            bool focus=id==0||id==Opponent;
            string accent=id==0?Teal:id==Opponent?Gold:Muted;
            Line(stage,x+31,y-27,x+31+side*96,y-27,Muted,1.4);
            Line(stage,x+31,y+27,x+31+side*96,y+27,Muted,1.4);
            Line(stage,x+31+side*96,y-27,x+31+side*96,y+27,Muted,1.4);
            Line(stage,x+31+side*96,y,end+31,y,accent,2);
            for(int j=0;j<2;j++){
                int old=previousDraw[2*i+j];
                var frame=Box(stage,x+7,y-50+54*j,47,47,"#0E1E36",old==id?accent:Muted,5);
                if(old==0)Center("YOU",(int)x+7,(int)y-36+54*j,47,12,Teal);
                else frame.Background=new ImageBrush(Load("Rivals/"+old+".png"));
                if(old!=id)motion.Add(t=>frame.Opacity=1-.78*Smooth((t-.3)/.32));
            }
            var face=Box(stage,end,y-31,62,62,"#0E1E36",accent,6);
            face.BorderThickness=new Thickness(focus?3:1.5);
            if(id!=0)face.Background=new ImageBrush(Load("Rivals/"+id+".png"));
            else face.Child=new TextBlock{Text="YOU",HorizontalAlignment=HorizontalAlignment.Center,
                VerticalAlignment=VerticalAlignment.Center,Foreground=B(Teal),FontWeight=FontWeights.Bold};
            var label=Fit(stage,id==0?"Azure":RivalName(id),side==1?344:683,y-13,19,focus?accent:White,253);
            label.TextAlignment=side==1?TextAlignment.Left:TextAlignment.Right;
            var move=new TranslateTransform();face.RenderTransform=move;
            motion.Add(t=>{
                double f=Smooth((t-.37-.09*index)/.62);
                move.X=side*98*(f-1);face.Opacity=f;label.Opacity=f*f;
            });
        }
        Line(stage,640,173,640,602,"#717F95");
        Line(stage,64,644,1216,644,"#697993");
        Button(stage,"Continue",64,674,212,51,FinishStory,true,true);
        Fit(stage,"Your next rival    /    "+RivalName(Opponent),322,685,20,Gold,809);
        animateStory=t=>{foreach(var frame in motion)frame(t);};
    }
    // Workshop championship OBJ set 6, actor 13. Poses 1..6 share an
    // eight-tick clock, with four or five cells according to the strip.
    Action<double> Celebration(Canvas panel,string note){
        var banner=Pic(panel,"Winner.png",-17,-23,630,252);
        RenderOptions.SetBitmapScalingMode(banner,BitmapScalingMode.NearestNeighbor);
        var lift=new TranslateTransform();banner.RenderTransform=lift;
        Line(panel,0,238,551,238,"#A6DAB677");
        Text(panel,"YOU’VE WON",0,264,16,Gold,245,true);
        Text(panel,"HOLDINGS",289,264,16,Muted,240,true);
        var gold=Text(panel,"",0,290,36,White,271,true,"Georgia");
        var balance=Text(panel,"",289,290,36,White,273,true,"Georgia");
        Text(panel,note.Substring(note.IndexOf("Shop tier")),0,373,18,Muted,562);
        var src=Load("Confetti.png");
        var clips=Enumerable.Range(0,6).Select(r=>Enumerable.Range(0,5-r%2).Select(k=>
            new CroppedBitmap(src,new Int32Rect(16*k,r*8,16,8))).ToArray()).ToArray();
        var strips=new System.Collections.Generic.List<Action<double>>();
        var rng=new Random(cupSeed);
        for(int i=0;i<16;i++){
            var frames=clips[i%6];
            double delay=i*8,x=28+i*76,sway=rng.Next(20,63),phase=rng.NextDouble()*6.28;
            var slip=Put(stage,new Image{Width=64,Height=32,IsHitTestVisible=false},0,0);
            RenderOptions.SetBitmapScalingMode(slip,BitmapScalingMode.NearestNeighbor);
            var move=new TranslateTransform();slip.RenderTransform=move;
            strips.Add(t=>{
                double age=(t*StoryRate-delay)%166;
                if(age<0){slip.Opacity=0;return;}
                slip.Source=frames[(int)(age/8)%frames.Length];
                slip.Opacity=.94*(1-Smooth((age-129)/37));
                move.X=x+Math.Sin(age*.049+phase)*sway;
                move.Y=28+age*3.59;
            });
        }
        int last=-1;
        return t=>{
            double start=Smooth(t/.56);lift.Y=-84*(1-start);banner.Opacity=start;
            int paid=(int)Math.Round(goldWon*Smooth((t-.42)/.88));
            if(paid!=last){
                gold.Text=paid.ToString("N0")+" G";balance.Text=(bank-goldWon+paid).ToString("N0")+" G";last=paid;
            }
            foreach(var run in strips)run(t);
        };
    }
    void StoryDraw(){
        if(chapter==Chapter.Advance){AdvanceDraw();return;}
        if(chapter==Chapter.Credits){StaffDraw();return;}
        if(chapter==Chapter.Counter){CounterDraw();return;}
        if(chapter==Chapter.Draw){DrawPairings();return;}
        stage.Children.Clear();
        bool arrival=chapter==Chapter.Arrival,pre=chapter==Chapter.Opponent;
        bool title=pre?finalChallenge&&!exhibition:titleMatch;
        int foe=pre?OpponentId:rivalId;
        pageCount=1;
        string header="",name="",line="",note="",next="Continue";
        bool portrait=false;
        if(arrival){
            Score(2);featured=lineup[0];header="C A M P A I G N    /    D O M I N O";
            name="Your first dice pool";
            line="Fifteen dice. Three hearts. Build a path to the opposing Monster Lord and strike before your rival reaches yours.";
            note="Your starter collection includes 200 G. Visit Grandpa’s Shop or take your team into the Lunch Selects Cup.";
            next="Open dice pool";
        }else if(pre){
            Score(exhibition?16:title?21:26);
            featured=FeaturedDie(foe);portrait=true;
            name=RivalName(foe);
            header=exhibition?"R I V A L   /   E X H I B I T I O N":title?(champion?"T I T L E    D E F E N S E":"K I N G    O F    G A M E S"):eventsList[eventIndex][0].ToUpper()+"    /    "+RoundName.ToUpper();
            var row=quotes[foe-1];
            var speech=title?script[testing?(champion?1:0):(cupSeed&1)].Skip(1).ToArray():row[(exhibition?4:0)+((rivalWins[foe]+rivalLosses[foe])%2)].Split('|');
            pageCount=speech.Length;line=(page==0?"“":"")+speech[page]+(page==pageCount-1?"”":"");
            note=title?"The three worlds    /    "+(page+1)+" of 2":row[8];
            next=page+1<pageCount?"Continue":"Begin duel";
            if(!title&&pageCount>1)note=(page+1)+" / "+pageCount+"    "+note;
        }else{
            Score(wonRound?(title?30:22):20);
            header=title?"K I N G    O F    G A M E S":eventsList[eventIndex][0].ToUpper();
            if(exhibition){
                header="R I V A L    /    E X H I B I T I O N";
                featured=FeaturedDie(foe);portrait=true;name=RivalName(foe);
                var speech=quotes[foe-1][wonRound?6:7].Split('|');
                pageCount=speech.Length;line=(page==0?"“":"")+speech[page]+(page==pageCount-1?"”":"");
                note=(wonRound?"Victory":"Defeat")+"    /    Exhibition results leave your campaign unchanged.";
            }else if(wonRound){
                featured=received>0?received:lineup[0];
                name=title?"King of Games":wonCup?"Tournament champion":"Round won";
                line=(received>0?"You received "+FindCard(received).name+". ":"")+(goldWon>0?"You’ve won "+goldWon.ToString("N0")+" G!":title?"You hold the title of Yu-Gi-Oh!":"You advance to the next round.");
                note="Holdings    "+bank.ToString("N0")+" G     /     Shop tier "+Tier+"\n"+(title?"You can now defend your title from the campaign desk.":wonCup?won.Count(v=>v>0)+" of 24 tournaments won.":"Next rival    "+RivalName(Opponent));
                if(!title&&wonCup&&eventIndex%6==5){
                    if(rollStaff&&eventIndex<12)note+="   •   "+seriesNames[eventIndex/6+1]+" unlocked";
                    else if(rollStaff&&eventIndex==17)note+="   •   Title duels unlocked";
                }
                if(rollStaff)next="Staff credits";
                if(kingDue)next="Title challenge";
                else if(wonCup&&!title&&!rollStaff&&won[5]>0&&won[11]>0&&won[17]>0)
                    note+="\nTitle challenge in "+(4-titleCycle)+" qualifying cup "+(titleCycle==3?"win":"wins")+".";
            }else{
                featured=FeaturedDie(foe);portrait=true;name=RivalName(foe);
                var speech=quotes[foe-1][2+((rivalLosses[foe]-1)&1)].Split('|');
                pageCount=speech.Length;line=(page==0?"“":"")+speech[page]+(page==pageCount-1?"”":"");
                note=title?"The challenge remains open.":tourNote;
            }
        }
        if(featured==0)featured=1;
        string accent=title?Gold:Teal;
        Backdrop(stage,920,350);
        Sigil(stage,931,343,248);
        bool ceremony=!pre&&!arrival&&!exhibition&&!title&&wonRound&&wonCup;
        if(ceremony)ScenePlate("Prize"+Math.Min(2,eventIndex/6)+".png",.31);
        Action<double> speak=pre&&title?Speaker(true,line.Length):null;
        var glow=Box(stage,0,0,1280,760,"Transparent");
        glow.Background=new LinearGradientBrush(Col("#D4040D1C"),Col("#00040D1C"),0);
        Line(stage,0,43,1280,43,"#557A9EB5");
        Text(stage,header,63,76,16,accent,880,true);
        if(!pre||!title)Fit(stage,arrival?"STARTER COLLECTION":pre||exhibition||!wonRound?rivalWins[foe]+" wins   /   "+rivalLosses[foe]+" losses":"REWARDS",943,74,16,Muted,270).TextAlignment=TextAlignment.Right;
        var panel=Put(stage,new Canvas{Width=586,Height=490},64,135);
        Action<double> celebrate=ceremony?Celebration(panel,note):null;
        if(!ceremony){
            if(portrait){
                Portrait(foe,64,137,123);
                Text(panel,name,152,8,name.Length>18?30:38,White,421,true,"Georgia");
                Text(panel,pre?"CHALLENGER":exhibition?"RIVAL":"VICTOR",154,92,14,Gold,395,true);
            }else Text(panel,name,0,46,name.Length>18?36:43,White,584,true,"Georgia");
            Line(panel,0,148,548,148,"#626790A8");
            var quote=Text(panel,line,0,175,27,White,561,true,"Georgia");
            var info=Text(panel,note,0,354,18,Muted,566);
            foreach(var text in new[]{quote,info}){
                double limit=text==quote?166:130;
                text.Measure(new Size(text.Width,900));
                while(text.DesiredSize.Height>limit&&text.FontSize>13){
                    text.FontSize--;text.Measure(new Size(text.Width,900));
                }
            }
        }
        Action<double> cast;
        if(pre&&title)cast=speak;
        else{
            var view=Put(stage,new Scene{Width=634,Height=484,IsHitTestVisible=false},613,109);
            view.Camera=new OrthographicCamera(new Point3D(0,1.52,5),new Vector3D(0,-1.06,-5),YAxis,1.86);
            var scene=Lit();
            Action<double,double> moving;var body=Living(featured,out moving);
            scene.Children.Add(Node(Plinth(0),0,-.165,0,.91));scene.Children.Add(body);view.Set(scene);
            Fit(stage,FindCard(featured).name,675,603,19,Gold,512).TextAlignment=TextAlignment.Center;
            cast=t=>{
                if(moving!=null)moving(t,0);
                double start=Smooth(t/.7);
                view.Opacity=start;
                body.Transform=FilmTransform(0,.026+.012*Math.Sin(t*2),0,1,
                    (featured==1?-35:-14)+22*Math.Sin(t*.58)+60*(1-start),0);
            };
        }
        Line(stage,64,649,1216,649,"#557A9EB5");
        Button(stage,next,64,674,216,49,AdvanceStory,true,true);
        Button(stage,pre?"‹   Back":"Skip",294,674,139,49,()=>StoryKeys(2));
        if(pre)Button(stage,"Skip to duel",447,674,154,49,()=>StoryKeys(4));
        Glyph(stage,"X",716,684,"Enter");Glyph(stage,"O",842,684,pre?"Back":"Skip");
        if(pre)Glyph(stage,"S",968,684,"Skip scene");
        var shift=new TranslateTransform();panel.RenderTransform=shift;
        animateStory=t=>{
            cast(t);
            if(celebrate!=null)celebrate(t);
            double start=Smooth((t-(title&&pre&&page==0?30/StoryRate:0))/.54);
            panel.Opacity=start;shift.X=-28*(1-start);
        };
        animateStory(0);
    }
}
