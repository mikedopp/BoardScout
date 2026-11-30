using System.Runtime.InteropServices;
using System.Text;

namespace BoardScout.Services;

/// <summary>
/// Whether this copy runs as an installed MSIX package (the Microsoft Store edition). Its install folder is
/// read-only, so data lives in the package's own folder, and it cannot restart itself as administrator.
/// </summary>
public static class StorePackage
{
    private const int ErrorSuccess = 0;

    public static string? FamilyName { get; } = ReadFamilyName();
    public static bool IsPackaged => FamilyName is not null;

    /// <summary>The package's LocalState folder: a real path Explorer and child processes see the same way.</summary>
    internal static string DataFolder(string localAppData, string familyName) =>
        Path.Combine(localAppData, "Packages", familyName, "LocalState");

    private static string? ReadFamilyName()
    {
        if (!OperatingSystem.IsWindows()) return null;
        uint length = 256;
        var name = new StringBuilder((int)length);
        return GetCurrentPackageFamilyName(ref length, name) == ErrorSuccess ? name.ToString() : null;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetCurrentPackageFamilyName(ref uint length, StringBuilder name);
}
