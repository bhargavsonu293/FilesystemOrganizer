using SmartFileCleanup.Core.Models;
using SmartFileCleanup.Core.Planning;

namespace SmartFileCleanup.Tests;

public sealed class CleanupPlannerTests
{
    [Fact]
    public void BuildPlan_CreatesMoveActionToCategoryFolder()
    {
        var planner = new CleanupPlanner();
        var candidate = new CleanupCandidate
        {
            Category = "Installers",
            Reason = "Old installer",
            File = new FileItem { FullPath = @"C:\root\tool.exe", Name = "tool.exe" }
        };

        var actions = planner.BuildPlan(new[] { candidate }, @"C:\root\ReviewBin");

        Assert.Single(actions);
        Assert.Equal("Move", actions[0].ActionType);
        Assert.Contains("Installers", actions[0].TargetPath);
    }
}
