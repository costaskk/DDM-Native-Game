#pragma once
#include <cstdint>
struct SDL_Renderer;
int ddm_mode();
const uint8_t* ddm_hd(const uint8_t* raw,const uint8_t* scaled);
void ddm_menu(SDL_Renderer* renderer);
