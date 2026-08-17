using HotelReservationSystem.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HotelReservationSystem.Tests
{
    [TestClass]
    public class RevenueCalculatorTests
    {
        [TestMethod]
        public void CalculateLineTotal_MultipliesNightsByPrice()
        {
            decimal total = RevenueCalculator.CalculateLineTotal(3, 100m);
            Assert.AreEqual(300m, total);
        }

        [TestMethod]
        public void CalculateLineTotal_WhenNoNights_ReturnsZero()
        {
            decimal total = RevenueCalculator.CalculateLineTotal(0, 100m);
            Assert.AreEqual(0m, total);
        }
    }
}
