using System.Runtime.InteropServices;

namespace IKP.Client.Diagnostics.Services;

/// <summary>
/// Reads the description of the device and of the runtime of the client.
/// </summary>
public static class DeviceInfo
{
    /// <summary>
    /// Gets the model of the device.
    /// </summary>
    public static string Model { get; } = RuntimeInformation.OSDescription;

    /// <summary>
    /// Gets the description of the operating system.
    /// </summary>
    public static string OperatingSystem { get; } = RuntimeInformation.OSDescription;

    /// <summary>
    /// Gets the architecture of the process.
    /// </summary>
    public static string Architecture { get; } = RuntimeInformation.ProcessArchitecture.ToString();

    /// <summary>
    /// Gets the user agent of the runtime of the client.
    /// </summary>
    public static string UserAgent { get; } = $"IKP-Client/{RuntimeInformation.FrameworkDescription}";
}
