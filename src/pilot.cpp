// The computer player. It tries each command on a copy of the duel and compares
// the results. The live duel, its random numbers and the command order are only read,
// so saves and replays from earlier builds stay valid.
#include "dungeon.hpp"
namespace arena {
namespace {
constexpr int Far = 60;
// Steps to stand beside the Lord at `goal`. Other pieces block walkers.
void reach(const Game &g, int goal, const array<int, N> &on, bool open, array<int, N> &steps) {
    steps.fill(Far);
    array<int, N> line;
    int head = 0, tail = 0;
    steps[goal] = 0;
    line[tail++] = goal;
    while (head < tail) {
        int p = line[head++];
        if (!open && p != goal && on[p] >= 0)
            continue;
        for (int d : delta) {
            int q = p + d;
            if (!near(p, q) || !g.path[q] || steps[q] != Far || q == home(0) || q == home(1))
                continue;
            steps[q] = steps[p] + 1;
            line[tail++] = q;
        }
    }
}
double worth(const Game &g, int i) {
    const auto &u = g.unit[i];
    if (!u.monster())
        return u.item() ? 3 : u.id == 209 ? 25 : 1;
    double v = 14 + 5 * u.info().level + 1.2 * u.hp + 1.58 * std::max(0, u.atk) + .35 * std::max(0, u.def);
    if (g.flying(i) || g.tunnel(i))
        v += 5;
    if (u.frozen > g.turn || u.stuckUntil > g.turn)
        v *= .85;
    if (u.shieldUntil > g.turn || u.safety > g.turn)
        v += 6;
    if (u.t.zeroDef)
        v -= 2;
    return v;
}
// Useful amounts first. Hoards add little.
constexpr double first[] = {7, 5, 4, 2.4, 2}, later[] = {.5, 1.2, 1, 1, .8};
constexpr int enough[] = {6, 3, 3, 6, 4};
double purse(const Player &p) {
    double v = 0;
    for (int k = 0; k < 5; k++)
        v += first[k] * std::min(p.bank[k], enough[k]) + later[k] * std::clamp(p.bank[k] - enough[k], 0, 20);
    return v;
}
// How the board looks to `me` when the other side is about to act.
double judge(const Game &g, int me) {
    if (g.winner >= 0)
        return g.winner == 2 ? -4000 : g.winner == me ? 1e6 : -1e6;
    array<int, N> on;
    on.fill(-1);
    for (int i = 0; i < Slots; i++)
        if (g.unit[i].monster() || g.unit[i].obstacle())
            on[g.unit[i].p] = i;
    double total = 0;
    for (int side = 0; side < 2; side++) {
        const double sign = side == me ? 1 : -1;
        const auto &p = g.team[side], &q = g.team[1 - side];
        double v = 202 * p.hearts + (p.hearts > 1 ? 260 : 0) + purse(p) + 2 * p.count;
        array<int, N> walk, fly;
        reach(g, home(1 - side), on, false, walk);
        reach(g, home(1 - side), on, true, fly);
        int nearest = Far;
        double others = 0;
        for (int i = 0; i < Slots; i++) {
            const auto &u = g.unit[i];
            if (!u.alive() || u.side != side)
                continue;
            v += worth(g, i);
            if (!u.monster())
                continue;
            const bool over = g.flying(i) || g.tunnel(i);
            int steps = over ? fly[u.p] : walk[u.p];
            if (steps == Far)
                steps = fly[u.p] == Far ? dist(u.p, home(1 - side)) + 12 : fly[u.p] + 5;
            if (u.id == 368 || u.id == 116)
                steps = std::max(steps, steps == 1 ? 1 : 30);
            others += 1.5 * std::max(0, 24 - steps);
            nearest = std::min(nearest, steps);
            // Reaching the opposing Lord decides duels, so the side to act next counts for more.
            int cost = over && !g.tunnel(i) ? 2 : 1, budget = p.bank[Move] / cost + (side == me ? 2 : 1);
            if (!u.noLord || side != me) {
                double heart = q.hearts <= 1 ? 2.2 : 1;
                if (steps <= 1)
                    v += (side == me ? 70 : 190) * heart * (p.bank[Attack] ? 1 : .55);
                else if (steps - 1 <= budget)
                    v += (side == me ? 26 : 80) * heart * (p.bank[Attack] ? 1 : .55);
            }
        }
        v += 4.5 * std::max(0, 26 - nearest) + others;
        total += sign * v;
    }
    // Pieces the other side can defeat on its next turn.
    const auto &foe = g.team[1 - me];
    for (int i = 0; i < Slots; i++) {
        const auto &u = g.unit[i];
        if (!u.monster() || u.side != me)
            continue;
        for (int j = 0; j < Slots; j++) {
            const auto &w = g.unit[j];
            if (!w.monster() || w.side == me || dist(u.p, w.p) > 2 + std::min(4, foe.bank[Move]) || !g.canHit(j, i))
                continue;
            int loss = std::max(0, g.damage({j, i, 0}, g.team[me].bank[Defense] > 0));
            if (loss >= u.hp) {
                total -= (foe.bank[Attack] ? .38 : .19) * worth(g, i);
                break;
            }
        }
    }
    return total;
}
// Answer any reply windows with the plain estimate until orders resume.
void settle(Game &g) {
    for (int n = 0; n < 24 && g.winner < 0 && (g.phase == Respond || g.phase == Trigger); n++)
        if (!g.step(g.best()))
            return;
}
Game imagine(const Game &g, int command) {
    Game next = g;
    // Never look at the real dice.
    next.rng = 2463534242u + 7919u * unsigned(g.turn);
    next.step(command);
    settle(next);
    return next;
}
} // namespace
// Weigh every throw by its exact odds: crests gained, and a matching pair of Summon faces.
int Game::odds() const {
    const auto &p = team[active];
    array<array<double, 6>, 15> crests{};
    array<array<int, 6>, 15> stars{};
    array<double, 15> prize{};
    for (int j = 0; j < 15; j++) {
        const auto &c = card(p.deck[j]);
        prize[j] = 60 + (c.kind == 6 ? 0 : 14 + 5 * c.level + 1.2 * c.hp + 1.58 * c.atk + .35 * c.def);
        for (int f = 0; f < 6; f++) {
            int kind = c.faces[f] / 10, n = c.faces[f] % 10;
            if (kind == Summon)
                stars[j][f] = n;
            else if (kind < 5) {
                int low = std::clamp(enough[kind] - p.bank[kind], 0, n);
                crests[j][f] = first[kind] * low + later[kind] * (n - low);
            }
        }
    }
    const bool room = p.count < 10 && freeSlot() >= 0;
    int pick = 0;
    double top = -1;
    for (int i = 0; i < int(menu.size()); i++) {
        if (menu[i].verb != Throw)
            continue;
        int d[3], n = 0;
        for (int j = 0; j < 15; j++)
            if (menu[i].aux & (1 << j))
                d[n++] = j;
        double v = 0;
        for (int a = 0; a < 6; a++)
            for (int b = 0; b < 6; b++)
                for (int c = 0; c < 6; c++) {
                    v += crests[d[0]][a] + crests[d[1]][b] + crests[d[2]][c];
                    int x = stars[d[0]][a], y = stars[d[1]][b], z = stars[d[2]][c];
                    if (!room)
                        continue;
                    double best = 0;
                    if (x && x == y)
                        best = std::max(prize[d[0]], prize[d[1]]);
                    if (x && x == z)
                        best = std::max({best, prize[d[0]], prize[d[2]]});
                    if (y && y == z)
                        best = std::max({best, prize[d[1]], prize[d[2]]});
                    v += best;
                }
        if (v > top) {
            top = v;
            pick = i;
        }
    }
    return pick;
}
int Game::think() const {
    if (menu.empty())
        return -1;
    if (menu.size() == 1)
        return 0;
    if (phase == Roll)
        return odds();
    if (phase == Pick) {
        int pick = best();
        double top = -1e18;
        for (int i = 0; i < int(menu.size()); i++) {
            if (menu[i].verb != Select && menu[i].aux!=-77)
                continue;
            Game next = *this;
            next.rng = 1;
            next.step(i);
            if (next.phase == Place)
                next = imagine(next, next.best());
            double v = judge(next, actor);
            if (v > top) {
                top = v;
                pick = i;
            }
        }
        return pick;
    }
    if (phase != Commands && phase != Respond && phase != Trigger)
        return best();
    const int me = actor;
    int pick = -1;
    double top = -1e9;
    for (int i = 0; i < int(menu.size()); i++) {
        const auto &a = menu[i];
        double v;
        if (a.verb == End)
            v = judge(*this, me) + .4;
        else {
            Game next = imagine(*this, i);
            v = judge(next, me);
            // A step or a boost is worth what it lets that turn do next.
            if (phase == Commands && next.phase == Commands && next.active == me && next.winner < 0 && a.verb != Strike) {
                for (int j = 0; j < int(next.menu.size()); j++) {
                    const auto &b = next.menu[j];
                    if (b.verb != Strike || (a.verb == Walk && b.who != a.who))
                        continue;
                    v = std::max(v, judge(imagine(next, j), me) - .1);
                }
            }
        }
        v += a.score * .001;
        if (v > top) {
            top = v;
            pick = i;
        }
    }
    return pick;
}
} // namespace arena
