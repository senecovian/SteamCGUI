using System.Text;

namespace SteamCGUI.Services;

public static class GmaArchive
{
    public static void Extract(string archive, string destination)
    {
        using var stream = File.OpenRead(archive);
        using var reader = new BinaryReader(stream, Encoding.UTF8);
        if (!reader.ReadBytes(4).AsSpan().SequenceEqual("GMAD"u8))
        {
            throw new InvalidDataException($"{Path.GetFileName(archive)} is not a Garry's Mod archive.");
        }

        var version = reader.ReadByte();
        reader.ReadUInt64();
        reader.ReadUInt64();
        if (version > 1)
        {
            while (ReadString(reader).Length > 0)
            {
            }
        }

        ReadString(reader);
        ReadString(reader);
        ReadString(reader);
        reader.ReadInt32();
        var entries = new List<(string Name, long Size)>();
        while (reader.ReadUInt32() != 0)
        {
            var name = ReadString(reader);
            var size = reader.ReadInt64();
            reader.ReadUInt32();
            entries.Add((name, size));
        }

        var root = Path.GetFullPath(destination) + Path.DirectorySeparatorChar;
        var buffer = new byte[81920];
        foreach (var (name, size) in entries)
        {
            var path = Path.GetFullPath(Path.Combine(root, name));
            if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase) || size < 0 || size > stream.Length - stream.Position)
            {
                throw new InvalidDataException($"{Path.GetFileName(archive)} contains an invalid entry: {name}");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using var target = File.Create(path);
            for (var remaining = size; remaining > 0;)
            {
                var count = stream.Read(buffer, 0, (int)Math.Min(buffer.Length, remaining));
                if (count == 0)
                {
                    throw new EndOfStreamException();
                }

                target.Write(buffer, 0, count);
                remaining -= count;
            }
        }
    }

    private static string ReadString(BinaryReader reader)
    {
        var bytes = new List<byte>();
        byte value;
        while ((value = reader.ReadByte()) != 0)
        {
            bytes.Add(value);
        }

        return Encoding.UTF8.GetString([.. bytes]);
    }
}
