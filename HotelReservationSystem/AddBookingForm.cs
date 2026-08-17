using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Services.Email;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class AddBookingForm : Form
    {
        private readonly CustomerService customerService = new CustomerService();
        private readonly RoomService roomService = new RoomService();
        private readonly BookingService bookingService = new BookingService();
        private readonly IEmailService emailService = new SmtpEmailService();

        public AddBookingForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyDialogForm(
                this, btnSave, btnCancel, FormLayoutKind.DialogMedium);

            CultureInfo culture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            cmbCustomer.DataSource = customerService.GetAllCustomers();
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "Id";
            cmbCustomer.SelectedIndex = -1;

            dtpFrom.Value = DateTime.Today;
            dtpTo.Value = DateTime.Today.AddDays(1);

            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "MM/dd/yyyy";

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "MM/dd/yyyy";

            dtpFrom.ValueChanged += DateRangeChanged;
            dtpTo.ValueChanged += DateRangeChanged;

            RefreshAvailableRooms();
        }

        private void DateRangeChanged(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date >= dtpTo.Value.Date)
                return;

            RefreshAvailableRooms();
        }

        private void RefreshAvailableRooms()
        {
            if (dtpFrom.Value.Date >= dtpTo.Value.Date)
                return;

            int? selectedRoomId = null;
            if (cmbRoom.SelectedValue != null)
                selectedRoomId = Convert.ToInt32(cmbRoom.SelectedValue);

            var rooms = roomService.GetRoomsAvailableForDates(dtpFrom.Value.Date, dtpTo.Value.Date);
            cmbRoom.DataSource = rooms;
            cmbRoom.DisplayMember = "RoomNumber";
            cmbRoom.ValueMember = "Id";

            if (selectedRoomId.HasValue)
            {
                for (int i = 0; i < cmbRoom.Items.Count; i++)
                {
                    var room = (Room)cmbRoom.Items[i];
                    if (room.Id == selectedRoomId.Value)
                    {
                        cmbRoom.SelectedIndex = i;
                        return;
                    }
                }
            }

            cmbRoom.SelectedIndex = rooms.Count > 0 ? 0 : -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date >= dtpTo.Value.Date)
            {
                MessageBox.Show("The check-out date must be later than the check-in date",
                    "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCustomer.SelectedItem == null)
            {
                MessageBox.Show("Please select a customer",
                    "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRoom.SelectedItem == null)
            {
                MessageBox.Show("No rooms are available for the selected dates",
                    "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var booking = new Booking
            {
                CustomerId = (int)cmbCustomer.SelectedValue,
                RoomId = (int)cmbRoom.SelectedValue,
                DateFrom = dtpFrom.Value.Date,
                DateTo = dtpTo.Value.Date
            };

            bool success = bookingService.AddBooking(booking);

            if (!success)
            {
                MessageBox.Show(
                    "The room is not available for the selected dates",
                    "Booking",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                RefreshAvailableRooms();
                return;
            }

            var customer = (Customer)cmbCustomer.SelectedItem;
            var room = (Room)cmbRoom.SelectedItem;
            SendConfirmationEmailAsync(customer, room, booking.DateFrom, booking.DateTo);

            MessageBox.Show(
                "The booking has been created.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void SendConfirmationEmailAsync(
            Customer customer,
            Room room,
            DateTime checkIn,
            DateTime checkOut)
        {
            var message = new BookingConfirmationMessage
            {
                GuestName = customer.FullName,
                GuestEmail = customer.Email,
                RoomNumber = room.RoomNumber,
                RoomType = room.RoomType,
                PricePerNight = room.PricePerNight,
                CheckIn = checkIn,
                CheckOut = checkOut
            };

            emailService.SendBookingConfirmationAsync(message)
                .ContinueWith(task =>
                {
                    if (task.IsFaulted)
                    {
                        ShowEmailFailure("Email sending failed unexpectedly.");
                        return;
                    }

                    ShowEmailFailureIfNeeded(task.Result);
                });
        }

        private static void ShowEmailFailureIfNeeded(EmailSendResult result)
        {
            if (result == null || result.Sent || result.Skipped)
                return;

            ShowEmailFailure(result.Message);
        }

        private static void ShowEmailFailure(string details)
        {
            MessageBox.Show(
                "The booking was saved, but the confirmation email could not be sent.\r\n\r\n" +
                details,
                "Email",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
