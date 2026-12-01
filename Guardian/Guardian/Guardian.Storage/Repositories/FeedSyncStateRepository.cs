using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

public interface IFeedSyncStateRepository
{
    Task<DateTime?> GetLastSyncAsync(
        string feedName);

    Task SaveLastSyncAsync(
        string feedName,
        DateTime timestampUtc);
}


public class FeedSyncStateRepository
    : IFeedSyncStateRepository
{
    public async Task<DateTime?>
        GetLastSyncAsync(
            string feedName)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
        SELECT LastSuccessfulSyncUtc
        FROM FeedSyncState
        WHERE FeedName = $feedName;
        """;

        command.Parameters.AddWithValue(
            "$feedName",
            feedName);

        var result =
            await command.ExecuteScalarAsync();

        if (result == null)
        {
            return null;
        }

        return DateTime.Parse(
            result.ToString()!);
    }

    public async Task SaveLastSyncAsync(
        string feedName,
        DateTime timestampUtc)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
        INSERT INTO FeedSyncState
        (
            FeedName,
            LastSuccessfulSyncUtc
        )
        VALUES
        (
            $feedName,
            $timestamp
        )
        ON CONFLICT(FeedName)
        DO UPDATE SET
            LastSuccessfulSyncUtc =
                excluded.LastSuccessfulSyncUtc;
        """;

        command.Parameters.AddWithValue(
            "$feedName",
            feedName);

        command.Parameters.AddWithValue(
            "$timestamp",
            timestampUtc.ToString("O"));

        await command.ExecuteNonQueryAsync();
    }
}