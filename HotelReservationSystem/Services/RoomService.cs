using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelReservationSystem.Services
{
    public class RoomService
    {
        private readonly IRoomRepository repository;

        public RoomService() : this(new SqlRoomRepository())
        {
        }

        public RoomService(IRoomRepository repository)
        {
            this.repository = repository;
        }

        public void AddRoom(Room room)
        {
            room.Status = RoomStatuses.Normalize(room.Status);

            if (repository.RoomNumberExists(room.RoomNumber, null))
                throw new Exception("A room with this number already exists");

            repository.Add(room);
        }

        public void UpdateRoom(Room room)
        {
            room.Status = RoomStatuses.Normalize(room.Status);

            if (repository.RoomNumberExists(room.RoomNumber, room.Id))
                throw new Exception("A room with this number already exists");

            repository.Update(room);
        }

        public Room GetById(int id)
        {
            return repository.GetById(id);
        }

        public List<Room> GetAllRooms()
        {
            return repository.GetAll();
        }

        public List<Room> Search(string searchText)
        {
            return repository.Search(searchText);
        }

        public List<Room> GetAvailableRooms()
        {
            return GetAllRooms().Where(r => r.Status == RoomStatuses.Available).ToList();
        }

        public List<Room> GetRoomsAvailableForDates(DateTime from, DateTime to)
        {
            var rooms = repository.GetAll()
                .Where(r => RoomStatuses.CanBeBooked(r.Status))
                .ToList();

            var bookedKeys = repository.GetBookedCellKeys(from, to);

            return rooms
                .Where(room => !HasBookingOnAnyNight(room.Id, from, to, bookedKeys))
                .ToList();
        }

        public void UpdateRoomStatus(int roomId, string status)
        {
            repository.UpdateStatus(roomId, RoomStatuses.Normalize(status));
        }

        public bool DeleteRoom(int roomId)
        {
            if (repository.CountBookingsForRoom(roomId) > 0)
                return false;

            return repository.Delete(roomId);
        }

        private static bool HasBookingOnAnyNight(int roomId, DateTime from, DateTime to, HashSet<string> bookedKeys)
        {
            for (DateTime day = from.Date; day < to.Date; day = day.AddDays(1))
            {
                if (bookedKeys.Contains(roomId + "|" + day.ToString("yyyy-MM-dd")))
                    return true;
            }

            return false;
        }
    }
}
