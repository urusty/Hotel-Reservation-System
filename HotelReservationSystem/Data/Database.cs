using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using HotelReservationSystem.Security;

namespace HotelReservationSystem.Data
{
    public static class Database
    {
        public static string ConnectionString { get; private set; }

        public static string DatabaseFilePath => DatabaseSettings.DatabaseFilePath;

        public static void Initialize()
        {
            Directory.CreateDirectory(DatabaseSettings.DataDirectory);

            if (!File.Exists(DatabaseSettings.DatabaseFilePath))
            {
                CreateDatabaseFiles();
                ConnectionString = DatabaseSettings.InstanceCatalogConnectionString;
                EnsureSchemaExists();
                MigrateFromLegacyInstanceCatalog();
            }
            else
            {
                ConnectionString = DatabaseSettings.InstanceCatalogConnectionString;
                EnsureSchemaExists();
            }

            WarnAboutLegacySqliteOnce();
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static string GetStatusText()
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    int users = ScalarInt(conn, "SELECT COUNT(1) FROM Users");
                    int rooms = ScalarInt(conn, "SELECT COUNT(1) FROM Rooms");
                    int customers = ScalarInt(conn, "SELECT COUNT(1) FROM Customers");
                    int bookings = ScalarInt(conn, "SELECT COUNT(1) FROM Bookings");

                    return string.Format(
                        "DB: {0} | Users: {1} | Rooms: {2} | Customers: {3} | Bookings: {4}",
                        DatabaseFilePath, users, rooms, customers, bookings);
                }
            }
            catch
            {
                return "DB: " + DatabaseFilePath;
            }
        }

        private static void CreateDatabaseFiles()
        {
            string mdf = DatabaseSettings.DatabaseFilePath.Replace("'", "''");
            string ldf = DatabaseSettings.LogFilePath.Replace("'", "''");

            using (var conn = new SqlConnection(DatabaseSettings.MasterConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
CREATE DATABASE [{DatabaseSettings.CatalogName}]
ON (NAME = N'{DatabaseSettings.CatalogName}', FILENAME = N'{mdf}')
LOG ON (NAME = N'{DatabaseSettings.CatalogName}_log', FILENAME = N'{ldf}')";
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void MigrateFromLegacyInstanceCatalog()
        {
            if (!CatalogExists(DatabaseSettings.LegacyCatalogName))
                return;

            try
            {
                using (var source = new SqlConnection(DatabaseSettings.LegacyInstanceCatalogConnectionString))
                using (var target = GetConnection())
                {
                    source.Open();
                    target.Open();

                    if (ScalarInt(source, "SELECT COUNT(1) FROM sys.tables WHERE name = 'Users'") == 0)
                        return;

                    CopyTable(source, target, "Users", "Username",
                        "INSERT INTO Users (Username, Password, Role) SELECT Username, Password, Role FROM [{0}].dbo.Users s WHERE NOT EXISTS (SELECT 1 FROM Users u WHERE u.Username = s.Username)",
                        DatabaseSettings.LegacyCatalogName);

                    CopyTable(source, target, "Customers", "FullName",
                        "INSERT INTO Customers (FullName, Phone, Email, PaymentInfo) SELECT FullName, Phone, Email, PaymentInfo FROM [{0}].dbo.Customers",
                        DatabaseSettings.LegacyCatalogName);

                    CopyTable(source, target, "Rooms", "RoomNumber",
                        "INSERT INTO Rooms (RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath) SELECT RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath FROM [{0}].dbo.Rooms s WHERE NOT EXISTS (SELECT 1 FROM Rooms r WHERE r.RoomNumber = s.RoomNumber)",
                        DatabaseSettings.LegacyCatalogName);

                    CopyBookings(source, target);
                }

                DropLegacyCatalog();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Legacy DB migration skipped: " + ex.Message);
            }
        }

        private static void CopyBookings(SqlConnection source, SqlConnection target)
        {
            if (ScalarInt(source, "SELECT COUNT(1) FROM sys.tables WHERE name = 'Bookings'") == 0)
                return;

            using (var cmd = target.CreateCommand())
            {
                cmd.CommandText = $@"
INSERT INTO Bookings (CustomerId, RoomId, DateFrom, DateTo)
SELECT cNew.Id, rNew.Id, b.DateFrom, b.DateTo
FROM [{DatabaseSettings.LegacyCatalogName}].dbo.Bookings b
INNER JOIN [{DatabaseSettings.LegacyCatalogName}].dbo.Customers cOld ON b.CustomerId = cOld.Id
INNER JOIN Customers cNew ON cNew.FullName = cOld.FullName
INNER JOIN [{DatabaseSettings.LegacyCatalogName}].dbo.Rooms rOld ON b.RoomId = rOld.Id
INNER JOIN Rooms rNew ON rNew.RoomNumber = rOld.RoomNumber
WHERE NOT EXISTS (
    SELECT 1 FROM Bookings existing
    WHERE existing.CustomerId = cNew.Id AND existing.RoomId = rNew.Id
      AND existing.DateFrom = b.DateFrom AND existing.DateTo = b.DateTo
)";
                cmd.ExecuteNonQuery();
            }
        }

        private static void CopyTable(SqlConnection source, SqlConnection target, string table, string keyColumn, string insertSql, string legacyCatalog)
        {
            if (ScalarInt(source, $"SELECT COUNT(1) FROM sys.tables WHERE name = '{table}'") == 0)
                return;

            using (var cmd = target.CreateCommand())
            {
                cmd.CommandText = string.Format(insertSql, legacyCatalog);
                cmd.ExecuteNonQuery();
            }
        }

        private static void DropLegacyCatalog()
        {
            using (var conn = new SqlConnection(DatabaseSettings.MasterConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = $@"
IF EXISTS (SELECT 1 FROM sys.databases WHERE name = @name)
BEGIN
    ALTER DATABASE [{DatabaseSettings.LegacyCatalogName}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [{DatabaseSettings.LegacyCatalogName}];
END";
                    cmd.Parameters.AddWithValue("@name", DatabaseSettings.LegacyCatalogName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static bool CatalogExists(string catalogName)
        {
            using (var conn = new SqlConnection(DatabaseSettings.MasterConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM sys.databases WHERE name = @name";
                    cmd.Parameters.AddWithValue("@name", catalogName);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }

        private static void EnsureSchemaExists()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                SchemaMigrator.Run(conn);
                SeedDefaultAdmin(conn);
            }
        }

        private static void SeedDefaultAdmin(SqlConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @username";
                cmd.Parameters.AddWithValue("@username", "admin");
                if ((int)cmd.ExecuteScalar() > 0)
                    return;
            }

            string passwordHash = PasswordHasher.Hash("admin123");
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Users (Username, Password, Role, MustChangePassword)
VALUES (@username, @password, @role, @mustChange);";
                cmd.Parameters.AddWithValue("@username", "admin");
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@role", "Admin");
                cmd.Parameters.AddWithValue("@mustChange", true);
                cmd.ExecuteNonQuery();
            }
        }

        private static void WarnAboutLegacySqliteOnce()
        {
            if (!File.Exists(DatabaseSettings.LegacySqlitePath))
                return;

            string flagPath = Path.Combine(DatabaseSettings.DataDirectory, ".sqlite_legacy_warned");
            if (File.Exists(flagPath))
                return;

            MessageBox.Show(
                "Found an old SQLite file (hotel.db) next to the program.\r\n\r\n" +
                "The application now stores all data in SQL Server LocalDB:\r\n" +
                DatabaseFilePath + "\r\n\r\n" +
                "Data from hotel.db is not loaded automatically. " +
                "Re-enter records if they are missing, or ask to restore from a backup.",
                "Database location",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            File.WriteAllText(flagPath, DateTime.UtcNow.ToString("O"));
        }

        private static int ScalarInt(SqlConnection conn, string sql)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                return (int)cmd.ExecuteScalar();
            }
        }

        private static void ExecuteNonQuery(SqlConnection conn, string sql)
        {
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
