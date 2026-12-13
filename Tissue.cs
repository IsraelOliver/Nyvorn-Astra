using static World;
sealed class Fiber
{
    public int Vitality = 100, Flow = 5, Mutation, Memory, Signal;
    public bool Hub, Active, Seen;
}
sealed partial class Session
{
    public Dictionary<int, Fiber> Network = new();
    public int Reveal;
    void Grow()
    {
        var random = new Random(Map.Seed ^ 7321);
        int Row(int x, int lane) => 61 + lane * 42 + (int)(4 * Math.Sin(Math.Tau * Wrap(x) * 8 / W + Map.Seed % 13) + 2 * Math.Cos(Math.Tau * Wrap(x) * 19 / W));
        for (int lane = 0; lane < 4; lane++)
            for (int x = 0; x < W; x++)
            {
                int y = Row(x, lane);
                Network[At(x, y)] = new()
                {
                    Hub = x % 96 == 0,
                    Flow = random.Next(3, 9),
                    Memory = random.Next(8)
                };
                if (x % 96 != 0 || lane == 3)
                    continue;
                for (int a = y + 1; a < Row(x, lane + 1); a++)
                {
                    int u = x + (int)(3 * Math.Sin((a - y) * Math.PI / (Row(x, lane + 1) - y) * 3));
                    Network.TryAdd(At(u, a), new());
                }
            }
    }
    public int Closest(bool hubs)
    {
        int best = -1;
        float d = hubs ? 36 : 121;
        foreach (var (i, f) in Network)
        {
            if (hubs && !f.Hub || f.Vitality == 0)
                continue;
            float dx = Delta(i % W + .5f, Hero.X), dy = i / W - Hero.Y + 1;
            if (dx * dx + dy * dy < d)
            {
                d = dx * dx + dy * dy;
                best = i;
            }
        }
        return best;
    }
    public void Pulse()
    {
        Reveal = 480;
        int i = Closest(true);
        if (i < 0)
            i = Closest(false);
        if (i < 0)
            return;
        var f = Network[i];
        f.Active = f.Hub;
        f.Memory++;
        f.Signal = 180;
        f.Seen = true;
    }
    public bool Travel()
    {
        int i = Closest(true);
        if (i < 0 || !Network[i].Active)
            return false;
        foreach (var (k, f) in Network.OrderBy(p => (p.Key - i + N) % N))
        {
            if (k == i || !f.Active || f.Vitality == 0)
                continue;
            for (int r = 0; r < 7; r++)
                for (int dy = -r; dy <= r; dy++)
                    for (int dx = -r; dx <= r; dx++)
                    {
                        float x = Wrap(k % W + dx) + .5f;
                        int y = k / W + dy;
                        if (!Map.Blocked(x, y) && Solid(Map.Get((int)x, y)))
                        {
                            Hero.X = x;
                            Hero.Y = y;
                            Hero.Vx = Hero.Vy = 0;
                            return true;
                        }
                    }
        }
        return false;
    }
    void Damage(int i)
    {
        if (!Network.TryGetValue(i, out var f))
            return;
        f.Vitality = Math.Max(0, f.Vitality - 50);
        f.Mutation += 1;
        f.Memory++;
        f.Seen = true;
        f.Signal = f.Vitality > 0 ? 90 : 0;
    }
    readonly Dictionary<int, int> pending = new();
    internal void Conduct()
    {
        pending.Clear();
        foreach (var (i, f) in Network)
        {
            if (Reveal > 0 && Math.Abs(Delta(i % W, Hero.X)) < 22 && Math.Abs(i / W - Hero.Y) < 14)
                f.Seen = true;
            if (f.Signal <= 0 || f.Vitality == 0)
                continue;
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                {
                    int k = At(i % W + dx, i / W + dy);
                    if (k == i || !Network.TryGetValue(k, out var to) || to.Vitality == 0)
                        continue;
                    int power = f.Signal - 10 / f.Flow - f.Mutation * 3 - (100 - f.Vitality) / 10 - Math.Abs(dx * dy);
                    if (power > Math.Max(0, to.Signal - 12) && power > pending.GetValueOrDefault(k))
                        pending[k] = power;
                }
        }
        foreach (var f in Network.Values)
            f.Signal = Math.Max(0, f.Signal - 12);
        foreach (var (i, v) in pending)
            Network[i].Signal = v;
    }
}
