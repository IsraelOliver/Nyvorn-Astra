using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System.Text.Json;
enum Mode
{
    Menu, Play, Bag, Pause, Help, Dead
}
sealed class Controls
{
    public static readonly int[] Bar = [1, 2, 3, 4, 6, 7, 8, 10, 5], Items = [1, 2, 3, 4, 5, 6, 7, 8, 10, 11, 12, 15, 16, 17];
    public static readonly string[] Names = ["AR", "TERRA", "PEDRA", "MADEIRA", "AREIA", "FERRO", "TOCHA", "PLATAFORMA", "PORTA", "ABERTA", "BANCADA", "CADEIRA", "AGUA", "ARVORE", "GRAMA", "COGUMELO", "FORNO", "MESA"];
    KeyboardState keys, last; MouseState mouse, previous;
    public void Poll(KeyboardState state, MouseState pointer)
    {
        last = keys;
        keys = state;
        previous = mouse;
        mouse = pointer;
    }
    public bool Held(Keys k) => keys.IsKeyDown(k);
    public bool Tap(Keys k) => Held(k) && last.IsKeyUp(k);
    public int Wheel => Math.Sign(previous.ScrollWheelValue - mouse.ScrollWheelValue);
    public int X(int w) => mouse.X * 640 / w;
    public int Y(int h) => mouse.Y * 360 / h;
    public bool Mine => mouse.LeftButton == ButtonState.Pressed;
    public bool Place => mouse.RightButton == ButtonState.Pressed && previous.RightButton == ButtonState.Released;
}
sealed partial class Desktop : Game
{
    readonly GraphicsDeviceManager graphics;
    readonly Controls key = new();
    readonly string command, folder;
    Session s;
    View view;
    Mode mode;
    Recipe[] recipes;
    string[] files = [];
    int profile = 1, seed = 71, index, recipe, mx, my, notice, cool;
    string path, message = "";
    bool back, map = true;
    public Desktop(string cmd)
    {
        command = cmd;
        folder = cmd == "--ui" ? Path.Combine("evidence", Guid.NewGuid().ToString()) : "saves";
        graphics = new(this)
        {
            PreferredBackBufferWidth = cmd == "--bench" ? 1920 : 1280,
            PreferredBackBufferHeight = cmd == "--bench" ? 1080 : 720
        };
        Window.Title = "Ny’vorn — Echoes of the Hollow Star";
        IsMouseVisible = true;
        TargetElapsedTime = TimeSpan.FromTicks(166667);
    }
    void ListFiles()
    {
        index = 0;
        files = Directory.Exists(folder) ? Directory.GetFiles(folder, $"ekko-{profile}-*.astra").OrderByDescending(File.GetLastWriteTimeUtc).ToArray() : [];
    }
    protected override void LoadContent()
    {
        recipes = JsonSerializer.Deserialize<Recipe[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Content", "recipes.json")));
        if (recipes.Length == 0 || recipes.Any(r => r.Wood < 0 || r.Stone < 0 || r.Iron < 0 || r.Station is not (0 or 10 or 16) || r.Level is < 0 or > 3 || r.Level == 0 && (!Controls.Items.Contains(r.Product) || r.Quantity <= 0)))
            throw new InvalidDataException("recipes.json");
        view = new(GraphicsDevice);
        ListFiles();
    }
    protected override void UnloadContent() => view?.Dispose();
    void Note(string text)
    {
        message = text;
        notice = 150;
    }
    bool Save()
    {
        if (s == null)
            return true;
        try
        {
            Saves.Write(s, path);
            Note("SALVO");
            return true;
        }
        catch (Exception e) { Console.Error.WriteLine(e.Message); Note("FALHA AO SALVAR / ORIGINAL PRESERVADO"); return false; }
    }
    protected override void OnExiting(object sender, ExitingEventArgs args)
    {
        if (s != null && command == "")
            Save();
        base.OnExiting(sender, args);
    }
    void MenuInput()
    {
        if (key.Tap(Keys.Escape))
            Exit();
        if (key.Tap(Keys.Tab))
        {
            profile = profile % 3 + 1;
            ListFiles();
        }
        if (key.Tap(Keys.Right))
            seed++;
        if (key.Tap(Keys.Left))
            seed--;
        if (key.Tap(Keys.Space))
            seed = Random.Shared.Next(1000000);
        if (key.Tap(Keys.Down) && index + 1 < files.Length)
            index++;
        if (key.Tap(Keys.Up) && index > 0)
            index--;
        try
        {
            if (key.Tap(Keys.N))
            {
                path = Saves.PathFor(seed, profile, folder);
                if (File.Exists(path))
                {
                    Note("SEED JA EXISTE / MUDE COM AS SETAS");
                    return;
                }
                s = new Session(seed) { Slot = 3 };
                if (!Save())
                {
                    s = null;
                    return;
                }
            }
            else if (key.Tap(Keys.Enter) && files.Length > 0)
            {
                path = files[index];
                s = Saves.Read(path);
            }
            else
                return;
            mode = s.Hero.Life == 0 ? Mode.Dead : Mode.Play;
            back = false;
            cool = 0;
            recipe = 0;
            Note("H  CONTROLES     I  CRIACAO");
        }
        catch (Exception e) { s = null; Note("ARQUIVO INVALIDO / PRESERVADO"); Console.Error.WriteLine(e.Message); }
    }
    protected override void Update(GameTime time)
    {
        if (command != "")
            return;
        key.Poll(Keyboard.GetState(), Mouse.GetState());
        HandleInput();
    }
    void HandleInput()
    {
        mx = key.X(GraphicsDevice.Viewport.Width);
        my = key.Y(GraphicsDevice.Viewport.Height);
        if (notice > 0)
            notice--;
        else
            message = "";
        if (!IsActive && command == "")
        {
            if (mode == Mode.Play)
                mode = Mode.Pause;
            return;
        }
        if (key.Tap(Keys.F11))
            graphics.ToggleFullScreen();
        if (mode == Mode.Menu)
        {
            MenuInput();
            return;
        }
        if (key.Tap(Keys.F5))
            Save();
        if (key.Tap(Keys.M))
            map = !map;
        if (mode == Mode.Dead)
        {
            if (key.Tap(Keys.Enter))
            {
                s.Revive();
                mode = Mode.Play;
            }
            return;
        }
        if (key.Tap(Keys.Escape))
        {
            mode = mode == Mode.Play ? Mode.Pause : Mode.Play;
            return;
        }
        if (mode == Mode.Pause)
        {
            if (key.Tap(Keys.Q) && Save())
            {
                mode = Mode.Menu;
                s = null;
                ListFiles();
            }
            return;
        }
        if (key.Tap(Keys.H))
            mode = mode == Mode.Help ? Mode.Play : Mode.Help;
        if (mode == Mode.Help)
            return;
        if (key.Tap(Keys.I))
            mode = mode == Mode.Bag ? Mode.Play : Mode.Bag;
        int dir = (key.Held(Keys.D) ? 1 : 0) - (key.Held(Keys.A) ? 1 : 0);
        if (mode == Mode.Bag)
        {
            if (key.Tap(Keys.D) || key.Tap(Keys.A))
                Select(Controls.Items, dir);
            recipe = (recipe + recipes.Length + (key.Tap(Keys.S) ? 1 : 0) - (key.Tap(Keys.W) ? 1 : 0)) % recipes.Length;
            if (key.Tap(Keys.Enter))
                Note(s.Craft(recipes[recipe]) ? "CRIADO" : "VERIFIQUE MATERIAIS / NIVEL / ESTACAO");
            return;
        }
        for (int i = 0; i < 9; i++)
            if (key.Tap(Keys.D1 + i))
                s.Slot = Controls.Bar[i];
        if (key.Wheel != 0)
            Select(Controls.Bar, key.Wheel);
        if (key.Tap(Keys.B))
            back = !back;
        if (key.Tap(Keys.R))
        {
            s.Pulse();
            Note(s.Closest(true) >= 0 ? "HUB ATIVO" : "PULSO");
        }
        if (key.Tap(Keys.T))
            Note(s.Travel() ? "TRAVESSIA" : "ATIVE DOIS HUBS E LIBERE A CHEGADA");
        int x = (int)Math.Floor((mx + view.Left) / 8f), y = (my + view.Top) / 8;
        if (cool > 0)
            cool--;
        if (key.Mine && cool == 0 && s.Edit(x, y, true, back))
        {
            cool = 12 - 2 * s.Pick;
            s.Hero.Swing = 18;
            s.Hero.Face = mx < 320 ? -1 : 1;
        }
        if (key.Place && !(!back && s.Toggle(x, y)) && !s.Edit(x, y, false, back))
            Note("LOCAL OU ITEM INDISPONIVEL");
        s.Update(dir, key.Tap(Keys.Space), key.Tap(Keys.LeftShift), key.Held(Keys.F), key.Held(Keys.S));
        if (s.Hero.Life == 0)
            mode = Mode.Dead;
        void Select(int[] slots, int d) => s.Slot = slots[(Array.IndexOf(slots, s.Slot) + slots.Length + d) % slots.Length];
    }
    protected override void Draw(GameTime time)
    {
        if (command != "")
        {
            Diagnostics();
            return;
        }
        if (mode == Mode.Menu)
            view.Menu(files, index, seed, profile, message);
        else
        {
            view.Scene(s);
            view.Overlay(mode, recipes, recipe, mx, my, message, map, back);
        }
        view.Present();
    }
}
