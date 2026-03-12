using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Interfaces;

public interface IRuleEngine
{
    IReadOnlyList<CleanupCandidate> Classify(IReadOnlyList<FileItem> files, IReadOnlyList<DuplicateGroup> duplicateGroups, DateTime utcNow);
}
