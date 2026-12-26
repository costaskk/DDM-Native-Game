#define SDL_MAIN_HANDLED
#include "hd.h"
#include "hq2x_filter.h"
#include <SDL.h>
#include <cassert>
#include <cstdio>
#include <cstring>
#include <string>
int main(int argc,char** argv){
    gbarecomp::Hq2xFilter filter;
    static uint8_t bytes[240*160*3];
    for(int i=1;i<argc;++i){
        auto file=fopen(argv[i],"rb");assert(file);
        assert(fread(bytes,1,sizeof(bytes),file)==sizeof(bytes));fclose(file);
        const auto* scaled=filter.apply(bytes,240,160,4);
        assert(scaled);
        auto result=ddm_hd(bytes,scaled);
        printf("%s %d %d\n",argv[i],ddm_mode(),memcmp(result,scaled,960*640*3));
        auto surface=SDL_CreateRGBSurfaceWithFormatFrom((void*)result,960,640,24,960*3,SDL_PIXELFORMAT_RGB24);
        assert(surface);
        SDL_SaveBMP(surface,(std::string(argv[i])+".bmp").c_str());
        SDL_FreeSurface(surface);
    }
}
