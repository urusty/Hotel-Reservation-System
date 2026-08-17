using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class ReportsForm : Form
    {
        private readonly ReportService reportService = new ReportService();
        private List<RevenueReportLine> currentRevenueLines = new List<RevenueReportLine>();
        private decimal currentRevenueTotal;

        public ReportsForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyReportsForm(
                this,
                tabReports,
                btnClose,
                dgvCheckIns,
                dgvCheckOuts,
                dgvOccupancy,
                dgvRevenue);

            CultureInfo culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            dtpToday.Value = DateTime.Today;
            dtpOccFrom.Value = DateTime.Today;
            dtpOccTo.Value = DateTime.Today.AddDays(7);
            dtpRevFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpRevTo.Value = DateTime.Today.AddDays(1);

            LoadTodayReport();
        }

        private void btnTodayRefresh_Click(object sender, EventArgs e)
        {
            LoadTodayReport();
        }

        private void LoadTodayReport()
        {
            DateTime day = dtpToday.Value.Date;

            dgvCheckIns.DataSource = reportService.GetCheckInsForDate(day);
            ConfigureBookingGrid(dgvCheckIns);

            dgvCheckOuts.DataSource = reportService.GetCheckOutsForDate(day);
            ConfigureBookingGrid(dgvCheckOuts);

            lblTodaySummary.Text = string.Format(
                "Date: {0:MM/dd/yyyy} | Check-ins: {1} | Check-outs: {2}",
                day, dgvCheckIns.Rows.Count, dgvCheckOuts.Rows.Count);
        }

        private void btnOccupancyGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                dgvOccupancy.DataSource = reportService.GetOccupancyTable(
                    dtpOccFrom.Value.Date,
                    dtpOccTo.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Occupancy report",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRevenueGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                currentRevenueLines = reportService.GetRevenueReport(
                    dtpRevFrom.Value.Date,
                    dtpRevTo.Value.Date,
                    out currentRevenueTotal);

                dgvRevenue.DataSource = currentRevenueLines;
                ConfigureRevenueGrid();

                lblRevenueTotal.Text = string.Format(
                    "Total revenue: {0:C2} ({1} booking(s))",
                    currentRevenueTotal,
                    currentRevenueLines.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Revenue report",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (currentRevenueLines == null || currentRevenueLines.Count == 0)
            {
                MessageBox.Show("Generate the revenue report first.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv";
                dialog.FileName = string.Format(
                    "revenue_{0:yyyyMMdd}_{1:yyyyMMdd}.csv",
                    dtpRevFrom.Value.Date,
                    dtpRevTo.Value.Date);

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    File.WriteAllText(dialog.FileName, BuildRevenueCsv(), Encoding.UTF8);
                    MessageBox.Show("Report exported successfully.", "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Export failed: " + ex.Message, "Export",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string BuildRevenueCsv()
        {
            var sb = new StringBuilder();
            sb.AppendLine("BookingId,Customer,Room,CheckIn,CheckOut,Nights,PricePerNight,Total");

            foreach (var line in currentRevenueLines)
            {
                sb.Append(line.BookingId).Append(',')
                    .Append(EscapeCsv(line.CustomerName)).Append(',')
                    .Append(EscapeCsv(line.RoomNumber)).Append(',')
                    .Append(line.DateFrom.ToString("yyyy-MM-dd")).Append(',')
                    .Append(line.DateTo.ToString("yyyy-MM-dd")).Append(',')
                    .Append(line.Nights).Append(',')
                    .Append(line.PricePerNight.ToString(CultureInfo.InvariantCulture)).Append(',')
                    .Append(line.Total.ToString(CultureInfo.InvariantCulture))
                    .AppendLine();
            }

            sb.AppendLine();
            sb.Append(",,,,,,Total,")
                .Append(currentRevenueTotal.ToString(CultureInfo.InvariantCulture));

            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(",") || value.Contains("\""))
                return "\"" + value.Replace("\"", "\"\"") + "\"";

            return value;
        }

        private static void ConfigureBookingGrid(DataGridView grid)
        {
            if (grid.Columns["Id"] != null)
                grid.Columns["Id"].Visible = false;
            if (grid.Columns["CustomerName"] != null)
                grid.Columns["CustomerName"].HeaderText = "Customer";
            if (grid.Columns["RoomNumber"] != null)
                grid.Columns["RoomNumber"].HeaderText = "Room";
            if (grid.Columns["DateFrom"] != null)
                grid.Columns["DateFrom"].HeaderText = "Check-in";
            if (grid.Columns["DateTo"] != null)
                grid.Columns["DateTo"].HeaderText = "Check-out";
        }

        private void ConfigureRevenueGrid()
        {
            if (dgvRevenue.Columns["BookingId"] != null)
                dgvRevenue.Columns["BookingId"].HeaderText = "Booking #";
            if (dgvRevenue.Columns["CustomerName"] != null)
                dgvRevenue.Columns["CustomerName"].HeaderText = "Customer";
            if (dgvRevenue.Columns["RoomNumber"] != null)
                dgvRevenue.Columns["RoomNumber"].HeaderText = "Room";
            if (dgvRevenue.Columns["DateFrom"] != null)
                dgvRevenue.Columns["DateFrom"].HeaderText = "Check-in";
            if (dgvRevenue.Columns["DateTo"] != null)
                dgvRevenue.Columns["DateTo"].HeaderText = "Check-out";
            if (dgvRevenue.Columns["PricePerNight"] != null)
                dgvRevenue.Columns["PricePerNight"].DefaultCellStyle.Format = "C2";
            if (dgvRevenue.Columns["Total"] != null)
                dgvRevenue.Columns["Total"].DefaultCellStyle.Format = "C2";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
