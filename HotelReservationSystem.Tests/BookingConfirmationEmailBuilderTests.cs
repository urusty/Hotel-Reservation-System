using System;
using HotelReservationSystem.Services.Email;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace HotelReservationSystem.Tests
{
    [TestClass]
    public class BookingConfirmationEmailBuilderTests
    {
        [TestMethod]
        public void BuildSubject_IncludesRoomNumber()
        {
            string subject = BookingConfirmationEmailBuilder.BuildSubject(new BookingConfirmationMessage
            {
                RoomNumber = "101"
            });

            Assert.IsTrue(subject.Contains("101"));
        }

        [TestMethod]
        public void BuildBody_IncludesStayDates()
        {
            var message = new BookingConfirmationMessage
            {
                GuestName = "Jane Doe",
                RoomNumber = "101",
                RoomType = "Standard",
                CheckIn = new DateTime(2026, 6, 1),
                CheckOut = new DateTime(2026, 6, 5),
                PricePerNight = 100m
            };

            string body = BookingConfirmationEmailBuilder.BuildBody(message, "Test Hotel");

            StringAssert.Contains(body, "Jane Doe");
            StringAssert.Contains(body, "101");
            StringAssert.Contains(body, "Nights: 4");
        }
    }
}
