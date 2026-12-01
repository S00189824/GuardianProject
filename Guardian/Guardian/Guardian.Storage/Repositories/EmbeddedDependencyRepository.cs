using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

namespace Guardian.Storage.Repositories;

public class EmbeddedDependencyRepository
    : IEmbeddedDependencyRepository
{
    public async Task SaveDependenciesAsync(
        long scanSessionId,
        IEnumerable<EmbeddedDependency> dependencies)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        foreach (var dependency in dependencies)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
            INSERT INTO EmbeddedDependency
            (
                ScanSessionId,
                ParentApplication,
                DependencyType,
                Name,
                Version,
                Path,
                ScanDate
            )
            VALUES
            (
                $scanSessionId,
                $parentApplication,
                $dependencyType,
                $name,
                $version,
                $path,
                $scanDate
            );
            """;

            command.Parameters.AddWithValue(
                "$scanSessionId",
                scanSessionId);

            command.Parameters.AddWithValue(
                "$parentApplication",
                dependency.ParentApplication);

            command.Parameters.AddWithValue(
                "$dependencyType",
                dependency.DependencyType);

            command.Parameters.AddWithValue(
                "$name",
                dependency.Name);

            command.Parameters.AddWithValue(
                "$version",
                dependency.Version);

            command.Parameters.AddWithValue(
                "$path",
                dependency.Path);

            command.Parameters.AddWithValue(
                "$scanDate",
                dependency.ScanDate.ToString("O"));

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<EmbeddedDependency>>
        GetDependenciesByScanSessionAsync(
            long scanSessionId)
    {
        var dependencies =
            new List<EmbeddedDependency>();

        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
        SELECT
            ParentApplication,
            DependencyType,
            Name,
            Version,
            Path,
            ScanDate
        FROM EmbeddedDependency
        WHERE ScanSessionId = $scanSessionId;
        """;

        command.Parameters.AddWithValue(
            "$scanSessionId",
            scanSessionId);

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            dependencies.Add(
                new EmbeddedDependency
                {
                    ParentApplication =
                        reader.IsDBNull(0)
                            ? string.Empty
                            : reader.GetString(0),

                    DependencyType =
                        reader.IsDBNull(1)
                            ? string.Empty
                            : reader.GetString(1),

                    Name =
                        reader.IsDBNull(2)
                            ? string.Empty
                            : reader.GetString(2),

                    Version =
                        reader.IsDBNull(3)
                            ? string.Empty
                            : reader.GetString(3),

                    Path =
                        reader.IsDBNull(4)
                            ? string.Empty
                            : reader.GetString(4),

                    ScanDate =
                        DateTime.Parse(
                            reader.GetString(5))
                });
        }

        return dependencies;
    }
}