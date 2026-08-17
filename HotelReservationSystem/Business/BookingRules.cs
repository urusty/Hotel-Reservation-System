using System;

namespace HotelReservationSystem.Business
{
    public static class BookingRules
    {
        public static bool DateRangesOverlap(DateTime fromA, DateTime toA, DateTime fromB, DateTime toB)
        {
            return !(toA.Date <= fromB.Date || fromA.Date >= toB.Date);
        }

        public static int CalculateOverlapNights(
            DateTime bookingFrom,
            DateTime bookingTo,
            DateTime periodStart,
            DateTime periodEnd)
        {
            DateTime overlapStart = bookingFrom.Date > periodStart.Date ? bookingFrom.Date : periodStart.Date;
            DateTime overlapEnd = bookingTo.Date < periodEnd.Date ? bookingTo.Date : periodEnd.Date;
            int nights = (overlapEnd - overlapStart).Days;
            return nights > 0 ? nights : 0;
        }
    }
}
