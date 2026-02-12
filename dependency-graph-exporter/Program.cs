using System.Text.Json;

static void Help()
{
    Console.WriteLine("dependency-graph-exporter");
    Console.WriteLine("Usage: dotnet run -- --lock <packages.lock.json> [--out graph.dot]");
}

string? lockPath = null;
string outPath = "graph.dot";
for (int i=0;i<args.Length;i++)
{
    switch(args[i])
    {
        case "--lock": lockPath = args[++i]; break;
        case "--out": outPath = args[++i]; break;
        case "--help":
        case "-h": Help(); return;
    }
}
if (string.IsNullOrWhiteSpace(lockPath) || !File.Exists(lockPath))
{
    Console.WriteLine("ERROR: --lock required."); Help(); Environment.Exit(2);
}

using var doc = JsonDocument.Parse(File.OpenRead(lockPath));
var edges = new List<(string from, string to)>();

if (doc.RootElement.TryGetProperty("dependencies", out var deps))
{
    foreach (var tfm in deps.EnumerateObject())
    {
        foreach (var pkg in tfm.Value.EnumerateObject())
        {
            var from = pkg.Name;
            if (pkg.Value.TryGetProperty("dependencies", out var sub) && sub.ValueKind == JsonValueKind.Object)
            {
                foreach (var d in sub.EnumerateObject())
                    edges.Add((from, d.Name));
            }
        }
    }
}

var sb = new System.Text.StringBuilder();
sb.AppendLine("digraph deps {");
sb.AppendLine("  rankdir=LR;");
foreach (var e in edges.Distinct())
    sb.AppendLine($"  \"{e.from}\" -> \"{e.to}\";");
sb.AppendLine("}");
File.WriteAllText(outPath, sb.ToString());
Console.WriteLine($"Wrote: {outPath}");
