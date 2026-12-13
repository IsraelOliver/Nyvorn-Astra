using static World;
using static Tile;
static class Terrain
{
    public const int Start = W / 2;
    public static World Create(int seed)
    {
        var w = new World { Seed = seed };
        var r = new Random(seed);
        double phase = r.NextDouble() * 6;
        double Wave(int x, int n) => Math.Sin(x * Math.Tau * n / W + phase * n);
        for (int x = 0; x < W; x++)
        {
            int d = Math.Abs(x - Start);
            int h = w.Surface[x] = 48 + (int)((Wave(x, 3) * 7 + Wave(x, 8) * 4 + Wave(x, 19) * 2 + Wave(x, 36)) * Math.Clamp((d - 10) / 24d, 0, 1));
            int rock = h + 8 + (int)(Wave(x, 11) * 4);
            for (int y = h; y < H; y++)
            {
                int i = At(x, y);
                w.Front[i] = y == h ? Grass : y < rock ? Dirt : Stone;
                if (y > h + 1)
                    w.Wall[i] = y < rock + 8 ? Dirt : Stone;
            }
        }
        void Brush(int x, int y, int a, int b, Tile t)
        {
            for (int j = -b; j <= b; j++)
                for (int k = -a; k <= a; k++)
                    if (k * k * b * b + j * j * a * a <= a * a * b * b && y + j > 1 && y + j < H - 2)
                    {
                        int i = At(x + k, y + j);
                        if (t == Air || Solid(w.Front[i]))
                            w.Front[i] = t;
                    }
        }
        // Sediment pockets in the topsoil, including the landing basin.
        for (int x = 0; x < W; x += 48)
            Brush(x, w.Surface[x] + 5, 3, 1, Sand);
        for (int i = 0; i < 500; i++)
            Brush(r.Next(W), r.Next(68, H), r.Next(1, 5), r.Next(1, 3), i % 5 == 0 ? Sand : Iron);
        for (int layer = 0; layer < 5; layer++)
        {
            for (int x = 0; x < W; x++)
            {
                int y = 78 + 29 * layer + (int)(9 * Wave(x, layer + 6) + 4 * Wave(x, 15 + layer));
                Brush(x, y, 3, 4 + (int)(2 * Wave(x, 14) + 1.8 * Wave(x, 26)), Air);
                if (x % 64 == 0)
                {
                    int u = x, v = y;
                    double angle = r.NextDouble() * 5;
                    for (int j = 0; j < 52; j++)
                    {
                        angle += r.NextDouble() - .5;
                        u += (int)Math.Round(2 * Math.Cos(angle));
                        v++;
                        Brush(u, v, 3, j % 19 == 0 ? 7 : 3, Air);
                    }
                }
            }
        }
        for (int x = Start + 22 - 3 * 113; x < W; x += 113)
        {
            int h = w.Surface[x];
            for (int j = 0; j < 52; j++)
                Brush(x + j + (int)(Math.Sin(j * .22) * 3), h + j, 5, 3, Air);
        }
        for (int x = 0; x < W; x++)
        {
            int h = w.Surface[x];
            if (w.Get(x, h) != Grass || Math.Abs(x - Start) < 3)
                continue;
            if (x == Start - 4 || x == Start + 5 || Math.Abs(x - Start) > 10 && r.Next(7) == 0)
                w.Front[At(x, h - 1)] = Tree;
            else if (r.Next(9) == 0)
                w.Front[At(x, h - 1)] = Mushroom;
        }
        for (int x = 15; x < W; x += 57)
        {
            int y = 80 + r.Next(95);
            while (y < H - 4 && Solid(w.Get(x, y)))
                y++;
            for (int a = -4; a <= 4; a++)
                for (int b = 0; b < 3; b++)
                    if (w.Get(x + a, y + b) == Air)
                        w.Set(x + a, y + b, Water);
        }
        return w;
    }
}
