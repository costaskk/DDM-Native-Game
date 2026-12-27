#pragma once
#include "rules.hpp"
#include <cmath>
#include <cstdint>
#include <map>
#include <numeric>
#include <queue>
#include <set>
#include <string>
#include <tuple>
#include <vector>

namespace arena {
using std::array;
using std::string;
using std::to_string;
using std::vector;
constexpr int W = 19, H = 13, N = W * H, Slots = 22;
constexpr int home(int side) { return W * 6 + (side ? W - 1 : 0); }
constexpr int dist(int a, int b) { return std::abs(a % W - b % W) + std::abs(a / W - b / W); }
constexpr int delta[] = {-1, 1, -W, W};
inline bool near(int a, int b) { return a >= 0 && a < N && b >= 0 && b < N && dist(a, b) == 1; }
inline string square(int p) { return string(1, 'A' + p % W) + to_string(p / W + 1); }
enum Crest { Move, Attack, Defense, Magic, Trap, Summon, None };
constexpr const char *crest[] = {"Move", "Attack", "Defense", "Magic", "Trap", "Summon", ""};
struct Definition {
    int id;
    const char *name;
    int level, kind, hp, atk, def, trait;
    int faces[6];
};
constexpr Definition catalog[] = {
#include "catalog.inc"
#include "guests.inc"
    {400,"Cyber Twin Dragon",4,0,50,30,20,0,{}},
    {401,"Insect Token",1,2,10,10,10,0,{}},
    {363, "Ponix Token", 1, 2, 10, 0, 10, 0, {}},      {366, "Obstacle", 1, 6, 10, 0, 0, 0, {}},
    {367, "Shelled Ground", 1, 6, 10, 0, 0, 0, {}},    {368, "Crystal Token", 1, 4, 20, 0, 0, 0, {}},
    {369, "Disciple Token", 2, 4, 20, 20, 20, 0, {}},  {370, "Rose Token", 1, 4, 10, 0, 10, 0, {}},
    {364, "Dyna Dude Token", 3, 1, 20, 20, 20, 0, {}}, {365, "Imp Token", 2, 4, 10, 10, 10, 1, {}}};
inline const Definition &card(int id) {
    static const auto index = [] {
        array<Definition, 402> table{};
        for (auto d : catalog)
            table[d.id] = d;
        return table;
    }();
    return index[id >= 0 && id < 402 ? id : 0];
}
// Generate the 64 distinct orientations of the eleven cube nets. Grow a
// connected patch by folding an orthonormal frame over each candidate edge.
// A square cannot reuse a cube face or meet a second edge in the flat net.
using Net = array<int, 6>;
struct Face {
    int p, n, r, d;
};
inline void grow(vector<Face> &patch, std::set<Net> &found) {
    int size = int(patch.size());
    if (size == 6) {
        Net net;
        int left = 20, top = 20;
        for (auto f : patch) {
            left = std::min(left, f.p % W);
            top = std::min(top, f.p / W);
        }
        for (int i = 0; i < 6; i++)
            net[i] = patch[i].p - left - top * W;
        std::sort(net.begin(), net.end());
        found.insert(net);
        return;
    }
    for (int i = 0; i < size; i++) {
        auto [p, n, r, d] = patch[i];
        for (auto f :
             {Face{p - 1, -r, n, d}, Face{p + 1, r, -n, d}, Face{p - W, -d, r, n}, Face{p + W, d, r, -n}}) {
            bool ok = true;
            for (auto a : patch)
                if (a.n == f.n || a.p == f.p || (a.p != p && near(a.p, f.p)))
                    ok = false;
            if (ok) {
                patch.push_back(f);
                grow(patch, found);
                patch.pop_back();
            }
        }
    }
}
inline const vector<Net> &placements() {
    static const vector<Net> all = [] {
        std::set<Net> nets;
        vector<Face> patch{{N / 2, 1, 2, 3}};
        grow(patch, nets);
        vector<Net> result;
        for (Net net : nets) {
            int width = 0, h = 0, degree = -1, center = 0;
            for (int p : net) {
                width = std::max(width, p % W + 1);
                h = std::max(h, p / W + 1);
                int n = 0;
                for (int q : net)
                    n += near(p, q);
                if (n > degree) {
                    degree = n;
                    center = p;
                }
            }
            std::swap(net[0], *std::find(net.begin(), net.end(), center));
            for (int y = 0; y + h <= H; y++)
                for (int x = 0; x + width <= W; x++) {
                    Net a = net;
                    for (int &p : a)
                        p += y * W + x;
                    result.push_back(a);
                }
        }
        return result;
    }();
    return all;
}

struct Piece {
    int id = 0, side = 0, p = -1, die = -1, hp = 0, atk = 0, def = 0;
    bool partner = false, air = false;
    int shieldUntil = 0, stuckUntil = 0;
    struct Turn {
        int attacks = 0, extraAtk = 0, extraDef = 0, limit = 1, range = 1, last = -1;
        bool struckLord = false, moved = false, grounded = false, light = false, zeroDef = false, flight = false, used = false,
             anti = false, swap = false, tax = false, repeat = false, hit = false;
    } t;
    std::set<int> thorns;
    int attackLock = 0, ward = 0, maxBonus = 0, form = 0;
    int original = -1, frozen = 0, silence = 0, lastMove = -10, safety = 0, ranged = 0, tribes = 0,
        guardTurn = -1;
    bool copy = false, fusion = false, zombie = false, usedOnce = false;
    bool noLord = false, noStrike = false, noGuard = false, charged = false, pierced = false;
    int synchronUntil = 0, serial = 0;
    bool gearShield=false;
    int tribe() const { return zombie ? 3 : info().kind; }
    bool alive() const { return hp > 0; }
    bool item() const { return id >= 192 && id <= 201; }
    bool obstacle() const { return id == 366 || id == 367; }
    bool dark() const {
        return (id >= 246 && id <= 254) || id == 277 || id == 279 || id == 300 || id == 301 || id == 303 ||
               id == 317 || id == 324;
    }
    const Definition &info() const { return card(id); }
    bool monster() const { return alive() && id != 209 && !item() && !obstacle(); }
    int maxHp() const { return info().hp + maxBonus + (partner ? 10 : 0); }
};
struct Player {
    array<int, 15> deadAt{}, deadTurn{}, returned{};
    int cyberHand=0;
    int hearts = 3, count = 0;
    array<int, 5> bank{};
    array<int, 15> deck{}, state{}; // available, deployed, graveyard
};
enum Phase { Roll, Pick, Place, Commands, Respond, Trigger, Finished };
enum Verb {
    Throw,
    Select,
    Unfold,
    Skip,
    Walk,
    Strike,
    Skill,
    End,
    Take,
    Guard,
    Cancel,
    Block,
    Pay,
    Pass,
    Back,
    Extra,
    React,
    Prompt,
    Decline,
    Commit,
    Keep,
    Protect,
    AcceptLoss, StopTarget, AllowTarget
};
struct Action {
    Verb verb;
    string label;
    int who = -1, to = -1, pos = -1;
    Crest currency = None;
    int price = 0, score = 0, aux = 0;
    Net tiles{};
};
struct Clash {
    int attacker, defender, mode;
    bool redirected = false;
    int decision = 0;
    Verb response = Take;
    int paid = 0;
    bool halved = false;
    int rocketPower=-1;
}; // -1 targets the opposing Lord
struct Game {
    uint32_t rng;
    array<Player, 2> team{};
    array<Piece, Slots> unit{};
    array<int, N> path{};
    int turn = 1, active = 0, actor = 0, winner = -1;
    Phase phase = Roll;
    int selected = 0, chosen = -1, eligible = 0;
    array<int, 3> rolled{}, faces{};
    int source = -1, amount = 0, afterTarget = -1;
    bool doubleGuard = false, ending = false;
    int rollNumber = 0;
    std::queue<Clash> clashes;
    vector<Action> menu;
    string events = "Choose three dice. Match two Summon faces of the same level.";
    int focus = -1;
    struct Notice {
        int id, side, index, pos, die, target;
    };
    std::queue<Notice> notices;
    struct Threat {
        int side, target, serial, amount;
        bool destroy=false, heart=false;
        int rebate=-1;
    };
    int lastSerial=0,savedSource=-1;
    bool protecting=false;
    Phase beforeProtection=Commands;
    std::queue<Threat> threats;
    bool intercepts(const Threat &,bool);
    bool protectMenu();
    void applyThreat(const Threat &,int);
    void protect(const Action &);
    void threat(Threat);
    void loseHeart(int side){threat({side,-1,0,1});}
    void effectDamage(int i,int amount){
        if (unit[i].alive() && amount>0) threat({unit[i].side,i,unit[i].serial,amount});
    }
    void destroyPiece(int i,bool heart=false,int rebate=-1){
        if (unit[i].alive()) threat({unit[i].side,i,unit[i].serial,0,true,heart,rebate});
    }
    Action waiting{};
    array<bool,N> warp{};
    struct ReturnFlight {int side,die,owner;};
    vector<ReturnFlight> flights;
    bool returnOffered=false;
    static bool construct(int id){
        switch(id){
            case 371:case 372:case 374:case 385:case 387:case 388:case 400:
            case 179:case 180:case 240:case 241:case 242:return true;
            default:return false;
        }
    }
    int summonLevel(int side,int id) const{
        if(id==371&&!count(371,side))return 2;
        if(id!=374)return card(id).level;
        int n=0;
        for(int k=0;k<15;k++)if(team[side].state[k]==2&&construct(team[side].deck[k]))++n;
        return std::max(1,4-n/3);
    }
    bool magicLocked() const{return count(393)>0;}
    bool spellItem(int id) const{return id==192||id==195||id==199||id==200;}
    bool spellMuted(int pos) const{
        if(magicLocked())return true;
        for(int k=0;k<Slots;k++)if(unit[k].id==392&&live(k)&&dist(unit[k].p,pos)<=5)return true;
        return false;
    }
    bool beastShield(int i) const{return unit[i].tribe()==2&&count(375,unit[i].side)>0;}
    void evolve(int i,int id){
        auto &u=unit[i];auto &c=card(id);
        u.id=id;u.hp=c.hp;u.atk=c.atk;u.def=c.def;u.maxBonus=0;
        u.t.limit=id==400?2:1;
        events=string(c.name)+" at "+square(u.p);
    }
    void banish(int i){
        auto &u=unit[i];
        if(u.id==385&&live(i))flights.push_back({u.side,u.die,owner(i)});
        if(u.die>=0)team[owner(i)].state[u.die]=3;
        u.hp=0;
    }
    void rocket(int i);
    void guestKill(int victim,int victor,int actual,bool killed);
    bool cancelTarget(const Action &a);
    bool targetPending=false;
    Action targeted{};
    Phase targetPhase=Commands;
    int targetActor=0,targetSource=-1;

    bool summoned = false, answering = false, redo = false, skipCrests = false, noWarriorGuard = false,
         specialRoll = false, hyperRoll = false;
    Phase resumePhase = Commands;
    int rival = 0, agniPower = 0;
    bool lordUsed = false, ponixUsed = false;
    int sanctuary[2]{}, lordSafe[2]{};
    bool live(int i) const {
        return i >= 0 && i < Slots && unit[i].alive() && unit[i].silence <= turn && !unit[i].copy;
    }
    int owner(int i) const { return unit[i].original < 0 ? unit[i].side : unit[i].original; }
    void extraSkills(int i);
    void extraOptions();
    void resolveExtra(const Action &);
    void itemStep(int, int, int);
    void onDeath(int);
    void respondExtra(const Action &);
    void extraDefense(int, int, int);
    void extraEntry(int);
    void extraTriggers();
    void resolvePrompt(const Action &);
    void startEffects();
    void offer(int id, int side, int i, int p, int die = -1, int target = -1) {
        notices.push({id, side, i, p, die, target});
    }
    void returnDie(int i) {
        auto &v = unit[i];
        if (v.die >= 0)
            team[owner(i)].state[v.die] = 0;
        v.hp = 0;
    }
    void control(int i, int side) {
        auto &v = unit[i];
        v.side = side;
        v.noStrike = true;
    }
    int revive(int side, int slot, int pos, bool slow = true) {
        if (slot < 0 || slot >= 15 || team[side].state[slot] != 2 || !open(pos))
            return -1;
        int k = put(side, team[side].deck[slot], pos, slot);
        if (k >= 0)
            unit[k].noLord = slow;
        return k;
    }
    Game(uint32_t seed, const int *deck) : rng(seed ? seed : 1) {
        for (int i = 0; i < 30; i++)
            team[i / 15].deck[i % 15] = deck[i];
        path[home(0)] = 1;
        path[home(1)] = 2;
        options();
    }
    int randomDie() {
        uint32_t n;
        do {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;
            n = rng;
        } while (n > 4294967292u);
        return (n - 1) % 6;
    }
    int at(int p) const {
        for (int i = 0; i < Slots; i++)
            if (unit[i].alive() && unit[i].p == p)
                return i;
        return -1;
    }
    bool open(int p) const { return p >= 0 && p < N && path[p] && p != home(0) && p != home(1) && at(p) < 0; }
    int freeSlot() const {
        for (int i = 0; i < Slots; i++)
            if (!unit[i].alive())
                return i;
        return -1;
    }
    int count(int id, int side = -1) const {
        int n = 0;
        for (auto &u : unit)
            if (u.alive() && !u.copy && u.silence <= turn && (u.id == id || (id==1 && u.id==373)) && (side < 0 || side == u.side))
                n++;
        return n;
    }
    bool flying(int i) const {
        return !unit[i].t.grounded && (unit[i].air || unit[i].t.flight || (live(i) && unit[i].info().trait == 1)) &&
               !count(6);
    }
    bool tunnel(int i) const {
        return live(i) && unit[i].info().trait == 2 && !count(7) && !count(343, 1 - unit[i].side);
    }
    bool allowed(int a, int b, bool targeted = true) const {
        auto &u = unit[a];
        auto &v = unit[b];
        if (v.side != u.side &&
            (v.ward > turn || v.safety > turn || (v.ranged > turn && dist(u.p, v.p) > 1) ||
             (targeted && (sanctuary[v.side] > turn || (v.tribe() == 0 && count(177))))))
            return false;
        if (!v.alive() || v.id == 258 || (live(b) && v.id == 276 && u.tribe() == 0))
            return false;
        if (targeted && u.side != v.side && v.tribe() == 4 && count(297, v.side) > (v.id == 297))
            return false;
        return true;
    }
    ddm::Field field() const {
        ddm::Field f{};
        for (int i = 0; i < Slots; i++) {
            auto &u = unit[i];
            auto &c = u.info();
            if (u.alive())
                f[i] = {unsigned(live(i) ? (u.id == 305 && u.charged ? 134 : u.id) : 0),
                        unsigned(u.side),
                        unsigned(c.level),
                        unsigned(u.tribe()),
                        c.trait == 2,
                        u.hp};
        }
        return f;
    }
    string name(int i) const { return i < 0 ? "Monster Lord" : unit[i].info().name; }
    int power(int i, bool atk) const {
        auto &u = unit[i];
        if (u.id == 370) return atk ? 0 : 10;
        int kind = u.tribe();
        int n = (atk != u.t.swap ? u.atk : u.def) + (atk ? u.t.extraAtk : u.t.extraDef);
        if (atk && live(i) && u.id==380) n += std::max(0,(u.info().hp-u.hp)/10)*10;
        if (atk && kind==0 && u.alive())
            for (int j=0;j<Slots;j++)
                if (unit[j].id==378 && live(j) && dist(u.p,unit[j].p)<=3) n+=10;
        if (atk && u.synchronUntil > turn) n += 20;
        if (u.id != 258 && kind < 5) {
            const int boosts[2][5] = {{136, 157, 63, 33, 25}, {96, 40, 52, 27, 139}};
            n += 10 * count(boosts[atk][kind]);
        }
        if (u.dark() && u.alive())
            n += 10 * count(251, u.side);
        if (atk && u.side == 1 && rival == 102)
            n += agniPower;
        if (live(i) && atk && u.id == 237)
            n += 10 * count(364);
        if (live(i) && atk && u.id == 206 && count(205))
            n += 10;
        if (live(i) && !atk && u.id == 204 && count(206))
            n += 10;
        return !atk && u.t.zeroDef ? 0 : std::max(0, n);
    }
    int put(int side, int id, int p, int die = -1) {
        int i = freeSlot();
        if (i < 0 || !open(p))
            return -1;
        auto &c = card(id);
        unit[i] = Piece{id, side, p, die, c.hp, c.atk, c.def, false, false, 0, 0, {}, {}};
        unit[i].original = side;
        unit[i].serial = ++lastSerial;
        if(id==400)unit[i].t.limit=2;
        if (side == 1 && rival == 96 && id == 239) {
            unit[i].maxBonus = 10;
            unit[i].hp += 10;
        }
        if (unit[i].item())
            unit[i].hp = 1;
        if (die >= 0)
            team[side].state[die] = 1;
        return i;
    }
    // Offering a piece is a cost. A destruction shield cannot leave the
    // paid piece occupying the square reserved for its replacement.
    void sacrifice(int i) { kill(i, false, true); }
    void kill(int i, bool combat = false, bool offered = false) {
        auto &u = unit[i];
        if (!u.alive())
            return;
        if(!combat&&!offered&&beastShield(i))return;
        if (!offered && ((live(i) && u.id == 208 && !combat) || u.shieldUntil > turn || (combat && u.synchronUntil > turn)))
            return;
        u.hp = 0;
        if (u.die >= 0) {
            auto &t = team[owner(i)];
            t.state[u.die] = 2;
            t.deadAt[u.die] = u.p;
            t.deadTurn[u.die] = turn;
        }
        if (!u.copy && u.silence <= turn)
            onDeath(i);
    }
    void hurt(int i, int n, bool combat = false) {
        auto &u = unit[i];
        if (n < u.hp)
            u.hp -= n;
        else {
            kill(i, combat);
            if(!combat&&u.alive()&&beastShield(i)){u.hp=std::min(u.hp,10);return;}
            if (u.alive())
                u.hp = live(i) && u.id == 208 && !combat ? std::max(1, u.hp - n) : std::min(10, u.hp);
        }
    }
    void graveBonus(Piece &u) {
        for (auto &player : team)
            for (int i = 0; i < 15; i++)
                if (player.state[i] == 2) {
                    auto &d = card(player.deck[i]);
                    if (d.kind == 4) {
                        u.atk += d.atk;
                        u.def += d.def;
                    }
                }
    }
    void reconcile() {
        for (int i = 0; i < Slots; i++) {
            auto &u = unit[i];
            if (!u.alive() || (u.id != 205 && u.id != 349))
                continue;
            bool next = live(i) && count(u.id == 205 ? 204 : 348) > 0;
            if (next != u.partner) {
                u.partner = next;
                if (next)
                    u.hp += 10;
                else
                    hurt(i, 10);
            }
        }
    }
    void add(Action a) {
        if(a.currency==Magic&&a.price>0&&magicLocked())return;
        if (a.price > 0 && team[actor].bank[a.currency] < a.price)
            return;
        menu.push_back(std::move(a));
    }
    void gain(int side, Crest k, int n) {
        if (skipCrests && side == active && n > 0) return;
        auto &v = team[side].bank[k];
        v = std::clamp(v + n, 0, 99);
    }
    void roll(int mask);
    int matchRoll(const ddm::Roll &values) const;
    void rollOdds(int *scores) const;
    void layouts();
    void enter(int i);
    void moves(int i);
    bool canHit(int i, int j) const;
    void strikes(int i);
    void skills(int i);
    void resolveSkill(const Action &a);
    void triggers();
    void resolveTrigger(const Action &a);
    void defend();
    void battle(Verb response, int paid);
    int damage(Clash c, bool guard) const;
    void finishTurn();
    void options();
    bool step(int index);
    // The plain estimate, and the computer player built on it (pilot.cpp).
    int think() const;
    int odds() const;
    int best() const {
        if (menu.empty())
            return -1;
        int idx = 0;
        for (int i = 1; i < int(menu.size()); i++)
            if (menu[i].score > menu[idx].score)
                idx = i;
        return idx;
    }
};
} // namespace arena
