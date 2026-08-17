using HotelReservationSystem.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HotelReservationSystem.Tests
{
    [TestClass]
    public class ValidationHelperTests
    {
        [TestMethod]
        public void IsValidEmail_AcceptsCorrectFormat()
        {
            Assert.IsTrue(ValidationHelper.IsValidEmail("guest@hotel.com"));
        }

        [TestMethod]
        public void IsValidEmail_RejectsInvalidFormat()
        {
            Assert.IsFalse(ValidationHelper.IsValidEmail("not-an-email"));
        }

        [TestMethod]
        public void IsValidPhone_AllowsEmpty()
        {
            Assert.IsTrue(ValidationHelper.IsValidPhone(""));
        }

        [TestMethod]
        public void IsValidPhone_RequiresMinimumDigits()
        {
            Assert.IsFalse(ValidationHelper.IsValidPhone("123"));
            Assert.IsTrue(ValidationHelper.IsValidPhone("+1 (555) 123-4567"));
        }
    }
}
