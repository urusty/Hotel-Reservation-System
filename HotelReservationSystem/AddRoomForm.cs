using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using System;
using System.Windows.Forms;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class AddRoomForm : Form
    {
        private readonly RoomService roomService = new RoomService();
        private readonly Room editRoom;

        public AddRoomForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyDialogForm(
                this, btnSave, btnCancel, FormLayoutKind.DialogLarge);
            InitializeCombos();
            Text = "Add Room";
        }

        public AddRoomForm(Room room) : this()
        {
            if (room == null)
                throw new ArgumentNullException(nameof(room));

            editRoom = room;
            Text = "Edit Room";
            txtRoomNumber.Text = room.RoomNumber;
            txtPrice.Text = room.PricePerNight.ToString();
            txtFloor.Text = room.Floor.ToString();

            int typeIndex = cmbRoomType.FindStringExact(room.RoomType);
            if (typeIndex >= 0)
                cmbRoomType.SelectedIndex = typeIndex;

            int statusIndex = cmbStatus.FindStringExact(RoomStatuses.Normalize(room.Status));
            if (statusIndex >= 0)
                cmbStatus.SelectedIndex = statusIndex;
        }

        private void InitializeCombos()
        {
            cmbRoomType.Items.Clear();
            cmbRoomType.Items.Add("Single");
            cmbRoomType.Items.Add("Double");
            cmbRoomType.Items.Add("Suite");
            cmbRoomType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoomType.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            foreach (string status in RoomStatuses.All)
                cmbStatus.Items.Add(status);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                MessageBox.Show("Enter the room number", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
            {
                MessageBox.Show("Enter a valid price per night", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtFloor.Text, out int floor))
            {
                MessageBox.Show("Enter a valid floor", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var room = new Room
            {
                RoomNumber = txtRoomNumber.Text.Trim(),
                RoomType = cmbRoomType.SelectedItem.ToString(),
                PricePerNight = price,
                Floor = floor,
                Status = cmbStatus.SelectedItem.ToString()
            };

            try
            {
                if (editRoom == null)
                {
                    roomService.AddRoom(room);
                    MessageBox.Show("The room has been added", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    room.Id = editRoom.Id;
                    room.Beds = editRoom.Beds;
                    room.Description = editRoom.Description;
                    room.PhotoPath = editRoom.PhotoPath;
                    roomService.UpdateRoom(room);
                    MessageBox.Show("The room has been updated", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
