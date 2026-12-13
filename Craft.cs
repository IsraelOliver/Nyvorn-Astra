using static World;
using static Tile;
record Recipe(string Name, int Product, int Quantity, int Wood, int Stone, int Iron, int Level, int Station);
sealed partial class Session
{
    public bool Near(Tile t)
    {
        for (int x = (int)Hero.X - 5; x <= (int)Hero.X + 5; x++)
            for (int y = (int)Hero.Y - 5; y <= (int)Hero.Y + 3; y++)
                if (Map.Get(x, y) == t)
                    return true;
        return false;
    }
    public bool Craft(Recipe r)
    {
        if (Hero.Life <= 0 || r.Level > 0 && Pick != r.Level - 1 || r.Station != 0 && !Near((Tile)r.Station) || Bag[3] < r.Wood || Bag[2] < r.Stone || Bag[5] < r.Iron)
            return false;
        Bag[3] -= r.Wood;
        Bag[2] -= r.Stone;
        Bag[5] -= r.Iron;
        if (r.Level > 0)
            Pick = r.Level;
        else
            Bag[r.Product] += r.Quantity;
        return true;
    }
    public bool Toggle(int x, int y)
    {
        if (Math.Abs(Delta(x + .5f, Hero.X)) > 6 || Math.Abs(y - Hero.Y) > 6)
            return false;
        var t = Map.Get(x, y);
        if (t is not (Door or Open))
            return false;
        int bottom = Bottom(x, y);
        for (int j = 0; j < 3; j++)
            if (t == Open && Occupied(x, bottom - j))
                return false;
        for (int j = 0; j < 3; j++)
            Map.Set(x, bottom - j, t == Door ? Open : Door);
        return true;
    }
    public int Bottom(int x, int y)
    {
        var t = Map.Get(x, y);
        while (y < H - 1 && Map.Get(x, y + 1) == t)
            y++;
        return y;
    }
}
