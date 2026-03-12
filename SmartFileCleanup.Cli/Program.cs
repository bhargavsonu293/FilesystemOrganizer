using SmartFileCleanup.Core.Models;
using SmartFileCleanup.Core.Planning;
using SmartFileCleanup.Infrastructure.Services;

if (args.Length == 0)
{
    Console.WriteLine("Usage: SmartFileCleanup.Cli <folder-path> [stale-days]");
    return;
}

var rootPath = Path.GetFullPath(args[0]);
var staleDays = args.Length > 1 && int.TryParse(args[1], out var parsedDays) ? parsedDays : 120;
var runRoot = Path.Combine(rootPath, "ReviewBin");
var artifactsDir = Path.Combine(rootPath, "cleanup-artifacts");
Directory.CreateDirectory(artifactsDir);

Console.WriteLine($"Scanning: {rootPath}");

var scanner = new FileScanner();
var duplicateDetector = new Sha256DuplicateDetector();
var rules = new DefaultRuleEngine();
var planner = new CleanupPlanner();
var reportWriter = new JsonReportWriter();
var copilot = new CopilotCliAdapter();
var executor = new MoveExecutor();

var files = scanner.Scan(rootPath)
    .Where(f => !f.FullPath.StartsWith(runRoot, StringComparison.OrdinalIgnoreCase))
    .Where(f => !f.FullPath.StartsWith(artifactsDir, StringComparison.OrdinalIgnoreCase))
    .ToList();

var duplicates = duplicateDetector.FindDuplicates(files);
var candidates = rules.Classify(files, duplicates, DateTime.UtcNow)
    .Where(c => (DateTime.UtcNow - c.File.ModifiedUtc).TotalDays >= staleDays || c.Category is "Duplicates" or "Logs")
    .ToList();

var summary = new ScanSummary
{
    RootPath = rootPath,
    FileCount = files.Count,
    TotalSizeBytes = files.Sum(x => x.SizeBytes),
    LargestFiles = files.OrderByDescending(x => x.SizeBytes).Take(100).ToList(),
    DuplicateGroups = duplicates.ToList(),
    Candidates = candidates,
    ExtensionBreakdown = files.GroupBy(x => x.Extension)
        .ToDictionary(g => string.IsNullOrWhiteSpace(g.Key) ? "<none>" : g.Key, g => g.Count(), StringComparer.OrdinalIgnoreCase)
};

var scanReportPath = Path.Combine(artifactsDir, "scan-report.json");
reportWriter.Write(summary, scanReportPath);
WriteMarkdownSummary(summary, Path.Combine(artifactsDir, "summary.md"));

Console.WriteLine($"Files scanned: {summary.FileCount}");
Console.WriteLine($"Candidates: {summary.Candidates.Count}");
Console.WriteLine($"Duplicates: {summary.DuplicateGroups.Count}");

Console.WriteLine("Request Copilot recommendations? (y/n)");
if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
{
    var recommendations = copilot.GetRecommendations(summary, artifactsDir);
    Console.WriteLine("Copilot response saved to cleanup-artifacts/copilot-raw-output.txt");
    Console.WriteLine(recommendations[..Math.Min(1000, recommendations.Length)]);
}

var actions = planner.BuildPlan(summary.Candidates, runRoot);
Console.WriteLine("\nPlanned actions (first 20):");
foreach (var action in actions.Take(20))
{
    Console.WriteLine($"[Move] {action.SourcePath}");
    Console.WriteLine($"  Reason: {action.Reason}");
    Console.WriteLine($"  Target: {action.TargetPath}");
}

Console.WriteLine($"\nApprove moving {actions.Count} files to ReviewBin? (y/n)");
if (Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) == true)
{
    executor.Execute(actions, rootPath, runRoot, allowOverwrite: false);
    File.WriteAllLines(Path.Combine(artifactsDir, "executed-actions.log"), actions.Select(a => $"{a.ActionType}|{a.SourcePath}|{a.TargetPath}|{a.Reason}"));
    Console.WriteLine("Execution completed.");
}
else
{
    Console.WriteLine("Execution skipped.");
}

static void WriteMarkdownSummary(ScanSummary summary, string path)
{
    using var writer = new StreamWriter(path);
    writer.WriteLine("# Smart File Cleanup Summary");
    writer.WriteLine();
    writer.WriteLine($"- Generated: {summary.GeneratedUtc:u}");
    writer.WriteLine($"- Root: `{summary.RootPath}`");
    writer.WriteLine($"- Files scanned: {summary.FileCount}");
    writer.WriteLine($"- Total size: {summary.TotalSizeBytes:N0} bytes");
    writer.WriteLine($"- Duplicate groups: {summary.DuplicateGroups.Count}");
    writer.WriteLine($"- Cleanup candidates: {summary.Candidates.Count}");
    writer.WriteLine();
    writer.WriteLine("## Top 20 Largest Files");
    foreach (var file in summary.LargestFiles.Take(20))
    {
        writer.WriteLine($"- `{file.FullPath}` ({file.SizeBytes:N0} bytes)");
    }
}
