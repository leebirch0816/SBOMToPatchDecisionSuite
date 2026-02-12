using System.Text.Json;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

static void Help()
{
    Console.WriteLine("trivy-policy-gate");
    Console.WriteLine("Usage: dotnet run -- --trivy <trivy.json> --exceptions <exceptions.yml> [--maxHigh 0] [--maxCritical 0]");
}

string? trivyPath = null;
string? exceptionsPath = null;
int maxHigh = 0;
int maxCritical = 0;

for (int i=0;i<args.Length;i++)
{
    switch(args[i])
    {
        case "--trivy": trivyPath = i+1<args.Length? args[++i]: null; break;
        case "--exceptions": exceptionsPath = i+1<args.Length? args[++i]: null; break;
        case "--maxHigh": maxHigh = int.Parse(args[++i]); break;
        case "--maxCritical": maxCritical = int.Parse(args[++i]); break;
        case "--help":
        case "-h": Help(); return;
    }
}

if (string.IsNullOrWhiteSpace(trivyPath) || string.IsNullOrWhiteSpace(exceptionsPath))
{
    Console.WriteLine("ERROR: --trivy and --exceptions are required.");
    Help(); Environment.Exit(2);
}

var exceptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
var deserializer = new DeserializerBuilder()
    .WithNamingConvention(CamelCaseNamingConvention.Instance)
    .Build();

var yml = File.ReadAllText(exceptionsPath);
var obj = deserializer.Deserialize<Dictionary<string, object>>(yml);
if (obj != null && obj.TryGetValue("allow", out var allowObj) && allowObj is IEnumerable<object> allowList)
{
    foreach (var item in allowList)
        exceptions.Add(item.ToString() ?? "");
}

using var doc = JsonDocument.Parse(File.OpenRead(trivyPath));
int high = 0, critical = 0;

void CountVuln(JsonElement vuln)
{
    var id = vuln.TryGetProperty("VulnerabilityID", out var vid) ? vid.GetString() : null;
    var sev = vuln.TryGetProperty("Severity", out var s) ? s.GetString() : null;
    if (id != null && exceptions.Contains(id)) return;

    if (string.Equals(sev, "HIGH", StringComparison.OrdinalIgnoreCase)) high++;
    if (string.Equals(sev, "CRITICAL", StringComparison.OrdinalIgnoreCase)) critical++;
}

if (doc.RootElement.ValueKind == JsonValueKind.Array)
{
    foreach (var result in doc.RootElement.EnumerateArray())
    {
        if (result.TryGetProperty("Vulnerabilities", out var vulns) && vulns.ValueKind == JsonValueKind.Array)
            foreach (var v in vulns.EnumerateArray()) CountVuln(v);
    }
}

Console.WriteLine($"CRITICAL={critical} (max {maxCritical}), HIGH={high} (max {maxHigh})");
if (critical > maxCritical || high > maxHigh)
{
    Console.WriteLine("FAIL: policy gate blocked the build.");
    Environment.Exit(1);
}
Console.WriteLine("PASS");
