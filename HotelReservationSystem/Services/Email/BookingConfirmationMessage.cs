using System;

namespace HotelReservationSystem.Services.Email
{
    public sealed class BookingConfirmationMessage
    {
        public string GuestName { get; set; }
        public string GuestEmail { get; set; }
        public string RoomNumber { get; set; }
        public string RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public int Nights
        {
            get { return (CheckOut.Date - CheckIn.Date).Days; }
        }

        public decimal EstimatedTotal
        {
            get { return Nights > 0 ? Nights * PricePerNight : 0; }
        }
    }
}
