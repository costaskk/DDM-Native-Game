#pragma once
#include <algorithm>
#include <array>

// Canonical Workshop numbers throughout. No dependencies on a cartridge, CPU or renderer.
namespace ddm {
struct Unit {
    unsigned id=0, owner=0, level=0, kind=0;
    bool tunnel=false;
    int hp=0;
    bool alive() const { return id && owner<=1 && hp>0; }
    unsigned type() const { return id>=243 && id<=245 ? 5 : kind; }
    bool toon() const { return id==134 || id==274 || id==359 || (id>=332 && id<=336); }
};
using Field=std::array<Unit,22>;
struct Spent {unsigned id=0,owner=0,kind=0,attack=0,defense=0;};
struct Bonus {unsigned attack=0,defense=0;};
// A spent die still on the field is not in the graveyard. Cancel at most
// one spent copy for each living monster, separately for both players.
inline Bonus violet(const Field& f,const std::array<Spent,30>& pool){
    std::array<bool,22> accounted{};
    Bonus gain;
    for(auto die:pool){
        if(!die.id||die.owner>1||die.kind!=4||die.id==209||
           (die.id>=192&&die.id<=202)||(die.id>=243&&die.id<=245))continue;
        bool live=false;
        for(unsigned j=0;j<f.size();j++){
            if(!accounted[j]&&f[j].alive()&&f[j].owner==die.owner&&f[j].id==die.id){
                accounted[j]=live=true;
                break;
            }
        }
        if(!live){gain.attack+=die.attack;gain.defense+=die.defense;}
    }
    return gain;
}
struct Flight {bool changed, airborne;unsigned cost;};
inline Flight flight(const Unit& unit,bool airborne,unsigned moves,bool suppressed){
    if(unit.id!=203 || !unit.alive() || moves<2 || (!airborne && suppressed))
        return {false,airborne,0};
    return {true,!airborne,2};
}
inline unsigned entryAttack(const Field& f,unsigned slot,unsigned base){
    if(slot>=f.size()||!f[slot].alive()||f[slot].id!=340||base>=250)return base;
    unsigned bonus=0;
    for(auto& u:f)if(u.alive() && u.owner==f[slot].owner && u.type()==4 &&
        (u.id<192||u.id>202) && u.id!=209)bonus+=10;
    return std::min(base+bonus,250u);
}
struct Die {unsigned id,crest;};
using Roll=std::array<Die,3>;
struct Choice {
    unsigned match; // Picker level, not the number of crests awarded
    unsigned mask;  // Eligible dice in roll order
    enum Status { Preserve, Failed, Qualified } status;
    bool replace;
};

inline Choice dimension(const Field& field,unsigned owner,const Roll& roll,unsigned pair){
    const Choice unchanged{pair,0,Choice::Preserve,false};
    if(pair>=4 || owner>1)return unchanged;
    bool pyramid=false;
    std::array<bool,364> own{};
    unsigned beasts=0;
    for(const Unit& u:field){
        if(!u.alive())continue;
        if(u.id==209)pyramid=true;
        if(u.owner!=owner)continue;
        if(u.id<own.size())own[u.id]=true;
        if((u.id<192||u.id>202)&&u.id!=209&&u.type()==2&&u.level<=2)++beasts;
    }
    auto single=[&](Die die){
        if(die.crest==3)return die.id==356 && own[290] && !pyramid;
        if(die.crest!=4)return false;
        switch(die.id){
        case 210:return own[211]&&own[212];
        case 211:case 212:return own[209];
        case 213:return pyramid;
        case 225:return beasts>=7;
        case 228:return own[226]&&own[227];
        case 229:return own[230]&&own[228];
        case 230:return own[204]&&own[205]&&own[206];
        case 284:return own[15]&&own[32];
        case 350:return own[347]&&own[348]&&own[349];
        case 354:return own[32];
        default:return false;
        }
    };
    unsigned ordinary=0,special=0,highest=0;
    for(unsigned i=0;i<roll.size();++i){
        auto die=roll[i];
        if(pair && die.crest==pair && (!pyramid || (die.id>=192 && die.id<202)))ordinary|=1u<<i;
        if(single(die)){special|=1u<<i;highest=std::max(highest,die.crest);}
    }
    if(!special && !(pair && pyramid))return unchanged;
    if(!ordinary && !special)return {0,0,Choice::Failed,false};
    return {ordinary?pair:highest,ordinary|special,ordinary?Choice::Preserve:Choice::Qualified,true};
}

struct Battle {unsigned attack,defense;bool guarding;};
inline Battle auras(const Field& field,unsigned source,unsigned target,Battle result){
    if(source>=field.size()||target>=field.size())return result;
    auto& a=field[source];auto& d=field[target];
    if(!a.alive()||!d.alive())return result;
    if(d.id==276&&a.type()==0){result.attack=0;return result;}
    int atk=0,def=0;
    auto present=[&](unsigned id){
        return std::any_of(field.begin(),field.end(),[id](const Unit& u){return u.alive()&&u.id==id;});
    };
    for(auto& u:field){
        if(!u.alive())continue;
        if(u.id==307 && &u!=&a && a.owner==u.owner)atk+=10;
        if(u.id==293){
            if(&u!=&a && a.owner==u.owner && a.type()==4)atk+=10;
            if(&u!=&d && d.owner==u.owner && d.type()==4)def+=10;
        }
        if(u.id==359){if(a.toon())atk+=10;if(d.toon())def+=10;}
        if(d.id==329 && u.owner==d.owner && u.type()==0)def+=10;
    }
    if(a.id==226&&present(227))atk+=10;
    if(a.id==227&&present(226))atk+=20;
    if(d.id==226&&present(227))def+=20;
    if(d.id==227&&present(226))def+=10;
    if(a.id==343&&d.tunnel)atk+=20;
    if(a.id==276&&d.type()==0)atk+=10;
    // The earlier combat stage uses the stored Warrior class for Obelisk.
    if(a.id==207&&d.type()==5&&d.kind==1)atk-=20;
    if(a.id==348&&present(347))atk+=10;
    if(d.id==347&&present(349))def+=10;
    auto capped=[](unsigned n,int delta)->unsigned{
        return n>=250?n:std::clamp(int(n)+delta,0,250);
    };
    result.attack=capped(result.attack,atk);
    if(result.guarding){
        result.defense=capped(result.defense,def);
        if(a.id==358&&(d.type()==1||d.type()==4))result.defense=0;
    }
    return result;
}
}
