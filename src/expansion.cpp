#include "dungeon.hpp"
namespace arena {
namespace {
bool monsterDie(const Definition &c) { return c.id && c.kind != 6 && c.hp > 0; }
bool dw(int id) {
    Piece p;
    p.id = id;
    return p.dark();
}
bool immune(int id) { return id==381 || id == 244 || id == 286 || id == 258; }
} // namespace
// A paid reaction must finish before the next trigger or change of turn.
// Slot serials distinguish a sacrificed piece from a replacement on its square.
bool Game::cancelTarget(const Action &a){
    if(a.verb!=Extra && a.verb!=Skill && a.verb!=Pay && a.verb!=Prompt)return false;
    int i=a.who,j=a.to;
    if(!live(j)||!live(i)||unit[j].side==unit[i].side||
       (unit[j].id!=394&&unit[j].id!=398)||team[unit[j].side].bank[Trap]<3)return false;
    // Some abilities use a pool index in the target field, never intercept those.
    if(a.pos!=unit[j].p && !(a.verb==Extra&&unit[i].id==386))return false;
    targeted=a;targetPending=true;targetActor=actor;targetPhase=phase;targetSource=source;
    source=j;actor=unit[j].side;phase=Trigger;
    events=name(i)+" targets "+name(j);
    return true;
}
bool Game::intercepts(const Threat &hit, bool list) {
    int i=hit.target,s=hit.side;
    if (i>=0 && (!unit[i].monster() || unit[i].serial!=hit.serial || unit[i].side!=s)) return false;
    bool lethal=i<0 || hit.destroy || (hit.amount>=unit[i].hp && unit[i].shieldUntil<=turn &&
                                        !(unit[i].id==208 && live(i)));
    if (hit.destroy && i>=0 && (unit[i].shieldUntil>turn || (unit[i].id==208 && live(i)))) return false;
    bool any=false;
    if(i>=0&&lethal&&beastShield(i))return false;
    if(i>=0&&lethal&&live(i)&&unit[i].id==372&&team[s].bank[Trap]>=5){
        if(!list)return true;
        any=true;
        add({Protect,"Become Cyber Twin",i,i,unit[i].p,Trap,5,75,-372});
    }
    for(int k=0;k<Slots;k++){
        if(!live(k)||unit[k].side!=s||unit[k].frozen>turn)continue;
        int id=unit[k].id;
        bool offerMagic=id==214 && !hit.destroy;
        bool offerTrap=id==321 && k!=i && lethal;
        bool reduce=(id==31 || id==271 || id==335) && !hit.destroy && i>=0;
        if(!offerMagic&&!offerTrap&&!reduce)continue;
        int price=offerMagic?6:offerTrap?4:id==31?2:3;
        Crest cur=offerMagic?Magic:id==31?Defense:Trap;
        if(team[s].bank[cur]<price || (cur==Magic&&magicLocked()))continue;
        any=true;
        if(!list)break;
        int p=i<0?home(s):unit[i].p;
        string label=reduce ? "Reduce 10" : "Offer "+square(unit[k].p);
        int score=i<0?150:reduce?10:lethal?unit[i].info().level*12-unit[k].info().level*8:-8;
        add({Protect,label+" • "+(i<0?"Lord":square(p)),k,i,p,cur,price,score,reduce?10:0});
    }
    return any;
}
void Game::applyThreat(const Threat &hit, int reduction) {
    int i=hit.target;
    if(i<0){if(lordSafe[hit.side]<=turn)--team[hit.side].hearts;return;}
    if(!unit[i].alive() || unit[i].serial!=hit.serial || unit[i].side!=hit.side)return;
    bool enemy=unit[i].monster()&&hit.side!=active;
    if(hit.destroy){
        kill(i);
        if(!unit[i].alive()){
            if(hit.rebate>=0)gain(hit.rebate,Magic,unit[i].info().level);
            if(hit.heart)loseHeart(hit.side);
        }
    }else if(hit.amount>reduction)hurt(i,hit.amount-reduction);
    if(enemy&&!unit[i].alive())guestKill(i,-1,0,true);
}
void Game::threat(Threat hit){
    if(hit.target<0 && lordSafe[hit.side]>turn)return;
    // Preserve order for area attacks and their follow-up damage.
    if(!threats.empty() || intercepts(hit,false))threats.push(hit);
    else applyThreat(hit,0);
}
bool Game::protectMenu(){
    while(!threats.empty()){
        auto hit=threats.front();
        int i=hit.target;
        actor=hit.side;
        if(intercepts(hit,true)){
            if(!protecting){savedSource=source;beforeProtection=phase;protecting=true;}
            phase=Trigger;
            source=i;
            int p=i<0?home(actor):unit[i].p;
            string loss=i<0?"1 heart":hit.destroy?"destruction":to_string(hit.amount)+" damage";
            events=name(i)+" • "+loss;
            add({AcceptLoss,"Accept "+loss,i,i,p});
            return true;
        }
        threats.pop();
        applyThreat(hit,0);
    }
    return false;
}
void Game::protect(const Action &a){
    Threat hit=threats.front();
    threats.pop();
    protecting=false;phase=beforeProtection;source=savedSource;
    if(a.verb==Protect&&a.aux==-372){evolve(hit.target,400);return;}
    if(a.verb==Protect && a.aux==0){
        sacrifice(a.who);
        events=name(hit.target)+" protected";
    }else{
        applyThreat(hit,a.aux);
        events=a.label;
    }
}
void Game::itemStep(int i, int slot, int pos) {
    auto &u = unit[i];
    int back = u.p;
    if (slot < 0) {
        u.p = pos;
        return;
    }
    auto &box = unit[slot];
    int id = box.id;
    if (!box.item())
        return;
    bool spell=spellItem(id);
    bool immuneHere=live(i)&&(immune(u.id)||(u.id==374&&u.gearShield)||
        (spell&&(u.id==391||u.id==392)));
    bool muted=spell&&spellMuted(pos);
    if(id==200 && (immuneHere||muted)){return;}
    if (id == 200) {
        u.stuckUntil = turn + 1;
        if (!(immune(u.id) && live(i)) && !count(234))
            offer(200, u.side, i, pos);
        return;
    }
    kill(slot);
    u.p = pos;
    if (immuneHere || muted || (box.info().level >= 3 && count(234)))
        return;
    if (u.id == 356)
        offer(356, u.side, i, pos);
    switch (id) {
    case 192:
        u.hp = std::min(u.maxHp(), u.hp + 20);
        break;
    case 193:
        effectDamage(i, 20);
        break;
    case 194:
        u.p = back;
        break;
    case 195:
        u.atk += 20;
        break;
    case 196:
        gain(u.side, Trap, -1);
        break;
    case 197:
        gain(u.side, Magic, -1);
        break;
    case 199:
        offer(199, u.side, i, pos);
        break;
    case 201:
        for (int j = 0; j < Slots; j++)
            if (unit[j].alive() && !(live(j) && (immune(unit[j].id)||unit[j].gearShield)))
                destroyPiece(j);
        break;
    }
}
void Game::extraEntry(int i) {
    auto &u = unit[i];
    int id = u.id, side = u.side;
    if (u.monster())
        for (int k = 0; k < Slots; k++)
            if (live(k) && unit[k].side != side && unit[k].id == 243)
                offer(243, 1 - side, k, unit[k].p, -1, i);
    if (id == 299)
        for (auto &x : unit)
            if (x.monster() && x.side == side && x.info().level == 1)
                u.atk += 10;
    if (id == 351)
        gain(1 - side, Magic, -3);
    if (id == 284 && team[side].bank[Magic] != 10) {
        team[side].bank[Magic] = 10;
        return;
    }
    switch (id) {
    case 108:
    case 221:
    case 229:
    case 244:
    case 250:
    case 253:
    case 272:
    case 280:
    case 284:
    case 298:
    case 305:
    case 309:
    case 315:
    case 317:
    case 323:
        offer(id, side, i, u.p);
        break;
    }
}
void Game::onDeath(int i) {
    auto u = unit[i];
    if(spellItem(u.id))
        for(int k=0;k<Slots;k++)if(live(k)&&unit[k].id==392&&unit[k].side!=u.side)
            offer(392,unit[k].side,k,unit[k].p,unit[k].serial);
    if (u.tribe() == 6)
        return;
    if (u.side == 1 && rival == 102)
        agniPower += 10;
    if (u.id == 363) {
        int best = -1;
        for (int k = 0; k < Slots; k++)
            if (unit[k].monster() && unit[k].side != u.side && allowed(i, k) &&
                (best < 0 || dist(u.p, unit[k].p) < dist(u.p, unit[best].p)))
                best = k;
        if (best >= 0)
            effectDamage(best, 10);
    }
    switch (u.id) {
    case 273:
    case 277:
    case 281:
    case 285:
    case 288:
    case 301:
    case 306:
        offer(u.id, u.side, i, u.p, u.die);
        break;
    case 311:
        offer(311, u.side, i, u.p);
        break;
    }
    for (int k = 0; k < 15; k++)
        if (team[1 - u.side].deck[k] == 233 && team[1 - u.side].state[k] == 2)
            offer(233, 1 - u.side, i, u.p, k);
}
void Game::startEffects() {
    for (int s = 0; s < 2; s++)
        for (int k = 0; k < 15; k++) {
            auto &t = team[s];
            if (t.deck[k] == 360 && t.state[k] == 2 && !t.returned[k] && t.deadTurn[k] + 1 == turn)
                offer(360, s, -1, t.deadAt[k], k);
        }
    for (int i = 0; i < Slots; i++)
        if (live(i)) {
            auto &u = unit[i];
            if (u.side == active && (u.id == 295 || u.id == 302))
                offer(u.id, active, i, u.p);
            if (u.side == active && u.id == 318 && count(370) >= 5)
                offer(3180, active, i, u.p);
            if (u.side != active && u.id == 188)
                offer(188, u.side, i, u.p);
            if (u.side != active && u.id == 191)
                offer(191, u.side, i, u.p);
            if (u.side != active && u.id == 283 && !u.usedOnce)
                offer(283, u.side, i, u.p);
        }
}
void Game::extraTriggers() {
    auto q = notices.front();
    int id = q.id, i = q.index, s = q.side, p = q.pos, j = q.target;
    auto &t = team[s];
    auto ask = [&](string text, Crest bank, int cost, int score = 25, int target = -1, int where = -1,
                   int aux = -1) {
        add({Prompt, text, i, target, where < 0 ? p : where, bank, cost, score, aux});
    };
    if(id==385){
        if(freeSlot()>=0 && (q.die<0||team[j].state[q.die]==3))
            for(int d:delta)if(near(p,p+d)&&open(p+d))
                ask("Return Scout to "+square(p+d),Magic,5,50,-1,p+d);
        return;
    }
    if(id==375||id==380||id==382||id==392){
        if(!live(i)||unit[i].id!=id||unit[i].serial!=q.die)return;
        if(id==375 && open(p)&&freeSlot()>=0)ask("Create Insect Token",Trap,4);
        if(id==380)ask("Max HP +10",Attack,1);
        if(id==392)ask("Advance to LV4",Trap,3,65);
        if(id==382 && j>=10)
            for(int h=0;h<Slots;h++){
                auto &z=unit[h];
                if(z.side==s&&z.monster()&&z.tribe()==3&&z.hp<z.maxHp())
                    ask("Heal "+name(h)+" at "+square(z.p),Magic,p<0?0:1,35,h,z.p);
            }
        return;
    }
    if (id == 311) {
        ask("Amaryllis • 10 to all", Trap, 7, -1);
        return;
    }
    if (id == 2330 || id == 300 || id == 3160) {
        if (id != 2330 && !live(i)) return;
        if (j >= 0 && unit[j].monster() && unit[j].p == p && allowed(i,j,false))
            ask(id == 2330 ? "Bind killer" : id == 300 ? "Dark World revenge" : "Stalemate • 10",
                Trap, 4, 45, j, p);
        return;
    }
    if (id == 200) {
        if (!unit[i].alive()) return;
        for (const auto &gate : unit)
            if (gate.alive() && gate.id == 200 && gate.p != p)
                for (int d : delta) {
                    int exit = gate.p + d;
                    if (near(gate.p, exit) && open(exit))
                        ask("Warp to " + square(exit), None, 0, 32 - dist(exit,home(1-s)), -1, exit);
                }
        return;
    }
    if (id == 209) {
        if (unit[i].alive() && unit[i].id == 209) {
            if (!magicLocked() && t.bank[Magic] >= 2) ask("Maintain Pyramid", Magic, 2);
            else kill(i);
        }
        return;
    }
    if (id == 295) {
        if (!live(i) || summoned || hyperRoll || t.count >= 10) return;
        for (int k=0;k<15;++k) {
            const auto &d=card(t.deck[k]);
            if (!t.state[k] && d.level==4 && d.kind==0) {
                ask("Prepare Dragon dimension", Magic, 5, 65);
                break;
            }
        }
        return;
    }
    if (id == 362) {
        ask("Negate • destroy both", Trap, 4, 50, j, unit[j].p);
        return;
    }
    if (id == 360 || id == 233) {
        if (t.state[q.die] == 2 && open(p) && freeSlot() >= 0)
            ask(id == 360 ? "Return Gernia" : "Revive Handcuff", Magic, 4);
        return;
    }
    if (id == 266) {
        if (!eligible && count(266, s))
            ask("Reroll without crests", None, 0);
        if (count(275, s))
            ask("Repeat roll", Magic, 2, eligible ? -1 : 25);
        return;
    }
    if (id == 108 || id == 250 || id == 305) {
        for (int b = 0; b < 5; b++) {
            if (id == 250 && b < 3)
                continue;
            if (id == 108) {
                for (int a = 0; a < 5; a++)
                    if (a != b)
                        ask(string("Gain 1 ") + crest[b], Crest(a), 3, -1, -1, p, b);
            } else
                ask(string("Gain 1 ") + crest[b], id == 305 ? Magic : None, id == 305 ? 3 : 0, 10 - t.bank[b],
                    -1, p, b);
        }
        return;
    }
    if (id == 3180 && count(370) < 5) return;
    if (id == 273 || id == 301 || id == 285 || id == 279 || id == 298 || id == 199 || id == 280 ||
        id == 2800 || id == 3180 || id == 221) {
        for (int k = 0; k < 15; k++) {
            const auto &d = card(t.deck[k]);
            if (!monsterDie(d) || t.state[k] == 1 || t.state[k]==3 || (id != 3180 && t.state[k] != 2))
                continue;
            string label = string("#") + to_string(d.id) + " " + d.name;
            if (id == 285) {
                ask("Recover " + label, Magic, 3, 20, -1, p, k);
                continue;
            }
            if (id == 221 && d.kind == 2 && d.level <= 2) {
                for (int h = 0; h < Slots; h++)
                    if (unit[h].alive() && unit[h].side == s && unit[h].id == 368)
                        ask(label, Trap, 3, 25, h, unit[h].p, k);
            }
            if (id == 298 || id == 199 || id == 280 || id == 2800) {
                if (freeSlot() < 0 || (id == 298 && d.level != 1) ||
                    ((id == 280 || id == 2800) && d.id != 271 && d.id != 280 && d.id != 282))
                    continue;
                for (int n : delta)
                    if (near(p, p + n) && open(p + n))
                        ask(label, (id == 199 || id == 2800) ? None : Magic,
                            id == 298   ? 3
                            : id == 280 ? 4
                                        : 0,
                            30, -1, p + n, k);
                continue;
            }
            if ((id == 273 && (d.id == 272 || d.kind == 4)) || (id == 301 && dw(d.id))) {
                if (open(p) && freeSlot() >= 0)
                    ask(label, Trap, 4, 25, -1, p, k);
            }
            if (live(i) && ((id == 279 && d.level <= 3 && dw(d.id)) ||
                            (id == 3180 && d.level == 4)))
                ask(label, id == 3180 ? None : Trap, id == 3180 ? 0 : 4, 25, -1, p, k);
        }
        return;
    }
    if (id == 188) {
        if (live(i)) ask("Vanish for this turn", Trap, 2, -1);
        return;
    }
    if (id == 191) {
        if (live(i))
            ask("Ranged ward", Defense, 2, 5);
        return;
    }
    if (id == 302) {
        ask("Trade for Lv 4 roll", Magic, 6, -1);
        return;
    }
    if (id == 283) {
        if (!live(i) || unit[i].usedOnce) return;
        for (int l=0;l<Slots;++l)
            if (unit[l].monster() && unit[l].side!=s && dist(p,unit[l].p)<=3 && allowed(i,l,false)) {
                ask("Dark pulse", Trap, 3);
                break;
            }
        return;
    }
    if (id == 229) {
        int n = 0;
        for (auto &v : unit)
            if (v.monster() && v.side == s && v.tribe() == 4 && v.info().level <= 3)
                n++;
        if (n >= 5 && count(230, s) && count(228, s))
            ask("Combine catapults", None, 0);
        return;
    }
    if (id == 244) {
        ask("Thunder • 10 to all", Magic, 4);
        return;
    }
    if (id == 272) {
        ask("Clear dungeon", Magic, 10, -1);
        return;
    }
    if (id == 309 || id == 315 || id == 323) {
        if (freeSlot() >= 0)
            for (int d : delta)
                if (near(p, p + d) && open(p + d))
                    ask("Place Disciple", Magic, 3, 35, -1, p + d);
        return;
    }
    if (id == 357) {
        if (j >= 0 && !unit[j].alive() && live(i) && unit[j].id != 258) {
            for (int d : delta)
                    if (near(unit[i].p, unit[i].p + d) && open(unit[i].p + d))
                        ask("Raise Zombie", Trap, 3, 50, -1, unit[i].p + d);
        }
        return;
    }
    if (id == 304 || id == 361 || id == 318) {
        if (freeSlot() >= 0)
            for (int a = 0; a < N; a++)
                if (open(a) && dist(p, a) <= 5)
                    ask(id == 318 ? "Place Rose Token" : "Place Obstacle", Magic, 2, 5, -1, a);
        return;
    }
    if (id == 263) {
        ask("Gain 1 Defense", Magic, 3, 5);
        return;
    }
    if (j >= 0) {
        if (!unit[j].monster() || !allowed(i, j))
            return;
        if (id == 243)
            ask("Slifer • 10 damage", Trap, 1, 25, j, unit[j].p);
        if (id == 264 && unit[j].info().level >= 2)
            ask("Pursuit • 10", Magic, 3, 25, j, unit[j].p);
        if (id == 316 || id == 332)
            ask("Deal 10 more", Magic, id == 316 ? 4 : 3, 25, j, unit[j].p);
        if (id == 329)
            ask("Lock target", Magic, 5, 20, j, unit[j].p);
        if (id == 3290)
            ask("Resist lock", Defense, 2, 20, j, unit[j].p);
        return;
    }
    for (int k = 0; k < Slots; k++) {
        auto &v = unit[k];
        if (!v.alive() || v.obstacle() || (v.side == s && id != 284) || !allowed(i, k))
            continue;
        if (id == 284)
            ask("Destroy", None, 0, v.side == s ? -1 : 30, k, v.p);
        if (id == 317)
            for (int l = k + 1; l < Slots; l++)
                if (unit[l].alive() && !unit[l].obstacle() && unit[l].side != s && allowed(i, l))
                    ask("Destroy " + square(v.p) + " + " + square(unit[l].p), Magic, 9, 50, k, v.p, l);
        if (id == 277 && dist(p, v.p) <= 5)
            ask("Return to pool", Trap, 6, 30, k, v.p);
        if (!v.monster())
            continue;
        if (id == 281 || id == 306)
            ask("Take control", id == 281 ? Trap : Defense, id == 281 ? 3 : 2, 55, k, v.p);
        if (id == 253)
            ask("Lock actions", Magic, 5, 20, k, v.p);
        if (id == 288 || id == 356)
            ask(id == 288 ? "Thorn • 10" : "Blade • 20", id == 288 ? Trap : Attack, 3, 25, k,
                v.p);
    }
}
void Game::resolvePrompt(const Action &a) {
    auto q = notices.front();
    int id = q.id, s = q.side, i = q.index, j = a.to, k = a.aux;
    auto &t = team[s];
    events = a.label + " • " + square(a.pos);
    switch (id) {
    case 375:put(s,401,q.pos);break;
    case 380:unit[i].maxBonus+=10;break;
    case 382:{
        auto &z=unit[j];int restored=std::min({10,z.maxHp()-z.hp,q.target});
        z.hp+=restored;
        if(q.target>restored)offer(382,s,i,-1,q.die,q.target-restored);
        break;
    }
    case 385:{
        int plane=put(s,385,a.pos);
        if(plane>=0 && q.die>=0){
            unit[plane].die=q.die;unit[plane].original=q.target;team[q.target].state[q.die]=1;
        }
        break;
    }
    case 392:evolve(i,393);break;
    case 2330:
        unit[j].atk = std::max(0, unit[j].atk - 30);
        unit[j].silence = 1000;
        break;
    case 300:
        destroyPiece(j);
        break;
    case 3160:
        effectDamage(j, 10);
        break;
    case 311:
        for (int h = 0; h < Slots; ++h)
            if (unit[h].monster() && allowed(i, h, false)) effectDamage(h, 10);
        break;
    case 209:
        break;
    case 200:
        unit[i].p = a.pos;
        break;
    case 295:
        sacrifice(i);
        hyperRoll = true;
        break;
    case 362:
        destroyPiece(i);
        destroyPiece(j);
        break;
    case 108:
    case 250:
    case 305:
        gain(s, Crest(k), 1);
        break;
    case 266:
        redo = true;
        skipCrests = a.price == 0;
        roll(selected);
        break;
    case 360:
    case 233:
        revive(s, q.die, a.pos);
        if (id == 360)
            t.returned[q.die] = 1;
        break;
    case 285:
        t.state[k] = 0;
        gain(s, Magic, 1);
        break;
    case 221:
    case 279:
    case 3180:
        if (id == 3180)
            summoned = true;
        if (id == 3180) {
            int remaining = 5;
            for (int slot = 0; slot < Slots && remaining; ++slot)
                if (live(slot) && unit[slot].id == 370) {
                    returnDie(slot);
                    --remaining;
                }
        }
        // Replacing a friendly token is not destruction. Crystal protection
        // must not leave the target square occupied after paying the cost.
        if (id == 221)
            returnDie(j);
        else
            sacrifice(i);
        break;
    case 188:
        unit[i].safety = turn + 1;
        break;
    case 191:
        unit[i].ranged = turn + 1;
        break;
    case 302:
        sacrifice(i);
        specialRoll = true;
        break;
    case 283:
        unit[i].usedOnce = true;
        for (int l = 0; l < Slots; l++)
            if (unit[l].monster() && unit[l].side != s && dist(q.pos, unit[l].p) <= 3 && allowed(i, l, false))
                effectDamage(l, 10);
        break;
    case 229:
        for (int number : {228, 230})
            for (int l = 0; l < Slots; l++)
                if (unit[l].id == number && unit[l].side == s && live(l)) {
                    sacrifice(l);
                    break;
                }
        unit[i].maxBonus += 30;
        unit[i].hp += 30;
        unit[i].atk += 30;
        unit[i].def += 30;
        unit[i].fusion = true;
        break;
    case 244:
    case 272:
        for (int l = 0; l < Slots; l++)
            if (unit[l].alive() && allowed(i, l, false)) {
                if (id == 272)
                    destroyPiece(l);
                else if (unit[l].monster() && unit[l].side != s)
                    effectDamage(l, 10);
            }
        break;
    case 309:
    case 315:
    case 323:
        put(s, 369, a.pos);
        break;
    case 357: {
        auto &v = unit[q.target];
        v.hp = v.maxHp();
        v.p = a.pos;
        control(q.target, s);
        v.zombie = true;
        v.serial = ++lastSerial;
        if (v.die >= 0)
            team[owner(q.target)].state[v.die] = 1;
        break;
    }
    case 304:
    case 361:
    case 318:
        put(s, id == 318 ? 370 : 366, a.pos);
        break;
    case 263:
        gain(s, Defense, 1);
        break;
    case 243:
    case 264:
    case 316:
    case 332:
    case 288:
    case 356:
        effectDamage(j, id == 356 ? 20 : 10);
        break;
    case 329:
        unit[j].frozen = turn + 2;
        offer(3290, unit[j].side, j, a.pos, -1, j);
        break;
    case 3290:
        unit[j].frozen = 0;
        break;
    case 284:
        destroyPiece(j);
        break;
    case 317:
        destroyPiece(j);
        destroyPiece(k);
        unit[i].frozen = turn + 1;
        break;
    case 277:
        gain(unit[j].side, Magic, 1);
        returnDie(j);
        break;
    case 281:
    case 306:
        control(j, s);
        break;
    case 253:
        unit[j].frozen = std::max(unit[j].frozen,turn + 3);
        unit[j].silence = std::max(unit[j].silence,turn + 3);
        break;
    }
    if (id == 273 || id == 301 || id == 279 || id == 298 || id == 199 || id == 280 || id == 2800 ||
        id == 3180 || id == 221) {
        if (t.state[k] == 0)
            put(s, t.deck[k], a.pos, k);
        else
            revive(s, k, a.pos);
        if (id == 280)
            offer(2800, s, i, q.pos);
    }
}

void Game::extraSkills(int i) {
    auto &u = unit[i];
    int id = u.id, s = u.side;
    auto &t = team[s];
    auto skill = [&](string label, int cost, int score = 15, Crest cur = Magic, int j = -1, int p = -1,
                     int aux = -1) {
        add({Extra, label, i, j, p >= 0 ? p : j >= 0 ? unit[j].p : u.p, cur, cost, score, aux});
    };
    switch (id) {
    case 371:case 400:
        for(int h=0;h<Slots;h++)if(unit[h].monster()&&unit[h].side==s&&unit[h].id==371&&near(unit[h].p,u.p))
            skill(id==371?"Fuse Cyber Twin":"Fuse Cyber End",3,85,Magic,h);
        break;
    case 374:if(!u.gearShield)skill("Ignore items this turn",1,3,Trap);break;
    case 377:
        if(!u.t.attacks&&!u.noStrike&&u.attackLock<=turn)skill("Rocket charge",5,26,Attack);
        break;
    case 385:skill("Banish • create warp",5,4,Trap);break;
    case 378:{
        int dragons=0;
        for(int j=0;j<Slots;j++)
            if(unit[j].side==s && (unit[j].id==1 || unit[j].id==373) && unit[j].monster() && near(u.p,unit[j].p))++dragons;
        if(dragons>=2)skill("Fuse two adjacent Blue-Eyes",10,95);
        break;
    }
    case 384:
        for(int j=0;j<Slots;j++)
            if(unit[j].side==s && unit[j].monster() && (i==j || near(unit[j].p,u.p)))
                for(int n=1;n<=t.bank[i==j?Attack:Magic]/2;n++)
                    skill("Boost ATK +"+to_string(n*10),n*2,4+n,i==j?Attack:Magic,j,-1,n);
        break;
    case 386:
        for(int j=0;j<Slots;j++) if(j!=i && unit[j].monster() && near(unit[j].p,u.p) && allowed(i,j))
            for(int q:delta){
                int pos=home(unit[j].side)+q;
                if(near(home(unit[j].side),pos) && open(pos))
                    skill("Return "+name(j)+" to "+square(pos),5,18,Trap,j,pos);
            }
        break;
    case 387:case 388:
        for(int j=0;j<Slots;j++)
            if(unit[j].monster() && unit[j].side!=s && dist(unit[j].p,u.p)<=3 && allowed(i,j))
                skill(id==387?"Flip one coin":"Flip two coins",id==387?2:3,22,Trap,j);
        break;
    case 390:
        if(!u.t.attacks)skill("Blast all enemy monsters",8,35,Attack);
        break;
    case 394:
        for(auto &v:unit)if(v.side==s && v.alive() && (v.id==181 || v.id==359 || (v.id>=394&&v.id<=399)) && v.hp<v.maxHp()){
            skill("Heal Magician Girls",5,26,Magic);break;
        }
        break;
    case 399:{
        int n=0;
        for(int slot=0;slot<15;slot++)if(t.state[slot]==2 && card(t.deck[slot]).kind==4)++n;
        if(n)skill("Dark boost +"+to_string(10*n),6,10+n,Magic,-1,-1,n);
        skill("Gain 1 Trap",2,4,Magic,-1,-1,-2);
        skill("Gain 1 Magic",2,4,Trap,-1,-1,-3);
        break;
    }
    case 80:
        if (u.hp < u.maxHp())
            skill("Lost HP to ATK", 1);
        break;
    case 90:
    case 91:
    case 92:
        skill("Vanish", 3, 6, Trap);
        break;
    case 188:
        skill("Vanish for this turn", 2, -1, Trap);
        break;
    case 187:
        skill("Blast 3 × 3", 3, -1);
        break;
    case 191:
        for (int n = 1; n <= t.bank[Magic] / 3; n++)
            skill("Permanent +" + to_string(n * 10), n * 3, 5 + n, Magic, -1, -1, n);
        break;
    case 245:
        if (!u.t.attacks) {
            skill("Sphere Mode", 5, -1, Trap, -1, -1, 1);
            skill("Immortal Phoenix", 5, 15, Magic, -1, -1, 2);
        }
        break;
    case 214:
        if (u.charged)
            skill("Transform to LV10", 6, 20, Magic);
        break;
    case 224:
        if (count(368,s)) skill("Shield Crystal Tokens", 4, 15, Trap);
        break;
    case 225:
        skill("Recall other monsters", 8, -1);
        break;
    case 229:
        if (u.fusion) {
            skill("Range 3", 2);
            skill("Tax guards", 3);
        }
        break;
    case 234:
        skill("Protect allies", 4, 15, Trap);
        break;
    case 289:
        for (int k = 0; k < 6; k++)
            if (!(u.tribes & (1 << k))) {
                const char *names[] = {"Dragon", "Warrior", "Beast", "Undead", "Spellcaster", "Divine"};
                skill(string("Resist ") + names[k], 3, 6, Trap, -1, -1, k);
            }
        break;
    case 305:
        skill("Become a Toon", 2, count(359) ? 20 : -1, Trap);
        break;
    case 308:
        skill("Warriors cannot guard", 3);
        break;
    case 321:
        skill("Gain Defense", 2, 4);
        break;
    case 327:
        if (u.t.attacks)
            skill("Half ATK • strike again", 5, 35);
        break;
    case 328:
        skill("Seal enemy effects", 8, 15, Trap);
        break;
    case 344:
        if (t.hearts == 1)
            skill("Sacrifice • clear foes", 0, 120);
        break;
    case 351:
        skill("Raise ATK", 3);
        break;
    case 353:
        if (!count(6))
            skill("Take flight", 2, 3);
        break;
    case 355:
        skill("Boost all other Beasts", 2, 7);
        break;
    }
    if (id == 291 || id == 331 || id == 224 || id == 265)
        for (int d : delta) {
            int p = u.p + d;
            if (!near(p, u.p) || !open(p) || freeSlot() < 0)
                continue;
            if (id == 224)
                skill("Crystal Token", 5, 15, Magic, -1, p);
            else if (id == 265)
                skill("Assault Dog copy", 3, 25, Magic, -1, p);
            else if (!near(p, home(0)) && !near(p, home(1)))
                skill("Shell path", 3, -1, Magic, -1, p);
        }
    for (int j = 0; j < Slots; j++) {
        auto &v = unit[j];
        if (!v.alive() || !allowed(i, j))
            continue;
        int range = dist(u.p, v.p);
        if (v.obstacle()) {
            if (id == 232 || (id == 66 && v.id == 366) ||
                ((id == 264 || id == 291) && v.id == 367 && range == 1))
                skill("Clear obstacle", id == 66 || id == 232 ? 2 : 3, 15, Magic, j);
            continue;
        }
        if (s == v.side)
            continue;
        if (id == 254 && !u.t.attacks)
            skill("Destroy enemy", 8, 100, Magic, j);
        if (!v.monster())
            continue;
        switch (id) {
        case 175:
        case 176:
            skill("Take control", id == 175 ? 10 : 8, 90, Magic, j);
            break;
        case 184:
        case 186:
        case 245:
            skill(id == 186 ? "Roll to destroy" : "Destroy enemy", id == 245 ? 5 : 3, 100, Magic, j);
            break;
        case 231:
        case 331:
            if (u.t.last == j)
                skill("Seal effects", 3, 25, Magic, j);
            break;
        case 272:
            skill("Erase DEF", 5, 10, Attack, j);
            break;
        case 274:
            if (!u.t.attacks)
                skill("Destroy enemy", 7, 95, Magic, j);
            break;
        case 309:
            skill("Forbid defense", 3, 10, Magic, j);
            break;
        case 315:
        case 350:
            skill("Seal effects", 3, 20, id == 350 ? Trap : Magic, j);
            break;
        case 323:
            skill("Forbid attack", 3, 10, Magic, j);
            break;
        case 311:
            for (int k = 0; k < Slots; k++)
                if (unit[k].monster() && unit[k].side == s)
                    skill("Offer " + square(unit[k].p) + " • 10", 3, -2, Magic, j, -1, k);
            break;
        }
    }
    if (s == 1 && rival == 97 && id >= 266 && id <= 269 && u.guardTurn != turn)
        for (int h = 0; h < Slots; h++)
            if (unit[h].monster() && unit[h].side == s && unit[h].tribe() == 1 && near(u.p, unit[h].p))
                skill("Attach Armor", 1, 65, Move, h, -1, 97);
    if (id != 303 && id != 312 && id != 313 && id != 319 && id != 324)
        return;
    for (int k = 0; k < 15; k++) {
        const auto &c = card(t.deck[k]);
        if (t.state[k] == 1 || t.state[k]==3 || !monsterDie(c))
            continue;
        string label = "Summon #" + to_string(c.id);
        if (id == 312 && c.id == 311 && !summoned)
            skill(label, 8, 90, Magic, -1, u.p, k);
        if (id == 313 && c.level == 4)
            for (int j = 0; j < Slots; j++)
                if (j != i && unit[j].monster() && unit[j].side == s)
                    skill(label + " • " + square(unit[j].p), 5, -1, Magic, j, u.p, k);
        if (t.state[k] != 2)
            continue;
        if (id == 319 && c.level <= 3)
            skill(label, 8, 20, Magic, -1, u.p, k);
        if ((id == 303 || id == 324) && dw(c.id) && freeSlot() >= 0) {
            int center = id == 324 ? home(s) : u.p;
            for (int d : delta)
                if (near(center, center + d) && open(center + d))
                    skill(label, id == 303 ? 4 : 5, 45, Magic, -1, center + d, k);
        }
    }
}
void Game::extraOptions() {
    auto &t = team[active];
    bool space = freeSlot() >= 0;
    if (space && active == 1 && ((rival == 102 && !ponixUsed) || (rival == 97 && !lordUsed))) {
        for (int d : delta)
            if (near(home(1), home(1) + d) && open(home(1) + d))
                add({Extra, rival == 102 ? "Ponix Token" : "Armor Head", -1, -1, home(1) + d, Magic,
                     rival == 102 ? 3 : 5, 45, -rival});
    }
    if (summoned)
        return;
    for (int k = 0; k < 15; k++) {
        if (t.state[k] != 2)
            continue;
        int id = t.deck[k];
        if (id == 254) {
            for (int i = 0; i < Slots; i++)
                if (unit[i].monster() && unit[i].dark() && unit[i].side == active && unit[i].die >= 0)
                    add({Extra, "Replace with Grapha", -1, i, unit[i].p, Magic, 7, 30, k});
        }
        if (!space || (id != 246 && id != 288 && id != 314))
            continue;
        // A graveyard dimension consumes the normal summon and its level pair.
        if (t.count >= 10 || !selected || std::count(faces.begin(), faces.end(), 50 + card(id).level) < 2)
            continue;
        if (id == 314 && !count(295, active) && !count(298, active) && !count(313, active))
            continue;
        for (int i = -1; i < Slots; i++) {
            if (i >= 0 && (id != 314 || !live(i) || unit[i].side != active ||
                           (unit[i].id != 295 && unit[i].id != 298 && unit[i].id != 313)))
                continue;
            int center = i < 0 ? home(active) : unit[i].p;
            for (int d : delta)
                if (near(center, center + d) && open(center + d))
                    add({Extra, "Revive #" + to_string(id), -1, -1, center + d, Magic, 3, 35, k});
        }
    }
}
void Game::resolveExtra(const Action &a) {
    int i = a.who, j = a.to, k = a.aux, p = a.pos, s = active;
    events = a.label + " • " + square(p);
    if (i < 0) {
        if (k == -102) {
            ponixUsed = true;
            put(1, 363, p);
            return;
        }
        if (k == -97) {
            lordUsed = true;
            int h = put(1, 266, p);
            if (h >= 0)
                unit[h].guardTurn = turn;
            return;
        }
        if (j >= 0) {
            returnDie(j);
            gain(s, Magic, 1);
        }
        if (revive(s, k, p) >= 0 && team[s].deck[k] != 254) ++team[s].count;
        summoned = true;
        return;
    }
    auto &u = unit[i];
    int id = u.id;
    if(k==-77&&(id==389||id==391)){
        evolve(i,id+1);phase=Commands;eligible=0;summoned=true;return;
    }
    u.t.used = true;
    switch(id){
    case 371:case 400:
        sacrifice(j);evolve(i,id==371?400:372);u.t.used=false;return;
    case 374:u.gearShield=true;return;
    case 377:rocket(i);return;
    case 385:warp[u.p]=true;banish(i);return;
    case 378:{
        int left=2;
        for(int h=0;h<Slots&&left;h++)if(unit[h].side==s && unit[h].monster() &&
            (unit[h].id==1 || unit[h].id==373) && near(u.p,unit[h].p)){sacrifice(h);--left;}
        u.id=133;u.hp=card(133).hp;u.atk=card(133).atk;u.def=card(133).def;return;
    }
    case 384:unit[j].t.extraAtk+=k*10;return;
    case 386:unit[j].p=p;return;
    case 387:case 388:{
        int hits=randomDie()%2;
        if(id==388)hits+=randomDie()%2;
        events+=" • "+to_string(hits)+" heads";
        if(hits)effectDamage(j,10*hits);
        return;
    }
    case 390:
        u.t.attacks=u.t.limit;
        for(int h=0;h<Slots;h++)if(unit[h].monster() && unit[h].side!=s && allowed(i,h))effectDamage(h,10);
        return;
    case 394:
        for(auto &v:unit)if(v.side==s && v.alive() && (v.id==181 || v.id==359 || (v.id>=394&&v.id<=399)))v.hp=std::min(v.maxHp(),v.hp+10);
        return;
    case 399:
        if(k==-2 || k==-3)gain(s,k==-2?Trap:Magic,1);
        else{u.t.extraAtk+=10*k;u.t.extraDef+=10*k;}
        return;
    }
    if (k == 97 && s == 1 && rival == 97) {
        auto &other = unit[j];
        other.maxBonus += u.hp;
        other.hp += u.hp;
        other.atk += u.atk + 10;
        other.def += u.def;
        if (u.die >= 0)
            team[owner(i)].state[u.die] = 2;
        u.hp = 0;
        return;
    }
    if (id == 245 && k > 0) {
        u.form = k;
        if (k == 2) {
            u.id = 296;
            u.atk += card(296).atk - card(245).atk;
            u.def += card(296).def - card(245).def;
        } else {
            u.noStrike = true;
            u.safety = turn + 2;
            u.stuckUntil = turn + 2;
        }
        return;
    }
    switch (id) {
    case 66:
    case 232:
    case 264:
        destroyPiece(j);
        break;
    case 80:
        u.atk += u.maxHp() - u.hp;
        break;
    case 188:
        u.safety = turn + 1;
        break;
    case 90:
    case 91:
    case 92:
        u.safety = turn + 2;
        break;
    case 175:
    case 176:
        control(j, s);
        if (id == 175)
            kill(i);
        break;
    case 184:
    case 186:
    case 245:
        if (id == 186) {
            int n = 1 + randomDie();
            events += " • rolled " + to_string(n);
            if (n < unit[j].info().level)
                break;
        }
        destroyPiece(j,false,s);
        break;
    case 187:
        for (int h = 0; h < Slots; h++)
            if (unit[h].alive() && std::abs(unit[h].p % W - p % W) <= 1 &&
                std::abs(unit[h].p / W - p / W) <= 1 && allowed(i, h, false))
                destroyPiece(h);
        break;
    case 191:
        u.atk += 10 * k;
        break;
    case 214:
        u.id = 344;
        break;
    case 224:
        if (a.currency == Trap) {
            for (auto &token : unit)
                if (token.alive() && token.id == 368 && token.side == s)
                    token.shieldUntil = std::max(turn+1,token.shieldUntil);
        } else put(s, 368, p);
        break;
    case 225:
        for (int h = 0; h < Slots; h++)
            if (i != h && unit[h].monster() && allowed(i, h, false)) {
                returnDie(h);
                u.atk += 10;
            }
        break;
    case 229:
        if (a.price == 2)
            u.t.range = 3;
        else
            doubleGuard = true;
        break;
    case 234:
        sanctuary[s] = turn + 1;
        break;
    case 231:
    case 331:
    case 291:
        if (j < 0)
            put(s, 367, p);
        else if (unit[j].obstacle())
            destroyPiece(j);
        else
            unit[j].silence = std::max(unit[j].silence,turn + 2);
        break;
    case 254:
    case 274:
        destroyPiece(j);
        u.noStrike = true;
        break;
    case 265: {
        int h = put(s, 265, p);
        if (h >= 0)
            unit[h].copy = true;
        break;
    }
    case 272:
        unit[j].t.zeroDef = true;
        break;
    case 289:
        u.tribes |= 1 << k;
        break;
    case 305:
        u.charged = true;
        break;
    case 308:
        noWarriorGuard = true;
        break;
    case 309:
        unit[j].noGuard = true;
        break;
    case 311:
        sacrifice(k);
        effectDamage(j, 10);
        break;
    case 303:
    case 312:
    case 313:
    case 319:
    case 324: {
        bool spent = u.t.attacks > 0;
        if (id == 313)
            sacrifice(j);
        if (id == 312 || id == 313 || id == 319)
            sacrifice(i);
        int h = put(s, team[s].deck[k], p, k);
        if (h >= 0) {
            auto &v = unit[h];
            v.noLord = id == 313 || id == 303;
            if (id == 319)
                v.ward = turn + 1;
            if (id == 312) {
                v.noStrike = spent;
                summoned = true;
            }
        }
        break;
    }
    case 315:
    case 350:
        unit[j].silence = std::max(unit[j].silence, turn + 1);
        break;
    case 321:
        gain(s, Defense, 1);
        break;
    case 323:
        unit[j].attackLock = turn + 2;
        break;
    case 327:
        u.t.extraAtk -= power(i, true) / 2;
        u.t.limit++;
        u.noLord = true;
        break;
    case 328:
        for (int h = 0; h < Slots; ++h)
            if (unit[h].monster() && unit[h].side != s && allowed(i, h, false))
                unit[h].silence = std::max(unit[h].silence, turn + 1);
        break;
    case 344:
        for (int h = 0; h < Slots; h++)
            if (unit[h].monster() && unit[h].side != s && allowed(i, h, false))
                destroyPiece(h);
        sacrifice(i);
        break;
    case 351:
        u.t.extraAtk += 10;
        break;
    case 353:
        u.t.flight = true;
        break;
    case 355:
        for (auto &v : unit)
            if (&v != &u && v.monster() && v.tribe() == 2 && v.id != 258)
                v.atk += 10;
        break;
    }
}
void Game::extraDefense(int a, int b, int damageValue) {
    auto &attack = unit[a];
    int s = actor;
    auto option = [&](string label, Crest cur, int cost, int value, int effect, int target = -1) {
        add({React, label, a, b, b < 0 ? home(s) : unit[b].p, cur, cost, value, effect * 512 + target + 1});
    };
    if (clashes.front().redirected)
        return;
    if (b>=0 && live(b) && unit[b].id>=395 && unit[b].id<=398){
        for(int h=0;h<Slots;h++)if(h!=b && unit[h].monster() && unit[h].side==s && canHit(a,h)){
            option("Redirect to "+square(unit[h].p),Trap,unit[b].id==398?2:3,damageValue,44,h);
            if(!magicLocked() && unit[b].id!=398 && team[s].bank[Magic]>=2)
                option("Redirect and weaken "+square(unit[h].p),Trap,3,damageValue+4,45,h);
        }
    }
    for (int k = 0; k < Slots; k++) {
        auto &u = unit[k];
        if (!live(k) || u.side != s || u.frozen > turn)
            continue;
        int id = u.id;
        if ((id == 214 && damageValue > 0) ||
            (id == 321 && (b < 0 || (b != k && damageValue >= unit[b].hp))) ||
            (id == 290 && b < 0))
            option("Offer " + square(u.p), id == 214 ? Magic : Trap,
                   id == 214   ? 6
                   : id == 290 ? 3
                               : 4,
                   b < 0 ? 180 : damageValue - 25, 1, k);
        if (b < 0)
            continue;
        auto &v = unit[b];
        if (id == 294 && u.def >= 10)
            option("Hedge Guard", Trap, 3, damageValue, 2, k);
        if (id == 174)
            option("Negate attack", Trap, 5, damageValue + 1, 3, k);
        if ((id == 31 || id == 271 || id == 335) && damageValue > 0)
            option("Reduce by 10", id==31?Defense:Trap, id==31?2:3, std::min(damageValue, 10), 4, k);
        if (id == 262 && k != b && v.tribe() == 2 && dist(v.p, u.p) <= 3)
            option("Intercept " + square(u.p), Trap, 3, -1, 5, k);
        if (id == 191 && dist(u.p, attack.p) > 1 && k == b)
            option("Ranged ward", Defense, 2, damageValue + 10, 6, k);
    }
    if (b < 0 || !live(b))
        return;
    auto &v = unit[b];
    switch (v.id) {
    case 124:
    case 125:
    case 126:
    case 127:
    case 287:
        for (int j = 0; j < Slots; j++)
            if (j != a && j != b && unit[j].monster() && (v.id == 287 || unit[j].side == s))
                option("Redirect " + square(unit[j].p), Trap, v.id == 287 ? 2 : 3,
                       unit[j].side == s ? -1 : 75, 5, j);
        break;
    case 187:
        option("Mirror DEF", Trap, 3, damageValue, 7);
        break;
    case 188:
        option("Vanish for this turn", Trap, 2, damageValue + 1, 16);
        break;
    case 267:
        for (int k = 1; k <= (damageValue + 9) / 10; k++)
            option("Reduce by " + to_string(10 * k), Trap, 2 * k, std::min(damageValue, 10 * k), 8, k);
        break;
    case 308:
        if (allowed(b, a))
            for (int d : delta) {
                int p = attack.p + d;
                if (near(attack.p, p) && open(p))
                    add({React, "Repel to " + square(p), a, b, p, Trap, 6, damageValue, 15*512+p+1});
            }
        break;
    case 353:
        for (int p = 0; p < N; p++)
            if (open(p) && dist(v.p, p) <= 2) {
                option("Dodge to " + square(p), Trap, 4, damageValue, 9, p);
                if (v.id == 353)
                    option("Dodge + hit " + square(p), Trap, 5, damageValue + 1, 10, p);
            }
        break;
    case 325:
        if (power(a, true) >= 30 && damageValue >= v.hp && v.guardTurn != turn)
            option("Survive at 10 HP", Defense, 3, damageValue + 1, 11);
        break;
    case 327:
        option("Halve attack", Trap, 5, damageValue / 2, 12);
        break;
    case 342:
        if (!v.thorns.count(a))
            option("Thorns • 10 damage", Trap, 2, 20, 13);
        break;
    }
}
void Game::respondExtra(const Action &cmd) {
    int code = cmd.aux / 512, k = cmd.aux % 512 - 1, b = cmd.to, a = cmd.who;
    auto c = clashes.front();
    clashes.pop();
    phase = Commands;
    events = cmd.label;
    switch (code) {
    case 45:
        team[actor].bank[Magic]-=2;
        unit[a].t.extraAtk-=10;
        [[fallthrough]];
    case 44:
        c.defender=k;c.redirected=true;clashes.push(c);break;
    case 1:
        if (unit[k].id == 290)
            lordSafe[actor] = turn + 1;
        sacrifice(k);
        break;
    case 2:
        unit[k].def -= 10;
        if (!unit[k].def)
            kill(k);
        break;
    case 3:
        break;
    case 4:
    case 8:
        hurt(b, std::max(0, damage(c, false) - 10 * (code == 4 ? 1 : k)), true);
        break;
    case 5:
        clashes.push({a, k, c.mode, true});
        break;
    case 6:
        unit[b].ranged = turn + 1;
        break;
    case 7:
        unit[b].def += power(a, false);
        clashes.push({a, b, c.mode, true});
        break;
    case 16:
        unit[b].safety = turn + 1;
        break;
    case 15:
        unit[a].p = k;
        break;
    case 9:
    case 10:
        unit[b].p = k;
        if (code == 10)
            effectDamage(a, 10);
        break;
    case 11:
        unit[b].hp = 10;
        unit[b].guardTurn = turn;
        break;
    case 12:
        c.halved = true;
        c.redirected = true;
        clashes.push(c);
        break;
    case 13:
        unit[b].thorns.insert(a);
        effectDamage(a, 10);
        if (unit[a].alive())
            clashes.push({a, b, c.mode, true});
        break;
    }
}
} // namespace arena
