using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class AddUserForm : Form
    {
        private readonly UserService userService = new UserService();

        public AddUserForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyDialogForm(
                this, btnSave, btnCancel, FormLayoutKind.DialogSmall);
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Receptionist");
            cmbRole.SelectedIndex = 1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please fill all fields",
                    "Validation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var user = new User
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Role = cmbRole.SelectedItem.ToString()
            };

            try
            {
                userService.AddUser(user);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot create user",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "Could not save the user. " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "User created successfully",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
