using Guardian.Common.Interfaces;
using Guardian.Common.Models;
using Guardian.Storage.Database;
using Microsoft.Data.Sqlite;

namespace Guardian.Storage.Repositories;

public class FindingRepository
    : IFindingRepository
{
    public async Task AddFindingAsync(
        Finding finding)
    {
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        await connection.OpenAsync();

        var command =
            connection.CreateCommand();

        command.CommandText =
        """
        INSERT INTO Findings
        (
            ScanSessionId,
            Severity,
            FindingType,
            Description,
            Fingerprint,
            CreatedUtc
        )
        VALUES
        (
            $sessionId,
            $severity,
            $findingType,
            $description,
            $fingerprint,
            $createdUtc
        );
        """;

        command.Parameters.AddWithValue(
            "$sessionId",
            finding.ScanSessionId);

        command.Parameters.AddWithValue(
            "$severity",
            finding.Severity);

        command.Parameters.AddWithValue(
            "$findingType",
            finding.FindingType);

        command.Parameters.AddWithValue(
            "$description",
            finding.Description);

        command.Parameters.AddWithValue(
            "$fingerprint",
            finding.Fingerprint);

        command.Parameters.AddWithValue(
            "$createdUtc",
            finding.CreatedUtc.ToString("O"));

        await command.ExecuteNonQueryAsync();
    }
}