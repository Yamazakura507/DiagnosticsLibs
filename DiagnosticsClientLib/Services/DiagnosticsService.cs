using System.Diagnostics;
using IKP.Client.Diagnostics.Interfaces;
using IKP.Client.Diagnostics.Models;

namespace IKP.Client.Diagnostics.Services;

/// <summary>
/// Collects the state and the log of the client and delivers the diagnostic reports.
/// </summary>
public sealed class DiagnosticsService
{
    private readonly DiagnosticsOptions options;
    private readonly IReadOnlyList<IDiagnosticsSink> sinks;
    private readonly Queue<DiagnosticsEntry> entries = new();
    private readonly Stopwatch uptime = Stopwatch.StartNew();
    private readonly Lock sync = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="DiagnosticsService"/> class.
    /// </summary>
    /// <param name="options">The options of the collection.</param>
    /// <param name="sinks">The destinations of the reports.</param>
    public DiagnosticsService(DiagnosticsOptions options, IEnumerable<IDiagnosticsSink> sinks)
    {
        this.options = options;
        this.sinks = [.. sinks];
    }

    /// <summary>
    /// Records one entry in the log of the client.
    /// </summary>
    /// <param name="level">The level of the entry.</param>
    /// <param name="message">The message of the entry.</param>
    /// <param name="category">The category of the entry.</param>
    /// <param name="details">The details of the entry.</param>
    public void Record(string level, string message, string category = "General", string? details = null)
    {
        lock (sync)
        {
            entries.Enqueue(new DiagnosticsEntry
            {
                Timestamp = DateTime.UtcNow,
                Level = level,
                Category = category,
                Message = message,
                Details = details
            });

            while (entries.Count > Math.Max(1, options.MaxEntries))
            {
                entries.Dequeue();
            }
        }
    }

    /// <summary>
    /// Reads the entries that the client keeps in memory.
    /// </summary>
    /// <returns>The entries of the log of the client.</returns>
    public IReadOnlyList<DiagnosticsEntry> GetEntries()
    {
        lock (sync)
        {
            return [.. entries];
        }
    }

    /// <summary>
    /// Builds the report of the current state of the client.
    /// </summary>
    /// <param name="serverAddress">The address of the server that the client uses.</param>
    /// <returns>The report of the client.</returns>
    public DiagnosticsReport CreateReport(string? serverAddress = null) => new()
    {
        ClientName = options.ClientName,
        ClientVersion = options.ClientVersion,
        AppVersion = options.AppVersion,
        DeviceModel = DeviceInfo.Model,
        OperatingSystem = DeviceInfo.OperatingSystem,
        Architecture = DeviceInfo.Architecture,
        ServerAddress = serverAddress,
        CollectedAt = DateTime.UtcNow,
        UptimeSeconds = Math.Round(uptime.Elapsed.TotalSeconds, 3),
        UserAgent = DeviceInfo.UserAgent,
        Entries = GetEntries()
    };

    /// <summary>
    /// Builds the report of the client and delivers it to every destination.
    /// </summary>
    /// <param name="serverAddress">The address of the server that the client uses.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task that completes when the report is delivered.</returns>
    public async Task<DiagnosticsReport> CollectAndSendAsync(string? serverAddress = null, CancellationToken cancellationToken = default)
    {
        DiagnosticsReport report = CreateReport(serverAddress);

        foreach (IDiagnosticsSink sink in sinks)
        {
            try
            {
                await sink.SendAsync(report, cancellationToken).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Trace.TraceError("Diagnostics delivery failed for {0}: {1}", sink.GetType().FullName, exception);
            }
        }

        return report;
    }

    /// <summary>
    /// Records an unexpected exception and attempts to deliver the report without
    /// propagating diagnostics failures to the application flow.
    /// </summary>
    /// <param name="exception">The exception to report.</param>
    /// <param name="message">A concise description of the failed operation.</param>
    /// <param name="category">The category of the failed operation.</param>
    /// <param name="serverAddress">The address of the server used by the client.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task ReportExceptionAsync(
        Exception exception,
        string message,
        string category = "General",
        string? serverAddress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exception);

        Record("Error", message, category, exception.ToString());

        try
        {
            await CollectAndSendAsync(serverAddress, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception reportingException)
        {
            Trace.TraceError("Unable to create or deliver a diagnostics report: {0}", reportingException);
        }
    }
}
