using System;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Ui;

namespace HotelReservationSystem
{
    public partial class LoginForm : Form
    {
        private readonly AuthService authService = new AuthService();
        private readonly UserService userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyLoginForm(
                this,
                panelHeader,
                panelBody,
                lblTitle,
                lblSubtitle,
                lblUsername,
                lblPassword,
                txtUsername,
                txtPassword,
                btnLogin);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show(
                    "Please enter username and password",
                    "Input Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            User user = authService.Login(
                txtUsername.Text.Trim(),
                txtPassword.Text);

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid username or password",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            if (userService.RequiresPasswordChange(user))
            {
                using (var changeForm = new ChangePasswordForm(user, mandatoryChange: true))
                {
                    if (changeForm.ShowDialog() != DialogResult.OK)
                        return;
                }
            }

            var mainForm = new Form1(user);
            mainForm.FormClosed += MainForm_FormClosed;
            mainForm.Show();
            Hide();
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtPassword.Clear();
            Show();
        }
    }
}
