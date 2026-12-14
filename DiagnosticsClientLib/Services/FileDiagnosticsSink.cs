using System.Text.Json;
using IKP.Client.Diagnostics.Interfaces;
using IKP.Client.Diagnostics.Models;

namespace IKP.Client.Diagnostics.Services;

/// <summary>
/// Stores the diagnostic reports of the client in the local file system.
/// </summary>
public sealed class FileDiagnosticsSink(DiagnosticsOptions options) : IDiagnosticsSink
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Writes the report into a file of the report directory.
    /// </summary>
    /// <param name="report">The report of the client.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The path of the written file.</returns>
    public async Task<string> SaveAsync(DiagnosticsReport report, CancellationToken cancellationToken = default)
    {
        string directory = options.ReportDirectory ?? Path.Combine(Path.GetTempPath(), "ikp-diagnostics");

        Directory.CreateDirectory(directory);

        string fileName = $"diagnostics-{report.CollectedAt:yyyyMMdd-HHmmss}.json";
        string path = Path.Combine(directory, fileName);

        await File.WriteAllTextAsync(path, JsonSerializer.Serialize(report, SerializerOptions), cancellationToken).ConfigureAwait(false);

        return path;
    }

    /// <inheritdoc />
    public async Task SendAsync(DiagnosticsReport report, CancellationToken cancellationToken = default)
    {
        await SaveAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
