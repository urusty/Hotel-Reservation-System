using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using System.Collections.Generic;

namespace HotelReservationSystem.Services
{
    public class CustomerService
    {
        private readonly ICustomerRepository repository;

        public CustomerService() : this(new SqlCustomerRepository())
        {
        }

        public CustomerService(ICustomerRepository repository)
        {
            this.repository = repository;
        }

        public void AddCustomer(Customer customer)
        {
            repository.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            repository.Update(customer);
        }

        public Customer GetById(int id)
        {
            return repository.GetById(id);
        }

        public List<Customer> GetAllCustomers()
        {
            return repository.GetAll();
        }

        public List<Customer> Search(string searchText)
        {
            return repository.Search(searchText);
        }

        public bool DeleteCustomer(int customerId)
        {
            if (repository.CountBookingsForCustomer(customerId) > 0)
                return false;

            return repository.Delete(customerId);
        }
    }
}
