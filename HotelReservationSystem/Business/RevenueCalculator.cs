using System;

namespace HotelReservationSystem.Business
{
    public static class RevenueCalculator
    {
        public static decimal CalculateLineTotal(int nights, decimal pricePerNight)
        {
            if (nights <= 0)
                return 0;

            return nights * pricePerNight;
        }
    }
}
