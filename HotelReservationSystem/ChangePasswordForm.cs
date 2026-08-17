using System;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class ChangePasswordForm : Form
    {
        private readonly UserService userService = new UserService();
        private readonly User targetUser;
        private readonly bool adminResetMode;
        private readonly bool mandatoryChange;

        public ChangePasswordForm(User user, bool mandatoryChange = false)
        {
            targetUser = user ?? throw new ArgumentNullException(nameof(user));
            adminResetMode = false;
            this.mandatoryChange = mandatoryChange;

            InitializeComponent();
            ApplyTheme();
            Text = mandatoryChange ? "Change password (required)" : "Change my password";
            lblCurrentPassword.Visible = true;
            txtCurrentPassword.Visible = true;

            if (mandatoryChange)
            {
                btnCancel.Text = "Exit";
            }
        }

        public ChangePasswordForm(User targetUser, User adminUser)
        {
            this.targetUser = targetUser ?? throw new ArgumentNullException(nameof(targetUser));
            if (adminUser == null)
                throw new ArgumentNullException(nameof(adminUser));

            adminResetMode = true;
            mandatoryChange = false;

            InitializeComponent();
            ApplyTheme();
            Text = "Reset password: " + targetUser.Username;
            lblCurrentPassword.Visible = false;
            txtCurrentPassword.Visible = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (adminResetMode)
                {
                    userService.ResetPassword(targetUser.Id, newPassword);
                }
                else
                {
                    if (string.IsNullOrEmpty(txtCurrentPassword.Text))
                    {
                        MessageBox.Show("Enter your current password.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    userService.ChangePassword(
                        targetUser.Id,
                        txtCurrentPassword.Text,
                        newPassword);
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot change password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Password updated successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (mandatoryChange)
            {
                Application.Exit();
                return;
            }

            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ApplyTheme()
        {
            ThemeApplicator.ApplyDialogForm(
                this, btnSave, btnCancel, FormLayoutKind.DialogSmall);
        }
    }
}
