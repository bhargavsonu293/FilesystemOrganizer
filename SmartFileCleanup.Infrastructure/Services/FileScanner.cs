using SmartFileCleanup.Core.Interfaces;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class FileScanner : IScanner
{
    public IReadOnlyList<FileItem> Scan(string rootPath)
    {
        var files = new List<FileItem>();
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            ReturnSpecialDirectories = false,
            AttributesToSkip = FileAttributes.ReparsePoint
        };

        foreach (var path in Directory.EnumerateFiles(rootPath, "*", options))
        {
            try
            {
                var info = new FileInfo(path);
                files.Add(new FileItem
                {
                    FullPath = info.FullName,
                    Name = info.Name,
                    Extension = info.Extension,
                    SizeBytes = info.Length,
                    CreatedUtc = info.CreationTimeUtc,
                    ModifiedUtc = info.LastWriteTimeUtc,
                    AccessedUtc = info.LastAccessTimeUtc,
                    ParentDirectory = info.DirectoryName ?? string.Empty,
                    IsReadOnly = info.IsReadOnly
                });
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        return files;
    }
}
