using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Media;

// Voices/<number>.wav is spoken when that monster attacks, and Sounds/<number>.wav is the sound it
// makes. SummonSound holds the separate summon lines. An original announcer is optional.
partial class Studio {
    static int callMode; // 0 the player's own clips, 1 the announcer where there is none, 2 off
    static readonly string[] callNames={"My clips","My clips + announcer","Off"};
    static readonly string[] clipKinds={".wav",".mp3",".m4a",".wma"};
    static int speechLanguage;
    static readonly string[] speechNames={"Auto  ·  EN / JA / EL","English","Japanese","Greek"};
    static readonly string[][] tags={new string[0],new[]{"EN","ENG"},new[]{"JA","JP","JPN"},new[]{"EL","GR","ELL","GRE"}};
    static string ClipOf(string folder,string stem){
        foreach(var ext in clipKinds){string f=folder+"/"+stem+ext;if(File.Exists(f))return f;}
        return null;
    }
    // A strict preference never falls through to an unlabelled or foreign voice.
    string Personal(string folder,int id){
        if(!Directory.Exists(folder))return null;
        var card=id>0&&NativeText.ContainsKey(id)?FindCard(id):null;
        var stems=new List<string>{id.ToString()};
        if(card!=null&&card.name.IndexOfAny(Path.GetInvalidFileNameChars())<0)stems.Add(card.name);
        foreach(int lang in speechLanguage==0?new[]{1,2,3}:new[]{speechLanguage})
            foreach(string tag in tags[lang])foreach(string stem in stems){
                string f=ClipOf(folder+"/"+tag,stem)??ClipOf(folder,stem+tag)??ClipOf(folder,stem+"."+tag);
                if(f!=null)return f;
            }
        if(speechLanguage==0)foreach(string stem in stems){var f=ClipOf(folder,stem);if(f!=null)return f;}
        return null;
    }
    string CallFile(int id,bool summon=false){
        if(callMode==2)return null;
        var own=Personal(summon?"SummonSound":"Voices",id);
        if(own==null&&summon&&(id==244||id==245)&&speechLanguage<=1)
            own=ClipOf("Sounds/Divine",id+"-EN");
        return own??(!summon&&callMode==1&&speechLanguage<=1?ClipOf("Voices/Announcer",id.ToString()):null);
    }
    static string SummonAccent(int id){
        if(id==244||id==245)return SoundFile(id);
        switch(id){
            case 16:case 17:case 18:case 19:case 20:case 116:case 120:case 127:case 322:return ClipOf("Sounds/Creatures","seal");
            case 2:case 54:case 55:case 124:case 125:case 126:case 292:case 315:case 334:case 335:case 359:return ClipOf("Sounds/Creatures","aura");
            case 180:case 347:case 348:case 349:case 350:return ClipOf("Sounds/Creatures","servo");
            default:return null;
        }
    }
    static string SoundFile(int id){
        var own=ClipOf("Sounds",id.ToString());if(own!=null)return own;
        if(id==244||id==245){
            var god=ClipOf("Sounds/Divine",id.ToString());if(god!=null)return god;
        }
        string stem;
        switch(id){
            case 16:case 17:case 18:case 19:case 20:case 116:case 120:case 127:case 322:stem="seal";break;
            case 2:case 292:case 315:case 335:case 359:stem="aura";break;
            case 54:case 55:case 125:case 191:case 333:case 334:case 347:case 350:stem="cleave";break;
            case 53:case 57:case 94:case 134:case 275:stem="snarl";break;
            case 124:case 180:case 336:case 349:stem="pulse";break;
            case 62:case 126:case 128:case 130:case 305:stem="bellow";break;
            case 51:case 169:case 214:case 274:case 344:stem="chirp";break;
            case 348:stem="servo";break;
            case 10:case 72:case 168:case 316:case 339:stem="ember";break;
            case 7:case 28:case 138:case 272:case 328:case 343:stem="wyvern";break;
            case 36:case 95:case 146:case 243:case 245:case 329:stem="thunder";break;
            case 113:case 133:case 163:case 182:case 289:stem="hydra";break;
            case 61:case 83:case 167:case 203:case 244:stem="stone";break;
            case 86:case 99:case 166:case 254:case 352:case 357:stem="dread";break;
            default:return null;
        }
        return ClipOf("Sounds/Creatures",stem);
    }
    MediaPlayer callDeck,soundDeck;
    void Shout(int id){PlayClip(CallFile(id),true);}
    // Clips are read ahead of the scene that needs them, away from the window's thread.
    static readonly Dictionary<string,KeyValuePair<DateTime,Task<short[]>>> clipsRead=new Dictionary<string,KeyValuePair<DateTime,Task<short[]>>>();
    static Task<short[]> ReadClip(string file){
        var stamp=File.GetLastWriteTimeUtc(file);KeyValuePair<DateTime,Task<short[]>> had;if(clipsRead.TryGetValue(file,out had)&&had.Key==stamp)return had.Value;
        if(clipsRead.Count>=80)clipsRead.Clear();var read=Task.Factory.StartNew(()=>SoundBank.Speech(file));clipsRead[file]=new KeyValuePair<DateTime,Task<short[]>>(stamp,read);return read;
    }
    void ClipsSoon(Film f){
        int id=f.a;if(f.death||f.skill||f.captured)return;
        if(testing||sound==null||!sound.Available||sound.level==0)return;
        foreach(var file in f.summon?new[]{CallFile(id,true),SummonAccent(id)}:new[]{CallFile(id),SoundFile(id)})if(file!=null)ReadClip(file);
    }
    int hushes;
    void PlayClip(string file,bool voice){
        if(file==null||testing||sound==null||!sound.Available||sound.level==0)return;
        var read=ReadClip(file);if(read.IsCompleted){Sing(file,read,voice);return;}
        int now=hushes;read.ContinueWith(q=>Dispatcher.BeginInvoke((Action)(()=>{if(now==hushes)Sing(file,q,voice);})));
    }
    void Sing(string file,Task<short[]> read,bool voice){
        var clip=read.IsFaulted?null:read.Result;if(clip!=null){if(voice)sound.Say(clip);else sound.Effect(clip);if(sang!=null)sang(file);return;}
        if(file.EndsWith(".wav",StringComparison.OrdinalIgnoreCase))return;
        // A Windows without the decoders may still have its media player. If not, it stays silent.
        var deck=voice?callDeck:soundDeck;if(deck==null){deck=new MediaPlayer();if(voice)callDeck=deck;else soundDeck=deck;}
        try{deck.Stop();deck.Volume=sound.level/100.0;deck.Open(new Uri(Path.GetFullPath(file)));deck.Play();}catch(Exception x){if(!(x is InvalidOperationException||x is IOException||x is UriFormatException))throw;}
    }
    Action<string> sang;
    // Lab: plays one attack and notes when each clip was due and when it reached the mixer.
    void ClipProof(int id,bool summon){
        Loaded+=(s,e)=>{
            timer.Stop();setup=true;home=false;if(sound==null)sound=new SoundBank(false);var log=new List<string>();var w=System.Diagnostics.Stopwatch.StartNew();
            sang=f=>log.Add(Path.GetFileName(Path.GetDirectoryName(f))+"/"+Path.GetFileName(f)+" reached the mixer at scene time "+(InShot?(filmClock*1000).ToString("0"):"?")+" ms");
            foreach(var f in (summon?new[]{CallFile(id,true),SummonAccent(id)}:new[]{CallFile(id),SoundFile(id)}).Where(q=>q!=null)){var t=System.Diagnostics.Stopwatch.StartNew();var c=Task.Factory.StartNew(()=>SoundBank.Speech(f)).Result;log.Add(f+(c==null?" unreadable":" decoded in "+t.ElapsedMilliseconds+" ms, "+(c.Length/32768.0).ToString("0.000")+" s, first loud sample at "+(Array.FindIndex(c,q=>Math.Abs((int)q)>9000)/32.768).ToString("0.0")+" ms"));}
            clipsRead.Clear();var act=AttackOfDie(id);log.Add(summon?"summon due at 50 ms":"due: sound "+(act!=null&&act.grand?980:120)+" ms, voice "+(act!=null&&act.grand?600:100)+" ms");
            films.Enqueue(new Film{a=id,b=3,loss=20,title=FigureName(id),summon=summon});NextShot();
            var wait=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(summon?duration+.5:4.6)};wait.Tick+=(a,b)=>{wait.Stop();log.Add("scene length "+duration);log.Add("media player used: "+(callDeck!=null||soundDeck!=null));File.WriteAllLines("../lab/clip.txt",log);Close();};wait.Start();
        };
    }
    void Hush(){hushes++;if(sound!=null)sound.Hush();if(callDeck!=null)callDeck.Stop();if(soundDeck!=null)soundDeck.Stop();}
}
