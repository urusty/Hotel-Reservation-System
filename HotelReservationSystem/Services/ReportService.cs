using HotelReservationSystem.Business;
using HotelReservationSystem.Data.Repositories;
using HotelReservationSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace HotelReservationSystem.Services
{
    public class ReportService
    {
        private readonly IBookingRepository bookingRepository;
        private readonly IRoomRepository roomRepository;

        public ReportService() : this(new SqlBookingRepository(), new SqlRoomRepository())
        {
        }

        public ReportService(IBookingRepository bookingRepository, IRoomRepository roomRepository)
        {
            this.bookingRepository = bookingRepository;
            this.roomRepository = roomRepository;
        }

        public List<BookingDetail> GetCheckInsForDate(DateTime date)
        {
            return bookingRepository.GetDetailsForDate("DateFrom", date);
        }

        public List<BookingDetail> GetCheckOutsForDate(DateTime date)
        {
            return bookingRepository.GetDetailsForDate("DateTo", date);
        }

        public DataTable GetOccupancyTable(DateTime from, DateTime to)
        {
            if (to <= from)
                throw new ArgumentException("End date must be after start date.");

            var rooms = roomRepository.GetAll();
            var bookedCells = roomRepository.GetBookedCellKeys(from, to);

            var table = new DataTable();
            table.Columns.Add("Room", typeof(string));

            for (DateTime day = from.Date; day < to.Date; day = day.AddDays(1))
                table.Columns.Add(day.ToString("MM/dd"), typeof(string));

            foreach (var room in rooms)
            {
                DataRow row = table.NewRow();
                row["Room"] = room.RoomNumber;

                for (DateTime day = from.Date; day < to.Date; day = day.AddDays(1))
                {
                    string key = room.Id + "|" + day.ToString("yyyy-MM-dd");
                    row[day.ToString("MM/dd")] = bookedCells.Contains(key) ? "Booked" : "Free";
                }

                table.Rows.Add(row);
            }

            return table;
        }

        public List<RevenueReportLine> GetRevenueReport(DateTime from, DateTime to, out decimal grandTotal)
        {
            if (to <= from)
                throw new ArgumentException("End date must be after start date.");

            var lines = new List<RevenueReportLine>();
            grandTotal = 0;

            foreach (var row in bookingRepository.GetRevenueRows(from, to))
            {
                int nights = BookingRules.CalculateOverlapNights(
                    row.DateFrom, row.DateTo, from, to);

                if (nights <= 0)
                    continue;

                decimal total = RevenueCalculator.CalculateLineTotal(nights, row.PricePerNight);
                grandTotal += total;

                lines.Add(new RevenueReportLine
                {
                    BookingId = row.BookingId,
                    CustomerName = row.CustomerName,
                    RoomNumber = row.RoomNumber,
                    DateFrom = row.DateFrom,
                    DateTo = row.DateTo,
                    Nights = nights,
                    PricePerNight = row.PricePerNight,
                    Total = total
                });
            }

            return lines;
        }
    }
}
