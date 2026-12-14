using IKP.Client.Diagnostics.Models;

namespace IKP.Client.Diagnostics.Interfaces;

/// <summary>
/// Delivers a diagnostic report of the client to its destination.
/// </summary>
public interface IDiagnosticsSink
{
    /// <summary>
    /// Delivers the given report.
    /// </summary>
    /// <param name="report">The report of the client.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the report is delivered.</returns>
    Task SendAsync(DiagnosticsReport report, CancellationToken cancellationToken = default);
}
