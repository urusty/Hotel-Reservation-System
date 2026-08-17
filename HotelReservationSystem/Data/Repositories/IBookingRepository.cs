using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelReservationSystem.Data.Repositories
{
    public interface IBookingRepository
    {
        int CountOverlappingBookings(int roomId, DateTime from, DateTime to, int? excludeBookingId);
        bool InsertBooking(Booking booking, string roomStatusAfterBooking);
        List<BookingDetail> GetAllDetails();
        List<BookingDetail> SearchDetails(string searchText);
        List<BookingDetail> GetDetailsForDate(string dateColumn, DateTime date);
        List<RevenueBookingRow> GetRevenueRows(DateTime periodStart, DateTime periodEnd);
        int? GetRoomIdForBooking(int bookingId);
        bool DeleteBooking(int bookingId);
    }
}
