using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Interfaces;

public interface IScanner
{
    IReadOnlyList<FileItem> Scan(string rootPath);
}
