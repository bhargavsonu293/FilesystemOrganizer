namespace SmartFileCleanup.Core.Models;

public sealed class FileItem
{
    public string FullPath { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public string Extension { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public DateTime CreatedUtc { get; init; }
    public DateTime ModifiedUtc { get; init; }
    public DateTime? AccessedUtc { get; init; }
    public string ParentDirectory { get; init; } = string.Empty;
    public bool IsReadOnly { get; init; }
}
