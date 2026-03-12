namespace SmartFileCleanup.Core.Models;

public sealed class CleanupCandidate
{
    public FileItem File { get; init; } = default!;
    public string Category { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
    public int Confidence { get; init; }
}
