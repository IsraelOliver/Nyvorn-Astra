if (args.Contains("--test")) { Tests.Run(); return; }
using var game = new Desktop(args.FirstOrDefault() ?? "");
game.Run();
