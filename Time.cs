sealed partial class Session
{
    public float Clock => Tick % 21600 / 21600f;
    public bool Eclipse => Tick / 21600 % 4 == 2 && Clock < .04f;
    public bool Rain => Tick % 9000 > 7200;
    public float Day => Eclipse ? .12f : Math.Clamp(.5f + MathF.Cos(Clock * MathF.Tau) * .85f, 0, 1) * (Rain ? .72f : 1);
}
