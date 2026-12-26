#include "rules.hpp"
#include <cassert>
#include <cstdio>
using namespace ddm;
int main(){
    Field f{};
    auto put=[&](int i,unsigned id,unsigned kind=1,unsigned side=0){f[i]={id,side,2,kind,false,20};};
    auto summon=[&](unsigned id){return dimension(f,0,Roll{Die{id,4},Die{4,2},Die{4,2}},2);};
    put(0,209,0,1);
    assert(summon(211).status==Choice::Failed);
    assert(summon(213).mask==1 && summon(213).match==4);
    assert(dimension(f,0,Roll{Die{192,2},Die{3,2},Die{213,4}},2).mask==5);
    put(0,209);assert(summon(211).mask==1&&summon(212).mask==1);
    put(0,211);put(1,212);assert(summon(210).mask==7);
    put(0,15);put(1,32);assert(summon(284).mask==7);
    f[1].hp=0;assert(!summon(284).replace);
    auto hit=[&](bool guard=true,unsigned power=40){return auras(f,0,1,{power,30,guard});};
    put(0,276);put(1,329,0,1);
    assert(hit().attack==50&&hit().defense==40);
    assert(auras(f,1,0,{50,20,true}).attack==0);
    put(2,243,0,1);assert(hit().defense==40);
    put(0,207);put(1,244,1,1);assert(hit().attack==20);
    put(1,245,0,1);assert(hit().attack==40);
    put(0,348);put(1,347,1,1);put(2,349);
    assert(hit().attack==50&&hit().defense==40&&hit(false).defense==30);
    put(0,358);put(1,31,4,1);assert(hit().defense==0&&hit(false).defense==30);
    put(0,332,4);put(1,134,4,1);put(2,359);put(3,307);put(4,293);put(5,293,0,1);
    assert(hit().attack==70&&hit().defense==50&&hit(true,240).attack==250);
    f[3].hp=0;assert(hit().attack==60);
    assert(auras(f,22,0,{42,30,true}).attack==42);
    put(0,340,0);put(1,32,4);put(2,209,4);put(3,248,4,1);put(4,341,4);put(5,245,4);
    assert(entryAttack(f,0,10)==30 && entryAttack(f,0,240)==250);
    f[1].hp=0;assert(entryAttack(f,0,10)==20&&entryAttack(f,4,10)==10);
    put(0,203,0);
    assert(!flight(f[0],false,1,false).changed);
    assert(!flight(f[0],false,3,true).changed);
    assert(flight(f[0],false,2,false).airborne);
    assert(!flight(f[0],true,2,false).airborne&&flight(f[0],true,2,false).cost==2);
    f={};put(0,341,4);put(1,32,4);
    std::array<Spent,30> dice{{{341,0,4,20,10},{32,0,4,30,20},{32,0,4,30,20},
         {32,1,4,30,20},{243,1,4,60,60},{209,1,4,0,0},{1,0,0,40,30}}};
    auto gain=violet(f,dice);assert(gain.attack==60&&gain.defense==40);
    f[1].hp=0;assert(violet(f,dice).attack==90);
    puts("Standalone dimension, aura and immunity tests passed");
}
