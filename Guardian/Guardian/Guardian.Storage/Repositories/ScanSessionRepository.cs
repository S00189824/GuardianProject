using Guardian.Common.Interfaces;
using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

namespace Guardian.Storage.Repositories;

public class ScanSessionRepository
    : IScanSessionRepository
{
    public async Task<long> CreateScanSessionAsync()
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
        INSERT INTO ScanSession
        (
            ScanStartUtc,
            ApplicationsFound
        )
        VALUES
        (
            $scanStartUtc,
            0
        );

        SELECT last_insert_rowid();
        """;

        command.Parameters.AddWithValue(
            "$scanStartUtc",
            DateTime.UtcNow.ToString("O"));

        var result =
            await command.ExecuteScalarAsync();

        return Convert.ToInt64(result);
    }

    public async Task<long?> GetPreviousScanSessionAsync(
    long currentSessionId)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command = connection.CreateCommand();

        command.CommandText =
        """
    SELECT Id
    FROM ScanSession
    WHERE Id < $currentId
    ORDER BY Id DESC
    LIMIT 1;
    """;

        command.Parameters.AddWithValue(
            "$currentId",
            currentSessionId);

        var result =
            await command.ExecuteScalarAsync();

        if (result == null)
            return null;

        return Convert.ToInt64(result);
    }

    public async Task UpdateApplicationsFoundAsync(
    long scanSessionId,
    int applicationsFound)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
    UPDATE ScanSession
    SET ApplicationsFound = $count
    WHERE Id = $sessionId;
    """;

        command.Parameters.AddWithValue(
            "$count",
            applicationsFound);

        command.Parameters.AddWithValue(
            "$sessionId",
            scanSessionId);

        await command.ExecuteNonQueryAsync();
    }
}
