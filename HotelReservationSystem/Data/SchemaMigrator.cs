using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;

namespace HotelReservationSystem.Data
{
    public static class SchemaMigrator
    {
        public const int LatestVersion = 3;

        private static readonly IReadOnlyList<string> MigrationFiles = new[]
        {
            "001_InitialSchema.sql",
            "002_NormalizeRoomStatuses.sql",
            "003_AddMustChangePasswordColumn.sql"
        };

        public static void Run(SqlConnection connection)
        {
            EnsureSchemaVersionTable(connection);
            int currentVersion = GetCurrentVersion(connection);

            for (int i = 0; i < MigrationFiles.Count; i++)
            {
                int targetVersion = i + 1;
                if (currentVersion >= targetVersion)
                    continue;

                string sql = LoadMigrationScript(MigrationFiles[i]);
                ExecuteScript(connection, sql);
                SetVersion(connection, targetVersion);
                currentVersion = targetVersion;
            }
        }

        private static void EnsureSchemaVersionTable(SqlConnection connection)
        {
            ExecuteScript(connection, @"
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SchemaVersion')
CREATE TABLE SchemaVersion (
    Version INT NOT NULL PRIMARY KEY,
    AppliedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME()
);");
        }

        private static int GetCurrentVersion(SqlConnection connection)
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = "SELECT ISNULL(MAX(Version), 0) FROM SchemaVersion";
                object result = cmd.ExecuteScalar();
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
        }

        private static void SetVersion(SqlConnection connection, int version)
        {
            using (var cmd = connection.CreateCommand())
            {
                cmd.CommandText = @"
IF EXISTS (SELECT 1 FROM SchemaVersion WHERE Version = @version)
    UPDATE SchemaVersion SET AppliedAt = SYSUTCDATETIME() WHERE Version = @version;
ELSE
    INSERT INTO SchemaVersion (Version) VALUES (@version);";
                cmd.Parameters.AddWithValue("@version", version);
                cmd.ExecuteNonQuery();
            }
        }

        private static string LoadMigrationScript(string fileName)
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Scripts",
                "Migrations",
                fileName);

            if (!File.Exists(path))
                throw new FileNotFoundException("Migration script not found: " + path);

            return File.ReadAllText(path);
        }

        private static void ExecuteScript(SqlConnection connection, string sql)
        {
            using (var cmd = new SqlCommand(sql, connection))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
