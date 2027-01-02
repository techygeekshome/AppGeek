using AppGeek.Models;
using AppGeek.Services;

namespace AppGeek.Tests;

public static class WebsiteTests
{
    public static void Run()
    {
        Check.Section("Links to our website, and See what's new");

        Check.Equal("our links say which app and place",
            "https://techygeekshome.info/appgeek/?utm_source=app&utm_medium=referral&utm_campaign=appgeek&utm_content=guides",
            SiteLinks.Label("https://techygeekshome.info/appgeek/", "AppGeek", "guides"));
        Check.Equal("other people's links are left alone", "https://ko-fi.com/techygeekshome",
            SiteLinks.Label("https://ko-fi.com/techygeekshome", "AppGeek", "about"));

        Check.That("nothing is offered on a first install", !new AppSettings().JustUpdated("1.2.0"));

        var older = new AppSettings { FirstRunComplete = true };
        Check.That("it is offered when coming from a version that kept no note", older.JustUpdated("1.2.0"));
        Check.That("and only once", !older.JustUpdated("1.2.0"));
        Check.That("and again after the next update", older.JustUpdated("1.3.0"));
    }
}
