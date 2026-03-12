using SmartFileCleanup.Core.Models;
using SmartFileCleanup.Infrastructure.Services;

namespace SmartFileCleanup.Tests;

public sealed class RuleEngineTests
{
    [Fact]
    public void Classify_FindsOldInstallerInDownloads()
    {
        var engine = new DefaultRuleEngine();
        var file = new FileItem
        {
            FullPath = @"C:\Users\me\Downloads\tool.msi",
            Name = "tool.msi",
            Extension = ".msi",
            ParentDirectory = @"C:\Users\me\Downloads",
            ModifiedUtc = DateTime.UtcNow.AddDays(-200)
        };

        var result = engine.Classify(new[] { file }, Array.Empty<DuplicateGroup>(), DateTime.UtcNow);
        Assert.Contains(result, x => x.Category == "Installers");
    }
}
