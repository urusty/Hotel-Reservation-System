using HotelReservationSystem.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HotelReservationSystem.Tests
{
    [TestClass]
    public class PasswordHasherTests
    {
        [TestMethod]
        public void HashAndVerify_WithSamePassword_ReturnsTrue()
        {
            string hash = PasswordHasher.Hash("MySecret123");
            Assert.IsTrue(PasswordHasher.Verify("MySecret123", hash));
        }

        [TestMethod]
        public void Verify_WithWrongPassword_ReturnsFalse()
        {
            string hash = PasswordHasher.Hash("MySecret123");
            Assert.IsFalse(PasswordHasher.Verify("WrongPassword", hash));
        }
    }
}
