using System;

namespace HotelReservationSystem.Models
{
    public class RevenueReportLine
    {
        public int BookingId { get; set; }
        public string CustomerName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
        public int Nights { get; set; }
        public decimal PricePerNight { get; set; }
        public decimal Total { get; set; }
    }
}
