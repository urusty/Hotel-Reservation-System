using HotelReservationSystem.Models;
using System.Collections.Generic;

namespace HotelReservationSystem.Data.Repositories
{
    public interface IUserRepository
    {
        User GetByUsername(string username);
        User GetById(int id);
        void Add(User user, string passwordHash);
        void UpdatePassword(int userId, string passwordHash);
        bool UsernameExists(string username);
        List<UserListItem> GetAllListItems();
        List<UserListItem> SearchListItems(string searchText);
        int CountOtherAdmins(int excludeUserId);
        bool Delete(int userId);
    }
}
