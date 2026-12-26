using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

// Looking after a duel in progress: the question when the window closes, a last save if
// the game has to stop, and the previous save when the newest one is damaged.
partial class Studio {
    bool driven;                    // a lab run that plays itself never asks
    uint keptSeed;int keptSteps=-1; // what is already on disk
    void Kept(){keptSeed=seed;keptSteps=history.Count;}
    bool Unsaved{get{return native&&!setup&&!home&&!InStory&&!(rivalMatch&&exhibition)&&state.Length>640&&Phase!=6&&history.Count>0&&!(keptSeed==seed&&keptSteps==history.Count);}}
    bool Keep(){
        if(rivalMatch){replay=history.ToArray();if(!SaveTour())return false;Kept();return true;}
        try{SaveMatch();return true;}
        catch(Exception e){MessageBox.Show("This duel could not be saved.\n"+e.Message,"Dungeon Dice Monsters",MessageBoxButton.OK,MessageBoxImage.Warning);return false;}
    }
    // Another suspended duel would move to the backup file.
    bool Displaces(){
        if(rivalMatch||!File.Exists(ArenaFile))return false;
        try{return (uint)ReadRecord(ArenaFile)[1]!=seed;}catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}catch(InvalidDataException){return false;}
    }
    void AskBeforeClosing(object sender,System.ComponentModel.CancelEventArgs e){
        if(testing||driven||!Unsaved)return;
        string where=rivalMatch?"You can carry on from the tournament screen.":"You can carry on with Continue duel on the main menu.";
        if(Displaces())where+="\nIt takes the place of the duel you saved earlier, which is kept as a backup file.";
        var answer=MessageBox.Show(this,"Save this duel before closing?\n\n"+where,"Dungeon Dice Monsters",MessageBoxButton.YesNoCancel,MessageBoxImage.Question);
        if(answer==MessageBoxResult.Cancel||answer==MessageBoxResult.Yes&&!Keep())e.Cancel=true;
    }
    // After a fault: keep the duel if there is one. True when it was written.
    bool Rescue(){try{return !testing&&!driven&&Unsaved&&Keep();}catch(Exception){return false;}}
    bool recovered;
    // Reads a save. A damaged one is set aside and the save before it takes its place.
    int[] ReadSave(string path){
        recovered=false;
        try{return ReadRecord(path);}
        catch(InvalidDataException){
            if(!File.Exists(path+".bak"))throw;
            var older=ReadRecord(path+".bak");
            File.Copy(path,path+".damaged",true);File.Copy(path+".bak",path,true);recovered=true;return older;
        }
    }
    // A short note over any screen, such as the new volume.
    Border toast;
    void Toast(string words,double seconds=1.3){
        if(testing)return;
        if(toast!=null)stage.Children.Remove(toast);
        var t=toast=Put(stage,new Border{Background=B("#F0081322"),BorderBrush=B(Gold),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(15),Padding=new Thickness(20,6,20,7),IsHitTestVisible=false},0,18);
        t.Child=new TextBlock{Text=words,Foreground=B(White),FontFamily=new FontFamily("Segoe UI Semibold"),FontSize=16};
        t.Measure(new Size(1280,80));Canvas.SetLeft(t,640-t.DesiredSize.Width/2);
        var fade=new DoubleAnimation(1,0,TimeSpan.FromSeconds(.35)){BeginTime=TimeSpan.FromSeconds(seconds)};
        fade.Completed+=(s,e)=>{stage.Children.Remove(t);if(toast==t)toast=null;};t.BeginAnimation(UIElement.OpacityProperty,fade);
    }
    // Menus write their own saves here, never the player's.
    void KeepingTests(){
        string path="../lab/keeping-test.sav";foreach(var x in new[]{"",".bak",".damaged"})File.Delete(path+x);
        var data=Enumerable.Range(0,60).ToList();WriteRecord(path,data);data[5]=77;WriteRecord(path,data);
        if(ReadSave(path)[5]!=77||recovered)throw new Exception("Newest save");
        var raw=File.ReadAllBytes(path);raw[40]^=9;File.WriteAllBytes(path,raw);
        if(ReadSave(path)[5]!=5||!recovered||!File.Exists(path+".damaged"))throw new Exception("Earlier save");
        if(ReadSave(path)[5]!=5||recovered)throw new Exception("Repaired save");
        File.WriteAllBytes(path,raw);File.WriteAllBytes(path+".bak",raw);bool refused=false;try{ReadSave(path);}catch(InvalidDataException){refused=true;}
        if(!refused)throw new Exception("Damaged saves accepted");
        // A duel counts as unsaved from its first roll until it is saved, and again after the next order.
        var keep=(int[])deck.Clone();bool two=localTwo;deck=Presets[0].Concat(Presets[1]).ToArray();seed=99;native=true;home=false;rivalMatch=false;
        if(arena_start(seed,deck,30)==0)throw new Exception("Keeping start");history.Clear();setup=paused=false;ReadArena();
        if(Unsaved)throw new Exception("Fresh duel asks");Execute(state[6]);if(!Unsaved)throw new Exception("Duel in progress");
        paused=true;pausedRow=0;PauseChoice(2);if(setup||!confirmLoss)throw new Exception("Leave without asking");ArenaKeys(4096);if(confirmLoss)throw new Exception("Leave stays armed");
        SaveMatch();if(Unsaved)throw new Exception("Saved duel asks");paused=false;notice="";Execute(state[6]);if(!Unsaved)throw new Exception("Later order");
        history.Clear();setup=true;deck=keep;localTwo=two;ReadArena();SetupDraw();
        // Settings step both ways.
        int pace=filmSpeed;CycleFilms(-1);CycleFilms(1);if(filmSpeed!=pace)throw new Exception("Scene speed");
    }
}
