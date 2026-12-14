namespace IKP.Client.Diagnostics.Models;

/// <summary>
/// Describes one entry of the log of the client.
/// </summary>
public sealed class DiagnosticsEntry
{
    /// <summary>
    /// Gets or sets the moment when the entry was recorded.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the level of the entry, for example <c>Info</c> or <c>Error</c>.
    /// </summary>
    public string Level { get; set; } = "Info";

    /// <summary>
    /// Gets or sets the category of the entry.
    /// </summary>
    public string Category { get; set; } = "General";

    /// <summary>
    /// Gets or sets the message of the entry.
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the details of the entry.
    /// </summary>
    public string? Details { get; set; }
}
