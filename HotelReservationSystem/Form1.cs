using System;
using System.Windows.Forms;
using HotelReservationSystem.Data;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class Form1 : Form
    {
        private enum GridViewMode
        {
            None,
            Customers,
            Rooms,
            Bookings,
            Users
        }

        private readonly CustomerService customerService = new CustomerService();
        private readonly RoomService roomService = new RoomService();
        private readonly BookingService bookingService = new BookingService();
        private readonly UserService userService = new UserService();
        private readonly User currentUser;
        private GridViewMode currentMode = GridViewMode.None;

        public Form1(User user)
        {
            InitializeComponent();
            currentUser = user;

            ThemeApplicator.ApplyMainShell(
                this,
                panelSearch,
                panelSidebar,
                dataGridView1,
                btnAddCustomer,
                btnShowCustomers,
                btnShowRooms,
                btnShowBookings,
                btnShowUsers,
                btnAddRoom,
                btnAddBooking,
                btnCancelBooking,
                btnEditSelected,
                btnDeleteSelected,
                btnAddUser,
                btnChangePassword,
                btnResetUserPassword,
                btnReports);

            ThemeApplicator.StyleSearchToolbar(btnSearch, btnClearSearch);
            ThemeApplicator.StyleLabel(lblSearch);
            ThemeApplicator.StyleLabel(lblSearchHint, muted: true);
            ThemeApplicator.StyleLabel(lblDbStatus, muted: true);
            ThemeApplicator.StyleTextBox(txtSearch);

            Text = $"Hotel Reservation System — {user.Role}";
            ApplyRoleRestrictions();
            MainFormLayoutHelper.ApplyOptimalSize(this, flowActions, panelSearch, panelSidebar);
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateDatabaseStatus();
            ShowRooms();
        }

        private void UpdateDatabaseStatus()
        {
            lblDbStatus.Text = Database.GetStatusText();
        }

        private void ApplyRoleRestrictions()
        {
            bool isAdmin = currentUser.Role == "Admin";

            btnShowUsers.Visible = isAdmin;
            btnAddUser.Visible = isAdmin;
            btnResetUserPassword.Visible = isAdmin;

            if (currentUser.Role != "Receptionist")
                return;

            btnAddRoom.Enabled = false;
            btnDeleteSelected.Enabled = false;
        }

        private string GetSearchText()
        {
            if (txtSearch == null || txtSearch.Text == null)
                return string.Empty;

            return txtSearch.Text.Trim();
        }

        private void RefreshCurrentView()
        {
            switch (currentMode)
            {
                case GridViewMode.Customers:
                    ShowCustomers();
                    break;
                case GridViewMode.Rooms:
                    ShowRooms();
                    break;
                case GridViewMode.Bookings:
                    ShowBookings();
                    break;
                case GridViewMode.Users:
                    ShowUsers();
                    break;
            }
        }

        private void ShowUsers()
        {
            currentMode = GridViewMode.Users;
            lblSearchHint.Text = "Search: username, role";

            string search = GetSearchText();
            dataGridView1.DataSource = string.IsNullOrEmpty(search)
                ? userService.GetAllUsers()
                : userService.SearchUsers(search);

            ConfigureUserColumns();
            UpdateDatabaseStatus();
        }

        private void ConfigureUserColumns()
        {
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            if (dataGridView1.Columns["Username"] != null)
                dataGridView1.Columns["Username"].HeaderText = "Username";
            if (dataGridView1.Columns["Role"] != null)
                dataGridView1.Columns["Role"].HeaderText = "Role";
        }

        private void ShowCustomers()
        {
            currentMode = GridViewMode.Customers;
            lblSearchHint.Text = "Search: name, phone, email";

            string search = GetSearchText();
            dataGridView1.DataSource = string.IsNullOrEmpty(search)
                ? customerService.GetAllCustomers()
                : customerService.Search(search);

            ConfigureCustomerColumns();
            UpdateDatabaseStatus();
        }

        private void ConfigureCustomerColumns()
        {
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["FullName"].HeaderText = "Full Name";
            dataGridView1.Columns["Phone"].HeaderText = "Phone";
            dataGridView1.Columns["Email"].HeaderText = "Email";
            dataGridView1.Columns["PaymentInfo"].HeaderText = "Payment Info";
        }

        private void ShowRooms()
        {
            currentMode = GridViewMode.Rooms;
            lblSearchHint.Text = "Search: room number, type, status, floor";

            string search = GetSearchText();
            dataGridView1.DataSource = string.IsNullOrEmpty(search)
                ? roomService.GetAllRooms()
                : roomService.Search(search);

            ConfigureRoomColumns();
        }

        private void ConfigureRoomColumns()
        {
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["RoomNumber"].HeaderText = "Room Number";
            dataGridView1.Columns["RoomType"].HeaderText = "Room Type";
            dataGridView1.Columns["PricePerNight"].HeaderText = "Price Per Night";
            dataGridView1.Columns["Floor"].HeaderText = "Floor";
            dataGridView1.Columns["Status"].HeaderText = "Status";
            if (dataGridView1.Columns["Beds"] != null)
                dataGridView1.Columns["Beds"].Visible = false;
            if (dataGridView1.Columns["Description"] != null)
                dataGridView1.Columns["Description"].Visible = false;
            if (dataGridView1.Columns["PhotoPath"] != null)
                dataGridView1.Columns["PhotoPath"].Visible = false;
            UpdateDatabaseStatus();
        }

        private void ShowBookings()
        {
            currentMode = GridViewMode.Bookings;
            lblSearchHint.Text = "Search: customer, room, dates (yyyy-MM-dd)";

            string search = GetSearchText();
            dataGridView1.DataSource = string.IsNullOrEmpty(search)
                ? bookingService.GetAllBookingDetails()
                : bookingService.Search(search);

            ConfigureBookingColumns();
            UpdateDatabaseStatus();
        }

        private void ConfigureBookingColumns()
        {
            if (dataGridView1.Columns["Id"] != null)
                dataGridView1.Columns["Id"].Visible = false;
            dataGridView1.Columns["CustomerName"].HeaderText = "Customer";
            dataGridView1.Columns["RoomNumber"].HeaderText = "Room";
            dataGridView1.Columns["DateFrom"].HeaderText = "Check-in";
            dataGridView1.Columns["DateTo"].HeaderText = "Check-out";
        }

        private int? GetSelectedId()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            object value = dataGridView1.CurrentRow.Cells["Id"].Value;
            if (value == null)
                return null;

            return Convert.ToInt32(value);
        }

        private bool CanEditCurrentView()
        {
            if (currentMode != GridViewMode.Customers && currentMode != GridViewMode.Rooms)
                return false;

            if (currentUser.Role == "Receptionist" && currentMode == GridViewMode.Rooms)
                return false;

            return true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (currentMode == GridViewMode.None)
            {
                MessageBox.Show("Open a list first (Customers, Rooms, Bookings, or Users).",
                    "Search", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            RefreshCurrentView();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            if (currentMode != GridViewMode.None)
                RefreshCurrentView();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch_Click(sender, e);
            }
        }

        private void btnEditSelected_Click(object sender, EventArgs e)
        {
            if (!CanEditCurrentView())
            {
                MessageBox.Show("Select Customers or Rooms list to edit a record.",
                    "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedId();
            if (!id.HasValue)
            {
                MessageBox.Show("Select a row to edit.",
                    "Edit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentMode == GridViewMode.Customers)
            {
                Customer customer = customerService.GetById(id.Value);
                if (customer == null)
                    return;

                using (var form = new AddCustomerForm(customer))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        ShowCustomers();
                }
            }
            else if (currentMode == GridViewMode.Rooms)
            {
                Room room = roomService.GetById(id.Value);
                if (room == null)
                    return;

                using (var form = new AddRoomForm(room))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        ShowRooms();
                }
            }
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            using (var form = new AddCustomerForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ShowCustomers();
            }
        }

        private void btnShowCustomers_Click(object sender, EventArgs e)
        {
            ShowCustomers();
        }

        private void btnShowRooms_Click(object sender, EventArgs e)
        {
            ShowRooms();
        }

        private void btnShowBookings_Click(object sender, EventArgs e)
        {
            ShowBookings();
        }

        private void btnShowUsers_Click(object sender, EventArgs e)
        {
            ShowUsers();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (var form = new ChangePasswordForm(currentUser))
            {
                form.ShowDialog();
            }
        }

        private void btnResetUserPassword_Click(object sender, EventArgs e)
        {
            if (currentMode != GridViewMode.Users)
            {
                MessageBox.Show("Open the Users list and select a user first.",
                    "Reset password", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedId();
            if (!id.HasValue)
            {
                MessageBox.Show("Select a user to reset password.",
                    "Reset password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User target = userService.GetById(id.Value);
            if (target == null)
                return;

            using (var form = new ChangePasswordForm(target, currentUser))
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ShowUsers();
            }
        }

        private void btnAddRoom_Click(object sender, EventArgs e)
        {
            using (var form = new AddRoomForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ShowRooms();
            }
        }

        private void btnAddBooking_Click(object sender, EventArgs e)
        {
            using (var form = new AddBookingForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                    ShowBookings();
            }
        }

        private void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (currentMode != GridViewMode.Bookings)
            {
                MessageBox.Show("Show bookings first, then select a row to cancel.",
                    "Cancel booking", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int? id = GetSelectedId();
            if (!id.HasValue)
            {
                MessageBox.Show("Select a booking to cancel.",
                    "Cancel booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Cancel the selected booking?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            if (bookingService.CancelBooking(id.Value))
            {
                MessageBox.Show("Booking cancelled.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowBookings();
            }
            else
            {
                MessageBox.Show("Could not cancel the booking.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedId();
            if (!id.HasValue)
            {
                MessageBox.Show("Select a row to delete.",
                    "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Delete the selected record?",
                "Confirm",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;

            switch (currentMode)
            {
                case GridViewMode.Customers:
                    if (customerService.DeleteCustomer(id.Value))
                        ShowCustomers();
                    else
                        MessageBox.Show("Cannot delete: customer has bookings.",
                            "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case GridViewMode.Rooms:
                    if (roomService.DeleteRoom(id.Value))
                        ShowRooms();
                    else
                        MessageBox.Show("Cannot delete: room has bookings.",
                            "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                case GridViewMode.Users:
                    if (userService.DeleteUser(id.Value, currentUser.Id))
                    {
                        ShowUsers();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Cannot delete this user. You cannot delete yourself or the last admin.",
                            "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    break;

                default:
                    MessageBox.Show("Open a list and select a row.",
                        "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var form = new AddUserForm())
            {
                if (form.ShowDialog() == DialogResult.OK && currentMode == GridViewMode.Users)
                    ShowUsers();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (var form = new ReportsForm())
            {
                form.ShowDialog();
            }
        }
    }
}
