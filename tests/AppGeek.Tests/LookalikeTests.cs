using AppGeek.Models;
using AppGeek.Services;

namespace AppGeek.Tests;

/// <summary>
/// Some products install under exactly the same identity as another package (issue #19:
/// ShareX Classic looks like ShareX.ShareX to winget). Offering the "update" would replace
/// the product the person chose with a different one.
/// </summary>
public static class LookalikeTests
{
    public static void Run()
    {
        Check.Section("Look-alike packages: ShareX Classic is not ShareX");

        Check.Equal("ShareX Classic 21.1.1 is recognised", "ShareX Classic",
            LookalikePackages.Find("ShareX.ShareX", "21.1.1")?.RealName);
        Check.Equal("ShareX Classic 21.1.0 is recognised", "ShareX Classic",
            LookalikePackages.Find("ShareX.ShareX", "21.1.0")?.RealName);
        Check.Equal("a later Classic 21.x is recognised", "ShareX Classic",
            LookalikePackages.Find("shareX.sharex", "21.9.3.0")?.RealName);

        Check.Equal("real ShareX 21.0.0 still gets its update", null,
            LookalikePackages.Find("ShareX.ShareX", "21.0.0"));
        Check.Equal("real ShareX 20.2.0 still gets its update", null,
            LookalikePackages.Find("ShareX.ShareX", "20.2.0"));
        Check.Equal("real ShareX 22.4.0 still gets its update", null,
            LookalikePackages.Find("ShareX.ShareX", "22.4.0"));
        Check.Equal("an unknown version is not guessed at", null,
            LookalikePackages.Find("ShareX.ShareX", "Unknown"));
        Check.Equal("other packages are untouched", null,
            LookalikePackages.Find("ShareX.XerahS", "21.1.1"));

        Check.Section("Look-alike packages: never bound to the package ID");

        var apps = new List<InstalledApp>
        {
            new() { DisplayName = "ShareX", DisplayVersion = "21.1.1" }
        };
        PackageMatcher.MatchPackageIds(apps, Table(
            "Name    Id             Version  Available  Source",
            "ShareX  ShareX.ShareX  21.1.1   22.5.0     winget"));
        Check.Equal("ShareX Classic gets no package ID", null, apps[0].PackageId);

        apps = new List<InstalledApp>
        {
            new() { DisplayName = "ShareX", DisplayVersion = "21.0.0" }
        };
        PackageMatcher.MatchPackageIds(apps, Table(
            "Name    Id             Version  Available  Source",
            "ShareX  ShareX.ShareX  21.0.0   22.5.0     winget"));
        Check.Equal("real ShareX 21.0.0 is still matched", "ShareX.ShareX", apps[0].PackageId);
    }

    private static List<WingetRow> Table(string header, params string[] rows)
    {
        var separator = new string('-', header.Length);
        return WingetText.ParseTable(string.Join("\n", new[] { header, separator }.Concat(rows)));
    }
}
