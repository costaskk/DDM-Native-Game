using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

partial class Studio {
    const int Tile=44;
    static readonly string[] Phases={"Roll three dice","Choose a summon","Unfold the die","Give orders","Defend","Resolve effect","Duel complete"};
    void Center(string s,int x,int y,int w,int size,string color){
        Fit(stage,s,x,y,size,color,w).TextAlignment=TextAlignment.Center;
    }
    void HeaderSide(int side){
        string ink=SideColors[side];int x=Broad?(side==0?24:865):side==0?32:471,b=16+22*side;
        Fit(stage,Player(side).ToUpper(),x,10,14,ink,191);
        
        // Spent hearts stay as empty slots. A value that just changed swells for a moment.
        if(hudSeen==null){hudSeen=Enumerable.Range(0,12).Select(q=>state[16+22*(q/6)+(q%6==0?0:1+q%6)]).ToArray();hudWhen=new DateTime[12];}
        for(int i=0;i<3;i++){var heart=Text(stage,"♥",x+193+18*i,5,20,i<state[b]?Coral:"#33475E",0,true);if(i==state[b]&&HudChanged(side*6,state[b]))Swell(heart,side*6,Coral,"#33475E");}
        Fit(stage,(10-state[b+1])+" summons left",x+245,11,13,Muted,145).TextAlignment=TextAlignment.Right;
        for(int i=0;i<5;i++){
            int xx=x+i*80;
            Box(stage,xx,37,77,32,"#16263D",null,4);
            Fit(stage,NativeCrests[i].Substring(0,3).ToUpper(),xx+7,44,12,CrestsInk[i],38);
            var amount=Fit(stage,state[b+2+i].ToString(),xx+41,40,17,White,29);amount.TextAlignment=TextAlignment.Right;
            if(HudChanged(side*6+1+i,state[b+2+i]))Swell(amount,side*6+1+i,CrestsInk[i]);
        }
    }
    bool hudLate;int[] hudSeen;DateTime[] hudWhen;
    bool HudChanged(int k,int now){
        if(testing)return false;
        if(hudSeen[k]!=now){hudSeen[k]=now;hudWhen[k]=InShot?DateTime.MinValue:DateTime.UtcNow;}
        return (DateTime.UtcNow-hudWhen[k]).TotalSeconds<.7;
    }
    void Swell(TextBlock t,int k,string ink,string rest=null){
        double gone=(DateTime.UtcNow-hudWhen[k]).TotalSeconds;var zoom=new ScaleTransform();t.RenderTransform=zoom;t.RenderTransformOrigin=new Point(.7,.5);
        var tone=new SolidColorBrush(Col(ink));t.Foreground=tone;var late=TimeSpan.FromSeconds(-gone);
        var grow=new System.Windows.Media.Animation.DoubleAnimation(1.7,1,TimeSpan.FromSeconds(.7)){BeginTime=late,EasingFunction=new System.Windows.Media.Animation.CubicEase()};
        // A lost heart goes grey by itself. Nothing else may redraw the header before the next order.
        if(rest!=null)tone.BeginAnimation(SolidColorBrush.ColorProperty,new ColorAnimation(Col(ink),Col(rest),TimeSpan.FromSeconds(.7)){BeginTime=late});
        zoom.BeginAnimation(ScaleTransform.ScaleXProperty,grow);zoom.BeginAnimation(ScaleTransform.ScaleYProperty,grow);
    }
    void DrawBoard(){
        int cmd=Current,who=cmd<0?-1:Cmd(cmd,1),pos=cmd<0?-1:Cmd(cmd,3);
        var ghost=new HashSet<int>();var targets=new HashSet<int>();
        if(Phase==2){ghost.UnionWith(netPreview);pos=Anchor;}
        if(Phase==3||Phase==5||Phase==2)foreach(int j in Phase==2?groups.Select(g=>g[0]):groups[sel])targets.Add(Cmd(j,3));
        DirectTargets(targets);
        Box(stage,BX-6,BY-6,Tile*19+10,Tile*13+10,"#060D19","#4B607B",9);
        for(int i=0;i<19;i++)Center(((char)('A'+i)).ToString(),BX+Tile*i,BY-19,Tile,11,Muted);
        for(int i=0;i<13;i++)Center((i+1).ToString(),BX-32,BY+Tile*i+13,26,12,Muted);
        int[] pieces=Enumerable.Repeat(-1,247).ToArray();
        for(int i=0;i<22;i++)if(Unit(i,0)!=0)pieces[Unit(i,2)]=i;
        for(int p=0;p<247;p++){
            int cell=p,side=state[64+p]-1,x=BX+(p%19)*Tile,y=BY+(p/19)*Tile;
            bool next=ghost.Contains(p),target=targets.Contains(p);
            string baseColor=next?(Blocked?"#802339":"#7E5F32"):side==0?"#1E5660":side==1?"#693B4A":(realm==0?(p%2==0?"#16273E":"#142237"):p%2==0?realms[realm].a:realms[realm].b);
            string rim=next?(Blocked?"#FF869C":Gold):side==0?"#398690":side==1?"#A25768":realm==0?"#22364D":realms[realm].edgeA;
            var b=Box(stage,x,y,43,43,baseColor,rim,4);
            if(side!=-1||next){
                b.Background=new LinearGradientBrush(Col(next?(Blocked?"#B43B50":"#AD8543"):side==0?"#306E73":"#834957"),Col(baseColor),62);
                Line(stage,x+5,y+3,x+37,y+3,next?"#AAFFDC88":"#44D3F9FF",1.3);
                if(p!=114&&p!=132)Box(stage,x+18,y+18,7,7,"#25FFFFFF",null,3);
            }else if((p%19)%3==0&&(p/19)%3==0)Box(stage,x+19,y+19,4,4,"#415873",null,2);
            if(!priorRules&&(state[628+p/31]&(1<<(p%31)))!=0)Ring(stage,x+21,y+21,13,Teal,2);
            if(target&&!next)Ring(stage,x+21,y+21,6,Phase==2?"#667CA5":Gold,1.8);
            int k=pieces[p];
            if(p==114||p==132){
                Ring(stage,x+21,y+21,17,SideColors[side],1.6);
                Center("♛",x,y+1,43,26,White);
            }else if(k>=0){
                string accent=SideColors[Unit(k,1)];
                Box(stage,x+1,y+1,41,41,Dark,accent,7).BorderThickness=new Thickness(2);
                if(Sphere(k)){
                    Ring(stage,x+21,y+21,13,Gold,6);
                    Ring(stage,x+21,y+21,5,Gold,3);
                }else if(ShowStand(Unit(k,0)))Pic(stage,StandPath(Unit(k,0)),x+2,y+2,39,39);
                else Face(Unit(k,0),x+4,y+4,35,34,4);
                Box(stage,x+18,y+26,24,16,"#F0061120",null,4);
                Center(Unit(k,3).ToString(),x+18,y+25,24,11,accent);
                if(Unit(k,8)==1||Unit(k,9)==1){
                    Box(stage,x+1,y+1,14,15,Dark,null,3);
                    Center(Unit(k,8)==1?"↑":"↓",x+1,y,14,11,White);
                }
            }
            if(k>=0&&who==k||p==pos){
                var outline=Box(stage,x-1,y-1,45,45,"Transparent",p==pos?Gold:White,6);
                outline.BorderThickness=new Thickness(2.5);
                if(next&&p==pos)Center("✦",x,y+4,43,23,Gold);
            }else if(p==state[9]){
                var pulse=Box(stage,x,y,43,43,"#AAFFF2C4",Gold,5);
                pulse.BeginAnimation(OpacityProperty,new DoubleAnimation(.8,0,TimeSpan.FromMilliseconds(540)));
            }
            if(Phase==2||k>=0||side!=-1||target||next){
                var hit=Box(stage,x,y,43,43,"Transparent");hit.Cursor=Cursors.Hand;
                if(k>=0)hit.ToolTip=PieceName(k)+"\n"+StatsLine(k)+"\n"+Rules(Unit(k,0));
                if(p==114||p==132)hit.ToolTip=Player(side)+" • Monster Lord";
                hit.MouseLeftButtonUp+=(s,e)=>BoardClick(cell);
            }
        }
        if(!Broad)Fit(stage,NetHint(),32,686,17,White,834);
    }
    string PieceName(int i){
        int id=Unit(i,0);return Sphere(i)?"Ra • Sphere Mode":id==0?"Departed":id==400?"Cyber Twin Dragon":id==401?"Insect Token":id==363?"Ponix Token":id>=364&&id<=370?tokenNames[id-364]:FindCard(id).name;
    }
    bool Sphere(int k){return k>=0&&rulesAge<=1&&state[606+k]==1;}
    string StatsLine(int i){return Unit(i,3)+" HP     "+Unit(i,4)+" ATK     "+Unit(i,5)+" DEF";}
    static readonly Dictionary<int,string> v5Text=ReadList("RulesV5.tsv").ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
    static readonly Dictionary<int,string> v4Text=ReadList("RulesV4.tsv").ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
    static readonly Dictionary<int,string> v3Text=ReadList("RulesV3.tsv").ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
    static readonly Dictionary<int,string> previousText=ReadList("RulesV2.tsv").ToDictionary(r=>int.Parse(r[0]),r=>r[1]);
    string Rules(int id){return id==400?"Attack twice per turn. Pay 3 Magic and sacrifice an adjacent Cyber Dragon to become Cyber End Dragon.":id==401?"Insect Queen’s Beast token.":id==363?"On defeat, deal 10 damage to the nearest vulnerable enemy.":id>=364&&id<=370?tokenNames[id-364]:(rulesAge==1?v5Text:rulesAge==2?v4Text:rulesAge==3?v3Text:priorRules?previousText:NativeText)[id];}
    void RollPanel(){
        int n=0,side=state[1],idx=16+side*22;
        for(int i=0;i<15;i++){
            int j=i,x=905+i%3*118,y=144+i/3*91,id=deck[side*15+i];
            var c=FindCard(id);bool used=state[idx+7+i]>0,on=(mask&(1<<i))!=0;if(on)n++;
            Box(stage,x,y,111,85,on?"#214456":"#132338",i==rollCursor?White:on?Teal:"#324962",6).BorderThickness=new Thickness(i==rollCursor?2:1);
            Pictured(id,x+5,y+5,101,50,5);
            Box(stage,x+6,y+6,30,18,Dark,null,4);
            Center("L"+c.r[3],x+6,y+7,30,11,Gold);
            Fit(stage,c.name,x+6,y+59,12,on?Teal:White,100);
            if(on){Box(stage,x+85,y+5,21,21,Teal,null,12);Center("✓",x+85,y+5,21,14,Dark);}
            if(used){
                Box(stage,x,y,111,85,"#DA071020",null,6);
                Center(state[idx+7+i]==1?"In play":state[idx+7+i]==3?"Banished":"Graveyard",x,y+29,111,14,Muted);
            }
            var hit=Box(stage,x,y,111,85,"Transparent");hit.Cursor=Cursors.Hand;
            hit.ToolTip=c.name+"\n"+c.Stats+"\n"+Rules(id)+"\n"+string.Join("    ",c.r[10].Split(','));
            hit.MouseLeftButtonUp+=(s,e)=>{if(!CPU)ToggleDie(j);};
        }
        Button(stage,CPU?"Choosing dice…":"Roll     "+n+" / 3",905,607,347,49,()=>{if(!CPU)ToggleDie(15);},rollCursor==15,n==3);
        if(rollScores!=null){
            Button(stage,"‹ Q",905,666,46,33,()=>ChooseFocus(Priority-1));
            Button(stage,focusNames[Priority]+"    ·    Best three",958,666,239,33,()=>ChooseFocus(Priority),!customRoll);
            Button(stage,"E ›",1204,666,47,33,()=>ChooseFocus(Priority+1));
            Center(RollEstimate(),904,706,348,13,Teal);
        }else if(rollCursor<15){
            var c=FindCard(deck[side*15+rollCursor]);Fit(stage,c.name+"    •    "+c.Stats,905,670,13,Teal,350);
            Text(stage,string.Join("  ",c.r[10].Split(',')),905,695,13,Muted,350);
        }else Text(stage,"Clear a checked die to replace it. Match two Summon faces of the same level.",905,673,15,Muted,347);
    }
    void PlacementPanel(){
        int n=groups.FindIndex(g=>Cmd(g[0],3)==Anchor);
        int count=n<0?0:groups[n].Count;
        string ink=Blocked?"#FF94A2":Teal;
        Line(stage,905,330,1251,330,"#41556D");
        Fit(stage,"SUMMON   /   "+Coord(Anchor),905,348,15,White,173);
        Fit(stage,Blocked?"UNAVAILABLE":"READY",1078,348,15,ink,172).TextAlignment=TextAlignment.Right;
        Box(stage,905,381,346,146,"#0B1729","#334C67",8);
        int x=netPreview.Min(p=>p%19)+netPreview.Max(p=>p%19),y=netPreview.Min(p=>p/19)+netPreview.Max(p=>p/19);
        foreach(int p in netPreview){
            int px=1066+13*(2*(p%19)-x),py=442+13*(2*(p/19)-y);
            Box(stage,px,py,24,24,Blocked?"#802339":"#866130",Blocked?ink:Gold,4);
            if(p==Anchor)Center("✦",px,py+1,24,15,White);
        }
        Button(stage,"↶   Q  /  L1",905,538,166,40,()=>{if(!CPU)MoveNet(0,0,-1);});
        Button(stage,"E  /  R1   ↷",1085,538,166,40,()=>{if(!CPU)MoveNet(0,0,1);});
        Button(stage,"‹",905,589,40,40,()=>Pattern(-1));
        Button(stage,"›",1211,589,40,40,()=>Pattern(1));
        Center(count==0?"Nearest legal square":Blocked?"Try a legal pattern":"Pattern   "+(choice+1)+" / "+count,948,599,260,15,Gold);
        Center("Space   •   "+(count==0?"Snap to path":count==1&&!Blocked?"Other square":"Change pattern")+"      D   •   Suggest",905,642,346,14,Muted);
        var place=Button(stage,CPU?"Thinking…":Blocked?"Move to a legal position":"Summon at "+Coord(Anchor),905,678,346,50,()=>{if(!CPU&&!Blocked)Execute(legalNet);},true,!CPU&&!Blocked);
        if(Blocked||CPU){place.IsHitTestVisible=false;place.Opacity=.56;}
    }
    void Orders(){
        int current=Current,k=Cmd(current,1),id=0;
        if(Phase==4&&Cmd(current,2)>=0&&(state[11]==0||state[2]!=Unit(k,1)))k=Cmd(current,2);
        if(k>=0)id=Unit(k,0);
        else if(Phase==1&&Cmd(current,0)==1)id=Cmd(current,6)<0?371:deck[state[1]*15+Cmd(current,6)];
        else if(Phase==2)id=state[7]<0?371:deck[state[1]*15+state[7]];
        else if(Phase==5){k=state[10];id=k<0?0:Unit(k,0);}
        if(id!=0){
            Face(id,905,145,86,86,8);
            var card=FindCard(id);
            var tx=Text(stage,k>=0?PieceName(k):card.name,1004,146,17,White,247,true,"Georgia");tx.Height=45;
            Fit(stage,k>=0?StatsLine(k):card.Stats,1004,192,14,Teal,247);
            string status=k>=0?Coord(Unit(k,2))+"     "+(Unit(k,8)>0?"Flying  ":"")+(Unit(k,9)>0?"Tunnel  ":"")+(Unit(k,11)>0?"Anti-air  ":"")+(Unit(k,10)>0?"Skill used":""):"Level "+card.r[3]+"   /   "+card.r[4];
            Fit(stage,status,1004,213,13,Gold,247);
            AbilityText(stage,Rules(id),905,243,15,346,80);
        }else{
            Text(stage,Phase==5?"Resolve a power":Phase==1?"Keep your crests":"Pass to "+Player(1-state[1]),905,155,23,White,346,true,"Georgia");
            Text(stage,Phase==5?Msg(-1):Phase==1?"Skip the summon and proceed to orders.":"Unused crests carry over. Temporary effects expire at the end of the turn.",905,200,16,Muted,336);
        }
        if(Phase==2){PlacementPanel();return;}
        int total=groups.Count,start=Math.Max(0,Math.Min(sel-2,total-5));
        string caption=Cmd(current,0)==21||Cmd(current,0)==22?"PROTECT OR PASS":"COMMANDS";
        Fit(stage,caption+"     /     "+(sel+1)+" of "+total,905,335,13,Muted,254);
        Button(stage,"▲",1165,328,40,29,()=>{if(!CPU){walkAim=false;sel=Wrap(sel-1,total);choice=0;ArenaDraw();}});
        Button(stage,"▼",1210,328,40,29,()=>{if(!CPU){walkAim=false;sel=Wrap(sel+1,total);choice=0;ArenaDraw();}});
        for(int j=start;j<Math.Min(total,start+5);j++){
            int row=j,cmd=j==sel?current:groups[j][0],y=366+46*(j-start),actor=Cmd(cmd,1);
            bool on=j==sel;
            var bg=Box(stage,905,y,346,41,on?"#234452":"#14253A",on?Teal:"#324359",5);
            string prefix=Phase==3&&actor>=0?Coord(Unit(actor,2))+"   ":"";
            string cost=Cmd(cmd,5)>0?Cmd(cmd,5)+" "+NativeCrests[Cmd(cmd,4)]:"";
            Fit(stage,prefix+(Cmd(cmd,0)==4?"Move to "+Coord(Cmd(cmd,3)):Msg(cmd)),916,y+9,15,on?White:Muted,cost==""?319:235);
            if(cost!="")Fit(stage,cost,1152,y+10,14,CrestsInk[Cmd(cmd,4)],90).TextAlignment=TextAlignment.Right;
            var hit=Box(stage,905,y,346,41,"Transparent");hit.Cursor=Cursors.Hand;
            hit.MouseLeftButtonUp+=(s,e)=>{if(!CPU)PickGroup(row);};
        }
        int pos=Cmd(current,3),target=Cmd(current,2),choices=groups[sel].Count;
        string aim=target>=0?PieceName(target):pos>=0?Coord(pos):"";
        if(choices>1){
            Button(stage,"‹",905,600,39,39,()=>{if(!CPU)CycleTarget(-1);});
            Button(stage,"›",1212,600,39,39,()=>{if(!CPU)CycleTarget(1);});
            aim=(choice+1)+" / "+choices+"     "+aim;
        }
        Center(aim,950,608,255,14,Gold);
        string estimate=Forecast(current);
        if(target>=0)Center(Coord(pos)+"     "+StatsLine(target),905,estimate==""?644:638,347,14,Muted);
        if(estimate!="")Center(estimate,905,656,347,14,Teal);
        if(Phase==3&&!CPU){
            Button(stage,"End turn  ·  Space",905,678,168,48,QuickEnd);
            Button(stage,"Confirm",1081,678,170,48,()=>Execute(Current),true,true);
        }else Button(stage,CPU?"Thinking…":"Confirm",905,678,346,50,()=>{if(!CPU)Execute(Current);},true,!CPU);
    }
    void ArenaDraw(){
        // The battle theme holds until the last strike has landed. One heart left on either side raises the stakes.
        bool brink=Phase!=6&&(state[16]==1||state[38]==1);
        Score(Phase==6&&!verdictDue?(Won?(career&&champion&&rivalId==1&&!exhibition?30:22):20):brink||verdictDue||rivalMatch&&!exhibition&&eventIndex>=12?21:19);
        stage.Children.Clear();stage.Background=B(FieldBg);
        if(Phase==0)drawer=false;
        if(Hall&&!paused){DiceHall();return;}
        if(Broad&&!flatBoard)DrawTable();else if(Broad){PaintSky(stage,0,0,1280,760);DrawBoard();}
        if(Broad){WideHud();if(Phase!=6)Dock();Overlay();return;}
        HeaderSide(0);HeaderSide(1);if(flatBoard)DrawBoard();else DrawTable();
        var shelf=Box(stage,884,0,396,760,"#101D30","#2A4059");shelf.Background=new LinearGradientBrush(Col("#FF15263C"),Col("#FF0B1626"),90);
        Fit(stage,"TURN "+state[0]+"  /  "+Player(state[2]).ToUpper(),907,26,13,SideColors[state[2]],118);
        Button(stage,fullView?"Close · F":"Full · F",1028,18,84,36,()=>{if(Phase!=6)ToggleOptions();},fullView);
        Button(stage,flatBoard?"3D · V":"2D · V",1118,18,80,36,()=>{if(Phase!=6)SwitchTable();});
        Button(stage,"Ⅱ",1206,18,45,36,()=>{if(Phase!=6){confirmLoss=false;notice="";paused=true;pausedRow=0;ArenaDraw();}});
        Text(stage,Phase==4&&state[11]!=0?"Resolve effect":Phases[Phase],904,63,29,White,350,true,"Georgia");
        Line(stage,905,117,1251,117,"#41556D");
        if(Phase==0)RollPanel();else if(Phase!=6)Orders();
        if(Phase==2){
            Glyph(stage,"D-pad",31,720,"Move");Glyph(stage,"L1 / R1",145,720,"Rotate");Glyph(stage,"S",280,720,"Pattern");
            Glyph(stage,"X",394,720,"Summon");Glyph(stage,"O",512,720,"Back");
            Text(stage,"Arrows   Move     Q / E   Rotate     V   View",604,724,14,Muted);
        }else{
        Glyph(stage,"X",31,720,"Select");Glyph(stage,"O",142,720,Phase==2?"Back":"Pause");Glyph(stage,"T",252,720,"Auto action");
        Glyph(stage,"S",405,720,Phase==0?"Roll":Phase==3?"End turn":Phase==2?"Back":Phase==4?(state[11]>0?"Decline":"Take hit"):"Skip");
        Text(stage,Phase==0?"Q / E   Priority     D   Auto roll":Phase==3?(walkAim?"D-pad   Move      Enter   Confirm      Esc   Cancel":"Q / E   Unit     ← →   Target     C / L3   Move"):"↑ ↓   Browse     ← →   Target     D   Auto",528,724,14,Muted);
        }
        Overlay();
    }
    // Pause menu and result, over whichever board layout is in use.
    void Overlay(){if(paused)PauseScreen();else if(Phase==6&&!verdictDue)ResultScreen();}
    void ArenaTest(bool sheets=true){
        testing=true;fullView=artLists=anime=false;callMode=0;sharpCpu=true;SetRealm(0);lords[0]=lords[1]=0;using(var bankTest=new SoundBank(true))bankTest.Verify();NativeSetup();SetupDraw();Snapshot("arena-pool");
        ArenaKeys(16);ArenaKeys(4096);ArenaKeys(1);Snapshot("arena-audio");
        ArenaKeys(1024);ArenaKeys(2048);ArenaKeys(16384);ArenaKeys(1);
        if(!soundRoom||ClipId(audioPreview)!=108)throw new Exception("Cue navigation");
        ArenaKeys(4);ArenaKeys(8);ArenaKeys(16384);ArenaKeys(4096);
        if(!animeRoom||themeCursor!=6)throw new Exception("Anime jukebox navigation");
        Snapshot("arena-jukebox");ArenaKeys(1024);
        if(themeCursor!=16||SceneTrack(15)!=10)throw new Exception("Soundtrack pages");
        Snapshot("sound-duel");ArenaKeys(8);ArenaKeys(2);Silence();
        if(soundRoom||!setup)throw new Exception("Audio exit");
        File.WriteAllLines("../lab/figures.tsv",libraryIDs.Select(id=>id+"\t"+(FindCard(id).mesh?"Workshop":FindCard(id).r[4]=="Item"?"Item":Sculpted(id)?"Native":Proxy(FindCard(id),id))));
        foreach(var c in cards.Where(q=>NativeText.ContainsKey(q.id))){
            if(!c.Illustration||Sculpture(c.id).Bounds.IsEmpty)throw new Exception("Missing figure "+c.id);
        }
        foreach(int id in new[]{400,401}){
            Action<double,double> motion;
            var body=Living(id,out motion);
            if(motion!=null)motion(.6,.5);
            var activeForm=Perform(id);activeForm.pose(new Beat{strike=.8,clock=.43});
            if(body.Bounds.IsEmpty||activeForm.root.Bounds.IsEmpty||Rules(id).Length==0)
                throw new Exception("Workshop transformation "+id);
        }
        OpenViewer(371);Snapshot("guest-viewer");ViewKeys(16);Snapshot("guest-print");ViewKeys(2);
        if(Sculpture(999).Bounds.IsEmpty)throw new Exception("Sphere model");
        // Old replays must also resave under the previous version.
        var previousDeck=deck;var previousSchools=(int[])schools.Clone();
        ArenaKeys(32);if(!inspecting)throw new Exception("Figure viewer");
        ArenaKeys(1024);ArenaKeys(16384);ArenaKeys(2048);ArenaKeys(1);ArenaKeys(4);ArenaKeys(8);
        OpenViewer(203);Snapshot("arena-viewer");ArenaKeys(2);
        foreach(int id in new[]{215,216,217,218,219,220,256,257,258,272,328,204,205,206,214,226,227,228,229,230,344,347,348,349,350,351,35,80,81,224,225,243,244,245,296,118,283,192}){
            OpenViewer(id);Snapshot("arena-figure"+id);ArenaKeys(2);
        }
        if(inspecting||InShot||!setup||!deck.SequenceEqual(previousDeck))throw new Exception("Preview exit");
        int[] sampleDeck=Presets[0].Concat(Presets[1]).ToArray();
        if(arena_start(583,sampleDeck,30,4)==0)throw new Exception("Legacy rules");
        int[] oldState=new int[32000];arena_read(oldState,oldState.Length);
        int first=oldState[6];arena_step(first);int used=arena_read(oldState,oldState.Length);
        WriteRecord(ArenaFile,new List<int>{0x44444D02,583,0}.Concat(sampleDeck).Concat(new[]{first}).ToList());
        LoadMatch();
        if(!priorRules||!state.Take(used).SequenceEqual(oldState.Take(used)))throw new Exception("Old replay");
        SaveMatch();if(ReadRecord(ArenaFile)[0]!=0x44444D02)throw new Exception("Old save version");
        foreach(int previous in new[]{1,2,3}){
            int version=0x44444D06-previous;
            if(arena_start(583,sampleDeck,30,previous)==0)throw new Exception("Prior engine load");
            arena_read(oldState,oldState.Length);
            first=oldState[6];arena_step(first);used=arena_read(oldState,oldState.Length);
            WriteRecord(ArenaFile,new List<int>{version,583,0}.Concat(sampleDeck).Concat(new[]{first}).ToList());
            LoadMatch();
            if(rulesAge!=previous||!state.Take(used).SequenceEqual(oldState.Take(used)))throw new Exception("Prior replay divergence");
            SaveMatch();if(ReadRecord(ArenaFile)[0]!=version)throw new Exception("Replay upgrade");
        }
        deck=previousDeck;schools=previousSchools;setup=true;history.Clear();if(sheets)ModelChecks();
        foreach(string key in Directory.GetFiles("Figures","*.fig")){
            var puppet=new Puppet(System.IO.Path.GetFileNameWithoutExtension(key));
            for(int f=1;f<57;f++)puppet.Sample(f);
        }
        films.Enqueue(new Film{a=999,previous=245,side=0,summon=true,title="Ra • Sphere Mode"});
        films.Enqueue(new Film{a=203,b=82,side=0,loss=20,title="Hyozanryu"});
        films.Enqueue(new Film{a=51,side=1,death=true,title="Kuriboh"});
        films.Enqueue(new Film{a=4,side=0,summon=true,title="Baby Dragon"});
        films.Enqueue(new Film{a=1,side=0,summon=true,title=FigureName(1)});
        NextShot();Snapshot("arena-select");
        File.Copy("../lab/arena-summon.png","../lab/arena-dragon.png",true);
        setup=false;
        seed=1234567;
        if(arena_start(seed,deck,30)==0)throw new Exception("Showcase init");
        ReadArena();
        for(int t=0;t<100&&Phase!=6;t++){
            if(state[0]>=9&&Phase==3){
                ArenaDraw();Snapshot("arena-figures");break;
            }
            if(arena_step(state[6])==0)throw new Exception("Showcase command");
            ReadArena();
        }
        setup=true;
        foreach(var preset in Presets)if(!arena_start_ok(preset))throw new Exception("Invalid preset");
        swapping=true;browse=libraryIDs.Length-1;SetupDraw();swapping=false;
        // The damage estimate must agree with the rules' own wording on every defence.
        int forecasts=0;
        for(uint q=0;q<40;q++){
            var pools=Presets[q%Presets.Length].Concat(Presets[(q*7+3)%Presets.Length]).ToArray();
            if(arena_start(9000+q,pools,30)==0)throw new Exception("Estimate setup");ReadArena();
            for(int n=0;n<600&&Phase!=6;n++){
                if(Phase==4)for(int j=0;j<state[5];j++){
                    string words=Msg(j);int open;
                    if(Cmd(j,0)!=8||!words.StartsWith("Take "))continue;
                    if(arena_forecast(j,0,out open)==0||words!="Take "+open+" damage")throw new Exception("Estimate "+words+" / "+open);
                    forecasts++;
                }
                if(arena_step(state[6])==0)throw new Exception("Estimate step");ReadArena();
            }
        }
        if(forecasts<100)throw new Exception("Estimates checked "+forecasts);
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();
        if(arena_start(seed,deck,30)==0)throw new Exception("Arena init");
        setup=false;localTwo=false;ReadArena();ArenaDraw();Snapshot("arena-roll");
        ArenaKeys(1);if(Phase!=1)throw new Exception("Roll");
        ArenaKeys(1);if(Phase!=2)throw new Exception("Pick");Snapshot("arena-net");
        int[] firstNet=netPreview.OrderBy(p=>p).ToArray();
        int mark=history.Count;
        ArenaKeys(16384);
        if(!firstNet.Select(p=>p+1).SequenceEqual(netPreview.OrderBy(p=>p)))throw new Exception("Net translation");
        ArenaKeys(8192);ArenaKeys(4096);ArenaKeys(2048);
        if(Blocked||legalNet!=0)throw new Exception("Translation changed pattern");
        ArenaKeys(8192);ArenaKeys(1);
        if(!Blocked||Phase!=2||history.Count!=mark||!netPreview.Contains(114))throw new Exception("Occupied Lord square");
        for(int i=0;i<8;i++)ArenaKeys(16384);
        if(!Blocked)throw new Exception("Disconnected");
        ArenaKeys(1);BoardClick(Anchor);SwitchTable();Snapshot("arena-blocked");
        if(history.Count!=mark||Phase!=2)throw new Exception("Illegal summon");
        ArenaKeys(1024);ArenaKeys(512);
        if(!firstNet.Select(p=>p+7).SequenceEqual(netPreview.OrderBy(p=>p)))throw new Exception("Net rotation");
        ArenaKeys(4);
        if(Blocked)throw new Exception("Path snap");
        SwitchTable();ArenaKeys(2);
        if(Phase!=1)throw new Exception("Placement cancel");
        ArenaKeys(1);ArenaKeys(4);
        int beforePattern=legalNet,square=Anchor;
        ArenaKeys(4);
        if(Blocked||legalNet==beforePattern||square!=Anchor)throw new Exception("Legal pattern cycling");
        ArenaKeys(8);
        if(Blocked||legalNet!=state[6])throw new Exception("Suggested net");
        int[] laid=(int[])netPreview.Clone();
        if(FoldMap(laid)==null)throw new Exception("Invalid face map");
        checkedOpening=false;Snapshot("arena-placement-preview");
        ArenaKeys(1);if(Phase!=3||laid.Any(p=>state[64+p]!=1))throw new Exception("Place");
        if(!checkedOpening)throw new Exception("Summon did not retain the selected layout");
        int seen=0;
        while(Phase!=6&&history.Count<500){
            int best=state[6];
            if(Phase==4&&seen==0){
                seen=1;ArenaDraw();Snapshot("arena-battle");SwitchTable();Snapshot("arena-flat");SwitchTable();SaveMatch();
                string msg=Msg(-1);int[] expected=state.Take(640+state[5]*13).ToArray();
                arena_step(best);LoadMatch();
                if(msg!=Msg(-1)||!state.Take(expected.Length).SequenceEqual(expected))throw new Exception("Resume mismatch");
            }
            if(Phase==3&&state[0]>=8&&groups.Count>1&&seen==0){ArenaDraw();Snapshot("arena-orders");}
            if(Phase==4&&state[0]==9){Execute(best);continue;}
            if(arena_step(best)==0)throw new Exception("Bad command");
            history.Add(best);ReadArena();
        }
        if(Phase!=6||seen==0)throw new Exception("No result");
        ArenaDraw();Snapshot("arena-result");
        File.WriteAllText("../lab/arena-ui.txt","Native duel completed, save restored. Turns "+state[0]+" commands "+history.Count+". Damage estimates checked "+forecasts);
        arena_start(seed,deck,30);history.Clear();ReadArena();paused=true;pausedRow=0;int rate=filmSpeed;ArenaKeys(2048);if(pausedRow!=4)throw new Exception("Board row");ArenaKeys(2048);if(pausedRow!=3)throw new Exception("Pause rows");
        ArenaKeys(1);if(!paused||filmSpeed!=(rate+1)%4)throw new Exception("Battle scene speed");
        for(int i=0;i<3;i++)PauseChoice(3);if(filmSpeed!=rate)throw new Exception("Speed cycle");paused=false;
        // A replay leaves the duel exactly as it was.
        {var before=state.Take(640).ToArray();int count=history.Count;lastStrike=new Film{a=14,b=57,side=0,loss=10,foeLoss=10,foeHp=10,foeMax=10,selfHp=20,selfMax=20,lethal=true,title="Flame Swordsman attacks Silver Fang"};
        tallyNext=history.Count+1;paused=true;ArenaDraw();ArenaKeys(4);
        if(InShot||replaying||!paused||history.Count!=count||!before.SequenceEqual(state.Take(640)))throw new Exception("Replay");paused=false;lastStrike=null;tallyNext=-1;}
        // The log follows a live duel, and a new one clears it.
        Execute(state[6]);if(InShot)EndShot(true);if(!Chronicled||chronicle.Count!=1||tallyPartial)throw new Exception("Battle log");
        // The Arena screen: every table and statue, both directions, and a clean exit.
        paused=false;setup=true;setupRow=0;SetupDraw();ArenaKeys(8192);if(setupRow!=5)throw new Exception("Arena button");
        ArenaKeys(1);if(!dressing)throw new Exception("Arena screen");
        for(int i=0;i<realms.Length;i++)ArenaKeys(16384);if(realm!=0)throw new Exception("Table cycle");
        ArenaKeys(4096);for(int i=0;i<lordNames.Length;i++)ArenaKeys(1024);ArenaKeys(4096);ArenaKeys(8192);
        if(lords[0]!=0||lords[1]!=lordNames.Length-1)throw new Exception("Lord cycle");
        ArenaKeys(16384);ArenaKeys(2);if(dressing||!setup)throw new Exception("Arena exit");setupRow=0;
        InterfaceTests();KeepingTests();ResultTests();TourTests();CloseDuel();testing=false;
    }
    static bool arena_start_ok(int[] pool){return arena_start(123,pool.Concat(pool).ToArray(),30)==1;}
}
