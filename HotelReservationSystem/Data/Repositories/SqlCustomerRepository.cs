using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace HotelReservationSystem.Data.Repositories
{
    public class SqlCustomerRepository : SqlRepositoryBase, ICustomerRepository
    {
        public void Add(Customer customer)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO Customers (FullName, Phone, Email, PaymentInfo)
VALUES (@name, @phone, @email, @payment)";
                cmd.Parameters.AddWithValue("@name", customer.FullName);
                cmd.Parameters.AddWithValue("@phone", (object)customer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)customer.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@payment", (object)customer.PaymentInfo ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Customer customer)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
UPDATE Customers
SET FullName = @name, Phone = @phone, Email = @email, PaymentInfo = @payment
WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", customer.Id);
                cmd.Parameters.AddWithValue("@name", customer.FullName);
                cmd.Parameters.AddWithValue("@phone", (object)customer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@email", (object)customer.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@payment", (object)customer.PaymentInfo ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public Customer GetById(int id)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id, FullName, Phone, Email, PaymentInfo FROM Customers WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", id);
                using (var reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? ReadCustomer(reader) : null;
                }
            }
        }

        public List<Customer> GetAll()
        {
            return Query(null);
        }

        public List<Customer> Search(string searchText)
        {
            return Query(searchText);
        }

        public int CountBookingsForCustomer(int customerId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM Bookings WHERE CustomerId = @id";
                cmd.Parameters.AddWithValue("@id", customerId);
                return (int)cmd.ExecuteScalar();
            }
        }

        public bool Delete(int customerId)
        {
            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Customers WHERE Id = @id";
                cmd.Parameters.AddWithValue("@id", customerId);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private List<Customer> Query(string searchText)
        {
            var customers = new List<Customer>();

            using (var conn = OpenConnection())
            using (var cmd = conn.CreateCommand())
            {
                bool hasSearch = !string.IsNullOrWhiteSpace(searchText);
                cmd.CommandText = hasSearch
                    ? @"SELECT Id, FullName, Phone, Email, PaymentInfo FROM Customers
                        WHERE FullName LIKE @q OR Phone LIKE @q OR Email LIKE @q OR PaymentInfo LIKE @q
                        ORDER BY FullName"
                    : "SELECT Id, FullName, Phone, Email, PaymentInfo FROM Customers ORDER BY FullName";

                if (hasSearch)
                    cmd.Parameters.AddWithValue("@q", "%" + searchText.Trim() + "%");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        customers.Add(ReadCustomer(reader));
                }
            }

            return customers;
        }

        private static Customer ReadCustomer(SqlDataReader reader)
        {
            return new Customer
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                Phone = reader.IsDBNull(2) ? null : reader.GetString(2),
                Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                PaymentInfo = reader.IsDBNull(4) ? null : reader.GetString(4)
            };
        }
    }
}
