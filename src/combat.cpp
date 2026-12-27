// Command generation and resolution share the same validated, immutable menu.
// The UI supplies an index, never a trusted price, die value or target.
#include "dungeon.hpp"
namespace arena {
bool Game::canHit(int i, int j) const {
    const auto &u = unit[i];
    auto &v = unit[j];
    if (!v.alive() || v.safety > turn || v.side == u.side || v.item() || v.obstacle() ||
        (v.ranged > turn && dist(u.p, v.p) > 1))
        return false;
    if (live(j) && v.id == 276 && u.tribe() == 0)
        return false;
    if (live(j) && v.id == 208 && !flying(i) && !tunnel(i))
        return false;
    if (flying(j) && !flying(i) && (!live(i) || (u.info().trait != 3 && !u.fusion)) && !u.t.anti)
        return false;
    if (v.tribe() == 4)
        for (auto &x : unit)
            if (x.id == 337 && x.alive() && x.silence <= turn && !x.copy && x.side == v.side && dist(x.p, v.p) <= 3)
                return false;
    return true;
}
void Game::strikes(int i) {
    auto &u = unit[i];
    int range = !live(i) ? u.t.range : u.id == 239 ? 3 : (u.id == 189 || u.id == 268 || u.id == 330) ? 2 : u.t.range;
    bool regular = u.t.attacks < u.t.limit;
    int pay = live(i) && u.id == 296 ? 0 : live(i) && u.id == 376 ? 3 : 1;
    if (regular && !u.noLord && lordSafe[1 - active] <= turn && near(u.p, home(1 - active)))
        add({Strike, "Strike Lord", i, -1, home(1 - active), Attack, pay, 1000});
    for (int j = 0; j < Slots; j++) {
        auto &v = unit[j];
        if (!canHit(i, j))
            continue;
        if (dist(u.p, v.p) > range) {
            if (regular && live(i) && (u.id==390 || (u.id==389 && dist(u.p,v.p)<=6)))
                add({Strike, "Armed shot", i, j, v.p, Attack, u.id==389 ? 3 : 5, 135});
            continue;
        }
        if (u.id == 239 && u.p / W != v.p / W && u.p % W != v.p % W)
            continue;
        if (!regular) {
            if (!live(i)) continue;
            if (u.id == 185 && u.t.attacks < 3 && u.t.last == j)
                add({Strike, "Strike again", i, j, v.p, Attack, 1, 145});
            if (!u.t.repeat && u.t.last == j && (u.id == 218 || (u.id == 338 && u.t.hit)))
                add({Strike, "Strike again", i, j, v.p, Attack, u.id == 218 ? 3 : 2, 140, 2});
            continue;
        }
        int score = 130 + std::min(40, damage({i, j, 0}, false));
        add({Strike, "Attack", i, j, v.p, Attack, pay, score});
        if (!live(i)) continue;
        if (u.id == 81 || u.id == 190) {
            int cap = u.id == 81 ? 2 : 3;
            for (int n = 1; n <= cap; n++)
                add({Strike, "Attack +" + to_string(10 * n), i, j, v.p, Attack, pay + n, score + 3 * n,
                     10 + n});
        }
        if (u.id == 330 && v.monster())
            add({Strike, "Double strike", i, j, v.p, Attack, 2, score + 10, 3});
        if (u.id == 269)
            add({Strike, "Pierce defense", i, j, v.p, Attack, 3, score + (team[v.side].bank[Defense] ? 6 : -6), 5});
        if (u.id == 326)
            add({Strike, "Double ATK", i, j, v.p, Attack, 3, score + 5, 4});
        if ((u.id == 218 || u.id == 338) && team[active].bank[Attack])
            add({Strike, "Pressure + 1 Attack", i, j, v.p, Magic, 2,
                 score + (team[v.side].bank[Defense] ? 4 : -5), 1});
    }
}
int Game::damage(Clash c, bool guard) const {
    int a = c.attacker, b = c.defender;
    const auto &u = unit[a];
    const auto &v = unit[b];
    int x = u.tribe(), y = v.tribe();
    int atk = c.rocketPower>=0?c.rocketPower:power(a, true), def = guard ? power(b, false) : 0;
    if (live(a) && u.id == 207 && y == 1)
        atk += 20;
    auto f = field();
    if (u.id == 258 || v.id == 258) {
        // Apply the other combatant's own modifiers independently of Wildheart.
        auto bonus = ddm::auras(f, a, b, {unsigned(atk), unsigned(def), guard});
        if (u.id != 258)
            atk = bonus.attack;
        if (v.id != 258)
            def = bonus.defense;
    } else {
        auto bonus = ddm::auras(f, a, b, {unsigned(atk), unsigned(def), guard});
        atk = bonus.attack;
        def = bonus.defense;
    }
    if ((v.tribes & (1 << x)) || (v.ranged > turn && dist(u.p, v.p) > 1))
        return 0;
    if (c.mode >= 11 && c.mode <= 13)
        atk += 10 * (c.mode - 10);
    if (c.mode == 4)
        atk *= 2;
    if (c.halved) atk = std::max(10,atk/2);
    if (x < 5 && y < 5 && u.id != 4 && v.id != 4) {
        if ((x + 4) % 5 == y)
            atk += 10;
        if ((y + 4) % 5 == x)
            def += 10;
    }
    return guard ? atk - def : std::max(0, atk - def);
}
void Game::rocket(int i){
    auto &u=unit[i];
    int s=u.side,d=s?-1:1,steps=0;
    ++u.t.attacks;
    while(near(u.p,u.p+d)&&open(u.p+d)){u.p+=d;++steps;}
    int p=u.p+d, j=near(u.p,p)?at(p):-1;
    if(p==home(1-s)&&near(u.p,p)){
        if(lordSafe[1-s]<=turn&&!u.noLord)clashes.push({i,-1,0});
    }else if(j>=0&&!unit[j].obstacle()){
        if(unit[j].item()){
            if(!spellItem(unit[j].id))itemStep(i,j,p);
            else if(unit[j].side!=s&&steps)kill(j);
        }else if(unit[j].side!=s){
            Clash c{i,j,0};c.rocketPower=10*steps;clashes.push(c);
        }
    }else{
        if(j>=0)unit[j].id=367;
        else if(near(u.p,p)&&!path[p]&&p!=home(s)&&freeSlot()>=0){
            path[p]=s+1;put(s,367,p);
        }
        effectDamage(i,20);
    }
}
void Game::guestKill(int victim,int victor,int actual,bool killed){
    int s=active;
    if(live(victor)){
        auto &u=unit[victor];s=u.side;
        if(u.id==382&&actual>=10)offer(382,s,victor,u.p,u.serial,actual);
        if(u.id==380&&killed)offer(380,s,victor,u.p,u.serial);
    }
    if(killed&&unit[victim].side!=s)
        for(int k=0;k<Slots;k++)if(live(k)&&unit[k].side==s&&unit[k].id==375)
            offer(375,s,k,unit[victim].p,unit[k].serial);
}
void Game::defend() {
    auto c = clashes.front();
    int i = c.attacker, j = c.defender;
    auto &u = unit[i];
    int p = j < 0 ? home(actor) : unit[j].p;
    if(c.decision==372||c.decision==383){
        int k=damage(c,c.response==Guard)<0?i:j;
        actor=unit[k].side;
        bool twin=c.decision==372;
        add({Commit,twin?"Become Cyber Twin":"Banish both",k,k,unit[k].p,Trap,twin?5:3,60});
        add({Keep,"Resolve damage",k,k,unit[k].p});
        return;
    }
    if (c.decision) {
        actor = damage(c, c.response == Guard) < 0 ? unit[j].side : u.side;
        add({Commit, "Capture instead", i, j, p, Magic, 7, 60});
        add({Keep, "Resolve damage", i, j, p});
        return;
    }
    if (count(226, actor))
        add({Cancel, "V-Tiger • negate", i, j, p, Trap, 3, j < 0 ? 200 : 50});
    extraDefense(i, j, j < 0 ? 1 : damage(c, false));
    if (j < 0) {
        add({Take, "Lose 1 heart", i, j, p});
        return;
    }
    auto &v = unit[j];
    int n = damage(c, false), m = damage(c, true);
    int cost = (doubleGuard ? 2 : 1) * (c.mode == 1 ? 2 : 1) * (v.t.tax ? 2 : 1);
    if (live(j) && v.id == 290)
        cost = 0;
    if (v.monster() && !v.noGuard && !(noWarriorGuard && v.tribe() == 1)) {
        string label = m < 0 ? "Counter for " + to_string(-m) : "Guard • " + to_string(m) + " damage";
        if (live(i) && u.id == 320 && v.id != 258)
            label += " + 10";
        add({Guard, label, i, j, p, Defense, cost, n - m - (live(i) && u.id == 320 ? 10 : 0)});
    }
    if (live(j) && v.id==381 && u.info().level>=2 && n>0)
        add({Block,"Phase shift",i,j,p,Defense,2,n+1});
    if (live(j) && n > 0 && (v.id == 282 || v.id == 333))
        add({Block, "Prevent damage", i, j, p, Defense, 3, n + 1});
    if (live(j) && v.id == 183)
        for (int k = 1; k <= (n + 9) / 10 && k <= team[actor].bank[Defense]; k++)
            add({Block, "Reduce by " + to_string(10 * k), i, j, p, Defense, k, std::min(n, k * 10)});
    if (live(j) && n > 0 && (v.id == 73 || v.id == 88)) {
        int reduction = v.id == 73 ? 20 : 30;
        add({Block, "Reduce by " + to_string(reduction), i, j, p, Defense, reduction / 10,
             std::min(n, reduction)});
    }
    if (c.mode == 5 || (live(i) && (u.id == 296 || u.id == 372)))
        std::erase_if(menu, [](const Action &a) { return a.currency == Defense && a.price > 0; });
    add({Take, "Take " + to_string(n) + " damage", i, j, p, None, 0, 1});
}
void Game::battle(Verb response, int paid) {
    auto c = clashes.front();
    int a = c.attacker, b = c.defender;
    bool accept = response == Commit;
    if (c.decision) {
        response = c.response;
        paid = c.paid;
    }
    auto ask = [&](int id) {
        auto &pending = clashes.front();
        pending.decision = id;
        pending.response = response;
        pending.paid = paid;
    };
    phase = Commands;
    if (response == Cancel ||
        (response == Block && unit[b].id != 73 && unit[b].id != 88 && unit[b].id != 183)) {
        clashes.pop();
        events = name(a) + " was stopped.";
        return;
    }
    if (b < 0) {
        clashes.pop();
        --team[actor].hearts;
        if (unit[a].id == 279)
            unit[a].t.struckLord = true;
        events = name(a) + " dealt a heart of damage!";
        return;
    }
    auto &u = unit[a];
    auto &v = unit[b];
    int n = damage(c, response == Guard);
    if (response == Block)
        n = v.id==381 ? 0 : std::max(0, n - paid * 10);
    if (v.id == 325 && v.guardTurn == turn && power(a, true) >= 30)
        n = std::min(n, std::max(0, v.hp - 10));
    int victor = n >= 0 ? a : b, victim = n >= 0 ? b : a;
    auto &fallen=unit[victim];
    if(!c.decision&&live(victim)&&(fallen.id==372||fallen.id==383)&&
       std::abs(n)>=fallen.hp&&fallen.shieldUntil<=turn&&fallen.synchronUntil<=turn&&
       team[fallen.side].bank[Trap]>=(fallen.id==372?5:3)){
        ask(fallen.id);return;
    }
    if((c.decision==372||c.decision==383)&&accept){
        clashes.pop();
        if(c.decision==372)evolve(victim,400);
        else{warp[fallen.p]=true;banish(victim);banish(victor);events="Both banished • Warp Point created";}
        return;
    }
    // Goyo replaces lethal damage before graveyard, death or revenge triggers.
    // The defender's selected guard has already been paid for exactly once.
    if (!magicLocked() && c.decision != 235 && unit[victor].id == 235 && live(victor) && unit[victim].monster() &&
        std::abs(n) >= unit[victim].hp && allowed(victor, victim) && unit[victim].shieldUntil <= turn &&
        unit[victim].synchronUntil <= turn &&
        team[unit[victor].side].bank[Magic] >= 7) {
        ask(235);
        return;
    }
    clashes.pop();
    if (c.decision == 235 && accept) {
        control(victim, unit[victor].side);
        events = name(victim) + " captured";
        return;
    }
    int attack = power(victim, true), level = unit[victim].info().level;
    bool monster = unit[victim].monster();
    if (n > 0)
        u.t.hit = true;
    int actual = unit[victim].hp;
    hurt(victim, std::abs(n), true);
    actual -= unit[victim].hp;
    events = n == 0 ? "No battle damage." : name(victim) + " lost " + to_string(actual) + " HP";
    bool killed = !unit[victim].alive();
    if(monster)guestKill(victim,victor,actual,killed);
    if (killed && monster && unit[victor].id==379 && live(victor)){
        auto &chick=unit[victor];auto &dragon=card(72);
        chick.id=72;chick.hp=dragon.hp;chick.atk=dragon.atk;chick.def=dragon.def;
        events+=" • Red-Eyes transformation";
    }
    if (killed)
        events += " • defeated";
    if (live(a) && response == Guard && u.id == 320 && v.id != 258 && v.alive()) {
        effectDamage(b, 10);
        events += " • Rose deals 10";
    }
    for (int k : {a, b})
        if (live(k) && unit[k].id == 208) {
            unit[k].atk += 10;
            unit[k].def += 10;
        }
    if (live(a) && v.monster() && allowed(a, b) &&
        ((u.id == 252 && response == Guard) || (u.id == 270 && n > 0) || u.id == 310 || u.id == 339)) {
        phase = Trigger;
        source = a;
        amount = -2;
        afterTarget = b;
    }
    if (u.alive() && v.alive() && n == 0) {
        const bool fromA = live(a) && u.id == 316 && allowed(a,b,false);
        const bool fromB = live(b) && v.id == 316 && allowed(b,a,false);
        if (fromA) offer(3160,u.side,a,v.p,-1,b);
        if (fromB) offer(3160,v.side,b,u.p,-1,a);
    }
    if (u.alive() && live(a)) {
        if (response == Guard && (u.id == 263 || u.id == 264 || u.id == 316))
            offer(u.id, active, a, u.p, -1, b);
        if (n > 0 && (u.id == 332 || u.id == 329 || u.id == 361 || u.id == 318))
            offer(u.id, active, a, u.p, -1, b);
    }
    if (killed && monster && unit[victor].alive()) {
        auto &fallen = unit[victim];
        auto &winnerUnit = unit[victor];
        if (fallen.id == 233 && fallen.silence <= turn && !fallen.copy && winnerUnit.id != 258) {
            offer(2330, fallen.side, victim, winnerUnit.p, -1, victor);
        }
        if (fallen.dark() && winnerUnit.id != 258)
            for (int h = 0; h < Slots; ++h)
                if (live(h) && unit[h].id == 300 && unit[h].side == fallen.side)
                    offer(300, fallen.side, h, winnerUnit.p, -1, victor);
        if (!live(victor)) return;
        if (winnerUnit.id == 214)
            winnerUnit.charged = true;
        if (winnerUnit.id == 304 || winnerUnit.id == 357)
            offer(winnerUnit.id, winnerUnit.side, victor, winnerUnit.id == 304 ? winnerUnit.p : fallen.p, fallen.die, victim);
        int id = unit[victor].id;
        if (id == 211 || id == 212 || id == 219 || id == 236) {
            phase = Trigger;
            source = victor;
            amount = id == 219 ? attack / 2 : 10 * level;
        }
    }
}
void Game::triggers() {
    auto &u = unit[source];
    int id = u.id;
    if (amount == -1) {
        add({Pay, "Maintain Pyramid", source, -1, u.p, Magic, 2, 10});
        return;
    }
    if (amount == -2) {
        int j = afterTarget;
        if (id == 252)
            add({Pay, "Guard backlash", source, j, unit[j].p, Magic, 3, 50});
        if (id == 270)
            add({Pay, "Bind movement", source, j, unit[j].p, Magic, 1, 50});
        if (id == 310)
            add({Pay, "Sacrifice for 10", source, j, unit[j].p, Magic, 2, unit[j].hp <= 10 ? 50 : -5});
        if (id == 339)
            add({Pay, "Erase DEF", source, j, unit[j].p, Attack, 3, 30});
        return;
    }
    if (id == 41) {
        // Choose a pair in a single transaction. A declined prompt never spends crests.
        vector<int> allies;
        for (int j = 0; j < Slots; j++)
            if (unit[j].monster() && unit[j].side == actor && allowed(source, j) &&
                unit[j].hp < unit[j].maxHp())
                allies.push_back(j);
        for (int a : allies)
            for (int b : allies)
                if (a < b)
                    add({Pay, "Heal " + square(unit[a].p) + " + " + square(unit[b].p), source, a, unit[a].p,
                         Magic, 3, 25, b});
        return;
    }
    if (id == 247)
        for (int k = 0; k < 5; k++)
            add({Pay, string("Gain 1 ") + crest[k], source, -1, u.p, None, 0, 10 - team[actor].bank[k], k});
    int least = 100000;
    if (id == 15)
        for (int i = 0; i < Slots; i++)
            if (unit[i].monster() && unit[i].side != actor)
                least = std::min(least, power(i, true));
    if (id == 55)
        for (int i = 0; i < Slots; i++)
            if (unit[i].monster() && tunnel(i)) {
                add({Pay, "Clear tunnellers", source, -1, u.p, Magic, 4, unit[i].side == actor ? -1 : 50});
                break;
            }
    if (id == 341)
        add({Pay, "Absorb fallen casters", source, -1, u.p, Magic, 3, 10});
    if (id == 336)
        add({Pay, "Deal 20 to enemies", source, -1, u.p, Magic, 6, 10});
    if (id == 236 && freeSlot() >= 0)
        for (int d : delta)
            if (near(u.p, u.p + d) && open(u.p + d))
                add({Pay, "Summon Imp", source, -1, u.p + d, Magic, 3, 50});
    for (int i = 0; i < Slots; i++) {
        auto &x = unit[i];
        if (!x.monster() || !allowed(source, i))
            continue;
        bool enemy = x.side != actor;
        if ((id == 15 && enemy && power(i, true) == least) || (id == 54 && tunnel(i)) ||
            (id == 78 && flying(i)))
            add({Pay, "Destroy", source, i, x.p, Magic, id == 54 ? 3 : 0, enemy ? 100 : -5});
        if ((id == 346 && x.tribe() == 2) || (id == 354 && enemy))
            add({Pay, "Destroy", source, i, x.p, Magic, 5, enemy ? 100 + x.hp : -10});
        if ((id == 211 || id == 212 || id == 219) && enemy && (id != 219 || dist(u.p, x.p) <= 4))
            add({Pay, "Deal " + to_string(amount), source, i, x.p, Magic, id == 219 ? 6 : 4,
                 100 + (x.hp <= amount ? 20 : 0)});
    }
}
void Game::resolveTrigger(const Action &a) {
    auto &u = unit[source];
    if (amount == -1) {
        if (a.verb == Pass)
            kill(source);
        phase = Roll;
        amount = 0;
        events = a.verb == Pass ? "Pyramid discarded." : "Pyramid maintained.";
        return;
    }
    phase = Commands;
    if (a.verb == Pass)
        return;
    events = name(source) + " • " + a.label;
    if (a.to >= 0)
        events += " • " + name(a.to);
    switch (u.id) {
    case 41:
        for (int j : {a.to, a.aux})
            unit[j].hp = std::min(unit[j].maxHp(), unit[j].hp + 10);
        break;
    case 15:
    case 54:
    case 78:
    case 346:
    case 354:
        destroyPiece(a.to);
        break;
    case 211:
    case 212:
    case 219:
        effectDamage(a.to, amount);
        break;
    case 247:
        gain(actor, Crest(a.aux), 1);
        break;
    case 252:
        effectDamage(a.to, 10);
        break;
    case 270:
        unit[a.to].stuckUntil = turn + 2;
        break;
    case 310:
        sacrifice(source);
        effectDamage(a.to, 10);
        break;
    case 339:
        unit[a.to].t.zeroDef = true;
        break;
    case 55:
        for (int j = 0; j < Slots; j++)
            if (unit[j].monster() && allowed(source, j, false) && tunnel(j))
                destroyPiece(j);
        break;
    case 236:
        put(actor, 365, a.pos);
        break;
    case 336:
        for (int j = 0; j < Slots; j++)
            if (unit[j].monster() && unit[j].side != actor && allowed(source, j, false))
                effectDamage(j, 20);
        break;
    case 341:
        graveBonus(u);
        break;
    }
}
void Game::skills(int i) {
    auto &u = unit[i];
    if (u.t.used)
        return;
    auto self = [&](string label, Crest k, int cost, int score) {
        add({Skill, label, i, i, u.p, k, cost, score});
    };
    switch (u.id) {
    case 12:
        self("Raise ATK", Attack, 1, 3);
        break;
    case 203:
        if (ddm::flight(field()[i], u.air, team[active].bank[Move], count(6)).changed)
            self(u.air ? "Land" : "Take flight", Move, 2, u.air ? 2 : -1);
        break;
    case 210:
        self("Double ATK", Attack, 5, 8);
        break;
    case 215:
        if (!u.t.attacks)
            for (int j = 0; j < Slots; j++)
                if (unit[j].monster() && near(u.p, unit[j].p) && canHit(i, j)) {
                    self("Sweep adjacent", Attack, 3, 150);
                    break;
                }
        break;
    case 227:
        if (freeSlot() >= 0)
            for (int k = 0; k < 15; k++) {
                auto &pl = team[active];
                auto &d = card(pl.deck[k]);
                if (pl.state[k] != 2 || d.kind != 4)
                    continue;
                for (int step : delta) {
                    int p = home(active) + step;
                    if (near(home(active), p) && open(p))
                        add({Skill, "Revive #" + to_string(d.id), i, -1, p, Magic, 5, 40, k});
                }
            }
        break;
    case 228:
        if (!doubleGuard)
            self("Tax all guards", Magic, 3, 5);
        break;
    case 230:
        self("Range 3", Magic, 2, 6);
        break;
    case 238:
        if (freeSlot() >= 0)
            for (int d : delta)
                if (near(u.p, u.p + d) && open(u.p + d))
                    add({Skill, "Dyna token", i, -1, u.p + d, Magic, 3, 40});
        break;
    case 252:
        if (!count(6) && !u.t.grounded)
            self("Take flight", Magic, 3, 2);
        break;
    case 339:
        self("Light movement", Magic, 3, 6);
        break;
    case 259:
        self("Raise ATK", Magic, 3, 7);
        break;
    case 278:
        self("Invert enemy stats", Magic, 8, 2);
        break;
    case 320: {
        int n = 0;
        for (auto &v : unit)
            if (v.monster() && v.side != active && v.tribe() == 4)
                n++;
        if (n > 1)
            self(to_string(n) + " attacks", Magic, 5, 35);
        break;
    }
    case 352:
        self("Chaos blast", Magic, 8, -2);
        break;
    }
    for (int j = 0; j < Slots; j++) {
        auto &v = unit[j];
        if (!v.monster() || !allowed(i, j))
            continue;
        int range = dist(u.p, v.p);
        bool enemy = v.side != active;
        auto target = [&](string label, int cost, int score, Crest k = Magic) {
            add({Skill, label, i, j, v.p, k, cost, score});
        };
        switch (u.id) {
        case 93:
            if (enemy)
                target("Deal 10 to both", 2, v.hp <= 10 ? 25 : -5);
            break;
        case 88:
            if (i != j && v.tribe() == 3)
                target("Undead +10 ATK", 4, enemy ? -1 : 15);
            break;
        case 222:
            if (range <= 2 && v.tribe() == 2)
                target("Protection", 8, enemy ? -1 : 15);
            break;
        case 270:
            if (flying(j))
                target("Ground", 2, enemy ? 30 : -1, Trap);
            break;
        case 220:
            if (range <= 3 && v.info().level <= 3)
                target("Destroy", 6, enemy ? 170 : -1);
            break;
        case 240:
        case 241:
            target(u.id == 240 ? "+20 ATK" : "+40 ATK • anti-air", u.id == 240 ? 3 : 5,
                   enemy ? -1 : 30 - range);
            break;
        case 256:
            if (enemy && range <= 3)
                target("Tax guard", 3, 10);
            break;
        case 257:
            if (enemy && range <= 3)
                target("Swap DEF", 5, v.def - u.def);
            break;
        case 260:
            if (!enemy && range == 1)
                target("Both +10 DEF", 5, 15);
            break;
        case 292:
            if (!enemy)
                target("Roll for ATK", 4, 20, Trap);
            break;
        case 322:
            if (enemy)
                target("Roll against DEF", 4, 20, Trap);
            break;
        case 334:
            if (range <= 3)
                target("Destroy", 2 + v.info().level, enemy ? 170 : -1);
            break;
        case 345:
            if (!enemy && range <= 6 && v.hp < v.maxHp())
                target("Heal 10 HP", 3, 60);
            break;
        }
    }
}
void Game::resolveSkill(const Action &a) {
    int i = a.who, j = a.to;
    auto &u = unit[i];
    u.t.used = true;
    events = name(i) + " • " + a.label;
    if (j >= 0 && i != j)
        events += " • " + name(j);
    switch (u.id) {
    case 12:
        u.atk += 10;
        break;
    case 203:
        u.air = !u.air;
        break;
    case 210:
        u.t.extraAtk += power(i, true);
        break;
    case 215:
        u.t.attacks++;
        for (int k = 0; k < Slots; k++)
            if (unit[k].monster() && near(u.p, unit[k].p) && canHit(i, k))
                clashes.push({i, k, 0});
        break;
    case 93:
        effectDamage(j, 10);
        effectDamage(i, 10);
        break;
    case 88:
        unit[j].atk += 10;
        break;
    case 222:
        unit[j].shieldUntil = turn + 2;
        break;
    case 252:
        u.t.flight = true;
        break;
    case 270:
        unit[j].t.grounded = true;
        break;
    case 339:
        u.t.light = true;
        break;
    case 220:
    case 334:
        destroyPiece(j);
        break;
    case 227:
        put(active, team[active].deck[a.aux], a.pos, a.aux);
        break;
    case 228:
        doubleGuard = true;
        break;
    case 230:
        u.t.range = 3;
        break;
    case 238:
        put(active, 364, a.pos);
        break;
    case 240:
    case 241:
        unit[j].t.extraAtk += u.id == 240 ? 20 : 40;
        if (u.id == 241)
            unit[j].t.anti = true;
        break;
    case 256:
        unit[j].t.tax = true;
        break;
    case 257:
        std::swap(u.def, unit[j].def);
        break;
    case 259:
        u.t.extraAtk += 10;
        break;
    case 260:
        u.def += 10;
        unit[j].def += 10;
        break;
    case 278:
        for (int k = 0; k < Slots; k++)
            if (unit[k].monster() && unit[k].side != active && allowed(i, k, false))
                unit[k].t.swap = !unit[k].t.swap;
        break;
    case 292:
    case 322: {
        int n = 10 * (randomDie() + 1);
        events += " • " + to_string(n);
        if (u.id == 292)
            unit[j].t.extraAtk += n;
        else
            unit[j].t.extraDef -= n;
        break;
    }
    case 320:
        u.t.limit = 0;
        for (auto &v : unit)
            if (v.monster() && v.side != active && v.tribe() == 4)
                u.t.limit++;
        break;
    case 345:
        unit[j].hp = std::min(unit[j].maxHp(), unit[j].hp + 10);
        break;
    case 352:
        for (int k = 0; k < Slots; k++)
            if (unit[k].alive() && dist(u.p, unit[k].p) <= 5 && allowed(i, k, false))
                destroyPiece(k);
        for (int k = 0; k < Slots; k++)
            if (unit[k].monster() && unit[k].side != active && allowed(i, k, false))
                effectDamage(k, 20);
        break;
    }
}
} // namespace arena
