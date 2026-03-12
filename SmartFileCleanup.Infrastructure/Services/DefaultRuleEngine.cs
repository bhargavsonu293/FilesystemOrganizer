using SmartFileCleanup.Core.Interfaces;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class DefaultRuleEngine : IRuleEngine
{
    private static readonly HashSet<string> JunkExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".tmp", ".log", ".bak", ".old"
    };

    private static readonly HashSet<string> ArchiveExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".zip", ".7z", ".rar", ".tar", ".gz"
    };

    private static readonly HashSet<string> InstallerExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".msi", ".exe"
    };

    public IReadOnlyList<CleanupCandidate> Classify(IReadOnlyList<FileItem> files, IReadOnlyList<DuplicateGroup> duplicateGroups, DateTime utcNow)
    {
        var results = new List<CleanupCandidate>();

        foreach (var file in files)
        {
            if (JunkExtensions.Contains(file.Extension))
            {
                results.Add(New(file, "Logs", $"Likely temporary/log file ({file.Extension}).", 70));
            }

            var ageDays = (utcNow - file.ModifiedUtc).TotalDays;
            if (ageDays >= 120 && ArchiveExtensions.Contains(file.Extension))
            {
                results.Add(New(file, "Archives", $"Archive older than {Math.Floor(ageDays)} days.", 80));
            }

            if (ageDays >= 120 && InstallerExtensions.Contains(file.Extension) && file.ParentDirectory.Contains("Downloads", StringComparison.OrdinalIgnoreCase))
            {
                results.Add(New(file, "Installers", $"Old installer in Downloads ({Math.Floor(ageDays)} days old).", 85));
            }

            if (file.SizeBytes >= 500L * 1024 * 1024 && file.Extension.Equals(".log", StringComparison.OrdinalIgnoreCase))
            {
                results.Add(New(file, "Logs", "Very large log file.", 90));
            }

            if (file.SizeBytes >= 2L * 1024 * 1024 * 1024)
            {
                results.Add(New(file, "LargeMedia", "Very large file detected.", 65));
            }
        }

        foreach (var group in duplicateGroups)
        {
            foreach (var file in group.Files.Skip(1))
            {
                results.Add(New(file, "Duplicates", $"Duplicate of same-content group {group.Hash[..Math.Min(8, group.Hash.Length)]}.", 95));
            }
        }

        return results
            .GroupBy(x => x.File.FullPath, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderByDescending(x => x.Confidence).First())
            .ToList();
    }

    private static CleanupCandidate New(FileItem file, string category, string reason, int confidence) =>
        new()
        {
            File = file,
            Category = category,
            Reason = reason,
            Confidence = confidence
        };
}
