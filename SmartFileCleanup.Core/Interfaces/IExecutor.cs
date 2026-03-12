using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Interfaces;

public interface IExecutor
{
    void Execute(IReadOnlyList<CleanupAction> actions, string rootPath, string reviewBinPath, bool allowOverwrite);
}
