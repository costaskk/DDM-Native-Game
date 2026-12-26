#include <cassert>
#include <cstdint>
#include <cstdio>
#include "workshop.h"
#include "runtime_arm.h"
static uint8_t bytes[1<<20];
uint8_t bus_read_u8(uint32_t a){return bytes[a%sizeof(bytes)];}
uint16_t bus_read_u16(uint32_t a){return bus_read_u8(a)+256*bus_read_u8(a+1);}
uint32_t bus_read_u32(uint32_t a){if(a==0x0203dd18)return 0x0203dd20;if(a==0x0801bda4)return 0x02008000;return 0;}
void bus_write_u8(uint32_t a,uint8_t v){bytes[a%sizeof(bytes)]=v;}
void bus_write_u16(uint32_t a,uint16_t v){bus_write_u8(a,v);bus_write_u8(a+1,v>>8);}
void put(int i,int id,int side=0){
    unsigned p=0x03003ac8+52*i;
    bus_write_u8(p+44,203+i);bus_write_u16(0x0203c5f8+2*i,id);bus_write_u8(p+46,side);bus_write_u8(p+47,i);bus_write_u8(0x0203d9bc+16*i+7,20);
}
int roll(int id,int level=4,int pair=0){
    bus_write_u16(0x0203c5f8+60,id);
    bus_write_u16(0x0203dd20+30,233);
    bus_write_u8(0x03006a40,level);
    for(int i=1;i<=2;i++){bus_write_u16(0x0203dd20+30+2*i,4);bus_write_u8(0x03006a40+i,pair);}
    return ddm_roll(pair);
}
int main(){
    put(0,226);put(1,227,1);assert(!roll(228));put(1,227);assert(roll(228)==4);
    assert(roll(228,4,1)==1&&bus_read_u8(0x03006a40)==1&&bus_read_u8(0x03006a42)==1);
    put(0,230);put(1,228);assert(roll(229)==4);
    put(0,204);put(1,205);assert(!roll(230));put(2,206);assert(roll(230)==4);
    put(0,347);put(1,348);put(2,349);assert(roll(350)==4);
    put(0,32);assert(roll(354)==4);
    put(0,290);assert(roll(356,3)==3);put(1,209,1);assert(!roll(356,3));
    for(unsigned i=0;i<7;i++){put(i,4);bus_write_u8(0x02008000+4*(203+i),0x12);bus_write_u8(0x02008000+4*(203+i)+2,2);}
    assert(roll(225)==4);
    put(0,226);put(1,227,1);
    const unsigned s=0x02012000;
    bus_write_u8(s+0x5ca,2);ddm_combat(s,0,1);assert(bus_read_u16(s+0x5cc)==10&&bus_read_u16(s+0x5ce)==10);
    ddm_combat(s,1,0);assert(bus_read_u16(s+0x5cc)==30&&bus_read_u16(s+0x5ce)==30);
    put(0,343);bus_write_u8(0x02008000+4*204+2,0x40);ddm_combat(s,0,1);assert(bus_read_u16(s+0x5cc)==50);
    put(0,340);put(1,32);
    bus_write_u8(0x02008000+4*204+2,4);
    bus_write_u8(0x0203d9bc+11,10);
    ddm_entry(0x03003ac8);assert(bus_read_u8(0x0203d9bc+11)==20);
    put(0,203);put(1,203);
    unsigned p=0x03003ac8;
    ddm_entry(p);
    assert(bus_read_u8(0x0203f400+6*203+1)==0x12);
    bus_write_u8(s+0x5bf,203);bus_write_u16(s+0x57a,1);bus_write_u8(0x0203dd48,2);
    ddm_activate(s);
    assert(bus_read_u8(p+43)==128&&ddm_traits(p,0)==128&&ddm_traits(p+52,0)==0);
    assert(bus_read_u8(s+0x5c6)==1&&bus_read_u8(s+0x5c7)==2);
    ddm_activate(s);assert(ddm_traits(p,0)==128);
    bus_write_u16(s+0x57a,1);ddm_activate(s);
    assert(!bus_read_u8(p+43)&&!ddm_traits(p,0));
    bus_write_u16(s+0x57a,1);bus_write_u8(0x0203dd48,1);ddm_activate(s);
    assert(bus_read_u8(s+0x5c3)==1&&!ddm_traits(p,0));
    put(0,341);ddm_register(203);ddm_entry(p);
    assert(bus_read_u16(0x0203b7f8+406)==0x434c);
    bus_write_u8(0x0203dd4b,3);bus_write_u8(s+0x5c3,0);
    bus_write_u16(s+0x57e,203);bus_write_u16(s+0x57a,12);
    bus_write_u16(0x0203dd58,0x8020);
    bus_write_u8(0x02008000+4*32+2,4);bus_write_u8(0x02008000+4*32+1,0x23);
    bus_write_u8(0x0203d9bc+11,20);bus_write_u8(0x0203d9bc+12,10);
    assert(ddm_summon(s,1)==0x08010e11&&!bus_read_u8(s+0x5c3));
    assert(bus_read_u8(0x0203d9bc+11)==50&&bus_read_u8(0x0203d9bc+12)==30);
    ddm_entry(p);bus_write_u8(0x0203dd4b,2);
    assert(ddm_summon(s,1)==0x08010e11&&bus_read_u8(s+0x5c3)==1);
    assert(bus_read_u8(0x0203d9bc+11)==50);
    puts("13 additional Workshop clauses passed");
}

