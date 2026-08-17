using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using HotelReservationSystem.Security;

namespace HotelReservationSystem.Services
{
    public class AuthService
    {
        private readonly IUserRepository userRepository;

        public AuthService() : this(new SqlUserRepository())
        {
        }

        public AuthService(IUserRepository userRepository)
        {
            this.userRepository = userRepository;
        }

        public User Login(string username, string password)
        {
            User user = userRepository.GetByUsername(username);
            if (user == null)
                return null;

            if (!PasswordHasher.Verify(password, user.Password))
                return null;

            return user;
        }
    }
}
