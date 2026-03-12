namespace SmartFileCleanup.Core.Models;

public sealed class CleanupAction
{
    public string ActionType { get; init; } = string.Empty;
    public string SourcePath { get; init; } = string.Empty;
    public string TargetPath { get; init; } = string.Empty;
    public string Reason { get; init; } = string.Empty;
}
