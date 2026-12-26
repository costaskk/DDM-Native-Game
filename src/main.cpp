#define NOMINMAX
#include "runtime.h"
#include "multiplayer_launch.h"
#include "hq2x_filter.h"
#include "workshop.h"
#include <cstdlib>
#include "runtime_arm.h"
#include <windows.h>
#ifdef DDM_RECORD_BANK
#include "record_bank.h"
#endif
int main(int argc, char** argv) {
    SetProcessDPIAware();
    gbarecomp::RunOptions opts;
    opts.builtin_game_name = "Dungeon Dice Monsters | Workshop";
    opts.builtin_rom_sha1 = "29a424005b2d41b4889fbede9c4012af4f47df92";
    opts.freely_resizable_window=true;
    opts.diagnostic_replay_default=false;
    opts.high_resolution_affine_provider=[](int bg,int y){return (bg==2 || bg==3) && y>=0 && y<160;};
    opts.show_fps_by_default=std::getenv("DDM_FPS")!=nullptr;
    opts.expose_assist_tools=true;
    opts.extended_view_frame=[](const gbarecomp::ExtendedViewFrameInfo* f){ddm_frame(f->frame_count);
#ifdef DDM_RECORD_BANK
        record_bank(f->frame_count);
#endif
    };
    const char* preset=std::getenv("DDM_PRESET");
    gbarecomp::set_hqx_scale(preset?std::atoi(preset):4);
    std::vector<std::string> args(argv,argv+argc);
    opts.netplay=gbarecomp::make_gba_netplay_launch("AYDE.Workshop", DDM_BUILD_ID,
        "7b26fc3624f1075f4beb1d98971024bbf5c5f46a852dfa981da430efeef99102");
    try {
        gbarecomp::parse_gba_netplay_arguments(args,*opts.netplay);
        std::vector<char*> av;
        for(auto& s:args) av.push_back(s.data());
        av.push_back(nullptr);
        return gbarecomp::run_game((int)args.size(), av.data(), opts);
    }catch(const std::exception& e){std::fprintf(stderr,"%s\n",e.what());return 2;}
}
