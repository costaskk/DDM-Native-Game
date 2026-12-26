// Offline-only build option. Run from lab/audio with a private copy of the test save.
#include "runtime_bus_bridge.h"
#include "gba_bus.h"
#include <cstdio>
static void record_bank(unsigned long long frame) {
    if(!getenv("DDM_RENDER_BANK"))return;
    auto bus=gbarecomp::active_bus();
    if(!bus)return;
    const auto& audio=bus->audio();
    static FILE* raw=fopen("driver.pcm","wb");
    static FILE* log=fopen("driver.csv","w");
    static uint64_t cursor=0;
    static unsigned long long prior=~0ull;
    if(!raw||!log||frame==prior)return;
    prior=frame;
    auto head=audio.samples_generated();
    auto request=bus_read_u16(0x03000b56);
    fprintf(log,"%llu,%llu,%d,%u\n",frame,(unsigned long long)head,request,audio.sample_rate());
    if(const char* schedule=getenv("DDM_RENDER_BANK")){
        static FILE* songs=fopen(schedule,"r");
        static int f=-1,id=0;
        if(songs&&f<0&&fscanf(songs,"%d%d",&f,&id)!=2)f=0x7fffffff;
        if(songs&&frame>=unsigned(f)){
            if(id>=1000){
                bus_write_u16(0x03000b58,id-1000);
                bus_write_u8(0x03000b63,16);
            }else{
                bus_write_u16(0x03000b56,id);
                bus_write_u8(0x03000b60,0);
            }
            f=-1;
        }
    }
    gba::GbaAudio::CapSample buf[2048];
    int16_t pcm[2048];
    while(cursor<head){
        uint64_t first;
        auto n=audio.query_capture(cursor,std::min<uint64_t>(head-cursor,2048),buf,first);
        if(n==0||first!=cursor)std::abort();
        for(size_t j=0;j<n;j++)pcm[j]=buf[j].mixed;
        fwrite(pcm,2,n,raw);
        cursor+=n;
    }
}
