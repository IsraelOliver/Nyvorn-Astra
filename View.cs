using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static World;
using static Tile;
sealed partial class View : IDisposable
{
    readonly SpriteBatch b;
    readonly Dictionary<string, Texture2D> art = new();
    readonly Texture2D pixel, light, radar;
    readonly Color[] pixels = new Color[103 * 51];
    float lastDay = -1;
    readonly bool[] visible = new bool[Lighting.Width * Lighting.Height];
    readonly Lighting field = new();
    readonly Color[] colors = new Color[Lighting.Width * Lighting.Height];
    readonly BlendState multiply = new() { ColorSourceBlend = Blend.DestinationColor, ColorDestinationBlend = Blend.Zero };
    public readonly RenderTarget2D Frame;
    public int Left, Top;
    Session s;
    public View(GraphicsDevice device)
    {
        b = new(device);
        Frame = new(device, 640, 360);
        radar = new(device, 103, 51);
        pixel = new(device, 1, 1);
        pixel.SetData(new[] { Color.White });
        light = new(device, Lighting.Width, Lighting.Height);
        foreach (string p in Directory.EnumerateFiles(Path.Combine(AppContext.BaseDirectory, "Content"), "*.png", SearchOption.AllDirectories))
        {
            if (p.Replace('\\', '/').Contains("/tiles/parallax/"))
                continue;
            using var f = File.OpenRead(p);
            art.Add(Path.GetFileNameWithoutExtension(p), Texture2D.FromStream(device, f));
        }
    }
    public void Dispose()
    {
        foreach (var a in art.Values)
            a.Dispose();
        radar.Dispose();
        pixel.Dispose();
        light.Dispose();
        multiply.Dispose();
        Frame.Dispose();
        b.Dispose();
    }
    void Box(int x, int y, int w, int h, Color c) => b.Draw(pixel, new Rectangle(x, y, w, h), c);
    void Img(string name, int x, int y, int u, int v, int w, int h, Color? tint = null, bool flip = false)
    {
        b.Draw(art[name], new Rectangle(x, y, w, h), new Rectangle(u, v, w, h), tint ?? Color.White, 0, Vector2.Zero, flip ? SpriteEffects.FlipHorizontally : 0, 0);
    }
    void Sky()
    {
        float d = s.Day;
        var tone = Color.Lerp(new Color(34, 45, 91), Color.White, d);
        var high = Color.Lerp(new Color(8, 9, 35), new Color(58, 133, 203), d);
        var low = Color.Lerp(new Color(55, 44, 91), new Color(255, 222, 183), d);
        for (int y = 0; y < 360; y++)
            Box(0, y, 640, 1, Color.Lerp(high, low, Math.Clamp(y / 218f, 0, 1)));
        for (int j = 0; j < 155; j++)
            Box(j * 379 % 640, j * j * 17 % 195, 1, 1, Color.White * (1 - d));
        void Orb(int x, int y, int r, Color c)
        {
            for (int i = -r; i <= r; i++)
            {
                int a = (int)Math.Sqrt(r * r - i * i);
                Box(x - a, y + i, a * 2 + 1, 1, c);
            }
        }
        float t = (s.Clock + .5f) % 1f;
        Orb((int)(640 * t), 68, 16, new Color(255, 244, 187) * d);
        if (s.Eclipse)
            Orb((int)(640 * t) + 2, 66, 16, new Color(22, 17, 44));
        Orb(468, 85, 17, new Color(139, 207, 251) * (1 - d));
        Orb(504, 66, 8, new Color(255, 207, 149) * (1 - d));
        for (int cloud = 0; cloud < 8; cloud++)
        {
            int x = (cloud * 253 + s.Tick / 9 - (Left + 6144) / 8 + 3072) % 768 - 100;
            int y = 43 + (cloud * 43) % 75;
            for (int row = 0; row < 9; row++)
            {
                int edge = (int)(Math.Cos(row * .55 + cloud) * 7);
                Box(x + edge + row * 2, y + row, 22 + row * 6, 1, Color.Lerp(new Color(138, 141, 172), Color.White, d) * (s.Rain ? .28f : .115f * d));
            }
        }
        for (int j = 1; j <= 3; j++)
        {
            int x = -(int)((Left + 6144) * j / 12f) % 512;
            for (; x < 640; x += 512)
                Img("background" + j, x, 54 + (int)((204 - Top) * .12 * j), 0, 0, 512, 256, tone);
        }
        if (s.Rain && Top < 520)
            for (int k = 0; k < 260; k++)
                Box((k * 137 + s.Tick) % 640, (k * k * 7 + s.Tick * 4) % 360, 1, 5, new Color(149, 205, 255) * .5f);
    }
    void TileArt(Tile t, int x, int y, int i, int j, bool back = false)
    {
        int n = (Wrap(i) * 17 + j * 23) & 7;
        var c = back ? new Color(139, 129, 141) : Color.White;
        switch (t)
        {
            case Dirt:
            case Stone:
            case Iron:
            case Grass:
                string name = t == Stone ? "stone" : t == Iron ? "iron-ore" : "dirt";
                Img(name + "_spritesheet", x, y, 9 * (1 + n % 3), 9, 8, 8, c);
                if (!back)
                {
                    if (t == Grass)
                        Img("grass_spritesheet", x, y, 9 * (2 + n % 2), 0, 8, 8);
                    Color edge = new Color(18, 11, 21) * .77f;
                    if (!Solid(s.Map.Get(i, j - 1)))
                        Box(x, y, 8, 1, edge);
                    if (!Solid(s.Map.Get(i - 1, j)))
                        Box(x, y, 1, 8, edge);
                    if (!Solid(s.Map.Get(i + 1, j)))
                        Box(x + 7, y, 1, 8, edge);
                    if (!Solid(s.Map.Get(i, j + 1)))
                        Box(x, y + 7, 8, 1, edge);
                }
                break;
            case Sand:
                Img("sand_spritesheet", x, y, 9, 9, 8, 8, c);
                break;
            case Wood:
                Img("wood_spritesheet", x, y, 9 * (2 + n % 2), 9, 8, 8, c);
                break;
            case Platform:
                Img("wood_platform", x, y, 9, 0, 8, 8);
                break;
            case Torch:
                Img("torch-Sheet", x, y, 8 * (s.Tick / 7 % 4), 0, 8, 8);
                Img("torch-animation-Sheet-Sheet", x, y - 3, 8 * (s.Tick / 5 % 7), 0, 8, 8);
                break;
            case Tree:
                int h = 9 + n;
                for (int a = 0; a < h; a++)
                    Img("tree_modular_spritesheet", x, y - a * 10, 2, 0, 8, 10);
                for (int a = 2; a < h - 2; a += 4)
                {
                    bool right = (n + a) % 3 == 1;
                    Img("tree_modular_spritesheet", x + (right ? 7 : -5), y - a * 10, 56, 1, 5, 7, null, !right);
                }
                Img("tree_modular_spritesheet", x - 17, y - h * 10 - 26, 67, 2, 42, 41);
                break;
            case Mushroom:
                Img("mushroom", x, y, 0, 0, 8, 8);
                break;
            case Door:
            case Open:
                if (s.Map.Get(i, j + 1) == t)
                    break;
                Img("wood_door", x, y - 16, t == Door ? 0 : 8, 0, t == Door ? 8 : 16, 24);
                break;
            case Bench:
                Img("worktable-sheet", x - 4, y - 8, 0, 0, 16, 16);
                break;
            case Table:
                Img("wood_table", x - 8, y - 8, 0, 0, 24, 16);
                break;
            case Chair:
                Img("wood_chair", x, y - 8, 0, 0, 8, 16);
                break;
            case Furnace:
                Img("furnace-Sheet", x - 4, y - 8, 16 * (s.Tick / 9 % 3), 0, 16, 16);
                break;
            case Water:
                Box(x, y, 8, 8, new Color(25, 113, 196) * .78f);
                if (s.Map.Get(i, j - 1) != Water)
                    Box(x, y, 8, 1, Color.LightBlue);
                break;
        }
    }
    void Person(Actor a, bool enemy)
    {
        int x = (int)Math.Round(Delta(a.X, Left / 8f) * 8) - 16, y = (int)Math.Round(a.Y * 8) - Top - 30;
        int k = Math.Abs(a.Vx) > .01f ? s.Tick / 6 % 6 : 0;
        bool flip = a.Face < 0;
        var c = a.Hurt > 0 ? Color.IndianRed : a.Dash > 0 ? Color.LightBlue : Color.White;
        if (enemy)
        {
            Img("enemy_test", x, y, 32 * k, 0, 32, 32, c, flip);
            if (a.Hurt > 0)
                Box(x + 8, y + 4, 16 * a.Life / 36, 2, Color.OrangeRed);
            return;
        }
        Img("playerDown_sheet", x, y, 32 * k, 0, 32, 32, c, flip);
        if (a.Swing > 0)
        {
            int f = Math.Clamp((18 - a.Swing) / 2, 0, 8);
            foreach (string tex in new[] { "player_moveset_pickaxe-Sheet", s.Pick == 3 ? "iron-pickaxe_sheet" : s.Pick >= 2 ? "stone-pickaxe_sheet" : s.Pick == 1 ? "wood-pickaxe_sheet" : "wood-axe_sheet" })
                Img(tex, x, y, 32 * (f % 6), 32 * (f / 6), 32, 32, c, flip);
        }
        else
            Img("playerUp_sheet", x, y, 32 * k, 0, 32, 32, c, flip);
    }
    public void Scene(Session session)
    {
        s = session;
        Left = (int)Math.Round(s.Hero.X * 8) - 320;
        Top = Math.Clamp((int)Math.Round(s.Hero.Y * 8) - 194, 0, H * 8 - 360);
        b.GraphicsDevice.SetRenderTarget(Frame);
        b.Begin(samplerState: SamplerState.PointClamp);
        Sky();
        bool dirty = field.Refresh(s.Map, (Left + 320) / 8, (Top + 180) / 8);
        if (dirty)
        {
            Array.Clear(visible);
            for (int k = Lighting.Width + 1; k < visible.Length - Lighting.Width - 1; k++)
                if (field.Sky[k] > 0 || field.Fire[k] > 0)
                {
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            visible[k + dy * Lighting.Width + dx] = true;
                }
        }
        for (int pass = 0; pass < 2; pass++)
            for (int i = Left / 8 - 4; i <= Left / 8 + 84; i++)
                for (int j = Top / 8; j < Math.Min(H, Top / 8 + 65); j++)
                {
                    int z = At(i, j);
                    var t = s.Map.Front[z];
                    if (t != Tree && t != Door && t != Open && t != Bench && t != Chair && t != Furnace && t != Table && (8 * j - Top >= 360 || !visible[i - field.Left + (j - field.Top) * Lighting.Width]))
                        continue;
                    if (pass == 0)
                    {
                        if (!Solid(t))
                            TileArt(s.Map.Wall[z], 8 * i - Left, 8 * j - Top, i, j, true);
                    }
                    else
                        TileArt(t, 8 * i - Left, 8 * j - Top, i, j);
                }
        foreach (var a in s.Enemies)
            Person(a, true);
        Person(s.Hero, false);
        b.End();
        if (dirty || lastDay != s.Day)
        {
            lastDay = s.Day;
            float day = s.Day;
            for (int k = 0; k < colors.Length; k++)
            {
                float sky = field.Sky[k], v = field.Fire[k], f = v * v;
                colors[k] = new Color(Math.Min(1, sky * (.21f + .79f * day) + 1.72f * f), Math.Min(1, sky * (.29f + .71f * day) + .97f * f), Math.Min(1, sky * (.54f + .46f * day) + .51f * f));
            }
            light.SetData(colors);
        }
        b.Begin(blendState: multiply, samplerState: SamplerState.LinearClamp);
        b.Draw(light, new Rectangle(field.Left * 8 - Left, field.Top * 8 - Top, Lighting.Width * 8, Lighting.Height * 8), Color.White);
        b.End();
    }
    public void Present()
    {
        var g = b.GraphicsDevice;
        g.SetRenderTarget(null);
        b.Begin(samplerState: SamplerState.PointClamp);
        b.Draw(Frame, g.Viewport.Bounds, Color.White);
        b.End();
    }
    public void Capture(string file)
    {
        Directory.CreateDirectory("evidence");
        using var f = File.Create("evidence/" + file + ".png");
        Frame.SaveAsPng(f, 640, 360);
    }
}

