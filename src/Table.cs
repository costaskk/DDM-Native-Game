using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;

partial class Studio {
    // All coordinates are in tile widths. Z follows increasing row number.
    static readonly Vector3D YAxis=new Vector3D(0,1,0);
    static RotateTransform3D Yaw(double angle){return new RotateTransform3D(new AxisAngleRotation3D(YAxis,angle));}
    static Model3DGroup Group(params Model3D[] parts){
        var m=new Model3DGroup();foreach(var p in parts)m.Children.Add(p);return m;
    }
    static Model3DGroup Node(Model3D obj,double x,double y,double z,double size=1,double yaw=0){
        var n=Group(obj);n.Transform=new Transform3DGroup{Children={
            new ScaleTransform3D(size,size,size),Yaw(yaw),new TranslateTransform3D(x,y,z)}};
        return n;
    }
    static Model3DGroup Lit(){
        return Group(new AmbientLight(Col(Room)),
            new DirectionalLight(Col("#E8D5B4"),new Vector3D(.55,-1,-.75)),
            new DirectionalLight(Col("#6A8CC4"),new Vector3D(-.8,-.35,.84)),
            new DirectionalLight(Col("#34384C"),new Vector3D(-.8,.12,-.64)));
    }
    static GeometryModel3D Solid(MeshGeometry3D m,Brush color,bool glow=false){
        var g=Shape(m,color);
        if(glow){var mat=new EmissiveMaterial(color);g.Material=g.BackMaterial=mat;}
        return g;
    }
    // Frustums with independent side and cap normals. Four sides form a square slab.
    static GeometryModel3D Lathe(double lo,double hi,double r,double top,Brush color,int sides=32,bool glow=false){
        var m=new MeshGeometry3D();
        double scale=sides==4?Math.Sqrt(2):1;
        for(int i=0;i<sides;i++){
            int b=m.Positions.Count;
            double a=2*Math.PI*(i+.5)/sides,c=a+Math.PI*2/sides;
            double x=Math.Sin(a)*scale,z=Math.Cos(a)*scale,X=Math.Sin(c)*scale,Z=Math.Cos(c)*scale;
            foreach(var p in new[]{new Point3D(x*r,lo,z*r),new Point3D(X*r,lo,Z*r),new Point3D(X*top,hi,Z*top),new Point3D(x*top,hi,z*top),
                new Point3D(0,hi,0),new Point3D(x*top,hi,z*top),new Point3D(X*top,hi,Z*top)}){
                m.Positions.Add(p);
                double t=Math.Max(.001,Math.Max(r,top)*2);
                m.TextureCoordinates.Add(new Point(.5+p.X/t,.5+p.Z/t));
            }
            foreach(int q in new[]{0,1,2,0,2,3,4,5,6})m.TriangleIndices.Add(b+q);
        }
        m.Freeze();return Solid(m,color,glow);
    }
    static GeometryModel3D Metal(double floor,double top,double start,double end,string color,int sides=32,bool glow=false){
        return Lathe(floor,top,start,end,B(color),sides,glow);
    }
    sealed class Skin {
        public Brush paint;
        public Int32Collection indices;
        public PointCollection uv;
        public short[] samples;
        public int count;
        public Point3DCollection Pose(double frame){
            int start=(int)frame,span=start<56?count*3:0;
            double f=frame-start;
            var v=new Point3D[count];int q=count*3*start;
            for(int j=0;j<count;j++,q+=3)v[j]=new Point3D(
                (samples[q]*(1-f)+samples[q+span]*f)/12000.0,
                (samples[q+1]*(1-f)+samples[q+1+span]*f)/12000.0,
                (samples[q+2]*(1-f)+samples[q+2+span]*f)/12000.0);
            var positions=new Point3DCollection(v);positions.Freeze();return positions;
        }
    }
    static readonly Dictionary<string,List<Skin>> rigs=new Dictionary<string,List<Skin>>();
    static List<Skin> LoadRig(string key){
        List<Skin> loaded;if(rigs.TryGetValue(key,out loaded))return loaded;
        loaded=new List<Skin>();
        using(var rd=new BinaryReader(File.OpenRead("Figures/"+key+".fig"))){
            int n=rd.ReadInt32();
            for(int i=0;i<n;i++){
                var sk=new Skin();sk.count=rd.ReadInt32();int num=rd.ReadInt32();
                var rgb=Color.FromRgb(rd.ReadByte(),rd.ReadByte(),rd.ReadByte());bool texture=rd.ReadBoolean();
                sk.paint=texture?(Brush)new ImageBrush(Load("Figures/"+key+".png")){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile}:new SolidColorBrush(rgb);
                sk.paint.Freeze();
                var indices=new int[num];Buffer.BlockCopy(rd.ReadBytes(4*num),0,indices,0,4*num);
                sk.indices=new Int32Collection(indices);sk.indices.Freeze();
                if(texture){
                    sk.uv=new PointCollection();
                    for(int j=0;j<sk.count;j++)sk.uv.Add(new Point(rd.ReadSingle(),rd.ReadSingle()));
                    sk.uv.Freeze();
                }
                sk.samples=new short[sk.count*3*57];
                Buffer.BlockCopy(rd.ReadBytes(sk.samples.Length*2),0,sk.samples,0,sk.samples.Length*2);
                loaded.Add(sk);
            }
        }
        rigs[key]=loaded;return loaded;
    }
    sealed class Puppet {
        public Model3DGroup root=new Model3DGroup();
        readonly List<Skin> skin;
        readonly List<MeshGeometry3D> meshes=new List<MeshGeometry3D>();
        double last=-1;
        public Carving model;
        public Puppet(int id){
            model=new Carving(id);root=model.root;
        }
        public void Flex(double t,double attack,double down){
            if(model!=null)model.Move(t,attack,down);
        }
        public Puppet(string key){
            skin=LoadRig(key);
            foreach(var sk in skin){
                var geo=new MeshGeometry3D{TriangleIndices=sk.indices};
                if(sk.uv!=null)geo.TextureCoordinates=sk.uv;
                meshes.Add(geo);root.Children.Add(Shape(geo,sk.paint));
            }
            Sample(0);
        }
        public void Sample(double frame){
            if(model!=null)return;
            if(last==frame)return;last=frame;
            for(int j=0;j<skin.Count;j++)meshes[j].Positions=skin[j].Pose(frame);
        }
    }
    static string Proxy(Card c,int id){
        if(id==366||id==367||id==368||id==370||c.r[4]=="Item")return "golem";
        if(id==369)return "mage";
        switch(id){
        case 363:return "bird";
        case 364:case 237:case 240:case 241:case 347:case 348:case 349:case 204:case 206:case 242:return "bot";
        case 226:case 227:case 228:case 230:case 238:case 239:return "mech";
        case 6:case 365:case 236:case 297:case 278:return "demon";
        case 8:case 159:return "mushroom";
        case 43:case 45:case 68:case 103:case 121:case 152:case 153:case 302:return "bee";
        case 44:case 67:case 70:case 134:case 184:case 190:return "dino";
        case 13:case 23:case 26:case 56:case 60:case 135:case 333:return "orc";
        case 52:case 80:case 81:case 262:case 355:return "wolf";
        case 55:case 325:case 296:return "bird";
        case 5:case 74:case 75:case 76:case 91:case 130:case 132:case 143:case 270:case 280:
        case 281:case 282:case 283:case 304:case 306:case 317:case 336:return "demon";
        case 66:case 78:case 106:case 124:case 125:case 126:case 127:case 234:case 244:case 291:return "golem";
        case 77:case 123:case 140:case 142:case 144:case 172:case 180:case 205:case 229:case 232:
        case 266:case 267:case 268:case 269:case 293:case 350:return "mech";
        case 154:case 264:case 285:case 295:case 298:case 299:case 313:return "bot";
        case 151:case 188:case 92:return "ninja";
        case 85:case 118:case 218:case 235:case 249:case 252:case 290:case 330:case 331:
        case 356:case 362:return "knight";
        case 284:case 93:case 177:return "wizard";
        case 25:return "golem";case 2:case 341:return "mage";
        case 326:case 215:case 337:return "rogue";
        case 257:case 258:return "ninja";
        case 35:case 14:case 276:case 354:return "knight";
        case 3:return "orc";case 12:return "barbarian";
        case 46:case 47:case 48:case 49:case 50:return "bee";
        case 57:case 211:case 212:case 210:return "wolf";
        case 4:case 7:return "drake";
        case 11:case 207:case 260:return "dino";
        case 223:return "cat";
        case 261:case 334:return "bird";
        case 217:case 220:case 253:return "golem";
        }
        string name=c.name.ToLowerInvariant();
        if(name.Contains("dragon"))return "dragon";
        if(name.Contains("dino")||name.Contains("rex")||name.Contains("saur"))return "dino";
        if(name.Contains("wolf")||name.Contains("dog"))return "wolf";
        if(name.Contains("bird")||name.Contains("eagle"))return "bird";
        switch(c.r[4]){
        case "Dragon":return "dragon";
        case "Spellcaster":return id==292||id==322?"wizard":"mage";
        case "Beast":return c.r[8]=="Flying"?"bird":"cat";
        case "Undead":return "ghost";
        default:return new[]{"knight","barbarian","rogue"}[id%3];
        }
    }
    readonly Dictionary<int,Model3DGroup> sculpt=new Dictionary<int,Model3DGroup>();
    Model3DGroup Sculpture(int id){
        if(id<=0)return LordStatue(-id,LordOf(-id));
        Model3DGroup m;if(sculpt.TryGetValue(id,out m))return m;
        var card=id==999?null:FindCard(id);
        if(id==400)m=Group(Node(Sculpture(371),-.16,0,0,.68,-12),Node(Sculpture(371),.16,.11,.04,.68,12));
        else if(id==401)m=Group(Node(Sculpture(43),0,0,0,.8));
        else if((id>=192&&id<=201)||id==999){
            m=Flatten(new Carving(id).root);
        }else if(id==366||id==367||id==368||id==370){
            string accent=id==366?"#D18E54":id==367?"#BBC9DC":id==368?"#7ECFFF":id==370?"#F986B6":"#FFCF67";
            m=Group(Metal(0,.15,.41,.38,"#293854",8),Metal(.15,.23,.38,.38,accent,8),
                Metal(.23,.48,.32,.38,"#19344C",8),Metal(.48,.53,.38,.38,accent,8),
                Metal(.53,.83,.26,.02,accent,5,true));if(anime)m=Drawn(m);
        }else if(card!=null&&card.mesh){
            var figure=Figure(card);var b=figure.Bounds;
            double s=1/Math.Max(.74*b.SizeX,Math.Max(b.SizeY,.65*b.SizeZ));
            // Several models have long tails. Center the circular base, not the bounding box.
            var vertices=((MeshGeometry3D)((GeometryModel3D)figure.Children[0]).Geometry).Positions;
            var foot=vertices.Where(v=>v.Y<b.Y+.0005).ToArray();
            double cx=b.X+b.SizeX/2,cz=b.Z+b.SizeZ/2;
            if(foot.Length>=40&&foot.Max(v=>v.Z)-foot.Min(v=>v.Z)>.05){
                cx=(foot.Max(v=>v.X)+foot.Min(v=>v.X))/2;
                cz=(foot.Max(v=>v.Z)+foot.Min(v=>v.Z))/2;
            }
            figure.Transform=new Transform3DGroup{Children={new TranslateTransform3D(-cx,-b.Y,-cz),new ScaleTransform3D(s,s,s)}};
            m=Group(anime?Toon(figure):figure);
        }else m=Flatten(Sculpted(id)?new Carving(id).root:new Puppet(Proxy(card,id)).root);
        double fit=card!=null&&card.mesh?1:Footing(m,id);footings[id]=fit;if(fit<1)m=Group(new Model3DGroup{Children={m},Transform=new ScaleTransform3D(fit,fit,fit)});
        m.Freeze();sculpt[id]=m;return m;
    }
    // Long legs that straddle the pedestal on both sides are drawn smaller, so every foot lands on it.
    static readonly Dictionary<int,double> footings=new Dictionary<int,double>();
    static double Footing(Model3DGroup m,int id){
        if(id==322)return .74;if(id==120)return .86;
        double left=0,right=0;var piles=new Dictionary<Material,Pile>();Gather(m,Matrix3D.Identity,piles);
        foreach(var pile in piles.Values)foreach(var p in pile.p)if(p.Y<.10){left=Math.Max(left,-p.X);right=Math.Max(right,p.X);}
        double span=Math.Min(left,right);return span<=.50?1:Math.Max(.68,.50/span);
    }
    static Model3DGroup Plinth(int side){
        string trim=SideColors[side];
        var stand=Group(Metal(0,.09,.455,.45,anime?"#16294A":"#071522"),Metal(.09,.135,.45,.445,trim,28,true),
                     Metal(.135,.19,.445,.39,"#BD8544"),Metal(.19,.21,.38,.37,"#1C2A42"));return anime?Drawn(stand):stand;
    }
    static readonly Dictionary<int,Model3DGroup> floorTiles=new Dictionary<int,Model3DGroup>();
    static Brush marble;
    static Model3DGroup TileMesh(int state){
        Model3DGroup tile;
        if(floorTiles.TryGetValue(state,out tile))return tile;
        if(state<2){tile=PlainTile(state);if(anime&&tile.Children.Count>0)tile=Drawn(tile,.012,false);tile.Freeze();floorTiles[state]=tile;return tile;}
        if(marble==null){marble=new ImageBrush(Load("Figures/marble.jpg"));marble.Freeze();}
        string[] palette={"#253955","#23364E","#237478","#9D3A54","#BB8239","#9C3049"};
        string[] edges={"#385272","#324A69","#5ADFCF","#FF8491","#FFE392","#FF768B"};
        double top=state<2?0:.14;
        tile=Group(Metal(-.22,top-.065,.495,.497,"#0E1E36",4),
            Metal(top-.065,top-.017,.497,.455,edges[state],4),
            Lathe(top-.017,top,.455,.45,anime?Slate(Slab("path",palette[state])):Slab("path",palette[state]),4));
        if(state>1){
            for(int i=0;i<4;i++){
                var stitch=Node(Metal(0,.012,.031,.028,Gold,4),i%2==0?-.365:.365,top,i<2?-.365:.365);
                tile.Children.Add(stitch);
            }
        }
        if(anime)tile=Drawn(tile,.012,false);tile.Freeze();floorTiles[state]=tile;return tile;
    }
    bool flatBoard;
    string ViewFile{get{return testing?"../lab/test-view.txt":"Saves/BoardView.txt";}}
    void SwitchTable(){
        flatBoard=!flatBoard;
        if(!testing)try{Directory.CreateDirectory("Saves");File.WriteAllText(ViewFile,flatBoard?"2D":"3D");}catch(IOException){}catch(UnauthorizedAccessException){}
        ArenaDraw();
    }
    static string IconPath(Card c){
        string path="Figures/"+c.id+".portrait.png";
        return File.Exists(path)?path:c.art+(c.Illustration?".art.jpg":c.hd?".hd.png":".png");
    }
    void RenderPortraits(){
        // Re-render the mesh at portrait resolution for dice with sprite-only prints.
        foreach(int id in new[]{73,98,162,169,179,7,8,9,10,16,17,18,19,62,63,64,82,96,112,113,115,116,120,128,159,182}){
            const int w=1280,h=880;
            var panel=new Canvas{Width=w,Height=h,ClipToBounds=true};
            Backdrop(panel,650,386);Sigil(panel,640,454,434);
            var view=Put(panel,new Scene{Width=w,Height=h},0,0);
            double zoom=Sculpted(id)?1.67:id==73?1.39:id==169?1.6:id==179?1.32:1.28;
            view.Camera=new OrthographicCamera(new Point3D(0,1.14,6),new Vector3D(0,Sculpted(id)?-.64:-.55,-6),YAxis,zoom);
            var scene=Lit();
            scene.Children.Add(Node(Sculpture(id),0,0,0,1,id==169?-40:24));
            view.Set(scene);
            panel.Measure(new Size(w,h));panel.Arrange(new Rect(0,0,w,h));panel.UpdateLayout();
            var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);
            view.Visibility=Visibility.Hidden;panel.UpdateLayout();bmp.Render(panel);
            var baseline=new int[w*h];bmp.CopyPixels(baseline,4*w,0);
            view.Visibility=Visibility.Visible;panel.UpdateLayout();bmp.Clear();bmp.Render(panel);
            var pixels=new int[w*h];bmp.CopyPixels(pixels,4*w,0);
            if(Enumerable.Range(0,w*h).Count(q=>baseline[q]!=pixels[q])<10000)
                throw new Exception("3D portrait rendering unavailable. Keeping existing assets for "+id);
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bmp));
            using(var f=File.Create("Figures/"+id+".portrait.png"))png.Save(f);
        }
    }
    void PreviewSculpture(int id,int x,int y,int w,int h){
        var view=Put(stage,new Scene{Width=w,Height=h,ClipToBounds=true},x,y);
        view.Camera=new OrthographicCamera(new Point3D(0,1.63,5),new Vector3D(0,-1.19,-5),YAxis,Math.Max(1.72,1.39*w/h));
        var scene=Lit();
        scene.Children.Add(Node(Plinth(editSide),0,-.17,0,.92));
        var spin=new AxisAngleRotation3D(YAxis,id==35||id==351?20:-30);
        var body=Group(Sculpture(id));body.Transform=new RotateTransform3D(spin);
        var loop=new DoubleAnimation(-40,40,TimeSpan.FromSeconds(4.5)){AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever};
        if(!testing)spin.BeginAnimation(AxisAngleRotation3D.AngleProperty,loop);
        scene.Children.Add(body);view.Set(scene);
    }
    static Color Tint(string s,double k){var c=Col(s);return Color.FromRgb((byte)(c.R*k),(byte)(c.G*k),(byte)(c.B*k));}
    // Screen position of a board square in the current view.
    Point BoardPoint(int p){
        if(flatBoard)return new Point(BX+(p%19)*Tile+21,BY+(p/19)*Tile+18);
        double scale=VW/Span,cos=Slope,a=Swing*Math.PI/180,x=p%19-9,z=p/19-6,sin=Math.Sqrt(1-cos*cos);
        return new Point(VW/2+(x*Math.Cos(a)+z*Math.Sin(a))*scale,VY+VH/2+((z*Math.Cos(a)-x*Math.Sin(a))*sin-.6*cos)*scale);
    }
    void DrawTable(){
        var haze=Broad?Box(stage,0,0,1280,760,Dark):Box(stage,0,74,882,602,Dark);
        var fields=new[]{"#264A61","#54415E","#3C345A","#264E47","#66462F","#284D75","#5B3443","#4B475C"};
        var field=rivalMatch&&!exhibition?(finalChallenge?7:int.Parse(eventsList[eventIndex][4])):0;
        haze.Background=new RadialGradientBrush(Col(fields[field]),Col(FieldBg)){RadiusX=.66,RadiusY=.6};
        if(Broad)PaintSky(stage,0,0,1280,760);else PaintSky(stage,0,74,882,602);
        var look=realms[realm];if(look.gem!=null&&look.sky==null&&field==0)haze.Background=new RadialGradientBrush(Tint(look.gem,.30),Col(FieldBg)){RadiusX=.62,RadiusY=.62};
        if(marble==null){marble=new ImageBrush(Load("Figures/marble.jpg"));marble.Freeze();}
        var view=Put(stage,new Scene{Width=VW,Height=VH,ClipToBounds=true,IsHitTestVisible=false},0,VY);
        double span=Span,scale=VW/span,cos=Slope,mx=VW/2,my=VY+VH/2,big=scale/39.374;
        double ang=Swing*Math.PI/180,ca=Math.Cos(ang),sa=Math.Sin(ang);
        double sin=Math.Sqrt(1-cos*cos);
        view.Camera=new OrthographicCamera(new Point3D(0,22*sin,22*cos),new Vector3D(0,-sin,-cos),YAxis,span);
        var lights=Lit();var scene=new Model3DGroup();
        lights.Children.Add(scene);scene.Transform=Yaw(Swing);scene.Children.Add(Trim(look));
        var mat=Metal(-.235,-.221,1,1,look.mat,4);
        mat.Transform=new ScaleTransform3D(9.56,1,6.56);scene.Children.Add(mat);
        var inset=Node(Lathe(-.52,-.30,1,1,look.slab==null?marble:Scenery(look.slab),4),0,0,0);
        inset.Transform=new ScaleTransform3D(9.78,1,6.78);scene.Children.Add(inset);
        foreach(var part in new[]{new[]{9.84,6.84,-.61,-.53},new[]{9.73,6.73,-.30,-.24},new[]{9.58,6.58,-.24,-.225}}){
            var rim=Metal(part[2],part[3],1,1,part[0]==9.73?"#253451":look.rim,4);
            rim.Transform=new ScaleTransform3D(part[0],1,part[1]);scene.Children.Add(rim);
        }
        int cmd=Current,who=cmd<0?-1:Cmd(cmd,1),pos=cmd<0?-1:Cmd(cmd,3);
        var ghost=new HashSet<int>();var targets=new HashSet<int>();
        if(Phase==2){ghost.UnionWith(netPreview);pos=Anchor;}
        if(Phase==3||Phase==5||Phase==2)foreach(int j in Phase==2?groups.Select(g=>g[0]):groups[sel])targets.Add(Cmd(j,3));
        DirectTargets(targets);
        var pieces=Enumerable.Repeat(-1,247).ToArray();
        for(int i=0;i<22;i++)if(Unit(i,0)>0)pieces[Unit(i,2)]=i;
        var bases=new[]{Flatten(Plinth(0)),Flatten(Plinth(1))};
        // Labels sit on the rim, in front of the 3D view.
        for(int i=0;i<19;i++)Center(((char)('A'+i)).ToString(),(int)(mx-21+((i-9)*ca-6.70*sa)*scale),(int)(my-8+(-6.70*ca-(i-9)*sa)*scale*sin),42,11,"#C9D5E6");
        for(int r=0;r<13;r++)Center((r+1).ToString(),(int)(mx-10+(-9.70*ca+(r-6)*sa)*scale),(int)(my-8+((r-6)*ca+9.70*sa)*scale*sin),20,11,"#C9D5E6");
        var tiles=new int[247];var tags=new List<Action>();
        var moving=new List<Action<double>>();
        bool animateBoard=!testing&&!Software();
        var walk=gliding>=0?Glide():null;
        for(int p=0;p<247;p++){
            int k=pieces[p],cell=p,index=ghost.Contains(p)?(Blocked?5:4):state[64+p]>0?1+state[64+p]:p%2;
            int x=p%19-9,z=p/19-6;
            double y=index<2?0:.14;tiles[p]=index;
            int px=(int)(mx+(x*ca+z*sa)*scale),py=(int)(my+((z*ca-x*sa)*sin-y*cos)*scale);
            bool lord=p==114||p==132;
            int owner=lord?(p==114?0:1):k>=0?Unit(k,1):-1;
            if(owner>=0){
                int id=lord?-owner:Unit(k,0);
                int figure=Sphere(k)?999:id;double yaw=owner==0?35:-35,size=lord?1.42:1.30;
                bool printed=ShowStand(figure);
                if(printed){yaw=owner==0?10:-10;size=1.1;}
                Model3DGroup model=printed?Stand(figure):Sculpture(figure);
                if(!printed&&animateBoard&&figure>0&&(figure==400||(NativeText.ContainsKey(figure)&&FindCard(figure)!=null&&FindCard(figure).mesh))){
                    double offset=cell*.31;
                    if(figure==209){
                        // This 68k-vertex crystalline relic can float intact on the small board.
                        var turn=new AxisAngleRotation3D(YAxis,0);var lift=new TranslateTransform3D();
                        model=Group(model);model.Transform=new Transform3DGroup{Children={new RotateTransform3D(turn),lift}};
                        moving.Add(t=>{turn.Angle=12*Math.Sin(t+offset);lift.OffsetY=.03+.028*Math.Sin(t*2+offset);});
                    }else{
                        Action<double,double> motion;model=Living(figure,out motion);
                        moving.Add(t=>motion(t+offset,0));
                    }
                }
                var piece=Group(Node(bases[owner],x,y,z),Node(model,x,y+.21+(k>=0&&Unit(k,8)>0?.16:0),z,size,yaw),
                    Node(Cutout(figure,yaw),x,y+.006,z,size));
                if(k>=0&&k==gliding&&walk!=null)piece.Transform=walk;
                scene.Children.Add(piece);
                if(!lord){int unit=k;tags.Add(()=>HealthTag(unit,px,py+7));}
            }
            if(!priorRules&&(state[628+p/31]&(1<<(p%31)))!=0)Ring(stage,px,py,12,Teal,2);
            if(p==pos||(k>=0&&k==who)){
                string outline=Blocked?"#FF97A8":p==pos?Gold:White;
                var mark=Box(stage,px-19*big,py-19*big*sin,38*big,38*big*sin,"Transparent",outline,4);
                mark.RenderTransform=new MatrixTransform(ca,-sin*sa,sa/sin,ca,0,0);
                mark.RenderTransformOrigin=new Point(.5,.5);mark.BorderThickness=new Thickness(2);
                if(ghost.Contains(p)&&p==pos)Center("✦",px-20,py-19,40,25,White);
            }else if(targets.Contains(p))Ring(stage,px,py,6,Phase==2?"#7AA2CB":Gold,1.7);
            if(Phase==2||k>=0||lord||targets.Contains(p)||ghost.Contains(p)){
                var hit=Box(stage,px-scale/2,py-scale*sin/2,scale,scale*sin,"Transparent");
                hit.RenderTransform=new MatrixTransform(ca,-sin*sa,sa/sin,ca,0,0);
                hit.RenderTransformOrigin=new Point(.5,.5);hit.Cursor=Cursors.Hand;
                if(k>=0)hit.ToolTip=PieceName(k)+"\n"+StatsLine(k)+"\n"+Rules(Unit(k,0));
                if(lord)hit.ToolTip=Player(owner)+" • "+lordNames[LordOf(owner)]+" • Monster Lord";
                hit.MouseLeftButtonUp+=(s,e)=>BoardClick(cell);
            }
        }
        scene.Children.Insert(0,DungeonFloor(tiles));if(look.board!=null)scene.Children.Insert(1,BoardFloor());gliding=-1;
        foreach(var draw in tags)draw();
        view.Set(lights,false);
        if(moving.Count>0){
            // Bound CPU and geometry uploads on a crowded table. Time stays continuous across redraws.
            int cursor=0;double last=-1;
            EventHandler tick=(o,e)=>{
                if(InShot||paused||!IsActive||!view.IsVisible)return;
                double t=((RenderingEventArgs)e).RenderingTime.TotalSeconds;
                if(t-last<.039)return;last=t;
                for(int j=0;j<Math.Min(5,moving.Count);j++){moving[cursor](t);cursor=(cursor+1)%moving.Count;}
            };
            view.Loaded+=(o,e)=>CompositionTarget.Rendering+=tick;
            view.Unloaded+=(o,e)=>CompositionTarget.Rendering-=tick;
        }
        Feed();
        if(!Broad)Fit(stage,NetHint(),32,677,17,White,831);
    }
}
