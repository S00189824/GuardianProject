using Microsoft.Data.Sqlite;
using System.Diagnostics;

namespace Guardian.Storage.Database
{
    public class DatabaseInitializer
    {
        public void Initialize()
        {
            Directory.CreateDirectory(DatabaseConstants.DatabaseDirectory);
            //Debug.WriteLine(DatabaseConstants.DatabaseFile);
            Console.WriteLine(DatabaseConstants.DatabaseFile);

            using var connection =
                new SqliteConnection(
                    $"Data Source={DatabaseConstants.DatabaseFile}");

            connection.Open();

            CreateScanSessionTable(connection);

            CreateSoftwareInventoryTable(connection);

            CreateFindingsTable(connection);

            EnsureFingerprintColumn(connection);

            CreateFindingIndexes(connection);

            CreateRuntimeInventoryTable(connection);

            CreateEmbeddedDependencyTable(connection);

            CreateVulnerabilityTable(connection);

            EnsureVendorColumn(connection);

            RemoveDuplicateVulnerabilities(connection);

            CreateVulnerabilityIndexes(connection);

            EnsureSourceColumn(connection);

            EnsureLastUpdatedUtcColumn(connection);

            EnsureCvssScoreColumn(connection);
            
            EnsureSeverityColumn(connection);

            CreateFeedSyncStateTable(connection);
        }

        private static void CreateScanSessionTable(
            SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS ScanSession
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,

                ScanStartUtc TEXT NOT NULL,

                ApplicationsFound INTEGER DEFAULT 0
            );
            """;

            command.ExecuteNonQuery();
        }

        private static void CreateSoftwareInventoryTable(
            SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
            CREATE TABLE IF NOT EXISTS SoftwareInventory
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,

                ScanSessionId INTEGER,

                Name TEXT NOT NULL,

                Version TEXT,

                Publisher TEXT,

                InstallLocation TEXT,

                ScanDate TEXT,

                FOREIGN KEY (ScanSessionId)
                REFERENCES ScanSession(Id)
            );
            """;

            command.ExecuteNonQuery();
        }

        private static void CreateFindingsTable(
        SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
    CREATE TABLE IF NOT EXISTS Findings
    (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,

        ScanSessionId INTEGER,

        Severity TEXT NOT NULL,

        FindingType TEXT NOT NULL,

        Description TEXT NOT NULL,

        Fingerprint TEXT NOT NULL,

        CreatedUtc TEXT NOT NULL,

        FOREIGN KEY (ScanSessionId)
        REFERENCES ScanSession(Id)
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void CreateRuntimeInventoryTable(
    SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
    CREATE TABLE IF NOT EXISTS RuntimeInventory
    (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,

        ScanSessionId INTEGER,

        RuntimeType TEXT,

        Name TEXT,

        Version TEXT,

        Path TEXT,

        ScanDate TEXT,

        FOREIGN KEY (ScanSessionId)
        REFERENCES ScanSession(Id)
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void CreateEmbeddedDependencyTable(
    SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
    CREATE TABLE IF NOT EXISTS EmbeddedDependency
    (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,

        ScanSessionId INTEGER,

        ParentApplication TEXT,

        DependencyType TEXT,

        Name TEXT,

        Version TEXT,

        Path TEXT,

        ScanDate TEXT,

        FOREIGN KEY (ScanSessionId)
        REFERENCES ScanSession(Id)
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void CreateVulnerabilityTable(SqliteConnection connection)
        {
            var command = connection.CreateCommand();

            command.CommandText =
            """
    CREATE TABLE IF NOT EXISTS Vulnerability
    (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,

        Vendor TEXT,

        Product TEXT NOT NULL,

        Version TEXT NOT NULL,

        CveId TEXT NOT NULL,

        Severity TEXT NOT NULL,

        CvssScore REAL,

        Description TEXT NOT NULL,

        PublishedDate TEXT,

        ReferenceUrl TEXT,

        Source TEXT,

        LastUpdatedUtc TEXT
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void EnsureFingerprintColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
            ALTER TABLE Findings
            ADD COLUMN Fingerprint TEXT;
            """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
                // Column already exists
            }
        }

        private static void CreateFindingIndexes(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    CREATE INDEX IF NOT EXISTS
    IX_Findings_Fingerprint
    ON Findings(Fingerprint);
    """;

            command.ExecuteNonQuery();
        }

        private static void EnsureCvssScoreColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    ALTER TABLE Vulnerability
    ADD COLUMN CvssScore REAL;
    """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
                // Column already exists
            }
        }

        private static void EnsureSeverityColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    ALTER TABLE Vulnerability
    ADD COLUMN Severity TEXT;
    """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
                // Column already exists
            }
        }

        private static void CreateVulnerabilityIndexes(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    CREATE UNIQUE INDEX IF NOT EXISTS
    IX_Vulnerability_Unique
    ON Vulnerability
    (
        Product,
        Version,
        CveId
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void EnsureSourceColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    ALTER TABLE Vulnerability
    ADD COLUMN Source TEXT;
    """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
            }
        }

        private static void EnsureLastUpdatedUtcColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    ALTER TABLE Vulnerability
    ADD COLUMN LastUpdatedUtc TEXT;
    """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
            }
        }

        private static void RemoveDuplicateVulnerabilities(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    DELETE FROM Vulnerability
    WHERE Id NOT IN
    (
        SELECT MIN(Id)
        FROM Vulnerability
        GROUP BY
            Product,
            Version,
            CveId
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void CreateFeedSyncStateTable(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    CREATE TABLE IF NOT EXISTS FeedSyncState
    (
        FeedName TEXT PRIMARY KEY,
        LastSuccessfulSyncUtc TEXT NOT NULL
    );
    """;

            command.ExecuteNonQuery();
        }

        private static void EnsureVendorColumn(SqliteConnection connection)
        {
            var command =
                connection.CreateCommand();

            command.CommandText =
            """
    ALTER TABLE Vulnerability
    ADD COLUMN Vendor TEXT;
    """;

            try
            {
                command.ExecuteNonQuery();
            }
            catch
            {
                // Column already exists
            }
        }
    }
}