using static Tile;
using static World;
static class ExtraTests
{
    public static void Run()
    {
        var s = new Session(71);
        int[] hubs = s.Network.Where(k => k.Value.Hub).Take(2).Select(k => k.Key).ToArray();
        foreach (int k in hubs)
        {
            int x = k % W, y = k / W;
            for (int j = -2; j <= 2; j++)
            {
                for (int a = -3; a < 0; a++)
                    s.Map.Set(x + j, y + a, Air);
                s.Map.Set(x + j, y, Stone);
            }
            s.Hero.X = x + .5f;
            s.Hero.Y = y;
            s.Pulse();
        }
        if (!s.Travel() || (int)s.Hero.X != hubs[0] % W)
            throw new Exception("travel");
        int i = hubs[0];
        s.Pick = 2;
        if (!s.Edit(i % W, i / W, true) || s.Network[i].Mutation != 1 || s.Network[i].Vitality != 50)
            throw new Exception("mutation");
        s.Slot = (int)Stone;
        if (!s.Edit(i % W, i / W, false) || !s.Edit(i % W, i / W, true) || s.Network[i].Vitality != 0 || s.Travel())
            throw new Exception("dead fiber");
        Console.WriteLine("OK travel + mutation + death");
        s.Hero.Life = 0;
        s.Update();
        if (s.Tick != 0)
            throw new Exception("pause");
        s.Revive();
        s.Update(dodge: true);
        if (s.Hero.Life != 100 || s.Hero.Dash == 0)
            throw new Exception("respawn");
        int water = s.Map.Front.Count(t => t == Water);
        for (int n = 0; n < 220; n++)
            s.Update();
        if (water != s.Map.Front.Count(t => t == Water))
            throw new Exception("water mass");
        Directory.CreateDirectory("evidence");
        string path = "evidence/invalid.astra";
        File.WriteAllText(path, "invalid");
        try
        {
            Saves.Write(s, path);
            throw new Exception("invalid overwritten");
        }
        catch (InvalidDataException) { }
        if (File.ReadAllText(path) != "invalid")
            throw new Exception("invalid changed");
        var reservoir = new Session(71);
        for (int x = 375; x <= 382; x++)
        {
            reservoir.Map.Set(x, 46, Stone);
            reservoir.Map.Set(x, 45, Air);
        }
        reservoir.Map.Set(375, 45, Stone);
        reservoir.Map.Set(380, 45, Stone);
        reservoir.Map.Set(377, 45, Water);
        for (int j = 0; j < 24; j++)
            reservoir.Update();
        if (reservoir.Map.Get(377, 45) != Water || reservoir.Moisture[At(377, 46)] == 0)
            throw new Exception("dam");
        reservoir.Map.Set(380, 45, Air);
        for (int j = 0; j < 100; j++)
            reservoir.Update();
        if (reservoir.Map.Get(377, 45) != Air)
            throw new Exception("outlet");
        Console.WriteLine("OK water release + moisture");
        Console.WriteLine("OK revive + dodge + conservation + invalid save");
    }
}
