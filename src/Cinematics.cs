using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

partial class Studio {
    // Cinematics consume only the committed before/after snapshots. Skipping or
    // changing the board cannot spend another crest, attack again or reroll.
    class Film {
        public int a,b,side,loss,previous;
        public int[] layout;
        public int foeHp,foeMax,foeLoss,selfHp,selfMax,selfLoss;
        // lethal: target destroyed. fallen: attacker destroyed. finale: last heart lost.
        public bool summon,death,counter,blocked,captured,skill,lethal,fallen,finale,shielded;
        public string title;
    }
    readonly Queue<Film> films=new Queue<Film>();
    readonly Stopwatch shotTime=new Stopwatch();
    Action<double> pose;
    Canvas overlay;
    bool InShot{get{return pose!=null;}}
    double duration;
    Film showing;
    void Capture(int[] old,int verb,int src,int target,int[] layout){
        films.Clear();floats.Clear();
        if(verb==0||state[15]!=old[15]){Cue(19);RollShot();return;}
        if(state[11]!=0)return;
        int a=src<0?0:old[320+src*13],b=target<0?0:old[320+target*13];
        int side=src<0?old[1]:old[321+src*13];
        bool clash=verb>=8&&verb<=11||verb==16||verb==19||verb==20;
        bool damageSkill=!clash&&src>=0&&target>=0&&src!=target&&a>0&&b>0&&old[323+target*13]>Unit(target,3);
        Film shown=null;
        if(clash||damageSkill){
            int loss=target<0?old[16+22*(1-side)]-state[16+22*(1-side)]:old[323+target*13]-Unit(target,3);
            int recoil=old[323+src*13]-Unit(src,3);
            shown=new Film{a=a,b=target<0?side-1:b,side=side,loss=Math.Max(recoil,loss),counter=recoil>0,
                blocked=loss==0&&recoil==0,captured=verb==19&&old[11]==235,skill=damageSkill,title=Msg(-1),
                foeLoss=Math.Max(0,loss),selfLoss=Math.Max(0,recoil),shielded=verb==9,
                foeHp=target<0?old[16+22*(1-side)]:old[323+target*13],foeMax=target<0?3:old[332+target*13],
                selfHp=old[323+src*13],selfMax=old[332+src*13],
                lethal=target>=0&&Unit(target,0)==0,fallen=src>=0&&Unit(src,0)==0,
                finale=target<0&&state[16+22*(1-side)]<=0&&loss>0};
            films.Enqueue(shown);
        }
        for(int i=0;i<22;i++){
            int before=old[320+i*13],after=Unit(i,0);
            int from=before==245&&rulesAge<=1&&old[606+i]==1?999:before;
            int to=after==245&&Sphere(i)?999:after;
            if(from==to){
                if(before>0&&Unit(i,3)!=old[323+i*13]&&(shown==null||i!=target&&i!=src))floats.Add(new[]{Unit(i,2),Unit(i,3)-old[323+i*13]});
                continue;
            }
            // The attack film already shows its own casualties.
            if(shown!=null&&after==0&&(i==target&&shown.lethal||i==src&&shown.fallen))continue;
            if(from>0&&to>0&&((from==245&&(to==296||to==999))||
                ((from==296||from==999)&&to==245)||(from==214&&to==344))){
                films.Enqueue(new Film{a=to,previous=from,side=Unit(i,1),summon=true,title=PieceName(i)});
                continue;
            }
            if(before>0&&after==0)films.Enqueue(new Film{a=before,side=old[321+i*13],death=true,title=FigureName(before)});
            if(after>0)films.Enqueue(new Film{a=after,side=Unit(i,1),summon=true,layout=layout!=null&&Unit(i,2)==layout[0]?layout:null,title=PieceName(i)});
        }
        if(films.Count>0)NextShot();else Floaters();
    }
    string FigureName(int id){return id<=0?"Monster Lord":id==400?"Cyber Twin Dragon":id==401?"Insect Token":id==363?"Ponix Token":id>=364&&id<=370?tokenNames[id-364]:FindCard(id).name;}
    static double Sat(double t){return Math.Max(0,Math.Min(1,t));}
    static double Smooth(double t){t=Sat(t);return t*t*(3-2*t);}
    static Transform3D FilmTransform(double x,double y,double z,double size,double yaw,double lean){
        return new Transform3DGroup{Children={new ScaleTransform3D(size,size,size),Yaw(yaw),
            new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),lean)),new TranslateTransform3D(x,y,z)}};
    }
    void RollShot(){
        overlay=Put(stage,new Canvas{Width=1280,Height=760,Background=B("#BF030913")},0,0);
        overlay.MouseLeftButtonUp+=(s,e)=>{e.Handled=true;EndShot(true);};
        var c=Put(overlay,new Canvas{Width=870,Height=440,ClipToBounds=true},205,160);
        Backdrop(c,420,244);
        string accent=SideColors[state[1]];
        Box(c,0,0,870,440,"Transparent",accent,9);
        Text(c,"D I C E    /    "+Player(state[1]).ToUpper(),0,26,16,accent,870,true).TextAlignment=TextAlignment.Center;
        var view=Put(c,new Scene{Width=870,Height=440},0,0);
        view.Camera=new OrthographicCamera(new Point3D(0,2.95,8),new Vector3D(0,-3.2,-8),YAxis,7.4);
        var scene=Lit();var tray=DiceTray(accent);tray.Transform=new Transform3DGroup{Children={tray.Transform,new TranslateTransform3D(0,-.52,0)}};scene.Children.Add(tray);
        var rolls=new List<Action<double>>();
        int slot=0;
        for(int i=0;i<15;i++)if((state[8]&(1<<i))!=0){
            int index=slot++;
            Card chosen=FindCard(deck[15*state[1]+i]);
            int outcome=state[12+index],category=outcome/10,amount=outcome%10;
            string face=NativeCrests[category].ToLowerInvariant()+amount;
            int side=Array.IndexOf(chosen.r[10].Split(','),face);
            if(side<0)throw new InvalidDataException("Unknown die face "+face);
            var axis=side<4?YAxis:new Vector3D(1,0,0);
            var upright=new RotateTransform3D(new AxisAngleRotation3D(axis,side<4?-side*90:side==4?-90:90));
            var die=Die(chosen);scene.Children.Add(die);
            var shadow=Metal(.003,.004,.60,.60,"#90040A14",4);scene.Children.Add(shadow);
            double x=(index-1)*2.262;
            var caption=Fit(c,chosen.name,55+index*266,317,15,White,230);
            caption.TextAlignment=TextAlignment.Center;
            var result=Fit(c,NativeCrests[category]+"  "+amount,55+index*266,346,21,CrestsInk[category],230);
            result.TextAlignment=TextAlignment.Center;
            rolls.Add(t=>{
                double q=Sat((t-.045*index)/.69);
                double spin=(1-q)*(1-q);
                // Successive ballistic arcs lose height and airtime on each bounce.
                double arc=q<.60?1.18*q/.60*(1-q/.60)*4:q<.87?.24*(q-.60)/.27*(1-(q-.60)/.27)*4:
                           .052*(q-.87)/.13*(1-(q-.87)/.13)*4;
                var turn=new Transform3DGroup{Children={upright,
                    new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,.35*(index-1)),spin*626)),Yaw(-14+spin*(index%2==0?395:-400))}};
                // The lowest corner always meets the tray, so a tumbling die never sinks into it.
                double rest=DieRest(turn.Value),px=x+.32*spin;
                turn.Children.Add(new TranslateTransform3D(px,-.52+rest+arc*.40,0));die.Transform=turn;
                double soft=1-.30*arc;shadow.Transform=new Transform3DGroup{Children={new ScaleTransform3D(soft,1,soft),Yaw(-14+spin*(index%2==0?395:-400)),new TranslateTransform3D(px+.10+.20*arc,-.52,-.06-.12*arc)}};
                result.Opacity=Smooth((q-.82)/.18);
            });
        }
        view.Set(scene);
        Glyph(c,"X",734,393,"Skip");
        pose=t=>{foreach(var anim in rolls)anim(t);overlay.Opacity=1-Smooth((t-.9)/.1);};
        duration=1.7;pose(0);
        if(rollProof){foreach(double at in new[]{.15,.35,.80}){pose(at);Snapshot("dice-roll"+(int)(at*100));}EndShot(true);return;}
        if(testing){pose(.83);Snapshot("arena-dice");EndShot(true);return;}
        filmClock=0;hurry=false;shotTime.Restart();CompositionTarget.Rendering+=PlayShot;
    }
    // One film: a canvas, a set, a camera track and timed cues.
    sealed class Shot {
        public Canvas c;
        public Scene view;
        public PerspectiveCamera cam=new PerspectiveCamera{NearPlaneDistance=.1,FarPlaneDistance=60};
        public Model3DGroup scene;
        public Swarm sparks,smoke,fog;
        public Model3DGroup back=new Model3DGroup(),solid=new Model3DGroup(),light=new Model3DGroup();
        public Canvas fx;
        public Func<double,double> light0;
        public double length;
        public Point3D eye;public Vector3D look;
        public readonly List<double[]> track=new List<double[]>();
        public TextBlock caption;
        public readonly List<KeyValuePair<double,Action>> cues=new List<KeyValuePair<double,Action>>();
        public readonly List<Action<double>> parts=new List<Action<double>>();
        public Func<double,double> shake=t=>0;
        public int fired;
        // time, camera x y z, target x y z, field of view
        public void Key(params double[] k){track.Add(k);}
        double At(double t,int k){
            if(t<=track[0][0])return track[0][k];
            for(int i=1;i<track.Count;i++)if(t<track[i][0]){
                double q=(t-track[i-1][0])/(track[i][0]-track[i-1][0]);return track[i-1][k]+(track[i][k]-track[i-1][k])*q;
            }
            return track[track.Count-1][k];
        }
        double Eased(double t,int k){double v=0;for(int i=-4;i<=4;i++)v+=At(t+i*.045,k);return v/9;}
        public void Aim(double t){
            double s=shake(t),a=Math.Sin(t*97)*s,b=Math.Cos(t*83+1)*s;
            eye=new Point3D(Eased(t,1)+a*.6,Math.Max(.12,Eased(t,2)+b*.5),Eased(t,3));
            var aim=new Point3D(Eased(t,4)+a,Eased(t,5)+b,Eased(t,6));
            look=aim-eye;look.Normalize();cam.Position=eye;cam.LookDirection=look;cam.UpDirection=new Vector3D(a*.12,1,0);cam.FieldOfView=Eased(t,7)*1.38;
        }
        public Point Project(Point3D p){
            var right=Vector3D.CrossProduct(look,YAxis);right.Normalize();var up=Vector3D.CrossProduct(right,look);
            var d=p-eye;double z=Math.Max(.2,Vector3D.DotProduct(d,look)),f=640/Math.Tan(cam.FieldOfView*Math.PI/360);
            return new Point(640+Vector3D.DotProduct(d,right)*f/z,380-Vector3D.DotProduct(d,up)*f/z);
        }
        public void Cue(double t,Action a){cues.Add(new KeyValuePair<double,Action>(t,a));}
    }
    Shot Open(Film f,string heading,string tint,string core){
        var s=new Shot();string mine=SideColors[f.side],theirs=SideColors[1-f.side];
        overlay=Put(stage,new Canvas{Width=1280,Height=760,ClipToBounds=true},0,0);
        overlay.MouseLeftButtonUp+=(o,e)=>{e.Handled=true;EndShot(true);};
        s.c=overlay;
        overlay.Background=new RadialGradientBrush(Col(f.side==0?"#1C4654":"#4A2740"),Col("#040A14")){Center=new Point(.5,.42),GradientOrigin=new Point(.5,.42),RadiusX=.72,RadiusY=.62};
        PaintSky(overlay,0,0,1280,760);impactAt=-1;
        s.view=Put(overlay,new Scene{Width=1280,Height=760,Cinema=true},0,0);s.view.Camera=s.cam;
        s.scene=Lit();s.scene.Children.Add(f.side==0?Arena3D(mine,theirs):Arena3D(theirs,mine));
        s.sparks=new Swarm(false,tint,core,Gold,"#FF5D86","#FFFFFF");s.smoke=new Swarm(true,"#8A8F9C","#3A3440");s.fog=new Swarm(true,Shaded(tint,.72),Shaded(tint,.34));s.scene.Children.Add(s.back);
        s.fx=Put(overlay,new Canvas{Width=1280,Height=760,ClipToBounds=true,IsHitTestVisible=false},0,0);
        Box(overlay,0,0,1280,56,"#E6040A14");Box(overlay,0,672,1280,88,"#E6040A14");
        Line(overlay,0,56,1280,56,"#80BBA778");Line(overlay,0,672,1280,672,"#80BBA778");
        Text(overlay,heading,0,17,17,Gold,1280,true).TextAlignment=TextAlignment.Center;
        s.caption=Fit(overlay,f.title??"",42,700,20,White,760);
        Glyph(overlay,"X",1002,704,"Skip");Glyph(overlay,"S",1092,704,"Hurry");
        return s;
    }
    void Roll(Shot s,Action<double> act){
        s.sparks.Seal();s.smoke.Seal();s.fog.Seal();
        s.scene.Children.Add(s.solid);s.scene.Children.Add(s.light);s.scene.Children.Add(s.smoke.model);s.scene.Children.Add(s.fog.model);
        var lamps=s.scene.Children.OfType<Light>().Where(q=>!(q is PointLight)&&!(anime&&q is AmbientLight)).ToArray();var tones=lamps.Select(q=>q.Color).ToArray();
        // Light sits in its own layer, so smoke quads cannot cut into it.
        var light=Group(s.sparks.model);var veil=new Scene{Width=1280,Height=760,Cinema=true,Camera=s.cam,IsHitTestVisible=false};
        overlay.Children.Insert(overlay.Children.IndexOf(s.view)+1,veil);
        double length=s.length;var shade=Put(overlay,new Canvas{Width=1280,Height=760,Background=B("#040A14"),IsHitTestVisible=false},0,0);
        s.cues.Sort((a,b)=>a.Key.CompareTo(b.Key));
        pose=q=>{
            double t=q*length;
            act(t);s.Aim(t);
            foreach(var p in s.parts)p(t);
            if(s.light0!=null){double k=s.light0(t);for(int i=0;i<lamps.Length;i++)lamps[i].Color=Color.FromRgb((byte)Clamp8(tones[i].R*k),(byte)Clamp8(tones[i].G*k),(byte)Clamp8(tones[i].B*k));}
            s.sparks.Update(t,s.eye,s.look);s.smoke.Update(t,s.eye,s.look);s.fog.Update(t,s.eye,s.look);
            while(s.fired<s.cues.Count&&s.cues[s.fired].Key<=t){if(!testing)s.cues[s.fired].Value();s.fired++;}
            // A quick iris in, and a dissolve that uncovers the updated board.
            shade.Opacity=1-Smooth(t/.16);overlay.Opacity=1-Smooth((t-length+.22)/.22);
        };
        duration=length;pose(0);s.view.Set(s.scene);veil.Set(light);
    }
    static double Pulse(double x,double rate=4.2){return x<0?0:Sat(x/.04)*Math.Exp(-x*rate);}
    static Point3D Mix(Point3D a,Point3D b,double t){return a+(b-a)*t;}
    // Health plate. Returns a painter that takes the current value.
    Action<double> Plate(Canvas c,bool left,string name,string ink,int hp,int max,int loss,double hitAt){
        int x=left?34:876;Box(c,x,70,370,62,"#D60A1524",ink,8);
        var label=Fit(c,name,x+14,77,16,White,left?250:250);label.FontWeight=FontWeights.SemiBold;
        Box(c,x+14,105,342,14,"#FF1A2436",null,5);
        var ghost=Box(c,x+14,105,1,14,"#FFF0C870",null,5);var bar=Box(c,x+14,105,1,14,ink,null,5);
        var number=Fit(c,"",x+262,77,16,Gold,94);number.TextAlignment=TextAlignment.Right;
        double full=Math.Max(1,Math.Max(max,hp));int last=-1;
        // Items have no health, so their bar stays full and says what they are.
        if(max<=0&&hp<=0)return t=>{bar.Width=342;number.Text="Item";};
        return t=>{
            double now=hp-loss*Smooth((t-hitAt)/.22),trail=hp-loss*Smooth((t-hitAt-.34)/.45);
            bar.Width=Math.Max(0,342*now/full);ghost.Width=Math.Max(0,342*trail/full);
            int shown=(int)Math.Round(now);if(shown!=last){last=shown;number.Text=shown+" / "+(int)full;}
        };
    }
    void Pop(Shot s,string words,string ink,double at,Func<Point3D> where,int size=54){
        var label=Text(s.c,words,0,0,size,ink,560,true,"Georgia");label.TextAlignment=TextAlignment.Center;label.IsHitTestVisible=false;
        label.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=10,ShadowDepth=2,Opacity=.9};
        var scale=new ScaleTransform(1,1);label.RenderTransform=scale;label.RenderTransformOrigin=new Point(.5,.5);
        s.parts.Add(t=>{
            double q=t-at;label.Opacity=q<0?0:Sat(q/.05)*(1-Smooth((q-.75)/.3));if(q<0)return;
            var p=s.Project(where());double k=1+.75*Math.Exp(-q*13);scale.ScaleX=scale.ScaleY=k;
            Canvas.SetLeft(label,Math.Max(0,Math.Min(720,p.X-280)));Canvas.SetTop(label,Math.Max(140,p.Y-size*.8-46*Smooth(q/.8)));
        });
    }
    // Sparks, flare, ring and dust where a blow lands.
    static void Burst(Shot s,Random r,Point3D at,double t,double power,bool ground){
        s.sparks.Add(new Mote{born=t-.02,life=.26,at=at,from=.30*power,to=.95*power,sprite=0,tint=0});
        s.sparks.Add(new Mote{born=t-.01,life=.34,at=at,from=.85*power,to=.20*power,sprite=2,tint=1,spin=.12});
        s.sparks.Add(new Mote{born=t,life=.42,at=at,from=.12,to=1.35*power,sprite=3,tint=0});
        for(int i=0;i<(int)(34*power);i++){
            var v=Spread(r);v.Y=v.Y*.7+.25;
            s.sparks.Add(new Mote{born=t+.02*r.NextDouble(),life=.28+.5*r.NextDouble(),at=at+v*.08,speed=v*(2.2+4.4*r.NextDouble())*power,drag=3.4,fall=1.6,from=.035+.03*r.NextDouble(),to=.01,stretch=3.6,sprite=1,tint=i%3==0?2:i%2});
        }
        if(ground)for(int i=0;i<16;i++){
            double a=i*Math.PI/8+r.NextDouble()*.3;var d=new Vector3D(Math.Cos(a),.12+.25*r.NextDouble(),Math.Sin(a));
            s.smoke.Add(new Mote{born=t+.02*r.NextDouble(),life=.7+.4*r.NextDouble(),at=new Point3D(at.X,.10,at.Z)+d*.25,speed=d*(1.5+r.NextDouble())*power,drag=2.6,from=.14,to=.46*power,sprite=i%4,spin=.15});
        }
    }
    static void Rubble(Shot s,Random r,Point3D foot,double height,double t,string color,int count,double power){
        for(int i=0;i<count;i++){
            double q=.05+.11*r.NextDouble();var chunk=Metal(-q,q,q*.7,q*.9,i%3==0?"#4A4552":color,4+i%3);
            var v=Spread(r);v.Y=Math.Abs(v.Y)*1.4+.5;v*=(1.1+1.9*r.NextDouble())*power;
            var at=foot+new Vector3D((r.NextDouble()-.5)*.6,height*r.NextDouble(),(r.NextDouble()-.5)*.5);double spin=r.NextDouble()*700+200;var axis=Spread(r);
            var holder=Group(anime?(Model3D)Drawn(chunk,.012):chunk);s.scene.Children.Add(holder);
            s.parts.Add(z=>{
                double a=z-t;if(a<0){holder.Transform=new ScaleTransform3D(0,0,0);return;}
                double y=at.Y+v.Y*a-4.4*a*a;double land=(v.Y+Math.Sqrt(v.Y*v.Y+17.6*Math.Max(0,at.Y-q)))/8.8;double b=Math.Min(a,land);
                if(a>land)y=q*.6+Math.Abs(Math.Sin((a-land)*9))*.18*Math.Exp(-(a-land)*7);
                double k=1-Smooth((a-.85)/.4);
                holder.Transform=new Transform3DGroup{Children={new ScaleTransform3D(k,k,k),new RotateTransform3D(new AxisAngleRotation3D(axis,spin*b)),new TranslateTransform3D(at.X+v.X*b,Math.Max(q*.5,y),at.Z+v.Z*b)}};
            });
        }
    }
    // Replays only draw the stored scene again. No command is sent to the rules.
    Film lastStrike;bool replaying;
    bool CanReplay{get{return lastStrike!=null&&Chronicled&&!InShot;}}
    void Replay(){
        if(!CanReplay)return;
        films.Clear();showing=lastStrike;replaying=true;StrikeShot(lastStrike);
        if(testing){pose(.5);Snapshot("arena-replay");EndShot(true);return;}
        filmClock=0;hurry=false;shotTime.Restart();CompositionTarget.Rendering+=PlayShot;
    }
    void NextShot(){
        if(films.Count==0)return;
        if(filmSpeed==3&&!testing&&!inspecting&&!setup){films.Clear();Floaters();return;}
        var f=showing=films.Dequeue();ClipsSoon(f);foreach(var next in films)ClipsSoon(next);
        if(f.summon)SummonShot(f);else if(f.death)DefeatShot(f);else StrikeShot(f);
        if(testing){FilmProofs(f);EndShot(false);return;}
        filmClock=0;hurry=false;shotTime.Restart();CompositionTarget.Rendering+=PlayShot;
    }
    void StrikeShot(Film f){
        lastStrike=f;
        Prepare(f);
        var move=MoveOf(f.a,f.skill);string style=move[0];var ink=f.skill?elements[move[1]]:InkOf(f.a,move[1]);
        bool melee=Melee(style),guard=f.blocked,counter=f.selfLoss>0,lord=f.b<=0;
        string special=f.skill||f.captured?null:SignatureOf(f.a);var act=special==null?null:AttackOfDie(f.a);bool grand=act!=null&&act.grand;double lead=grand?1.60:0;
        string heading=f.captured?"C A P T U R E":f.skill?"A B I L I T Y":guard?"G U A R D":counter?"C O U N T E R":lord?"D I R E C T    A T T A C K":"A T T A C K";
        var s=Open(f,heading,ink[0],ink[1]);var r=new Random(f.a*31+f.b*7+79);
        double m=f.side==0?1:-1,X=1.8;
        var self=Perform(f.a);var foe=Perform(f.b);
        bool heavy=self.size>1.62&&melee;
        double W=(melee?.70:.80)+(heavy?.10:0)+lead;
        double flight=melee?.24:style=="beam"||style=="lightning"?.14:style=="cannon"?.24:style=="arrow"?.26:style=="jet"?.26:style=="breath"?.36:.46;
        double I=W+flight,C=I+(grand?.95:.62),D=I+(grand?.58:.20),end=I+(grand?1.75:1.25);
        if(counter)end=C+1.0;if(f.lethal)end=Math.Max(end,D+2.05);if(f.fallen)end=C+2.2;if(f.finale)end=D+2.6;
        s.length=end;
        // Hit stop: time thickens for an instant as the blow lands, longer when it decides the fight.
        impactAt=I;impactHold=f.finale?.20:f.lethal?.13:guard?.05:.075;
        // The caption names the matchup first. Its result appears with the blow.
        string rival=lord?"the Monster Lord":FigureName(f.b);var told=s.caption;told.Visibility=Visibility.Hidden;
        var opening=Fit(overlay,FigureName(f.a)+(f.skill?" uses its ability on ":special!=null?" uses "+special+" on ":" attacks ")+rival,42,700,20,White,760);
        double reveal=counter?C:I;s.parts.Add(t=>{bool done=t>=reveal;told.Visibility=done?Visibility.Visible:Visibility.Hidden;opening.Visibility=done?Visibility.Hidden:Visibility.Visible;});
        s.scene.Children.Add(self.shade);s.scene.Children.Add(foe.shade);s.scene.Children.Add(self.root);s.scene.Children.Add(foe.root);
        double hover=self.aloft?.24:0,foeHover=foe.aloft?.24:0,yaw=68*m;
        double reach=.62+.36*self.size*.5+.30*foe.size*.5;if(style=="thrust")reach+=.20;
        var home=FilmTransform(-X*m,hover,0,self.size,yaw,0);
        Point3D mouth=home.Transform(self.mouth),hand=home.Transform(self.hand);
        bool socketed=self.muzzle!=null&&(self.socket!=null||f.a==216||f.a==256||f.a==1||f.a==32||f.a==133||f.a==243||f.a==245||f.a==72||f.a==181);var from=socketed||style=="breath"||style=="jet"||style=="beam"&&!signatureMoves.ContainsKey(f.a)?mouth:style=="beam"||style=="cannon"||style=="arrow"?mouth:self.mouth.Z>.30&&self.hand==new Point3D(.19,.72,.36)&&!designs.ContainsKey(f.a)?mouth:hand;
        var goal=new Point3D(X*m,foeHover+foe.size*.52,.10);
        var foot=new Point3D(X*m,foeHover,0);
        // Set the strike effects, then the shared impact.
        var charge=new Vector3D();
        if(!melee&&self.muzzle!=null&&from==mouth){
            // Gather at the drawn-back head, then release from the lunging one.
            var drawn=FilmTransform((-X-.20)*m,hover,0,self.size,yaw,2.5*m).Transform(self.muzzle(new Beat{wind=1}));
            from=FilmTransform((-X-(style=="beam"?.10:0))*m,hover,0,self.size,yaw,-3.5*m).Transform(self.muzzle(new Beat{strike=1}));
            charge=drawn-from;self.pose(new Beat());
        }
        var fx=new Fx{s=s,r=r,a=ink[0],b=ink[1],from=melee?hand:from-new Vector3D(.05*m,0,0),goal=goal,foot=foot,m=m,W=W,I=I,charge=charge,grand=grand,melee=melee,big=Math.Max(.8,self.size/1.55),tall=foe.size};
        fx.socket=self.socket;
        fx.Gather();if(act==null||melee||!complete.Contains(act.kind))Launch(fx,style,ink);
        if(act!=null)fx.Play(act.kind,act.count);
        if(grand){
            CutIn(s,self,f.a,special,ink,m,.52,1.48);Mood(s,ink,.30,W,I,I+.55);Banner(s,special,ink,1.60,I+1.0);
            Focus(s,ink[1],W-.34,W+.12,.55,()=>from);Flash(s,"#FFFFFF",I-.02,.62,.20);Focus(s,"#FFFFFF",I,I+.42,.60,()=>goal);
        }else{
            if(special!=null)Banner(s,special,ink,.16,I+.75);
            if(!guard){Flash(s,ink[1],I,f.lethal||f.finale?.55:.30,.18);Focus(s,ink[1],I-.02,I+.26,f.lethal||f.finale?.55:.34,()=>goal);}
        }
        double power=(f.lethal?1.3:1)*(heavy?1.15:1)*(f.finale?1.5:1);
        if(guard){
            for(int i=0;i<18;i++){var v=Spread(r);v.X=-Math.Abs(v.X)*m;s.sparks.Add(new Mote{born=I,life=.4,at=goal+new Vector3D(-.62*m,0,.1),speed=v*3.2,drag=3,fall=1.5,from=.04,to=.01,stretch=3,sprite=1,tint=i%2+1});}
            s.sparks.Add(new Mote{born=I-.01,life=.3,at=goal+new Vector3D(-.62*m,0,.1),from=.8,to=.2,sprite=2,tint=4});
        }else Burst(s,r,goal,I,power*(act==null?1:.7),style=="crush"||style=="dive"||style=="pounce"||style=="cannon"||heavy);
        if(guard||f.shielded)Shield(s,goal+new Vector3D(-.60*m,0,0),m,I,Teal,.62*foe.size);
        if(f.captured)for(int k=0;k<2;k++){
            var loop=new Ribbon("#C86BFF",Gold,34);s.scene.Children.Add(loop.model);int n=k;
            s.parts.Add(t=>{
                double q=Sat((t-I)/.9);if(q<=0||q>=1){loop.Hide();return;}
                loop.Set(u=>new Point3D(foot.X+.62*Math.Cos(u*9+t*7+n*3.14),.1+foe.size*u*Smooth(q*1.6),.62*Math.Sin(u*9+t*7+n*3.14)),u=>.055*Math.Sin(q*3.14),s.eye);
            });
        }
        // The Monster Lord's hearts circle the statue. The struck one breaks.
        if(lord)for(int i=0;i<f.foeHp;i++){
            int n=i;bool broken=i>=f.foeHp-f.foeLoss;var h=Group(Prop(Heart()));s.scene.Children.Add(h);
            Func<double,Point3D> orbit=t=>{double a=Math.Min(t,broken?I:99)*1.25+n*Math.PI*2/f.foeHp;return new Point3D(foot.X+.86*Math.Cos(a),1.05+.07*Math.Sin(t*2.4+n),.86*Math.Sin(a)*.8);};
            var last=orbit(I);
            if(broken){
                Rubble(s,r,new Point3D(last.X,last.Y-.05,last.Z),.1,I,"#E8395C",9,.9);
                for(int j=0;j<26;j++){var v=Spread(r);s.sparks.Add(new Mote{born=I,life=.5+.4*r.NextDouble(),at=last,speed=v*2.3,drag=2,fall=.9,from=.08,to=.01,sprite=j%3==0?2:0,tint=3});}
            }
            s.parts.Add(t=>{
                double beat=1+.09*Math.Pow(Math.Max(0,Math.Sin(t*5.2+n)),4),k=broken&&t>=I?0:.17*beat;
                h.Transform=FilmTransform(orbit(t).X,orbit(t).Y,orbit(t).Z,k,t*70+n*40,0);
            });
        }
        double gone=double.MaxValue,lost=double.MaxValue;
        Func<double,double,Transform3D> beaten=(e,side)=>FilmTransform((X+.34)*m,foeHover*(1-e),0,foe.size,68*side,-LeanOf(MannerOf(f.b))*e*m*(lord?.3:1));
        if(f.lethal)gone=Undo(s,r,f.b,foe,beaten(1,-m),new Point3D((X+.34)*m,0,0),D,m,ink);
        if(f.finale){
            gone=Undo(s,r,f.b,foe,FilmTransform(X*m,0,0,foe.size,-68*m,-LeanOf("stone")*m*.3),foot,D+.25,m,ink);
            for(int i=0;i<3;i++)Burst(s,r,foot+new Vector3D((r.NextDouble()-.5)*.7,.4+.4*i,.2),D+.12*i,.8,i==2);
            var pillar=new Ribbon(Gold,"#FFFFFF",12);s.scene.Children.Add(pillar.model);
            s.parts.Add(t=>{double q=Sat((t-D-.4)/1.2);if(q<=0||q>=1){pillar.Hide();return;}pillar.Set(u=>new Point3D(foot.X,-.3+5.2*u,0),u=>.72*Math.Sin(q*3.14),s.eye);});
        }
        var near=new Point3D((X-reach)*m,0,0);
        var struck=melee?near:new Point3D(-X*m,0,0);
        if(counter){
            var mark=struck+new Vector3D(0,self.size*.5+hover,.1);
            if(!melee){
                // An answering bolt crosses the arena.
                var bolt=new Ribbon(SideColors[1-f.side],"#FFFFFF",18);s.scene.Children.Add(bolt.model);
                s.parts.Add(t=>{double q=(t-C+.18)/.20;if(q<0||q>1.5){bolt.Hide();return;}bolt.Set(u=>Mix(goal,mark,Sat(q-.35+.35*u))+new Vector3D(0,.25*Math.Sin(3.14*Sat(q-.35+.35*u)),0),u=>.13*Math.Sin(u*3.14),s.eye);});
            }
            Burst(s,r,mark,C,.9,false);if(f.fallen)lost=Undo(s,r,f.a,self,FilmTransform(struck.X-.30*m,0,0,self.size,68*m,LeanOf(MannerOf(f.a))*m),new Point3D(struck.X-.30*m,0,0),C+.12,-m,ink);
        }
        var flash=new PointLight(Colors.Black,goal+new Vector3D(-.4*m,.6,1.1)){Range=7};s.scene.Children.Add(flash);
        var glow=new PointLight(Colors.Black,from){Range=5};s.scene.Children.Add(glow);
        var hot=Col(ink[1]);var warm=Col(ink[0]);
        double freeze=f.lethal||f.finale?.15:.09;
        // Camera: establish, close on the attacker, travel with the blow, land on the target.
        s.Key(0,-3.4*m,1.5,4.6,-.5*m,.80,0,44);
        s.Key(grand?.46:W*.45,-3.0*m,1.0,3.5,-1.5*m,.92,0,38);
        s.Key(W-.05,(grand?-.95:-2.5)*m,grand?.55:.85,grand?3.5:3.2,-1.2*m,.90,0,40);
        s.Key(I-.04,.7*m,1.05,3.9,1.25*m,.80,0,42);
        s.Key(I+.30,2.7*m,1.0,3.5,1.35*m,.78,0,40);if(grand&&!counter&&!f.finale)s.Key(I+.62,2.2*m,1.35,4.5,1.2*m,.85,0,42);
        if(counter){s.Key(C-.15,1.4*m,1.1,4.6,(melee?1.0:-.3)*m,.8,0,43);s.Key(C+.35,(melee?.2:-2.6)*m,1.05,3.8,struck.X,.78,0,40);}
        else if(f.finale){s.Key(D+.3,1.2*m,.6,4.2,1.7*m,.9,0,44);s.Key(D+1.5,.2*m,2.2,5.6,1.6*m,1.0,0,46);}
        else if(f.lethal)s.Key(D+1.5,2.3*m,1.15,4.0,1.65*m,.74,0,41);
        s.Key(end,.35*m,1.9,5.6,.2*m,.72,0,45);
        // Fit the measured outlines between the health plates and the caption.
        var body=Outline(self,new Beat(),new Beat{wind=.5},new Beat{wind=1});var coil=Outline(self,new Beat{clock=.45,act=.25,wind=.8},new Beat{clock=.6,act=.36,wind=1});var lunge=Outline(self,new Beat{strike=1});var other3=Placed(Outline(foe,new Beat()),FilmTransform(X*m,foeHover,0,foe.size,-yaw,0));
        var ready=Placed(body,FilmTransform((-X-.10)*m,hover,0,self.size,yaw,2*m));
        // Dives and pounces leave the floor before the blow.
        var risen=style=="dive"?ready.Concat(Placed(body,FilmTransform((-X-.10)*m,hover+.40,0,self.size,yaw,2*m))).ToArray():ready;
        // The last moment before the blow: drawn back, twisted and tilted.
        risen=risen.Concat(Placed(coil,FilmTransform((-X-.20)*m,hover+(style=="dive"?.36:0),0,self.size,yaw+(style=="slash"||style=="claw"?-26*m:0),(melee?5:2.5)*m))).ToArray();
        int brow=f.a==50||f.a==59?16:0; // the widest wings need a little more sky
        Hold(s,0,ready.Concat(other3).ToArray(),10,150+brow,1270,662);Hold(s,1,risen,-30,170+brow,1310,656);Hold(s,2,risen,-30,184+brow,1310,650);Near(s,1,ready,255);Near(s,2,ready,245);Hold(s,1,risen,-30,170+brow,1310,656);Hold(s,2,risen,-30,184+brow,1310,650);
        Hold(s,3,melee?other3.Concat(Placed(lunge,FilmTransform((X-reach)*m,hover,0,self.size,yaw,-3*m))).ToArray():other3,-40,140,1320,676);
        Hold(s,4,other3,-20,140,1300,672);
        filmed=s;filmSelf=self;filmFoe=foe;
        s.shake=t=>((grand?.016*Smooth((t-1.5)/(W-1.6))*(1-Smooth((t-I)/.1))+.085*Pulse(t-I,2.6):0)+.075*Pulse(t-I,7)*(guard?.5:1)+(counter?.05*Pulse(t-C,8):0)+(f.finale?.05*Pulse(t-D-.45,2.5):0))*power;
        bool left=f.side==0;
        var mine=Plate(s.c,left,FigureName(f.a),SideColors[f.side],f.selfHp,f.selfMax,f.selfLoss,C);
        var other=lord?null:Plate(s.c,!left,FigureName(f.b),SideColors[1-f.side],f.foeHp,f.foeMax,f.foeLoss,I);
        s.parts.Add(mine);if(other!=null)s.parts.Add(other);
        if(lord){
            int x=left?876:34;Box(s.c,x,70,370,62,"#D60A1524",SideColors[1-f.side],8);Fit(s.c,Player(1-f.side)+"  •  Monster Lord",x+14,78,16,White,340);
            for(int i=0;i<Math.Max(3,f.foeHp);i++){
                bool full=i<f.foeHp,broken=full&&i>=f.foeHp-f.foeLoss;var h=Text(s.c,"♥",x+14+i*30,97,24,full?Coral:"#33415A",0,true);
                if(broken)s.parts.Add(t=>{h.Opacity=t<I?1:.18+.82*Math.Max(0,1-(t-I)*3);});
            }
        }
        Pop(s,f.captured?"Captured":guard?"Blocked":f.foeLoss>0?"−"+f.foeLoss+(lord?" ♥":""):counter?"Repelled":"No damage",guard?Teal:f.captured?"#E3A8FF":f.foeLoss>0?"#FFE3A0":White,I+.02,()=>new Point3D(X*m,foeHover+foe.size*.95,0),guard||f.captured||f.foeLoss==0?42:60);
        if(counter)Pop(s,"−"+f.selfLoss,"#FF9D9D",C+.02,()=>struck+new Vector3D(0,hover+self.size*.95,0),54);
        if(f.lethal||f.fallen)Pop(s,"Destroyed",Coral,(f.lethal?D:C+.12)+giveWay+.10,()=>(f.lethal?foot:struck)+new Vector3D(0,.35,0),30);
        if(f.finale)Pop(s,"Final blow",Gold,D+.55,()=>foot+new Vector3D(0,.6,0),46);
        if(melee)Ghosts(s,self,ink[0],W-.02,I+.05,t=>{double q=Sat((t-W+.13)/(I-.03-W+.13)),g=q*q*(3-2*q),x=-X+(2*X-reach)*g-.20*(1-Smooth((t-W+.05)/.11)),y=hover+(style=="dive"?.36*Math.Sin(3.14*Sat((t-.12)/(I-.12)))+.10*g:style=="pounce"||style=="claw"||style=="bite"?.42*Math.Sin(3.14*g):.09*Math.Abs(Math.Sin(g*9.4)));return FilmTransform(x*m,y,0,self.size,yaw+(style=="slash"||style=="claw"?12*m:0),-4*m);});
        // Sound follows the same clock as the picture.
        // The numbers below 100 are effects from the supplied Workshop game; the others were made for this one.
        int release=style=="breath"||style=="jet"?103:style=="lightning"?45:style=="cannon"?107:style=="beam"?104:melee?74:style=="arrow"?72:41;
        int blow=guard?110:lord&&f.foeLoss>0?108:melee?(heavy||style=="crush"||style=="dive"||style=="pounce"?73:50):style=="cannon"||style=="breath"||heavy?55:40;
        string cry=act==null?null:SoundFile(f.a);
        if(cry!=null)s.Cue(grand?.98:.12,()=>PlayClip(cry,false));else s.Cue(.12,()=>Cue(style=="breath"||style=="bite"?112:melee?20:102));s.Cue(W,()=>Cue(release));if(act!=null)s.Cue(grand?.60:.10,()=>Shout(f.a));
        s.Cue(I,()=>Cue(blow));if(guard)s.Cue(I+.02,()=>Cue(28));
        if(counter){s.Cue(C-.16,()=>Cue(74));s.Cue(C,()=>Cue(50));}
        if(grand){s.Cue(.98,()=>Cue(102));if(cry==null&&(style=="breath"||style=="bite"||style=="beam"&&f.a!=220))s.Cue(1.15,()=>Cue(112));s.Cue(I+.16,()=>Cue(106));}
        if(f.lethal){string how=MannerOf(f.b);s.Cue(D+giveWay,()=>Cue(how=="stone"?111:how=="metal"?106:33));}
        if(f.fallen)s.Cue(C+.12+giveWay,()=>Cue(33));if(f.finale)s.Cue(D+.25+giveWay,()=>Cue(106));
        if(f.captured)s.Cue(I+.1,()=>Cue(109));
        Roll(s,clock=>{
            // Hit-stop: story time almost halts for a few frames at contact.
            double t=clock<I?clock:clock<I+freeze?I+(clock-I)*.12:clock-freeze*.88*(1-Smooth((clock-I-freeze)/.5));
            double hold=melee?I+.18:grand?I+.52:I+.14;double tell=lead==0||t<=0?t:t<W?t*(W-lead)/W:t-lead;double tremble=grand?.035*Math.Sin(t*67)*Smooth((t-1.2)/.6)*(1-Smooth((t-W+.05)/.1)):0;
            var b=new Beat{clock=t,act=Sat((tell-.1)/(I-lead+.45)),wind=Smooth((t-.10)/(grand?1.0:W-.22))*(1-Smooth((t-W+.05)/.11))+tremble,strike=Smooth((t-W+.05)/(melee?flight:.16))*(1-Smooth((t-hold)/.42))};
            // Intake before release, hold through the beam, close on recovery.
            if(!f.skill&&!f.captured){
                double close=style=="bite"?I-.045:grand?I+.46:I+.08;
                b.gape=Smooth((t-W+.43)/.34)*(1-Smooth((t-close)/(style=="bite"?.09:.26)));
            }
            if(counter){b.hit=Pulse(t-C);if(f.fallen)b.fall=Smooth((t-C-.12)/(giveWay-.04));}
            var e=new Beat{clock=t*.9+1.3,hit=(guard?.30:1)*Pulse(t-I)*(f.foeLoss>0||guard||f.captured?1:.4)};
            if(guard||f.shielded)e.wind=.55*Smooth((t-I+.42)/.25)*(1-Smooth((t-I-.4)/.3));
            if(counter){e.wind=Math.Max(e.wind,Smooth((t-C+.36)/.16)*(1-Smooth((t-C+.17)/.08)));e.strike=Smooth((t-C+.17)/.15)*(1-Smooth((t-C-.14)/.35));e.act=Sat((t-C+.35)/.8);}
            if(f.lethal||f.finale)e.fall=Smooth((t-D-(f.finale?.25:0))/(giveWay-.04));
            double go=0;
            if(melee){
                double q=Sat((t-W+.13)/(I-.03-W+.13));go=q*q*(3-2*q);
                if(!f.fallen)go*=1-Smooth((t-(counter?C+.32:I+.46))/.52);
            }
            double x=-X+(2*X-reach)*go-.20*b.wind,y=hover+(self.aloft?.05*Math.Sin(t*3):0);
            if(style=="dive")y+=.36*Math.Sin(3.14*Sat((t-.12)/(I-.12)))*(t<I?1:0)+.10*go;
            else if(style=="pounce"||style=="claw"||style=="bite")y+=.42*Math.Sin(3.14*go)*(t<I?1:.35);
            else if(melee)y+=.09*Math.Abs(Math.Sin(go*9.4));
            if(!melee&&(style=="cannon"||style=="beam"))x-=.20*Pulse(t-W,5);
            x-=(counter?.30:0)*Smooth((t-C)/.12)*(f.fallen?1:1-Smooth((t-C-.3)/.4));
            double fade=t>=lost?0:1;
            double twist=style=="slash"||style=="claw"?(-26*b.wind+30*b.strike)*m:0;
            self.pose(b);
            if(f.fallen&&b.fall>0){double q=b.fall;x+=(struck.X*m-.30-x)*q;y*=1-q;twist*=1-q;self.Place(FilmTransform(x*m,y,0,Math.Max(.0001,self.size*fade),yaw+twist,(13*b.hit*(1-q)+LeanOf(MannerOf(f.a))*q)*m));}
            else self.Place(FilmTransform(x*m,y,0,Math.Max(.0001,self.size*fade),yaw+twist,(-7*b.strike+5*b.wind+13*b.hit)*m*(melee?1:.5)));
            double knock=lord?0:(guard?.10:f.foeLoss>0?.34:.12)*Smooth((t-I)/.11)*(f.lethal?1:1-Smooth((t-I-.36)/.45));
            double stay=t>=gone?0:1;
            double turn=f.captured?180*Smooth((t-I-.1)/.6):0,step=counter&&melee?-.14*e.strike:0,rattle=lord?Math.Sin(t*75)*3.2*Pulse(t-I,5):0;
            foe.pose(e);foe.Place(FilmTransform((X+knock+step)*m,foeHover+(foe.aloft?.05*Math.Sin(t*2.7+1):0),0,Math.Max(.0001,foe.size*stay),-yaw+turn,(-14*e.hit*(guard?.3:1))*m+rattle));
            if((f.lethal||f.finale)&&e.fall>0){double q=e.fall,lean=(f.finale?-LeanOf("stone")*.3:-LeanOf(MannerOf(f.b)))*q*m-14*e.hit*(1-q)*m;foe.Place(FilmTransform((X+(f.finale?0:.34)*(f.lethal?1:knock/.34))*m,(foeHover+(foe.aloft?.05*Math.Sin(t*2.7+1):0))*(1-q),0,Math.Max(.0001,foe.size*stay),-yaw,lean+rattle*(1-q)));}
            double p=Pulse(t-I,6)*(guard?.6:1);flash.Color=Color.FromRgb((byte)(hot.R*p),(byte)(hot.G*p),(byte)(hot.B*p));
            double g=melee?0:Smooth((t-.2)/(W-.2))*(1-Smooth((t-I)/.25));glow.Color=Color.FromRgb((byte)(warm.R*g),(byte)(warm.G*g),(byte)(warm.B*g));
        });
    }
    static void Shield(Shot s,Point3D at,double m,double I,string tint,double radius){
        for(int k=0;k<3;k++){
            var ring=new Ribbon(tint,"#FFFFFF",k==0?7:4);s.scene.Children.Add(ring.model);int n=k;
            s.parts.Add(t=>{
                double q=Smooth((t-I+.24)/.16)*(1-Smooth((t-I-.42)/.25));if(q<.01){ring.Hide();return;}
                double pulse=1+.10*Pulse(t-I,6),R=radius*q*pulse;
                if(n==0)ring.Set(u=>{double a=Math.Round(u*6)*1.0472+.5236;double f=u*6-Math.Floor(u*6);var p=Hex(at,R,Math.Floor(u*6),m);var z=Hex(at,R,Math.Floor(u*6)+1,m);return u>=1?p:Mix(p,z,f);},u=>.045,s.eye);
                else ring.Set(u=>Mix(Hex(at,R*.98,n*1.5-1.5+(n==1?0:1.5),m),Hex(at,R*.98,n*1.5+1.5+(n==1?0:1.5),m),u),u=>.018,s.eye);
            });
        }
        for(int i=0;i<6;i++)s.sparks.Add(new Mote{born=I-.18+.02*i,life=.8,at=Hex(at,radius,i,m),from=.12,to=.05,sprite=2,tint=1});
    }
    static Point3D Hex(Point3D at,double r,double k,double m){double a=k*1.0472+.5236;return new Point3D(at.X-.10*m*Math.Cos(a),at.Y+r*Math.Sin(a),at.Z+r*Math.Cos(a));}
    static void Launch(Fx fx,string style,string[] ink){
        var s=fx.s;var r=fx.r;Point3D from=fx.from,goal=fx.goal;double m=fx.m,W=fx.W,I=fx.I;
        Func<int,Ribbon> strip=n=>{var q=new Ribbon(ink[0],ink[1],n);s.light.Children.Add(q.model);return q;};
        switch(style){
        case "slash":{
            for(int k=0;k<2;k++){
                var arc=strip(30);int n=k;
                s.parts.Add(t=>{
                    double q=(t-I+.10-.035*n)/.17;if(q<0||q>2.2){arc.Hide();return;}
                    double head=Sat(q),tail=Sat((q-.55)/1.5);
                    arc.Set(u=>{double a=2.25-3.5*(tail+(head-tail)*u);double R=.98-.09*n;return new Point3D(goal.X-(.42-.62*R*Math.Cos(a))*m,goal.Y+R*.95*Math.Sin(a),.16+.62*Math.Cos(a));},u=>(.17-.07*n)*Math.Pow(Math.Sin(3.14*Math.Pow(u,.7)),.8)*(1-tail),s.eye);
                });
            }
            break;}
        case "claw":
            for(int k=-1;k<=1;k++){
                var mark=strip(16);int n=k;
                s.parts.Add(t=>{
                    double q=(t-I+.05-.02*n)/.11;if(q<0||q>3.2){mark.Hide();return;}
                    double head=Sat(q),fade=1-Sat((q-1.2)/2);
                    mark.Set(u=>{double a=head*u;return new Point3D(goal.X+(-.45+.85*a+.17*n)*m,goal.Y+.58-1.12*a+.15*n+.12*Math.Sin(a*3.14),goal.Z+.34);},u=>.070*Math.Sin(3.14*u)*fade,s.eye);
                });
            }
            break;
        case "bite":
            foreach(int v in new[]{-1,1}){
                var jaw=strip(18);int n=v;
                s.parts.Add(t=>{
                    double q=(t-I+.12)/.13;if(q<0||q>2.6){jaw.Hide();return;}
                    double gap=.62*(1-Smooth(q))+.05,fade=1-Sat((q-1.1)/1.5);
                    jaw.Set(u=>new Point3D(goal.X+(-.55+1.0*u)*m,goal.Y+n*(gap+.16*Math.Sin(3.14*u))-n*.10*Math.Abs(Math.Sin(u*15.7)),goal.Z+.32),u=>.085*Math.Sin(3.14*u)*fade,s.eye);
                });
            }
            break;
        case "thrust":{
            var lance=strip(14);
            s.parts.Add(t=>{double q=(t-I+.09)/.10;if(q<0||q>3){lance.Hide();return;}double fade=1-Sat((q-1)/2);lance.Set(u=>new Point3D(goal.X+(-1.5+2.3*u*Sat(q))*m,goal.Y+.06,goal.Z+.16),u=>.12*Math.Sin(3.14*Math.Pow(u,1.8))*fade,s.eye);});
            for(int i=0;i<3;i++)s.sparks.Add(new Mote{born=I+.03*i,life=.36,at=goal+new Vector3D(.16*i*m,0,.1),from=.10,to=.62-.12*i,sprite=3,tint=i%2});
            break;}
        case "crush":{
            var arc=strip(22);var wave=strip(40);
            s.parts.Add(t=>{
                double q=(t-I+.12)/.13;if(q<0||q>1.9)arc.Hide();else{double tail=Sat((q-.7)/1.2);arc.Set(u=>{double a=tail+(Sat(q)-tail)*u;return new Point3D(goal.X+(-1.05+1.0*Math.Sin(a*1.57))*m,goal.Y+1.15*Math.Cos(a*1.57)+.1,.24);},u=>.20*Math.Sin(3.14*Math.Pow(u,.8))*(1-tail),s.eye);}
                double w=Sat((t-I)/.55);if(w<=0||w>=1)wave.Hide();else wave.Set(u=>new Point3D(goal.X+(.2+1.9*Math.Sqrt(w))*Math.Cos(u*6.283),.05,(.2+1.9*Math.Sqrt(w))*Math.Sin(u*6.283)),u=>.12*(1-w),s.eye);
            });
            break;}
        case "dive":case "pounce":
            for(int k=0;k<5;k++){
                var trail=strip(12);double z=(k-2)*.16,y=.2*Math.Sin(k*2.1);int n=k;
                s.parts.Add(t=>{double q=(t-W+.02)/(I-W);if(q<0||q>2){trail.Hide();return;}double head=Sat(q),tail=Sat(q-.7);trail.Set(u=>{double a=tail+(head-tail)*u;return new Point3D((-1.5+3.0*a)*m,goal.Y+y+(style=="dive"?1.0*(1-a)*(1-a):.5*Math.Sin(3.14*a)*.6),z);},u=>.045*u*(1-Sat(q-1)),s.eye);});
            }
            break;
        case "beam":fx.Beam(from,goal,W,I,I+.34,.15);fx.Blast(goal,I,.8);break;
        case "lightning":fx.Play("thunder",3);break;
        case "breath":
            for(int i=0;i<230;i++){
                double e=W-.02+(I-W+.20)*i/230.0,fly=I-W;var v=Spread(r);var d=(goal-from);double k=.86+.3*r.NextDouble();
                s.sparks.Add(new Mote{born=e,life=fly*k+.10,at=from+v*.02,speed=(d+v*.42)/fly,drag=.15,fall=-.25,from=.08,to=.34+.20*r.NextDouble(),sprite=i%23==0?2:0,tint=i%5==0?1:0,spin=r.NextDouble()-.5});
            }
            for(int i=0;i<22;i++)s.smoke.Add(new Mote{born=I+.05+.012*i,life=.8,at=goal+Spread(r)*.3,speed=new Vector3D(.4*m,1.1,0)+Spread(r)*.6,drag=1.2,from=.14,to=.46,tint=1,sprite=i%4});
            break;
        case "jet":{
            var stream=strip(24);
            s.parts.Add(t=>{double reach=Sat((t-W)/(I-W)),fade=1-Smooth((t-I-.24)/.2);if(reach<=0||fade<=.01){stream.Hide();return;}var tip=Mix(from,goal,reach);stream.Set(u=>Mix(from,tip,u)+new Vector3D(0,.20*Math.Sin(3.14*u)*reach+.03*Math.Sin(u*19-t*48),0),u=>(.10+.07*u)*fade,s.eye);});
            for(int i=0;i<60;i++){double u=r.NextDouble();var v=Spread(r);s.sparks.Add(new Mote{born=W+u*(I-W)+.25*r.NextDouble(),life=.5,at=Mix(from,goal,u)+new Vector3D(0,.2*Math.Sin(3.14*u),0),speed=v*.9+new Vector3D(1.6*m,.5,0),drag=1,fall=2.4,from=.055,to=.02,sprite=0,tint=i%2});}
            break;}
        case "cannon":
            for(int k=0;k<3;k++){
                double lag=.05*k,fly=I-W-.05*k*.5;var side=new Vector3D(0,.10*(k-1),.12*(k-1));var shell=strip(8);int n=k;
                Func<double,Point3D> path=u=>Mix(from+side,goal+side,u)+new Vector3D(0,.12*Math.Sin(3.14*u),0);
                s.parts.Add(t=>{double q=(t-W-lag)/fly;if(q<0||q>1){shell.Hide();return;}shell.Set(u=>path(Math.Max(0,q-.20+.20*u)),u=>.12*Math.Pow(u,.7),s.eye);});
                for(int i=0;i<12;i++){double u=i/12.0;s.smoke.Add(new Mote{born=W+lag+u*fly,life=.55,at=path(u),speed=Spread(r)*.25+new Vector3D(0,.3,0),drag=1,from=.05,to=.20,sprite=i%4,tint=0});}
                s.sparks.Add(new Mote{born=W+lag,life=.15,at=from+side,from=.5,to=.14,sprite=2,tint=1});
                if(k>0)Burst(s,r,goal+side*2.2,I+.09*k,.6,false);
            }
            break;
        case "arrow":
            for(int k=0;k<5;k++){
                double lag=.035*k,fly=I-W;var side=new Vector3D(0,.17*Math.Sin(k*2.3),.15*Math.Cos(k*2.3));var dart=strip(8);
                s.parts.Add(t=>{double q=(t-W-lag+.03)/fly;if(q<0||q>1){dart.Hide();return;}dart.Set(u=>Mix(from,goal+side,Math.Max(0,q-.26+.26*u))+new Vector3D(0,.16*Math.Sin(3.14*q),0),u=>.055*Math.Pow(u,.5),s.eye);});
                s.sparks.Add(new Mote{born=I+lag,life=.22,at=goal+side,from=.34,to=.06,sprite=2,tint=1});
            }
            break;
        case "soul":
            for(int k=0;k<6;k++){
                double lag=.035*k,a=k*1.05,fly=I-W;
                Func<double,Point3D> path=u=>Mix(from,goal,u)+new Vector3D(0,Math.Sin(3.14*u)*.75*Math.Sin(a+u*4),Math.Sin(3.14*u)*.75*Math.Cos(a+u*4));
                for(int i=0;i<15;i++){double u=i/14.0;s.sparks.Add(new Mote{born=W+lag+u*fly,life=.30,at=path(u),speed=new Vector3D(0,.15,0),from=.15,to=.02,sprite=0,tint=i%5==0?1:0});}
                var wisp=strip(10);s.parts.Add(t=>{double q=(t-W-lag)/fly;if(q<0||q>1.1){wisp.Hide();return;}wisp.Set(u=>path(Sat(q-.28+.28*u)),u=>.10*u,s.eye);});
            }
            break;
        case "spores":
            for(int i=0;i<84;i++){
                double fly=(I-W)*(.85+.4*r.NextDouble()),a=r.NextDouble()*6.283,q=.35*r.NextDouble();var side=new Vector3D(0,q*Math.Sin(a),q*Math.Cos(a));
                s.sparks.Add(new Mote{born=W-.08+.24*r.NextDouble(),life=fly+.55,at=from+side*.3,speed=((goal-from)+side*1.5)*(1.9/fly),drag=1.8/fly,fall=.10,from=.085,to=.05,sprite=i%3==0?2:0,tint=i%2,spin=1.5});
            }
            for(int i=0;i<12;i++)s.smoke.Add(new Mote{born=I+.02*i,life=.9,at=goal+Spread(r)*.35,speed=Spread(r)*.5,drag=1,from=.2,to=.45,sprite=i%4,tint=0});
            break;
        default:{
            // Spell: a sigil opens beneath the caster, then three orbs spiral out.
            for(int k=0;k<2;k++){
                var sigil=strip(44);int n=k;double foot=-1.8*m;
                s.parts.Add(t=>{double q=Smooth((t-.12)/.3)*(1-Smooth((t-W-.05)/.3));if(q<.01){sigil.Hide();return;}double R=(.86-.24*n)*q;sigil.Set(u=>{double a=u*6.2832+t*(n==0?1.4:-2.1),z=R*(n==0?1:1+.16*Math.Cos(a*6));return new Point3D(foot+z*Math.Cos(a),.04,z*Math.Sin(a));},u=>.045,s.eye);});
            }
            for(int k=0;k<3;k++){
                double a=k*2.094,fly=I-W;Func<double,Point3D> path=u=>Mix(from,goal,u)+new Vector3D(0,.34*Math.Sin(3.14*u)*Math.Sin(a+u*8)+.18*Math.Sin(3.14*u),.34*Math.Sin(3.14*u)*Math.Cos(a+u*8));
                for(int i=0;i<24;i++){double u=i/23.0;s.sparks.Add(new Mote{born=W+u*fly,life=.24,at=path(u),speed=Spread(r)*.2,from=.21-.02*k,to=.02,sprite=i%6==0?2:0,tint=i%4==0?1:0});}
                var tail=strip(12);s.parts.Add(t=>{double q=(t-W)/fly;if(q<0||q>1.1){tail.Hide();return;}tail.Set(u=>path(Sat(q-.32+.32*u)),u=>.13*u,s.eye);});
            }
            for(int i=0;i<3;i++)s.sparks.Add(new Mote{born=I+.05*i,life=.5,at=goal,from=.15,to=1.0+.35*i,sprite=3,tint=i%2});
            break;}
        }
    }
    // Card data fills the gauges when a preview has no duel behind it.
    void Prepare(Film f){
        if(f.foeMax==0&&f.selfMax==0){
            Card a=f.a>0&&NativeText.ContainsKey(f.a)||f.a==999?FindCard(f.a==999?245:f.a):null,b=f.b>0&&NativeText.ContainsKey(f.b)?FindCard(f.b):null;
            f.selfMax=f.selfHp=a==null?10:int.Parse(a.r[5]);
            f.foeMax=f.foeHp=f.b<=0?3:b==null?10:int.Parse(b.r[5]);
            if(f.counter)f.selfLoss=Math.Min(f.selfHp,f.loss);else f.foeLoss=Math.Min(f.foeHp,f.b<=0?1:f.loss);
        }
        f.blocked|=f.foeLoss==0&&f.selfLoss==0&&!f.captured&&!f.skill;
    }
    // The full-length voice takes drive these landmarks in seconds. Other recordings
    // use a shorter presentation and continue through the transition back to play.
    void GrandArrival(Film f,string line){
        int id=f.a;bool fusion=id==133;
        bool kaiba=fusion&&line=="SummonSound/JA/133.wav";
        bool full=line!=null&&(line=="SummonSound/EN/133.wav"&&id==133||line=="SummonSound/JA/1.wav"&&id==1);
        double m=f.side==0?1:-1, reveal=kaiba?5.18:full?(fusion?13.35:4.83):(fusion?4.65:2.06);
        double end=kaiba?8.21:full?(fusion?20.45:8.68):reveal+2.35;
        string hue=id==272?"#EA255F":id==219?"#22E2AC":"#55CEFF";
        var s=Open(f,fusion?"F U S I O N    S U M M O N":"D I M E N S I O N    S U M M O N",hue,"#FFFFFF");
        var card=FindCard(id);s.length=end;Unfold(s,card,hue,m,f.layout);
        var actor=Perform(id);s.scene.Children.Add(actor.shade);s.scene.Children.Add(actor.root);
        filmed=s;filmSelf=actor;
        // Approach from above, follow the convergence, then rise from floor level.
        s.Key(0,-2*m,2.4,4.2,0,.43,0,40);
        s.Key(.78,-.9*m,1.35,3.8,0,.61,0,42);
        s.Key(reveal*.54,2.4*m,1.85,fusion?6.6:4,0,1.03,0,43);
        s.Key(reveal*.79,-1.7*m,2.45,fusion?6:4,0,1.06,0,42);
        s.Key(reveal-.14,-.2*m,1.12,3.4,0,1.1,0,40);
        s.Key(reveal+.51,-1.4*m,.46,4.95,0,1.03,0,42);
        s.Key(reveal+(end-reveal)*.59,1.1*m,1.4,4.2,0,1.13,0,40);
        s.Key(end,.05*m,.97,5.25,0,1.02,0,42);
        var rng=new Random(710+id);
        for(int i=0;i<3;i++){
            int n=i;double birth=fusion?(.68+n*(reveal*.19)):.32;
            var strand=new Ribbon(hue,"#FFFFFF",44);s.scene.Children.Add(strand.model);
            Actor wing=null;
            if(fusion){wing=Perform(1);s.scene.Children.Add(wing.root);s.Cue(birth,()=>Cue(101));}
            s.parts.Add(t=>{
                double p=Smooth((t-birth)/.58),collapse=Smooth((t-reveal*.73)/(reveal*.27));
                double a=2.0944*n+m*(t*.52+collapse*3),radius=(1-collapse)*(fusion?1.86:1.04);
                if(wing!=null){
                    double size=p*(1-collapse);
                    if(size>.001)wing.pose(new Beat{clock=t+n,wind=collapse,act=p*.2});
                    wing.Place(FilmTransform(radius*Math.Sin(a),.58+.18*Math.Sin(t*2+n)+.49*collapse,radius*Math.Cos(a),
                        Math.Max(.0001,size*1.14),a*57.296+180-63*m,-8+18*collapse));
                }
                if(t<birth||t>=reveal+.03){strand.Hide();return;}
                strand.Set(u=>{double b=a-m*(1-u)*(fusion?2.45:4.1);
                    return new Point3D(Math.Sin(b)*radius*u,.05+u*(1+.18*Math.Sin(2*t+n)),Math.Cos(b)*radius*u);},
                    u=>.056*p*Math.Sin(u*3.14159)*(1+collapse),s.eye);
            });
        }
        for(int i=0;i<3;i++){
            int n=i;var ring=new Ribbon(i==1?Gold:hue,"#FFFFFF",60);s.scene.Children.Add(ring.model);
            s.parts.Add(t=>{
                double k=Sat((t-.35)/.53)*(1-Smooth((t-end+.94)/.86)),r=(.71+.30*n+.10*Math.Sin(3*t+n)+1.2*Pulse(t-reveal,3))*k;
                ring.Set(u=>{double a=u*6.283185+t*(n==1?-1:1);
                    return new Point3D(r*Math.Cos(a),.05+.025*n+.09*Math.Sin(6*a)*k,r*Math.Sin(a));},
                    u=>k*(.012+.012*Math.Pow(Math.Cos(u*37.7),6)),s.eye);
            });
        }
        for(int i=0;i<190;i++){
            double a=6.283*rng.NextDouble();bool burst=i<82;
            double radius=burst?.09:1.45*rng.NextDouble();
            s.sparks.Add(new Mote{born=burst?reveal+.20*rng.NextDouble():.44+(end-.85)*rng.NextDouble(),
                at=new Point3D(radius*Math.Cos(a),burst?.88:.06,radius*Math.Sin(a)),life=.54+rng.NextDouble(),
                speed=new Vector3D(Math.Cos(a)*(burst?4:.3),1.4+2*rng.NextDouble(),Math.Sin(a)*(burst?4:.3)),
                fall=burst?1.48:0,from=burst?.115:.064,to=.001,tint=i%5==1?2:i%2,sprite=i%3==0?2:0});
        }
        var lamp=new PointLight(Col(hue),new Point3D(0,1.3,1.2)){Range=4};s.scene.Children.Add(lamp);
        var flash=Box(s.fx,0,56,1280,616,"#E5F8FF");flash.IsHitTestVisible=false;
        var title=Put(s.fx,new Canvas{Width=1280,Height=118,IsHitTestVisible=false},0,535);
        Box(title,0,0,1280,118,"#C2040918");
        Line(title,320,0,960,0,Gold,1.4);
        Text(title,card.name,0,12,38,White,1280,true,"Georgia").TextAlignment=TextAlignment.Center;
        Text(title,"★ "+card.r[3]+"     /     "+card.r[4].ToUpper()+"      •      "+card.Stats,0,73,18,Gold,1280,true).TextAlignment=TextAlignment.Center;
        double cryAt=kaiba?5.52:full&&fusion?15.42:reveal+.81;
        s.light0=t=>.57+.43*Smooth((t-reveal+.04)/.65);
        s.shake=t=>.059*Pulse(t-reveal,4)+.034*Pulse(t-cryAt,4);
        s.Cue(.02,()=>{if(sound!=null)sound.BeginSummon(fusion?16:21);});
        if(line!=null)s.Cue(.05,()=>PlayClip(line,true));
        s.Cue(reveal-.56,()=>Cue(102));s.Cue(reveal,()=>Cue(25));
        if(line==null||fusion)s.Cue(cryAt,()=>{var roar=SoundFile(id);if(roar!=null)PlayClip(roar,false);else if(line==null)Cue(112);});
        Roll(s,t=>{
            double grow=Smooth((t-reveal+.13)/.60),roar=Pulse(t-cryAt,2.1);
            double charge=Smooth((t-reveal+.57)/.60)*(1-Smooth((t-reveal)/.47));
            flash.Opacity=.88*charge;
            title.Opacity=Smooth((t-(full&&fusion?16.8:reveal+.9))/.42);
            Canvas.SetTop(title,531+21*(1-title.Opacity));
            lamp.Range=1.8+3*charge+.32*Math.Sin(4*t);
            actor.pose(new Beat{clock=t,wind=Smooth((t-cryAt+.39)/.33)*(1-Smooth((t-cryAt)/.14)),strike=roar,act=Sat((t-cryAt+.3)/1.1)});
            actor.Place(FilmTransform(0,(actor.aloft?.24:0)+.049*Math.Sin(3*t),0,Math.Max(.0001,actor.size*grow),m*(55*(1-grow)+12*Math.Sin((t-reveal)*1.12)),-7*roar));
        });
    }
    void DivineArrival(Film f,string line){
        int id=f.a;bool sky=id==243,stone=id==244,solar=id==245;
        double m=f.side==0?1:-1,rise=sky?3.14:stone?3.80:4.08,cry=rise+(stone?1.61:solar?1.51:1.28),end=cry+(sky?2.42:3.58);
        string hue=sky?"#EA2348":stone?"#448DFF":"#FFB724";
        var s=Open(f,"D I V I N E    S U M M O N",hue,solar?"#FFF18A":"#E3F8FF");s.length=end;
        var card=FindCard(id);Unfold(s,card,hue,m,f.layout);
        var actor=Perform(id);s.scene.Children.Add(actor.shade);s.scene.Children.Add(actor.root);
        filmed=s;filmSelf=actor;
        var effects=new Fx{s=s,m=m,a=hue,b=solar?"#FFF2B0":"#F9FCFF",r=new Random(id)};
        if(sky)effects.SkyGate(rise,cry);
        else if(stone)effects.StoneGate(rise,cry);
        else{
            effects.SunGate(rise,cry);
            var ball=Group(Sculpture(999));s.scene.Children.Add(ball);
            s.parts.Add(t=>{
                double u=Smooth((t-.53)/1.47),h=1-Smooth((t-rise+.30)/.44);
                double size=1.36*u*h*(1+.029*Math.Sin(8*t));
                ball.Transform=FilmTransform(0,.15+.98*u-.5*size,0,Math.Max(.0001,size),-311*(1-u)+214*Smooth((t-2.45)/1.45),0);
            });
        }
        s.Key(0,-1.7*m,2.1,3.8,0,.43,0,41);
        s.Key(.88,.16*m,1.08,4.41,0,.67,0,42);
        if(sky){
            s.Key(1.95,2.7*m,.43,4.7,0,1.28,0,43);
            s.Key(rise-.11,-1.91*m,1.23,6.42,0,2.13,0,45);
            s.Key(rise+.41,-1.19*m,1.34,6.33,0,2.06,0,43);
            s.Key(rise+.95,-.38*m,1.61,5.08,0,1.28,0,43);
        }else if(stone){
            s.Key(1.92,-.7*m,3.36,5.01,0,1,0,44);
            s.Key(rise-.13,1.27*m,.49,5.13,0,1.49,0,45);
            s.Key(rise+.49,.86*m,.79,5.69,0,1.84,0,43);
            s.Key(rise+.76,.66*m,.86,5.64,0,1.69,0,43);
        }else{
            s.Key(2.07,-.94*m,1.21,3.52,0,1.04,0,39);
            s.Key(rise-.17,1.23*m,1.33,3.33,0,1.09,0,39);
            s.Key(rise+.64,1.18*m,.47,4.95,0,1.25,0,43);
        }
        if(!sky){
            // The camera drops below the shoulders just before the impact.
            s.Key(cry-.23,-.27*m,stone?.34:.53,stone?5.84:5.25,0,stone?1.51:1.37,0,44);
            s.Key(cry+.19,-.52*m,.83,stone?6.26:5.91,0,1.15,0,43);
            s.Key(cry+1.04,-1.23*m,1.27,5.88,0,.98,0,40);
        }else s.Key(cry+.17,-.41*m,.78,5.64,0,1.13,0,42);
        s.Key(end,.78*m,1.23,5.93,0,.91,0,40);
        var glow=new PointLight(Col(hue),new Point3D(-1.3,1.87,1.24)){Range=3.55};
        s.scene.Children.Add(glow);
        var flash=Box(s.fx,0,56,1280,616,solar?"#FFF3BA":sky?"#FFEAEA":"#D7EDFF");flash.IsHitTestVisible=false;
        var band=Put(s.fx,new Canvas{Width=1280,Height=127,IsHitTestVisible=false},0,526);
        Box(band,0,0,1280,127,"#DB040917");Line(band,274,0,1006,0,hue,2);
        Text(band,sky?"S K Y    D R A G O N":stone?"T O R M E N T O R":"S U N    G O D",0,10,14,Gold,1280,true).TextAlignment=TextAlignment.Center;
        Text(band,card.name,0,30,39,White,1280,true,"Georgia").TextAlignment=TextAlignment.Center;
        Text(band,card.Stats,0,88,17,Gold,1280,true).TextAlignment=TextAlignment.Center;
        s.light0=t=>.48+.5*Smooth((t-rise+.24)/.78)+.18*Pulse(t-cry);
        s.shake=t=>.036*Pulse(t-rise,5)+(stone?.104:.041)*Pulse(t-cry,5);
        s.Cue(.02,()=>{if(sound!=null)sound.BeginSummon(sky?19:stone?16:21);});
        if(line!=null)s.Cue(.05,()=>PlayClip(line,true));
        s.Cue(.93,()=>Cue(sky?104:stone?111:109));
        s.Cue(rise-.76,()=>Cue(solar?102:sky?104:111));
        s.Cue(rise,()=>Cue(25));s.Cue(cry,()=>Cue(stone?105:solar?103:104));
        if(!sky)s.Cue(cry-(stone?.46:.24),()=>PlayClip(SoundFile(id),false));
        else if(line==null)s.Cue(rise+.26,()=>PlayClip(SoundFile(id),false));
        Roll(s,t=>{
            double grow=Smooth((t-rise+.31)/.78),arrival=Smooth((t-rise+.08)/1.05);
            double power=Pulse(t-cry,2.76),wind=Smooth((t-cry+.72)/.57)*(1-Smooth((t-cry+.14)/.19));
            flash.Opacity=.69*Pulse(t-rise+.10,4.8)+.22*Pulse(t-cry,5);
            glow.Range=2.01+1.24*grow+1.72*power;
            band.Opacity=Smooth((t-cry-(sky?.47:1.25))/.44);Canvas.SetTop(band,526+22*(1-band.Opacity));
            double y=sky?.28+1.51*(1-arrival)+.105*Math.Sin(2.75*t):stone?.71*grow*(1-Math.Pow(Sat((t-rise-.37)/(cry-rise-.37)),2)):.28+.082*Math.Sin(2*t)+.21*wind;
            double turn=sky?-198*(1-arrival)+14*Math.Sin(t*2):stone?29*(1-arrival)-9*power:94*(1-arrival)+10*Math.Sin(1.74*t);
            double reveal=sky?0:1-Smooth((t-rise-(stone?.68:.12))/(stone?.91:1.25));
            double slam=sky?0:Smooth((t-cry+.21)/.21)*(1-Smooth((t-cry)/.79));
            double roar=Smooth((t-cry+.34)/.42)*(1-Smooth((t-cry-.69)/.55));
            actor.pose(new Beat{clock=t,wind=wind,strike=sky?power:power*.38,act=Sat((t-cry+.5)/1.42),
                gape=sky?-1:roar,fold=reveal,impact=slam});
            double size=(stone?2.34:sky?2.03:1.97)*grow*(1+.045*power)*(1-.105*band.Opacity);
            actor.Place(FilmTransform(0,y,0,Math.Max(.0001,size),turn*m,sky?8*(1-arrival):0));
        });
    }
    void SignatureEntrance(Film f,string line){
        int id=f.a;bool dragon=id==72,mage=id==32,eye=id==175,ghost=id==208;
        string tint=dragon?"#F02017":mage?"#8D39E8":eye?"#AD2485":ghost?"#6639F3":"#EAA11D";
        double m=f.side==0?1:-1,birth=dragon?1.73:mage?2.23:eye?2.37:2.79,hit=birth+1.06,end=hit+2.53;
        var s=Open(f,"S I G N A T U R E    S U M M O N",tint,"#FFF9D1");s.length=end;
        var card=FindCard(id);Unfold(s,card,tint,m,f.layout);
        var actor=Perform(id);s.scene.Children.Add(actor.shade);s.scene.Children.Add(actor.root);filmed=s;filmSelf=actor;
        var effects=new Fx{s=s,m=m,a=tint,b=dragon?"#FF9034":mage?"#76FFE4":"#FFF2B0",r=new Random(id)};
        effects.Calling(id,birth,hit);
        if(id==20||ghost){
            for(int j=0;j<4;j++){
                int k=j;var piece=Group(Sculpture(16+j));s.scene.Children.Add(piece);
                s.parts.Add(t=>{
                    double out0=Smooth((t-.55-.19*k)/.29),gather=Smooth((t-birth+.61)/.56);
                    double angle=(.25+.5*k)*Math.PI+gather*1.91;
                    piece.Transform=FilmTransform((1-gather)*Math.Cos(angle)*1.56,1.03+.81*(1-gather)*Math.Sin(angle)-.36*out0,-.16,Math.Max(.0001,out0*(1-gather)*.74),m*(29*(1-out0)+gather*285),0);
                });
            }
        }
        s.Key(0,-1.69*m,2.34,4.2,0,.49,0,41);
        s.Key(.78,.28*m,1.41,4.33,0,.73,0,43);
        s.Key(birth-.14,-.65*m,1.37,5.63,0,1.08,0,42);
        s.Key(birth+.43,1.22*m,.52,5.55,0,1.17,0,42);
        s.Key(hit,-.73*m,.91,4.9,0,1.13,0,41);
        s.Key(end,.61*m,1.17,5.56,0,.88,0,42);
        if(dragon||mage)s.scene.Children.Add(new DirectionalLight(Col(dragon?"#FFDFD4":"#B4AFFA"),new Vector3D(.22,-.28,-1)));
        var glow=new PointLight(Col(tint),new Point3D(-1.11,1.72,1.19)){Range=4.5};s.scene.Children.Add(glow);
        var band=Put(s.fx,new Canvas{Width=1280,Height=118,IsHitTestVisible=false},0,534);
        Box(band,0,0,1280,118,"#E5080A18");Line(band,220,1,1060,1,tint,3);
        Text(band,id==20?"Exodia the Forbidden One":dragon?"Red-Eyes Black Dragon":card.name,0,14,39,White,1280,true,"Georgia").TextAlignment=TextAlignment.Center;
        Text(band,"★ "+card.r[3]+"     /     "+card.Stats,0,71,18,Gold,1280,true).TextAlignment=TextAlignment.Center;
        s.light0=t=>.51+.48*Smooth((t-birth+.13)/.59)+.12*Pulse(t-hit,4);
        s.shake=t=>.042*Pulse(t-birth,5)+(mage||eye?.024:.062)*Pulse(t-hit,4);
        Flash(s,"#FFF3E5",birth-.055,.35,.32);
        s.Cue(.02,()=>{if(sound!=null)sound.BeginSummon(dragon?19:mage?21:16);});
        if(line!=null)s.Cue(.05,()=>PlayClip(line,true));
        s.Cue(.49,()=>Cue(mage?109:ghost?111:27));s.Cue(birth,()=>Cue(25));
        s.Cue(hit,()=>Cue(dragon?103:mage?109:eye?102:105));
        if(dragon)s.Cue(2.14,()=>PlayClip(SoundFile(id),false));
        else if(id==20||ghost)s.Cue(birth-.42,()=>PlayClip(SoundFile(20),false));
        Roll(s,t=>{
            double grow=Smooth((t-birth+.18)/.59),arrive=Smooth((t-birth+.08)/.91),power=Pulse(t-hit,2.56);
            double drift=eye?.16*Math.Sin(2.9*t):dragon?.068*Math.Sin(3.51*t):0;
            double y=(dragon?1.7*(1-arrive)+.18:eye?.37:ghost?.14:0)+drift;
            double turn=m*((1-arrive)*(mage?354:eye?-154:dragon?71:31)+14*Math.Sin(t*1.14));
            actor.pose(new Beat{clock=t,wind=Smooth((t-birth)/.58)*(1-Smooth((t-hit+.32)/.31)),strike=power,gape=dragon?Smooth((t-2.05)/.21)*(1-Smooth((t-hit-.47)/.41)):0});
            actor.Place(FilmTransform(0,y,0,Math.Max(.0001,(dragon?2.29:eye?1.63:1.93)*grow*(1+.064*power)),turn,0));
            band.Opacity=Smooth((t-hit-.57)/.38);glow.Range=2.3+grow+power;
        });
    }
    void SummonShot(Film f){
        string line=f.previous>0?null:CallFile(f.a,true);
        if(f.previous<=0&&(f.a==20||f.a==32||f.a==72||f.a==175||f.a==208)){SignatureEntrance(f,line);return;}
        if(f.previous<=0&&f.a>=243&&f.a<=245){DivineArrival(f,line);return;}
        if(f.previous<=0&&(f.a==133||f.a==1||f.a==328||f.a==272||f.a==219)){
            GrandArrival(f,line);return;
        }
        var move=MoveOf(f.a,false);var ink=elements[move[1]];string mine=SideColors[f.side];
        var s=Open(f,f.previous>0?"T R A N S F O R M":"D I M E N S I O N    S U M M O N",mine,ink[0]);var r=new Random(f.a+41);
        double m=f.side==0?1:-1,R=f.previous>0?.55:.92;bool gate=f.a==127&&Carving.ImportedGate(127);bool wolf=Carving.ImportedFang(f.a);bool ritual=f.a==171&&Carving.ImportedKnight(171);s.length=R+(gate?3.45:wolf?3.68:ritual?3.65:1.55);
        var actor=Perform(f.a);actor.size*=gate?1.01:1.08;s.scene.Children.Add(actor.shade);
        var card=f.a==999?FindCard(245):f.a>0&&NativeText.ContainsKey(f.a)?FindCard(f.a):null;
        Model3DGroup old=null;
        if(f.previous>0){old=Group(Sculpture(f.previous));s.scene.Children.Add(old);}
        else if(card!=null)Unfold(s,card,mine,m,f.layout);
        s.scene.Children.Add(actor.root);
        var pillar=new Ribbon(mine,"#FFFFFF",12);s.scene.Children.Add(pillar.model);var wave=new Ribbon(mine,"#FFFFFF",44);s.scene.Children.Add(wave.model);
        s.parts.Add(t=>{
            double q=Sat((t-R+.12)/.75);if(q<=0||q>=1)pillar.Hide();else pillar.Set(u=>new Point3D(0,-.4+5*u,0),u=>.62*Math.Pow(Math.Sin(q*3.14),.8),s.eye);
            double w=Sat((t-R)/.7);if(w<=0||w>=1)wave.Hide();else wave.Set(u=>new Point3D((.3+2.4*Math.Sqrt(w))*Math.Cos(u*6.2832),.05,(.3+2.4*Math.Sqrt(w))*Math.Sin(u*6.2832)),u=>.10*(1-w),s.eye);
        });
        for(int i=0;i<70;i++){double a=r.NextDouble()*6.283,q=.25+.55*r.NextDouble();s.sparks.Add(new Mote{born=R-.1+.6*r.NextDouble(),life=.7+.4*r.NextDouble(),at=new Point3D(q*Math.Cos(a),.05,q*Math.Sin(a)),speed=new Vector3D(-.8*Math.Sin(a),1.2+1.7*r.NextDouble(),.8*Math.Cos(a)),drag=.6,from=.06+.05*r.NextDouble(),to=.01,sprite=i%4==0?2:0,tint=i%3==0?4:i%2});}
        double roar=R+(gate?1.27:wolf?1.71:.62);
        if(wolf){
            var moon=new Fx{s=s,m=m,a="#86B6EC",b="#F4FFFF",r=new Random(57)};
            moon.Hoop(new Point3D(-.25*m,1.42,-.75),R+.56,2.38,1.12,"#D0EDFF");
            for(int j=0;j<3;j++)
                moon.Ring(new Point3D(0,.045+.05*j,0),roar-.25+.15*j,.91,.16,1.64,.044,"#9CDFFF");
            moon.Sparks(new Point3D(0,.08,0),R+.38,1.69,32,1.04,1,1.12,.033);
            s.Cue(roar-.29,()=>PlayClip(SoundFile(57),false));
        }
        if(gate){
            var guardianFx=new Fx{s=s,m=m,a="#FFE672",b="#F7FEFF",r=new Random(127)};
            string[] colors={"#49A7FF","#29EAA6","#FFCE42"};
            for(int j=0;j<3;j++){
                double at=R+.19+j*.29;
                var center=new Point3D(0,.53+.52*j,0);
                guardianFx.Ring(center,at,.84,.13,1.31,.063,colors[j]);
                guardianFx.Sparks(center,at,.32,14,1.75,1,.49,.038);
                foreach(int side in new[]{-1,1})
                    guardianFx.Bolt(new Point3D(1.7*side,2.7+.23*j,-.58),center,at,.31,.043,.15,colors[j],1);
            }
            guardianFx.Hoop(new Point3D(0,1.12,-.64),roar,.88,1.45,"#FFE478");
        }
        s.sparks.Add(new Mote{born=roar,life=.5,at=new Point3D(0,actor.size*.62,.2),from=.2,to=1.7,sprite=3,tint=1});
        var light=new PointLight(Colors.Black,new Point3D(0,1.4,1.2)){Range=6};s.scene.Children.Add(light);var tone=Col(mine);
        s.Key(0,-1.9*m,1.7,4.9,0,.55,0,42);s.Key(R,-1.2*m,.85,4.4,0,.62,0,42);s.Key(R+.55,.6*m,.70,gate?4.65:wolf?4.52:4.0,0,gate?1.06:wolf?1.04:.82,0,41);s.Key(s.length,1.3*m,1.05,3.9,0,.80,0,40);
        var shape=Placed(Outline(actor,new Beat(),new Beat{strike=.55},new Beat{wind=1},new Beat{clock=R+.52,act=.2,wind=.8,howl=wolf?.5:0,gateRise=gate?.22:0},new Beat{clock=R+.72,act=.4,strike=.55,gateRise=gate?.31:0}),FilmTransform(0,actor.aloft?.28:0,0,actor.size,14*m,0));
        for(int k=1;k<4;k++){Hold(s,k,shape,60,94,1220,654);Near(s,k,shape,245);Hold(s,k,shape,60,94,1220,654);}filmed=s;filmSelf=actor;
        s.shake=t=>.035*Pulse(t-R,6)+.03*Pulse(t-roar,6);
        if(card!=null){
            var portrait=Box(s.c,46,404,190,176,Dark,Gold,10);portrait.Background=new ImageBrush(Load(IconPath(card))){Stretch=Stretch.UniformToFill};
            Text(s.c,new string('★',int.Parse(card.r[3])),46,590,20,Gold,0,true);
            Text(s.c,"Nº "+card.id.ToString("000")+"   •   "+card.r[4].ToUpper(),46,616,14,Muted,0,true);
            var name=Text(s.c,f.title,262,520,card.name.Length>22?30:40,White,900,true,"Georgia");name.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=12,ShadowDepth=2};
            var stats=Text(s.c,card.Stats,264,580,20,Teal,900,true);stats.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=8,ShadowDepth=1};
            s.parts.Add(t=>{double q=Smooth((t-R-.25)/.3);name.Opacity=stats.Opacity=q;Canvas.SetLeft(name,262-40*(1-q));Canvas.SetLeft(stats,264-60*(1-q));});
        }
        if(line!=null)s.Cue(.05,()=>PlayClip(line,true));
        s.Cue(.02,()=>Cue(27));s.Cue(R-.05,()=>Cue(25));var accent=SummonAccent(f.a);
        if(accent!=null)s.Cue(R+.02,()=>PlayClip(accent,false));
        else s.Cue(roar,()=>{if(move[0]=="breath"||move[0]=="bite")Cue(112);});
        Roll(s,t=>{
            double grow=Smooth((t-R)/.38),rise=1-grow;
            var b=new Beat{clock=t,ritual=ritual?Sat((t-R)/3.45):0,howl=wolf?Sat((t-R)/3.45):0,gateRise=gate?Sat((t-R+.01)/3.13):0,wind=Smooth((t-roar+.30)/.22)*(1-Smooth((t-roar)/.1)),strike=.55*Smooth((t-roar)/.14)*(1-Smooth((t-roar-.24)/.4)),act=Sat((t-roar+.3)/1)};
            actor.pose(b);
            actor.Place(FilmTransform(0,-.35*rise+(actor.aloft?.26*grow+.05*Math.Sin(t*3):0),0,Math.Max(.0001,actor.size*grow),14*m+150*rise,0));
            if(old!=null){double q=Smooth((t-.15)/.42);old.Transform=FilmTransform(0,.5*q,0,Math.Max(.0001,1.5*(1-q)),30+q*420,0);}
            double p=Pulse(t-R,2.4);light.Color=Color.FromRgb((byte)(tone.R*p),(byte)(tone.G*p),(byte)(tone.B*p));
        });
    }
    // The die drops, then opens into its six-square path under the figure.
    // Each face carries its axes in the closed die. Board rows increase toward +Z.
    sealed class FoldFace {
        public int parent=-1,index,depth;
        public Vector3D step,n,r,d;
        public Model3DGroup node;
        public AxisAngleRotation3D hinge;
    }
    static readonly int[] demoNet={40,39,41,21,59,78};
    static FoldFace[] FoldMap(int[] cells){
        if(cells==null||cells.Length!=6||cells.Distinct().Count()!=6||cells.Any(p=>p<0||p>=247))return null;
        var map=new FoldFace[6];
        map[0]=new FoldFace{n=-YAxis,r=new Vector3D(1,0,0),d=new Vector3D(0,0,1)};
        var queue=new Queue<int>();queue.Enqueue(0);
        while(queue.Count>0){
            int i=queue.Dequeue();var a=map[i];
            for(int j=0;j<6;j++){
                if(map[j]!=null)continue;
                int x=cells[j]%19-cells[i]%19,z=cells[j]/19-cells[i]/19;
                if(Math.Abs(x)+Math.Abs(z)!=1)continue;
                map[j]=new FoldFace{parent=i,depth=a.depth+1,step=new Vector3D(x,0,z),
                    n=x*a.r+z*a.d,r=x==0?a.r:-x*a.n,d=z==0?a.d:-z*a.n};
                queue.Enqueue(j);
            }
        }
        if(map.Any(a=>a==null)||map.Select(a=>a.n).Distinct().Count()!=6)return null;
        foreach(var a in map)a.index=a.n.Z>0?0:a.n.X>0?1:a.n.Z<0?2:a.n.X<0?3:a.n.Y<0?4:5;
        return map;
    }
    static Model3DGroup HingeNet(FoldFace[] map,Card card,string ink,double h){
        var faces=card.r[10].Split(',');
        foreach(var f in map.OrderBy(a=>a.depth)){
            var rim=Metal(-.016,.016,h*.989,h*.989,"#BD9655",4);
            var tile=Group(rim,Metal(.016,.019,h*.934,h*.934,ink,4),Metal(.019,.022,h*.875,h*.875,f.parent<0?"#865823":"#17314B",4));
            // Only the outward plane is printed. Map the original die's U/V axes into each unfolded square.
            var rot=FaceTurn(f.index);var u=rot.Transform(new Vector3D(1,0,0));var v=rot.Transform(YAxis);
            var mesh=new MeshGeometry3D();
            foreach(var p in Squircle(.95,.103)){
                var w=p.X*f.r+p.Y*f.d;
                mesh.Positions.Add(new Point3D(h*p.X,-.017,h*p.Y));
                mesh.TextureCoordinates.Add(new Point(.5+.5*Vector3D.DotProduct(w,u),.5-.5*Vector3D.DotProduct(w,v)));
                mesh.Normals.Add(-YAxis);
                int k=mesh.Positions.Count-1;
                if(k>1){mesh.TriangleIndices.Add(0);mesh.TriangleIndices.Add(k-1);mesh.TriangleIndices.Add(k);}
            }
            mesh.Freeze();
            var stamp=Shape(mesh,WorkshopFace(card,faces[f.index]));stamp.BackMaterial=null;tile.Children.Add(stamp);
            f.node=tile;
            if(f.parent<0)continue;
            var edge=f.step*h;var pivot=new Point3D(-edge.X,0,-edge.Z);
            f.hinge=new AxisAngleRotation3D(Vector3D.CrossProduct(f.step,YAxis),90);
            tile.Transform=new Transform3DGroup{Children={new RotateTransform3D(f.hinge,pivot),new TranslateTransform3D(2*edge)}};
            map[f.parent].node.Children.Add(tile);
        }
        return map[0].node;
    }
    void Unfold(Shot s,Card card,string ink,double m,int[] layout){
        var map=FoldMap(layout);if(map==null){layout=demoNet;map=FoldMap(layout);}
        const double h=.295;
        var net=Group(HingeNet(map,card,ink,h));s.scene.Children.Add(net);
        var cells=layout??demoNet;
        int left=cells.Min(p=>p%19),right=cells.Max(p=>p%19),top=cells.Min(p=>p/19),bottom=cells.Max(p=>p/19);
        double cx=(left+right-2*(cells[0]%19))*h*1.07,cz=(top+bottom-2*(cells[0]/19))*h*1.07;
        double height=Math.Max(4.35,Math.Max(1.7*(bottom-top+1),.98*(right-left+1)));
        s.parts.Add(t=>{
            double q=Sat(t/.36),y=q<.62?2.6*(1-Math.Pow(q/.62,2)):.34*Math.Sin(Math.PI*(q-.62)/.38);
            double open=Smooth((t-.38)/.43),leave=1-Smooth((t-1.19)/.36);
            foreach(var f in map)if(f.hinge!=null)f.hinge.Angle=90*(1-Smooth((t-.38-.012*f.depth)/.37));
            double scale=.0001+leave*(1+.07*open);
            net.Transform=new Transform3DGroup{Children={new ScaleTransform3D(scale,scale,scale),Yaw(24*m*(1-open)+(1-q)*(1-q)*520),
                new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,.4),(1-q)*(1-q)*430)),new TranslateTransform3D(0,.035+y,0)}};
            // Frame the actual pattern from above, keeping the summon cell fixed under the actor.
            double blend=Smooth((t-.27)/.39)*(1-Smooth((t-.89)/.49));
            if(blend>0){
                var eye=new Point3D(cx,height,cz+2.19);
                var aim=s.eye+s.look*(s.eye-new Point3D()).Length;
                s.eye+=(eye-s.eye)*blend;aim+=(new Point3D(cx,.04,cz)-aim)*blend;
                s.look=aim-s.eye;s.look.Normalize();s.cam.Position=s.eye;s.cam.LookDirection=s.look;
            }
        });
        s.smoke.Add(new Mote{born=.22,life=.5,at=new Point3D(0,.08,0),from=.2,to=.7});
        s.Cue(.23,()=>Cue(105));
    }
    void DefeatShot(Film f){
        var tone=elements[MoveOf(f.a,false)[1]];if(MannerOf(f.a)=="soul")tone=elements["dark"];var s=Open(f,"D E F E A T",tone[0],tone[1]);var r=new Random(f.a+41);double m=f.side==0?1:-1,D=.46;s.length=2.75;
        var actor=Perform(f.a);s.scene.Children.Add(actor.shade);s.scene.Children.Add(actor.root);double up=actor.aloft?.24:0;string how=MannerOf(f.a);
        Func<double,double,Transform3D> down=(q,hit)=>FilmTransform(-.12*q*m,up*(1-q),0,actor.size,24*m,(8*hit*(1-q)+LeanOf(how)*q)*m);
        Burst(s,r,new Point3D(0,up+actor.size*.5,.2),D-.10,.8,false);double gone=Undo(s,r,f.a,actor,down(1,0),new Point3D(-.12*m,0,0),D,-m,tone);
        Flash(s,"#FFFFFF",D-.10,.40,.18);Focus(s,"#FFFFFF",D-.10,D+.14,.40,()=>new Point3D(0,actor.size*.5,0));
        s.Key(0,-1.2*m,1.1,4.1,0,.78,0,41);s.Key(D,-.6*m,.95,3.7,0,.74,0,40);s.Key(gone+.15,.2*m,.95,3.8,0,.72,0,41);s.Key(s.length,.9*m,1.35,4.5,0,.70,0,43);
        var sway=Outline(actor,new Beat(),new Beat{hit=1});var shape=new[]{0,8}.SelectMany(q=>Placed(sway,FilmTransform(0,up,0,actor.size,24*m,q*m))).ToArray();var low=Placed(Outline(actor,new Beat{fall=1},new Beat()),down(1,0)).Concat(shape).ToArray();
        for(int k=0;k<3;k++){var box=k<2?shape:low;Hold(s,k,box,40,84,1240,658);if(k<2)Near(s,k,box,245);Hold(s,k,box,40,84,1240,658);}filmed=s;filmSelf=actor;
        s.shake=t=>.05*Pulse(t-D+.1,6)+(how=="metal"||how=="stone"?.045*Pulse(t-gone,5):0);
        Pop(s,"Destroyed",Coral,gone+.12,()=>new Point3D(0,.55,0),40);
        s.Cue(D-.1,()=>Cue(105));s.Cue(gone,()=>Cue(how=="stone"?111:how=="metal"?106:33));
        Roll(s,t=>{
            double fall=Smooth((t-D)/(giveWay-.04));
            actor.pose(new Beat{clock=t,hit=Pulse(t-D+.1)*(1-fall),fall=fall});
            var at=down(fall,Pulse(t-D+.1));actor.Place(t<gone?at:new ScaleTransform3D(.0001,.0001,.0001));
        });
    }
    // Test sessions sample fixed instants instead of playing in real time.
    bool checkedOpening;
    void FilmProofs(Film f){
        if(strip!=null){
            var clock=System.Diagnostics.Stopwatch.StartNew();for(int i=0;i<60;i++)pose(i/60.0);
            try{File.AppendAllText("../lab/film-cost.txt",stripName+"\t"+clock.ElapsedMilliseconds/60.0+" ms/frame\t"+duration.ToString("0.00")+" s\r\n");}catch(IOException){}
            for(int i=0;i<strip.Length;i++){pose(strip[i]);Snapshot(stripName+"-"+i);}
            return;
        }
        if(f.layout!=null&&!checkedOpening){
            checkedOpening=true;pose(.32/duration);Snapshot("arena-closed-die");
            pose(.82/duration);Snapshot("arena-open-net");
        }
        if(f.a==999){pose(.80);Snapshot("arena-sphere");}
        if(f.a==203&&!f.summon&&!f.death){pose(.52);Snapshot("arena-frost");}
        if(f.a==51&&f.death){pose(.45);Snapshot("arena-shatter");}
        if(f.a==4&&f.summon){pose(.62);Snapshot("arena-baby");}
        for(int i=0;i<=8;i++)pose(i/8.0);
        pose(f.summon?.68:f.death?.44:.50);
        Snapshot(f.summon?"arena-summon":f.death?"arena-death":"arena-strike");
    }
    double[] strip;string stripName;
    void FilmStrip(int a,int b,string mode){
        var f=new Film{a=a,b=b,side=mode.Contains("rival")?1:0,loss=20,title=FigureName(a),summon=mode.Contains("summon"),death=mode.Contains("death"),counter=mode.Contains("counter"),
            lethal=mode.Contains("kill"),fallen=mode.Contains("fallen"),finale=mode.Contains("finale"),captured=mode.Contains("capture"),skill=mode.Contains("skill")};
        if(mode.Contains("guard"))f.loss=0;
        if(f.finale){f.foeHp=1;f.foeMax=3;f.foeLoss=1;f.selfHp=f.selfMax=30;}
        string at=Environment.GetEnvironmentVariable("DDM_AT");strip=string.IsNullOrEmpty(at)?new[]{.06,.18,.26,.32,.38,.45,.60,.78}:at.Split(',').Select(q=>double.Parse(q,System.Globalization.CultureInfo.InvariantCulture)).ToArray();stripName="film-"+a+"-"+mode;
        stage.Children.Clear();films.Enqueue(f);NextShot();
    }
    static readonly double[] filmRates={1,1.75,2.6,1};
    static readonly string[] filmNames={"Full","Fast","Brief","Off"};
    int filmSpeed;double filmClock,impactAt=-1,impactHold;bool hurry;
    const string FilmFile="Saves/Films.txt";
    void LoadFilmSpeed(){
        int n;try{if(!testing&&File.Exists(FilmFile)&&int.TryParse(File.ReadAllText(FilmFile),out n)&&n>=0&&n<4)filmSpeed=n;}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void CycleFilms(int step=1){
        filmSpeed=Wrap(filmSpeed+step,4);
        if(!testing)try{Directory.CreateDirectory("Saves");File.WriteAllText(FilmFile,filmSpeed.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void PlayShot(object sender,EventArgs args){
        // Integrate time so a change of speed never jumps. Long stalls lose at most a tenth of a second.
        double step=Math.Min(.1,shotTime.Elapsed.TotalSeconds);shotTime.Restart();
        double pace=(replaying?1:filmRates[filmSpeed])*(hurry?3:1);
        if(filmSpeed==0&&!hurry&&impactAt>=0&&filmClock>=impactAt&&filmClock<impactAt+impactHold)pace*=.32;
        filmClock+=step*pace;
        double t=filmClock/duration;
        if(t>=1)EndShot(false);else if(pose!=null)pose(t);
    }
    void EndShot(bool skip){
        CompositionTarget.Rendering-=PlayShot;
        if(sound!=null)sound.EndSummon();
        if(overlay!=null)stage.Children.Remove(overlay);
        overlay=null;pose=null;shotTime.Stop();clockAI=0;
        if(replaying){if(skip)Hush();replaying=false;films.Clear();return;}
        if(skip){films.Clear();Hush();}
        if(films.Count>0)NextShot();else if(verdictDue&&!setup)Verdict();else{if(hudLate&&!setup&&!paused){hudLate=false;gliding=-1;ArenaDraw();}Floaters();if(!skip||!setup)TurnBanner();}
    }
    // Changes that no film showed, such as area damage and healing, float up from the board.
    readonly List<int[]> floats=new List<int[]>();
    void Floaters(){
        if(floats.Count==0||testing||setup||paused||Phase==6){floats.Clear();return;}
        foreach(var q in floats){
            var p=BoardPoint(q[0]);bool loss=q[1]<0;
            var label=Text(stage,(loss?"−":"+")+Math.Abs(q[1]),(int)p.X-40,(int)p.Y-46,24,loss?"#FFB09A":"#9CF5B5",80,true);
            label.TextAlignment=TextAlignment.Center;label.IsHitTestVisible=false;
            label.Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=6,ShadowDepth=1,Opacity=1};
            label.BeginAnimation(Canvas.TopProperty,new System.Windows.Media.Animation.DoubleAnimation(p.Y-46,p.Y-84,TimeSpan.FromSeconds(1.1)));
            label.BeginAnimation(UIElement.OpacityProperty,new System.Windows.Media.Animation.DoubleAnimationUsingKeyFrames{KeyFrames={
                new System.Windows.Media.Animation.LinearDoubleKeyFrame(1,TimeSpan.FromSeconds(.7)),new System.Windows.Media.Animation.LinearDoubleKeyFrame(0,TimeSpan.FromSeconds(1.1))}});
        }
        floats.Clear();clockAI=-18;
    }
}
