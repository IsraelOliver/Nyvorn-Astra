using static World;
using static Tile;
sealed partial class Session
{
    public World Map;
    public Actor Hero;
    public List<Actor> Enemies = new();
    public int[] Bag = new int[20];
    public int Slot, Pick, Tick;
    public Session()
    {
    }
    public Session(int seed)
    {
        Map = Terrain.Create(seed);
        Hero = new()
        {
            X = Terrain.Start + .5f,
            Y = 48
        };
        Grow();
        Bag[(int)Torch] = 6;
        Bag[(int)Platform] = 15;
    }
    public bool Occupied(int x, int y) => Hero.Touch(x, y) || Enemies.Any(e => e.Life > 0 && e.Touch(x, y));
    public bool Edit(int x, int y, bool mine, bool wall = false)
    {
        if (Hero.Life <= 0 || y < 1 || y >= H - 1 || Math.Pow(Delta(x + .5f, Hero.X), 2) + Math.Pow(y + .5f - Hero.Y + 1.4f, 2) > 49)
            return false;
        int i = At(x, y);
        var t = wall ? Map.Wall[i] : Map.Front[i];
        if (mine)
        {
            if (t == Air || t == Stone && Pick < 1 || t == Iron && Pick < 2)
                return false;
            if (Solid(t))
                Damage(i);
            Bag[(int)(t switch
            {
                Tree => Wood,
                Grass => Dirt,
                Open => Door,
                _ => t
            })] += t == Tree ? 12 : 1;
            if (!wall && t is Door or Open)
            {
                int bottom = Bottom(x, y);
                for (int a = 0; a < 3; a++)
                    Map.Set(x, bottom - a, Air);
                return true;
            }
            Map.Set(x, y, Air, wall);
            return true;
        }
        var item = (Tile)Slot;
        if (t != Air || Slot <= 0 || Slot >= Bag.Length || item is Open or Tree or Grass || !Enum.IsDefined(item) || Bag[Slot] <= 0 || wall && (!Solid(item) || item == Door) || !wall && Solid(item) && Occupied(x, y))
            return false;
        if (item == Door)
        {
            if (y < 3 || Map.Get(x, y - 3) is Door or Open || !Solid(Map.Get(x, y + 1)) || Map.Get(x, y + 1) == Door)
                return false;
            for (int a = 1; a < 3; a++)
                if (Map.Get(x, y - a) != Air || Occupied(x, y - a))
                    return false;
            for (int a = 1; a < 3; a++)
                Map.Set(x, y - a, Door);
        }
        Map.Set(x, y, item, wall);
        Bag[Slot]--;
        return true;
    }
    public void Update(int dir = 0, bool jump = false, bool dodge = false, bool attack = false, bool down = false)
    {
        if (Hero.Life <= 0)
            return;
        Tick++;
        if (Tick % 6 == 0)
            EnvironmentStep();
        if (Reveal > 0)
            Reveal--;
        if (Tick % 5 == 0)
            Conduct();
        Hero.Move(Map, dir, jump, dodge, down);
        ResolveCombat(attack);
    }
}
