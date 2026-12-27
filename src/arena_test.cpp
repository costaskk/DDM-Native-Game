#include "dungeon.hpp"
#include <cassert>
#include <cstdio>
using namespace arena;
namespace {
int deck[30];
struct Fixture : Game {
    Fixture(int id, int side = 0) : Game(1234, deck) {
        phase = Commands;
        active = actor = side;
        path.fill(1);
        for (auto &t : team)
            t.bank.fill(10);
        assert(put(side, id, 123) == 0);
    }
    int find(Verb v, int who = -2, int to = -2, int aux = -2) {
        for (int i = 0; i < int(menu.size()); i++) {
            auto &m = menu[i];
            if (m.verb == v && (who == -2 || m.who == who) && (to == -2 || m.to == to) &&
                (aux == -2 || m.aux == aux))
                return i;
        }
        return -1;
    }
    void use(Verb v, int who = -2, int to = -2, int aux = -2) {
        options();
        int i = find(v, who, to, aux);
        if (i < 0) {
            std::fprintf(stderr, "Missing action %d for #%d phase %d\n", v, unit[0].id, phase);
            std::abort();
        }
        assert(step(i));
    }
};
} // namespace
int main() {
    std::fill_n(deck, 30, 2);
    vector<Face> patch{{N / 2, 1, 2, 3}};
    std::set<Net> nets;
    grow(patch, nets);
    assert(nets.size() == 64);
    for (auto &net : placements()) {
        assert(std::set<int>(net.begin(), net.end()).size() == 6);
        for (int p : net)
            assert(p >= 0 && p < N);
    }
    Game start(123, deck);
    assert(start.menu.size() == 455);
    {
        auto before=start.rng;
        vector<int> odds(455*6);
        start.rollOdds(odds.data());
        assert(start.rng==before && start.phase==Roll);
        int stars=0,totals[5]{};
        for(int f:card(2).faces){
            if(f/10==Summon)stars++;else totals[f/10]+=f%10;
        }
        for(int j=0;j<455;j++){
            for(int k=0;k<5;k++)assert(odds[6*j+k]==3*totals[k]);
            assert(odds[6*j+5]==stars*stars*(18-2*stars));
        }
        start.path.fill(1);
        start.rollOdds(odds.data());
        assert(!odds[5]);
        start.path.fill(0);start.path[home(0)]=1;start.path[home(1)]=2;
    }
    assert(!start.step(-1) && !start.step(455));
    for (int s : {0, 1}) {
        int e = 1 - s;
        {
            Fixture f(373,s);
            f.team[s].deck[0]=371;f.team[s].deck[1]=376;f.team[s].deck[2]=376;
            f.team[s].cyberHand=1;bool hand=false,mixed=false;
            for(int j=0;j<600&&!(hand&&mixed);++j){
                f.roll(7);
                if(f.faces[0]==53&&f.faces[1]==52){assert((f.eligible&3)==3);mixed=true;}
                if(f.faces[1]==52&&f.faces[2]==52){assert(f.eligible&16);hand=true;}
            }
            assert(hand&&mixed);
            f.path.fill(0);f.path[home(s)]=s+1;f.path[123]=s+1;f.phase=Pick;f.eligible=16;
            f.use(Select,-1,-1,-1);f.use(Unfold);
            assert(f.count(371,s)==1&&f.team[s].cyberHand==1);
        }
        {
            Fixture f(371,s);
            assert(f.summonLevel(s,371)==3);
            f.enter(0);assert(f.team[s].cyberHand==1);
            f.put(s,371,124);f.put(s,371,122);
            f.use(Extra,0,1);assert(f.unit[0].id==400&&f.unit[0].t.limit==2);
            f.use(Extra,0,2);assert(f.unit[0].id==372&&f.team[s].bank[Magic]==4);
            f.destroyPiece(0);f.use(Protect);assert(f.unit[0].id==400&&f.team[s].bank[Trap]==5);
        }
        for(int id:{372,383})for(int answer:{0,1,2}){
            Fixture f(376,s);f.unit[0].t.anti=true;f.put(e,id,124);f.unit[1].hp=10;
            if(!answer)f.team[e].bank[Trap]=0;
            f.use(Strike,0,1);f.use(Take);
            if(answer){assert(f.actor==e);f.use(answer==1?Keep:Commit);}
            if(answer<2)assert(!f.unit[1].alive()&&f.unit[0].alive());
            else if(id==372)assert(f.unit[1].id==400&&f.team[e].bank[Trap]==5);
            else assert(f.warp[124]&&!f.unit[0].alive()&&!f.unit[1].alive());
        }
        {
            Fixture f(373,s);assert(f.count(1,s)==1);
            f.warp[123]=f.warp[130]=true;f.options();
            bool linked=false;
            for(auto &m:f.menu)if(m.verb==Walk&&m.pos==130&&m.price==1)linked=true;
            assert(linked);
        }
        {
            Fixture f(391,s);f.unit[0].hp=10;f.put(e,192,124);f.itemStep(0,1,124);
            assert(f.unit[0].hp==10);
        }
        {
            Fixture f(374,s);
            for(int j=0;j<3;j++){f.team[s].deck[j]=371;f.team[s].state[j]=2;}
            assert(f.summonLevel(s,374)==3);
            f.use(Extra,0);assert(f.unit[0].gearShield);
        }
        {
            Fixture f(375,s);f.put(s,376,122);f.destroyPiece(1);assert(f.unit[1].alive());
            f.put(e,371,124);f.use(Strike,0,2);f.use(Take);f.use(Prompt);
            assert(f.count(401,s)==1&&f.team[s].bank[Trap]==6);
        }
        {
            Fixture f(377,s);int d=s?-1:1;
            f.put(e,374,123+4*d);f.unit[1].hp=60;f.use(Extra,0);f.use(Take);
            assert(f.unit[0].p==123+3*d&&f.unit[1].hp==30);
            Fixture wall(377,s);wall.path[123+d]=0;wall.use(Extra,0);
            assert(wall.unit[0].hp==10&&wall.count(367)==1);
        }
        {
            Fixture f(380,s);f.put(e,371,124);f.unit[1].hp=10;f.use(Strike,0,1);f.use(Take);f.use(Prompt);
            assert(f.unit[0].maxHp()==40);
        }
        {
            Fixture f(382,s);f.unit[0].hp=10;f.put(e,371,124);
            f.use(Strike,0,1);f.use(Take);f.use(Prompt);f.use(Prompt);
            assert(f.unit[0].hp==30&&f.team[s].bank[Magic]==9);
        }
        {
            Fixture f(385,s);f.unit[0].die=0;f.use(Extra,0);
            assert(f.warp[123]&&f.team[s].state[0]==3);f.use(End);f.use(Prompt);
            assert(f.count(385,s)==1&&f.team[s].state[0]==1&&f.team[s].bank[Magic]==5);
        }
        for(int id:{389,391}){
            Fixture f(id,s);f.phase=Pick;f.eligible=1;f.rolled[0]=0;f.team[s].deck[0]=id;
            f.options();assert(f.find(Extra,0,-1,-77)<0);
            f.path.fill(0);f.path[home(s)]=s+1;f.path[123]=s+1;
            f.use(Extra,0,-1,-77);
            assert(f.unit[0].id==id+1&&f.summoned&&f.team[s].state[0]==0);
        }
        {
            Fixture f(392,s);assert(f.spellMuted(128)&&!f.spellMuted(129));
            f.put(e,192,124);f.kill(1);f.use(Prompt);assert(f.unit[0].id==393);
            f.put(s,371,122);f.put(s,371,121);f.options();
            assert(f.find(Extra,1,2)<0&&f.spellMuted(129));
        }
        for(int id:{394,398})for(bool stop:{false,true}){
            Fixture f(386,s);f.put(e,id,124);f.use(Extra,0,1);assert(f.actor==e);
            f.use(stop?StopTarget:AllowTarget);
            assert((f.unit[1].p==124)==stop&&f.team[e].bank[Trap]==(stop?7:10)&&f.team[s].bank[Trap]==5);
        }

        {
            Fixture f(221, s);
            f.team[s].deck[0] = 128;
            f.team[s].state[0] = 2;
            f.put(s, 224, 122);
            f.put(s, 368, 124);
            f.use(Extra,1,-1);
            assert(f.team[s].bank[Trap]==6);
            f.kill(2);
            assert(f.unit[2].alive());
            f.enter(0);
            f.use(Prompt);
            assert(f.unit[2].id == 128 && f.unit[2].alive() && f.unit[2].p == 124);
            assert(f.team[s].bank[Trap] == 3 && f.team[s].state[0] == 1);
        }
        {
            Fixture f(235, s);
            f.unit[0].t.anti = true;
            f.team[e].deck[1] = 233;
            f.put(e, 233, 124, 1);
            f.use(Strike, 0, 1);
            f.use(Take);
            assert(f.actor == s && f.find(Commit) >= 0);
            auto pass = f;
            f.use(Commit);
            assert(f.unit[1].hp == card(233).hp && f.unit[1].noStrike && f.unit[1].side == s);
            assert(f.team[e].state[1] == 1 && f.team[s].bank[Magic] == 3 && !f.unit[0].silence);
            f.kill(1);
            assert(f.team[e].state[1] == 2);
            pass.use(Keep);
            assert(!pass.unit[0].silence && pass.actor==e);
            pass.use(Prompt);
            assert(!pass.unit[1].alive() && pass.team[s].bank[Magic] == 10 && pass.unit[0].silence && pass.team[e].bank[Trap]==6);
        }
        {
            Fixture f(269,s);
            f.put(e,82,124);
            auto pass=f;
            f.use(Strike,0,1,5);
            assert(f.find(Guard)<0);
            f.use(Take);
            pass.use(Strike,0,1);
            pass.use(Guard);
            assert(f.team[s].bank[Attack]==7 && !f.unit[1].alive() && f.team[e].bank[Defense]==10);
            assert(pass.team[s].bank[Attack]==9 && pass.unit[1].hp==10);
        }
        {
            Fixture f(279,s);
            f.unit[0].p=home(e)+(s?1:-1);
            f.team[s].deck[2]=246;
            f.team[s].state[2]=2;
            f.use(Strike,0,-1);
            f.use(Take);
            assert(f.phase==Commands && f.team[e].hearts==2);
            f.use(End);
            assert(f.actor==s && f.phase==Trigger);
            auto pass=f;
            pass.use(Decline);
            f.use(Prompt);
            assert(f.active==e && f.unit[0].id==246 && pass.unit[0].id==279 && pass.active==e);
        }
        {
            Fixture f(269,s);
            f.put(e,308,124);
            f.use(Strike,0,1);
            f.use(React,0,1,15*512+123);
            assert(f.unit[0].p==122 && f.unit[1].p==124 && f.team[e].bank[Trap]==4);
        }
        for(int id : {246,288,314}){
            Fixture f(298,s);
            f.team[s].deck[3]=id;
            f.team[s].state[3]=2;
            f.selected=7; f.faces={51,52,1};
            f.options();assert(f.find(Extra,-1,-1,3)<0);
            f.faces={51,51,1};f.options();
            if(id==314){
                auto missing=f;
                missing.unit[0].hp=0;
                missing.options();assert(missing.find(Extra,-1,-1,3)<0);
            }
            f.use(Extra,-1,-1,3);
            assert(f.team[s].count==1 && f.summoned && f.unit[1].id==id && f.team[s].bank[Magic]==7);
        }
        {
            Fixture f(266,s);
            f.selected=7; f.offer(266,s,-1,-1);
            f.use(Prompt);
            assert(f.skipCrests && f.redo);
            f.gain(s,Magic,3);f.gain(e,Magic,1);
            assert(f.team[s].bank[Magic]==10 && f.team[e].bank[Magic]==11);
            f.finishTurn();f.gain(s,Magic,1);assert(f.team[s].bank[Magic]==11);
            Fixture g(275,s);
            for(unsigned seed=1;seed<500;seed++){
                g.rng=seed;g.roll(7);
                if(g.eligible)break;
                g.notices={};
            }
            assert(g.eligible);g.use(Prompt);
            assert(!g.skipCrests && g.redo && g.notices.empty());
        }
        {
            Fixture f(188,s);
            f.put(e,82,124);
            f.put(e,193,122);
            f.use(Extra,0);
            assert(!f.canHit(1,0) && !f.allowed(1,0) && f.team[s].bank[Trap]==8);
            for(auto &a:f.menu)assert(a.verb!=Walk || a.pos!=122);
            f.finishTurn();f.options();assert(f.canHit(1,0));
            f.use(Prompt);
            assert(!f.canHit(1,0) && f.team[s].bank[Trap]==6);
            f.finishTurn();assert(f.canHit(1,0));
        }
        {
            Fixture f(318,s);
            for(int j=0;j<6;j++)f.put(s,370,142+j);
            f.unit[1].atk=40;f.unit[1].t.zeroDef=true;
            assert(f.power(1,true)==0 && f.power(1,false)==10);
            f.team[s].deck[3]=191;f.startEffects();f.use(Prompt);
            assert(f.count(370)==1 && f.summoned && f.count(191,s)==1);
        }
        {
            Fixture f(295,s);
            f.team[s].deck[3]=1;
            f.team[s].deck[4]=357; f.team[s].state[4]=2;
            f.path.fill(0); f.path[123]=s+1;
            f.path[home(0)]=1;f.path[home(1)]=2;
            f.phase=Roll;f.startEffects();f.use(Prompt);
            assert(f.hyperRoll && !f.unit[0].alive() && f.team[s].bank[Magic]==5);
            f.roll(7);f.options();
            assert(f.find(Select,-2,-2,4)<0);
            f.use(Select,-2,-2,3);f.use(Unfold);
            int i=0;
            assert(f.unit[i].id==1 && f.power(i,true)==card(1).atk+20 && f.team[s].count==1);
            f.hurt(i,100,true);assert(f.unit[i].alive());
            auto g=f;g.kill(i);assert(!g.unit[i].alive());
            f.finishTurn();f.finishTurn();assert(f.power(i,true)==card(1).atk+20);
            f.finishTurn();assert(f.power(i,true)==card(1).atk);
            f.hurt(i,100,true);assert(!f.unit[i].alive());
        }
        {
            Fixture f(209,s);
            f.put(s,209,124);f.team[s].bank[Magic]=2;
            f.active=e;f.finishTurn();f.use(Prompt);
            assert(f.count(209,s)==1 && f.team[s].bank[Magic]==0 && f.phase==Roll);
            Fixture g(209,s);g.active=e;g.finishTurn();g.use(Decline);
            assert(!g.count(209) && g.team[s].bank[Magic]==10);
        }
        {
            Fixture f(283,s); f.put(e,1,124); f.active=f.actor=e;
            f.startEffects();f.use(Decline);f.use(End);f.use(Prompt);
            assert(f.unit[0].usedOnce && f.unit[1].hp==card(1).hp-10);
        }
        {
            Fixture f(330,s); f.put(e,2,125); f.options();
            assert(f.find(Strike,0,1)>=0);
            f.unit[0].silence=f.turn+1; f.options();assert(f.find(Strike,0,1)<0);
            f.unit[1].p=124;f.options();
            assert(f.find(Strike,0,1)>=0 && f.find(Strike,0,1,3)<0);
            Fixture g(328,s);g.put(e,276,124);g.put(e,258,125);g.put(e,204,126);
            g.put(e,206,127);g.put(e,205,128);g.options();
            assert(g.power(3,false)==card(204).def+10 && g.unit[5].partner);
            g.use(Extra,0);
            assert(g.live(1)&&g.live(2)&&!g.live(3)&&!g.unit[5].partner);
            assert(g.power(3,false)==card(204).def);
            g.finishTurn();g.options();assert(g.live(3)&&g.unit[5].partner);
        }
        // Costs from the Workshop prints. An unaffordable reaction must
        // never block the next phase or debit the opponent.
        for(int id : {253,317}){
            Fixture f(id,s); f.put(e,82,124); f.put(e,82,125);
            int price=id==253?5:9;
            f.team[s].bank[Magic]=price-1;
            f.enter(0); f.options(); assert(f.find(Prompt)<0);
            f.team[s].bank[Magic]=price;
            f.enter(0);f.use(Prompt);
            assert(f.team[s].bank[Magic]==0);
            if(id==317)assert(!f.unit[1].alive() && !f.unit[2].alive() && f.unit[0].frozen>f.turn);
            else assert(f.unit[1].silence==f.turn+3);
        }
        for(int id : {273,301,285,288,277,306}){
            Fixture f(id,s);f.put(e,82,124);
            f.team[s].deck[1]=id==273?272:246;f.team[s].state[1]=2;
            auto currency=id==285?Magic:id==306?Defense:Trap;
            int price=id==277?6:id==285||id==288?3:id==306?2:4;
            f.kill(0);
            auto low=f; low.team[s].bank[currency]=price-1;low.options();
            assert(low.find(Prompt)<0);
            f.use(Prompt);
            assert(f.team[s].bank[currency]==10-price+(id==285));
        }
        for(int id : {303,313,319,324}){
            Fixture f(id,s);f.put(s,82,124);
            f.unit[0].shieldUntil=f.unit[1].shieldUntil=f.turn+1;
            f.team[s].deck[1]=id==313?245:246;f.team[s].state[1]=2;
            int price=id==303?4:id==319?8:5;
            f.team[s].bank[Magic]=price-1; f.options();assert(f.find(Extra,0,-2,1)<0);
            f.team[s].bank[Magic]=price; f.use(Extra,0,-2,1);
            assert(f.team[s].state[1]==1 && !f.team[s].bank[Magic]);
        }
        {
            Fixture f(245,s);f.put(e,327,124);
            f.unit[1].hp=100;
            f.use(Strike,0,1); f.use(React);
            assert(f.team[e].bank[Trap]==5 && f.find(Guard)>=0 && f.find(React)<0);
            f.use(Take);assert(f.unit[1].hp==70);
        }
        {
            Fixture f(357,s); f.put(e,82,124,3);
            f.team[e].deck[3]=82;f.unit[0].atk=80;
            f.use(Strike,0,1); f.use(Take); f.use(Prompt);
            assert(f.unit[1].tribe()==3 && f.field()[1].kind==3 && f.unit[1].zombie && f.unit[1].side==s && f.team[e].state[3]==1 && f.team[s].bank[Trap]==7);
            f.kill(1); assert(f.team[e].state[3]==2);
        }
        {
            Fixture f(305,s);f.enter(0);f.use(Prompt);
            assert(!f.unit[0].charged);f.use(Extra,0);
            assert(f.unit[0].charged && f.team[s].bank[Trap]==8);
            f.finishTurn();assert(!f.unit[0].charged);
        }
        {
            Fixture f(302,s);f.phase=Roll;f.startEffects(); f.use(Prompt);
            assert(f.specialRoll && !f.unit[0].alive() && f.team[s].bank[Magic]==4);
        }
        // An indirect hit waits for an explicit defender decision. Retrying
        // the menu must never spend crests, apply the hit or lose a callback.
        {
            Fixture f(244,s); f.put(e,82,124); f.put(e,214,125);
            f.enter(0); f.use(Prompt);
            assert(f.actor==e && f.unit[1].hp==20 && f.find(Protect,2,1)>=0);
            auto pass=f;
            f.use(Protect,2,1);
            assert(f.team[e].bank[Magic]==4 && !f.unit[2].alive() && f.unit[1].hp==20 && f.actor==s);
            pass.use(AcceptLoss);pass.use(AcceptLoss);
            assert(pass.team[e].bank[Magic]==10 && pass.unit[1].hp==10 && !pass.unit[2].alive());
        }
        {
            Fixture f(82,s);f.put(e,82,124);f.put(e,31,125);
            f.team[e].bank[Trap]=0;
            f.use(Strike,0,1);f.use(React,0,1,4*512+3);
            assert(f.team[e].bank[Defense]==8 && f.unit[1].hp==10);
        }
        for(int guard:{31,271,335}){
            Fixture f(82,s); f.put(s,guard,122); f.put(e,193,124);
            f.itemStep(0,2,124);f.use(Protect,1,0);
            assert(f.team[s].bank[guard==31?Defense:Trap]==(guard==31?8:7) && f.unit[0].hp==10 && f.unit[0].p==124);
        }
        {
            Fixture f(245,s); f.put(e,82,124); f.put(e,321,125);
            f.use(Extra,0,1);
            assert(f.team[s].bank[Magic]==5 && f.find(Protect,2,1)>=0);
            auto pass=f;f.use(Protect,2,1);pass.use(AcceptLoss);
            assert(f.unit[1].alive() && !f.unit[2].alive() && f.team[e].bank[Trap]==6 && f.team[s].bank[Magic]==5);
            assert(!pass.unit[1].alive() && pass.team[s].bank[Magic]==5+card(82).level);
        }
        for(int guard:{214,321}){
            Fixture f(213,s); f.put(e,209,124);f.put(e,guard,122);
            f.team[e].hearts=1;f.enter(0);
            f.options(); assert(f.actor==e && f.find(Protect,2,-1)>=0);
            auto pass=f;
            f.use(Protect,2,-1);pass.use(AcceptLoss);
            assert(f.team[e].hearts==1 && pass.winner==s && f.winner<0);
        }
        {
            Fixture f(82,s);f.put(s,214,124);
            f.effectDamage(0,10);f.sacrifice(0);
            f.put(s,82,123);f.options();
            assert(f.find(Protect)<0 && f.unit[0].hp==20);
            f.team[s].bank[Magic]=5; f.effectDamage(0,10);f.options();
            assert(f.find(Protect)<0 && f.unit[0].hp==10);
        }
        // Every collectible must have a valid piece, face set, and safe command menu.
        int checked = 0;
        for (auto &d : catalog) {
            if ((d.id >= 363 && d.id <= 370)||d.id>=400)
                continue;
            checked++;
            Fixture f(d.id, s);
            f.put(e, 14, 124);
            f.put(s, 57, 122);
            f.team[s].state[14] = 2;
            f.team[s].bank.fill(15);
            f.enter(0);
            f.options();
            assert(!f.menu.empty() && f.unit[0].alive());
            for (int face : d.faces)
                assert(face >= 1 && face <= 54 && face % 10 >= 1);
            for (int k = 0; k < int(f.menu.size()); k++) {
                if (f.menu[k].verb == Walk || f.menu[k].verb == End)
                    continue;
                auto g = f;
                assert(g.step(k));
                assert(!g.menu.empty() || g.winner >= 0);
            }
        }
        assert(checked == 389);
        {
            Fixture f(376,s);f.put(e,14,124);f.options();int k=f.find(Strike,0,1);assert(k>=0&&f.menu[k].price==3);
            Fixture g(378,s);g.put(s,1,122);g.put(s,373,124);
            assert(g.power(1,true)==card(1).atk+10);g.use(Extra,0);assert(g.unit[0].id==133&&!g.unit[1].alive()&&!g.unit[2].alive());
            Fixture h(390,s);h.put(e,14,130);h.options();k=h.find(Strike,0,1);assert(k>=0&&h.menu[k].price==5);
            Fixture m(394,s);m.put(s,395,124);m.unit[1].hp=10;m.use(Extra,0);assert(m.unit[1].hp==20);
        }
        {
            assert(card(82).hp == 20 && card(128).hp == 20 && card(128).trait == 2);
            Fixture f(191, s);
            assert(card(191).level == 4 && card(191).hp == 50 && card(191).faces[0] == 54);
            f.use(Extra, 0, -1, 3);
            assert(f.unit[0].atk == 60 && f.team[s].bank[Magic] == 1);
            f.put(e, 268, 125);
            f.use(End);
            assert(f.actor == s && f.phase == Trigger);
            f.use(Prompt);
            assert(f.phase == Roll && f.unit[0].atk == 60 && f.team[s].bank[Defense] == 8);
            assert(!f.canHit(1, 0) && !f.allowed(1, 0));
            f.unit[1].p = 124;
            assert(f.canHit(1, 0) && f.allowed(1, 0));
            f.finishTurn();
            assert(f.unit[0].ranged <= f.turn);
        }
        {
            Fixture f(176, s);
            f.team[e].deck[1] = 14;
            f.put(e, 14, 124, 1);
            f.use(Extra, 0, 1);
            assert(f.unit[1].side == s && f.unit[1].noStrike && f.team[s].bank[Magic] == 2);
            f.kill(1);
            assert(f.team[e].state[1] == 2 && f.team[s].state[1] == 0);
        }
        {
            Fixture f(245, s);
            f.unit[0].atk+=20; f.unit[0].def+=10;
            auto sphere=f;
            sphere.team[s].bank[Trap]=4;
            sphere.options();assert(sphere.find(Extra,0,-1,1)<0);
            sphere.team[s].bank[Trap]=5;
            sphere.use(Extra,0,-1,1);
            assert(sphere.team[s].bank[Trap]==0 && sphere.find(Walk,0)<0);
            sphere.finishTurn();
            sphere.put(e,296,124);
            assert(sphere.unit[0].form==1 && !sphere.canHit(1,0) && !sphere.allowed(1,0));
            sphere.finishTurn();
            assert(sphere.unit[0].form==0 && sphere.canHit(1,0) && sphere.unit[0].atk==80);
            f.use(Extra, 0, -1, 2);
            assert(f.unit[0].id == 296 && f.team[s].bank[Magic] == 5);
            f.finishTurn();
            assert(f.unit[0].id == 245 && f.unit[0].atk == 80 && f.unit[0].def == 70);
            Fixture g(209, s);
            g.put(e, 244, 124);
            g.enter(0);
            assert(!g.unit[1].alive() && g.team[e].hearts == 2);
        }
        for (int id = 192; id <= 201; id++) {
            Fixture f(1, s);
            f.unit[0].hp = 30;
            f.put(e, id, 124);
            if (id == 198) {
                f.options();
                for (auto &a : f.menu)
                    if (a.verb == Walk)
                        assert(a.price >= 4);
                continue;
            }
            if (id == 200)
                f.put(s, 200, 130);
            if (id == 199)
                f.team[s].state[3] = 2;
            f.itemStep(0, 1, 124);
            f.options();
            if (id == 192)
                assert(f.unit[0].hp == 50);
            if (id == 193)
                assert(f.unit[0].hp == 10);
            if (id == 194)
                assert(f.unit[0].p == 123);
            if (id == 195)
                assert(f.unit[0].atk == 60);
            if (id == 196)
                assert(f.team[s].bank[Trap] == 9);
            if (id == 197)
                assert(f.team[s].bank[Magic] == 9);
            if (id == 199) {
                f.use(Prompt);
                assert(f.team[s].state[3] == 1);
            }
            if (id == 200) {
                assert(f.unit[0].p==123 && f.find(Prompt)>=0);
                auto target=f.menu[f.find(Prompt)].pos;
                f.use(Prompt);
                assert(f.unit[0].p==target && near(target,130));
            }
            if (id == 201)
                assert(!f.unit[0].alive());
        }
        {
            Fixture f(286, s);
            f.put(e, 201, 124);
            f.itemStep(0, 1, 124);
            assert(f.unit[0].hp == card(286).hp);
            Fixture g(291, s);
            g.use(Extra, 0);
            assert(g.count(367) == 1);
            g.put(e, 232, 125);
            g.finishTurn();
            g.phase = Commands;
            g.use(Extra, 2, 1);
            assert(!g.count(367));
        }
        {
            Fixture f(351, s);
            f.put(e, 362, 124);
            f.use(Extra);
            assert(f.actor == e && f.phase == Trigger);
            auto copy = f;
            copy.use(Decline);
            assert(copy.unit[0].t.extraAtk == 10);
            f.use(Prompt);
            assert(!f.unit[0].alive() && !f.unit[1].alive() && f.team[e].bank[Trap] == 6);
        }
        {
            Fixture f(244, s);
            f.put(e, 1, 124);
            f.put(e, 243, 125);
            f.enter(0);
            f.use(Prompt, 2, 0);
            assert(f.team[e].bank[Trap] == 9 && f.unit[0].hp == 50);
            f.use(Prompt);
            assert(f.team[s].bank[Magic] == 6 && f.unit[1].hp == 40);
        }
        {
            Fixture f(14, s);
            f.team[s].deck[3] = 360;
            f.put(s, 360, 122, 3);
            f.kill(1);
            f.finishTurn();
            f.use(Prompt);
            assert(f.at(122) >= 0 && f.team[s].returned[3] == 1);
            f.kill(f.at(122));
            f.finishTurn();
            f.options();
            assert(f.phase == Roll);
        }
        {
            Fixture f(185, s);
            f.put(e, 14, 124);
            f.unit[1].hp = 300;
            for (int k = 0; k < 3; k++) {
                f.use(Strike, 0, 1);
                f.use(Take);
            }
            assert(f.find(Strike, 0) < 0 && f.team[s].bank[Attack] == 7);
        }
        {
            Fixture f(265, s);
            f.use(Extra, 0);
            assert(f.unit[1].copy && f.find(Extra, 1) < 0);
            Fixture g(325, e);
            g.put(s, 1, 124);
            g.active = g.actor = s;
            g.unit[0].t.flight = false;
            g.use(Strike, 1, 0);
            g.use(React);
            assert(g.unit[0].hp == 10 && g.team[e].bank[Defense] == 7);
        }
        {
            Fixture f(14, 1);
            f.rival = 102;
            f.use(Extra, -1);
            assert(f.count(363) == 1 && f.team[1].bank[Magic] == 7);
            f.put(0, 1, 124);
            f.kill(1);
            assert(f.unit[2].hp == 40 && f.agniPower == 10);
        }

        {
            Fixture f(41, s);
            f.put(s, 14, 122);
            f.put(s, 32, 121);
            f.put(e, 14, 124);
            for (int j : {1, 2, 3})
                f.unit[j].hp -= 5;
            f.enter(0);
            auto decline = f;
            decline.use(Pass);
            assert(decline.team[s].bank[Magic] == 10 && decline.unit[1].hp == f.unit[1].hp);
            f.use(Pay, 0, 1, 2);
            assert(f.team[s].bank[Magic] == 7 && f.unit[1].hp == f.unit[1].maxHp());
            assert(f.unit[2].hp == f.unit[2].maxHp() && f.unit[3].hp == f.unit[3].maxHp() - 5);
        }
        for (int id : {81, 190}) {
            Fixture f(id, s);
            f.put(e, 14, 124);
            f.unit[1].hp = 150;
            int cap = id == 81 ? 2 : 3;
            int base = f.damage({0, 1, 0}, false);
            f.team[s].bank[Attack] = cap;
            f.options();
            assert(f.find(Strike, 0, 1, 10 + cap) < 0);
            f.team[s].bank[Attack]++;
            f.use(Strike, 0, 1, 10 + cap);
            f.use(Take);
            assert(f.team[s].bank[Attack] == 0 && f.unit[1].hp == 150 - base - cap * 10);
        }
        {
            Fixture f(116, s);
            f.options();
            assert(f.find(Walk, 0) < 0);
            Fixture g(93, s);
            g.put(e, 32, 124);
            g.use(Skill, 0, 1);
            assert(!g.unit[0].alive() && g.team[s].bank[Magic] == 8 && g.unit[1].hp == card(32).hp - 10);
        }
        {
            Fixture f(14, s);
            f.put(e, 183, 124);
            f.unit[0].atk = 30;
            int base = f.damage({0, 1, 0}, false);
            f.use(Strike, 0, 1);
            f.use(Block);
            assert(f.team[e].bank[Defense] == 9 && f.unit[1].hp == std::max(0, card(183).hp - base + 10));
        }
        {
            Fixture f(203, s);
            f.team[s].bank[Move] = 1;
            f.options();
            assert(f.find(Skill) < 0);
            f.team[s].bank[Move] = 4;
            f.use(Skill);
            assert(f.flying(0) && f.team[s].bank[Move] == 2);
            f.unit[0].t = {};
            f.use(Skill);
            assert(!f.flying(0) && f.team[s].bank[Move] == 0);
            f.unit[0].t = {};
            f.team[s].bank[Move] = 4;
            f.put(e, 6, 122);
            f.options();
            assert(f.find(Skill, 0) < 0);
        }
        for (int id : {211, 212, 219, 236}) {
            Fixture f(id, s);
            f.put(e, 8, 124);
            f.put(e, 14, 125);
            f.unit[0].atk = 80;
            f.use(Strike, 0, 1);
            f.use(Take);
            assert(f.phase == Trigger && f.actor == s && !f.unit[1].alive());
            int old = f.unit[2].hp;
            auto cancel = f;
            cancel.use(Pass);
            assert(cancel.team[s].bank[Magic] == 10 && cancel.unit[2].hp == old);
            f.use(Pay);
            assert(f.team[s].bank[Magic] == (id == 219 ? 4 : id == 236 ? 7 : 6));
            if (id == 236)
                assert(f.count(365, s) == 1);
            else
                assert(f.unit[2].hp == std::max(0, old - f.amount));
        }
        for (int id : {205, 349}) {
            Fixture f(id, s);
            int base = f.unit[0].hp;
            f.put(e, id == 205 ? 204 : 348, 124);
            f.reconcile();
            f.reconcile();
            assert(f.unit[0].hp == base + 10);
            f.kill(1);
            f.reconcile();
            assert(f.unit[0].hp == base);
        }
        for (int id : {218, 338}) {
            Fixture f(id, s);
            f.put(e, 14, 124);
            f.unit[1].hp = 100;
            f.use(Strike, 0, 1, 1);
            assert(f.menu[f.find(Guard)].price == 2);
            assert(f.team[s].bank[Magic] == 8 && f.team[s].bank[Attack] == 9);
            f.use(Take);
            f.use(Strike, 0, 1, 2);
            f.use(Take);
            assert(f.find(Strike, 0) < 0);
        }
        for (int id : {240, 241, 292, 322}) {
            Fixture f(id, s);
            f.put(id == 322 ? e : s, 14, 124);
            f.use(Skill, 0, 1);
            assert(id == 322 ? f.unit[1].t.extraDef < 0 : f.unit[1].t.extraAtk > 0);
            assert(f.unit[1].t.anti == (id == 241));
            assert(f.find(Skill, 0) < 0);
            f.use(End);
            assert(!f.unit[1].t.anti && !f.unit[1].t.extraDef && !f.unit[1].t.extraAtk);
        }
        {
            Fixture f(238, s);
            f.put(s, 237, 124);
            f.use(Skill, 0);
            assert(f.count(364, s) == 1 && f.power(1, true) == card(237).atk + 10 && f.find(Skill, 0) < 0);
        }
        {
            Fixture f(215, s);
            f.put(e, 8, 124);
            f.put(e, 8, 122);
            f.use(Skill, 0);
            assert(f.clashes.size() == 2);
            f.use(Guard);
            f.use(Take);
            assert(f.clashes.empty() && f.team[e].bank[Defense] == 9);
        }
        {
            Fixture f(226, s);
            f.put(e, 35, 124);
            f.active = e;
            f.use(Strike, 1, 0);
            f.use(Cancel);
            assert(f.team[s].bank[Trap] == 7 && f.unit[0].hp == card(226).hp);
            f.unit[1].p = home(s) + (s ? -1 : 1);
            f.unit[1].t = {};
            f.use(Strike, 1, -1);
            f.use(Cancel);
            assert(f.team[s].hearts == 3);
        }
        {
            Fixture f(227, s);
            f.team[s].state[1] = 2;
            f.use(Skill, 0);
            assert(f.team[s].state[1] == 1 && near(f.unit[1].p, home(s)) && !f.team[s].count);
        }
        {
            Fixture f(228, s);
            f.put(e, 8, 124);
            f.use(Skill, 0);
            f.use(Strike, 0, 1);
            assert(f.menu[f.find(Guard)].price == 2);
            f.use(Take);
            f.use(End);
            assert(!f.doubleGuard);
        }
        {
            Fixture f(230, s);
            f.put(e, 14, 126);
            f.options();
            assert(f.find(Strike, 0) < 0);
            f.use(Skill, 0);
            assert(f.find(Strike, 0) >= 0);
        }
        {
            Fixture f(311,s);
            f.put(e,82,124);f.put(s,82,122);
            auto pass=f;
            pass.team[s].bank[Trap]=6;pass.kill(0);pass.options();
            assert(pass.find(Prompt)<0 && pass.unit[1].hp==card(82).hp);
            f.kill(0);f.use(Prompt);
            assert(f.team[s].bank[Trap]==3 && f.unit[1].hp==card(82).hp-10 && f.unit[2].hp==card(82).hp-10);
        }
        {
            Fixture f(247,s);
            f.unit[0].die=1;
            f.team[s].deck[1]=247;f.team[s].state[1]=1;
            f.team[s].deck[2]=254;f.team[s].state[2]=2;
            for(int j=1;j<Slots;++j)f.put(e,82,30+j);
            assert(f.freeSlot()<0);
            f.team[s].bank[Magic]=6;f.options();assert(f.find(Extra,-1,0,2)<0);
            f.team[s].bank[Magic]=7;f.use(Extra,-1,0,2);
            assert(f.team[s].bank[Magic]==1 && f.team[s].state[1]==0 && f.unit[0].id==254);
            assert(f.find(Extra,0,1)<0);
            f.team[s].bank[Magic]=8; f.use(Extra,0,1);
            assert(!f.unit[1].alive() && f.unit[0].noStrike && f.team[s].bank[Magic]==0);
        }
        {
            Fixture f(296, s);
            f.team[s].bank[Attack] = 0;
            f.put(e, 8, 124);
            f.options();
            for (auto &a : f.menu)
                if (a.verb == Walk)
                    assert(a.price >= 3);
            f.use(Strike, 0, 1);
            assert(f.find(Guard) < 0);
        }
        {
            Fixture f(337, s);
            f.put(s, 2, 124);
            f.put(e, 14, 125);
            assert(!f.canHit(2, 1));
            f.kill(0);
            assert(f.canHit(2, 1));
        }
        {
            Fixture f(343, s);
            f.put(e, 223, 124);
            assert(!f.tunnel(1));
            f.kill(0);
            assert(f.tunnel(1));
        }
        {
            Fixture f(257, s);
            f.put(e, 8, 124);
            f.unit[1].def = 90;
            f.use(Skill, 0, 1);
            assert(f.unit[0].def == 90);
        }
        {
            Fixture f(260, s);
            f.put(s, 8, 124);
            f.use(Skill, 0, 1);
            for (int j : {0, 1})
                assert(f.unit[j].def == f.unit[j].info().def + 10);
        }
        {
            Fixture f(320, s);
            f.put(e, 2, 124);
            f.put(e, 2, 122);
            f.use(Skill, 0);
            assert(f.unit[0].t.limit == 2);
            f.unit[1].hp = 100;
            int dmg = f.damage({0, 1, 0}, true);
            f.use(Strike, 0, 1);
            f.use(Guard);
            assert(f.unit[1].hp == 90 - dmg);
        }
        {
            Fixture f(330, s);
            f.put(e, 14, 125);
            f.unit[1].hp = 100;
            f.use(Strike, 0, 1, 3);
            assert(f.clashes.size() == 2);
            f.use(Take);
            f.use(Guard);
            assert(f.clashes.empty() && f.team[s].bank[Attack] == 8);
        }
        {
            Fixture f(256, s);
            f.put(e, 8, 124);
            f.use(Skill, 0, 1);
            f.use(Strike, 0, 1);
            assert(f.menu[f.find(Guard)].price == 2);
        }
        for (int id : {220, 334}) {
            Fixture f(id, s);
            f.put(e, 8, 124);
            f.put(e, 258, 122);
            f.put(e, 8, 128);
            f.options();
            assert(f.find(Skill, 0, 2) < 0 && f.find(Skill, 0, 3) < 0);
            f.use(Skill, 0, 1);
            assert(!f.unit[1].alive());
        }
        {
            Fixture f(345, s);
            f.put(s, 14, 124);
            f.unit[1].hp -= 5;
            f.use(Skill, 0, 1);
            assert(f.unit[1].hp == f.unit[1].maxHp());
        }
        for (int id : {346, 354}) {
            Fixture f(id, s);
            f.put(e, 8, 124);
            f.enter(0);
            f.use(Pay, 0, 1);
            assert(!f.unit[1].alive());
        }
        {
            Fixture f(352, s);
            f.put(e, 14, 124);
            f.put(s, 8, 125);
            f.put(e, 14, 129);
            f.unit[3].hp = 60;
            f.use(Skill, 0);
            assert(!f.unit[0].alive() && !f.unit[1].alive() && !f.unit[2].alive() && f.unit[3].hp == 40);
        }
        {
            Fixture f(278, s);
            f.put(e, 14, 124);
            f.put(e, 258, 125);
            f.use(Skill, 0);
            assert(f.unit[1].t.swap && !f.unit[2].t.swap);
        }
        {
            Fixture f(276, s);
            f.put(e, 10, 124);
            assert(!f.canHit(1, 0) && !f.allowed(1, 0));
            f.put(e, 297, 125);
            f.put(e, 2, 126);
            assert(!f.allowed(0, 3) && f.allowed(0, 3, false));
        }
        {
            Fixture f(208, s);
            f.put(e, 14, 124);
            assert(!f.canHit(1, 0));
            f.put(e, 223, 122);
            assert(f.canHit(2, 0));
            f.hurt(0, 200);
            assert(f.unit[0].alive());
            f.unit[0].hp = 40;
            f.use(Strike, 0, 1);
            f.use(Take);
            assert(f.unit[0].atk == 50 && f.unit[0].def == 40);
            f.hurt(0, 60, true);
            assert(!f.unit[0].alive());
        }
        {
            Fixture f(222, s);
            f.put(s, 8, 124);
            f.use(Skill, 0, 1);
            f.kill(1);
            assert(f.unit[1].alive());
            f.use(End);
            f.hurt(1, 110, true);
            assert(f.unit[1].alive());
            f.finishTurn();
            f.kill(1);
            assert(!f.unit[1].alive());
        }
        for (int id : {252, 270, 310, 339}) {
            Fixture f(id, s);
            f.put(e, 14, 124);
            f.unit[1].hp = 200;
            if (id == 252 || id == 339)
                f.use(Skill, 0);
            f.use(Strike, 0, 1);
            f.use(id == 252 ? Guard : Take);
            assert(f.phase == Trigger);
            int old = f.unit[1].hp;
            f.use(Pay);
            if (id == 310 || id == 252)
                assert(f.unit[1].hp == old - 10);
            if (id == 310)
                assert(!f.unit[0].alive());
            if (id == 270)
                assert(f.unit[1].stuckUntil == 3);
            if (id == 339)
                assert(f.power(1, false) == 0);
        }
        for (int id : {15, 54, 55, 78}) {
            Fixture f(id, s);
            f.put(e, id == 78 ? 4 : 223, 124);
            f.enter(0);
            f.use(Pay);
            assert(!f.unit[1].alive());
        }
        for (int id : {73, 88}) {
            Fixture f(14, s);
            f.put(e, id, 124);
            f.unit[0].atk = 10;
            f.use(Strike, 0, 1);
            f.use(Block);
            assert(f.unit[1].hp == card(id).hp);
        }
        {
            Fixture f(181, s);
            f.team[e].state[2] = 2;
            f.enter(0);
            assert(f.unit[0].atk == card(181).atk + card(2).atk);
        }
        {
            Fixture f(133, s);
            f.use(Walk, 0);
            assert(f.find(Walk, 0) < 0);
            Fixture g(247, s);
            g.enter(0);
            g.use(Pay, 0, -1, 4);
            assert(g.team[s].bank[Trap] == 11);
        }
    }
    // Rotate the guest roster through both seats, exercising both CPU policies.
    int commands=0;
    for(int k=0;k<60;k++){
        int pool[30];
        for(int j=0;j<30;j++)pool[j]=371+(j*7+k*11)%29;
        Game duel(k+414,pool);
        for(auto &side:duel.team)side.bank.fill(10);
        for(int n=0;duel.phase!=Finished;n++){
            if(n>=2500||!duel.step(k<6?duel.think():duel.best())){
                std::fprintf(stderr,"Workshop match %d stuck at command %d, phase %d\n",k,n,int(duel.phase));
                return 1;
            }
            std::set<int> occupied;
            for(auto &piece:duel.unit)if(piece.alive())
                assert(piece.p>=0&&piece.p<N&&occupied.insert(piece.p).second);
            for(auto &side:duel.team)for(int balance:side.bank)assert(balance>=0);
            ++commands;
        }
    }
    std::printf("60 Workshop duels completed in %d commands\n",commands);
    puts("389 dice, 64 net orientations, career powers and native effect fixtures passed on both sides");
}
