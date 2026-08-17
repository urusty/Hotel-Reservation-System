using System.Data.SqlClient;

namespace HotelReservationSystem.Data.Repositories
{
    public abstract class SqlRepositoryBase
    {
        protected static SqlConnection OpenConnection()
        {
            var connection = Database.GetConnection();
            connection.Open();
            return connection;
        }
    }
}
