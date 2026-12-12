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

using Microsoft.Data.Sqlite;
using Xunit;

namespace OpenTrack.API.Tests;

/// <summary>
/// KE4CON Engineering Standard (STACK-DOTNET): the native SQLite the app actually loads must be at
/// least 3.50.2, the release that fixes CVE-2025-6965. Fails the build if a package update ever pulls
/// in an older engine.
/// </summary>
public class NativeSqliteVersionTests
{
    [Fact]
    public void Loaded_native_sqlite_is_3_50_2_or_newer()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT sqlite_version()";
        var version = Version.Parse((string)command.ExecuteScalar()!);
        Assert.True(version >= new Version(3, 50, 2), $"Native SQLite {version} is older than 3.50.2 (CVE-2025-6965).");
    }
}
