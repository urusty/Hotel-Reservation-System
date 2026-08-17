namespace HotelReservationSystem.Models
{
    public static class RoomStatuses
    {
        public const string Available = "Available";
        public const string Booked = "Booked";
        public const string Maintenance = "Maintenance";
        public const string Cleaning = "Cleaning";

        public static readonly string[] All =
        {
            Available,
            Booked,
            Maintenance,
            Cleaning
        };

        public static bool CanBeBooked(string status)
        {
            string normalized = Normalize(status);
            return normalized != Maintenance && normalized != Cleaning;
        }

        public static string Normalize(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                return Available;

            switch (status.Trim())
            {
                case "Occupied":
                    return Booked;
                case "Under maintenance":
                    return Maintenance;
                default:
                    return status.Trim();
            }
        }
    }
}
