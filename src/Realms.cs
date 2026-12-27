using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

// Arena themes and Monster Lord statues. Cosmetic only: rules, RNG and saves never read them.
partial class Studio {
    sealed class Realm {
        public string name,note,sky,tile,slab,rim,mat,a,b,edgeA,edgeB,veil,board,stone,gem;
    }
    static readonly Realm[] realms=new[]{
        new Realm{name="Midnight court",note="Veined marble under quiet lamps.",stone="marble",gem="#6CE5E0",rim="#D9A353",mat="#0C1726",a="#253955",b="#23364E",edgeA="#385272",edgeB="#324A69"},
        new Realm{name="Violet veil",note="Amethyst slabs beneath a curtain of light.",stone="marble",gem="#C79BFF",sky="veil.jpg",rim="#B98BE0",mat="#150C24",a="#3A2C58",b="#33264F",edgeA="#6A4E96",edgeB="#5C4386",veil="#260B0618"},
        new Realm{name="Indigo storm",note="Cold slate adrift in deep weather.",stone="marble",gem="#8FC0FF",sky="storm.jpg",rim="#8FB4E8",mat="#0A0E28",a="#26305E",b="#212A54",edgeA="#4A5DA6",edgeB="#404F92",veil="#18060818"},
        new Realm{name="Sunken sands",note="Worn sandstone from a buried hall.",gem="#FFCF7A",sky="dunes.jpg",tile="sand.jpg",slab="sand.jpg",rim="#E2B565",mat="#241A10",a="#7A654C",b="#6C5942",edgeA="#4A3A28",edgeB="#4A3A28",veil="#280E0A06"},
        new Realm{name="Blue vault",note="Riveted stone from the lower dungeon.",gem="#7FB2FF",tile="vault.jpg",rim="#C9A45C",mat="#0A1428",a="#3A4C74",b="#34456A",edgeA="#22304E",edgeB="#22304E"},
        new Realm{name="Ember forge",note="Basalt split by slow fire.",stone="ember",gem="#FF7A3C",rim="#E08A42",mat="#1A0C0A",a="#40282A",b="#352124",edgeA="#6A3C2E",edgeB="#583228"},
        new Realm{name="Frost hall",note="Blue ice over a frozen lake.",stone="ice",gem="#9FEBFF",rim="#C4DDF2",mat="#0A1A2A",a="#4E7DA6",b="#447098",edgeA="#8CC0E4",edgeB="#7AAED4"},
        new Realm{name="Verdant ruin",note="Old paving taken back by moss.",stone="moss",gem="#8CF0A0",rim="#C8B06A",mat="#0E1A12",a="#5B665C",b="#505B52",edgeA="#39463C",edgeB="#39463C"},
        new Realm{name="Royal court",note="Violet stone with gold inlay.",stone="royal",gem="#E89BFF",rim="#F0C468",mat="#140C22",a="#33284F",b="#2A2144",edgeA="#7A5F3A",edgeB="#6A5232"}
    }.Concat(CustomRealms()).ToArray();
    // Pictures in Arenas/Custom become tables. "Name.sky.jpg" is a backdrop, anything else a landscape 19 x 13 floor.
    static List<Realm> CustomRealms(){
        var list=new List<Realm>();
        try{
            if(!Directory.Exists("Arenas/Custom"))return list;
            foreach(var f in Directory.GetFiles("Arenas/Custom").OrderBy(q=>q,StringComparer.OrdinalIgnoreCase)){
                string ext=Path.GetExtension(f).ToLowerInvariant();if(ext!=".png"&&ext!=".jpg"&&ext!=".jpeg")continue;
                string file="Custom/"+Path.GetFileName(f),name=Path.GetFileNameWithoutExtension(f);bool sky=name.EndsWith(".sky",StringComparison.OrdinalIgnoreCase);
                try{Load(f);}catch(Exception){continue;}
                list.Add(new Realm{name=sky?name.Substring(0,name.Length-4):name,note=sky?"Your own backdrop.":"Your own board.",sky=sky?file:null,board=sky?null:file,
                    rim="#D9A353",mat="#0C1726",a="#22334E",b="#1D2C45",edgeA="#3C5576",edgeB="#364D6C",veil="#50060A14"});
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
        return list;
    }
    static Model3DGroup BoardFloor(){
        var m=new MeshGeometry3D{Positions=new Point3DCollection{new Point3D(-9.5,0,-6.5),new Point3D(-9.5,0,6.5),new Point3D(9.5,0,6.5),new Point3D(9.5,0,-6.5)},
            TriangleIndices=new Int32Collection{0,1,2,0,2,3},TextureCoordinates=new PointCollection{new Point(0,0),new Point(0,1),new Point(1,1),new Point(1,0)}};
        // Map in absolute coordinates so the whole picture spans the grid.
        var paint=Scenery(realms[realm].board).Clone();paint.Stretch=Stretch.Fill;paint.ViewportUnits=BrushMappingMode.Absolute;paint.Viewport=new Rect(0,0,1,1);paint.Freeze();if(anime){var mat=Unlit(Plate(paint,1600,7,.45));return Group(new GeometryModel3D(m,mat){BackMaterial=mat});}
        return Group(Shape(m,paint));
    }
    static readonly string[][] masterRoster=File.Exists("Masters/Roster.tsv")?
        File.ReadAllLines("Masters/Roster.tsv").Select(l=>l.Split('\t')).Where(r=>r.Length==5).ToArray():new string[0][];
    static readonly string[] lordNames=new[]{"Gilded Crown","Astral Warden","Basalt Sentinel","Clockwork Oracle","Thorn Regent"}.Concat(masterRoster.Select(r=>r[1])).ToArray();
    static readonly string[] lordNotes=new[]{"The classic golden seal.","Three rings turning around a captive star.","A stone guard that never lowers its shield.","A brass seer with one patient eye.","A living throne grown around a seed of light."}.Concat(masterRoster.Select(r=>r[2]+"    •    Workshop")).ToArray();
    static int realm;
    readonly int[] lords={0,0};
    int LordOf(int side){
        if(side!=1||!rivalMatch)return lords[side];
        int i=Array.FindIndex(masterRoster,r=>r[3]==rivalId.ToString()&&rivalId>0);
        return i<0?1+rivalId%4:i+5;
    }
    static string MasterGroup(int id){return id<5?"Classic":masterRoster[id-5][2];}
    void NextGroup(int row){
        int current=lords[row-1],next=current;
        do{next=Wrap(next+1,lordNames.Length);}while(next!=current&&MasterGroup(next)==MasterGroup(current));
        DressChange(row,next-current);
    }
    const string RealmFile="Saves/Realm.txt";
    void LoadRealm(){
        if(testing)return;
        try{
            if(!File.Exists(RealmFile))return;
            var v=File.ReadAllLines(RealmFile);int n;
            if(v.Length!=3)return;
            n=Array.FindIndex(realms,r=>r.name==v[2]);SetRealm(Math.Max(0,n));
            for(int i=0;i<2;i++)if(int.TryParse(v[i],out n)&&n>=0&&n<lordNames.Length)lords[i]=n;
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void SaveRealm(){
        if(testing)return;
        try{Directory.CreateDirectory("Saves");File.WriteAllLines(RealmFile,new[]{lords[0].ToString(),lords[1].ToString(),realms[realm].name});}
        catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void SetRealm(int n){if(n==realm)return;realm=n;floorTiles.Clear();floorKey=null;floorMesh=null;}
    static readonly Dictionary<string,ImageBrush> scenery=new Dictionary<string,ImageBrush>();
    static ImageBrush Scenery(string file){
        ImageBrush b;if(scenery.TryGetValue(file,out b))return b;
        b=new ImageBrush(Load("Arenas/"+file)){Stretch=Stretch.UniformToFill};b.Freeze();scenery[file]=b;return b;
    }
    // Lay the theme's sky behind a scene, then darken its edges so labels stay readable.
    static void PaintSky(Panel c,double x,double y,double w,double h){
        var r=realms[realm];if(r.sky==null)return;
        var sky=Box(c,x,y,w,h,"#000000");sky.Background=anime?Plate(Scenery(r.sky),1280,7,.35,1.2):Scenery(r.sky);sky.IsHitTestVisible=false;
        var shade=Box(c,x,y,w,h,"#000000");shade.IsHitTestVisible=false;
        var deep=Col(r.veil);deep.A=190;
        shade.Background=new RadialGradientBrush(Col(r.veil),deep){RadiusX=.70,RadiusY=.72};
    }
    static Model3DGroup PlainTile(int state){
        var r=realms[realm];if(r.board!=null)return new Model3DGroup();Brush face=r.tile!=null?(Brush)Scenery(r.tile):r.stone!=null?Slab(r.stone,state==0?r.a:r.b):B(state==0?r.a:r.b);if(anime)face=Slate(face);
        return Group(Metal(-.22,-.065,.495,.497,r.mat,4),Metal(-.065,-.017,.497,.455,state==0?r.edgeA:r.edgeB,4),Lathe(-.017,0,.455,.45,face,4));
    }

    // Shared enamels let Flatten merge every part of one colour into a single mesh.
    static readonly Dictionary<string,Material> enamels=new Dictionary<string,Material>();
    static GeometryModel3D Enamel(MeshGeometry3D mesh,string color,bool glow){
        Material m;string key=color+glow;
        if(!enamels.TryGetValue(key,out m)){
            if(glow){var c=Col(color);var g=new MaterialGroup();g.Children.Add(new DiffuseMaterial(B(color)));g.Children.Add(new EmissiveMaterial(new SolidColorBrush(Color.FromRgb((byte)(c.R*.42),(byte)(c.G*.42),(byte)(c.B*.42)))));m=g;}
            else{var g=new MaterialGroup();g.Children.Add(new DiffuseMaterial(B(color)));g.Children.Add(new SpecularMaterial(B("#8096A8C0"),38));m=g;}
            m.Freeze();enamels[key]=m;
        }
        return new GeometryModel3D(mesh,m){BackMaterial=m};
    }
    static GeometryModel3D Drum(double lo,double hi,double r,double top,string color,int sides=28,bool glow=false){
        return Enamel((MeshGeometry3D)Metal(lo,hi,r,top,color,sides).Geometry,color,glow);
    }
    static MeshGeometry3D Lattice(int rows,int cols,Func<double,double,Point3D> at,bool flip=false){
        var m=new MeshGeometry3D();
        for(int i=0;i<=rows;i++)for(int j=0;j<=cols;j++)m.Positions.Add(at((double)i/rows,(double)j/cols));
        for(int i=0;i<rows;i++)for(int j=0;j<cols;j++){
            int a=i*(cols+1)+j,b=a+1,c=a+cols+1,d=c+1;
            foreach(int k in flip?new[]{a,b,c,b,d,c}:new[]{a,c,b,b,c,d})m.TriangleIndices.Add(k);
        }
        return m;
    }
    static MeshGeometry3D Welded(MeshGeometry3D m,Func<int,Vector3D> normal){
        for(int i=0;i<m.Positions.Count;i++){var n=normal(i);if(n.Length>1e-9)n.Normalize();else n=YAxis;m.Normals.Add(n);}
        m.Freeze();return m;
    }
    static GeometryModel3D Orb3(double x,double y,double z,double rx,double ry,double rz,string color,bool glow=false){
        var c=new Point3D(x,y,z);
        var m=Lattice(12,20,(u,v)=>new Point3D(x+rx*Math.Sin(Math.PI*u)*Math.Sin(2*Math.PI*v),y+ry*Math.Cos(Math.PI*u),z+rz*Math.Sin(Math.PI*u)*Math.Cos(2*Math.PI*v)));
        var pts=m.Positions.ToArray();
        return Enamel(Welded(m,i=>{var d=pts[i]-c;return new Vector3D(d.X/(rx*rx),d.Y/(ry*ry),d.Z/(rz*rz));}),color,glow);
    }
    // A tapered tube through a list of points.
    static GeometryModel3D Limb(Point3D[] path,double from,double to,string color,bool glow=false){
        const int sides=10;int n=path.Length;var m=new MeshGeometry3D();var normals=new List<Vector3D>();
        for(int i=0;i<n;i++){
            var d=path[Math.Min(n-1,i+1)]-path[Math.Max(0,i-1)];d.Normalize();
            var u=Vector3D.CrossProduct(d,Math.Abs(d.Y)>.9?new Vector3D(1,0,0):YAxis);u.Normalize();var v=Vector3D.CrossProduct(d,u);
            double r=from+(to-from)*i/(n-1);
            for(int j=0;j<sides;j++){double a=2*Math.PI*j/sides;var q=u*Math.Cos(a)+v*Math.Sin(a);m.Positions.Add(path[i]+q*r);normals.Add(q);}
        }
        for(int i=0;i+1<n;i++)for(int j=0;j<sides;j++){
            int a=i*sides+j,b=i*sides+(j+1)%sides,c=a+sides,d=b+sides;
            foreach(int k in new[]{a,b,c,b,d,c})m.TriangleIndices.Add(k);
        }
        return Enamel(Welded(m,i=>normals[i]),color,glow);
    }
    static Point3D[] Curve(int n,Func<double,Point3D> f){return Enumerable.Range(0,n).Select(i=>f((double)i/(n-1))).ToArray();}
    static Model3DGroup Hoop(double r,double thick,string color,double y,double pitch,double roll,bool glow=false){
        var m=Lattice(36,8,(u,v)=>{double a=2*Math.PI*u,b=2*Math.PI*v,q=r+thick*Math.Cos(b);return new Point3D(q*Math.Cos(a),thick*Math.Sin(b),q*Math.Sin(a));});
        var pts=m.Positions.ToArray();
        var ring=Enamel(Welded(m,i=>{var p=pts[i];double k=Math.Sqrt(p.X*p.X+p.Z*p.Z);return new Vector3D(p.X-p.X/k*r,p.Y,p.Z-p.Z/k*r);}),color,glow);
        return Turned(ring,0,y,0,pitch,roll);
    }
    static Model3DGroup Turned(Model3D part,double x,double y,double z,double pitch,double roll,double yaw=0){
        var g=Group(part);g.Transform=new Transform3DGroup{Children={
            new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),pitch)),new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(0,0,1),roll)),Yaw(yaw),new TranslateTransform3D(x,y,z)}};
        return g;
    }
    static Model3DGroup LordMesh(int lord,int side){
        string jewel=SideColors[side];var m=new Model3DGroup();Action<Model3D> add=q=>m.Children.Add(q);
        if(lord==1){
            add(Drum(0,.07,.40,.38,"#1B2748"));add(Drum(.07,.10,.36,.35,Gold));add(Drum(.10,.17,.32,.28,"#25345E"));
            add(Drum(.17,.33,.13,.07,"#31437A",8));add(Drum(.33,.37,.12,.14,Gold,8));
            const double y=.72;
            add(Hoop(.33,.017,Gold,y,12,0));add(Hoop(.29,.014,"#C6D2F2",y,68,24));add(Hoop(.25,.013,"#D98F4E",y,96,-52));
            add(Orb3(0,y,0,.115,.115,.115,jewel,true));add(Hoop(.135,.008,"#F4F7FF",y,40,30));
            for(int i=0;i<4;i++){double a=i*Math.PI/2+.4;add(Orb3(.33*Math.Cos(a),y-.07*Math.Sin(a),.33*Math.Sin(a),.034,.034,.034,i%2==0?"#F6E6B8":"#8FA6E0"));}
            for(int i=0;i<3;i++){double a=i*Math.PI*2/3+Math.PI/6;add(Limb(Curve(9,u=>new Point3D((.10+.24*Math.Sin(u*Math.PI*.62))*Math.Cos(a),.36+.36*u,(.10+.24*Math.Sin(u*Math.PI*.62))*Math.Sin(a))),.024,.012,Gold));}
            add(Drum(1.03,1.13,.028,0,jewel,6,true));
        }else if(lord==2){
            const string rock="#5B6272",dark="#3C4352",pale="#7C8596";
            add(Drum(0,.08,.40,.37,dark,8));
            foreach(double x in new[]{-.13,.13}){add(Node(Drum(.08,.17,.105,.09,dark,4),x,0,.03));add(Node(Drum(.17,.42,.075,.095,rock,4),x,0,0));}
            add(Drum(.40,.50,.15,.19,dark,6));add(Drum(.50,.76,.18,.25,rock,6));add(Drum(.76,.81,.25,.15,pale,6));
            add(Drum(.585,.615,.217,.226,jewel,6,true));add(Orb3(0,.60,.20,.062,.075,.035,jewel,true));
            foreach(double x in new[]{-.25,.25}){add(Orb3(x,.72,0,.125,.115,.13,pale));add(Limb(new[]{new Point3D(x*1.12,.70,0),new Point3D(x*1.24,.55,.03),new Point3D(x*1.12,.42,.12)},.075,.062,rock));add(Orb3(x*1.12,.41,.13,.072,.066,.072,dark));}
            add(Drum(.80,.98,.095,.125,rock,6));add(Drum(.98,1.06,.135,.06,pale,6));
            add(Node(Drum(.875,.905,.078,.078,jewel,4,true),0,0,.055));
            foreach(double x in new[]{-.12,.12})add(Limb(Curve(7,u=>new Point3D(x*(1+.55*u),.97+.17*u,-.02-.07*u*u)),.032,.006,pale));
            // Tower shield held across the body.
            var shield=Group(Drum(-.02,.02,.17,.155,pale,6),Drum(.02,.034,.125,.115,dark,6),Drum(.034,.055,.05,.012,jewel,6,true));
            var hold=Turned(shield,.15,.42,.25,90,0,14);((Transform3DGroup)hold.Transform).Children.Insert(0,new ScaleTransform3D(1,1,1.5));add(hold);
        }else if(lord==3){
            const string brass="#C58F3C",copper="#9C5836",iron="#3B3F52";
            add(Drum(0,.06,.40,.40,iron,24));for(int i=0;i<12;i++){double a=i*Math.PI/6;add(Orb3(.37*Math.Cos(a),.065,.37*Math.Sin(a),.02,.015,.02,brass));}
            add(Drum(.06,.16,.34,.31,brass));add(Drum(.16,.50,.30,.155,copper));add(Drum(.50,.54,.17,.17,brass));add(Drum(.54,.60,.12,.09,iron));
            for(int i=0;i<8;i++){double a=i*Math.PI/4;add(Limb(Curve(6,u=>new Point3D((.305-.145*u)*Math.Cos(a),.17+.32*u,(.305-.145*u)*Math.Sin(a))),.013,.009,brass));}
            add(Orb3(0,.74,0,.165,.17,.155,brass));add(Hoop(.095,.02,iron,.75,90,0));
            m.Children[m.Children.Count-1].Transform=new Transform3DGroup{Children={new RotateTransform3D(new AxisAngleRotation3D(new Vector3D(1,0,0),90)),new TranslateTransform3D(0,.75,.135)}};
            add(Orb3(0,.75,.135,.072,.072,.045,jewel,true));add(Orb3(0,.75,.172,.024,.036,.012,"#141826"));
            // Cog halo.
            var cog=new Model3DGroup();cog.Children.Add(Hoop(.29,.022,brass,0,0,0));cog.Children.Add(Hoop(.21,.010,copper,0,0,0));
            for(int i=0;i<16;i++){double a=i*Math.PI/8;var tooth=Group(Drum(-.022,.022,.026,.022,brass,4));tooth.Transform=new Transform3DGroup{Children={Yaw(-i*22.5),new TranslateTransform3D(.328*Math.Cos(a),0,.328*Math.Sin(a))}};cog.Children.Add(tooth);
                if(i%4==0)cog.Children.Add(Limb(new[]{new Point3D(.12*Math.Cos(a),0,.12*Math.Sin(a)),new Point3D(.29*Math.Cos(a),0,.29*Math.Sin(a))},.012,.012,copper));}
            add(Turned(cog,0,.76,-.10,90,0));
            foreach(double x in new[]{-1.0,1.0}){add(Limb(Curve(8,u=>new Point3D(x*(.15+.17*Math.Sin(u*2.2)),.50-.22*u,.04+.20*u)),.030,.020,iron));add(Orb3(x*.288,.28,.245,.042,.042,.042,brass));}
            add(Drum(.90,.95,.05,.04,iron,12));add(Drum(.95,1.09,.03,0,jewel,8,true));
        }else if(lord==4){
            const string bark="#5A3D2C",light="#80593B",leaf="#3F7A4C",leaf2="#69A35A";
            add(Drum(0,.05,.40,.34,"#2C3A2A",14));
            for(int i=0;i<7;i++){double a=i*Math.PI*2/7;add(Limb(Curve(9,u=>new Point3D((.40-.32*u)*Math.Cos(a+.7*u),.03+.30*u*u,(.40-.32*u)*Math.Sin(a+.7*u))),.030,.055,i%2==0?bark:light));}
            for(int i=0;i<3;i++){double a=i*Math.PI*2/3;add(Limb(Curve(16,u=>new Point3D(.075*Math.Cos(a+u*4.4),.24+.42*u,.075*Math.Sin(a+u*4.4))),.070,.050,i==1?light:bark));}
            // Branch cage around the seed.
            for(int i=0;i<6;i++){double a=i*Math.PI/3+.3;add(Limb(Curve(14,u=>new Point3D((.05+.235*Math.Sin(u*Math.PI*.80))*Math.Cos(a+.55*u),.62+.44*u,(.05+.235*Math.Sin(u*Math.PI*.80))*Math.Sin(a+.55*u))),.032,.006,i%2==0?bark:light));}
            add(Orb3(0,.80,0,.095,.125,.095,jewel,true));
            for(int i=0;i<18;i++){
                double a=i*2.39996,h=.34+.036*i,r=.13+.17*Math.Sin(Math.PI*Sat((h-.30)/.72));
                add(Turned(Orb3(0,0,0,.022,.010,.062,i%3==0?leaf2:leaf),r*Math.Cos(a),h,r*Math.Sin(a),-24,0,90-a*180/Math.PI));
            }
            for(int i=0;i<5;i++){double a=i*Math.PI*2/5+.2;add(Orb3(.31*Math.Cos(a),.10,.31*Math.Sin(a),.030,.026,.030,"#F3DCE6"));add(Orb3(.31*Math.Cos(a),.122,.31*Math.Sin(a),.012,.012,.012,Gold));}
        }else{
            add(Metal(0,.15,.41,.33,"#9D662A",10));add(Metal(.15,.55,.31,.22,"#FFD47D",10));
            add(Metal(.55,.65,.27,.39,"#B87930",10));add(Metal(.65,.72,.39,.39,Gold,10));add(Metal(.70,1.05,.18,0,jewel,6,true));
            for(int i=0;i<8;i++)add(Node(Metal(.7,.94,.12,.02,Gold,5),.32*Math.Cos(i*.785),0,.32*Math.Sin(i*.785)));
        }
        return Flatten(m);
    }

    // Arena screen: theme and statues, reachable by mouse, keyboard and controller.
    bool dressing;int dressRow;
    void OpenArena(){dressing=true;dressRow=0;DressDraw();}
    void DressChange(int row,int step){
        dressRow=row;
        if(row==0)SetRealm(Wrap(realm+step,realms.Length));else lords[row-1]=Wrap(lords[row-1]+step,lordNames.Length);
        SaveRealm();DressDraw();
    }
    void DressKeys(int keys){
        if((keys&2)!=0){dressing=false;SetupDraw();return;}
        if((keys&256)!=0){Volume();return;}
        if(dressRow>0&&(keys&4)!=0){NextGroup(dressRow);return;}
        if((keys&2048)!=0){dressRow=Wrap(dressRow-1,3);DressDraw();}
        else if((keys&4096)!=0){dressRow=Wrap(dressRow+1,3);DressDraw();}
        else if((keys&(8192|512))!=0)DressChange(dressRow,-1);
        else if((keys&(16384|1024|1))!=0)DressChange(dressRow,1);
    }
    void DressDraw(){
        stage.Children.Clear();Backdrop(stage,860,340);
        Text(stage,"A R E N A",42,28,14,Teal,0,true);Text(stage,"Dress the table",40,55,38,White,0,true,"Georgia");
        Button(stage,"‹   Back",1106,39,129,45,()=>DressKeys(2));
        string[] heads={"TABLE","AZURE GAME MASTER","CRIMSON GAME MASTER"};
        string[] names={realms[realm].name,lordNames[lords[0]],lordNames[lords[1]]},notes={realms[realm].note,lordNotes[lords[0]],lordNotes[lords[1]]};
        for(int i=0;i<3;i++){
            int row=i,y=150+i*158;bool on=row==dressRow;
            Box(stage,42,y,392,140,on?"#214456":"#132338",on?Gold:"#324962",9);
            Text(stage,heads[i],62,y+14,12,i==0?Gold:SideColors[i-1],0,true);
            Fit(stage,names[i],62,y+36,24,White,350);Text(stage,notes[i],62,y+71,14,Muted,350);
            Button(stage,"‹",62,y+97,52,32,()=>DressChange(row,-1));Button(stage,"›",122,y+97,52,32,()=>DressChange(row,1));
            if(row>0){
                Button(stage,"Next group",182,y+97,130,32,()=>NextGroup(row));
                Text(stage,(lords[row-1]+1)+" / "+lordNames.Length,333,y+104,14,White,86,true);
            }
        }
        Text(stage,"Campaign and tournament rivals use their own figures.",42,628,14,Muted,392);
        const int X=462,Y=120,W=773,H=510;
        Box(stage,X,Y,W,H,FieldBg,"#3E536E",10);PaintSky(stage,X+1,Y+1,W-2,H-2);
        var view=Put(stage,new Scene{Width=W,Height=H,ClipToBounds=true,IsHitTestVisible=false},X,Y);
        view.Camera=new OrthographicCamera(new Point3D(0,8.2,12),new Vector3D(0,-7.6,-12),YAxis,7.4);
        var scene=Lit();var turn=new Model3DGroup{Transform=Yaw(9)};scene.Children.Add(turn);
        for(int x=-3;x<=3;x++)for(int z=-2;z<=2;z++){
            int s=z==0&&x<0||z==1&&x==-1?2:z==0&&x>0||z==-1&&x==1?3:(x+z+20)%2;
            turn.Children.Add(Node(TileMesh(s),x,0,z));
        }
        if(realms[realm].board!=null)turn.Children.Add(BoardFloor());
        for(int side=0;side<2;side++){double x=side==0?-2:2;turn.Children.Add(Node(Plinth(side),x,.14,0));turn.Children.Add(Node(LordStatue(side,lords[side]),x,.35,0,1.6,side==0?7:-24));}
        view.Set(scene,false);
        Glyph(stage,"X",42,710,"Next");Glyph(stage,"O",150,710,"Back");Glyph(stage,"S",265,710,"Next group");
        Text(stage,"↑ ↓   Choose     •     ← →   Change     •     Escape   Back",590,713,15,Muted,649).TextAlignment=TextAlignment.Right;
    }
    // Cached per design and side, away from the numbered dice.
    Model3DGroup LordStatue(int side,int lord){
        int key=-1000-2*lord-side;Model3DGroup m;if(sculpt.TryGetValue(key,out m))return m;
        if(lord>=5){
            var row=masterRoster[lord-5];string art="Masters/"+row[0];
            if(File.Exists(art+".mesh")&&File.Exists(art+".skin.png")){
                var model=FigureArt(art);var b=model.Bounds;
                double scale=Math.Min(1.18/b.SizeY,1.22/Math.Max(b.SizeX,b.SizeZ));
                m=Node(Node(model,-b.X-b.SizeX/2,-b.Y,-b.Z-b.SizeZ/2),0,0,0,scale,int.Parse(row[4]));
            }else m=LordMesh(0,side);
        }else{m=LordMesh(lord,side);if(anime)m=Drawn(m);}m.Freeze();sculpt[key]=m;return m;
    }
    void RealmProof(){
        for(int i=5;i<lordNames.Length;i+=2){
            lords[0]=i;lords[1]=Math.Min(i+1,lordNames.Length-1);
            DressDraw();Snapshot("masters-"+i);
        }
        for(int i=0;i<realms.Length;i++){
            SetRealm(i);lords[0]=i%5;lords[1]=(i+2)%5;DressDraw();Snapshot("realm-pick"+i);
            for(int s=0;s<2;s++)if(LordStatue(s,i%5).Bounds.SizeY<.9||LordStatue(s,i%5).Bounds.SizeY>1.35)throw new Exception("Lord size "+i);
        }
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();
        arena_start(seed,deck,30);setup=false;ReadArena();
        for(int t=0;t<160&&Phase!=6;t++){if(state[0]>=9&&Phase==3)break;arena_step(state[6]);ReadArena();}
        for(int i=0;i<realms.Length;i++){SetRealm(i);lords[0]=i%5;lords[1]=(i+2)%5;ArenaDraw();Snapshot("realm-board"+i);}
        seed=1234567;arena_start(seed,deck,30);history.Clear();ReadArena();SetRealm(1);
        for(int t=0;t<90&&Phase!=6;t++){var was=state.Take(640).ToArray();int go=state[6];arena_step(go);history.Add(go);ReadArena();Chronicle(was);}
        ArenaDraw();Snapshot("realm-feed");paused=true;ArenaDraw();Snapshot("realm-log");paused=false;
        SetRealm(3);flatBoard=true;ArenaDraw();Snapshot("realm-flat");flatBoard=false;
        SetRealm(0);lords[0]=lords[1]=0;
    }
}
