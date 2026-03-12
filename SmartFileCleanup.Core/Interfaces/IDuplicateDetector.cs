using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Interfaces;

public interface IDuplicateDetector
{
    IReadOnlyList<DuplicateGroup> FindDuplicates(IReadOnlyList<FileItem> files);
}
