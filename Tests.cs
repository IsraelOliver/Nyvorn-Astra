static class Tests
{
    public static void Run()
    {
        ExtraTests.Run();
        var w = new World();
        for (int i = 0; i < World.W; i++)
            w.Set(i, 41, Tile.Dirt);
        var a = new Actor { X = 766, Y = 34 };
        for (int i = 0; i < 120; i++)
            a.Move(w, 1, i == 40);
        if (a.X > 20 || a.Y != 41 || !a.Ground)
            throw new Exception($"{a.X} {a.Y}");
        Console.WriteLine("OK movimento e costura");
        var s = new Session(71);
        if (!s.Map.Front.SequenceEqual(Terrain.Create(71).Front) || s.Map.Front.SequenceEqual(Terrain.Create(72).Front))
            throw new Exception();
        s.Slot = (int)Tile.Wood;
        if (!s.Edit(380, 47, true) || s.Bag[3] != 12 || !s.Edit(380, 47, false) || s.Edit(384, 47, false) || !s.Edit(380, 47, false, true))
            throw new Exception();
        Console.WriteLine("OK seed, madeira, paredes, ocupacao");
        var light = new Lighting();
        for (int i = 0; i < World.W; i++)
            w.Set(i, 20, Tile.Stone);
        light.Refresh(w, 10, 25);
        float Lux(int x, int y, bool fire = false) => (fire ? light.Fire : light.Sky)[x - light.Left + (y - light.Top) * Lighting.Width];
        if (Lux(10, 25) > 0 || Lux(10, 18) < 1)
            throw new Exception();
        w.Set(10, 20, 0);
        w.Set(10, 25, Tile.Torch);
        for (int y = 12; y <= 40; y++)
            w.Set(11, y, Tile.Stone);
        light.Refresh(w, 10, 25);
        if (Lux(10, 25) == 0 || Lux(12, 25, true) > 0 || Lux(9, 25, true) < .8 || light.Refresh(w, 11, 25))
            throw new Exception();
        w.Set(10, 20, Tile.Stone);
        light.Refresh(w, 20, 25);
        if (Lux(10, 25) > 0)
            throw new Exception();
        Console.WriteLine("OK sky, fire, occlusion, edits, cache");
        var recipes = System.Text.Json.JsonSerializer.Deserialize<Recipe[]>(File.ReadAllText("Content/recipes.json"));
        if (!s.Craft(recipes[0]) || s.Pick != 1 || !s.Craft(recipes[1]))
            throw new Exception();
        s.Enemies.Add(new Actor { X = 386, Y = 48, Life = 16 });
        for (int z = 0; z < 10; z++)
            s.Update(attack: true);
        if (s.Enemies.Count != 0)
            throw new Exception("combat");
        Console.WriteLine("OK crafting + combat");
        var bio = new Session(71);
        int hub = bio.Network.First(p => p.Value.Hub && p.Key % World.W == 384).Key;
        bio.Hero.Y = hub / World.W;
        bio.Pulse();
        bio.Conduct();
        if (!bio.Network[hub].Active || !bio.Network.Any(p => p.Key != hub && p.Value.Signal > 0))
            throw new Exception("pulse");
        bio.Hero.Y = 48;
        bio.Hero.X = 386.5f;
        bio.Map.Set(383, 42, Tile.Sand);
        bio.Map.Set(382, 44, Tile.Water);
        for (int u = 0; u < 50; u++)
            bio.Update();
        if (bio.Map.Get(383, 47) != Tile.Sand || bio.Map.Get(382, 47) != Tile.Water)
            throw new Exception("fluid");
        Console.WriteLine("OK pulse, hub, water + sand");
        Directory.CreateDirectory("evidence");
        var path = "evidence/test.astra";
        Saves.Write(bio, path);
        var loaded = Saves.Read(path);
        if (!loaded.Map.Front.SequenceEqual(bio.Map.Front) || !loaded.Network[hub].Active)
            throw new Exception();
        Console.WriteLine("OK save");
        var occupied = new Session(71);
        occupied.Map.Set(383, 42, Tile.Sand);
        for (int u = 0; u < 50; u++)
            occupied.Update();
        if (occupied.Map.Get(383, 47) == Tile.Sand || occupied.Map.Blocked(occupied.Hero.X, occupied.Hero.Y))
            throw new Exception("sand collision");
    }
}
