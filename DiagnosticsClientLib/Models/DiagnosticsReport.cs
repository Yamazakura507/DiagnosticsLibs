namespace IKP.Client.Diagnostics.Models;

/// <summary>
/// Describes the state of the client that is sent to the server as a diagnostic report.
/// </summary>
public sealed class DiagnosticsReport
{
    /// <summary>
    /// Gets or sets the name of the client.
    /// </summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the version of the client library.
    /// </summary>
    public string? ClientVersion { get; set; }

    /// <summary>
    /// Gets or sets the version of the application.
    /// </summary>
    public string? AppVersion { get; set; }

    /// <summary>
    /// Gets or sets the model of the device.
    /// </summary>
    public string? DeviceModel { get; set; }

    /// <summary>
    /// Gets or sets the description of the operating system.
    /// </summary>
    public string? OperatingSystem { get; set; }

    /// <summary>
    /// Gets or sets the architecture of the process.
    /// </summary>
    public string? Architecture { get; set; }

    /// <summary>
    /// Gets or sets the address of the server that the client uses.
    /// </summary>
    public string? ServerAddress { get; set; }

    /// <summary>
    /// Gets or sets the moment when the report was collected.
    /// </summary>
    public DateTime CollectedAt { get; set; }

    /// <summary>
    /// Gets or sets the uptime of the client in seconds.
    /// </summary>
    public double UptimeSeconds { get; set; }

    /// <summary>
    /// Gets or sets the user agent of the client.
    /// </summary>
    public string? UserAgent { get; set; }

    /// <summary>
    /// Gets or sets the entries of the log of the client.
    /// </summary>
    public IReadOnlyList<DiagnosticsEntry> Entries { get; set; } = [];
}
