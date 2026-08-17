using System.Globalization;
using System.Text;

namespace HotelReservationSystem.Services.Email
{
    public static class BookingConfirmationEmailBuilder
    {
        public static string BuildSubject(BookingConfirmationMessage message)
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "Booking confirmation — Room {0}",
                message.RoomNumber);
        }

        public static string BuildBody(BookingConfirmationMessage message, string fromDisplayName)
        {
            var body = new StringBuilder();
            body.AppendLine("Dear " + message.GuestName + ",");
            body.AppendLine();
            body.AppendLine("Your reservation has been confirmed.");
            body.AppendLine();
            body.AppendLine("Room: " + message.RoomNumber + " (" + message.RoomType + ")");
            body.AppendLine("Check-in: " + message.CheckIn.ToString("D", CultureInfo.CurrentCulture));
            body.AppendLine("Check-out: " + message.CheckOut.ToString("D", CultureInfo.CurrentCulture));
            body.AppendLine("Nights: " + message.Nights);

            if (message.PricePerNight > 0 && message.Nights > 0)
            {
                body.AppendLine(string.Format(
                    CultureInfo.CurrentCulture,
                    "Estimated total: {0:C} ({1:C} per night)",
                    message.EstimatedTotal,
                    message.PricePerNight));
            }

            body.AppendLine();
            body.AppendLine("If you have questions, please contact the hotel reception.");
            body.AppendLine();
            body.AppendLine("Thank you,");
            body.AppendLine(string.IsNullOrWhiteSpace(fromDisplayName) ? "Hotel Reservations" : fromDisplayName);
            return body.ToString();
        }
    }
}
