using System.Diagnostics;
using System.Text;
using System.Text.Json;
using SmartFileCleanup.Core.Interfaces;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class CopilotCliAdapter : ICopilotAdapter
{
    public string GetRecommendations(ScanSummary summary, string workingDirectory)
    {
        var summaryPath = Path.Combine(workingDirectory, "scan-summary.json");
        var promptPath = Path.Combine(workingDirectory, "copilot-prompt.txt");
        var outputPath = Path.Combine(workingDirectory, "copilot-raw-output.txt");

        File.WriteAllText(summaryPath, JsonSerializer.Serialize(summary, new JsonSerializerOptions { WriteIndented = true }));

        var prompt = BuildPrompt(summaryPath);
        File.WriteAllText(promptPath, prompt);

        var startInfo = new ProcessStartInfo
        {
            FileName = "copilot",
            WorkingDirectory = workingDirectory,
            Arguments = "suggest --file copilot-prompt.txt",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process is null)
            {
                return "Copilot process did not start.";
            }

            var output = new StringBuilder();
            output.AppendLine(process.StandardOutput.ReadToEnd());
            output.AppendLine(process.StandardError.ReadToEnd());
            process.WaitForExit(120_000);

            var combined = output.ToString();
            File.WriteAllText(outputPath, combined);
            return combined;
        }
        catch (Exception ex)
        {
            var message = $"Copilot invocation failed: {ex.Message}";
            File.WriteAllText(outputPath, message);
            return message;
        }
    }

    private static string BuildPrompt(string summaryPath) => $"""
You are helping organize a Windows file system safely.

Given the JSON summary at: {summaryPath}
1. Suggest a folder reorganization strategy.
2. Identify files likely safe to move to review folders.
3. Do not suggest permanent deletion.
4. Return JSON with fields: recommendations, categories, move_actions, notes.
Use conservative recommendations only.
""";
}
