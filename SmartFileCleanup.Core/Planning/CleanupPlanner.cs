using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Planning;

public sealed class CleanupPlanner
{
    public IReadOnlyList<CleanupAction> BuildPlan(IEnumerable<CleanupCandidate> candidates, string reviewBinPath)
    {
        var actions = new List<CleanupAction>();
        foreach (var candidate in candidates)
        {
            var category = SanitizeFolderName(candidate.Category);
            var targetPath = Path.Combine(reviewBinPath, category, candidate.File.Name);
            actions.Add(new CleanupAction
            {
                ActionType = "Move",
                SourcePath = candidate.File.FullPath,
                TargetPath = targetPath,
                Reason = candidate.Reason
            });
        }

        return actions;
    }

    private static string SanitizeFolderName(string category)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sanitized = new string(category.Select(ch => invalidChars.Contains(ch) ? '_' : ch).ToArray());
        return string.IsNullOrWhiteSpace(sanitized) ? "Uncategorized" : sanitized;
    }
}
