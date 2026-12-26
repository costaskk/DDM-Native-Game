using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

// Battle log and duel totals. Reads committed states only and is never saved.
partial class Studio {
    sealed class Entry{public int turn,side;public string text;}
    readonly List<Entry> chronicle=new List<Entry>();
    // Per side: damage taken, monsters lost, crests spent.
    readonly int[,] tally=new int[2,3];
    int tallyNext=-1;bool tallyPartial;
    bool Chronicled{get{return tallyNext==history.Count+1;}}
    void Chronicle(int[] old){
        if(tallyNext!=history.Count){
            // A new or resumed duel starts a fresh log.
            lastStrike=null;finisher=0;deeds.Clear();chronicle.Clear();Array.Clear(tally,0,tally.Length);tallyPartial=history.Count>1;
        }
        tallyNext=history.Count+1;
        for(int i=0;i<22;i++){
            int id=old[320+i*13];if(id<=0)continue;
            int side=old[321+i*13],now=Unit(i,0);
            tally[side,0]+=Math.Max(0,old[323+i*13]-(now==0?0:Unit(i,3)));
            if(now==0)tally[side,1]++;
        }
        for(int side=0;side<2;side++)for(int j=0;j<5;j++)tally[side,2]+=Math.Max(0,old[18+22*side+j]-state[18+22*side+j]);
        string words=Msg(-1);
        if(string.IsNullOrWhiteSpace(words)||words.StartsWith("Choose three dice")||chronicle.Count>0&&chronicle[chronicle.Count-1].text==words)return;
        chronicle.Add(new Entry{turn=old[0],side=old[3]==4&&words.Contains(" dealt ")?old[1]:old[2],text=words});
        if(chronicle.Count>400)chronicle.RemoveAt(0);
    }
    // The last few events, in the free corner above the board.
    void Feed(){
        if(!Chronicled||flatBoard||Phase==2)return;
        int n=Math.Min(3,chronicle.Count);
        for(int i=0;i<n;i++){
            var e=chronicle[chronicle.Count-n+i];int y=77+18*i;double fade=i==n-1?1:i==n-2?.72:.45;
            var dot=Box(stage,20,y+6,6,6,SideColors[e.side],null,3);dot.Opacity=fade;dot.IsHitTestVisible=false;
            var line=Fit(stage,e.text,33,y,13,White,390,i==n-1);line.Opacity=fade;line.IsHitTestVisible=false;
        }
    }
    // Side panels for the pause menu and the result.
    void ChroniclePanels(){
        if(!Chronicled||chronicle.Count==0)return;
        Box(stage,24,159,344,442,"#F0101F32","#34506C",14);Text(stage,"B A T T L E    L O G",46,179,12,Gold,300,true);
        int rows=Math.Min(16,chronicle.Count);
        for(int i=0;i<rows;i++){
            var e=chronicle[chronicle.Count-rows+i];int y=207+i*24;
            Text(stage,"T"+e.turn,46,y+1,11,SideColors[e.side],34,true);Fit(stage,e.text,82,y,13,i==rows-1?White:Muted,268,false).ToolTip=e.text;
        }
        Box(stage,912,159,344,442,"#F0101F32","#34506C",14);Text(stage,"D U E L    T O T A L S",934,179,12,Gold,300,true);
        Fit(stage,Player(0),934,210,14,SideColors[0],140);Fit(stage,Player(1),1094,210,14,SideColors[1],140).TextAlignment=TextAlignment.Right;
        string[] heads={"Hearts","Dice summoned","Damage taken","Monsters lost","Crests spent"};
        for(int k=0;k<5;k++){
            int y=246+k*66;int[] v=Enumerable.Range(0,2).Select(s=>k==0?Math.Max(0,state[16+22*s]):k==1?state[17+22*s]:tally[s,k-2]).ToArray();
            Text(stage,heads[k],934,y,13,Muted,300).TextAlignment=TextAlignment.Center;
            Text(stage,v[0].ToString(),934,y-4,22,White,90,true);Text(stage,v[1].ToString(),1144,y-4,22,White,90,true).TextAlignment=TextAlignment.Right;
            double total=Math.Max(1,v[0]+v[1]);const double W=300;
            double left=v[0]+v[1]==0?W/2:Math.Max(4,Math.Min(W-4,W*v[0]/total));
            Box(stage,934,y+30,left-1,5,SideColors[0],null,2);Box(stage,934+left+1,y+30,W-left-1,5,SideColors[1],null,2);
        }
        if(tallyPartial)Text(stage,"Log and last three totals count from when you resumed.",934,574,11,Muted,310);
    }
}
