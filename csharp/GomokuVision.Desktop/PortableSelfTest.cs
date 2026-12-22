using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Security.Cryptography;

namespace GomokuVision.Desktop;

internal static class PortableSelfTest
{
    internal static void Run(string report)
    {
        var root = PortableAssets.Root ?? throw new InvalidOperationException("Not a portable build");
        var demo = Path.Combine(root, "demo", "full_game");
        var video = Path.Combine(demo, "full_game_961.mp4");
        var oracle = Path.Combine(root, "results", "full_game_demo", "moves.csv");
        string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
        if (Hash(video) != "0518c8f5e0627e396ca1e4d5a9e0ff687008f8c90efe0b9ac91875c29c594641" ||
            Hash(oracle) != "e61a6da9a5808c7b22e7aa80a3eb9b1c20fd2ac89b187c7d2b822be934c6c5f0")
            throw new InvalidDataException("Embedded demo hash mismatch");
        using (var reader = new VideoFrameReader(video))
        {
            if (reader.FrameCount != 961 || reader.ReadPng(0).Length == 0 ||
                reader.ReadPng(480).Length == 0 || reader.ReadPng(960).Length == 0)
                throw new InvalidDataException("Video decoding failed");
        }
        // Exercises WPF XAML initialization and loading bundled results without displaying a window.
        var window = new MainWindow();
        var output = Path.Combine(root, "selftest-output");
        var opts = GomokuVision.Options.Parse(new[] {
            "--input", video, "--calibration", Path.Combine(demo, "checkerboard_points.csv"),
            "--black-template", Path.Combine(demo, "black.png"), "--white-template", Path.Combine(demo, "white.png"),
            "--output-dir", output, "--sample-every", "6", "--full-scan-every", "4", "--scale", "0.5"
        });
        GomokuVision.Program.Run(opts);
        string[] Sequence(string path) => File.ReadLines(path).Skip(1).Select(line => {
            var fields = line.Split(',');
            return fields[2] + ":" + fields[5];
        }).ToArray();
        var expected = Sequence(oracle);
        var observed = Sequence(Path.Combine(output, "moves.csv"));
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(output, "summary.json")));
        var summary = data.RootElement;
        if (expected.Length != 41 || !expected.SequenceEqual(observed) ||
            summary.GetProperty("winner").GetString() != "Black" ||
            summary.GetProperty("frames_read").GetInt32() != 961 ||
            summary.GetProperty("frames_analyzed").GetInt32() != 161)
            throw new InvalidDataException("Full-game recognition does not match the 41-move oracle");
        File.WriteAllText(report, JsonSerializer.Serialize(new {
            status="PASS", embedded_sha256=true, decoded_frames=new[]{1,481,961},
            wpf_initialized=true, moves=41, frames_read=961, frames_analyzed=161, winner="Black",
            interactive_gui_tested=false
        }, new JsonSerializerOptions { WriteIndented=true }));
        GC.KeepAlive(window);
    }
}
