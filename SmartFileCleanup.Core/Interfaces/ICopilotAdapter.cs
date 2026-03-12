using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Core.Interfaces;

public interface ICopilotAdapter
{
    string GetRecommendations(ScanSummary summary, string workingDirectory);
}
