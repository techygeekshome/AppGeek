namespace AppGeek.Services;

/// <summary>An article on our website that suits the app showing it. Built in, never fetched.</summary>
public sealed record Guide(string Title, string Url);

/// <summary>
/// Adds a label to links to our own website saying which app, and which part of it, the link is
/// in, so visits can be counted there. It holds nothing about the user, and nothing is sent
/// unless they click. Links to anybody else's website are returned unchanged.
/// </summary>
public static class SiteLinks
{
    public static string Label(string url, string app, string place)
    {
        if (!System.Uri.TryCreate(url, System.UriKind.Absolute, out var uri)
            || uri.Host is not ("techygeekshome.info" or "www.techygeekshome.info")
            || uri.Query.Contains("utm_"))
            return url;

        var label = $"utm_source=app&utm_medium=referral&utm_campaign={Word(app)}&utm_content={Word(place)}";
        var query = uri.Query.Length > 1 ? uri.Query + "&" + label : "?" + label;
        return uri.GetLeftPart(System.UriPartial.Path) + query + uri.Fragment;
    }

    private static string Word(string s) => System.Uri.EscapeDataString(s.Trim().ToLowerInvariant().Replace(' ', '-'));
}
