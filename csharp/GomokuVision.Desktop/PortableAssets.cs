using System;
using System.IO;
using System.Reflection;
using System.Linq;

namespace GomokuVision.Desktop;

// Portable resources are embedded at build time; no repository search or network is needed.
internal static class PortableAssets
{
    private const string Prefix = "Portable/";
    internal static string? Root { get; private set; }
    internal static bool Active => Root is not null;

    internal static void Initialize()
    {
        var assembly = typeof(PortableAssets).Assembly;
        var names = assembly.GetManifestResourceNames().Where(n => n.StartsWith(Prefix, StringComparison.Ordinal)).ToArray();
        if (names.Length == 0) return; // normal source/developer build
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GomokuVision", "Portable", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var prefix = root + Path.DirectorySeparatorChar;
            foreach (var name in names)
            {
                var relative = name.Substring(Prefix.Length).Replace('/', Path.DirectorySeparatorChar);
                var target = Path.GetFullPath(Path.Combine(root, relative));
                if (!target.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("Invalid embedded resource path: " + name);
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                using var input = assembly.GetManifestResourceStream(name) ?? throw new InvalidDataException(name);
                using var output = new FileStream(target, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                input.CopyTo(output);
            }
            if (!File.Exists(Path.Combine(root, "demo", "full_game", "full_game_961.mp4")))
                throw new InvalidDataException("Missing portable demo video");
            Root = root;
        }
        catch
        {
            try { Directory.Delete(root, true); } catch { }
            throw;
        }
    }

    internal static void Cleanup()
    {
        var root = Root;
        Root = null;
        if (root is not null) { try { Directory.Delete(root, true); } catch { } }
    }
}
