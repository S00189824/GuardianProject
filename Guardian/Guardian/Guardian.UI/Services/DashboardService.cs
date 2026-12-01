using Guardian.Storage.Database;
using Guardian.UI.Models;
using Microsoft.Data.Sqlite;
using System.Diagnostics;

namespace Guardian.UI.Services;

public class DashboardService : IDashboardService
{
    public DashboardSummary GetSummary()
    {
        Debug.WriteLine(DatabaseConstants.DatabaseFile);
        Console.WriteLine(DatabaseConstants.DatabaseFile);
        using var connection =
            new SqliteConnection(
                $"Data Source={DatabaseConstants.DatabaseFile}");

        connection.Open();

        return new DashboardSummary
        {
            Applications =
                ExecuteCount(
                    connection,
                    "SELECT COUNT(*) FROM SoftwareInventory"),

            Runtimes =
                ExecuteCount(
                    connection,
                    "SELECT COUNT(*) FROM RuntimeInventory"),

            Dependencies =
                ExecuteCount(
                    connection,
                    "SELECT COUNT(*) FROM EmbeddedDependency"),

            Findings =
                ExecuteCount(
                    connection,
                    "SELECT COUNT(*) FROM Findings"),

            CriticalVulnerabilities =
                ExecuteCount(
                    connection,
                    """
                    SELECT COUNT(*)
                    FROM Vulnerability
                    WHERE Severity = 'Critical'
                    """)
        };
    }

    private static int ExecuteCount(
        SqliteConnection connection,
        string sql)
    {
        var command =
            connection.CreateCommand();

        command.CommandText = sql;

        return Convert.ToInt32(
            command.ExecuteScalar());
    }
}