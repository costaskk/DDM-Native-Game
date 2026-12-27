using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;

// Rounded dice with artwork from the supplied Workshop atlases.
partial class Studio {
    static Point Polar(double r,double degrees,double x=0,double y=0){double a=degrees*Math.PI/180;return new Point(x+r*Math.Cos(a),y+r*Math.Sin(a));}
    static int CrestOf(string face){int j=Array.FindIndex(crests,k=>face.StartsWith(k));return j<0?0:j;}
    static Brush Baked(Canvas c,int size){
        c.Measure(new Size(size,size));c.Arrange(new Rect(0,0,size,size));c.UpdateLayout();
        var bmp=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);bmp.Render(c);bmp.Freeze();
        var b=new ImageBrush(bmp){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile};b.Freeze();return b;
    }
    static Point[] Squircle(double half,double radius,int steps=6){
        var p=new List<Point>();double k=half-radius;
        for(int q=0;q<4;q++)for(int i=0;i<=steps;i++)p.Add(Polar(radius,q*90+90.0*i/steps,q==0||q==3?k:-k,q<2?k:-k));
        return p.ToArray();
    }
    static MeshGeometry3D dieBody;
    const double DieHalf=.6,DieRound=.135;
    static void DieParts(){
        if(dieBody!=null)return;
        // Every surface point is pushed out from an inner box, which rounds all edges and corners.
        const int bend=6;double inner=DieHalf-DieRound;
        var stops=new List<double>();for(int i=0;i<=bend;i++)stops.Add(-DieHalf+DieRound*i/bend);for(int i=0;i<=bend;i++)stops.Add(inner+DieRound*i/bend);
        var body=new MeshGeometry3D();int n=stops.Count;
        for(int f=0;f<6;f++){
            var turn=FaceTurn(f);int start=body.Positions.Count;
            foreach(double y in stops)foreach(double x in stops){
                var core=new Point3D(Math.Max(-inner,Math.Min(inner,x)),Math.Max(-inner,Math.Min(inner,y)),inner);
                var d=new Point3D(x,y,DieHalf)-core;d.Normalize();
                body.Positions.Add(turn.Transform(core+d*DieRound));body.Normals.Add(turn.Transform(d));body.TextureCoordinates.Add(new Point(.5+x/1.24,.5-y/1.24));
            }
            for(int i=0;i+1<n;i++)for(int j=0;j+1<n;j++){int a=start+i*n+j;foreach(int k in new[]{a,a+1,a+n+1,a,a+n+1,a+n})body.TriangleIndices.Add(k);}
        }
        body.Freeze();
        dieBody=body;
    }
    static RotateTransform3D FaceTurn(int i){return new RotateTransform3D(new AxisAngleRotation3D(i<4?new Vector3D(0,1,0):new Vector3D(1,0,0),i<4?i*90:i==4?90:-90));}
    // Dice.tsv holds the body colour of every die that has its own model in the owner's Workshop files.
    static readonly Dictionary<int,string> ownDice=File.Exists("Dice.tsv")?File.ReadAllLines("Dice.tsv").Select(l=>l.Split('\t')).Where(v=>v.Length==2).ToDictionary(v=>int.Parse(v[0]),v=>v[1]):new Dictionary<int,string>();
    static string DieColor(Card card){
        if(card.id>=371&&card.id<=399)return "#090C15";
        string own;if(ownDice.TryGetValue(card.id,out own))return own;
        switch(card.r[4]){
        case "Dragon":return "#712C21";case "Warrior":return "#0C3298";case "Beast":return "#477D01";case "Undead":return "#BF7D00";
        case "Spellcaster":return "#A6A6A6";case "Divine":return "#BE7C00";default:return "#0B0B0B";}
    }
    // Polished stone: soft veins over the body colour.
    static readonly Dictionary<string,Material> stones=new Dictionary<string,Material>();
    static Material Stone(string color){
        Material m;if(stones.TryGetValue(color,out m))return m;
        const int S=128;var r=new Random(77);var grid=new double[4][];
        for(int o=0;o<4;o++){int n=4<<o;grid[o]=Enumerable.Range(0,n*n).Select(q=>r.NextDouble()).ToArray();}
        Func<int,double,double,double> noise=(o,x,y)=>{
            int n=4<<o;double u=x*n,v=y*n;int i=(int)u,j=(int)v;double a=Smooth(u-i),b=Smooth(v-j);var g=grid[o];
            double p=g[j%n*n+i%n],q=g[j%n*n+(i+1)%n],s=g[(j+1)%n*n+i%n],t=g[(j+1)%n*n+(i+1)%n];return (p+(q-p)*a)*(1-b)+(s+(t-s)*a)*b;
        };
        var c=Col(color);var px=new byte[S*S*4];
        for(int y=0;y<S;y++)for(int x=0;x<S;x++){
            double u=(double)x/S,v=(double)y/S,cloud=.5*noise(0,u,v)+.3*noise(1,u,v)+.2*noise(2,u,v);
            double vein=Math.Pow(1-Math.Min(1,Math.Abs(cloud-.5+.12*(noise(3,u,v)-.5))*9),3),k=.80+.42*cloud;int at=(y*S+x)*4;
            Func<byte,byte> mix=q=>(byte)Math.Max(0,Math.Min(255,(q*k+10*cloud)*(1-.34*vein)+225*.34*vein));
            px[at]=mix(c.B);px[at+1]=mix(c.G);px[at+2]=mix(c.R);px[at+3]=255;
        }
        var bmp=BitmapSource.Create(S,S,96,96,PixelFormats.Bgra32,null,px,S*4);bmp.Freeze();
        var paint=new ImageBrush(bmp){ViewportUnits=BrushMappingMode.Absolute,Viewport=new Rect(0,0,1,1),TileMode=TileMode.Tile};paint.Freeze();
        var set=new MaterialGroup();set.Children.Add(new DiffuseMaterial(paint));set.Children.Add(new SpecularMaterial(B("#8CB4C0D0"),46));set.Freeze();stones[color]=set;return set;
    }
    static readonly Dictionary<int,Model3DGroup> diceMade=new Dictionary<int,Model3DGroup>();
    // The Workshop atlas stores the original symbols. Native faces supply value and order.
    static readonly HashSet<int> customCrests=new HashSet<int>{131,137,155,160,203,204,205,206,207,333};
    static readonly Dictionary<string,BitmapSource> printTiles=new Dictionary<string,BitmapSource>();
    static readonly Dictionary<string,ImageBrush> printedFaces=new Dictionary<string,ImageBrush>();
    static string DieSet(Card card){
        if(customCrests.Contains(card.id))return "ink";
        if(card.id>=243&&card.id<=245)return card.id.ToString();
        if(card.id==51)return "Beast";
        if(card.id==86)return "Dragon";
        return card.r[4];
    }
    static void GetAtlas(){
        if(printTiles.Count!=0)return;
        using(var rd=new BinaryReader(File.OpenRead("Crests.pack"))){
            while(rd.BaseStream.Position<rd.BaseStream.Length){
                string key=rd.ReadString();var bitmap=new BitmapImage();
                using(var data=new MemoryStream(rd.ReadBytes(rd.ReadInt32()))){
                    bitmap.BeginInit();bitmap.StreamSource=data;bitmap.CacheOption=BitmapCacheOption.OnLoad;
                    bitmap.EndInit();bitmap.Freeze();
                }
                printTiles.Add(key,bitmap);
            }
        }
    }
    static ImageBrush WorkshopFace(Card card,string face,bool miniature=false){
        GetAtlas();
        if(card.id>=371&&card.id<=399&&!miniature){
            // TTS packs the six faces into the bottom two rows. RotationValues gives the physical order.
            int level=int.Parse(card.r[3]),setIndex=(level-1)*3+(card.id-371)%(level==4?2:3);
            int faceIndex=Array.IndexOf(card.r[10].Split(','),face);
            if(faceIndex>=0){
                string tag="guest/"+setIndex+"/"+face;
                ImageBrush cached;if(printedFaces.TryGetValue(tag,out cached))return cached;
                int tile=new[]{6,3,7,4,5,8}[faceIndex];
                var atlas=Load("Prints/die"+setIndex+".png");
                var tileImage=new CroppedBitmap(atlas,new Int32Rect(tile%3*192,tile/3*192,192,192));
                var tileBoard=new Canvas{Width=192,Height=192,Background=B("#090C15")};
                tileBoard.Children.Add(new Image{Source=tileImage,Width=192,Height=192});
                return printedFaces[tag]=(ImageBrush)Baked(tileBoard,192);
            }
        }
        int j=CrestOf(face);string set=DieSet(card),ink=DieColor(card),key=set+"/"+(j==0?face:crests[j]);
        if(key=="Undead/summon4")key="245/summon4";
        bool custom=set=="ink";
        string id=key+(custom?ink:"")+(miniature?"icon":face);
        ImageBrush result;if(printedFaces.TryGetValue(id,out result))return result;
        var source=printTiles[key];const int size=320;
        var board=new Canvas{Width=size,Height=size,Background=B(custom?ink:"#11151A")};
        var art=new Image{Source=source,Width=size,Height=size};
        board.Children.Add(art);
        if(!miniature&&j!=0&&!face.EndsWith("1")){
            var edge=Box(board,221,262,97,56,"#E50A111E","#84F2DBA6",10);
            edge.BorderThickness=new Thickness(2);
            Text(board,"×"+face.Substring(face.Length-1),221,259,46,"#FFFFFF",97,true,"Arial").TextAlignment=TextAlignment.Center;
        }
        result=(ImageBrush)Baked(board,size);printedFaces[id]=result;return result;
    }
    static void PrintedIcon(Panel panel,Card card,string face,double x,double y,double size){
        var b=WorkshopFace(card,face,true).Clone();
        b.ViewportUnits=BrushMappingMode.RelativeToBoundingBox;
        Box(panel,x,y,size,size,"#111925",null,3).Background=b;
    }
    static void CrestAmount(Panel panel,Card card,string face,double x,double y){
        PrintedIcon(panel,card,face,x+4,y+1,27);
        Text(panel,face.Substring(face.Length-1),x+35,y+2,17,White,17,true).TextAlignment=TextAlignment.Center;
    }
    static MeshGeometry3D stamped;
    static Model3DGroup Die(Card card){
        Model3DGroup made;if(diceMade.TryGetValue(card.id,out made))return Group(made);
        DieParts();
        if(stamped==null){
            var surface=new MeshGeometry3D();
            foreach(var q in Squircle(.458,.071)){
                surface.Positions.Add(new Point3D(q.X,q.Y,.604));
                surface.Normals.Add(new Vector3D(0,0,1));
                surface.TextureCoordinates.Add(new Point(.5+q.X/.93,.5-q.Y/.93));
                int k=surface.Positions.Count-1;
                if(k>=2){surface.TriangleIndices.Add(0);surface.TriangleIndices.Add(k-1);surface.TriangleIndices.Add(k);}
            }
            surface.Freeze();stamped=surface;
        }
        var stone=Stone(DieColor(card));var parts=Group(new GeometryModel3D(dieBody,stone){BackMaterial=stone});
        var faces=card.r[10].Split(',');
        for(int i=0;i<6;i++){
            var side=Shape(stamped,WorkshopFace(card,faces[i]));
            side.Transform=FaceTurn(i);parts.Children.Add(side);
        }
        made=anime?Drawn(parts,.009,false):Flatten(parts);made.Freeze();diceMade[card.id]=made;return Group(made);
    }
    // Distance from the centre of a turned die to the table it rests on.
    static double DieRest(Matrix3D m){return (DieHalf-DieRound)*(Math.Abs(m.M12)+Math.Abs(m.M22)+Math.Abs(m.M32))+DieRound;}
    static Model3DGroup DiceTray(string accent){
        var floor=Group(Metal(-.09,-.045,1,1,"#0B1626",4),Metal(-.045,-.02,.985,.985,"#B9893F",4),Metal(-.02,-.004,.970,.970,"#16314A",4),Metal(-.004,0,.950,.950,accent,4),Metal(0,.002,.945,.945,"#122840",4));
        if(anime)floor=Drawn(floor,.012);floor.Transform=new ScaleTransform3D(3.55,1,1.0);return floor;
    }
    void DieView(Panel panel,Card card,double x,double y,double size){
        var view=Put(panel,new Scene{Width=size,Height=size,IsHitTestVisible=false},x,y);
        view.Camera=new OrthographicCamera(new Point3D(0,2.2,5),new Vector3D(0,-2.2,-5),YAxis,2.2);
        var scene=Lit();var die=Die(card);var spin=new AxisAngleRotation3D(YAxis,-32);die.Transform=new RotateTransform3D(spin);scene.Children.Add(die);view.Set(scene);
        if(!testing)spin.BeginAnimation(AxisAngleRotation3D.AngleProperty,new DoubleAnimation(-32,328,TimeSpan.FromSeconds(14)){RepeatBehavior=RepeatBehavior.Forever});
    }
    void DiceProof(){
        stage.Children.Clear();Backdrop(stage,640,360);
        foreach(int id in libraryIDs){
            Card check=FindCard(id);var sheet=check.r[10].Split(',');
            if(sheet.Length!=6||sheet.Any(f=>WorkshopFace(check,f)==null))throw new Exception("Missing original die face "+id);
        }
        int[] ids={1,55,203,131,243,244,245,205};
        for(int i=0;i<8;i++){
            var c=FindCard(ids[i]);var view=Put(stage,new Scene{Width=300,Height=300},25+i%4*310,30+i/4*350);
            view.Camera=new OrthographicCamera(new Point3D(0,2.2,5),new Vector3D(0,-2.2,-5),YAxis,2.1);
            var scene=Lit();var die=Die(c);die.Transform=new RotateTransform3D(new AxisAngleRotation3D(YAxis,-32+90*(i%4)));scene.Children.Add(die);view.Set(scene);
            Center(c.name,25+i%4*310,330+i/4*350,300,16,White);
        }
        Snapshot("dice-studies");
        stage.Children.Clear();for(int i=0;i<6;i++){var art=WorkshopFace(FindCard(1),crests[i]+(i%4+1)).Clone() as ImageBrush;art.ViewportUnits=BrushMappingMode.RelativeToBoundingBox;Box(stage,20+i%3*300,20+i/3*300,280,280,Dark).Background=art;}Snapshot("dice-faces");
        stage.Children.Clear();Backdrop(stage,640,360);
        int row=0;
        foreach(int id in new[]{1,55,191,203,205,207,243,244,245}){
            var card=FindCard(id);int y=18+row++*80;
            Fit(stage,card.name,50,y+19,19,White,365,true);
            int k=0;
            foreach(string face in card.r[10].Split(',')){
                double x=429+128*k++;PrintedIcon(stage,card,face,x,y,58);Text(stage,face,x+60,y+22,11,Teal,67);
            }
        }
        Snapshot("dice-mapping");
        seed=1234567;deck=Presets[0].Concat(Presets[1]).ToArray();arena_start(seed,deck,30);history.Clear();setup=false;ReadArena();arena_step(state[6]);ReadArena();
        ArenaDraw();rollProof=true;RollShot();rollProof=false;
        FilmStrip(23,57,"summon");
        OpenViewer(203);Snapshot("dice-viewer");inspecting=false;
    }
    bool rollProof;
}
