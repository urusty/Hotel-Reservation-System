using System;

namespace HotelReservationSystem.Models
{
    public class BookingDetail
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime DateFrom { get; set; }
        public DateTime DateTo { get; set; }
    }
}
