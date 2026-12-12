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

namespace OpenTrack.Core;

/// <summary>
/// The program's name, version, license and the addresses behind its Help menu (KE4CON Engineering
/// Standard, DOCUMENTATION.md "Manuals on the web": User Manual (online), What's new, About — addresses
/// as named constants). The web manual is built from docs/ and published by .github/workflows/pages.yml.
/// </summary>
public static class AppInfo
{
    public const string Name = "OpenTrack";

    /// <summary>The always-current web manual (every guide plus the change log).</summary>
    public const string ManualUrl = "https://ke4con.github.io/OpenTrack/";

    /// <summary>The newest change-log entry inside the web manual (the reader's anchor for it).</summary>
    public const string WhatsNewUrl = ManualUrl + "#cl-1";

    /// <summary>The source code — also how the AGPL's "offer the source to network users" is met.</summary>
    public const string SourceUrl = "https://github.com/KE4CON/OpenTrack";

    public const string LicenseUrl = "https://www.gnu.org/licenses/agpl-3.0.html";

    public const string Copyright = "Copyright © 2026 James Rospopo, KE4CON";

    public const string LicenseNotice =
        "OpenTrack is free software: you can redistribute it and/or modify it under the terms of the " +
        "GNU Affero General Public License as published by the Free Software Foundation, either version 3 " +
        "of the License, or (at your option) any later version. It is distributed WITHOUT ANY WARRANTY; " +
        "without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.";

    /// <summary>The version of the running program, without the build's source-revision suffix.</summary>
    public static string Version()
    {
        var info = typeof(AppInfo).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (string.IsNullOrWhiteSpace(info))
            return typeof(AppInfo).Assembly.GetName().Version?.ToString(3) ?? "unknown";
        var plus = info.IndexOf('+');
        return plus >= 0 ? info[..plus] : info;
    }
}
