using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelReservationSystem.Data.Repositories
{
    public class SqlUserRepository : SqlRepositoryBase, IUserRepository
    {
        public User GetByUsername(string username)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT Id, Username, Password, Role, MustChangePassword
FROM Users WHERE Username = @username";
                cmd.Parameters.AddWithValue("@username", username);

                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadUser(reader) : null;
                }
            }
        }

        public User GetById(int id)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT Id, Username, Password, Role, MustChangePassword
FROM Users WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);

                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadUser(reader) : null;
                }
            }
        }

        public void Add(User user, string passwordHash)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Users (Username, Password, Role, MustChangePassword)
VALUES (@username, @password, @role, 0)";
                cmd.Parameters.AddWithValue("@username", user.Username);
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@role", user.Role);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePassword(int userId, string passwordHash)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE Users SET Password = @password, MustChangePassword = 0 WHERE Id = @id";
                cmd.Parameters.AddWithValue("@password", passwordHash);
                cmd.Parameters.AddWithValue("@id", userId);
                cmd.ExecuteNonQuery();
            }
        }

        public bool UsernameExists(string username)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @username";
                cmd.Parameters.AddWithValue("@username", username.Trim());
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public List<UserListItem> GetAllListItems()
        {
            return QueryListItems(null);
        }

        public List<UserListItem> SearchListItems(string searchText)
        {
            return QueryListItems(searchText);
        }

        public int CountOtherAdmins(int excludeUserId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT COUNT(1) FROM Users WHERE Role = 'Admin' AND Id <> @id";
                cmd.Parameters.AddWithValue("@id", excludeUserId);
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Delete(int userId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Users WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", userId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private List<UserListItem> QueryListItems(string searchText)
        {
            var users = new List<UserListItem>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                bool hasSearch = !string.IsNullOrWhiteSpace(searchText);
                cmd.CommandText = hasSearch
                    ? @"SELECT Id, Username, Role FROM Users
                        WHERE Username LIKE @q OR Role LIKE @q ORDER BY Username"
                    : "SELECT Id, Username, Role FROM Users ORDER BY Username";

                if (hasSearch)
                    cmd.Parameters.AddWithValue("@q", "%" + searchText.Trim() + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new UserListItem
                        {
                            Id = reader.GetInt32(0),
                            Username = reader.GetString(1),
                            Role = reader.GetString(2)
                        });
                    }
                }
            }

            return users;
        }

        private static User ReadUser(SqlDataReader reader)
        {
            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Password = reader.GetString(2),
                Role = reader.GetString(3),
                MustChangePassword = reader.GetBoolean(4)
            };
        }
    }
}
