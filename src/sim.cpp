#include "dungeon.hpp"
#include <cassert>
#include <cstdio>
using namespace arena;
int main(int argc, char **argv) {
    int deck[] = {2, 57, 343, 239, 326, 14, 345, 347, 348, 349, 203, 240, 340, 1,   354,
                  2, 57, 343, 239, 326, 6,  215, 257, 260, 258, 203, 236, 337, 220, 296};
    int wins[3]{}, timeouts = 0, steps = 0, turns = 0;
    for (int n = 1; n <= (argc > 1 ? std::atoi(argv[1]) : 40); n++) {
        if (argc > 3) {
            unsigned r = n;
            for (int &id : deck) {
                r = r * 1664525u + 1013904223u;
                id = catalog[(r >> 8) % (std::size(catalog) - 8)].id;
            }
        }
        Game g(n * 1234567u, deck);
        if (argc > 3)
            g.rival = std::array<int, 4>{95, 96, 97, 102}[n % 4];
        int k = 0;
        while (g.winner < 0) {
            int best = g.best();
            assert(best != -1);
            if (argc == 3 && n == 1)
                printf("%d %d %d %s %d\n", g.turn, g.actor, g.phase, g.menu[best].label.c_str(),
                       g.menu[best].who);
            if (g.phase == Place && g.menu[best].verb == Back) {
                assert(g.step(best));
                best = int(g.menu.size()) - 1;
            }
            assert(g.step(best));
            assert(++k < 3000);
            for (auto &p : g.team) {
                for (auto v : p.bank)
                    assert(v >= 0 && v <= 99);
                assert(p.count <= 10);
            }
            for (int i = 0; i < Slots; i++)
                if (g.unit[i].alive()) {
                    assert(g.path[g.unit[i].p]);
                    assert(g.at(g.unit[i].p) == i);
                }
        }
        wins[g.winner]++;
        steps += k;
        turns += g.turn;
        timeouts += g.turn > 240;
    }
    printf("Wins %d:%d draws %d, timeouts %d. %d turns, %d commands.\n", wins[0], wins[1], wins[2], timeouts,
           turns, steps);
}
