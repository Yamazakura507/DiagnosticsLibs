namespace IKP.Client.Diagnostics.Models;

/// <summary>
/// Contains the options of the collection and the delivery of the diagnostics of the client.
/// </summary>
public sealed class DiagnosticsOptions
{
    /// <summary>
    /// Gets or sets the name of the client that is written in the reports.
    /// </summary>
    public string ClientName { get; set; } = "Unknown";

    /// <summary>
    /// Gets or sets the version of the client library that is written in the reports.
    /// </summary>
    public string? ClientVersion { get; set; }

    /// <summary>
    /// Gets or sets the version of the application that is written in the reports.
    /// </summary>
    public string? AppVersion { get; set; }

    /// <summary>
    /// Gets or sets the maximum number of the entries that the client keeps in memory.
    /// </summary>
    public int MaxEntries { get; set; } = 200;

    /// <summary>
    /// Gets or sets the path of the endpoint of the server that receives the reports.
    /// </summary>
    public string ServerPath { get; set; } = "api/diagnostics/client-reports";

    /// <summary>
    /// Gets or sets the directory where the client stores the local copies of the reports.
    /// </summary>
    public string? ReportDirectory { get; set; }
}
