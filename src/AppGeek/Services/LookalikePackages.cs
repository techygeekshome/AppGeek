namespace AppGeek.Services;

/// <summary>
/// A different product that Windows and winget cannot tell apart from a known package,
/// recognised only by the version range it lives in.
/// </summary>
public sealed record Lookalike(
    string PackageId,
    string FromVersion,
    string BelowVersion,
    string RealName,
    string Reason);

/// <summary>
/// Products that install under exactly the same identity as another package, so winget
/// reports them as that package and offers its updates.
///
/// Taking such an update replaces the product the person chose with a different one, so an
/// installed version inside a known look-alike range is never bound to the package ID and
/// never offered as an update. Kept free of Windows dependencies so it can be tested.
/// </summary>
public static class LookalikePackages
{
    public static readonly IReadOnlyList<Lookalike> Known = new[]
    {
        // ShareX Classic (github.com/ShareX/ShareX-Classic) uses the same installer AppId,
        // name and folder as ShareX, so winget sees it as ShareX.ShareX. ShareX itself went
        // from 21.0.0 straight to 22.0.0, and Classic releases start at 21.1.0, so anything
        // from 21.1 up to (not including) 22 can only be Classic. Reported in issue #19.
        new Lookalike("ShareX.ShareX", "21.1", "22", "ShareX Classic",
            "ShareX Classic installs as ShareX, so winget offers the ShareX update for it"),
    };

    /// <summary>
    /// The look-alike an installed version belongs to, or null when it really is the package.
    /// An unknown or unreadable version is never treated as a look-alike.
    /// </summary>
    public static Lookalike? Find(string? packageId, string? installedVersion)
    {
        if (string.IsNullOrWhiteSpace(packageId) || VersionCompare.IsIndefinite(installedVersion))
            return null;

        foreach (var l in Known)
        {
            if (!string.Equals(l.PackageId, packageId.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
            if (VersionCompare.Compare(installedVersion, l.FromVersion) >= 0 &&
                VersionCompare.Compare(installedVersion, l.BelowVersion) < 0)
                return l;
        }
        return null;
    }
}
