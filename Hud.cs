using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using static Tile;
sealed partial class View
{
    const string Letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-+. />:<[]!?";
    static readonly string[] Font = "0E11111F111111 1E11111E11111E 0F10101010100F 1E11111111111E 1F10101E10101F 1F10101E101010 0F10101711110F 1111111F111111 0E04040404040E 0702020212120C 11121418141211 1010101010101F 111B1515111111 11191513111111 0E11111111110E 1E11111E101010 0E11111115120D 1E11111E141211 0F10100E01011E 1F040404040404 1111111111110E 11111111110A04 1111111515150A 11110A040A1111 11110A04040404 1F01020408101F 0E11131519110E 040C040404040E 0E11010204081F 1E01010E01011E 02060A121F0202 1F10101E01011E 0E10101E11110E 1F010204080808 0E11110E11110E 0E11110F01010E 0000001F000000 0004041F040400 00000000000C0C 00000000000000 01010204081010 10080402040810 00040000040000 01020408040201 0E08080808080E 0E02020202020E 04040404040004 0E110102040004".Split();
    readonly Color gold = new(255, 201, 111), ink = new(16, 18, 37, 244), mint = new(119, 233, 205);
    void Text(string msg, int x, int y, Color? color = null, int scale = 1)
    {
        foreach (char ch in msg)
        {
            int n = Letters.IndexOf(ch);
            if (n >= 0)
                for (int j = 0; j < 7; j++)
                {
                    int row = Convert.ToInt32(Font[n].Substring(j * 2, 2), 16);
                    for (int k = 0; k < 5; k++)
                        if ((row & (16 >> k)) != 0)
                            Box(x + k * scale, y + j * scale, scale, scale, color ?? Color.White);
                }
            x += scale * 6;
        }
    }
    void Panel(int x, int y, int w, int h)
    {
        Box(x - 1, y - 1, w + 2, h + 2, new Color(146, 109, 69));
        Box(x, y, w, h, ink);
    }
    public void Menu(string[] files, int index, int seed, int profile, string note)
    {
        b.GraphicsDevice.SetRenderTarget(Frame);
        b.Begin(samplerState: SamplerState.PointClamp);
        b.Draw(art["background_menu"], Frame.Bounds, Color.White);
        Panel(35, 65, 284, 224);
        Text("NY VORN", 55, 83, gold, 3);
        Box(93, 83, 3, 6, gold);
        Text("ECHOES OF THE HOLLOW STAR", 55, 113, mint);
        Text($"EKKO  {profile}   TAB  TROCAR PERFIL", 55, 141);
        Text($"<  ELYRA   {seed}  >    N  NOVO", 55, 161, gold);
        Text("MUNDOS   CIMA / BAIXO   ENTER  ABRIR", 55, 186, mint);
        int start = Math.Max(0, index - 3);
        for (int j = start; j < Math.Min(start + 4, files.Length); j++)
            Text((index == j ? "> " : "  ") + Path.GetFileNameWithoutExtension(files[j]).ToUpperInvariant(), 55, 202 + (j - start) * 12, index == j ? gold : Color.White);
        Text(note.Length > 0 ? note : "F11  TELA CHEIA     ESC  SAIR", 55, 266);
        b.End();
    }
    public void Overlay(Mode mode, Recipe[] recipes, int recipe, int mx, int my, string note, bool minimap, bool back)
    {
        b.Begin(samplerState: SamplerState.PointClamp);
        foreach (var (i, f) in s.Network)
        {
            if (!f.Seen || !f.Hub && s.Reveal == 0 && f.Signal == 0)
                continue;
            int x = (int)(World.Delta(i % World.W, Left / 8f) * 8) + 4, y = i / World.W * 8 - Top + 4;
            if (x < 0 || x > 640 || y < 0 || y > 360)
                continue;
            var c = f.Vitality == 0 ? Color.Gray : f.Mutation > 0 ? Color.OrangeRed : f.Active ? gold : mint;
            if (s.Reveal > 0 || f.Signal > 0)
            {
                foreach (int dx in new[] { 0, 1 })
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy <= 0)
                            continue;
                        if (s.Network.TryGetValue(World.At(i % World.W + dx, i / World.W + dy), out var dest) && dest.Seen)
                            for (int j = 0; j < 8; j++)
                            {
                                int bend = (int)Math.Round(Math.Sin(Math.PI * j / 8) * Math.Sin(i * .7) * 1.8);
                                int px = x + j * dx - bend * dy, py = y + j * dy + bend * dx;
                                Box(px - 1, py - 1, 3, 3, c * .08f);
                                Box(px, py, 1, 1, c * (.39f + Math.Min(f.Signal, 180) / 380f));
                            }
                    }
                if (f.Signal > 0)
                {
                    int wave = (s.Tick / 3 + i) % 12;
                    Box(x - 2, y - 2, 5, 5, c * .18f);
                    Box(x, y, 1, 1, wave < 4 ? Color.White : c);
                }
                else
                    Box(x, y, 1, 1, c);
            }
            if (f.Hub)
                Img("tissue_reveal-Sheet", x - 11, y - 11, 22 * (f.Active ? 22 : 12 + s.Tick / 6 % 10), 0, 22, 22, c);
        }
        Panel(9, 9, 127, 24);
        Text("EKKO", 15, 14, gold);
        Box(15, 25, 110, 4, Color.DarkSlateGray);
        Box(15, 25, s.Hero.Life * 110 / 100, 4, Color.IndianRed);
        Text($"{s.Hero.Life}   LV {s.Pick}", 66, 14);
        Panel(273, 9, 94, 15);
        Text(s.Eclipse ? "ECLIPSE" : s.Rain ? "CHUVA" : s.Day > .4 ? "ELYRA" : "NOITE", 280, 13, mint);
        int mins = (720 + s.Tick / 15) % 1440;
        Text($"{mins / 60:00}:{mins % 60:00}", 328, 13);
        if (minimap)
        {
            Panel(521, 10, 108, 56);
            Array.Clear(pixels);
            for (int x = -51; x <= 51; x++)
                for (int y = -25; y <= 25; y++)
                {
                    int u = (int)s.Hero.X + x, v = (int)s.Hero.Y + y;
                    var t = s.Map.Get(u, v);
                    if (World.Solid(t) || t == Water || t == Torch)
                        pixels[x + 51 + (y + 25) * 103] = t == Grass ? Color.GreenYellow : t == Water ? Color.Blue : t == Torch ? gold : new Color(131, 100, 85);
                    if (s.Network.TryGetValue(World.At(u, v), out var f) && f.Seen)
                        pixels[x + 51 + (y + 25) * 103] = mint;
                }
            radar.SetData(pixels);
            b.Draw(radar, new Vector2(524, 13), Color.White);
            Box(574, 37, 3, 3, Color.White);
        }
        for (int k = 0; k < 9; k++)
        {
            int slot = Controls.Bar[k], x = 208 + 25 * k;
            Img("toolbar", x, 326, k * 23, 0, 22, 22);
            if (slot == 8)
                Img("wood_door", x + 7, 332, 0, 8, 8, 8);
            else
                TileArt((Tile)slot, x + 7, 332, 0, 0);
            if (slot == s.Slot)
                Img("toolbar", x, 326, 0, 23, 22, 22);
            Text(s.Bag[slot].ToString(), x + 3, 344, gold);
        }
        Panel(9, 324, 164, 25);
        Text((back ? "PAREDE " : "BLOCO ") + Controls.Names[s.Slot], 15, 330, gold);
        Text("I  INVENTARIO   H  AJUDA", 15, 340);
        if (note != "")
        {
            Panel(180, 301, 280, 15);
            Text(note, 190, 305, mint);
        }
        if (mode == Mode.Play)
        {
            int x = (int)Math.Floor((Left + mx) / 8f) * 8 - Left, y = (Top + my) / 8 * 8 - Top;
            Box(x, y, 8, 1, gold);
            Box(x, y + 7, 8, 1, gold);
            Box(x, y, 1, 8, gold);
            Box(x + 7, y, 1, 8, gold);
        }
        if (mode == Mode.Bag)
        {
            Panel(61, 69, 518, 215);
            Text("INVENTARIO", 76, 83, gold, 2);
            Text("CRIACAO", 308, 83, gold, 2);
            for (int j = 0; j < Controls.Items.Length; j++)
            {
                int id = Controls.Items[j];
                int x = 78 + j / 8 * 111, y = 114 + j % 8 * 16;
                Text($"{Controls.Names[id]} {s.Bag[id]}", x, y, id == s.Slot ? gold : Color.White);
            }
            for (int j = 0; j < recipes.Length; j++)
            {
                var r = recipes[j];
                Text($"{r.Name}  {Math.Max(1, r.Quantity)}", 308, 110 + j * 12, j == recipe ? gold : Color.White);
            }
            var a = recipes[recipe];
            Text($"MADEIRA {a.Wood}  PEDRA {a.Stone}  FERRO {a.Iron}", 308, 235, mint);
            Text(a.Station == 0 ? "MANUAL" : "PERTO DE " + Controls.Names[a.Station], 308, 247);
            Text("A/D  ITEM      W/S  RECEITA      ENTER  CRIAR     I  VOLTAR", 78, 265, gold);
        }
        if (mode is Mode.Help or Mode.Pause or Mode.Dead)
        {
            Panel(127, 94, 386, 165);
            Text(mode == Mode.Dead ? "EKKO CAIU" : mode == Mode.Help ? "CONTROLES" : "PAUSA", 146, 110, gold, 2);
            string[] rows = mode == Mode.Dead ? ["ENTER   RETORNAR A SUPERFICIE"] : mode == Mode.Pause ? ["ESC   CONTINUAR", "F5   SALVAR", "F11   TELA CHEIA", "M   MINIMAPA", "Q   SALVAR E IR AO MENU"] : ["A D   MOVER    ESPACO   SALTAR    SHIFT   ESQUIVA", "S   DESCER PLATAFORMA    F   ATACAR", "MOUSE ESQ   EXTRAIR    DIR   CONSTRUIR / PORTA", "B   PAREDES    1-9 / RODA   SELECIONAR    I   CRIAR", "R   PULSO / ATIVAR HUB    T   VIAJAR ENTRE HUBS", "M   MAPA    F5   SALVAR    ESC   PAUSA", "CORTE ARVORES NA BASE E CRIE UMA PICARETA"];
            for (int j = 0; j < rows.Length; j++)
                Text(rows[j], 146, 141 + 14 * j);
        }
        b.End();
    }
}
