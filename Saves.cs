using System.Text.Json;
using System.Security.Cryptography;
using static World;
static class Saves
{
    static readonly JsonSerializerOptions Options = new() { IncludeFields = true };
    public static string PathFor(int seed, int profile, string folder) => Path.Combine(folder, $"ekko-{profile}-{seed}.astra");
    public static void Write(Session s, string path)
    {
        Validate(s);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        if (File.Exists(path))
            Read(path);
        byte[] data = JsonSerializer.SerializeToUtf8Bytes(s, Options);
        string temp = path + "." + Guid.NewGuid() + ".tmp";
        using (var stream = File.Create(temp))
        {
            stream.Write("ASTRA01"u8);
            stream.Write(SHA256.HashData(data));
            stream.Write(data);
            stream.Flush(true);
        }
        File.Move(temp, path, true);
    }
    public static Session Read(string path)
    {
        if (new FileInfo(path).Length > 10000000)
            throw new InvalidDataException();
        var bytes = File.ReadAllBytes(path);
        if (bytes.Length < 40 || !bytes.AsSpan(0, 7).SequenceEqual("ASTRA01"u8) || !bytes.AsSpan(7, 32).SequenceEqual(SHA256.HashData(bytes.AsSpan(39))))
            throw new InvalidDataException();
        var s = JsonSerializer.Deserialize<Session>(bytes.AsSpan(39), Options);
        Validate(s);
        return s;
    }
    static void Validate(Session s)
    {
        if (s?.Map == null || s.Hero == null || s.Map.Front?.Length != N || s.Map.Wall?.Length != N || s.Map.Surface?.Length != W || s.Map.Surface.Any(h => h < 3 || h >= H) || s.Moisture?.Length != N || s.Bag?.Length != 20 || s.Bag.Any(v => v < 0) || s.Pick is < 0 or > 3 || s.Slot is < 0 or > 17 || s.Enemies == null || s.Network == null || s.Tick < 0 || s.Network.Any(p => p.Key < 0 || p.Key >= N || p.Value == null || p.Value.Flow <= 0 || p.Value.Vitality is < 0 or > 100) || s.Map.Front.Concat(s.Map.Wall).Any(t => t > Tile.Table) || s.Enemies.Append(s.Hero).Any(a => a == null || a.X < 0 || a.X >= W || a.Y < 3 || a.Y >= H || a.Life is < 0 or > 100))
            throw new InvalidDataException("Sessao invalida");
    }
}
