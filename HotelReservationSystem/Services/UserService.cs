using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using HotelReservationSystem.Security;
using System;
using System.Collections.Generic;

namespace HotelReservationSystem.Services
{
    public class UserService
    {
        private const int MinPasswordLength = 6;
        private readonly IUserRepository repository;

        public UserService() : this(new SqlUserRepository())
        {
        }

        public UserService(IUserRepository repository)
        {
            this.repository = repository;
        }

        public void AddUser(User user)
        {
            if (repository.UsernameExists(user.Username))
                throw new InvalidOperationException("A user with this username already exists.");

            ValidatePassword(user.Password);
            repository.Add(user, PasswordHasher.Hash(user.Password));
        }

        public bool UsernameExists(string username)
        {
            return repository.UsernameExists(username);
        }

        public List<UserListItem> GetAllUsers()
        {
            return repository.GetAllListItems();
        }

        public List<UserListItem> SearchUsers(string searchText)
        {
            return repository.SearchListItems(searchText);
        }

        public User GetById(int id)
        {
            return repository.GetById(id);
        }

        public void ChangePassword(int userId, string currentPassword, string newPassword)
        {
            User user = repository.GetById(userId);
            if (user == null)
                throw new InvalidOperationException("User not found.");

            if (!PasswordHasher.Verify(currentPassword, user.Password))
                throw new InvalidOperationException("Current password is incorrect.");

            SetPassword(userId, newPassword);
        }

        public void ResetPassword(int userId, string newPassword)
        {
            if (repository.GetById(userId) == null)
                throw new InvalidOperationException("User not found.");

            SetPassword(userId, newPassword);
        }

        public bool DeleteUser(int userId, int actingUserId)
        {
            if (userId == actingUserId)
                return false;

            User user = repository.GetById(userId);
            if (user != null
                && user.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                && repository.CountOtherAdmins(userId) == 0)
            {
                return false;
            }

            return repository.Delete(userId);
        }

        public bool RequiresPasswordChange(User user)
        {
            if (user == null)
                return false;

            if (user.MustChangePassword)
                return true;

            return user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)
                && PasswordHasher.Verify("admin123", user.Password);
        }

        private void SetPassword(int userId, string newPassword)
        {
            ValidatePassword(newPassword);
            repository.UpdatePassword(userId, PasswordHasher.Hash(newPassword));
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < MinPasswordLength)
                throw new InvalidOperationException(
                    $"Password must be at least {MinPasswordLength} characters.");
        }
    }
}
