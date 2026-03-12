using SmartFileCleanup.Core.Interfaces;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class MoveExecutor : IExecutor
{
    public void Execute(IReadOnlyList<CleanupAction> actions, string rootPath, string reviewBinPath, bool allowOverwrite)
    {
        var fullRoot = Path.GetFullPath(rootPath);
        var fullReviewBin = Path.GetFullPath(reviewBinPath);

        Directory.CreateDirectory(fullReviewBin);

        foreach (var action in actions)
        {
            if (!action.ActionType.Equals("Move", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            EnsurePathInside(action.SourcePath, fullRoot, "Source");
            EnsurePathInside(action.TargetPath, fullReviewBin, "Target");

            var source = Path.GetFullPath(action.SourcePath);
            var target = Path.GetFullPath(action.TargetPath);

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);

            if (!File.Exists(source))
            {
                continue;
            }

            if (File.Exists(target))
            {
                if (!allowOverwrite)
                {
                    continue;
                }

                File.Delete(target);
            }

            File.Move(source, target);
        }
    }

    private static void EnsurePathInside(string path, string allowedRoot, string label)
    {
        var full = Path.GetFullPath(path);
        if (!full.StartsWith(allowedRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"{label} path is outside allowed root: {path}");
        }
    }
}
