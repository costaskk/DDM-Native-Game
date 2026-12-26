#define NOMINMAX
#include "runtime_arm.h"
#include "workshop.h"
#include <windows.h>
#include <cstdlib>
#include <cstdio>
#include <algorithm>
#include <array>
#include <cstring>
namespace {
constexpr unsigned board=0x03003ac8, stats=0x0203d9bc, loaded=0x0203c5f8;
unsigned canonical(unsigned id){
    if(id>=203&&id<=254)id=bus_read_u16(loaded+2*(id-203));
    return id<=363&&id!=202&&id!=255?id:0;
}
unsigned card(unsigned slot){
    if (slot>=22) return 0;
    unsigned p=board+52*slot, id=bus_read_u8(p+44);
    if (!id||id==255||bus_read_u8(p+46)>1||bus_read_u8(p+47)!=slot) return 0;
    return canonical(id);
}
int hp(unsigned slot){return (signed char)bus_read_u8(stats+16*slot+7);}
void grant(unsigned count,unsigned flags,unsigned index){
    if(!bus_read_u8(count+index)) bus_write_u8(count+index,1);
    auto a=flags+index/8;
    // Stock flag bits are MSB first. Workshop flags are LSB first.
    unsigned mask=flags==0x0203e62e?(128u>>(index%8)):(1u<<(index%8));
    bus_write_u8(a,bus_read_u8(a)|mask);
}
struct Live { LONG seq; int attacker,defender; int pieces[22][3]; };
Live* view=nullptr;
int attack=0,defend=0;
}
void ddm_collection(){
    const char* all=std::getenv("DDM_COLLECTION");
    if (!all||*all!='1') return;
    for(unsigned i=1;i<=201;i++) grant(0x0203e564,0x0203e62e,i);
    for(unsigned i=203;i<=254;i++) grant(0x0203e6d0,0x0203e708,i-202);
    for(unsigned i=256;i<=362;i++) grant(i<360?0x0203f1f8:0x0203f270-104,0x0203f260,i-256);
    for(unsigned i=1;i<=102;i++){
        unsigned a=0x0203e62eu + (256+i)/8;
        bus_write_u8(a,bus_read_u8(a)|(128u>>(i%8)));
    }
    std::fprintf(stderr,"Workshop collection granted on new game: 360 dice\n");
}
#include "rules.hpp"
static ddm::Field snapshot(){
    ddm::Field field{};
    const unsigned records=bus_read_u32(0x0801bda4);
    for(unsigned i=0;i<field.size();++i){
        unsigned id=card(i);
        if(!id||hp(i)<=0)continue;
        unsigned p=board+52*i,record=records+4*bus_read_u8(p+44);
        unsigned flags=bus_read_u8(record+2);
        field[i]={id,bus_read_u8(p+46),unsigned(bus_read_u8(record)>>4),flags&15,bool(flags&64),hp(i)};
    }
    return field;
}
// Final four bytes of the proven spare region after the panel table. The
// bit field travels with machine checkpoints and is reset on slot reuse.
static constexpr unsigned wings=0x0203fbfc;
static bool airborne(unsigned slot){return bus_read_u8(wings+slot/8)&(1u<<(slot%8));}
static void setFlight(unsigned slot,bool flying){
    unsigned addr=wings+slot/8,mask=1u<<(slot%8);
    auto old=bus_read_u8(addr);
    bus_write_u8(addr,flying?old|mask:old&~mask);
}
void ddm_register(unsigned raw){
    if(raw<203||raw>254)return;
    if(canonical(raw)==341){
        // Use the existing graveyard animation's prompt and Magic price.
        bus_write_u16(0x0203b7f8+raw*2,0x434c);
        return;
    }
    if(canonical(raw)!=203)return;
    // Let the game's Ability command check and charge two Movement Crests.
    unsigned activated=0x0203f400+6*raw;
    bus_write_u8(activated,1);bus_write_u8(activated+1,0x12);bus_write_u8(activated+2,1);
}
void ddm_entry(unsigned piece){
    if(piece<0x02000000||piece>=0x04000000)return;
    unsigned slot=bus_read_u8(piece+47);
    if(slot>=22||!card(slot)||bus_read_u8(piece+44)!=bus_read_u8(board+52*slot+44))return;
    bus_write_u8(wings+3,card(slot)==341?slot:255);
    if(card(slot)==203){setFlight(slot,false);ddm_register(bus_read_u8(piece+44));}
    if(card(slot)!=340||(bus_read_u8(piece+43)&5))return;
    const unsigned addr=stats+slot*16+11;
    bus_write_u8(addr,ddm::entryAttack(snapshot(),slot,bus_read_u8(addr)));
}
unsigned ddm_summon(unsigned state,unsigned handler){
    unsigned raw=bus_read_u16(state+0x57e);
    if(raw<203||raw>254||canonical(raw)!=341||bus_read_u16(state+0x57a)!=12)return handler;
    constexpr unsigned finish=0x08010e11;
    unsigned slot=bus_read_u8(wings+3),owner=bus_read_u8(state+0x5a5);
    auto field=snapshot();
    if(slot>=field.size()||field[slot].id!=341||!field[slot].alive()||
       field[slot].owner!=owner||bus_read_u8(0x0203dd4b+owner*56)<3){
        bus_write_u8(state+0x5c3,1);
        return finish;
    }
    std::array<ddm::Spent,30> pool{};
    auto records=bus_read_u32(0x0801bda4);
    for(unsigned n=0;n<pool.size();++n){
        unsigned side=n/15,token=bus_read_u16(0x0203dd20+56*side+2*(n%15));
        unsigned runtimeId=token&0xfff;
        if(!(token&0x8000)||!runtimeId||runtimeId>=255)continue;
        unsigned at=records+4*runtimeId,packed=bus_read_u8(at+1);
        pool[n]={canonical(runtimeId),side,bus_read_u8(at+2)&15u,(packed&15)*10,(packed>>4)*10};
    }
    auto bonus=ddm::violet(field,pool);
    unsigned base=stats+slot*16;
    bus_write_u8(base+11,std::min(250u,bus_read_u8(base+11)+bonus.attack));
    bus_write_u8(base+12,std::min(250u,bus_read_u8(base+12)+bonus.defense));
    bus_write_u8(wings+3,255);
    return finish;
}
unsigned ddm_traits(unsigned piece,unsigned traits){
    if(piece<board||piece>=board+52*22||(piece-board)%52)return traits;
    unsigned slot=(piece-board)/52;
    return card(slot)==203&&airborne(slot)?traits|0x80:traits;
}
void ddm_activate(unsigned state){
    unsigned slot=bus_read_u8(state+0x5a7);
    if(card(slot)!=203||bus_read_u16(state+0x57a)!=1||
       bus_read_u8(state+0x5bf)!=bus_read_u8(board+52*slot+44))return;
    auto field=snapshot();
    unsigned owner=bus_read_u8(state+0x5a5);
    bool blocked=std::any_of(field.begin(),field.end(),[](auto& u){return u.alive()&&u.id==6;});
    auto action=ddm::flight(field[slot],airborne(slot),bus_read_u8(0x0203dd48+56*field[slot].owner),blocked);
    // Slot zero finishes immediately. The normal commit path (08012974)
    // debits the active pool exactly once. Failure cancels that debit.
    bus_write_u16(state+0x57a,0);
    if(owner!=field[slot].owner||!action.changed){
        bus_write_u8(state+0x5c3,1);return;
    }
    setFlight(slot,action.airborne);
    bus_write_u8(state+0x5c6,1);bus_write_u8(state+0x5c7,action.cost);
    unsigned at=board+52*slot+43;
    bus_write_u8(at,(bus_read_u8(at)&0x7f)|(action.airborne?128:0));
}
unsigned ddm_roll(unsigned level){
    const unsigned pool=bus_read_u32(0x0203dd18),candidates=0x03006a40;
    if(level>=4||(pool!=0x0203dd20 && pool!=0x0203dd58))return level;
    ddm::Roll roll{};
    for(unsigned i=0;i<roll.size();++i){
        unsigned raw=bus_read_u16(pool+30+2*i);
        roll[i]={raw<255?canonical(raw):0,bus_read_u8(candidates+i)};
    }
    auto choice=ddm::dimension(snapshot(),pool==0x0203dd58,roll,level);
    if(choice.replace)for(unsigned i=0;i<roll.size();++i)
        bus_write_u8(candidates+i,choice.mask&(1u<<i)?choice.match:0);
    if(choice.status!=ddm::Choice::Preserve)
        bus_write_u8(0x030038f6,choice.status==ddm::Choice::Qualified?2:0);
    return choice.match;
}
void ddm_combat(unsigned state,unsigned attacker,unsigned defender){
    attack=card(attacker);defend=card(defender);
    if(!attack||!defend)return;
    ddm::Battle before{bus_read_u16(state+0x5cc),bus_read_u16(state+0x5ce),bus_read_u8(state+0x5ca)==2};
    auto after=ddm::auras(snapshot(),attacker,defender,before);
    if(after.attack!=before.attack)bus_write_u16(state+0x5cc,after.attack);
    if(after.defense!=before.defense)bus_write_u16(state+0x5ce,after.defense);
}
void ddm_frame(unsigned long long frame){
    static bool init=false;
    if(!init){
        init=true;
        const char* channel=std::getenv("DDM_LIVE");
        if(channel){
            HANDLE h=OpenFileMappingA(FILE_MAP_WRITE,FALSE,channel);
            if(h){view=(Live*)MapViewOfFile(h,FILE_MAP_WRITE,0,0,sizeof(Live));CloseHandle(h);}
        }
    }
    if(!view||frame%4) return;
    Live now={};
    for(unsigned i=0;i<22;i++){
        unsigned id=card(i);
        if(id&&hp(i)>0&&hp(i)<=120&&hp(i)%10==0){
            now.pieces[i][0]=id;now.pieces[i][1]=hp(i);now.pieces[i][2]=bus_read_u8(board+52*i+46);
        }
    }
    now.attacker=attack;now.defender=defend;
    InterlockedIncrement(&view->seq);
    std::memcpy(&view->attacker,&now.attacker,sizeof(Live)-sizeof(LONG));
    InterlockedIncrement(&view->seq);
    attack=defend=0;
}

