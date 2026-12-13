using static World;
using static Tile;
sealed partial class Session
{
    void ResolveCombat(bool attack)
    {
        if (attack && Hero.Swing == 0)
            Hero.Swing = 18;
        if (Tick % 360 == 0 && Enemies.Count < 6)
        {
            int x = Wrap((int)Hero.X + (Tick % 720 == 0 ? 19 : -19));
            int y = Map.Surface[x];
            while (y < H - 1 && !Solid(Map.Get(x, y)))
                y++;
            if (Math.Abs(y - Hero.Y) < 12 && !Map.Blocked(x + .5f, y))
                Enemies.Add(new()
                {
                    X = x + .5f,
                    Y = y,
                    Life = 36
                });
        }
        foreach (var a in Enemies)
        {
            float dx = Delta(Hero.X, a.X);
            bool near = Math.Abs(dx) < 26;
            int turn = near ? Math.Sign(dx) : (Tick / 130 % 2 == 0 ? 1 : -1);
            a.Move(Map, turn, a.Ground && near && (a.Vx == 0 || Hero.Y < a.Y - 2) && Tick % 20 == 0, speed: Day < .4 ? .054f : .034f);
            if (Hero.Swing == 12 && Hit(Hero, a, 3.8f, 12 + Pick * 6) && a.Life == 0)
                Bag[(int)Iron]++;
            if (a.Life == 0)
                continue;
            if (Math.Abs(dx) < 2 && a.Swing == 0)
                a.Swing = 45;
            if (a.Swing == 34)
                Hit(a, Hero, 2.5f, 12);
        }
        Enemies.RemoveAll(a => a.Life == 0);
    }
    bool Hit(Actor from, Actor to, float range, int damage)
    {
        float dx = Delta(to.X, from.X);
        if (to.Dash > 0 || to.Hurt > 0 || Math.Abs(dx) > range || dx * from.Face < -.65f || Math.Abs(from.Y - to.Y) > 2.7f)
            return false;
        for (int i = 1; i <= 6; i++)
            if (Solid(Map.Get((int)Math.Floor(from.X + dx * i / 7), (int)(from.Y - 1.4f + (to.Y - from.Y) * i / 7))))
                return false;
        to.Hurt = 24;
        to.Life = Math.Max(0, to.Life - damage);
        to.Vx = from.Face * .31f;
        to.Vy = -.15f;
        return true;
    }
    public void Revive()
    {
        for (int y = 48; y >= 4; y--)
            if (!Map.Blocked(Terrain.Start + .5f, y))
            {
                Hero = new()
                {
                    X = Terrain.Start + .5f,
                    Y = y
                };
                return;
            }
    }
}
