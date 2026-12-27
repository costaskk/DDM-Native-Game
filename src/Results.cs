using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

// How a duel ends: the last strike plays out first, then the result opens with the
// figure that did the most, the totals and the next step. The pause menu lives here too.
partial class Studio {
    static bool sharpCpu=true;
    // The result waits here until the closing battle scene is over.
    bool verdictDue,verdictMoving;int resultRow;
    // Per monster, keyed by side*1000+id: damage dealt, monsters defeated, hearts taken.
    readonly Dictionary<int,int[]> deeds=new Dictionary<int,int[]>();int finisher;
    void Credit(int[] old,int verb,int src,int target){
        bool clash=verb>=8&&verb<=11||verb==16||verb==19||verb==20;
        if(src<0||!clash&&(verb!=6||target<0||src==target))return;
        int a=old[320+13*src],side=old[321+13*src];if(a<=0)return;
        if(target<0){
            int hearts=clash?old[16+22*(1-side)]-state[16+22*(1-side)]:0;if(hearts<=0)return;
            Deed(side,a)[2]+=hearts;if(Phase==6)finisher=a;return;
        }
        int b=old[320+13*target],foe=old[321+13*target];if(b<=0||foe==side)return;
        Strike(Deed(side,a),old,target);if(clash)Strike(Deed(foe,b),old,src);
    }
    void Strike(int[] d,int[] old,int k){
        bool gone=Unit(k,0)==0;d[0]+=Math.Max(0,old[323+13*k]-(gone?0:Unit(k,3)));if(gone)d[1]++;
    }
    int[] Deed(int side,int id){int[] d;int key=side*1000+id;if(!deeds.TryGetValue(key,out d))deeds[key]=d=new int[3];return d;}
    int Best(int side){
        // Hearts first, then defeats and damage. Without any, the strongest monster still standing.
        var top=deeds.Where(q=>q.Key/1000==side&&q.Value.Sum()>0).OrderByDescending(q=>q.Value[2]*60+q.Value[1]*15+q.Value[0]).Select(q=>q.Key%1000).FirstOrDefault();
        if(top>0)return top;
        int unit=Enumerable.Range(0,22).Where(i=>Unit(i,0)>0&&Unit(i,1)==side&&NativeText.ContainsKey(Unit(i,0))).OrderByDescending(i=>Unit(i,4)+Unit(i,3)).Select(i=>Unit(i,0)).FirstOrDefault();
        if(unit>0)return unit;
        return deck.Skip(side*15).Take(15).OrderByDescending(i=>{var c=FindCard(i);return AttackOf(c)+10*int.Parse(c.r[3]);}).First();
    }
    void Verdict(){
        // Called once, when nothing is left to play.
        verdictDue=false;if(setup||Phase!=6)return;
        RetireSave();resultRow=0;verdictMoving=!testing;ArenaDraw();verdictMoving=false;
        Cue(state[4]==2?109:Won?105:111);
    }
    bool Won{get{return state[4]!=2&&(localTwo&&!rivalMatch||state[4]==0);}}
    // A suspended duel that has now been finished leaves the Continue entry. A copy stays beside it.
    void RetireSave(){
        if(testing||rivalMatch||!File.Exists(ArenaFile))return;
        try{
            var data=ReadRecord(ArenaFile);
            if((uint)data[1]!=seed||!data.Skip(3).Take(30).SequenceEqual(deck))return;
            File.Copy(ArenaFile,"Saves/Native.finished.sav",true);File.Delete(ArenaFile);
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(InvalidDataException){}
    }
    string HowItEnded(){
        if(state[0]>240)return state[4]==2?"The turn limit was reached with equal hearts.":"The turn limit was reached. More hearts decided it.";
        if(finisher>0&&state[4]!=2)return FigureName(finisher)+" took the last heart on turn "+state[0]+".";
        return Msg(-1);
    }
    void ResultScreen(){
        bool won=Won,draw=state[4]==2;int side=draw?0:state[4],star=Best(side);string ink=draw?Teal:SideColors[side],tone=draw?White:won?Gold:Coral;
        var motion=new List<Action<double>>();
        var shade=Box(stage,0,0,1280,760,"#D8040B15");shade.Background=new RadialGradientBrush(new GradientStopCollection{new GradientStop(Col(won?"#C8204A5C":draw?"#C8223B57":"#C8482530"),0),new GradientStop(Col("#EE050B16"),.62),new GradientStop(Col("#FA03070F"),1)}){Center=new Point(.255,.5),GradientOrigin=new Point(.255,.5),RadiusX=.62,RadiusY=.86};
        motion.Add(t=>shade.Opacity=Smooth(t/.45));
        // Slow light behind the figure.
        var rays=Put(stage,new Canvas{Width=2,Height=2,IsHitTestVisible=false},327,392);var spin=new RotateTransform();rays.RenderTransform=spin;
        for(int i=0;i<14;i++){
            double a=i*Math.PI/7,b=a+(i%2==0?.20:.11);var fill=new RadialGradientBrush(Col(won?"#40FFD98C":draw?"#3096C8FF":"#30FF9C90"),Col("#00000000")){MappingMode=BrushMappingMode.Absolute,Center=new Point(0,0),GradientOrigin=new Point(0,0),RadiusX=370,RadiusY=370};
            rays.Children.Add(new Polygon{Points=new PointCollection{new Point(0,0),new Point(400*Math.Cos(a),400*Math.Sin(a)),new Point(400*Math.Cos(b),400*Math.Sin(b))},Fill=fill});
        }
        motion.Add(t=>{spin.Angle=t*5;rays.Opacity=Smooth((t-.2)/.8);});
        if(won)Streamers(motion);
        // The figure of the duel
        var left=Put(stage,new Canvas{Width=560,Height=640},48,72);
        int shown=star>=363&&star<=370?new[]{51,237,6,66,291,224,309,318}[Math.Min(7,star-363)]:star;
        int keepSide=editSide;editSide=side;LivePreview(shown,0,0,560,500,true,left);editSide=keepSide;
        var plate=Put(left,new Canvas{Width=560,Height=120},0,506);
        Text(plate,draw?"S T R O N G E S T    S T A N D I N G":"F I G U R E    O F    T H E    D U E L",0,0,12.5,Gold,560,true).TextAlignment=TextAlignment.Center;
        var name=Fit(plate,FigureName(star),0,20,30,White,560);name.FontFamily=new FontFamily("Georgia");name.TextAlignment=TextAlignment.Center;
        int[] did;deeds.TryGetValue(side*1000+star,out did);
        var line=Text(plate,did==null||did.Sum()==0?Player(side):Player(side)+(did[0]>0?"   •   "+did[0]+" damage":"")+(did[1]>0?"   •   "+did[1]+(did[1]==1?" defeat":" defeats"):"")+(did[2]>0?"   •   "+did[2]+(did[2]==1?" heart":" hearts"):""),0,62,15,ink,560,true);line.TextAlignment=TextAlignment.Center;
        var slide=new TranslateTransform();left.RenderTransform=slide;
        motion.Add(t=>{double q=Smooth((t-.15)/.6);left.Opacity=q;slide.X=-50*(1-q);plate.Opacity=Smooth((t-.75)/.4);});
        // Headline
        string kind=rivalMatch?(exhibition?"Exhibition":career?"Campaign":"Tournament"):localTwo?"Local duel":"Free duel";
        var small=Text(stage,(kind+"    /    turn "+Math.Min(240,state[0])).ToUpper(),660,64,13.5,Muted,560,true);
        var head=Text(stage,draw?"Draw":rivalMatch||!localTwo?(won?"Victory":"Defeat"):Player(state[4])+" wins",656,78,70,tone,580,true,"Georgia");
        head.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=26,ShadowDepth=0,Opacity=.75,Color=Col(won?"#C98A2C":draw?"#35628C":"#8C2A2A")};
        var zoom=new ScaleTransform(1,1,0,48);head.RenderTransform=zoom;
        motion.Add(t=>{double q=Smooth((t-.12)/.26);zoom.ScaleX=zoom.ScaleY=1+.7*(1-q);head.Opacity=q;small.Opacity=Smooth((t-.4)/.3);});
        var why=Fit(stage,HowItEnded(),660,166,17,White,576,false);motion.Add(t=>why.Opacity=Smooth((t-.45)/.3));
        // Totals
        var card=Put(stage,new Canvas{Width=580,Height=332},656,204);
        var face=Box(card,0,0,580,332,"#0B1829","#3E5A78",12);face.Background=new LinearGradientBrush(Col("#F0142740"),Col("#F00A1525"),90);
        Fit(card,Player(0),24,16,16,SideColors[0],240);Fit(card,Player(1),316,16,16,SideColors[1],240).TextAlignment=TextAlignment.Right;
        string[] heads={"Hearts left","Monsters summoned","Damage dealt","Monsters defeated","Crests spent"};
        for(int k=0;k<5;k++){
            int y=50+k*55;double when=.55+.11*k;
            // Losses on one side are the other side's work.
            int[] v=Enumerable.Range(0,2).Select(s=>k==0?Math.Max(0,state[16+22*s]):k==1?state[17+22*s]:k==4?tally[s,2]:tally[1-s,k-2]).ToArray();
            Text(card,heads[k],0,y+9,14,Muted,580).TextAlignment=TextAlignment.Center;
            var l=Text(card,"",24,y,26,White,130,true);var r=Text(card,"",426,y,26,White,130,true);r.TextAlignment=TextAlignment.Right;
            double max=Math.Max(1,Math.Max(v[0],v[1]));
            Box(card,24,y+36,262,5,"#22FFFFFF",null,2);Box(card,294,y+36,262,5,"#22FFFFFF",null,2);
            var p=Box(card,24,y+36,262,5,SideColors[0],null,2);var q2=Box(card,294,y+36,262,5,SideColors[1],null,2);
            motion.Add(t=>{
                double q=Smooth((t-when)/.6);l.Text=((int)Math.Round(v[0]*q)).ToString("N0");r.Text=((int)Math.Round(v[1]*q)).ToString("N0");
                p.Width=262*v[0]/max*q;Canvas.SetLeft(p,24+262-p.Width);q2.Width=262*v[1]/max*q;
            });
        }
        var rise=new TranslateTransform();card.RenderTransform=rise;motion.Add(t=>{double q=Smooth((t-.3)/.45);card.Opacity=q;rise.Y=34*(1-q);});
        if(tallyPartial)Text(stage,"Totals count from when you resumed this duel.",656,541,12,Muted,580).TextAlignment=TextAlignment.Center;
        // What next
        var foot=Put(stage,new Canvas{Width=580,Height=170},656,562);motion.Add(t=>foot.Opacity=Smooth((t-.9)/.35));
        if(rivalMatch){
            Fit(foot,tourNote,0,0,15.5,Teal,580).TextAlignment=TextAlignment.Center;
            Button(foot,exhibition?"Back to rivals":career?"Continue":"View tournament",0,28,CanReplay?372:580,54,ViewOutcome,true,true);
            if(CanReplay)Button(foot,"Last battle  ·  Space",384,28,196,54,Replay);
        }else{
            string[] choice=ResultChoices;for(int i=0;i<3;i++){int n=i;Button(foot,choice[i],i*196,8,188,54,()=>ResultChoice(n),i==resultRow,i==resultRow);}
            if(CanReplay)Button(foot,"Replay the last battle     ·     Space",0,72,580,38,Replay);
        }
        Glyph(stage,"X",656,712,"Select");if(CanReplay)Glyph(stage,"S",766,712,"Replay");
        Text(stage,rivalMatch?"Enter   Continue":"← →  Choose     Enter  Select     Esc  Main menu",880,716,14,Muted,356).TextAlignment=TextAlignment.Right;
        Play(motion,verdictMoving);
    }
    // Paper falls behind the panels for the winner.
    void Streamers(List<Action<double>> motion){
        var air=Put(stage,new Canvas{Width=1280,Height=760,ClipToBounds=true,IsHitTestVisible=false},0,0);var r=new Random(77);string[] inks={Gold,Teal,Coral,"#DCA2FF",White};
        for(int i=0;i<46;i++){
            double x=r.NextDouble()*1280,speed=70+70*r.NextDouble(),delay=-r.NextDouble()*2.2,sway=14+26*r.NextDouble(),phase=r.NextDouble()*6.28,turn=120+260*r.NextDouble();
            var slip=new Rectangle{Width=6+5*r.NextDouble(),Height=10+8*r.NextDouble(),Fill=B(inks[i%5]),RenderTransformOrigin=new Point(.5,.5)};
            var flip=new ScaleTransform();var tilt=new RotateTransform();var move=new TranslateTransform();slip.RenderTransform=new TransformGroup{Children={flip,tilt,move}};air.Children.Add(slip);
            motion.Add(t=>{
                double age=t-.5+delay+2.2;if(age<0){slip.Opacity=0;return;}
                double y=-30+age*speed;move.X=x+sway*Math.Sin(age*1.7+phase);move.Y=y;tilt.Angle=age*turn*.4;flip.ScaleY=Math.Cos(age*3.1+phase);slip.Opacity=.85*(1-Smooth((y-520)/240));
            });
        }
    }
    // Runs a set of poses while the current screen is up. Still frames jump to the end.
    void Play(List<Action<double>> motion,bool moving,Panel into=null){
        double start=moving?0:4;var clock=System.Diagnostics.Stopwatch.StartNew();
        Action<double> show=t=>{foreach(var m in motion)m(t);};show(testing?1.9:start);if(testing)return;
        var host=Put(into??stage,new Canvas{Width=0,Height=0},0,0);
        EventHandler frame=(s,e)=>{if(!InShot)show(start+clock.Elapsed.TotalSeconds);};
        host.Loaded+=(s,e)=>CompositionTarget.Rendering+=frame;host.Unloaded+=(s,e)=>CompositionTarget.Rendering-=frame;
    }
    // A short face-off opens a free duel. Any key or click moves straight on to the dice.
    Canvas opening;
    void CloseOpening(){var c=opening;opening=null;if(c!=null)stage.Children.Remove(c);}
    void Opening(){
        if(filmSpeed==3)return;
        var motion=new List<Action<double>>();var c=opening=Put(stage,new Canvas{Width=1280,Height=760,ClipToBounds=true},0,0);
        c.Background=new LinearGradientBrush(new GradientStopCollection{new GradientStop(Col("#FF0F3A48"),0),new GradientStop(Col("#FF060C18"),.5),new GradientStop(Col("#FF4A2028"),1)},8);
        c.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;CloseOpening();};c.Unloaded+=(s,e)=>{if(opening==c)opening=null;};
        int keepSide=editSide;
        for(int i=0;i<2;i++){
            int side=i,star=deck.Skip(i*15).Take(15).OrderByDescending(q=>{var k=FindCard(q);return (k.mesh?25:0)+AttackOf(k)+10*int.Parse(k.r[3]);}).First();
            var half=Put(c,new Canvas{Width=560,Height=640},i==0?40:680,60);editSide=i;LivePreview(star,0,20,560,470,false,half,i==0?54:-54); // face each other
            var name=Text(half,Player(i),0,506,46,SideColors[i],560,true,"Georgia");name.TextAlignment=TextAlignment.Center;
            Fit(half,FindCard(star).name,0,570,17,White,560).TextAlignment=TextAlignment.Center;
            var move=new TranslateTransform();half.RenderTransform=move;motion.Add(t=>{double q=Smooth(t/.42);move.X=(side==0?-1:1)*(430*(1-q)+26*t);half.Opacity=q;});
        }
        editSide=keepSide;
        var vs=Text(c,"VS",540,300,92,Gold,200,true,"Georgia");vs.TextAlignment=TextAlignment.Center;var zoom=new ScaleTransform(1,1,100,60);vs.RenderTransform=zoom;
        vs.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=30,ShadowDepth=0,Opacity=.9,Color=Col("#C98A2C")};
        motion.Add(t=>{double q=Smooth((t-.34)/.2);zoom.ScaleX=zoom.ScaleY=1+1.3*(1-q);vs.Opacity=q;c.Opacity=1-Smooth((t-1.95)/.35);if(t>2.3&&opening==c)CloseOpening();});
        Cue(101);Play(motion,true,c);
    }
    string[] ResultChoices{get{return new[]{"Rematch","Change dice","Main menu"};}}
    void ResultChoice(int i){
        resultRow=i;Cue(2);
        if(i==0){BeginFresh();}else if(i==1)NativeSetup();else CloseDuel();
    }
    void ResultKeys(int keys){
        if((keys&4)!=0){if(CanReplay)Replay();return;}
        if(rivalMatch){if((keys&3)!=0)ViewOutcome();return;}
        if((keys&2)!=0){CloseDuel();return;}
        if((keys&1)!=0){ResultChoice(resultRow);return;}
        int step=(keys&(16384|4096|1024))!=0?1:(keys&(8192|2048|512))!=0?-1:0;
        if(step!=0){Cue(1);resultRow=Wrap(resultRow+step,3);ArenaDraw();}
    }
    void PauseScreen(){
        Box(stage,0,0,1280,760,"#D6040B15");ChroniclePanels();
        var panel=Box(stage,388,159,504,CanReplay||Chronicled&&chronicle.Count>0?442:380,"#101F32","#BF9D68",16);panel.Background=new LinearGradientBrush(Col("#FF182E48"),Col("#FF0B1727"),90);
        Text(stage,"T U R N    "+state[0]+"    /    "+Player(state[2]).ToUpper(),388,177,12.5,Gold,504,true).TextAlignment=TextAlignment.Center;
        var title=Text(stage,"Duel paused",388,194,31,White,504,true,"Georgia");title.TextAlignment=TextAlignment.Center;
        string[] titles=rivalMatch?new[]{"Continue",exhibition?"Back to rivals":"Save and return to bracket",exhibition?"End exhibition":"Concede tournament"}:new[]{"Continue","Save and return home","Leave without saving"};
        for(int j=0;j<5;j++){int t=j;Button(stage,j==3?"Battle scenes     "+filmNames[filmSpeed]:j==4?"Board     "+(fullView?"Full screen board":"With side panel"):titles[j],441,248+47*j,398,41,()=>PauseChoice(t),j==pausedRow,j==pausedRow);}
        Text(stage,notice!=""?notice:priorRules?"This duel keeps the rules it was started with.":rivalMatch?(exhibition?"Exhibitions have no saves or prizes.":"Your place in the bracket is saved with the duel."):"A saved duel waits under Continue duel on the main menu.",420,489,13,notice==""?Muted:Gold,440).TextAlignment=TextAlignment.Center;
        if(CanReplay)Button(stage,"Replay last battle     ·     Space",441,541,398,38,Replay);
    }
}
