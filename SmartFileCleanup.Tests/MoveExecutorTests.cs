using SmartFileCleanup.Core.Models;
using SmartFileCleanup.Infrastructure.Services;

namespace SmartFileCleanup.Tests;

public sealed class MoveExecutorTests
{
    [Fact]
    public void Execute_ThrowsWhenTargetOutsideReviewBin()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempRoot);

        try
        {
            var src = Path.Combine(tempRoot, "file.tmp");
            File.WriteAllText(src, "a");

            var action = new CleanupAction
            {
                ActionType = "Move",
                SourcePath = src,
                TargetPath = Path.Combine(tempRoot, "..", "not-allowed", "file.tmp")
            };

            var executor = new MoveExecutor();
            Assert.Throws<InvalidOperationException>(() => executor.Execute(new[] { action }, tempRoot, Path.Combine(tempRoot, "ReviewBin"), false));
        }
        finally
        {
            Directory.Delete(tempRoot, true);
        }
    }
}
