sealed class Actor
{
    public float X, Y, Vx, Vy;
    public int Life = 100, Face = 1, Swing, Hurt, Dash, Cool, Grace;
    public bool Ground;
    public bool Touch(int x, int y) => Math.Abs(World.Delta(X, x + .5f)) < 1.17f && Y > y && Y - 2.75f < y + 1;
    public void Move(World w, int dir, bool jump, bool dodge = false, bool down = false, float speed = .115f)
    {
        if (Hurt > 0)
            Hurt--;
        if (Swing > 0)
            Swing--;
        if (Cool > 0)
            Cool--;
        if (Ground)
            Grace = 5;
        else if (Grace > 0)
            Grace--;
        if (dir != 0 && Dash == 0)
            Face = dir;
        if (dodge && Cool == 0)
        {
            Dash = 11;
            Cool = 45;
        }
        if (jump && Grace > 0)
        {
            Vy = -.42f;
            Grace = 0;
        }
        Vx += Math.Clamp(dir * speed - Vx, -.026f, .026f);
        Vy = Math.Min(.48f, Vy + .021f);
        if (Dash > 0)
        {
            Dash--;
            Vx = Face * .34f;
            Vy = 0;
        }
        for (int k = 0; k < 4; k++)
        {
            float nx = X + Vx / 4;
            if (!w.Blocked(nx, Y))
                X = nx;
            else if (Ground && !w.Blocked(nx, Y - 1) && !w.Blocked(X, Y - 1))
            {
                Y--;
                X = nx;
            }
            else
                Vx = 0;
            if (X < 0)
                X += World.W;
            if (X >= World.W)
                X -= World.W;
            float ny = Y + Vy / 4;
            if (w.Blocked(X, ny, !down && Vy > 0 && Math.Floor(Y - .001f) < Math.Floor(ny - .001f)))
            {
                if (Vy > 0)
                    Y = MathF.Round(ny);
                Vy = 0;
            }
            else
                Y = ny;
        }
        Ground = Vy >= 0 && w.Blocked(X, Y + .01f, !down && Y % 1 < .001f);
    }
}
