#include "dungeon.hpp"
#include <bit>
namespace arena {
void Game::roll(int mask) {
    auto &player = team[active];
    ++rollNumber;
    selected = mask;
    eligible = 0;
    ddm::Roll values{};
    int n = 0;
    events.clear();
    for (int j = 0; j < 15; j++)
        if (mask & (1 << j)) {
            int id = player.deck[j];
            int face = card(id).faces[randomDie()], level = face / 10 == Summon ? face % 10 : 0;
            if (!level && !skipCrests && !(face/10==Magic && magicLocked()))
                gain(active, Crest(face / 10), face % 10);
            if (n)
                events += "   /   ";
            events += string(crest[face / 10]) + " " + to_string(face % 10);
            rolled[n] = j;
            faces[n] = face;
            values[n++] = {unsigned(id), unsigned(level)};
        }
    eligible=matchRoll(values);
    phase = eligible ? Pick : Commands;
    if (!redo && ((!eligible && count(266, active)) || count(275, active)))
        offer(266, active, -1, -1);

    if (eligible)
        events += "    •    Summon ready";
}
int Game::matchRoll(const ddm::Roll &values) const {
    const auto &player=team[active];
    int pair=0,seen[5]{},allowedDice=0;
    for(auto die:values)if(die.crest&&++seen[die.crest]>=2)pair=die.crest;
    auto choice = ddm::dimension(field(), active, values, pair);
    if (player.count < 10 && freeSlot() >= 0 && choice.status != ddm::Choice::Failed) {
        if (choice.replace)
            allowedDice = choice.mask;
        else if (pair)
            for (int j = 0; j < 3; j++)
                if (values[j].crest == unsigned(pair))
                    allowedDice |= 1 << j;
    }
    if (!pair && seen[4] && player.count < 10 && freeSlot() >= 0)
        for (int j = 0; j < 3; j++)
            if (values[j].id == 357 && values[j].crest == 4)
                for (int k = 0; k < 15; k++)
                    if (player.deck[k] == 72 && player.state[k] == 2)
                        allowedDice |= 1 << j;
    // A reduced level is optional. Only match the rolled Summon faces.
    if(player.count<10 && freeSlot()>=0 && choice.status!=ddm::Choice::Failed && !count(209)){
        for(int j=0;j<3;j++)if(values[j].crest){
            int low=summonLevel(active,values[j].id);
            for(int k=j+1;k<3;k++)if(values[k].crest){
                int other=summonLevel(active,values[k].id);
                if(std::max(low,other)<=int(std::min(values[j].crest,values[k].crest)) &&
                   (low<int(values[j].crest)||other<int(values[k].crest)))allowedDice|=(1<<j)|(1<<k);
            }
        }
        if(player.cyberHand && (seen[3]>=2||(!count(371,active)&&seen[2]>=2)))allowedDice|=16;
    }
    // A prepared special dimension still uses a real six-square placement.
    if (player.count < 10 && freeSlot() >= 0)
        for (int k = 0; k < 15; ++k) {
            const auto &d = card(player.deck[k]);
            if (player.state[k] == 0 && d.level == 4 && d.kind != 6 &&
                ((hyperRoll && d.kind == 0) || (specialRoll && seen[3] >= 2)))
                allowedDice |= 8;
        }
    if (summoned)
        allowedDice = 0;
    return allowedDice;
}
// Score legal commands without touching the random stream, board or replay.
// Crest totals are in sixths. Summon odds count matching outcomes out of 216.
void Game::rollOdds(int *scores) const {
    auto &p=team[active];
    struct PoolDie {int gains[5]{},stars=0,level=0;};
    PoolDie dice[15]{};
    bool muted=magicLocked();
    for(int k=0;k<15;++k)for(int f:card(p.deck[k]).faces){
        int kind=f/10;
        if(kind==Summon){dice[k].stars++;dice[k].level=f%10;}
        else if(!skipCrests&&!(muted&&kind==Magic))dice[k].gains[kind]+=f%10;
    }
    Game preview=*this;
    preview.menu.clear();
    preview.layouts();
    bool canPlace=preview.menu.size()>1;
    for(auto &action:menu){
        std::fill_n(scores,6,0);
        int slots[3]{},n=0;
        for(int k=0;k<15;++k)if(action.aux&(1<<k)){
            slots[n++]=k;
            for(int c=0;c<5;c++)scores[c]+=dice[k].gains[c];
        }
        // Each die has a single summon level, possibly repeated on several faces.
        if(canPlace)for(int bits=0;bits<8;++bits){
            ddm::Roll roll{};
            int weight=1;
            for(int j=0;j<3;j++){
                int k=slots[j];auto &d=dice[k];bool star=(bits&(1<<j))!=0;
                roll[j]={unsigned(p.deck[k]),star?unsigned(d.level):0u};
                weight*=star?d.stars:6-d.stars;
            }
            if(weight&&matchRoll(roll))scores[Summon]+=weight;
        }
        scores+=6;
    }
}
void Game::layouts() {
    array<bool, N> edge{};
    for (int p = 0; p < N; p++)
        if (path[p] == active + 1)
            for (int d : delta)
                if (near(p, p + d))
                    edge[p + d] = true;
    int goal = home(1 - active);
    for (auto &net : placements()) {
        bool ok = true, joins = false;
        for (int p : net) {
            if (path[p]) {
                ok = false;
                break;
            }
            joins |= edge[p];
        }
        if (!ok || !joins)
            continue;
        int closest = 100;
        for (int p : net)
            closest = std::min(closest, dist(goal, p));
        int score = 600 - 18 * closest - 6 * dist(goal, net[0]);
        add({Unfold, "Place at " + square(net[0]), -1, -1, net[0], None, 0, score, 0, net});
    }
    std::stable_sort(menu.begin(), menu.end(), [](auto &a, auto &b) { return a.score > b.score; });
    add({Back, "Return to summon", -1, -1, -1, None, 0, -1});
}
void Game::enter(int i) {
    auto &u = unit[i];
    source = i;
    amount = 0;
    focus = u.p;
    phase = Trigger;
    if(u.id==371)++team[u.side].cyberHand;
    switch (u.id) {
    case 2:
        for (auto &x : unit)
            if (x.monster() && x.side == active && x.id != 258)
                x.hp = std::min(x.maxHp(), x.hp + 10);
        break;
    case 20:
        if (count(16) && count(17) && count(18) && count(19))
            winner = active;
        break;
    case 57:
        gain(active, Magic, 1);
        break;
    case 89:
        gain(active, Attack, 1);
        break;
    case 95:
        gain(active, Move, 1);
        break;
    case 102:
        gain(1 - active, Trap, -1);
        break;
    case 181:
        graveBonus(u);
        break;
    case 182:
        gain(active, Trap, 1);
        break;
    case 209:
        for (int j = 0; j < Slots; j++)
            if (unit[j].monster() && unit[j].id != 258) {
                if (unit[j].info().level < 4 || (unit[j].id == 296 || unit[j].tribe() == 5)) {
                    destroyPiece(j,unit[j].id == 296 || unit[j].tribe() == 5);
                }
            }
        break;
    case 213:
        for (int j = 0; j < Slots; j++)
            if (unit[j].alive() && unit[j].id == 209) {
                destroyPiece(j,true);
                break;
            }
        break;
    case 340:
        u.atk = ddm::entryAttack(field(), i, u.atk);
        break;
    }
    extraEntry(i);
}
void Game::moves(int i) {
    const auto &u = unit[i];
    int bank = team[active].bank[Move];
    if (!bank || u.id == 368 ||
        (u.tribe() == 0 && count(37) && u.lastMove + 4 > turn && u.lastMove != turn) || u.id == 116 ||
        (u.id == 133 && u.t.moved) || u.stuckUntil > turn)
        return;
    const bool fly = flying(i), dig = tunnel(i), vanish = u.id == 188 && u.safety > turn;
    int cost = u.id == 296 ? 3 : u.t.light ? 1 : fly ? 2 : 1, rate = !live(i) ? 1 : (u.id == 326 || u.id == 385) ? 2 : u.id == 337 ? 3 : 1;
    if (u.id == 243)
        cost = 1;
    if (u.id == 244)
        cost = 2;
    if (u.id == 245)
        cost = 3;
    if (live(i) && u.id == 185)
        rate = 2;
    if (live(i) && u.id == 188)
        rate = 3;
    if (u.side == 1 && rival == 95 && u.id >= 210 && u.id <= 212)
        rate = 2;
    if (count(198))
        cost *= 2;
    array<int, N> steps, goal;
    steps.fill(-1);
    goal.fill(1000);
    // Reverse path distance avoids oscillation when a corridor bends away from the Lord.
    const int dest = home(1 - active);
    std::queue<int> q;
    q.push(dest);
    goal[dest] = 0;
    while (!q.empty()) {
        int p = q.front();
        q.pop();
        for (int d : delta) {
            int b = p + d;
            if (!near(p, b) || !path[b] || goal[b] != 1000)
                continue;
            goal[b] = goal[p] + 1;
            q.push(b);
        }
    }
    auto distance = [&](int p) { return goal[p] == 1000 ? dist(p, dest) : goal[p]; };
    q.push(u.p);
    steps[u.p] = 0;
    while (!q.empty()) {
        int p = q.front();
        q.pop();
        vector<int> adjacent;
        for(int d:delta)if(near(p,p+d))adjacent.push_back(p+d);
        if(warp[p])for(int j=0;j<N;j++)if(warp[j]&&!near(j,p)&&j!=p)adjacent.push_back(j);
        for (int b : adjacent) {
            if (!path[b] || steps[b] >= 0 || b == dest || b == home(active))
                continue;
            int j = at(b);
            if (j >= 0 && !unit[j].item() && unit[j].id != 368 && !(unit[j].id == 188 && unit[j].safety > turn) && !dig && !(fly && !flying(j)))
                continue;
            int n = steps[p] + 1, price = (n + rate - 1) / rate * cost;
            if (price > bank || (u.id == 133 && n > 1))
                continue;
            steps[b] = n;
            if (j < 0 || !unit[j].item() || fly || dig || vanish)
                q.push(b);
            if (j >= 0 && (!unit[j].item() || vanish || unit[j].id == 198))
                continue;
            int score = std::min(90, 12 * (distance(u.p) - distance(b))) - price;
            if (near(dest, b))
                score += 50;
            if (near(dest, u.p))
                score = -100;
            add({Walk, "Move to " + square(b), i, -1, b, Move, price, score});
        }
    }
}
void Game::finishTurn() {
    for (auto &u : unit) {
        if (u.form == 2 || (u.form == 1 && u.safety <= turn + 1)) {
            u.id = 245;
            if (u.form == 2) {
                u.atk = std::max(0, u.atk + card(245).atk - card(296).atk);
                u.def += card(245).def - card(296).def;
            }
            u.form = 0;
        }
        u.t = {};u.gearShield=false;if(u.id==400)u.t.limit=2;
        u.noLord = u.noStrike = u.noGuard = u.charged = u.pierced = false;
    }
    if (active == 1) {
        agniPower = 0;
        ponixUsed = false;
    }
    skipCrests = redo = hyperRoll = specialRoll = noWarriorGuard = summoned = false;
    doubleGuard = false;
    returnOffered=false;flights.clear();
    active = 1 - active;
    actor = active;
    turn++;
    phase = Roll;
    selected = eligible = 0;
    chosen = -1;
    events = "Choose three dice for your roll.";
    if (turn > 240) {
        winner = team[0].hearts == team[1].hearts ? 2 : team[0].hearts > team[1].hearts ? 0 : 1;
        return;
    }
    for (int j = 0; j < Slots; j++)
        if (unit[j].alive() && unit[j].id == 209 && unit[j].side == active)
            offer(209, active, j, unit[j].p);
    startEffects();
}
void Game::options() {
    for (;;) {
        menu.clear();
        if(targetPending){
            int k=targeted.to;
            add({StopTarget,"Negate "+targeted.label,k,targeted.who,unit[k].p,Trap,3,45});
            add({AllowTarget,"Allow effect",k,targeted.who,unit[k].p});
            return;
        }
        reconcile();
        if (protectMenu()) return;
        for (int s = 0; s < 2; s++)
            if (team[s].hearts <= 0)
                winner = 1 - s;
        if (winner >= 0) {
            phase = Finished;
            return;
        }
        actor = active;
        if (phase == Trigger && !answering) {
            if (unit[source].alive()) {
                actor = unit[source].side;
                triggers();
                if (!menu.empty()) {
                    add({Pass, amount == -1 ? "Discard Pyramid" : "Decline effect", -1, -1, -1, None, 0, 0});
                    return;
                }
                if (amount == -1) {
                    kill(source);
                    phase = Roll;
                    continue;
                }
            }
            phase = Commands;
            continue;
        }
        while (!notices.empty()) {
            if (!answering) resumePhase = phase;
            actor = notices.front().side;
            extraTriggers();
            if (!menu.empty()) {
                answering = true;
                source = notices.front().index;
                phase = Trigger;
                add({Decline, notices.front().id == 209 ? "Discard Pyramid" : "Decline effect"});
                return;
            }
            notices.pop();
        }
        actor = active;
        if (!clashes.empty()) {
            auto c = clashes.front();
            if (!unit[c.attacker].alive() || (c.defender >= 0 && !unit[c.defender].alive())) {
                clashes.pop();
                continue;
            }
            phase = Respond;
            actor = c.defender < 0 ? 1 - active : unit[c.defender].side;
            defend();
            return;
        }
        if (ending) {
            if(!returnOffered&&!flights.empty()){
                returnOffered=true;
                for(auto f:flights)offer(385,f.side,-1,home(f.side),f.die,f.owner);
                continue;
            }
            ending = false;
            finishTurn();
            continue;
        }
        auto &pl = team[active];
        if (phase == Roll) {
            // Special summons may use more than the ordinary ten placements.
            if (std::count(pl.state.begin(), pl.state.end(), 0) < 3) {
                phase = Commands;
                events = "Fewer than three available dice. Proceed to orders.";
                continue;
            }
            // Selecting actual pool indices matters even for duplicate dice.
            for (int i = 0; i < 15; i++)
                if (!pl.state[i])
                    for (int j = i + 1; j < 15; j++)
                        if (!pl.state[j])
                            for (int k = j + 1; k < 15; k++)
                                if (!pl.state[k]) {
                                    int mask = (1 << i) | (1 << j) | (1 << k), score = 0, lv[5]{};
                                    for (int d : {i, j, k}) {
                                        auto &c = card(pl.deck[d]);
                                        lv[c.level]++;
                                        for (int f : c.faces) {
                                            int type = f / 10;
                                            if (type < 5)
                                                score += f % 10 *
                                                         (type == Move     ? pl.bank[Move] < 4 ? 6 : 2
                                                          : type == Attack ? pl.bank[Attack] < 2 ? 5 : 1
                                                          : type == Magic  ? 2
                                                                           : 1);
                                        }
                                    }
                                    if (pl.count < 10)
                                        for (int l = 1; l < 5; l++)
                                            if (lv[l] > 1)
                                                score +=
                                                    (lv[l] == 3 ? 3 : 1) * (6 - l) * (pl.count < 3 ? 10 : 3);
                                    add({Throw, "Roll dice", -1, -1, -1, None, 0, score, mask});
                                }
            return;
        }
        if (phase == Pick) {
            if (eligible & 8)
                for (int k = 0; k < 15; ++k) {
                    auto &d = card(pl.deck[k]);
                    bool hyper = hyperRoll && d.kind == 0;
                    bool eater = specialRoll && std::count(faces.begin(), faces.end(), 53) >= 2;
                    if (pl.state[k] == 0 && d.level == 4 && d.kind != 6 && (hyper || eater))
                        add({Select, string(hyper ? "Synchron • " : "Level Eater • ") + d.name,
                             -1, -1, -1, None, 0, 180, k});
                }
            for (int j = 0; j < 3; j++)
                if (eligible & (1 << j)) {
                    int d = rolled[j];
                    auto &c = card(pl.deck[d]);
                    if ((eligible & 8) && c.level == 4 && c.kind != 6 &&
                        ((hyperRoll && c.kind == 0) || (specialRoll && std::count(faces.begin(), faces.end(), 53) >= 2)))
                        continue;
                    add({Select, c.name, -1, -1, -1, None, 0, c.atk * 2 + c.hp + c.def, d});
                }
            if(eligible&16)add({Select,"Cyber Dragon • hand",-1,-1,-1,None,0,95,-1});
            // The replacement needs a summon that could actually be placed.
            bool checkedLayout=false,legalLayout=false;
            for(int i=0;i<Slots;i++)if(live(i)&&unit[i].side==active&&(unit[i].id==389||unit[i].id==391)){
                if(!checkedLayout){
                    checkedLayout=true;
                    auto choices=std::move(menu);
                    menu.clear();layouts();legalLayout=menu.size()>1;
                    menu=std::move(choices);
                }
                if(!legalLayout)break;
                int lv=unit[i].info().level;
                bool match=std::any_of(menu.begin(),menu.end(),[&](const Action &a){
                    if(a.verb!=Select)return false;
                    int id=a.aux<0?371:pl.deck[a.aux];
                    return card(id).kind!=6 && card(id).level==lv;
                });
                if(match)add({Extra,string("Advance to ")+card(unit[i].id+1).name,i,-1,unit[i].p,None,0,100,-77});
            }
            add({Skip, "Skip summon"});
            return;
        }
        if (phase == Place) {
            layouts();
            if (menu.size() > 1)
                return;
            menu.clear();
            events = "No legal path remains. Proceed to orders.";
        }
        phase = Commands;
        for (int i = 0; i < Slots; i++)
            if (unit[i].monster() && unit[i].side == active) {
                if (unit[i].frozen > turn)
                    continue;
                if (!unit[i].noStrike && unit[i].attackLock <= turn)
                    strikes(i);
                if (live(i)) {
                    skills(i);
                    if (!unit[i].t.used)
                        extraSkills(i);
                }
                moves(i);
            }
        extraOptions();
        add({End, "End turn", -1, -1, -1, None, 0, 1});
        return;
    }
}
bool Game::step(int index) {
    if (index < 0 || index >= int(menu.size()))
        return false;
    auto a = menu[index];
    if (a.price) {
        auto &bank = team[actor].bank[a.currency];
        if (bank < a.price)
            return false;
        bank -= a.price;
    }
    focus = a.pos;
    if(a.verb==StopTarget||a.verb==AllowTarget){
        targetPending=false;actor=targetActor;phase=targetPhase;source=targetSource;
        if(a.verb==StopTarget){
            if(targeted.verb==Pay)resolveTrigger({Pass,"Negated"});
            else if(targeted.verb==Prompt){phase=resumePhase;answering=false;notices.pop();}
            else if(targeted.verb==Extra)unit[targeted.who].t.used=true;
            events=name(a.who)+" negated "+targeted.label;
            options();return true;
        }
        a=targeted;focus=a.pos;
    }else if(cancelTarget(a)){options();return true;}
    if ((a.verb == Extra || a.verb == Skill) && a.who >= 0 && unit[a.who].id != 328 &&
        team[1 - active].bank[Trap] >= 4)
        for (int k = 0; k < Slots; k++)
            if (live(k) && unit[k].id == 362 && unit[k].side != active) {
                waiting = a;
                offer(362, 1 - active, k, unit[k].p, -1, a.who);
                options();
                return true;
            }
    switch (a.verb) {
    case StopTarget:case AllowTarget:return false; // resolved before dispatch
    case Protect:
    case AcceptLoss:
        protect(a);
        break;
    case Extra:
        resolveExtra(a);
        break;
    case React:
        respondExtra(a);
        break;
    case Prompt:
    case Decline: {
        auto notice = notices.front();
        phase = resumePhase;
        if (a.verb == Prompt)
            resolvePrompt(a);
        else if (notice.id == 209) kill(notice.index);
        else if (notice.id == 362) {
            actor = active;
            if (waiting.verb == Extra)
                resolveExtra(waiting);
            else
                resolveSkill(waiting);
        }
        answering = false;
        notices.pop();
        break;
    }
    case Throw:
        roll(a.aux);
        break;
    case Select:
        chosen = a.aux;
        phase = Place;
        break;
    case Unfold: {
        for (int p : a.tiles)
            path[p] = active + 1;
        int i = put(active, chosen<0?371:team[active].deck[chosen], a.pos, chosen);
        if(chosen<0)--team[active].cyberHand;
        if (hyperRoll && unit[i].tribe() == 0 && unit[i].info().level == 4)
            unit[i].synchronUntil = turn + 3;
        team[active].count++;
        summoned = true;
        events = name(i) + " summoned at " + square(a.pos);
        enter(i);
        break;
    }
    case Back:
        phase = Pick;
        break;
    case Skip:
        phase = Commands;
        break;
    case Walk:
        unit[a.who].t.moved = true;
        unit[a.who].lastMove = turn;
        events = name(a.who) + " moved to " + square(a.pos);
        itemStep(a.who, at(a.pos), a.pos);
        break;
    case End:
        ending = true;
        for (int i = 0; i < Slots; ++i)
            if (live(i) && unit[i].id == 283 && unit[i].side != active && !unit[i].usedOnce)
                offer(283, 1-active, i, unit[i].p);
            else if (live(i) && unit[i].id == 279 && unit[i].side == active && unit[i].t.struckLord)
                offer(279, active, i, unit[i].p);
        break;
    case Strike: {
        auto &u = unit[a.who];
        if (active == 1 && rival == 96 && !lordUsed && count(239) &&
            team[1].bank[Attack] >= 4 + (a.aux == 1)) {
            team[1].bank[Attack] -= 4;
            u.t.extraAtk += 10 * count(239);
            lordUsed = true;
        }
        if (a.aux == 1)
            --team[active].bank[Attack];
        u.t.attacks++;
        u.t.hit = false;
        u.t.last = a.to;
        if (a.aux == 2)
            u.t.repeat = true;
        clashes.push({a.who, a.to, a.aux});
        if (a.aux == 3)
            clashes.push({a.who, a.to, 0});
        events = name(a.who) + " attacks " + name(a.to);
        break;
    }
    case Commit:
    case Keep:
    case Take:
    case Guard:
    case Block:
    case Cancel:
        battle(a.verb, a.price);
        break;
    case Skill:
        resolveSkill(a);
        break;
    case Pay:
    case Pass:
        resolveTrigger(a);
        break;
    }
    options();
    return true;
}
} // namespace arena
