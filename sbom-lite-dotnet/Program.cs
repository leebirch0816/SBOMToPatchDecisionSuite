using System.Text.Json;

static void Help()
{
    Console.WriteLine("sbom-lite-dotnet");
    Console.WriteLine("Usage: dotnet run -- --lock <path_to_packages.lock.json> [--baseline <baseline.json>] [--out <out.json>]");
}

string? lockPath = null;
string? baselinePath = null;
string outPath = "sbom.json";

for (int i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--lock":
            lockPath = i + 1 < args.Length ? args[++i] : null;
            break;
        case "--baseline":
            baselinePath = i + 1 < args.Length ? args[++i] : null;
            break;
        case "--out":
            outPath = i + 1 < args.Length ? args[++i] : outPath;
            break;
        case "--help":
        case "-h":
            Help();
            return;
    }
}

if (string.IsNullOrWhiteSpace(lockPath) || !File.Exists(lockPath))
{
    Console.WriteLine("ERROR: --lock is required and must exist.");
    Help();
    Environment.Exit(2);
}

using var stream = File.OpenRead(lockPath);
using var doc = JsonDocument.Parse(stream);

// packages.lock.json: dependencies -> { "TargetFramework": { "Package": { "type": "...", "resolved": "x.y.z" } } }
var results = new List<object>();
if (doc.RootElement.TryGetProperty("dependencies", out var deps))
{
    foreach (var tfm in deps.EnumerateObject())
    {
        foreach (var pkg in tfm.Value.EnumerateObject())
        {
            var name = pkg.Name;
            var resolved = pkg.Value.TryGetProperty("resolved", out var r) ? r.GetString() : null;
            results.Add(new { name, version = resolved, tfm = tfm.Name });
        }
    }
}

var sbom = new {
    schema = "sbom-lite",
    generatedAt = DateTimeOffset.UtcNow,
    packages = results.OrderBy(x => ((dynamic)x).name).ToList()
};

var json = JsonSerializer.Serialize(sbom, new JsonSerializerOptions{ WriteIndented = true });
File.WriteAllText(outPath, json);
Console.WriteLine($"Wrote: {outPath}");

if (!string.IsNullOrWhiteSpace(baselinePath) && File.Exists(baselinePath))
{
    using var bdoc = JsonDocument.Parse(File.OpenRead(baselinePath));
    var bset = new HashSet<string>();
    foreach (var p in bdoc.RootElement.GetProperty("packages").EnumerateArray())
    {
        var key = $"{p.GetProperty("name").GetString()}@{p.GetProperty("version").GetString()}";
        bset.Add(key);
    }

    var cset = new HashSet<string>();
    foreach (var p in JsonDocument.Parse(File.OpenRead(outPath)).RootElement.GetProperty("packages").EnumerateArray())
    {
        var key = $"{p.GetProperty("name").GetString()}@{p.GetProperty("version").GetString()}";
        cset.Add(key);
    }

    var added = cset.Except(bset).OrderBy(x => x).ToList();
    var removed = bset.Except(cset).OrderBy(x => x).ToList();

    var md = new System.Text.StringBuilder();
    md.AppendLine("# SBOM Diff Report");
    md.AppendLine($"Generated: {DateTimeOffset.UtcNow}");
    md.AppendLine();
    md.AppendLine("## Added");
    foreach (var a in added) md.AppendLine($"- {a}");
    md.AppendLine();
    md.AppendLine("## Removed");
    foreach (var r2 in removed) md.AppendLine($"- {r2}");

    File.WriteAllText("sbom-diff.md", md.ToString());
    Console.WriteLine("Wrote: sbom-diff.md");
}
