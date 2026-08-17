using HotelReservationSystem.Models;
using System.Collections.Generic;

namespace HotelReservationSystem.Data.Repositories
{
    public interface ICustomerRepository
    {
        void Add(Customer customer);
        void Update(Customer customer);
        Customer GetById(int id);
        List<Customer> GetAll();
        List<Customer> Search(string searchText);
        int CountBookingsForCustomer(int customerId);
        bool Delete(int customerId);
    }
}
