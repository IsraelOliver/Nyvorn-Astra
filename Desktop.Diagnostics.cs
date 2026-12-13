using Microsoft.Xna.Framework.Input;
sealed partial class Desktop
{
    readonly List<double> intervals = new();
    readonly System.Diagnostics.Stopwatch watch = new();
    void Diagnostics()
    {
        if (command == "--ui")
        {
            void Step(Keys input, Mode expect)
            {
                key.Poll(new KeyboardState(input), default);
                HandleInput();
                if (mode != expect)
                    throw new Exception($"{input} expected {expect} got {mode}");
            }
            Step(Keys.Tab, Mode.Menu);
            Step(Keys.Right, Mode.Menu);
            Step(Keys.N, Mode.Play);
            Step(Keys.D, Mode.Play);
            Step(Keys.I, Mode.Bag);
            Step(Keys.S, Mode.Bag);
            Step(Keys.I, Mode.Play);
            Step(Keys.H, Mode.Help);
            Step(Keys.Escape, Mode.Play);
            Step(Keys.None, Mode.Play);
            Step(Keys.Escape, Mode.Pause);
            int tick = s.Tick;
            Step(Keys.D, Mode.Pause);
            Step(Keys.Q, Mode.Menu);
            Step(Keys.Enter, Mode.Play);
            if (s.Tick != tick || s.Map.Seed != 72 || profile != 2)
                throw new Exception("session mismatch");
            s.Hero.Life = 0;
            Step(Keys.None, Mode.Dead);
            Step(Keys.Enter, Mode.Play);
            Console.WriteLine("OK UI profile, seed, create, move, bag, help, pause, save, load, revive");
            Exit();
            return;
        }
        if (command == "--bench")
        {
            if (s == null)
            {
                s = new Session(71) { Slot = 3 };
                Console.WriteLine(GraphicsDevice.Viewport.Bounds);
            }
            if (watch.IsRunning)
                intervals.Add(watch.Elapsed.TotalMilliseconds);
            watch.Restart();
            s.Update(intervals.Count % 160 < 80 ? 1 : -1);
            view.Scene(s);
            view.Overlay(Mode.Play, recipes, 0, 300, 200, "", true, false);
            view.Present();
            if (intervals.Count == 330)
            {
                var a = intervals.Skip(30).Order().ToArray();
                Console.WriteLine($"frames {1000 / a.Average():F2} fps median {a[150]:F2} p95 {a[285]:F2} worst {a.Last():F2} ms RSS {System.Diagnostics.Process.GetCurrentProcess().WorkingSet64 / 1048576} MiB");
                Exit();
            }
            return;
        }

        if (command != "")
        {
            Audit.Run(command, view, recipes);
            Exit();
            return;
        }
    }
}
