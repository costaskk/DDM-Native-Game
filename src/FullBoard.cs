using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

// The whole-screen board: the table fills the picture, a slim dock holds the current
// order, the full options slide in on request, and rolling has a screen of its own.
partial class Studio {
    static bool fullView=true;
    static bool drawer;bool peek;
    // The options drawer brings the side panel back beside a smaller, whole board.
    static bool Broad{get{return fullView&&!drawer;}}
    static double VW{get{return Broad?1280:880;}}
    static double VH{get{return Broad?610:603;}}
    static double VY{get{return Broad?66:75;}}
    static double Span{get{return Broad?23.6:22.35;}}
    static double Slope{get{return Broad?.775:.727;}}
    static double Swing{get{return Broad?4.5:9;}}
    static int BX{get{return Broad?222:32;}}
    static int BY{get{return Broad?93:97;}}
    bool Hall{get{return fullView&&Phase==0&&!CPU&&!peek&&!setup;}}
    int RollCols{get{return Hall?5:3;}}
    void SetFull(bool on){fullView=on;drawer=peek=false;SaveLook();if(!setup)ArenaDraw();}
    void ToggleOptions(){
        if(!fullView){SetFull(true);return;}
        if(Phase==0&&!CPU)peek=!peek;else drawer=!drawer;
        Cue(1);ArenaDraw();
    }
    void WideHud(){
        var bar=Box(stage,0,0,1280,72,"#0B1626");bar.Background=new LinearGradientBrush(Col("#F2132238"),Col("#E00A1424"),90);
        Line(stage,0,72,1280,72,"#55BBA778");
        HeaderSide(0);HeaderSide(1);
        string ink=SideColors[state[2]];
        Center("TURN "+state[0]+"   •   "+Player(state[2]).ToUpper(),430,7,420,13,ink);
        Center(Phase==4&&state[11]!=0?"Resolve effect":Phases[Phase],430,21,420,16,White);
        Button(stage,flatBoard?"3D · V":"2D · V",496,45,72,23,()=>{if(Phase!=6)SwitchTable();});
        if(Phase!=6)Button(stage,Phase==0&&!CPU?"Dice · F":drawer?"Close · F":"Options · F",576,45,104,23,ToggleOptions,drawer);
        Button(stage,"Ⅱ  Pause",688,45,84,23,()=>{if(Phase!=6)PauseDuel();});
    }
    void PauseDuel(){confirmLoss=false;notice="";paused=true;pausedRow=0;ArenaDraw();}
    // One line of orders under the board. The drawer holds the full panel.
    void Dock(){
        var bar=Box(stage,0,674,1280,86,"#0B1626");bar.Background=new LinearGradientBrush(Col("#F0142339"),Col("#FA081120"),90);
        Line(stage,0,674,1280,674,"#55BBA778");
        if(CPU){
            Text(stage,Player(state[2])+" is thinking…",28,690,20,SideColors[state[2]],0,true,"Georgia");Fit(stage,Phase==2?"":Msg(-1),28,720,14,Muted,820);
            Glyph(stage,"O",1090,700,"Pause   ·   Esc");return;
        }
        if(Phase==0){
            Text(stage,"Look over the board, then choose three dice.",28,696,20,White,0,true,"Georgia");
            Button(stage,"Choose dice     ·     F",990,690,262,50,()=>{peek=false;ArenaDraw();},true,true);return;
        }
        int current=Current,k=Phase==2?-1:Cmd(current,1),id=0;
        if(Phase==4&&Cmd(current,2)>=0&&(state[11]==0||state[2]!=Unit(k,1)))k=Cmd(current,2);
        if(Phase==2)id=state[7]<0?371:deck[state[1]*15+state[7]];
        else if(k>=0)id=Unit(k,0);
        else if(Phase==1&&Cmd(current,0)==1)id=Cmd(current,6)<0?371:deck[state[1]*15+Cmd(current,6)];
        else if(Phase==5){k=state[10];id=k<0?0:Unit(k,0);}
        if(id!=0){
            Pictured(id,20,682,74,56,6);
            Fit(stage,k>=0?PieceName(k):FindCard(id).name,104,681,16,White,268);
            Fit(stage,k>=0?StatsLine(k):FindCard(id).Stats,104,703,13,Teal,268);
            Fit(stage,Rules(id),104,721,12,Muted,268,false).ToolTip=Rules(id);
        }else{
            Fit(stage,Phase==5?"Resolve a power":Phase==1?"Keep your crests":"Pass to "+Player(1-state[1]),28,686,17,White,340).FontFamily=new FontFamily("Georgia");
            Fit(stage,Phase==5?Msg(-1):Phase==1?"Skip the summon and go to orders.":"Unused crests carry over.",28,712,13,Muted,340);
        }
        if(Phase==2){
            int n=groups.FindIndex(g=>Cmd(g[0],3)==Anchor),count=n<0?0:groups[n].Count;
            Button(stage,"↶   Q",396,686,84,42,()=>MoveNet(0,0,-1));Button(stage,"E   ↷",488,686,84,42,()=>MoveNet(0,0,1));
            Button(stage,"‹",596,686,40,42,()=>Pattern(-1));Button(stage,"›",812,686,40,42,()=>Pattern(1));
            Center(count==0?"Nearest legal square":Blocked?"Try a legal pattern":"Pattern   "+(choice+1)+" / "+count,640,697,168,14,Gold);
            Button(stage,"Suggest · D",876,686,116,42,()=>{PreviewNet(state[6]);ArenaDraw();});
            var place=Button(stage,Blocked?"Move to a legal square":"Summon at "+Coord(Anchor),1006,684,252,46,()=>{if(!Blocked)Execute(legalNet);},true,!Blocked);
            if(Blocked){place.IsHitTestVisible=false;place.Opacity=.56;}
            Center("Arrows  Move       Q / E  Rotate       Space  Pattern       Enter  Summon       Esc  Back       F  Options",396,737,862,12,Muted);
            Pill(NetHint(),640);return;
        }
        int total=groups.Count,verb=Cmd(current,0);
        Button(stage,"▲",396,682,36,26,()=>{walkAim=false;sel=Wrap(sel-1,total);choice=0;ArenaDraw();});
        Button(stage,"▼",396,711,36,26,()=>{walkAim=false;sel=Wrap(sel+1,total);choice=0;ArenaDraw();});
        Box(stage,440,682,330,55,"#1C3A49",Teal,7);
        string where=Phase==3&&Cmd(current,1)>=0?Coord(Unit(Cmd(current,1),2))+"   ":"";
        Fit(stage,where+(verb==4?"Move to "+Coord(Cmd(current,3)):Msg(current)),454,688,17,White,302);
        Fit(stage,(sel+1)+" of "+total+(verb==21||verb==22?"   •   protect or pass":""),454,713,12.5,Muted,170);
        if(Cmd(current,5)>0)Fit(stage,Cmd(current,5)+" "+NativeCrests[Cmd(current,4)],626,712,14,CrestsInk[Cmd(current,4)],130).TextAlignment=TextAlignment.Right;
        int pos=Cmd(current,3),target=Cmd(current,2),choices=groups[sel].Count;string aim=target>=0?PieceName(target):pos>=0?Coord(pos):"";
        if(choices>1){Button(stage,"‹",780,690,34,40,()=>CycleTarget(-1));Button(stage,"›",1006,690,34,40,()=>CycleTarget(1));aim=(choice+1)+" / "+choices+"    "+aim;}
        Center(aim,818,684,184,14,Gold);string estimate=Forecast(current);
        if(target>=0)Center(StatsLine(target),818,703,184,11,Muted);if(estimate!="")Center(estimate.Replace("Estimate   ","").Replace("   •   ","  •  "),786,720,248,12,Teal);
        if(Phase==3){
            Button(stage,"End turn",1050,684,99,46,QuickEnd);
            Button(stage,"Confirm",1155,684,104,46,()=>Execute(Current),true,true);
        }else Button(stage,"Confirm",1052,684,206,46,()=>Execute(Current),true,true);
        Center(walkAim?"Arrows / D-pad   Move cursor        Enter / Cross   Move here        Esc / Circle   Cancel":Phase==3?"Q / E  Unit     ↑ ↓  Action     ← →  Target     C / L3  Move     Space / □  End turn     D  Auto     F  Options":"↑ ↓  Order       ← →  Target       Space  "+(Phase==3?"End turn":Phase==4?(state[11]>0?"Decline":"Take hit"):"Skip")+"       D  Auto       F  All options       Esc  Pause",396,740,862,12,Muted);
        QuickOrders();
        string words=Msg(-1);
        if(!string.IsNullOrWhiteSpace(words)&&(!Chronicled||flatBoard))Pill(words,76);
    }
    void Pill(string words,double y){
        if(string.IsNullOrWhiteSpace(words))return;
        var pill=Put(stage,new Border{Background=B("#D8081322"),BorderBrush=B("#5564829C"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(13),Padding=new Thickness(16,3,16,4),IsHitTestVisible=false},0,y);
        pill.Child=new TextBlock{Text=words,Foreground=B(White),FontFamily=new FontFamily("Segoe UI Semibold"),FontSize=14,MaxWidth=1100,TextTrimming=TextTrimming.CharacterEllipsis};
        pill.Measure(new Size(1280,60));Canvas.SetLeft(pill,640-pill.DesiredSize.Width/2);
    }
    // Rolling: fifteen dice with their models, one large preview and the three chosen dice.
    void DiceHall(){
        Backdrop(stage,1010,330);int side=state[1],idx=16+side*22,picked=0;
        WideHud();
        Text(stage,"R O L L    /    "+Player(side).ToUpper(),30,86,13,SideColors[side],0,true);Text(stage,"Choose three dice",28,102,29,White,0,true,"Georgia");
        Fit(stage,"Two Summon faces of the same level open a die.",330,116,15,Muted,480);
        for(int i=0;i<15;i++){
            int j=i,x=30+i%5*161,y=150+i/5*137,id=deck[side*15+i];var c=FindCard(id);
            bool used=state[idx+7+i]>0,on=(mask&(1<<i))!=0,here=i==rollCursor;if(on)picked++;
            Card3(x,y,153,129,on||here,Gold);var edge=Box(stage,x,y,153,129,"Transparent",here?White:on?Teal:"#34506C",9);edge.BorderThickness=new Thickness(here||on?2:1);edge.IsHitTestVisible=false;
            Pictured(id,x+5,y+5,143,92,6);
            Box(stage,x+9,y+9,36,20,"#E30C1928",null,4);Text(stage,"LV "+c.r[3],x+13,y+11,11,Gold,0,true);
            Fit(stage,c.name,x+9,y+102,13,on?Teal:White,136);
            if(on){Box(stage,x+121,y+9,24,24,Teal,null,12);Center("✓",x+121,y+11,24,15,Dark);}
            if(used){Box(stage,x,y,153,129,"#D2071020",null,9);Center(state[idx+7+i]==1?"In play":state[idx+7+i]==3?"Banished":"Graveyard",x,y+52,153,16,Muted);}
            var hit=Box(stage,x,y,153,129,"Transparent");hit.Cursor=Cursors.Hand;hit.ToolTip=c.name+"\n"+c.Stats+"\n"+Rules(id);
            hit.MouseLeftButtonUp+=(s,e)=>ToggleDie(j);
        }
        // Chosen dice
        var chosen=Enumerable.Range(0,15).Where(i=>(mask&(1<<i))!=0).ToArray();
        for(int i=0;i<3;i++){
            int x=30+i*190;Box(stage,x,570,182,102,"#8C0A1526",i<chosen.Length?Teal:"#2C435C",10);
            if(i>=chosen.Length){Center("Die "+(i+1),x,608,182,15,Muted);continue;}
            var c=FindCard(deck[side*15+chosen[i]]);DieView(stage,c,x+2,576,90);
            var t=Text(stage,c.name,x+92,582,12.5,White,86,true);t.Height=52;t.TextTrimming=TextTrimming.CharacterEllipsis;
            int level=c.r[10].Split(',').Count(f=>f.StartsWith("summon",StringComparison.OrdinalIgnoreCase));Text(stage,level+" of 6 Summon",x+92,640,11,Gold,88);
        }
        Button(stage,"Roll     "+picked+" / 3",610,570,216,58,()=>ToggleDie(15),rollCursor==15,picked==3);
        Button(stage,"View the board · F",610,636,216,36,ToggleOptions);
        // Preview of the highlighted die
        int shown=deck[side*15+(rollCursor<15?rollCursor:chosen.Length>0?chosen[0]:0)];var card=FindCard(shown);
        Plate2(850,86,402,586);
        Text(stage,"LV "+card.r[3]+"    "+card.r[4].ToUpper(),872,102,13,Gold,0,true);OriginChip(shown,Original(shown)?1102:1078,98,true);
        var title=Fit(stage,card.name,870,125,card.name.Length>24?20:25,White,364);title.FontFamily=new FontFamily("Georgia");
        editSide=side;LivePreview(shown,868,164,366,248);
        Fit(stage,card.Stats,872,424,18,Teal,360);Fit(stage,AttackText(shown),872,451,13.5,elements[MoveOf(shown,false)[1]][1],360);
        AbilityText(stage,Rules(shown),872,480,15.5,358,96);
        var faces=card.r[10].Split(',');
        for(int i=0;i<6;i++){
            string f=faces[i];int j=Array.FindIndex(NativeCrests,n=>f.StartsWith(n,StringComparison.OrdinalIgnoreCase)),x=870+61*i;
            Box(stage,x,592,57,62,"#7A0A1526","#2C435C",7);
            CrestAmount(stage,card,f,x,597);
            Center(NativeCrests[j],x,631,57,11,CrestsInk[j]);
        }
        
        FocusBar();
        Glyph(stage,"X",30,720,"Select");Glyph(stage,"S",138,720,"Roll");Glyph(stage,"T",232,720,"Auto");Glyph(stage,"O",330,720,"Pause");
        Text(stage,"Q / E  or  L1 / R1   Priority      1–7   Pick      Space   Roll      D   Auto roll      F   Board",476,726,14,Muted,776).TextAlignment=TextAlignment.Right;
    }
    // Four gilded posts with a lit stone, and corner inlays, finish the edge of the table.
    static readonly Dictionary<string,Model3DGroup> trims=new Dictionary<string,Model3DGroup>();
    static Model3DGroup Trim(Realm look){
        Model3DGroup set;string stone=look.gem??Teal;if(trims.TryGetValue(look.rim+stone,out set))return set;
        set=new Model3DGroup();
        foreach(int a in new[]{-1,1})foreach(int b in new[]{-1,1}){
            double x=9.80*a,z=6.80*b;
            foreach(var part in new[]{Metal(-.62,-.10,.44,.44,"#1A2438",8),Metal(-.10,-.02,.46,.40,look.rim,8),Metal(-.02,.10,.30,.26,"#1A2438",8),Metal(.10,.16,.31,.24,look.rim,8),Metal(.18,.44,.10,.17,stone,6,true),Metal(.44,.68,.17,.0,stone,6,true)})set.Children.Add(Node(part,x,0,z));
        }
        for(int i=-2;i<=2;i++)foreach(int b in new[]{-1,1}){if(i%2!=0)continue;set.Children.Add(Node(Metal(-.24,-.17,.16,.09,stone,4,true),i*3.1,0,6.71*b));}
        foreach(int a in new[]{-1,1})foreach(double z in new[]{-3.4,3.4})set.Children.Add(Node(Metal(-.24,-.17,.16,.09,stone,4,true),9.71*a,0,z));
        set=anime?Drawn(set,.016):Flatten(set);set.Freeze();trims[look.rim+stone]=set;return set;
    }
    // Generated stone, so each table has a surface of its own.
    static readonly Dictionary<string,Brush> slabs=new Dictionary<string,Brush>();
    static Brush Slab(string kind,string color){
        Brush b;if(slabs.TryGetValue(kind+color,out b))return b;
        var c=Col(color);var r=new Random(kind.Length*31+color.GetHashCode()%97);const int N=128;
        var noise=new double[17,17];for(int i=0;i<17;i++)for(int j=0;j<17;j++)noise[i,j]=r.NextDouble();for(int i=0;i<17;i++){noise[16,i]=noise[0,i];noise[i,16]=noise[i,0];}
        Func<double,double,double> field=(u,v)=>{u=(u%1+1)%1*16;v=(v%1+1)%1*16;int i=(int)u%16,j=(int)v%16;double f=u-(int)u,g=v-(int)v;f=f*f*(3-2*f);g=g*g*(3-2*g);return (noise[i,j]*(1-f)+noise[i+1,j]*f)*(1-g)+(noise[i,j+1]*(1-f)+noise[i+1,j+1]*f)*g;};
        b=Pixels(N,N,(x,y)=>{
            double u=x/(double)N,v=y/(double)N,n=.6*field(u*.5,v*.5)+.4*field(u*1.5+.3,v*1.5),d=Math.Max(Math.Abs(u-.5),Math.Abs(v-.5))*2,q=Math.Abs(u-.5)+Math.Abs(v-.5),lum=.84+.34*n,up=0;
            if(kind=="marble"){double vein=Math.Abs(Math.Sin((u*2.2+v*1.3+n*2.6)*Math.PI));if(vein<.10)up=(.10-vein)*2.4;}
            else if(kind=="ember"){double crack=Math.Abs(field(u*.9,v*.9)-.5);if(crack<.028)return Argb(255,120+90*(1-crack/.028),42);lum*=.92;}
            else if(kind=="ice"){double shard=Math.Abs(Math.Sin((u*1.4-v*2.1+n*1.2)*Math.PI*1.5));if(shard<.07)up=.42*(1-shard/.07);lum+=.10*(1-v);}
            else if(kind=="moss"){if(field(u*1.1+.5,v*1.1)>.62)return Argb(56*lum+20,104*lum+14,58*lum+8);}
            else if(kind=="royal"){if(Math.Abs(q-.40)<.016||Math.Abs(q-.33)<.007)return Argb(214,168,86);}
            if(kind=="path"){ // inlay for a laid square
                if(Math.Abs(q-.41)<.014)up=.50;else if(q<.13)up=.36*(1-q/.13)+.08;if(d>.90)up=.30;
            }else if(d>.955)lum*=.70;
            return Argb((c.R*lum)*(1-up)+255*up,(c.G*lum)*(1-up)+255*up,(c.B*lum)*(1-up)+255*up);
        });
        slabs[kind+color]=b;return b;
    }
}
