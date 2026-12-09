// SPDX-License-Identifier: GPL-2.0-only
namespace AmericasLauncher.Services;

/// <summary>
/// The Windows build reads the connected monitors and their HDR levels through Win32; there is no such list here,
/// so Larpcity's monitor and HDR choices stay on Auto and no game window is moved.
/// </summary>
internal sealed record LarpCityDisplay(string Id, string Device, string Name, bool DefaultOutput, bool Active,
    bool? Supported, int? PeakNits, int? WhiteNits)
{
    public static List<LarpCityDisplay> Connected() => [];

    public static LarpCityDisplay? Select(List<LarpCityDisplay> displays, string? id) =>
        displays.Find(d => string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase)) ?? displays.Find(d => d.DefaultOutput);

    public bool PlaceWindow(IntPtr handle) => false;
}
