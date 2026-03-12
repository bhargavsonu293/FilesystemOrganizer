using System.Text.Json;
using SmartFileCleanup.Core.Models;

namespace SmartFileCleanup.Infrastructure.Services;

public sealed class JsonReportWriter
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    public void Write(ScanSummary summary, string outputPath)
    {
        var json = JsonSerializer.Serialize(summary, SerializerOptions);
        File.WriteAllText(outputPath, json);
    }
}
