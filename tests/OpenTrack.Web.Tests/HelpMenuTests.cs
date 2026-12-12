// OpenTrack — open-source issue tracker
// Copyright (C) 2026 KE4CON
//
// This program is free software: you can redistribute it and/or modify it under
// the terms of the GNU Affero General Public License as published by the Free
// Software Foundation, either version 3 of the License, or (at your option) any
// later version. This program is distributed WITHOUT ANY WARRANTY; without even
// the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the GNU Affero General Public License <https://www.gnu.org/licenses/> for
// more details.

using System.Reflection;
using Microsoft.AspNetCore.Components;
using OpenTrack.Core;

namespace OpenTrack.Web.Tests;

/// <summary>
/// KE4CON Engineering Standard (DOCUMENTATION.md "Manuals on the web", QA.md): every program with a
/// window has a visible Help menu — User Manual (online), What's new, About, in that order — and a test
/// that fails the build if any of it goes missing. OpenTrack's Help section is at the bottom of the
/// web app's left navigation, outside the sign-in checks, so it shows to everyone.
/// </summary>
public sealed class HelpMenuTests
{
    private static string NavMenuSource()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "OpenTrack.slnx")))
            dir = dir.Parent;
        Assert.NotNull(dir); // the tests run from inside the repository
        return File.ReadAllText(Path.Combine(dir!.FullName, "src", "OpenTrack.Web", "Components", "Layout", "NavMenu.razor"));
    }

    [Fact]
    public void NavMenu_HasHelpEntries_InTheStandardOrder()
    {
        var src = NavMenuSource();
        var help = src.IndexOf("id=\"help-menu\"", StringComparison.Ordinal);
        var manual = src.IndexOf("href=\"@AppInfo.ManualUrl\"", StringComparison.Ordinal);
        var whatsNew = src.IndexOf("href=\"@AppInfo.WhatsNewUrl\"", StringComparison.Ordinal);
        var about = src.IndexOf("href=\"about\"", StringComparison.Ordinal);

        Assert.True(help >= 0, "The Help heading is missing from NavMenu.razor.");
        Assert.True(manual > help, "User Manual (online) must follow the Help heading.");
        Assert.True(whatsNew > manual, "What's new must follow User Manual (online).");
        Assert.True(about > whatsNew, "About must follow What's new.");
        Assert.Contains("User Manual (online)", src);
        Assert.Contains("What's new", src);
    }

    [Fact]
    public void NavMenu_HelpSection_IsNotInsideASignInCheck()
    {
        var src = NavMenuSource();
        var help = src.IndexOf("id=\"help-menu\"", StringComparison.Ordinal);
        var lastAuthorizeClose = src.LastIndexOf("</AuthorizeView>", StringComparison.Ordinal);
        Assert.True(help > lastAuthorizeClose, "Help must be visible before sign-in, so it sits after every AuthorizeView.");
    }

    [Fact]
    public void HelpAddresses_PointAtTheWebManual()
    {
        Assert.Equal("https://ke4con.github.io/OpenTrack/", AppInfo.ManualUrl);
        Assert.Equal(AppInfo.ManualUrl + "#cl-1", AppInfo.WhatsNewUrl);
        Assert.StartsWith("https://github.com/KE4CON/OpenTrack", AppInfo.SourceUrl);
    }

    [Fact]
    public void AboutPage_IsRoutedAtAbout()
    {
        var routes = typeof(Program).Assembly.GetTypes()
            .SelectMany(t => t.GetCustomAttributes<RouteAttribute>())
            .Select(r => r.Template);
        Assert.Contains("/about", routes);
    }

    [Fact]
    public void Version_IsNotEmpty()
    {
        Assert.False(string.IsNullOrWhiteSpace(AppInfo.Version()));
    }
}
