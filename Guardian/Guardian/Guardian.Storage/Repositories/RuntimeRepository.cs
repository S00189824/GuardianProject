using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

namespace Guardian.Storage.Repositories;

public class RuntimeRepository : IRuntimeRepository
{
    public async Task SaveRuntimesAsync(long scanSessionId,IEnumerable<RuntimeInventory> runtimes)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        foreach (var runtime in runtimes)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
            INSERT INTO RuntimeInventory
            (
                ScanSessionId,
                RuntimeType,
                Name,
                Version,
                Path,
                ScanDate
            )
            VALUES
            (
                $scanSessionId,
                $runtimeType,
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
                "$runtimeType",
                runtime.RunTimeType);

            command.Parameters.AddWithValue(
                "$name",
                runtime.Name);

            command.Parameters.AddWithValue(
                "$version",
                runtime.Version);

            command.Parameters.AddWithValue(
                "$path",
                runtime.path);

            command.Parameters.AddWithValue(
                "$scanDate",
                runtime.ScanDate.ToString("O"));

            await command.ExecuteNonQueryAsync();
        }
    }

    public async Task<List<RuntimeInventory>>
    GetRuntimesByScanSessionAsync(
        long scanSessionId)
    {
        var runtimes =
            new List<RuntimeInventory>();

        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
    SELECT
        RuntimeType,
        Name,
        Version,
        Path,
        ScanDate
    FROM RuntimeInventory
    WHERE ScanSessionId = $scanSessionId;
    """;

        command.Parameters.AddWithValue(
            "$scanSessionId",
            scanSessionId);

        using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            runtimes.Add(
                new RuntimeInventory
                {
                    RunTimeType =
                        reader.GetString(0),

                    Name =
                        reader.GetString(1),

                    Version =
                        reader.IsDBNull(2)
                            ? string.Empty
                            : reader.GetString(2),

                    path =
                        reader.IsDBNull(3)
                            ? string.Empty
                            : reader.GetString(3),

                    ScanDate =
                        DateTime.Parse(
                            reader.GetString(4))
                });
        }

        return runtimes;
    }
}