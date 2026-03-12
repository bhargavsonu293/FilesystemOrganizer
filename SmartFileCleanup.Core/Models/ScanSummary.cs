namespace SmartFileCleanup.Core.Models;

public sealed class ScanSummary
{
    public string RootPath { get; init; } = string.Empty;
    public int FileCount { get; init; }
    public long TotalSizeBytes { get; init; }
    public List<FileItem> LargestFiles { get; init; } = new();
    public List<DuplicateGroup> DuplicateGroups { get; init; } = new();
    public Dictionary<string, int> ExtensionBreakdown { get; init; } = new(StringComparer.OrdinalIgnoreCase);
    public List<CleanupCandidate> Candidates { get; init; } = new();
    public DateTime GeneratedUtc { get; init; } = DateTime.UtcNow;
}
