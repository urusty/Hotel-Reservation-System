using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelReservationSystem.Data.Repositories
{
    public class SqlRoomRepository : SqlRepositoryBase, IRoomRepository
    {
        public void Add(Room room)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Rooms
    (RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath)
VALUES
    (@number, @type, @price, @status, @floor, @beds, @desc, @photo)";
                cmd.Parameters.AddWithValue("@number", room.RoomNumber);
                cmd.Parameters.AddWithValue("@type", (object)room.RoomType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                cmd.Parameters.AddWithValue("@status", room.Status);
                cmd.Parameters.AddWithValue("@floor", room.Floor);
                cmd.Parameters.AddWithValue("@beds", room.Beds);
                cmd.Parameters.AddWithValue("@desc", (object)room.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@photo", (object)room.PhotoPath ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Room room)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE Rooms
SET RoomNumber = @number, RoomType = @type, PricePerNight = @price, Status = @status,
    Floor = @floor, Beds = @beds, Description = @desc, PhotoPath = @photo
WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", room.Id);
                cmd.Parameters.AddWithValue("@number", room.RoomNumber);
                cmd.Parameters.AddWithValue("@type", (object)room.RoomType ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@price", room.PricePerNight);
                cmd.Parameters.AddWithValue("@status", room.Status);
                cmd.Parameters.AddWithValue("@floor", room.Floor);
                cmd.Parameters.AddWithValue("@beds", room.Beds);
                cmd.Parameters.AddWithValue("@desc", (object)room.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@photo", (object)room.PhotoPath ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public Room GetById(int id)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT Id, RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath
FROM Rooms WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadRoom(reader) : null;
                }
            }
        }

        public List<Room> GetAll()
        {
            return Query(null);
        }

        public List<Room> Search(string searchText)
        {
            return Query(searchText);
        }

        public bool RoomNumberExists(string roomNumber, int? excludeId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT COUNT(1) FROM Rooms
WHERE RoomNumber = @number AND (@excludeId IS NULL OR Id <> @excludeId)";
                cmd.Parameters.AddWithValue("@number", roomNumber);
                cmd.Parameters.AddWithValue("@excludeId", (object)excludeId ?? DBNull.Value);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public void UpdateStatus(int roomId, string status)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Rooms SET Status = @status WHERE Id = @id";
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", roomId);
                cmd.ExecuteNonQuery();
            }
        }

        public int CountBookingsForRoom(int roomId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Bookings WHERE RoomId = @id";
                cmd.Parameters.AddWithValue("@id", roomId);
                return (int)cmd.ExecuteScalar();
            }
        }

        public int CountActiveBookingsForRoom(int roomId, DateTime today)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT COUNT(1) FROM Bookings
WHERE RoomId = @roomId AND DateTo > @today";
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.Parameters.AddWithValue("@today", today.Date);
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Delete(int roomId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Rooms WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", roomId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public HashSet<string> GetBookedCellKeys(DateTime from, DateTime to)
        {
            var booked = new HashSet<string>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT RoomId, DateFrom, DateTo
FROM Bookings
WHERE DateFrom < @periodEnd AND DateTo > @periodStart";
                cmd.Parameters.AddWithValue("@periodStart", from.Date);
                cmd.Parameters.AddWithValue("@periodEnd", to.Date);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int roomId = reader.GetInt32(0);
                        DateTime bookingFrom = reader.GetDateTime(1).Date;
                        DateTime bookingTo = reader.GetDateTime(2).Date;

                        DateTime start = bookingFrom > from.Date ? bookingFrom : from.Date;
                        DateTime end = bookingTo < to.Date ? bookingTo : to.Date;

                        for (DateTime day = start; day < end; day = day.AddDays(1))
                            booked.Add(roomId + "|" + day.ToString("yyyy-MM-dd"));
                    }
                }
            }

            return booked;
        }

        private List<Room> Query(string searchText)
        {
            var rooms = new List<Room>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                bool hasSearch = !string.IsNullOrWhiteSpace(searchText);
                cmd.CommandText = hasSearch
                    ? @"SELECT Id, RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath
                        FROM Rooms
                        WHERE RoomNumber LIKE @q OR RoomType LIKE @q OR Status LIKE @q
                           OR CAST(Floor AS NVARCHAR(10)) LIKE @q
                        ORDER BY RoomNumber"
                    : @"SELECT Id, RoomNumber, RoomType, PricePerNight, Status, Floor, Beds, Description, PhotoPath
                        FROM Rooms ORDER BY RoomNumber";

                if (hasSearch)
                    cmd.Parameters.AddWithValue("@q", "%" + searchText.Trim() + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        rooms.Add(ReadRoom(reader));
                }
            }

            return rooms;
        }

        private static Room ReadRoom(SqlDataReader reader)
        {
            return new Room
            {
                Id = reader.GetInt32(0),
                RoomNumber = reader.GetString(1),
                RoomType = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                PricePerNight = reader.GetDecimal(3),
                Status = RoomStatuses.Normalize(reader.GetString(4)),
                Floor = reader.GetInt32(5),
                Beds = reader.GetInt32(6),
                Description = reader.IsDBNull(7) ? string.Empty : reader.GetString(7),
                PhotoPath = reader.IsDBNull(8) ? string.Empty : reader.GetString(8)
            };
        }
    }
}
