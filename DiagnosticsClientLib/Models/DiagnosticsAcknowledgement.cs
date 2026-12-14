namespace IKP.Client.Diagnostics.Models;

/// <summary>
/// Confirms that the server has stored the diagnostic report of the client.
/// </summary>
public sealed class DiagnosticsAcknowledgement
{
    /// <summary>
    /// Gets or sets a value indicating whether the report was stored.
    /// </summary>
    public bool Stored { get; set; }
}
