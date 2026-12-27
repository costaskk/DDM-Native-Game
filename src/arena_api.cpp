#include "dungeon.hpp"
#include <memory>
using namespace arena;
namespace {
std::unique_ptr<Game> match;
bool sharp = true; // Relaxed play and hints use the plain estimate.
}
// Single UI-thread session. Copy values only. No C++ memory ownership crosses the ABI.
#define API extern "C" __declspec(dllexport)
API int arena_start(unsigned seed, const int *deck, int size) {
    if (!deck || size != 30)
        return 0;
    for (int i = 0; i < 30; i++)
        if (deck[i]>399 || (deck[i] >= 363 && deck[i] <= 370) || !card(deck[i]).id)
            return 0;
    match = std::make_unique<Game>(seed, deck);
    return 1;
}
API void arena_rival(int id) {
    if (match)
        match->rival = id;
}
// Changes suggestions only, never the rules or the command list.
API void arena_level(int on) { sharp = on != 0; }
API int arena_step(int command) { return match && match->step(command); }
API const char *arena_text(int command) {
    if (!match)
        return "";
    if (command < 0)
        return match->events.c_str();
    if (command >= int(match->menu.size()))
        return "";
    return match->menu[command].label.c_str();
}
API int arena_roll_odds(int *buf,int length) {
    if(!match||!buf||match->phase!=Roll||length!=int(match->menu.size())*6)return 0;
    match->rollOdds(buf);
    return 1;
}
API int arena_read(int *buf, int length) {
    if (!match || !buf || length < 640)
        return 0;
    auto &g = *match;
    int n = int(g.menu.size()), required = 640 + n * 13;
    if (length < required)
        return -required;
    int j = 0;
    for (int v : {g.turn, g.active, g.actor, int(g.phase), g.winner, n, sharp || g.actor == 0 ? g.think() : g.best(), g.chosen, g.selected,
                  g.focus, g.source})
        buf[j++] = v;
    buf[11] = g.clashes.empty() ? 0 : g.clashes.front().decision;
    buf[15] = g.rollNumber;
    j = 12;
    for (int f : g.faces)
        buf[j++] = f;
    j = 16;
    for (auto &p : g.team) {
        buf[j++] = p.hearts;
        buf[j++] = p.count;
        for (int v : p.bank)
            buf[j++] = v;
        for (int v : p.state)
            buf[j++] = v;
    }
    j = 64;
    for (int p : g.path)
        buf[j++] = p;
    j = 320;
    for (int k = 0; k < Slots; k++) {
        auto &u = g.unit[k];
        for (int v : {u.alive() ? u.id : 0, u.side, u.p, u.hp, g.power(k, true), g.power(k, false),
                      u.t.attacks, u.t.limit, int(g.flying(k)), int(g.tunnel(k)), int(u.t.used),
                      int(u.info().trait == 3 || u.t.anti), u.maxHp()})
            buf[j++] = v;
    }
    // 22 spare words after the last unit. Old rule DLLs leave this area untouched.
    for (int k = 0; k < Slots; ++k)
        buf[606+k] = g.unit[k].alive() ? g.unit[k].form : 0;
    for(int k=0;k<8;++k)buf[628+k]=0;
    for(int p=0;p<N;++p)if(g.warp[p])buf[628+p/31]|=1<<(p%31);
    j = 640;
    for (auto &a : g.menu) {
        for (int v : {int(a.verb), a.who, a.to, a.pos, int(a.currency), a.price, a.aux})
            buf[j++] = v;
        for (auto p : a.tiles)
            buf[j++] = p;
    }
    return required;
}
// Read-only estimate for the interface: damage before optional effects.
// Negative values mean the attacker takes that much from a guard. Returns 0 when unavailable.
API int arena_forecast(int command, int guard, int *result) {
    if (!match || !result || command < 0 || command >= int(match->menu.size()))
        return 0;
    const auto &a = match->menu[command];
    Clash c{a.who, a.to, a.aux};
    if (a.verb == Take || a.verb == Guard) {
        if (match->clashes.empty())
            return 0;
        c = match->clashes.front();
    } else if (a.verb != Strike)
        return 0;
    if (c.attacker < 0 || c.defender < 0 || c.attacker >= Slots || c.defender >= Slots)
        return 0;
    *result = match->damage(c, guard != 0);
    return 1;
}
