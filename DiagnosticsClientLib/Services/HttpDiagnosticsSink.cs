using IKP.Client.Api.Services;
using IKP.Client.Diagnostics.Interfaces;
using IKP.Client.Diagnostics.Models;

namespace IKP.Client.Diagnostics.Services;

/// <summary>
/// Delivers the diagnostic reports of the client to the server.
/// </summary>
public sealed class HttpDiagnosticsSink(ApiClient client, DiagnosticsOptions options) : IDiagnosticsSink
{
    /// <summary>
    /// Sends the report to the endpoint of the server.
    /// </summary>
    /// <param name="report">The report of the client.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the report is sent.</returns>
    public async Task SendAsync(DiagnosticsReport report, CancellationToken cancellationToken = default)
    {
        await client.PostAsync<DiagnosticsReport, DiagnosticsAcknowledgement>(options.ServerPath, report, cancellationToken).ConfigureAwait(false);
    }
}
