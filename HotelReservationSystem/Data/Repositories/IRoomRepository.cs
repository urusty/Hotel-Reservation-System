using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;

namespace HotelReservationSystem.Data.Repositories
{
    public interface IRoomRepository
    {
        void Add(Room room);
        void Update(Room room);
        Room GetById(int id);
        List<Room> GetAll();
        List<Room> Search(string searchText);
        bool RoomNumberExists(string roomNumber, int? excludeId);
        void UpdateStatus(int roomId, string status);
        int CountBookingsForRoom(int roomId);
        int CountActiveBookingsForRoom(int roomId, DateTime today);
        bool Delete(int roomId);
        HashSet<string> GetBookedCellKeys(DateTime from, DateTime to);
    }
}
