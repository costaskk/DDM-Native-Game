using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Threading;

// No emulation in the player. The importer renders the supplied sound driver once.
sealed class SoundBank : IDisposable {
    [StructLayout(LayoutKind.Sequential)]
    struct Spec {
        public int freq;public ushort format;public byte channels,silence;
        public ushort samples,padding;public uint size;public IntPtr callback,user;
    }
    const string Lib="SDL2.dll";
    [DllImport(Lib)] static extern int SDL_InitSubSystem(uint flag);
    [DllImport(Lib)] static extern void SDL_QuitSubSystem(uint flag);
    [DllImport(Lib)] static extern uint SDL_OpenAudioDevice(IntPtr device,int capture,ref Spec desired,out Spec actual,int flags);
    [DllImport(Lib)] static extern void SDL_CloseAudioDevice(uint device);
    [DllImport(Lib)] static extern void SDL_PauseAudioDevice(uint device,int pause);
    [DllImport(Lib)] static extern int SDL_QueueAudio(uint device,short[] data,uint bytes);
    [DllImport(Lib)] static extern uint SDL_GetQueuedAudioSize(uint device);
    readonly Dictionary<int,int> loops=new Dictionary<int,int>();
    readonly Dictionary<int,short[]> clips=new Dictionary<int,short[]>();
    readonly object gate=new object();
    class Voice{
        public short[] data;
        public int pos,loop;
        public double gain;
        public int Next(){
            if(pos>=data.Length){if(loop<0)return 0;pos=loop;}
            return data[pos++];
        }
    }
    Voice music,tail,encore,summonTheme;
    bool scoringSummon;
    public void BeginSummon(int track){
        if(level==0)return;
        var cue=VoiceFor(track,true);
        lock(gate){summonTheme=cue;scoringSummon=true;}
    }
    public void EndSummon(){lock(gate)scoringSummon=false;}
    readonly List<Voice> fx=new List<Voice>();
    int song=-1;
    public volatile int level=60;
    volatile bool running;double duck=1,talk;
    Thread thread;
    volatile uint device;
    public bool Available{get{return device!=0;}}
    public SoundBank(bool test){
        foreach(var line in File.ReadAllLines("Audio/loops.tsv")){
            var r=line.Split('\t');loops.Add(int.Parse(r[0]),int.Parse(r[1]));
        }
        if(test)return;
        if(File.Exists("Saves/Volume.txt")){
            int n;try{if(int.TryParse(File.ReadAllText("Saves/Volume.txt"),out n)&&n>=0&&n<=100)level=n;}catch(IOException){}catch(UnauthorizedAccessException){}
        }
        if(SDL_InitSubSystem(16)!=0)return;
        Spec s=new Spec{freq=32768,channels=1,format=0x8010,samples=512},actual;
        device=SDL_OpenAudioDevice(IntPtr.Zero,0,ref s,out actual,0);
        if(device==0){SDL_QuitSubSystem(16);return;}
        running=true;thread=new Thread(Pump){IsBackground=true,Name="Native audio",Priority=ThreadPriority.AboveNormal};
        thread.Start();SDL_PauseAudioDevice(device,0);
    }
    Voice VoiceFor(int id,bool track){
        int key=track?-id:id;
        short[] clip;
        if(!clips.TryGetValue(key,out clip)){
            var wav=File.ReadAllBytes("Audio/"+(track?"song":"cue")+id+".wav");
            if(wav.Length<1044||BitConverter.ToInt32(wav,24)!=32768||BitConverter.ToInt16(wav,34)!=16||
               BitConverter.ToInt16(wav,22)!=1||BitConverter.ToInt32(wav,40)!=wav.Length-44)throw new InvalidDataException("Invalid audio clip "+id);
            clip=new short[(wav.Length-44)/2];Buffer.BlockCopy(wav,44,clip,0,clip.Length*2);
            // Several recorded effects stop in mid wave. A 12 ms fade ends them without a click.
            if(!track||loops[id]<0){int n=Math.Min(400,clip.Length);for(int i=0;i<n;i++)clip[clip.Length-1-i]=(short)(clip[clip.Length-1-i]*i/n);}
            clips[key]=clip;
        }
        return new Voice{data=clip,loop=track?loops[id]:-1};
    }
    public void Play(int id){
        if(song==id)return;
        // A fanfare plays once. The menu theme follows, so the result screen never falls silent.
        var next=VoiceFor(id,true);var after=next.loop<0?VoiceFor(3,true):null;
        lock(gate){tail=music;music=next;encore=after;song=id;}
    }
    public void StopScore(){lock(gate){music=tail=encore=null;song=-1;}}
    public double BackgroundGain{get{lock(gate)return scoringSummon?0:speech!=null?.18:fx.Count>0?.29:.46;}}
    public void Preview(int id,bool track){
        var next=VoiceFor(id,track);
        lock(gate){
            fx.Clear();tail=music;encore=null;music=track?next:null;song=track?id:-1;
            if(!track)fx.Add(next);
        }
    }
    public void StopPreview(){lock(gate){fx.Clear();speech=null;music=tail=encore=null;song=-1;}}
    public double Waveform(int id,bool track,int[] bars){
        var data=VoiceFor(id,track).data;
        for(int i=0;i<bars.Length;i++){
            int peak=0;
            for(int j=i*data.Length/bars.Length;j<(i+1)*data.Length/bars.Length;j++)
                peak=Math.Max(peak,Math.Abs((int)data[j]));
            bars[i]=Math.Max(2,Math.Min(42,peak/580));
        }
        return data.Length/32768.0;
    }
    public void Cue(int id){
        if(level==0)return;
        var voice=VoiceFor(id,false);
        lock(gate){if(fx.Count>=8)fx.RemoveAt(0);fx.Add(voice);}
    }
    // One spoken line at a time. A new one takes over.
    Voice speech;
    public void Say(short[] clip){if(level!=0)lock(gate)speech=new Voice{data=clip,loop=-1};}
    Voice cry;
    public void Effect(short[] clip){if(level!=0)lock(gate){if(cry!=null)fx.Remove(cry);if(fx.Count>=8)fx.RemoveAt(0);fx.Add(cry=new Voice{data=clip,loop=-1});}}
    public void Hush(){lock(gate){speech=null;if(cry!=null)fx.Remove(cry);cry=null;}}
    // Any ordinary WAV: 8, 16, 24 or 32 bit, float, one or more channels, any rate. Anything else is ignored.
    public static short[] Speech(string path){
        try{
            if(!File.Exists(path)||new FileInfo(path).Length>40000000)return null;
            if(!path.EndsWith(".wav",StringComparison.OrdinalIgnoreCase)&&Path.GetDirectoryName(path)!="Audio"){
                int hz;var a=Decoder.Read(path,60.2,out hz);if(a==null||a.Length<hz/50)return null;double top=a.Max(q=>Math.Abs(q));
                // Compressed files start with a sliver of silence that belongs to the format.
                int lead=0,limit=Math.Min(a.Length/2,hz*12/100);while(lead<limit&&Math.Abs(a[lead])<top*.012)lead++;lead=Math.Max(0,lead-hz/500);
                return Level(a,lead,a.Length-lead,hz,top);
            }
            var b=File.ReadAllBytes(path);if(b.Length<44||b[0]!='R'||b[1]!='I'||b[2]!='F'||b[3]!='F'||b[8]!='W')return null;
            int at=12,kind=0,ch=0,rate=0,bits=0,start=0,size=0;
            while(at+8<=b.Length){
                string tag=System.Text.Encoding.ASCII.GetString(b,at,4);long n=BitConverter.ToUInt32(b,at+4);int body=at+8;
                if(tag=="fmt "&&n>=16&&body+16<=b.Length){kind=BitConverter.ToUInt16(b,body);ch=BitConverter.ToUInt16(b,body+2);rate=BitConverter.ToInt32(b,body+4);bits=BitConverter.ToUInt16(b,body+14);if(kind==65534&&n>=26&&body+26<=b.Length)kind=BitConverter.ToUInt16(b,body+24);}
                if(tag=="data"){start=body;size=(int)Math.Min(n,b.Length-body);break;}
                if(body+n+(n&1)>=b.Length)break;at=(int)(body+n+(n&1));
            }
            int wide=bits/8;if(start==0||ch<1||ch>8||rate<4000||rate>384000||!(kind==1&&(wide>=1&&wide<=4)||kind==3&&wide==4))return null;
            int count=size/(wide*ch);if(count<rate/50)return null;var x=new float[count];double peak=0;
            for(int i=0;i<count;i++){
                double sum=0;
                for(int c=0;c<ch;c++){int p=start+(i*ch+c)*wide;double v=kind==3?BitConverter.ToSingle(b,p):wide==1?(b[p]-128)/128.0:wide==2?BitConverter.ToInt16(b,p)/32768.0:wide==3?((b[p]<<8|b[p+1]<<16|b[p+2]<<24)>>8)/8388608.0:BitConverter.ToInt32(b,p)/2147483648.0;if(double.IsNaN(v)||double.IsInfinity(v))v=0;sum+=v;}
                x[i]=(float)(sum/ch);peak=Math.Max(peak,Math.Abs(x[i]));
            }
            return Level(x,0,count,rate,peak);
        }catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}
    }
    static short[] Level(float[] x,int from,int count,int rate,double peak){
            if(peak<.001)return null;
            // One minute at most, brought to an even level.
            int most=(int)Math.Min(60*32768,(long)count*32768/rate);var o=new short[most];double gain=Math.Min(6,.86/peak)*32767;
            for(int i=0;i<most;i++){double q=(double)i*rate/32768;int k=(int)q;double f=q-k,v=k+1<count?x[from+k]*(1-f)+x[from+k+1]*f:x[from+Math.Min(k,count-1)];if(i>most-700)v*=(most-i)/700.0;o[i]=(short)Math.Max(-32767,Math.Min(32767,v*gain));}
            return o;
    }
    // Straight up to 70%, then a gentle shoulder instead of clipping.
    static double Soft(double x){
        const double knee=22900,room=32767-knee;double a=Math.Abs(x);
        return a<=knee?x:Math.Sign(x)*(knee+room*(1-Math.Exp(-(a-knee)/room)));
    }
    void Mix(short[] data){
        lock(gate){
            for(int i=0;i<data.Length;i++){
                // Music steps back while effects play.
                duck+=((fx.Count>0?.62:1)-duck)*(fx.Count>0?.0012:.00012);
                double sample=0,hits=0;
                if(music!=null){
                    music.gain=Math.Min(.68,music.gain+.0001);
                    sample=music.Next()*music.gain;
                    if(encore!=null&&music.loop<0&&music.pos>=music.data.Length){music=encore;encore=null;}
                }
                if(tail!=null){
                    tail.gain=Math.Max(0,tail.gain-.0001);sample+=tail.Next()*tail.gain;
                    if(tail.gain==0)tail=null;
                }
                // Keep the board track running underneath the summon, with no restart on exit.
                if(summonTheme!=null){
                    var theme=summonTheme;
                    theme.gain=Math.Max(0,Math.Min(1,theme.gain+(scoringSummon?.000060:-.000047)));
                    sample=sample*(1-theme.gain)+theme.Next()*.68*theme.gain;
                    if(!scoringSummon&&theme.gain<=0)summonTheme=null;
                }
                for(int j=fx.Count-1;j>=0;j--){
                    var v=fx[j];hits+=v.Next()*.86;if(v.pos>=v.data.Length)fx.RemoveAt(j);
                }
                double said=0;if(speech!=null){said=speech.Next()*.92;if(speech.pos>=speech.data.Length)speech=null;}
                talk+=((said!=0||speech!=null?1:0)-talk)*.0015;
                data[i]=(short)Math.Max(-32767,Math.Min(32767,Soft((sample*duck+hits*.80)*(1-.42*talk)+hits*.20+said)*level/100));
            }
        }
    }
    void Pump(){
        var block=new short[512];
        while(running){
            if(SDL_GetQueuedAudioSize(device)<4096){
                Mix(block);if(SDL_QueueAudio(device,block,1024)==0)continue;
                // The output went away, such as unplugged headphones. Try the new default.
                for(int n=0;n<20&&running;n++)Thread.Sleep(50);if(!running)return;
                Spec s=new Spec{freq=32768,channels=1,format=0x8010,samples=512},actual;uint next=SDL_OpenAudioDevice(IntPtr.Zero,0,ref s,out actual,0);
                if(next!=0){SDL_CloseAudioDevice(device);device=next;SDL_PauseAudioDevice(device,0);}
            }
            else Thread.Sleep(5);
        }
    }
    public void Verify(){
        short[] block=new short[16384];
        foreach(int id in loops.Keys){
            Play(id);tail=null;Mix(block);
            if(!block.Any(x=>Math.Abs((int)x)>300))throw new Exception("Silent music "+id);
            if(music.loop>=0){
                music.pos=music.data.Length-3;Mix(block);
                if(music.pos!=music.loop+block.Length-3)throw new Exception("Loop mismatch "+id);
            }
        }
        Play(19);tail=null;Mix(block);var board=music;int start=board.pos;
        BeginSummon(16);Mix(block);Mix(block);
        if(summonTheme==null||summonTheme.gain<.99||board.pos!=start+block.Length*2)throw new Exception("Summon crossfade");
        EndSummon();Mix(block);Mix(block);
        if(summonTheme!=null||music!=board||music.pos!=start+block.Length*4)throw new Exception("Board music did not continue");
        if(Directory.Exists("Sounds/Creatures"))foreach(var path in Directory.GetFiles("Sounds/Creatures","*.wav")){
            var roar=Speech(path);if(roar==null||roar.Length<20000)throw new Exception("Unreadable roar "+path);
            Effect(roar);Hush();if(cry!=null||fx.Count!=0)throw new Exception("Skip did not clear roar");
        }
        // The victory fanfare hands over to a tune that repeats.
        Play(22);tail=null;for(int n=0;n<8;n++)Mix(block);
        if(music.loop<0||!block.Any(x=>Math.Abs((int)x)>300))throw new Exception("Silence after the fanfare");
        foreach(var path in Directory.GetFiles("Audio","cue*.wav")){var c=VoiceFor(int.Parse(Path.GetFileNameWithoutExtension(path).Substring(3)),false).data;if(Math.Abs((int)c[c.Length-1])>60)throw new Exception("Click at the end of "+path);}
        music=tail=encore=null;
        foreach(var path in Directory.GetFiles("Audio","cue*.wav")){
            fx.Clear();Cue(int.Parse(Path.GetFileNameWithoutExtension(path).Substring(3)));Mix(block);
            if(!block.Any(x=>Math.Abs((int)x)>500))throw new Exception("Silent cue "+path);
        }
        // Every supplied call can be read and heard, and a broken file is passed over.
        if(Directory.Exists("Voices/Announcer"))foreach(var path in Directory.GetFiles("Voices/Announcer","*.wav")){var clip=Speech(path);if(clip==null||clip.Length<9000)throw new Exception("Unreadable call "+path);}
        fx.Clear();if(Directory.Exists("Voices/Announcer")){Say(Speech(Directory.GetFiles("Voices/Announcer","*.wav")[0]));Mix(block);if(!block.Any(q=>Math.Abs((int)q)>500))throw new Exception("Silent call");}speech=null;
        if(Speech("Audio/loops.tsv")!=null||Speech("Audio/none.wav")!=null)throw new Exception("Bad call accepted");
        level=0;Mix(block);if(block.Any(q=>q!=0))throw new Exception("Mute failed");
        if(Environment.GetEnvironmentVariable("SDL_AUDIODRIVER")=="dummy"){
            using(var output=new SoundBank(false)){
                if(!output.Available)throw new Exception("Audio device unavailable");
                output.level=60;output.Play(19);output.Cue(20);
                for(int n=0;n<100&&SDL_GetQueuedAudioSize(output.device)==0;n++)Thread.Sleep(10);
                if(SDL_GetQueuedAudioSize(output.device)==0)throw new Exception("Empty SDL audio queue");
            }
        }
    }
    public void Dispose(){
        if(device==0)return;
        running=false;thread.Join();SDL_CloseAudioDevice(device);SDL_QuitSubSystem(16);device=0;
    }
}
partial class Studio {
    SoundBank sound;int soundTried;bool leaving;
    const string ScoreFile="Saves/Soundtrack.txt";
    int scoreMode=-1,lastScore=3,scoreSlot=-1,scoreScene=-1;
    System.Windows.Media.MediaPlayer background;
    readonly HashSet<int> badTracks=new HashSet<int>();
    readonly System.Windows.Threading.DispatcherTimer fade=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(65)};
    void InitScore(){
        if(scoreMode!=-1)return;
        scoreMode=ThemeFile(0)!=null?1:0;
        try{
            int n;if(File.Exists(ScoreFile)&&int.TryParse(File.ReadAllText(ScoreFile),out n)&&n>=0&&n<3+openings.GetLength(0))scoreMode=n;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        fade.Tick+=(a,b)=>{
            if(background==null||sound==null)return;
            double target=sound.BackgroundGain*sound.level/100.0;
            background.Volume=target==0?0:background.Volume+(target-background.Volume)*(target<background.Volume?.65:.22);
        };
    }
    string ScoreLabel(){InitScore();return scoreMode==0?"Game":scoreMode==1?"Anime  •  Adaptive":scoreMode==2?"Anime  •  Playlist":openings[scoreMode-3,0];}
    void SetScore(int mode){
        scoreMode=mode;badTracks.Clear();StopBackground();
        if(!testing)try{Directory.CreateDirectory("Saves");File.WriteAllText(ScoreFile,mode.ToString());}
        catch(IOException){Toast("Unable to save soundtrack.");}catch(UnauthorizedAccessException){Toast("Unable to save soundtrack.");}
        if(!soundRoom)Score(lastScore);
    }
    void StopBackground(){
        fade.Stop();var old=background;background=null;scoreSlot=scoreScene=-1;
        if(old!=null)old.Close();
    }
    int SceneTrack(int id){
        switch(id){
            case 3:return 0;case 2:return 1;case 18:return 6;case 15:return 10;case 16:return 2;
            case 26:return 16;case 20:return 15;case 22:return 11;case 30:return 4;
            case 19:case 21:
                if(rivalMatch&&rivalId==20)return 19;
                if(rivalMatch&&rivalId==1)return 11;
                if(rivalMatch&&rivalId==76)return 12;
                return id==21?13:10;
            default:return 5;
        }
    }
    void BackgroundTrack(int slot,int scene){
        StopBackground();
        int count=openings.GetLength(0);
        for(int j=0;j<count;j++){
            int i=(slot+j)%count;if(badTracks.Contains(i))continue;
            string path=ThemeFile(i);if(path==null)continue;
            scoreSlot=i;scoreScene=scene;
            sound.StopScore();
            var player=background=new System.Windows.Media.MediaPlayer();
            player.MediaEnded+=(a,b)=>{if(player==background)BackgroundTrack(scoreMode>=3?i:i+1,scene);};
            player.MediaFailed+=(a,b)=>{if(player==background){badTracks.Add(i);BackgroundTrack(i+1,scene);}};
            try{player.Volume=0;player.Open(new Uri(path));player.Play();fade.Start();return;}
            catch(InvalidOperationException){badTracks.Add(i);StopBackground();}
        }
        scoreScene=scene;
        if(sound.Available)sound.Play(lastScore);
    }
    void Score(int id){
        if(testing||leaving||!IsLoaded)return;
        if(sound==null){sound=new SoundBank(false);soundTried=Environment.TickCount;}
        else if(!sound.Available&&!soundRoom&&unchecked(Environment.TickCount-soundTried)>8000){
            // No output when the game started. Look again now and then, in case speakers were plugged in.
            int level=sound.level;sound=new SoundBank(false);sound.level=level;soundTried=Environment.TickCount;
        }
        if(soundRoom)return;
        InitScore();lastScore=id;
        if(scoreMode==0){if(sound.Available)sound.Play(id);return;}
        int scene=scoreMode==1?SceneTrack(id):scoreMode==2?0:scoreMode-3;
        if(scoreScene!=scene)BackgroundTrack(scene,scene);
        else if(background==null&&sound.Available)sound.Play(id);
    }
    void Cue(int id){if(sound!=null&&sound.Available&&!testing)sound.Cue(id);}
    void Silence(){StopBackground();StopTheme();if(sound!=null){sound.Dispose();sound=null;}}
    void Volume(){Volume(1);}
    void Volume(int step){
        if(sound==null)return;
        sound.level=20*Wrap(sound.level/20+step,6);
        if(!testing){
            try{Directory.CreateDirectory("Saves");File.WriteAllText("Saves/Volume.txt",sound.level.ToString());}
            catch(IOException){}catch(UnauthorizedAccessException){}
        }
        if(soundRoom){if(themePlayer!=null)themePlayer.Volume=sound.level/100.0;SoundDraw();return;}
        Cue(1);if(InStory||InShot||inspecting){Toast(sound.level==0?"Sound off":"Volume   "+sound.level+"%");return;}
        if(home){if(settingsOpen)SettingsDraw();else HomeDraw();}else if(dressing)DressDraw();else if(shopOpen)ShopDraw();else if(touring)TourDraw();else if(library||swapping)LibraryDraw();else if(setup)SetupDraw();else ArenaDraw();
    }
    // Playback is entirely local. Video IDs are only used by the documentation generator.
    static readonly string[,] openings={
        {"Yu-Gi-Oh! Theme","English • Duel Monsters","5cqTiRoOQbw","DM-01"},
        {"Voice","CLOUD • Japanese","-PG7eyV5soA","DM-02"},
        {"Shuffle","Masami Okui • Japanese","7xzNrzaqFiA","DM-03"},
        {"Warriors","Yuichi Ikusawa • Japanese","pkwO51Nx6Gc","DM-04"},
        {"Overlap","KIMERU • Japanese","KI25lQ-lKiA","DM-05"},
        {"Get Your Game On","English • GX","CN_DjYDHEVU","GX-01"},
        {"Fine Weather Rising Hallelujah","Jindou • Japanese","bDfgAKPrfq8","GX-02"},
        {"99%","BOWL • Japanese","wlte4NVoVng","GX-03"},
        {"Teardrop","BOWL • Japanese","8vRkbpCASo4","GX-04"},
        {"Precious Time, Glory Days","Psychic Lover • Japanese","aSnMNV2d-ms","GX-05"},
        {"Battle City","Sound Duel 1","local","OST-01"},
        {"Passionate Duelist","Sound Duel 1","local","OST-02"},
        {"Anger of God","Sound Duel 2","local","OST-03"},
        {"Battle of God","Sound Duel 3","local","OST-04"},
        {"Claw of Helmos","Sound Duel 3","local","OST-05"},
        {"Seal of Orichalcos","Sound Duel 3","local","OST-06"},
        {"Eye of Timaeus","Sound Duel 3","local","OST-07"},
        {"Fang of Critias","Sound Duel 3","local","OST-08"},
        {"Gozaburo Kaiba","Sound Duel 2","local","OST-09"},
        {"Duel Madness","Seto Kaiba • Vocal","local","OST-10"}
    };
    bool animeRoom;
    int themeCursor,themePlaying=-1;
    bool themePaused;
    string themeStatus="";
    System.Windows.Media.MediaPlayer themePlayer;
    static string ThemeFile(int i){
        foreach(var ext in new[]{".mp3",".wav",".m4a",".wma"}){
            string path=Path.Combine("Jukebox",openings[i,3]+ext);
            if(File.Exists(path))return Path.GetFullPath(path);
        }
        return null;
    }
    void StopTheme(){
        var player=themePlayer;themePlayer=null;themePlaying=-1;themePaused=false;
        if(player!=null)player.Close();
        themeStatus="";
    }
    void SwitchAlbum(){
        StopTheme();sound.StopPreview();audioPreview=-1;animeRoom=!animeRoom;SoundDraw();
    }
    void ImportOpening(int index){
        if(testing)return;
        var dialog=new Microsoft.Win32.OpenFileDialog{
            Title="Choose audio for "+openings[index,0],
            Filter="Audio files|*.mp3;*.wav;*.m4a;*.wma",RestoreDirectory=true
        };
        if(dialog.ShowDialog(this)!=true)return;
        string ext=Path.GetExtension(dialog.FileName).ToLowerInvariant();
        if(!clipKinds.Contains(ext))return;
        try{
            Directory.CreateDirectory("Jukebox");
            File.Copy(dialog.FileName,Path.Combine("Jukebox",openings[index,3]+ext),false);
            PlayOpening(index);
        }catch(IOException){themeStatus="Copy failed. Check free space and existing files in Jukebox.";SoundDraw();}
         catch(UnauthorizedAccessException){themeStatus="The Jukebox folder needs write access.";SoundDraw();}
    }
    void PlayOpening(int index){
        themeCursor=index;
        if(themePlayer!=null&&themePlaying==index){
            if(themePaused)themePlayer.Play();else themePlayer.Pause();
            themePaused=!themePaused;SoundDraw();return;
        }
        string path=ThemeFile(index);
        if(path==null){ImportOpening(index);return;}
        StopTheme();sound.StopPreview();themePlaying=index;
        var player=new System.Windows.Media.MediaPlayer();themePlayer=player;
        player.MediaEnded+=(a,b)=>{
            if(themePlayer!=player)return;
            StopTheme();
            for(int next=index+1;next<openings.GetLength(0);next++)
                if(ThemeFile(next)!=null){PlayOpening(next);return;}
            SoundDraw();
        };
        player.MediaFailed+=(a,b)=>{if(themePlayer==player){StopTheme();themeStatus="Unable to play this file. Try a WAV or MP3.";SoundDraw();}};
        try{
            player.Volume=sound.level/100.0;player.Open(new Uri(path));player.Play();
        }catch(InvalidOperationException){StopTheme();themeStatus="Playback unavailable.";}
        SoundDraw();
    }
    void OpeningDraw(){
        for(int series=0;series<2;series++){
            int x=44+series*610;
            Text(stage,themeCursor>=10?(series==0?"S O U N D   D U E L    /    B A T T L E   C I T Y":"S O U N D   D U E L    /    R I V A L S"):series==0?"Y U - G I - O H !    /    D U E L   M O N S T E R S":"Y U - G I - O H !    /    G X",x,121,15,series==0?Gold:Teal,550,true);
            for(int j=0;j<5;j++){
                int i=themeCursor/10*10+series*5+j,y=158+j*74;
                var row=Button(stage,"",x,y,580,66,()=>PlayOpening(i),i==themeCursor);
                Text(stage,(j+1).ToString("00"),x+17,y+21,15,Muted,36,true).IsHitTestVisible=false;
                Fit(stage,openings[i,0],x+60,y+7,18,White,365).IsHitTestVisible=false;
                Fit(stage,openings[i,1],x+60,y+34,14,Muted,355).IsHitTestVisible=false;
                string local=ThemeFile(i);
                Text(stage,local==null?"+   Import":i==themePlaying?(themePaused?"Paused":"Playing"):"▶   Ready",x+455,y+20,15,local==null?Teal:Gold,110,true).IsHitTestVisible=false;
                row.ToolTip=local??"Select an audio file to copy into Jukebox";
            }
        }
        Box(stage,44,542,1190,127,"#DF0C1C30","#47627C",12);
        string status=themePlaying<0?"Select a track or import a recording.":(themePaused?"Paused   •   ":"Playing   •   ")+openings[themePlaying,0];
        Fit(stage,themeStatus==""?status:themeStatus,67,556,19,White,890);
        Button(stage,themeCursor<10?"Battle themes   Q / E":"Openings   Q / E",66,603,234,43,()=>SoundKeys(1024));
        Button(stage,"Soundtrack   •   "+ScoreLabel(),317,603,422,43,()=>SoundKeys(128));
        Button(stage,scoreMode==themeCursor+3?"Unpin track   V":"Use in game   V",754,603,230,43,()=>SoundKeys(16));
        Text(stage,"C / L3   Cycle mode",1008,617,14,Muted);
        Button(stage,ThemeFile(themeCursor)==null?"Import audio":themePlaying!=themeCursor?"Play":themePaused?"Resume":"Pause",1008,565,198,44,()=>PlayOpening(themeCursor));
        Glyph(stage,"X",44,710,"Select");Glyph(stage,"S",182,710,"Stop");Glyph(stage,"O",364,710,"Back");
        Glyph(stage,"T",502,710,"Game audio");Glyph(stage,"R3",721,710,"Volume");
        Text(stage,"Arrows   Browse    •    D   Switch album",910,714,15,Muted);
    }
    bool soundRoom;
    int audioCursor,audioPreview;
    static readonly int[] musicIds={3,2,18,15,16,26,19,21,22,20,30};
    static readonly string[] musicNames={"Dice pool","Campaign","Grandpa’s Shop","Tournament hall","Rival challenge","The bracket","Battle I","Battle II","Victory","Defeat","King of Games"};
    static int ClipId(int i){return i<11?musicIds[i]:i<16?i-10:i<41?i-2:i+60;}
    static readonly string[] battleCues={"Whoosh","Charge","Breath","Lightning","Impact","Shatter","Cannon","Heart break","Magic","Shield","Crumble","Roar"};
    static string CueName(int i){return i<41?"Sound effect "+ClipId(i).ToString("00"):battleCues[i-41];}
    void OpenSoundRoom(){
        if(sound==null)sound=new SoundBank(testing);
        InitScore();StopBackground();soundRoom=true;animeRoom=false;themeCursor=0;audioCursor=0;audioPreview=-1;sound.StopPreview();SoundDraw();
    }
    void SoundPlay(int i){
        audioCursor=audioPreview=i;
        sound.Preview(ClipId(i),i<11);
        SoundDraw();
    }
    void SoundStop(){StopTheme();sound.StopPreview();audioPreview=-1;SoundDraw();}
    void SoundBack(){StopBackground();StopTheme();soundRoom=false;sound.StopPreview();SetupDraw();}
    void SoundKeys(int keys){
        if((keys&2)!=0){SoundBack();return;}
        if((keys&8)!=0){SwitchAlbum();return;}
        if(animeRoom){
            if((keys&1)!=0){PlayOpening(themeCursor);return;}
            if((keys&4)!=0){SoundStop();return;}
            if((keys&128)!=0)SetScore((scoreMode+1)%3);
            else if((keys&16)!=0){
                if(ThemeFile(themeCursor)==null)ImportOpening(themeCursor);
                if(ThemeFile(themeCursor)!=null)SetScore(scoreMode==themeCursor+3?1:themeCursor+3);
            }
            else if((keys&1536)!=0)themeCursor=(themeCursor+10)%20;
            else if((keys&(8192|16384))!=0)themeCursor=themeCursor/10*10+(themeCursor+5)%10;
            else themeCursor=themeCursor/5*5+Wrap(themeCursor%5+((keys&2048)!=0?-1:(keys&4096)!=0?1:0),5);
            SoundDraw();return;
        }
        if((keys&1)!=0){SoundPlay(audioCursor);return;}
        if((keys&4)!=0){SoundStop();return;}
        int dy=(keys&2048)!=0?-1:(keys&4096)!=0?1:0;
        int dx=(keys&8192)!=0?-1:(keys&16384)!=0?1:0;
        if((keys&1536)!=0)audioCursor=audioCursor<11?11:0;
        else if(audioCursor<11)audioCursor=dx!=0?11:Wrap(audioCursor+dy,11);
        else if(dx<0&&(audioCursor-11)%6==0)audioCursor=0;
        else audioCursor=11+Wrap(audioCursor-11+dy*6+dx,42);
        SoundDraw();
    }
    void SoundDraw(){
        stage.Children.Clear();Backdrop(stage,788,213);
        Text(stage,"W O R K S H O P    /    O R I G I N A L    A U D I O",44,24,14,Teal,0,true);
        Text(stage,animeRoom?"Anime jukebox":"Sound room",42,46,39,White,0,true,"Georgia");
        Button(stage,animeRoom?"Game audio   ·   D":"Anime jukebox   ·   D",387,39,274,48,SwitchAlbum,animeRoom);
        Button(stage,"Volume     "+sound.level+"%    ·    M",684,39,208,48,Volume);
        Button(stage,"Stop     ·     Space",904,39,170,48,SoundStop);
        Button(stage,"‹   Back",1086,39,150,48,SoundBack);
        if(animeRoom){OpeningDraw();return;}
        Text(stage,"M U S I C    /    11",44,115,14,Gold,0,true);
        for(int i=0;i<11;i++){
            int t=i;
            Button(stage,musicNames[i],44,148+i*48,385,43,()=>SoundPlay(t),i==audioCursor,i==audioPreview);
            Text(stage,(i+1).ToString("00"),62,159+i*48,14,i==audioPreview?Dark:Muted,43,true).IsHitTestVisible=false;
        }
        int index=audioPreview<0?audioCursor:audioPreview;
        bool music=index<11;
        int id=ClipId(index);
        Box(stage,464,116,772,213,"#DF0C1C30","#47627C",12);
        string info=!sound.Available&&!testing?"NO AUDIO DEVICE":sound.level==0?"MUTED":audioPreview<0?"STOPPED":music?"MUSIC":"SOUND EFFECT";
        Text(stage,info+"     /     "+(music?"TRACK":"CUE")+"   "+id.ToString("00"),492,136,14,Teal,0,true);
        Text(stage,music?musicNames[index]:CueName(index),491,164,29,White,0,true,"Georgia");
        var bars=new int[143];
        double seconds=sound.Waveform(id,music,bars);
        Fit(stage,seconds.ToString("0.00")+" s     •     32,768 Hz",977,173,16,Muted,222).TextAlignment=System.Windows.TextAlignment.Right;
        for(int i=0;i<bars.Length;i++){
            int x=494+i*5;
            Line(stage,x,260-bars[i],x,260+bars[i],music?Teal:Gold,3);
        }
        Text(stage,"S O U N D    E F F E C T S    /    42",465,342,14,Gold,0,true);
        for(int i=0;i<42;i++){
            int t=11+i;
            Button(stage,i<30?"Cue "+ClipId(t).ToString("00"):battleCues[i-30],464+i%6*130,370+i/6*46,121,40,()=>SoundPlay(t),t==audioCursor,t==audioPreview);
        }
        Glyph(stage,"X",44,711,"Play");Glyph(stage,"S",164,711,"Stop");Glyph(stage,"O",288,711,"Back");
        Glyph(stage,"R3",421,711,"Volume");Glyph(stage,"L1",575,711);Glyph(stage,"R1",622,711,"Section");
        Text(stage,"Arrows   Browse     •     Enter   Play     •     Esc   Back",850,715,15,Muted);
    }
}
