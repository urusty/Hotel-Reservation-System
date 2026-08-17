using System;
using System.IO;

namespace HotelReservationSystem.Data
{
    internal static class DatabaseSettings
    {
        public const string CatalogName = "HotelReservationApp";
        public const string LegacyCatalogName = "HotelReservation";

        public static string DataDirectory =>
            Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "HotelReservationSystem",
                "Data");

        public static string DatabaseFilePath =>
            Path.Combine(DataDirectory, "HotelReservation.mdf");

        public static string LogFilePath =>
            Path.Combine(DataDirectory, "HotelReservation_log.ldf");

        public static string LegacySqlitePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "hotel.db");

        public static string InstanceCatalogConnectionString =>
            $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={CatalogName};Integrated Security=True;TrustServerCertificate=True";

        public static string LegacyInstanceCatalogConnectionString =>
            $@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog={LegacyCatalogName};Integrated Security=True;TrustServerCertificate=True";

        public static string MasterConnectionString =>
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True";
    }
}
