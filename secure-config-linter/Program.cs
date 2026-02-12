using System.Text.RegularExpressions;

static void Help()
{
    Console.WriteLine("secure-config-linter");
    Console.WriteLine("Usage: dotnet run -- --path <file_or_folder>");
}

string? path = null;
for (int i=0;i<args.Length;i++)
{
    switch(args[i])
    {
        case "--path": path = args[++i]; break;
        case "--help":
        case "-h": Help(); return;
    }
}

if (string.IsNullOrWhiteSpace(path))
{
    Console.WriteLine("ERROR: --path required."); Help(); Environment.Exit(2);
}

IEnumerable<string> files;
if (File.Exists(path)) files = new []{ path };
else if (Directory.Exists(path)) files = Directory.EnumerateFiles(path, "*.*", SearchOption.AllDirectories);
else { Console.WriteLine("Path not found."); Environment.Exit(2); return; }

var patterns = new (string name, Regex rx, string fix)[]{
    ("Hardcoded API key", new Regex(@"(?i)(api[_-]?key|secret|token)\s*[:=]\s*['""][^'""]{16,}['""]"), "改用環境變數或 Secret Manager"),
    ("Debug enabled", new Regex(@"(?i)""detailedErrors""\s*:\s*true"), "正式環境請關閉詳細錯誤"),
    ("AllowAnyOrigin CORS", new Regex(@"(?i)AllowAnyOrigin"), "限制允許的網域來源"),
};

int issues = 0;
foreach (var f in files)
{
    var text = File.ReadAllText(f);
    foreach (var (name, rx, fix) in patterns)
    {
        if (rx.IsMatch(text))
        {
            issues++;
            Console.WriteLine($"[ISSUE] {name} in {f} → 建議：{fix}");
        }
    }
}
Console.WriteLine($"Total issues: {issues}");
Environment.Exit(issues > 0 ? 1 : 0);
