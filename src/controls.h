#pragma once
#include <SDL.h>
#include "hd.h"
#include <algorithm>
#include <cmath>
#include <cstdlib>
#include <cstdio>

inline unsigned ddm_stick(int x,int y){
    if(std::max(std::abs(x),std::abs(y))<14500)return 0;
    if(std::abs(x)>std::abs(y))return x>0?16:32;
    return y>0?128:64;
}
inline void ddm_present(SDL_Renderer* renderer,SDL_GameController* pad){
    ddm_menu(renderer);
    const auto* keys=SDL_GetKeyboardState(nullptr);
    if(!keys[SDL_SCANCODE_H] && !(pad && SDL_GameControllerGetButton(pad,SDL_CONTROLLER_BUTTON_Y)) && !std::getenv("DDM_TEST_GUIDE"))return;
    static SDL_Texture* texture=nullptr;
    static SDL_Renderer* owner=nullptr;
    if(!texture||owner!=renderer){
        auto path=SDL_GetBasePath();
        auto pixels=SDL_LoadBMP((std::string(path?path:"")+"Guide.bmp").c_str());
        SDL_free(path);
        if(!pixels)return;
        texture=SDL_CreateTextureFromSurface(renderer,pixels);owner=renderer;SDL_FreeSurface(pixels);
        if(!texture)return;
        SDL_SetTextureScaleMode(texture,SDL_ScaleModeLinear);
        std::fprintf(stderr,"Controller guide ready\n");
    }
    int w,h;SDL_GetRendererOutputSize(renderer,&w,&h);
    SDL_Rect old;SDL_RenderGetViewport(renderer,&old);
    float sx,sy;SDL_RenderGetScale(renderer,&sx,&sy);
    SDL_RenderSetScale(renderer,1,1);SDL_RenderSetViewport(renderer,nullptr);
    int rw=std::min(w-16,(h-16)*1280/760),rh=rw*760/1280;
    SDL_Rect dest={(w-rw)/2,(h-rh)/2,rw,rh};
    SDL_RenderCopy(renderer,texture,nullptr,&dest);
    SDL_RenderSetScale(renderer,sx,sy);SDL_RenderSetViewport(renderer,&old);
}
