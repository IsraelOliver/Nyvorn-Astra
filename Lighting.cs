using static World;
sealed class Lighting
{
    public const int Width = 120, Height = 86;
    public readonly float[] Sky = new float[Width * Height], Fire = new float[Width * Height];
    public int Left, Top;
    World map; int revision = -1;
    readonly float[] local = new float[Width * Height];
    readonly List<int> sources = new(), visited = new();
    readonly Queue<int> queue = new();
    public bool Refresh(World w, int x, int y)
    {
        if (w == map && revision == w.Revision && Math.Abs(x - Left - 60) <= 5 && Math.Abs(y - Top - 43) <= 5)
            return false;
        map = w;
        revision = w.Revision;
        Left = x - 60;
        Top = y - 43;
        Array.Clear(Sky);
        Array.Clear(Fire);
        sources.Clear();
        for (int u = 0; u < Width; u++)
        {
            int wx = Left + u;
            float value = 1;
            for (int j = Math.Min(Top, 0); j < Top + Height; j++)
            {
                var t = w.Get(wx, j);
                if (j >= Top)
                {
                    int i = u + (j - Top) * Width;
                    if (t == Tile.Torch)
                        sources.Add(i);
                    if (value > 0)
                    {
                        Sky[i] = value;
                        queue.Enqueue(i);
                    }
                }
                if (Solid(t))
                    value = 0;
                else if (j >= 0 && j < H && w.Wall[At(wx, j)] != Tile.Air)
                    value = Math.Max(0, value - .13f);
            }
        }
        Spread(Sky, .095f);
        // Combine independent sources with a bounded union of their irradiance.
        foreach (int source in sources)
        {
            visited.Clear();
            local[source] = 1;
            queue.Enqueue(source);
            visited.Add(source);
            Spread(local, .073f);
            foreach (int i in visited)
            {
                float energy = local[i] * local[i];
                Fire[i] += energy * (1 - Fire[i]);
                local[i] = 0;
            }
        }
        for (int i = 0; i < Fire.Length; i++)
            Fire[i] = MathF.Sqrt(Fire[i]);
        return true;
    }
    void Spread(float[] field, float loss)
    {
        while (queue.TryDequeue(out int i))
        {
            int x = i % Width, y = i / Width;
            if (Solid(map.Get(Left + x, Top + y)))
                continue;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    if (x + dx < 0 || x + dx >= Width || y + dy < 0 || y + dy >= Height)
                        continue;
                    if (dx * dy != 0 && (Solid(map.Get(Left + x + dx, Top + y)) || Solid(map.Get(Left + x, Top + y + dy))))
                        continue;
                    int k = i + dx + dy * Width;
                    float v = field[i] - loss * (dx * dy == 0 ? 1 : 1.414f);
                    if (v > field[k] + .0001f)
                    {
                        if (field == local && field[k] == 0)
                            visited.Add(k);
                        field[k] = v;
                        queue.Enqueue(k);
                    }
                }
        }
    }
}
