using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

partial class Studio {
    static string[][] ReadList(string file){
        return File.ReadAllLines(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,file)).Select(l=>l.Split('\t')).ToArray();
    }
    static int[] Numbers(string s){return s.Split(new[]{','},StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToArray();}
    static readonly string[][] eventsList=ReadList("Events.tsv"),rivals=ReadList("Rivals.tsv");
    static readonly string[] seriesNames={"Circuit I","Circuit II","Circuit III","New Era"};
    static string RivalName(int id){return id==0?"Azure":rivals[id-1][1];}
    bool touring,rivalMatch,exhibition,freeTwo,confirmLoss;
    int eventIndex,rivalId=1,activeCup=-1,bank,cupSeed;
    int[] won=new int[24],bracket=new int[0],replay=new int[0],tourDeck=new int[30],freeDeck;
    string tourNote="";
    string TourFile{get{return career?(testing?"../lab/career-test.sav":"Saves/Career.sav"):(testing?"../lab/circuit-test.sav":"Saves/Tournament.sav");}}
    int Opponent{get{return bracket[Array.IndexOf(bracket,0)^1];}}
    string RoundName{get{return bracket.Length==16?"Round of 16":bracket.Length==8?"Quarterfinal":bracket.Length==4?"Semifinal":"Final";}}
    bool Unlocked(int k){
        int first=k-k%6;
        // The Workshop scroll patch opens New Era directly. Its final still needs five wins.
        if(first!=0&&first!=18&&won.Skip(first-6).Take(6).Any(v=>v==0))return false;
        return k%6!=5||won.Skip(first).Take(5).All(v=>v>0);
    }
    string GateHint(int k){
        int first=k-k%6;
        return first!=0&&first!=18&&won.Skip(first-6).Take(6).Any(v=>v==0)
            ?"Win all six cups in "+seriesNames[first/6-1]+"."
            :"Win the five preliminary cups in "+seriesNames[first/6]+".";
    }
    int Prize(int k){
        var r=eventsList[k];
        return Math.Min(int.Parse(r[3]),int.Parse(r[1])+int.Parse(r[2])*Math.Min(10,won[k]));
    }
    int[] RivalPool(int id,Random rng){
        var r=rivals[id-1];
        return Numbers(r[3]).Concat(Numbers(r[4]).OrderBy(i=>rng.Next())).Where(i=>NativeText.ContainsKey(i))
            .Concat(Presets[0]).Take(15).ToArray();
    }
    int priorReplay;
    bool SaveTour(){
        var data=new List<int>{(career?CareerVersion:0x544F5506)-(replay.Length>0?priorReplay:0),bank,activeCup,cupSeed,bracket.Length};
        data.AddRange(won);data.AddRange(tourDeck);data.AddRange(bracket);data.AddRange(replay);if(career)StoreCareer(data);
        try{if(!testing)Directory.CreateDirectory("Saves");WriteRecord(TourFile,data);return true;}
        catch(Exception e){
            if(testing)throw;
            MessageBox.Show("Could not save your tournament. The last completed save remains on disk. Check free space and folder permissions.\n"+e.Message,"Tournament",MessageBoxButton.OK,MessageBoxImage.Warning);
            return false;
        }
    }
    void ReadTour(){
        var v=ReadSave(TourFile);
        int n=v[4],k=v[2];
        if((career?v[0]!=CareerVersion&&v[0]!=CareerVersion-1&&v[0]!=CareerVersion-2&&v[0]!=CareerVersion-3&&v[0]!=CareerVersion-4:(v[0]!=0x544F5506&&v[0]!=0x544F5505&&v[0]!=0x544F5504&&v[0]!=0x544F5503&&v[0]!=0x544F5502&&v[0]!=0x544F5501))||k< -1||k>=24||v[1]<0||v.Length<59||
           (k<0?n!=0||(!career&&v.Length!=59):!new[]{2,4,8,16}.Contains(n)))throw new InvalidDataException();
        var field=v.Skip(59).Take(n).ToArray();
        if(k>=0&&(!field.Contains(0)||field.Distinct().Count()!=n||field.Any(x=>x<0||x>rivals.Length)||
           !v.Skip(29).Take(30).All(NativeText.ContainsKey)))throw new InvalidDataException();
        activeCup=k;bank=v[1];cupSeed=v[3];won=v.Skip(5).Take(24).ToArray();tourDeck=v.Skip(29).Take(30).ToArray();
        bracket=field;replay=v.Skip(59+n).ToArray();
        if(k>=0)eventIndex=k;
        if(career)LoadCareer(v);
        priorReplay=replay.Length>0?Math.Min(4,(career?CareerVersion:0x544F5506)-v[0]):0;
    }
    void OpenTour(){
        career=false;ResetTour();
        try{if(File.Exists(TourFile))ReadTour();}
        catch(Exception e){notice="Tournament save unavailable. Check Tournament.sav.bak. "+e.Message;SetupDraw();return;}
        freeDeck=deck;freeTwo=localTwo;touring=true;exhibition=false;tourNote="";TourDraw();if(recovered)Toast("The newest tournament save was damaged. The one before it was opened.",5);
    }
    void LeaveTour(){touring=false;if(career){shopOpen=true;ShopDraw();}else NativeSetup();}
    void ReturnTour(){
        deck=freeDeck;localTwo=freeTwo;setup=touring=true;paused=rivalMatch=confirmLoss=false;notice="";
        if(exhibition)tourNote="";
        TourDraw();
    }
    void NextRound(){
        priorReplay=0;replay=new int[0];
        Array.Copy(RivalPool(Opponent,new Random(cupSeed^bracket.Length)),0,tourDeck,15,15);
        SaveTour();
    }
    void EnterCup(int start){
        activeCup=eventIndex;cupSeed=start;
        var rng=new Random(start);
        var r=eventsList[activeCup];
        var pool=Numbers(r[6]);ShufflePairs(pool,32,rng);
        bracket=Numbers(r[5]).Concat(pool).Distinct()
          .Where(i=>i!=1||(won[5]>0&&won[11]>0&&won[17]>0)).Take(15).Concat(new[]{0}).ToArray();
        if(bracket.Length!=16)throw new InvalidDataException("Incomplete bracket");
        for(int i=0;i<32;i++){
            int a=rng.Next(16),b=rng.Next(16),tmp=bracket[a];bracket[a]=bracket[b];bracket[b]=tmp;
        }
        Array.Copy(career?lineup:freeDeck,tourDeck,15);NextRound();
    }
    void FinishRound(bool win){
        if(activeCup<0)return;
        if(career)AwardRound(win);
        if(career&&finalChallenge){
            if(win)champion=true;
            tourNote=win?"King of Games   •   Title won":"Challenge lost   •   Return for a rematch";
            finalChallenge=false;activeCup=-1;bracket=replay=new int[0];SaveTour();return;
        }
        if(win&&bracket.Length>2){
            var rng=new Random(cupSeed+bracket.Length);
            var next=new int[bracket.Length/2];
            for(int j=0;j<next.Length;j++){
                int a=bracket[2*j],b=bracket[2*j+1];
                if(a*b==0)continue;
                int x=int.Parse(rivals[a-1][2]),y=int.Parse(rivals[b-1][2]);
                next[j]=rng.Next(256)<128+x-y?a:b;
            }
            bracket=next;tourNote=career?shopNote:"Victory   •   "+RoundName+" reached";NextRound();return;
        }
        if(win){
            int pts=Prize(activeCup);
            if(career)pts=Math.Min(pts,Math.Max(0,65000-bank));
            bank+=pts;won[activeCup]++;
            tourNote="Champion   •   +"+pts+Currency+(career&&latestReward>0?"   •   "+FindCard(latestReward).name:"");
        }else tourNote="Eliminated   •   "+RoundName;
        activeCup=-1;bracket=replay=new int[0];SaveTour();
    }
    void TourAction(){
        if(exhibition&&!Available(rivalId))return;
        if(!exhibition&&activeCup<0){
            if(!Unlocked(eventIndex))return;
            EnterCup(Environment.TickCount);tourNote="";TourDraw();return;
        }
        if(career&&!briefing&&(exhibition||replay.Length==0)){
            briefing=true;ShowChapter(exhibition||finalChallenge?Chapter.Opponent:Chapter.Draw);return;
        }
        briefing=false;
        if(exhibition){
            seed=(uint)Environment.TickCount;
            deck=(career?lineup:freeDeck).Take(15).Concat(RivalPool(rivalId,new Random((int)seed))).ToArray();
        }else{
            rivalId=Opponent;seed=(uint)(cupSeed^bracket.Length);deck=tourDeck;
        }
        hudSeen=null;hudLate=false;bool valid=arena_start(seed,deck,30,!exhibition&&replay.Length>0?priorReplay:0)==1;
        if(valid)arena_rival(rivalId);
        history.Clear();
        if(!exhibition)foreach(int cmd in replay){
            if(!valid||arena_step(cmd)==0){valid=false;break;}
            history.Add(cmd);
        }
        if(!valid){deck=freeDeck;tourNote="Save incompatible with this rules version.";TourDraw();return;}
        setup=touring=paused=localTwo=confirmLoss=false;rivalMatch=true;tourNote=notice="";if(history.Count>0)Kept();ReadArena();ArenaDraw();
    }
    void TourMove(int series,int step){
        tourNote="";
        if(exhibition)rivalId=1+Wrap(rivalId-1+series*6+step,rivals.Length);
        else if(activeCup<0)eventIndex=Wrap(eventIndex/6+series,4)*6+Wrap(eventIndex%6+step,6);
        TourDraw();
    }
    void ToggleTour(){exhibition=!exhibition;tourNote="";TourDraw();}
    void TourKeys(int dx,int dy,int shoulder,int keys){
        if(briefing){StoryKeys(keys);return;}
        if((keys&2)!=0)LeaveTour();
        else if((keys&4)!=0)ToggleTour();
        else if((keys&1)!=0)TourAction();
        else if(dx!=0||dy!=0||shoulder!=0)TourMove(dx+shoulder,dy);
    }
    void Portrait(int id,int x,int y,int size){
        var b=Box(stage,x,y,size,size,"#152A42","#546881",5);
        var image=new BitmapImage(new Uri(System.IO.Path.GetFullPath("Rivals/"+id+".png")));
        b.Background=new ImageBrush(image);
        RenderOptions.SetBitmapScalingMode(b,BitmapScalingMode.NearestNeighbor);
    }
    void TourDraw(){
        if(briefing){StoryDraw();return;}
        Score(exhibition?16:activeCup>=0?26:15);
        stage.Children.Clear();Backdrop(stage,847,260);
        bool live=activeCup>=0&&!exhibition;
        int k=eventIndex,series=k/6;
        Text(stage,"N A T I V E    /    "+(exhibition?"E X H I B I T I O N":"T O U R N A M E N T"),42,26,14,Teal,0,true);
        Text(stage,exhibition?"Challenge a rival":live?(finalChallenge?"King of Games":eventsList[k][0]):"Tournament hall",40,50,37,White,0,true,"Georgia");
        Fit(stage,won.Sum()+" cups    /    "+bank.ToString("N0")+Currency,548,60,17,Gold,280).TextAlignment=TextAlignment.Right;
        Button(stage,exhibition?"Tournaments":"Rival duels",852,46,203,45,ToggleTour);
        Button(stage,career?"‹   Campaign":"‹   Dice pool",1067,46,165,45,LeaveTour);
        Box(stage,604,125,628,487,"#E30C1A2C","#415A72",10);
        if(live){
            Text(stage,"CIRCUIT DRAW     /     "+RoundName.ToUpper(),42,130,15,Gold,0,true);
            for(int i=0;i<bracket.Length;i+=2){
                int y=176+54*(i/2),a=bracket[i],b=bracket[i+1];bool here=a*b==0;
                Box(stage,42,y,540,48,here?"#23495A":"#132337",here?Teal:"#355067",6);
                Fit(stage,RivalName(a),55,y+12,16,here?Teal:White,229);
                Center("vs",285,y+12,50,15,Muted);
                Fit(stage,RivalName(b),341,y+12,16,here?Teal:White,224).TextAlignment=TextAlignment.Right;
            }
        }else{
            if(exhibition){
                Button(stage,"‹",42,126,56,43,()=>TourMove(-1,0));Button(stage,"›",526,126,56,43,()=>TourMove(1,0));
                Center("Rivals     /     "+rivalId+" of "+rivals.Length,100,136,424,17,Gold);
            }else for(int i=0;i<4;i++){int j=i;Button(stage,seriesNames[j],42+136*j,126,131,43,()=>TourMove(j-series,0),series==j);}
            for(int i=0;i<6;i++){
                int y=185+i*72,j=exhibition?(rivalId-1)/6*6+i+1:series*6+i;
                bool selected=exhibition?j==rivalId:j==k;
                string status=exhibition?Available(j)?"#"+j.ToString("000"):"Locked":won[j]>0?"Won × "+won[j]:Unlocked(j)?Prize(j)+Currency:"Locked";
                Box(stage,42,y,540,64,selected?"#23495A":"#132337",selected?Teal:"#355067",7);
                if(exhibition)Portrait(j,51,y+6,52);else Text(stage,(i+1).ToString("00"),61,y+20,16,Gold,0,true);
                Fit(stage,exhibition?RivalName(j):eventsList[j][0],115,y+17,19,selected?Teal:White,346);
                Fit(stage,status,461,y+20,15,selected?Gold:Muted,101).TextAlignment=TextAlignment.Right;
                var hit=Box(stage,42,y,540,64,"Transparent");hit.Cursor=Cursors.Hand;
                hit.MouseLeftButtonUp+=(s,e)=>{if(selected)TourAction();else TourMove(0,j-(exhibition?rivalId:k));};
            }
        }
        if(exhibition||live){
            int id=exhibition?rivalId:Opponent;
            Portrait(id,636,157,112);
            Text(stage,exhibition?"EXHIBITION   /   CPU":"NEXT RIVAL   /   "+RoundName.ToUpper(),775,172,14,Gold,0,true);
            Fit(stage,RivalName(id),775,203,27,White,430);
            Text(stage,live?"OPPONENT POOL":"POSSIBLE DICE",636,296,14,Teal,0,true);
            var sample=live?tourDeck.Skip(15).ToArray():RivalPool(id,new Random(id));
            for(int i=0;i<15;i++){
                int x=636+(i%5)*114,y=330+(i/5)*86;
                Pictured(sample[i],x,y,106,58,4);Fit(stage,FindCard(sample[i]).name,x,y+59,12,White,108);
            }
        }else{
            Text(stage,"SINGLE ELIMINATION     /     16 PLAYERS",636,155,14,Gold,0,true);
            Text(stage,eventsList[k][0],634,189,29,White,560,true,"Georgia");
            Text(stage,Prize(k)+Currency+"     •     Four rounds     •     Field "+(int.Parse(eventsList[k][4])+1),636,246,18,Teal,0,true);
            Line(stage,636,296,1200,296,"#395268");
            Text(stage,"FEATURED RIVALS",636,322,14,Gold,0,true);
            var guests=Numbers(eventsList[k][5]).Where(i=>i!=1||won[17]>0).Take(4).ToArray();
            for(int i=0;i<guests.Length;i++){
                int x=636+i*142;Portrait(guests[i],x,364,124);
                Text(stage,RivalName(guests[i]),x,503,15,White,128,true);
            }
        }
        string action=exhibition?Available(rivalId)?"Start exhibition":"Locked":live?(replay.Length==0?"Start round":"Resume round"):Unlocked(k)?"Enter tournament":"Locked";
        Button(stage,action,42,633,280,50,TourAction,false,exhibition?Available(rivalId):live||Unlocked(k));
        Fit(stage,tourNote!=""?tourNote:exhibition?!Available(rivalId)?"Defeat this rival in a tournament to unlock their exhibition.":"Your Azure pool faces one rival. Tournament progress is safe.":live?"Your pool is locked. Save from Pause to resume mid-round.":Unlocked(k)?career?"Your campaign pool is locked for all four rounds.":"Enter with your 15 Azure dice. Progress saves after each round.":GateHint(k),350,645,17,tourNote==""?Muted:Gold,864);
        Glyph(stage,"X",42,712,"Select");Glyph(stage,"O",172,712,"Back");Glyph(stage,"S",291,712,exhibition?"Tournaments":"Rivals");
        Glyph(stage,"L1",478,712);Glyph(stage,"R1",524,712,exhibition?"Page":"Circuit");
        Text(stage,"Arrows   Browse     •     Space   Mode     •     Enter   Select",764,715,15,Muted);
    }

    void TourTests(){
        setup=true;freeDeck=deck;freeTwo=localTwo;
        for(int i=1;i<=rivals.Length;i++){
            if(!arena_start_ok(RivalPool(i,new Random(i))))throw new Exception("Rival "+i);
        }
        activeCup=-1;won=new int[24];bank=0;eventIndex=0;
        SaveTour();ArenaKeys(8);Snapshot("arena-circuit");
        ArenaKeys(4);ArenaKeys(2048);if(rivalId!=102)throw new Exception("Rival selection");
        Snapshot("arena-rivals");ArenaKeys(1);if(!exhibition||!rivalMatch)throw new Exception("Exhibition");
        ReturnTour();ArenaKeys(4);ArenaKeys(1);Snapshot("arena-bracket");
        ArenaKeys(1);int steps=0;
        while(Phase!=6&&steps++<500){
            int cmd=state[6];
            if(steps==6){
                int[] before=state.Take(640+state[5]*13).ToArray();
                ArenaKeys(64);if(!paused)throw new Exception("Pause");PauseChoice(1);ReadTour();TourAction();
                if(!state.Take(before.Length).SequenceEqual(before))throw new Exception("Tournament resume");
            }
            if(arena_step(cmd)==0)throw new Exception("Named duel command");
            history.Add(cmd);ReadArena();
        }
        if(Phase!=6||steps<6)throw new Exception("Named rival duel");
        FinishRound(state[4]==0);ReturnTour();if(activeCup>=0)FinishRound(false);
        int expected=0;
        for(int k=0;k<24;k++){
            eventIndex=k;
            if(!Unlocked(k)||(k%6<5&&Unlocked(k-k%6+5))||(k<12&&Unlocked(k-k%6+6)))throw new Exception("Unlock order");
            expected+=Prize(k);EnterCup(773+k);
            for(int n=16;n>=2;n/=2){
                ReadTour();if(bracket.Length!=n||Opponent<=0)throw new Exception("Pairing");
                FinishRound(true);
            }
            FinishRound(true);ReadTour();
            if(bank!=expected||won[k]!=1||activeCup!=-1)throw new Exception("Settlement");
        }
        eventIndex=17;EnterCup(42);
        if(!bracket.Contains(1))throw new Exception("Returning champion");
        FinishRound(false);ReadTour();if(bank!=expected)throw new Exception("Elimination");
        File.AppendAllText("../lab/arena-ui.txt",Environment.NewLine+"102 rival pools, named duel and mid-round restore, 24 bracket fixtures, prizes "+bank+" verified.");
        touring=false;CareerTests();
    }
}
