using static World;
using static Tile;
sealed partial class Session
{
    public byte[] Moisture = new byte[N];
    void EnvironmentStep()
    {
        int cx = (int)Hero.X, cy = (int)Hero.Y;
        int sign = Tick % 12 == 0 ? 1 : -1;
        for (int y = Math.Min(H - 3, cy + 31); y >= Math.Max(2, cy - 28); y--)
            for (int k = -48; k <= 48; k++)
            {
                int x = cx + k * sign, i = At(x, y);
                var t = Map.Front[i];
                if (t == Water || t == Sand)
                {
                    bool Try(int dx, int dy)
                    {
                        int nx = x + dx, ny = y + dy;
                        var dest = Map.Get(nx, ny);
                        if (dx != 0 && dy != 0 && Solid(Map.Get(nx, y)))
                            return false;
                        if (dest != Air && !(dest == Water && t == Sand) || t == Sand && Occupied(nx, ny))
                            return false;
                        Map.Set(nx, ny, t);
                        Map.Set(x, y, dest);
                        return true;
                    }
                    if (t == Water)
                    {
                        Moisture[At(x - 1, y)] = 255;
                        Moisture[At(x + 1, y)] = 255;
                        Moisture[i + W] = 255;
                    }
                    if (Try(0, 1) || Try(sign, 1) || Try(-sign, 1))
                        continue;
                    // Level shallow pools toward an open drop. Avoid endless oscillation on level ground.
                    if (t == Water)
                    {
                        bool Outlet(int dir)
                        {
                            for (int distance = 1; distance <= 10; distance++)
                            {
                                int u = x + dir * distance;
                                if (Map.Get(u, y) != Air)
                                    return false;
                                if (Map.Get(u, y + 1) == Air)
                                    return true;
                            }
                            return false;
                        }
                        if (Outlet(-sign) || Map.Get(x, y - 1) == Water)
                            Try(-sign, 0);
                    }
                }
                if (Tick % 60 != 0)
                    continue;
                if (Moisture[i] > 0)
                    Moisture[i]--;
                if (t == Dirt && y >= Map.Surface[Wrap(x)] - 1 && Map.Get(x, y - 1) == Air)
                {
                    if (Rain && y <= Map.Surface[Wrap(x)])
                        Moisture[i] = 180;
                    if (Moisture[i] > 0 || Map.Get(x - 1, y) == Grass || Map.Get(x + 1, y) == Grass)
                        Map.Set(x, y, Grass);
                }
                if (t == Grass && Solid(Map.Get(x, y - 1)))
                    Map.Set(x, y, Dirt);
                if ((t == Tree || t == Mushroom) && !Solid(Map.Get(x, y + 1)))
                    Map.Set(x, y, Air);
            }
    }
}
