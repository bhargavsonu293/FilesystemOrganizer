using SmartFileCleanup.Core.Models;
using SmartFileCleanup.Infrastructure.Services;

namespace SmartFileCleanup.Tests;

public sealed class DuplicateDetectorTests
{
    [Fact]
    public void FindDuplicates_ReturnsSameHashFiles()
    {
        var tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            var a = Path.Combine(tempDir, "a.txt");
            var b = Path.Combine(tempDir, "b.txt");
            File.WriteAllText(a, "same-content");
            File.WriteAllText(b, "same-content");

            var files = new[]
            {
                Create(a),
                Create(b)
            };

            var detector = new Sha256DuplicateDetector();
            var duplicates = detector.FindDuplicates(files);

            Assert.Single(duplicates);
            Assert.Equal(2, duplicates[0].Files.Count);
        }
        finally
        {
            Directory.Delete(tempDir, true);
        }
    }

    private static FileItem Create(string path)
    {
        var info = new FileInfo(path);
        return new FileItem
        {
            FullPath = path,
            Name = info.Name,
            Extension = info.Extension,
            SizeBytes = info.Length,
            ParentDirectory = info.DirectoryName ?? string.Empty,
            ModifiedUtc = info.LastWriteTimeUtc
        };
    }
}
