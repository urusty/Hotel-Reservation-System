using System;
using HotelReservationSystem.Business;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HotelReservationSystem.Tests
{
    [TestClass]
    public class BookingRulesTests
    {
        [TestMethod]
        public void DateRangesOverlap_WhenRangesTouchAtEnd_DoesNotOverlap()
        {
            bool overlap = BookingRules.DateRangesOverlap(
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 5),
                new DateTime(2026, 5, 5),
                new DateTime(2026, 5, 10));

            Assert.IsFalse(overlap);
        }

        [TestMethod]
        public void DateRangesOverlap_WhenRangesShareNight_ReturnsTrue()
        {
            bool overlap = BookingRules.DateRangesOverlap(
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 6),
                new DateTime(2026, 5, 5),
                new DateTime(2026, 5, 10));

            Assert.IsTrue(overlap);
        }

        [TestMethod]
        public void CalculateOverlapNights_ReturnsNightsInsidePeriod()
        {
            int nights = BookingRules.CalculateOverlapNights(
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 10),
                new DateTime(2026, 5, 4),
                new DateTime(2026, 5, 8));

            Assert.AreEqual(4, nights);
        }

        [TestMethod]
        public void CalculateOverlapNights_WhenNoOverlap_ReturnsZero()
        {
            int nights = BookingRules.CalculateOverlapNights(
                new DateTime(2026, 5, 1),
                new DateTime(2026, 5, 3),
                new DateTime(2026, 5, 10),
                new DateTime(2026, 5, 15));

            Assert.AreEqual(0, nights);
        }
    }
}
