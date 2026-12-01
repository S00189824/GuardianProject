using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

namespace Guardian.Storage.Repositories;

public class SoftwareRepository : ISoftwareRepository
{
    public async Task SaveApplicationsAsync(
        long scanSessionId,
        IEnumerable<InstalledApplication> applications)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        foreach (var app in applications)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
            INSERT INTO SoftwareInventory
            (
                ScanSessionId,
                Name,
                Version,
                Publisher,
                InstallLocation,
                ScanDate
            )
            VALUES
            (
                $scanSessionId,
                $name,
                $version,
                $publisher,
                $installLocation,
                $scanDate
            );
            """;

            command.Parameters.AddWithValue(
                "$scanSessionId",
                scanSessionId);

            command.Parameters.AddWithValue(
                "$name",
                app.Name);

            command.Parameters.AddWithValue(
                "$version",
                app.Version);

            command.Parameters.AddWithValue(
                "$publisher",
                app.Publisher);

            command.Parameters.AddWithValue(
                "$installLocation",
                app.InstallLocation ?? "");

            command.Parameters.AddWithValue(
                "$scanDate",
                app.ScanDate.ToString("O"));

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<InstalledApplication>>
    GetApplicationsByScanSessionAsync(
        long scanSessionId)
    {
        var applications =
            new List<InstalledApplication>();

        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
    SELECT
        Name,
        Version,
        Publisher,
        InstallLocation,
        ScanDate
    FROM SoftwareInventory
    WHERE ScanSessionId = $scanSessionId
    """;

        command.Parameters.AddWithValue(
            "$scanSessionId",
            scanSessionId);

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            applications.Add(
                new InstalledApplication
                {
                    Name = reader["Name"].ToString() ?? "",
                    Version = reader["Version"].ToString() ?? "",
                    Publisher = reader["Publisher"].ToString() ?? "",
                    InstallLocation =
                        reader["InstallLocation"].ToString(),
                    ScanDate =
                        DateTime.Parse(
                            reader["ScanDate"].ToString()!)
                });
        }

        return applications;
    }
}