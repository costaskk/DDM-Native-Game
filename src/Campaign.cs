using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

partial class Studio {
    const int CareerVersion=0x43414D05;
    static readonly Dictionary<int,int[]> stock=ReadList("Shop.tsv").Select(row=>row.Select(int.Parse).ToArray()).ToDictionary(row=>row[0]);
    static readonly string[][] quotes=ReadList("Dialogue.tsv");
    bool career,shopOpen,buyConfirm,briefing,finalChallenge,champion;
    int titleCycle;
    bool CreditsOpen{get{return champion||won[5]>0||won[11]>0||won[17]>0||won[23]>0;}}
    int[] owned=new int[400],lineup=new int[15],rivalWins=new int[103],rivalLosses=new int[103];
    int shopTab,shopCursor,exchange=-1,careerSeed,progress,latestReward;
    string shopNote="";
    int Tier{get{return Math.Max(5,Math.Min(100,progress/3));}}
    string Currency{get{return career?" G":" pts";}}
    bool Available(int id){return !career||rivalWins[id]>0||quotes[id-1][9]=="1";}
    int NextCup{get{for(int j=0;j<24;j++)if(won[j]==0&&Unlocked(j))return j;return 23;}}
    int Spare(int id){return owned[id]-lineup.Count(x=>x==id);}
    void StoreCareer(List<int> data){
        data.AddRange(owned.Take(363));data.AddRange(lineup);data.AddRange(rivalWins);data.AddRange(rivalLosses);
        data.AddRange(new[]{careerSeed,progress,latestReward,champion?1:0,(titleCycle<<1)|(finalChallenge?1:0)});
        if(owned.Skip(371).Any(v=>v!=0)){data.AddRange(owned.Skip(371));data.Add(0x44494345);}
    }
    void LoadCareer(int[] data){
        const int length=363+15+103*2+5;
        bool extended=data.Last()==0x44494345;
        int n=data.Length-length-(extended?30:0);
        owned=new int[400];
        if(extended)Array.Copy(data,data.Length-30,owned,371,29);
        if(n<59+bracket.Length)throw new InvalidDataException();
        replay=data.Skip(59+bracket.Length).Take(n-59-bracket.Length).ToArray();
        Array.Copy(data,n,owned,0,363);n+=363;
        Array.Copy(data,n,lineup,0,15);n+=15;
        Array.Copy(data,n,rivalWins,0,103);n+=103;
        Array.Copy(data,n,rivalLosses,0,103);n+=103;
        careerSeed=data[n++];progress=data[n++];latestReward=data[n++];champion=data[n++]==1;finalChallenge=(data[n]&1)!=0;titleCycle=(data[n]>>1)&3;
        if(lineup.Any(id=>!stock.ContainsKey(id)||Spare(id)<0)||owned.Any(v=>v<0||v>99)||progress<0)throw new InvalidDataException();
    }
    void NewCareer(int value){
        careerSeed=value;bank=200;titleCycle=progress=latestReward=0;champion=finalChallenge=false;
        var rng=new Random(value);
        var rows=File.ReadAllLines("Starter.tsv");var pool=Numbers(rows[1]);
        for(int k=0;k<16;k++){
            int i=rng.Next(pool.Length),j=rng.Next(pool.Length),tmp=pool[i];pool[i]=pool[j];pool[j]=tmp;
        }
        lineup=Numbers(rows[0]).Concat(pool).Take(15).ToArray();
        owned=new int[400];rivalWins=new int[103];rivalLosses=new int[103];
        foreach(int id in lineup)owned[id]++;
        SaveTour();
    }
    void ResetTour(){
        priorReplay=0;activeCup=-1;won=new int[24];bank=eventIndex=0;
        bracket=replay=new int[0];tourDeck=new int[30];briefing=finalChallenge=false;
    }
    void Campaign(){
        career=true;ResetTour();
        bool fresh=!File.Exists(TourFile);
        try{
            if(File.Exists(TourFile))ReadTour();else NewCareer(testing?38021:Environment.TickCount);
        }catch(Exception e){career=false;notice="Campaign unavailable. "+e.Message;SetupDraw();return;}
        freeDeck=deck;freeTwo=localTwo;
        shopOpen=true;shopTab=shopCursor=0;exchange=-1;shopNote="";buyConfirm=false;
        if(fresh)ShowChapter(Chapter.Arrival);else{ShopDraw();if(recovered)Toast("The newest campaign save was damaged. The one before it was opened.",5);}
    }
    void ExitCareer(){
        deck=freeDeck;localTwo=freeTwo;career=shopOpen=touring=briefing=false;
        ResetTour();NativeSetup();
    }
    void ToCircuit(){
        shopOpen=false;touring=true;exhibition=briefing=buyConfirm=false;
        exchange=-1;shopTab=shopCursor=0;shopNote="";
        eventIndex=activeCup>=0?activeCup:NextCup;tourNote="";
        TourDraw();
    }
    void ChallengeKing(){
        if(activeCup>=0||won[5]*won[11]*won[17]==0)return;
        finalChallenge=true;activeCup=17;cupSeed=testing?72:Environment.TickCount;
        Array.Copy(lineup,tourDeck,15);bracket=new[]{0,1};NextRound();ToCircuit();
    }
    void AwardRound(bool win){
        int id=Opponent;
        latestReward=0;
        if(!win){rivalLosses[id]++;return;}
        rivalWins[id]++;
        if(!finalChallenge){
            int weight=1+activeCup/6;
            progress=Math.Min(65536,progress+weight*(bracket.Length==2?3:1));
        }
        var rng=new Random(cupSeed^bracket.Length^careerSeed^rivalWins[id]);
        latestReward=DropDie(id,rng);
        if(latestReward>0)owned[latestReward]++;
        shopNote="Round won"+(latestReward>0?"   •   "+FindCard(latestReward).name:"");
    }
    // Workshop 0801D48C copies the entire record, including repeats.
    static void ShufflePairs(int[] items,int swaps,Random rng){
        if(items.Length<2)return;
        for(int i=0;i<swaps;i++){
            int a=rng.Next(items.Length),b=rng.Next(items.Length),v=items[a];
            items[a]=items[b];items[b]=v;
        }
    }
    int DropDie(int foe,Random rng){
        var r=rivals[foe-1];
        var bag=Numbers(r[3]).Concat(Numbers(r[4])).ToArray();
        if(!bag.Any(k=>stock[k][3]>=0&&owned[k]<99))return 0;
        ShufflePairs(bag,64,rng);
        do{
            for(int j=bag.Length-1;j>=0;j--){
                int k=bag[j];
                if(owned[k]<99&&stock[k][3]>=0&&rng.Next(1000)<=stock[k][3])return k;
            }
        }while(true);
    }
    int SalePrice(int id){return stock[id][4];}
    int[] Shelf(){
        if(shopTab==0)return lineup;
        if(shopTab==1)return libraryIDs.Where(i=>stock[i][1]>0&&stock[i][2]<=Tier).OrderBy(i=>stock[i][1]).ThenBy(i=>i).ToArray();
        if(shopTab==3)return libraryIDs.Where(i=>Spare(i)>0&&SalePrice(i)>0).ToArray();
        return libraryIDs.Where(i=>exchange>=0?Spare(i)>0:owned[i]>0).ToArray();
    }
    void ShopTab(int tab){
        shopTab=Wrap(tab,4);shopCursor=0;exchange=-1;shopNote="";buyConfirm=false;
        if(shopTab==3&&Shelf().Length==0){
            shopTab=0;shopNote="Only spare dice with a shop price can be sold.";
        }
        ShopDraw();
    }
    void ShopMove(int n){
        int length=Shelf().Length;
        if(length==0)return;
        shopCursor=Math.Abs(n)==15?Math.Min(length-1,15*Wrap(shopCursor/15+Math.Sign(n),(length+14)/15)+shopCursor%15):Wrap(shopCursor+n,length);
        shopNote="";buyConfirm=false;
        ShopDraw();
    }
    void ShopSelect(){
        var items=Shelf();if(items.Length==0)return;
        int id=items[shopCursor];
        if(shopTab==0){
            if(activeCup>=0)shopNote="Your dice are locked until the current tournament ends.";
            else if(!libraryIDs.Any(k=>Spare(k)>0))shopNote="Buy or win another die before replacing one.";
            else{exchange=shopCursor;shopTab=2;shopCursor=0;shopNote="Replace "+FindCard(id).name+" with a spare die.";}
        }else if(shopTab==1||shopTab==3){
            bool sale=shopTab==3;
            int price=sale?SalePrice(id):stock[id][1];
            if(sale&&(Spare(id)<1||price<1))return;
            if(sale&&bank+price>65000)shopNote="The sale would exceed 65,000 G.";
            else if(!sale&&bank<price)shopNote="You need "+(price-bank)+" more G for this die.";
            else if(!sale&&owned[id]>=99)shopNote="Maximum copies owned.";
            else if(!buyConfirm){buyConfirm=true;shopNote=(sale?"Sell one ":"Buy one ")+FindCard(id).name+" for "+price+" G?";}
            else{
                int copies=sale?-1:1;
                buyConfirm=false;bank-=price*copies;owned[id]+=copies;
                if(!SaveTour()){bank+=price*copies;owned[id]-=copies;shopNote="Transaction cancelled.";}
                else{Cue(5);shopNote=(sale?"Sold ":"Purchased ")+FindCard(id).name+"   •   "+owned[id]+" owned";}
                int length=Shelf().Length;
                if(length==0)shopTab=shopCursor=0;else shopCursor=Math.Min(shopCursor,length-1);
            }
        }else if(activeCup<0&&exchange>=0&&Spare(id)>0){
            int replaced=lineup[exchange];lineup[exchange]=id;shopCursor=exchange;exchange=-1;shopTab=0;
            shopNote="Added "+FindCard(id).name+" to your pool.";
            if(!SaveTour()){lineup[shopCursor]=replaced;shopNote="Change cancelled.";}
        }else shopNote="Choose a slot in Active pool to equip a spare die.";
        ShopDraw();
    }
    void ShopBack(){
        if(buyConfirm){buyConfirm=false;shopNote="";ShopDraw();}
        else if(shopTab!=0)ShopTab(0);
        else ExitCareer();
    }
    void ShopKeys(int keys){
        if((keys&2)!=0)ShopBack();
        else if((keys&128)!=0&&CreditsOpen)ShowChapter(Chapter.Credits);
        else if((keys&8)!=0)ToCircuit();
        else if((keys&16)!=0)ChallengeKing();
        else if((keys&4)!=0){if(shopTab==0)ShowChapter(Chapter.Counter);else ShopTab(shopTab+1);}
        else if((keys&1)!=0)ShopSelect();
        else if((keys&1536)!=0)ShopMove((keys&512)!=0?-15:15);
        else if((keys&30720)!=0)ShopMove((keys&8192)!=0?-1:(keys&16384)!=0?1:(keys&2048)!=0?-5:5);
    }
    void ShopDraw(){
        Score(shopTab%2==1?18:2);stage.Children.Clear();Backdrop(stage,734,330);
        var items=Shelf();int id=items[shopCursor];
        var card=FindCard(id);
        bool duel=activeCup<0&&won[5]>0&&won[11]>0&&won[17]>0;
        Text(stage,"C A M P A I G N    /    "+(champion?"KING OF GAMES":"DUELIST RECORD"),42,25,14,Teal,0,true);
        Text(stage,shopTab%2==1?"Grandpa’s Shop":shopTab==0?"My dice pool":exchange<0?"Collection":"Choose a spare die",40,50,37,White,0,true,"Georgia");
        Fit(stage,won.Count(v=>v>0)+" / 24 cups     •     "+owned.Count(n=>n>0)+" / "+libraryIDs.Length+" dice",507,39,16,Muted,382);
        Fit(stage,bank.ToString("N0")+" G     /     Shop tier "+Tier,507,67,18,Gold,335);
        Button(stage,activeCup>=0?"Resume event   ·   D":"Tournament   ·   D",864,39,215,49,ToCircuit,false,true);
        Button(stage,"‹   Back",1093,39,142,49,ShopBack);
        string[] tabs={"Active pool","Buy dice","Collection","Sell dice"};
        if(CreditsOpen)Button(stage,"Credits  ·  C",697,73,137,35,()=>ShowChapter(Chapter.Credits));
        for(int j=0;j<4;j++){int t=j;Button(stage,tabs[j],42+j*129,121,123,42,()=>{if(t==1&&shopTab==0)ShowChapter(Chapter.Counter);else ShopTab(t);},shopTab==j);}
        Button(stage,"‹",574,121,46,42,()=>ShopMove(-15));
        Center((shopCursor/15+1)+"  /  "+((items.Length+14)/15),621,131,144,16,Gold);
        Button(stage,"›",766,121,46,42,()=>ShopMove(15));
        for(int j=0;j<15;j++){
            int k=shopCursor/15*15+j;if(k>=items.Length)break;
            int die=items[k],x=42+j%5*156,y=179+j/5*145;
            bool high=k==shopCursor;
            var c=FindCard(die);
            Card3(x,y,149,137,high);
            Pictured(die,x+5,y+5,139,82,6);
            Box(stage,x+6,y+60,137,27,"#D6081425",null,3);
            Fit(stage,shopTab==3?SalePrice(die).ToString("N0")+" G":shopTab==1?stock[die][1].ToString("N0")+" G":shopTab==2?"Owned × "+owned[die]:"LV "+c.r[3],x+13,y+64,13,Gold,126);
            var label=Text(stage,c.name,x+7,y+91,13,high?Gold:White,136,true);
            label.Height=40;label.TextTrimming=TextTrimming.CharacterEllipsis;
            var hit=Box(stage,x,y,149,137,"Transparent");hit.Cursor=Cursors.Hand;hit.ToolTip=NativeText[die];
            hit.MouseLeftButtonUp+=(s,e)=>{if(high)ShopSelect();else ShopMove(k-shopCursor);};
        }
        Plate2(841,121,394,484);
        Text(stage,"#"+id.ToString("000")+"    /    LV "+card.r[3]+"   "+card.r[4].ToUpper(),865,143,14,Gold,0,true);
        Text(stage,card.name,863,170,22,White,348,true,"Georgia");
        Face(id,865,238,132,124,5);LivePreview(id,1001,226,214,142);InspectButton(id,1046,234);OriginChip(id,Original(id)?1086:1062,139,true);
        Fit(stage,card.Stats,865,376,17,Teal,350);
        AbilityText(stage,NativeText[id],865,416,16,345,113);
        Fit(stage,owned[id]+" owned    •    "+Spare(id)+" spare    •    "+rivalWins.Sum()+" victories",865,551,16,Muted,345);
        Button(stage,shopTab==3?(buyConfirm?"Confirm sale":"Sell for "+SalePrice(id)+" G"):shopTab==0?"Replace die":shopTab==1?(buyConfirm?"Confirm purchase":"Buy for "+stock[id][1]+" G"):exchange>=0?"Equip die":"Active pool",42,628,242,51,()=>{if(shopTab==2&&exchange<0)ShopTab(0);else ShopSelect();},true,true);
        if(duel)Button(stage,champion?"Defend title   ·   V":"Yami Yugi   ·   V",986,628,248,51,ChallengeKing,true);
        string tip=shopTab==3?"Only spare dice are listed. Select twice to sell one.":shopTab==1?"Win rounds to unlock more stock. Select twice to buy.":shopTab==2?"Your collection includes equipped and spare copies.":"Next event    •    "+eventsList[activeCup>=0?activeCup:NextCup][0];
        Fit(stage,shopNote!=""?shopNote:tip,309,642,16,shopNote!=""?Gold:Muted,duel?650:908);
        Glyph(stage,"X",42,711,"Select");Glyph(stage,"O",172,711,"Back");Glyph(stage,"S",294,711,"Tab");Glyph(stage,"T",411,711,"Tournament");
        Glyph(stage,"L1",603,711);Glyph(stage,"R1",649,711,"Page");
        Text(stage,"Space   Tab      Q / E   Pages      D   Tournament",852,715,15,Muted);
    }
    void CareerTests(){
        if(!testing)throw new InvalidOperationException();
        if(stock[6][4]!=1000||stock[181][4]!=50000)throw new Exception("Original sale table");
        career=true;ResetTour();NewCareer(38021);career=false;
        ArenaKeys(128);Snapshot("arena-career");
        if(Available(13)||!Available(102)||Unlocked(5)||Unlocked(6)||!Unlocked(3)||!Unlocked(18)||Unlocked(23))
            throw new Exception("Fresh career gates");
        exhibition=false;briefing=true;rivalId=13;bracket=new[]{0,13};
        Array.Copy(RivalPool(13,new Random(13)),0,tourDeck,15,15);
        ShowChapter(Chapter.Opponent);ArenaKeys(1);ArenaKeys(1);
        if(page!=2||pageCount!=3)throw new Exception("Three page speech");
        Snapshot("arena-speech");StopStory();exhibition=briefing=false;bracket=new int[0];tourDeck=new int[30];ShopDraw();
        if(!career||!shopOpen||owned.Sum()!=15||!lineup.Contains(362)||!lineup.Contains(192))throw new Exception("Starter");
        ArenaKeys(4);Snapshot("arena-counter");
        ArenaKeys(4096);if(shopChoice!=1)throw new Exception("Shop cursor");
        ArenaKeys(2048);ArenaKeys(1);Snapshot("arena-shop");int id=Shelf()[0],before=owned[id];
        ArenaKeys(1);if(bank!=200)throw new Exception("Purchase confirmation");
        ArenaKeys(1);ReadTour();
        if(owned[id]!=before+1||bank!=200-stock[id][1])throw new Exception("Purchase");
        int paid=bank;
        ShopSelect();ShopSelect();
        ShopTab(3);shopCursor=Array.IndexOf(Shelf(),id);ShopSelect();ShopBack();
        if(bank!=paid-stock[id][1])throw new Exception("Sale cancelled");
        ShopTab(3);shopCursor=Array.IndexOf(Shelf(),id);ShopSelect();ShopSelect();ReadTour();
        if(owned[id]!=before+1||bank!=paid-stock[id][1]+SalePrice(id))throw new Exception("Sale");
        ShopTab(0);ShopSelect();ShopSelect();ReadTour();
        if(lineup[0]!=id)throw new Exception("Equip");
        ShopSelect();ToCircuit();TourAction();
        LeaveTour();ShopSelect();
        if(exchange!=-1||shopTab!=0||buyConfirm)throw new Exception("Campaign pool lock");
        ToCircuit();TourAction();
        if(chapter!=Chapter.Draw)throw new Exception("Tournament draw");
        Snapshot("arena-draw");ArenaKeys(1);Snapshot("arena-story");
        if(!briefing)throw new Exception("Story intro");
        ArenaKeys(4);if(!deck.Take(15).SequenceEqual(lineup))throw new Exception("Career pool");
        for(int step=0;step<6;step++){
            int cmd=state[6];
            if(arena_step(cmd)==0)throw new Exception("Career command");
            history.Add(cmd);ReadArena();
        }
        var expected=state.Take(640+state[5]*13).ToArray();
        ArenaKeys(64);
        if(!paused)throw new Exception("Options button");
        ArenaKeys(4096);ArenaKeys(1);
        if(!touring)throw new Exception("Career pause save");
        LeaveTour();ExitCareer();Campaign();ToCircuit();TourAction();
        if(briefing||!rivalMatch||history.Count!=6||!state.Take(expected.Length).SequenceEqual(expected))
            throw new Exception("Career mid-round restore");
        // Recreate a pre-update career checkpoint from the same isolated bracket.
        var oldSave=ReadRecord(TourFile);oldSave[0]=CareerVersion-1;
        oldSave=oldSave.Take(59+bracket.Length+1).Concat(oldSave.Skip(59+bracket.Length+6)).ToArray();
        WriteRecord(TourFile,oldSave.ToList());ReadTour();TourAction();
        if(!priorRules||history.Count!=1||!rivalMatch)throw new Exception("Prior career replay");
        int old=bank,foeId=Opponent;
        for(int r=0;r<4;r++){FinishRound(true);ReadTour();}
        if(!Available(foeId)||won[0]!=1||bank!=old+100||progress!=6||rivalWins.Sum()!=4||owned.Sum()!=20)throw new Exception("Career rewards");
        ReturnTour();LeaveTour();
        won[5]=won[11]=won[17]=1;ChallengeKing();ReadTour();
        if(!finalChallenge||Opponent!=1)throw new Exception("Challenge");
        TourAction();Snapshot("arena-challenge");ArenaKeys(1);
        if(page!=1||!briefing)throw new Exception("Challenge pages");
        ArenaKeys(1);state[4]=0;RecordOutcome();ReadTour();
        if(!champion||priorRules)throw new Exception("Champion or rules rollover");
        ViewOutcome();Snapshot("arena-prize");ArenaKeys(1);
        int safe=bank;Snapshot("arena-credits");
        for(int i=0;i<12;i++){
            if(chapter!=Chapter.Credits||page!=i)throw new Exception("Staff roll");
            if(i==0){
                ArenaKeys(4);
                if(!creditsPaused)throw new Exception("Credit pause");
                ArenaKeys(4);
                if(creditsPaused)throw new Exception("Credit resume");
            }
            if(i==11)Snapshot("arena-thanks");
            ArenaKeys(1);
        }
        if(!touring||InStory||bank!=safe)throw new Exception("Credits replay");
        LeaveTour();ChallengeKing();TourAction();Snapshot("arena-defense");ArenaKeys(4);
        if(!rivalMatch||briefing)throw new Exception("Title defense");
        state[4]=1;RecordOutcome();ViewOutcome();ArenaKeys(2);LeaveTour();
        if(!champion||activeCup>=0)throw new Exception("Defense record");
        ShowChapter(Chapter.Arrival);Snapshot("arena-open");ArenaKeys(1);
        int balance=bank,items=owned.Sum();
        shopOpen=false;touring=true;exhibition=true;rivalId=102;state[4]=0;ViewOutcome();
        if(chapter!=Chapter.Round)throw new Exception("Exhibition outcome");
        ArenaKeys(2);exhibition=false;
        if(balance!=bank||items!=owned.Sum())throw new Exception("Exhibition reward leak");
        ResetTour();NewCareer(66018);
        for(int series=0;series<4;series++){
            foreach(int cup in new[]{3,1,0,4,2,5}){
                eventIndex=6*series+cup;
                if(!Unlocked(eventIndex))throw new Exception("Out of order cup");
                int prize=Prize(eventIndex),startGold=bank;
                EnterCup(1800+eventIndex);
                for(int round=0;round<4;round++){
                    int foe=Opponent;
                    var record=rivals[foe-1];
                    var bag=Numbers(record[3]).Concat(Numbers(record[4]));
                    int k=6*series+cup;
                    if(round==3){
                        rivalId=foe;state[4]=0;RecordOutcome();ViewOutcome();
                        if(latestReward==0||!bag.Contains(latestReward))throw new Exception("Final drop");
                        if(cup==5)Snapshot("arena-final"+series);
                        ArenaKeys(1);
                        if(cup==5){
                            if(chapter!=Chapter.Credits)throw new Exception("First circuit ending");
                            ArenaKeys(2);
                        }else if(k==22){
                            if(!finalChallenge||!briefing||Opponent!=1)throw new Exception("Automatic title duel");
                            ArenaKeys(4);state[4]=0;RecordOutcome();ViewOutcome();ArenaKeys(2);
                            if(!champion)throw new Exception("Automatic title result");
                            eventIndex=k;
                        }else if(InStory||finalChallenge)throw new Exception("Unexpected ending");
                    }else{
                        if(k==3){
                            rivalId=foe;state[4]=0;RecordOutcome();ViewOutcome();ArenaKeys(1);
                            if(chapter!=Chapter.Advance||bracket.Length!=(8>>round))throw new Exception("Advancement");
                            Snapshot("arena-advance"+round);ArenaKeys(1);
                            if(InStory||activeCup!=k)throw new Exception("Lost round progress");
                        }else FinishRound(true);
                        if(latestReward==0||!bag.Contains(latestReward))throw new Exception("Wrong opponent drop");
                    }
                    ReadTour();
                }
                if(bank!=startGold+prize||won[eventIndex]!=1)throw new Exception("Cup payment");
            }
        }
        if(progress!=360||Tier!=100||owned.Sum()!=112||rivalWins.Sum()!=97||bank!=23900)
            throw new Exception("Campaign completion");
        File.AppendAllText("../lab/arena-ui.txt",Environment.NewLine+"24 career cups in mixed order, 97 scripted rewards, four circuit endings, fourth qualifying cup title, page breaks and exhibition isolation verified.");
        // Run complete CPU matches against the actual exported pools in addition
        // to the scripted progression fixtures. Keep them out of career records.
        var data=new int[8192];
        for(int foe=1;foe<=102;foe++){
            var sides=lineup.Concat(RivalPool(foe,new Random(foe))).ToArray();
            if(arena_start((uint)(8010+foe),sides,30)==0)throw new Exception("Invalid rival "+foe);
            arena_rival(foe);
            for(int step=0;;step++){
                int length=arena_read(data,data.Length);
                if(length<0){data=new int[-length];length=arena_read(data,data.Length);}
                if(data[3]==6&&(data[4]==0||data[4]==1))break;
                if(length<=0||step>5000||arena_step(data[6])==0)throw new Exception("Blocked rival "+foe+" at step "+step);
            }
        }
        ExitCareer();
        File.AppendAllText("../lab/arena-ui.txt",Environment.NewLine+"102 full CPU rival matches, career inventory, shop, sales, dialogue, title defense, 12 staff pages, prizes, champion and audio mixing verified. Software renderer "+Software());
    }
}
