#define NOMINMAX
#include <windows.h>
#include <SDL.h>
#include <algorithm>
#include <array>
#include <cmath>
#include <cstring>
#include <cstdlib>
#include <string>
#include <cstdint>
#include <cstdio>
#include "hd.h"
namespace {
struct Glyph {uint64_t bits;char letter;};
#include "signatures.inc"
using Byte=std::uint8_t;
using Color=unsigned;
constexpr int width=960,height=640;
Color read(const Byte* src,int x,int y){
    auto p=src+(240*y+x)*3;
    return (p[0]<<16)|(p[1]<<8)|p[2];
}
void write(Byte* out,Color c){out[0]=c>>16;out[1]=c>>8;out[2]=c;}
Color mix(Color a,Color b,int amount){
    unsigned t=std::clamp(amount,0,256);
    return ((((a&0xff00ff)*(256-t)+(b&0xff00ff)*t)>>8)&0xff00ff)
        |((((a&0xff00)*(256-t)+(b&0xff00)*t)>>8)&0xff00);
}
struct Frame {
    Byte pixels[width*height*3];
    Byte* at(int x,int y){return pixels+(y*width+x)*3;}
    void rect(int x,int y,int w,int h,Color c){
        for(int j=y;j<y+h;++j)for(int i=x;i<x+w;++i)write(at(i,j),c);
    }
    void panel(int y,int h){
        for(int j=0;j<h;++j){
            Color c=mix(0x0b1629,0x183950,210-j*160/h);
            rect(0,y+j,width,1,c);
        }
        rect(0,y,width,2,0xdfb774);rect(0,y+2,width,2,0x334458);
        rect(0,y+h-2,width,2,0x916d44);
        for(int x:{15,width-16})for(int j=-7;j<=7;++j){
            int d=(7-std::abs(j))*2/3;
            rect(x-d,y+h/2+j,2*d+1,1,0xf5cd82);
        }
    }
};
thread_local Frame output;
thread_local int active=-1;

// Match every ink pixel before replacing a line. Leave unsupported scripts,
// cursors, icons and text transitions to the normal presentation path.
std::string decode(const Byte* raw,int top){
    std::string line;
    constexpr Color ink=0xfff7ce;
    for(int x=10;x<=226;x+=8){
        uint64_t bits=0;
        for(int j=0;j<11;++j){
            for(int i=0;i<5;++i)if(read(raw,x+i,top+j)==ink)bits|=1ULL<<(j*5+i);
            for(int i=5;i<8;++i)if(read(raw,x+i,top+j)==ink)return {};
        }
        if(!bits){line+=' ';continue;}
        auto g=std::lower_bound(std::begin(alphabet),std::end(alphabet),bits,
            [](auto a,auto b){return a.bits<b;});
        if(g==std::end(alphabet)||g->bits!=bits)return {};
        line+=g->letter;
    }
    line.erase(line.find_last_not_of(' ')+1);
    if(line.size()<2||line.front()==' ')return {};
    // The title shares one glyph for capital O and zero.
    for(size_t i=0;i<line.size();++i)if(line[i]=='O' &&
        ((i && std::isdigit((unsigned char)line[i-1]))||
        (i+1<line.size()&&std::isdigit((unsigned char)line[i+1]))||
        line.compare(i,6,"O wins")==0||line.compare(i,8,"O losses")==0||line.compare(i,10,"O washouts")==0))line[i]='0';
    return line;
}
struct Type {
    HDC dc=CreateCompatibleDC(nullptr);
    HBITMAP surface=nullptr;
    HFONT font=nullptr;
    HGDIOBJ previous=nullptr,oldFont=nullptr;
    unsigned* mask=nullptr;
    Type(){
        BITMAPINFO info{};auto& hdr=info.bmiHeader;
        hdr.biSize=sizeof(hdr);hdr.biWidth=960;hdr.biHeight=-64;hdr.biPlanes=1;hdr.biBitCount=32;
        surface=CreateDIBSection(dc,&info,DIB_RGB_COLORS,(void**)&mask,nullptr,0);
        font=CreateFontW(-40,0,0,0,600,0,0,0,DEFAULT_CHARSET,OUT_TT_PRECIS,CLIP_DEFAULT_PRECIS,
                         ANTIALIASED_QUALITY,DEFAULT_PITCH,L"Segoe UI");
        previous=SelectObject(dc,surface);oldFont=SelectObject(dc,font);
        SetTextColor(dc,RGB(255,255,255));SetBkColor(dc,RGB(0,0,0));
    }
    ~Type(){
        SelectObject(dc,previous);SelectObject(dc,oldFont);
        DeleteObject(surface);DeleteObject(font);DeleteDC(dc);
    }
    void print(const std::string& line,int top,Color color){
        RECT box{0,0,960,64};
        ExtTextOutA(dc,0,0,ETO_OPAQUE,&box,nullptr,0,nullptr);
        DrawTextA(dc,line.c_str(),-1,&box,DT_SINGLELINE|DT_VCENTER|DT_NOPREFIX);
        GdiFlush();
        for(int j=0;j<64;++j)for(int i=0;i<875;++i){
            unsigned alpha=mask[960*j+i]&255;
            if(alpha){
                auto p=output.at(43+i,top+j);
                write(p,mix(p[0]<<16|p[1]<<8|p[2],color,alpha+1));
            }
        }
    }
};

// The 32 x 16 repeat has two staggered diamonds. Match the original diffuse
// colors at their exact phase so units, cursors and path pieces stay in front.
int material(Color original,Color actual){
    if(original==actual)return 1;
    switch(original){
    case 0x212121:return actual==0x10b510?2:0;
    case 0x314263:return actual==0x18c631?2:0;
    case 0x8c94ad:return actual==0x4aef5a?2:0;
    case 0xadb5ce:return actual==0x5aff6b?2:0;
    case 0x5a6b8c:return actual==0x31d64a?2:0;
    case 0x7384a5:return actual==0x39e752?2:0;
    case 0x425273:return actual==0x21ce39?2:0;
    default:return 0;
    }
}
struct TileSet{
    Byte tiles[2][64][128][3];
    TileSet(){
        for(int y=0;y<64;y++)for(int x=0;x<128;x++){
            float dx=x+.5f-32,dy=y+.5f-32;
            if(dx>64)dx-=128;
            if(std::abs(dx)+2*std::abs(dy)>64){dx+=dx>0?-64:64;dy+=dy>0?-32:32;}
            float d=std::abs(dx)+2*std::abs(dy);
            for(int i=0;i<2;++i){
                Color edge=i?0x65ead1:0x9eb7d7,shadow=i?0x084548:0x071325;
                Color c=mix(i?0x0e716f:0x152b47,i?0x22b69a:0x3e6081,int(176-2*dy-d*1.35));
                c=mix(c,edge,int(175*std::max(0.f,1.f-std::abs(d-12)/3)));
                if(d<5)c=i?0xabffe0:0xc2d0db;
                if(d>48&&d<50)c=mix(c,edge,58);
                if(d>=56)c=dy<0?mix(c,edge,158):mix(c,shadow,105);
                if(d>59)c=mix(c,shadow,int((d-59)*120));
                write(tiles[i][y][x],c);
            }
        }
    }
};
bool drawFloor(const Byte* raw){
    static const TileSet set;
    // Find the scroll origin from horizontal runs at the tile vertices.
    int votes[16][32]={},best=0,ox=0,oy=0;
    for(int y=0;y<112;++y)for(int x=0;x<=236;++x){
        auto c=read(raw,x,y);
        if(c!=0x212121&&c!=0x10b510)continue;
        if(read(raw,x+1,y)!=c||read(raw,x+2,y)!=c||read(raw,x+3,y)!=c)continue;
        for(int j=0;j<=1;++j){
            int dx=(22-x)&31,dy=(j-y)&15;
            if(dx>=16){dx-=16;dy^=8;}
            int& n=votes[dy][dx];
            if(++n>best){best=n;ox=dx;oy=dy;}
        }
    }
    if(best<6)return false;
    for(int y=0;y<112;y++)for(int x=0;x<240;x++){
        int tx=(x+ox)&31,ty=(y+oy)&15;
        int mat=material(floorTile[ty][tx],read(raw,x,y));
        if(!mat)continue;
        for(int j=0;j<4;++j)std::memcpy(output.at(x*4,y*4+j),set.tiles[mat-1][ty*4+j][tx*4],12);
    }
    return true;
}
bool enabled(){
    static const bool state=[](){auto s=std::getenv("DDM_HD");return !s||*s!='0';}();
    return state;
}
}

int ddm_mode(){return active;}
const uint8_t* ddm_hd(const uint8_t* raw,const uint8_t* scaled){
    active=-1;
    if(!enabled()||!raw||!scaled)return scaled;
    auto at=[&](int x,int y){return read(raw,x,y);};
    if(at(0,0)==0x6b6b9c&&at(35,91)==0x737bad){
        unsigned h=2166136261;
        for(int n=0;n<240*160*3;n++)h=(h^raw[n])*16777619u;
        for(int n=0;n<6;n++)if(h==menus[n])active=n;
        if(active>=0)return scaled;
    }
    const bool field=at(2,142)==0xffd631&&at(238,121)==0xffff63&&at(5,151)==0x291000;
    const bool freeDuel=at(2,142)==0x846300&&at(238,121)==0x846300&&at(5,151)==0x4a5a4a;
    const bool dice=at(5,118)==0x734200&&at(234,150)==0x635229;
    bool shop=at(5,118)==0x423931&&at(234,150)==0x4a4239;
    if(!field&&!freeDuel&&!dice&&!shop)return scaled;
    std::memcpy(output.pixels,scaled,sizeof(output.pixels));
    static thread_local Type type;
    if(field)drawFloor(raw);
    int top=field?140:freeDuel?128:dice?127:111;
    auto first=decode(raw,top);
    if(!first.empty()&&type.mask&&type.font){
        int y=top*4-10;
        output.panel(y,64);type.print(first,y,0xffe6af);
        if(!field){
            auto second=decode(raw,top+16);
            if(!second.empty()){
                output.panel(y+64,64);type.print(second,y+64,0xd3f7f5);
            }
        }
    }
    return output.pixels;
}

void ddm_menu(SDL_Renderer* renderer){
    if(active<0)return;
    static SDL_Texture* pages[6]{};
    static SDL_Renderer* owner=nullptr;
    if(owner!=renderer){owner=renderer;for(auto& t:pages)t=nullptr;}
    auto& t=pages[active];
    if(!t){
        auto base=SDL_GetBasePath();
        auto path=std::string(base?base:"")+"Art/Menu"+std::to_string(active)+".bmp";
        SDL_free(base);
        auto bmp=SDL_LoadBMP(path.c_str());
        if(!bmp)return;
        t=SDL_CreateTextureFromSurface(renderer,bmp);
        SDL_FreeSurface(bmp);
        if(!t)return;
        SDL_SetTextureScaleMode(t,SDL_ScaleModeLinear);
        std::fprintf(stderr,"HD menu ready: %d\n",active);
    }
    SDL_RenderCopy(renderer,t,nullptr,nullptr);
}
