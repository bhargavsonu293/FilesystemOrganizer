using System.Security.Cryptography;
using SmartFileCleanup.Core.Interfaces;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class Sha256DuplicateDetector : IDuplicateDetector
{
    public IReadOnlyList<DuplicateGroup> FindDuplicates(IReadOnlyList<FileItem> files)
    {
        var result = new List<DuplicateGroup>();
        var sameSizedGroups = files.GroupBy(x => x.SizeBytes).Where(g => g.Count() > 1);

        foreach (var sizeGroup in sameSizedGroups)
        {
            var hashGroups = new Dictionary<string, List<FileItem>>(StringComparer.OrdinalIgnoreCase);
            foreach (var file in sizeGroup)
            {
                var hash = TryHash(file.FullPath);
                if (hash is null)
                {
                    continue;
                }

                if (!hashGroups.TryGetValue(hash, out var list))
                {
                    list = new List<FileItem>();
                    hashGroups[hash] = list;
                }

                list.Add(file);
            }

            foreach (var pair in hashGroups.Where(g => g.Value.Count > 1))
            {
                result.Add(new DuplicateGroup
                {
                    Hash = pair.Key,
                    Files = pair.Value,
                    TotalBytes = pair.Value.Sum(f => f.SizeBytes)
                });
            }
        }

        return result;
    }

    private static string? TryHash(string fullPath)
    {
        try
        {
            using var stream = File.OpenRead(fullPath);
            using var sha = SHA256.Create();
            var hashBytes = sha.ComputeHash(stream);
            return Convert.ToHexString(hashBytes);
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }
}
