using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelReservationSystem.Services
{
    public class BookingService
    {
        private readonly IBookingRepository bookingRepository;
        private readonly IRoomRepository roomRepository;

        public BookingService() : this(new SqlBookingRepository(), new SqlRoomRepository())
        {
        }

        public BookingService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            this.bookingRepository = bookingRepository;
            this.roomRepository = roomRepository;
        }

        public bool IsRoomAvailable(int roomId, DateTime from, DateTime to, int? excludeBookingId = null)
        {
            return bookingRepository.CountOverlappingBookings(roomId, from, to, excludeBookingId) == 0;
        }

        public bool AddBooking(Booking booking)
        {
            if (!IsRoomAvailable(booking.RoomId, booking.DateFrom, booking.DateTo))
                return false;

            return bookingRepository.InsertBooking(booking, RoomStatuses.Booked);
        }

        public List<BookingDetail> GetAllBookingDetails()
        {
            return bookingRepository.GetAllDetails();
        }

        public List<BookingDetail> Search(string searchText)
        {
            return bookingRepository.SearchDetails(searchText);
        }

        public bool CancelBooking(int bookingId)
        {
            int? roomId = bookingRepository.GetRoomIdForBooking(bookingId);
            if (!roomId.HasValue)
                return false;

            if (!bookingRepository.DeleteBooking(bookingId))
                return false;

            if (roomRepository.CountActiveBookingsForRoom(roomId.Value, DateTime.Today) == 0)
                roomRepository.UpdateStatus(roomId.Value, RoomStatuses.Available);

            return true;
        }
    }
}
