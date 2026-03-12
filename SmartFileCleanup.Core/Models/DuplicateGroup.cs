namespace SmartFileCleanup.Core.Models;

public sealed class DuplicateGroup
{
    public string Hash { get; init; } = string.Empty;
    public List<FileItem> Files { get; init; } = new();
    public long TotalBytes { get; init; }
}
