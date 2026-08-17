using System;

namespace HotelReservationSystem.Models
{
    public class RevenueBookingRow
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public decimal PricePerNight { get; set; }
    }
}
