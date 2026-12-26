// Software fallback for sessions without a working WPF 3D device.
// Handles the orthographic board and the perspective film camera.
#include <algorithm>
#include <cmath>
#include <cstdint>
#include <vector>
struct Vertex {
    double x, y, z;
};
struct UV {
    double u, v;
};
// lens: focal length in pixels (0 = orthographic), centre x, centre y, near plane.
// blend: 0 opaque, 1 additive, 2 alpha. Blended surfaces test depth without writing it.
extern "C" __declspec(dllexport) void arena_render(int w, int h, uint32_t *pixels, float *depth, int n,
                                                   const Vertex *input, const UV *uv, int size,
                                                   const int *indices, const double *matrix, int tw, int th,
                                                   const uint32_t *texture, uint32_t ink, const double *lens,
                                                   int blend) {
    if (n <= 0 || size < 3)
        return;
    // 3 opaque without light, 4 the same but only faces turned away (ink outlines).
    const bool flat = blend >= 3, shell = blend == 4;
    if (flat)
        blend = 0;
    const double focal = lens ? lens[0] : 0;
    std::vector<Vertex> pos(n);
    std::vector<char> hidden(focal > 0 ? n : 0);
    const auto m = matrix;
    for (int k = 0; k < n; k++) {
        auto v = input[k];
        Vertex p{m[0] * v.x + m[3] * v.y + m[6] * v.z + m[9], m[1] * v.x + m[4] * v.y + m[7] * v.z + m[10],
                 m[2] * v.x + m[5] * v.y + m[8] * v.z + m[11]};
        if (focal > 0) {
            double away = -p.z;
            hidden[k] = away < lens[3];
            away = std::max(away, lens[3]);
            // The logarithm keeps the local depth slope equal to the pixel scale.
            p = {lens[1] + p.x * focal / away, lens[2] - p.y * focal / away, -focal * std::log(away)};
        }
        pos[k] = p;
    }
    for (int k = 0; k + 2 < size; k += 3) {
        int i = indices[k], j = indices[k + 1], l = indices[k + 2];
        if (unsigned(i) >= unsigned(n) || unsigned(j) >= unsigned(n) || unsigned(l) >= unsigned(n))
            continue;
        if (focal > 0 && (hidden[i] || hidden[j] || hidden[l]))
            continue;
        auto a = pos[i], b = pos[j], c = pos[l];
        int left = std::max(0, int(std::floor(std::max(-1., std::min({a.x, b.x, c.x})))));
        int right = std::min(w - 1, int(std::ceil(std::min(w * 1., std::max({a.x, b.x, c.x})))));
        int top = std::max(0, int(std::floor(std::max(-1., std::min({a.y, b.y, c.y})))));
        int bottom = std::min(h - 1, int(std::ceil(std::min(h * 1., std::max({a.y, b.y, c.y})))));
        double x = b.x - a.x, y = b.y - a.y, z = b.z - a.z, u = c.x - a.x, v = c.y - a.y, q = c.z - a.z;
        double det = x * v - y * u;
        if (std::abs(det) < 1.e-7 || (shell && det < 0))
            continue;
        double nx = (y * q - z * v) / det, ny = (z * u - x * q) / det;
        double diffuse = std::max(0., (.59 - .35 * nx - .73 * ny) / std::sqrt(1 + nx * nx + ny * ny));
        double light = blend == 1 || flat ? 1 : .55 + .62 * diffuse;
        for (int py = top; py <= bottom; py++)
            for (int px = left; px <= right; px++) {
                double dx = px + .5 - a.x, dy = py + .5 - a.y;
                double f = (dx * v - dy * u) / det, g = (dy * x - dx * y) / det, t = 1 - f - g;
                if (f < 0 || g < 0 || t < 0)
                    continue;
                int p = py * w + px;
                float d = float(a.z + f * z + g * q);
                if (blend == 2 ? d < depth[p] : d <= depth[p])
                    continue;
                auto color = ink;
                if (tw && th && uv && texture) {
                    double su = t * uv[i].u + f * uv[j].u + g * uv[l].u,
                           sv = t * uv[i].v + f * uv[j].v + g * uv[l].v;
                    auto wrap = [](double s, int count) {
                        return std::clamp(int((s - std::floor(s)) * count), 0, count - 1);
                    };
                    color = texture[wrap(sv, th) * tw + wrap(su, tw)];
                    if (!blend && (color >> 24) < 50)
                        continue;
                }
                if (blend) {
                    unsigned alpha = color >> 24, back = pixels[p], out = 0;
                    if (blend == 2 && !alpha)
                        continue;
                    for (int bit = 0; bit < 24; bit += 8) {
                        unsigned s = unsigned(((color >> bit) & 255) * light), o = (back >> bit) & 255;
                        unsigned r = blend == 1 ? o + s * alpha / 255 : (s * alpha + o * (255 - alpha)) / 255;
                        out |= std::min(255u, r) << bit;
                    }
                    unsigned cover = back >> 24;
                    if (blend == 2)
                        cover = std::max(cover, alpha);
                    else
                        cover = std::max({cover, (out >> 16) & 255, (out >> 8) & 255, out & 255});
                    pixels[p] = cover << 24 | out;
                    continue;
                }
                auto channel = [&](int bit) {
                    return std::min(255u, unsigned(((color >> bit) & 255) * light)) << bit;
                };
                depth[p] = d;
                pixels[p] = 0xff000000u | channel(16) | channel(8) | channel(0);
            }
    }
}
extern "C" __declspec(dllexport) void arena_draw(int w, int h, uint32_t *pixels, float *depth, int n,
                                                 const Vertex *input, const UV *uv, int size,
                                                 const int *indices, const double *matrix, int tw, int th,
                                                 const uint32_t *texture, uint32_t ink) {
    arena_render(w, h, pixels, depth, n, input, uv, size, indices, matrix, tw, th, texture, ink, nullptr, 0);
}
