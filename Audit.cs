using static Tile;
using static World;
using System.Diagnostics;
static class Audit
{
    const string FileName = "evidence/journey.astra";
    static void Check(bool valid, string step)
    {
        if (!valid)
            throw new Exception(step);
        Console.WriteLine("OK " + step);
    }
    public static void Run(string cmd, View v, Recipe[] recipes)
    {
        var timer = Stopwatch.StartNew();
        var s = cmd == "--reload" ? Saves.Read(FileName) : new Session(71) { Slot = 3 };
        Console.WriteLine($"start {timer.Elapsed.TotalMilliseconds:F2} ms");
        void Snap(string id, Mode mode = Mode.Play)
        {
            v.Scene(s);
            v.Overlay(mode, recipes, 0, 382, 189, "", true, false);
            v.Capture(id);
        }
        if (cmd == "--reload")
        {
            Check(s.Map.Get(379, 43) == Dirt && s.Map.Get(381, 47) == Bench && s.Map.Get(382, 76) == Torch && s.Map.Get(384, 55) == Air && s.Network.Any(p => p.Value.Active) && s.Hero.Y >= 70 && s.Pick == 1 && s.Day < .3f, "second process");
            Snap("reloaded");
            v.Present();
            return;
        }

        v.Menu([], 0, 71, 1, "");
        v.Capture("menu");
        Snap("day");
        var original = s;
        s = new Session(71) { Tick = 43200, Slot = 3 };
        Snap("eclipse");
        s = original;
        void Move(int frames, int dir = 0, bool attack = false)
        {
            for (int j = 0; j < frames; j++)
                s.Update(dir, attack: attack);
            if (s.Hero.Life <= 0)
                throw new Exception("dead");
        }
        void Dig(int x, int y)
        {
            if (!s.Edit(x, y, true))
                throw new Exception($"dig {x} {y} {s.Map.Get(x, y)} hero {s.Hero.X} {s.Hero.Y}");
        }
        void Place(int x, int y, Tile item, bool wall = false)
        {
            s.Slot = (int)item;
            if (!s.Edit(x, y, false, wall))
                throw new Exception($"place {x} {y} {item} on {s.Map.Get(x, y)} bag {s.Bag[(int)item]} hero {s.Hero.X} {s.Hero.Y}");
        }
        Move(112, 1);
        Move(6);
        Snap("entry");
        Move(112, -1);
        Move(6);
        Console.WriteLine($"return {s.Hero.X} {s.Hero.Y}");
        Dig(380, 47);
        Dig(389, 47);
        for (int x = 379; x <= 389; x++)
            if (s.Map.Get(x, 47) == Mushroom)
                Dig(x, 47);
        Check(s.Craft(recipes[0]) && s.Craft(recipes[1]) && s.Craft(recipes[3]), "wood tools");
        for (int y = 48; y < 54; y++)
            for (int x = 383; x <= 385; x++)
                Dig(x, y);
        for (int x = 380; x <= 382; x++)
            Dig(x, 50);
        for (int x = 383; x <= 385; x++)
            Place(x, 48, Platform);
        Move(2);
        Place(381, 47, Bench);
        Check(s.Craft(recipes[5]), "door crafted");
        for (int x = 379; x <= 389; x++)
            Place(x, 43, Dirt);
        for (int y = 44; y <= 47; y++)
            Place(379, y, Dirt);
        Place(389, 47, Door);
        Place(389, 44, Wood);
        for (int x = 383; x <= 385; x++)
            for (int y = 44; y <= 46; y++)
                Place(x, y, Wood, true);
        Place(383, 45, Torch);
        Snap("shelter");
        Snap("inventory", Mode.Bag);
        Move(7600);
        Snap("rain");
        Move(1900);
        Snap("night");
        Check(s.Day < .25 && s.Toggle(389, 46), "night and door");
        for (int j = 45; j <= 47; j++)
            Dig(379, j);
        Move(1, -1);
        int drops = s.Bag[5];
        bool captured = false;
        for (int i = 0; i < 650; i++)
        {
            Move(1, attack: true);
            if (!captured && s.Enemies.Any(a => a.Hurt > 0))
            {
                Snap("combat");
                captured = true;
            }
        }
        Check(captured && s.Bag[5] > drops, "combat drops");
        for (int x = 383; x <= 385; x++)
            Dig(x, 48);
        Move(26);
        for (int x = 383; x <= 385; x++)
            Place(x, 48, Platform);
        for (int y = 54; y < 70; y++)
        {
            for (int x = 383; x <= 385; x++)
                if (s.Map.Get(x, y) != Air)
                    Dig(x, y);
            Move(11);
            if (y == 59)
            {
                s.Pulse();
                Move(30);
                Snap("network");
            }
        }
        Move(75);
        Console.WriteLine($"cave {s.Hero.X} {s.Hero.Y}");
        Check(s.Network.Any(p => p.Value.Active), "active hub");
        int count = s.Bag[(int)Sand];
        Place(386, 74, Sand);
        Move(30);
        Check(s.Bag[(int)Sand] == count - 1 && s.Map.Get(386, 74) != Sand, "placed sand falls");
        Move(480, attack: true);
        Place(382, 76, Torch);
        Snap("single");
        Place(387, 78, Torch);
        Place(381, 79, Torch);
        Snap("overlap");
        s.Pulse();
        Move(35);
        Snap("tissue");
        timer.Restart();
        Saves.Write(s, FileName);
        Console.WriteLine($"save {timer.Elapsed.TotalMilliseconds:F2} ms");
        Check(s.Map.Front.SequenceEqual(Saves.Read(FileName).Map.Front), "round trip");
        s = new Session(71) { Slot = 4 };
        for (int x = 381; x <= 387; x++)
        {
            s.Map.Set(x, 40, Sand);
            s.Map.Set(x + 7, 42, Water);
        }
        Move(18);
        Snap("materials");
        Move(40);
        Snap("settled");
        for (int y = 25; y < 64; y++)
            for (int x = 360; x < 405; x++)
                s.Map.Set(x, y, y == 38 || x == 387 || y > 50 ? Stone : Air);
        s.Hero.Y = 51;
        s.Map.Set(383, 48, Torch);
        Snap("barrier");
        s.Map.Set(383, 48, Air);
        Snap("closed");
        for (int x = 382; x < 386; x++)
            s.Map.Set(x, 38, Air);
        Snap("vertical");
        s.Map.Set(383, 48, Torch);
        Snap("mixed");
        for (int x = 382; x < 386; x++)
            s.Map.Set(x, 38, Stone);
        Snap("blocked");
        for (int x = 388; x < 395; x++)
            s.Map.Set(x, 38, Air);
        for (int y = 42; y < 46; y++)
            s.Map.Set(387, y, Air);
        Snap("lateral");
        s.Map.Set(383, 38, Air);
        Snap("reopened");
        Move(40, -1);
        Snap("camera");
        v.Present();
    }
}
