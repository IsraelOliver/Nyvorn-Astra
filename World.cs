enum Tile : byte
{
    Air, Dirt, Stone, Wood, Sand, Iron, Torch, Platform, Door, Open, Bench, Chair, Water, Tree, Grass, Mushroom, Furnace, Table
}
sealed class World
{
    public const int W = 768, H = 224, N = W * H;
    public int Seed;
    public Tile[] Front = new Tile[N], Wall = new Tile[N];
    public int[] Surface = new int[W];
    internal int Revision
    {
        get; private set;
    }
    public static int Wrap(int x) => (x % W + W) % W;
    public static int At(int x, int y) => Wrap(x) + y * W;
    public static float Delta(float x, float origin) => (float)Math.IEEERemainder(x - origin, W);
    public Tile Get(int x, int y) => y < 0 ? Tile.Air : y >= H ? Tile.Stone : Front[At(x, y)];
    public static bool Solid(Tile t) => t is Tile.Dirt or Tile.Stone or Tile.Wood or Tile.Sand or Tile.Iron or Tile.Door or Tile.Grass;
    public void Set(int x, int y, Tile t, bool back = false)
    {
        if (y < 1 || y >= H - 1)
            return;
        var layer = back ? Wall : Front;
        int i = At(x, y);
        var previous = layer[i];
        layer[i] = t;
        if (back || Solid(previous) != Solid(t) || previous == Tile.Torch || t == Tile.Torch)
            Revision++;
    }
    public bool Blocked(float x, float feet, bool platform = false)
    {
        for (int i = (int)MathF.Floor(x - .67f); i <= MathF.Floor(x + .67f); i++)
            for (int j = (int)MathF.Floor(feet - 2.75f); j <= MathF.Floor(feet - .001f); j++)
            {
                var t = Get(i, j);
                if (Solid(t) || platform && t == Tile.Platform && j == (int)feet)
                    return true;
            }
        return feet < 3;
    }
}
