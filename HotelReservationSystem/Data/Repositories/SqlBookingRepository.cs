using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelReservationSystem.Data.Repositories
{
    public class SqlBookingRepository : SqlRepositoryBase, IBookingRepository
    {
        public int CountOverlappingBookings(int roomId, DateTime from, DateTime to, int? excludeBookingId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT COUNT(1) FROM Bookings
WHERE RoomId = @roomId
  AND (@excludeId IS NULL OR Id <> @excludeId)
  AND NOT (DateTo <= @from OR DateFrom >= @to)";
                cmd.Parameters.AddWithValue("@roomId", roomId);
                cmd.Parameters.AddWithValue("@excludeId", (object)excludeBookingId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@from", from.Date);
                cmd.Parameters.AddWithValue("@to", to.Date);
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool InsertBooking(Booking booking, string roomStatusAfterBooking)
        {
            using (var conn = OpenConnection())
            using (var transaction = conn.BeginTransaction())
            {
                try
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = transaction;
                        cmd.CommandText = @"
INSERT INTO Bookings (CustomerId, RoomId, DateFrom, DateTo)
VALUES (@customerId, @roomId, @from, @to)";
                        cmd.Parameters.AddWithValue("@customerId", booking.CustomerId);
                        cmd.Parameters.AddWithValue("@roomId", booking.RoomId);
                        cmd.Parameters.AddWithValue("@from", booking.DateFrom.Date);
                        cmd.Parameters.AddWithValue("@to", booking.DateTo.Date);
                        cmd.ExecuteNonQuery();
                    }

                    using (var roomCmd = conn.CreateCommand())
                    {
                        roomCmd.Transaction = transaction;
                        roomCmd.CommandText = "UPDATE Rooms SET Status = @status WHERE Id = @roomId";
                        roomCmd.Parameters.AddWithValue("@status", roomStatusAfterBooking);
                        roomCmd.Parameters.AddWithValue("@roomId", booking.RoomId);
                        roomCmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public List<BookingDetail> GetAllDetails()
        {
            return QueryDetails(null);
        }

        public List<BookingDetail> SearchDetails(string searchText)
        {
            return QueryDetails(searchText);
        }

        public List<BookingDetail> GetDetailsForDate(string dateColumn, DateTime date)
        {
            var bookings = new List<BookingDetail>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $@"
SELECT b.Id, c.FullName, r.RoomNumber, b.DateFrom, b.DateTo
FROM Bookings b
INNER JOIN Customers c ON b.CustomerId = c.Id
INNER JOIN Rooms r ON b.RoomId = r.Id
WHERE b.{dateColumn} = @date
ORDER BY r.RoomNumber";
                cmd.Parameters.AddWithValue("@date", date.Date);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        bookings.Add(ReadBookingDetail(reader));
                }
            }

            return bookings;
        }

        public List<RevenueBookingRow> GetRevenueRows(DateTime periodStart, DateTime periodEnd)
        {
            var rows = new List<RevenueBookingRow>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
SELECT b.Id, c.FullName, r.RoomNumber, b.DateFrom, b.DateTo, r.PricePerNight
FROM Bookings b
INNER JOIN Customers c ON b.CustomerId = c.Id
INNER JOIN Rooms r ON b.RoomId = r.Id
WHERE b.DateFrom < @periodEnd AND b.DateTo > @periodStart
ORDER BY b.DateFrom";
                cmd.Parameters.AddWithValue("@periodStart", periodStart.Date);
                cmd.Parameters.AddWithValue("@periodEnd", periodEnd.Date);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new RevenueBookingRow
                        {
                            BookingId = reader.GetInt32(0),
                            CustomerName = reader.GetString(1),
                            RoomNumber = reader.GetString(2),
                            DateFrom = reader.GetDateTime(3),
                            DateTo = reader.GetDateTime(4),
                            PricePerNight = reader.GetDecimal(5)
                        });
                    }
                }
            }

            return rows;
        }

        public int? GetRoomIdForBooking(int bookingId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT RoomId FROM Bookings WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", bookingId);
                object result = cmd.ExecuteScalar();
                return result == null ? (int?)null : (int)result;
            }
        }

        public bool DeleteBooking(int bookingId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Bookings WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", bookingId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private List<BookingDetail> QueryDetails(string searchText)
        {
            var bookings = new List<BookingDetail>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                bool hasSearch = !string.IsNullOrWhiteSpace(searchText);
                cmd.CommandText = hasSearch
                    ? @"
SELECT b.Id, c.FullName, r.RoomNumber, b.DateFrom, b.DateTo
FROM Bookings b
INNER JOIN Customers c ON b.CustomerId = c.Id
INNER JOIN Rooms r ON b.RoomId = r.Id
WHERE c.FullName LIKE @q OR r.RoomNumber LIKE @q
   OR CONVERT(NVARCHAR(10), b.DateFrom, 120) LIKE @q
   OR CONVERT(NVARCHAR(10), b.DateTo, 120) LIKE @q
ORDER BY b.DateFrom DESC"
                    : @"
SELECT b.Id, c.FullName, r.RoomNumber, b.DateFrom, b.DateTo
FROM Bookings b
INNER JOIN Customers c ON b.CustomerId = c.Id
INNER JOIN Rooms r ON b.RoomId = r.Id
ORDER BY b.DateFrom DESC";

                if (hasSearch)
                    cmd.Parameters.AddWithValue("@q", "%" + searchText.Trim() + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        bookings.Add(ReadBookingDetail(reader));
                }
            }

            return bookings;
        }

        private static BookingDetail ReadBookingDetail(SqlDataReader reader)
        {
            return new BookingDetail
            {
                Id = reader.GetInt32(0),
                CustomerName = reader.GetString(1),
                RoomNumber = reader.GetString(2),
                DateFrom = reader.GetDateTime(3),
                DateTo = reader.GetDateTime(4)
            };
        }
    }
}
