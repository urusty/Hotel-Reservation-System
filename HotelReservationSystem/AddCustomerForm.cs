using System;
using System.Windows.Forms;
using HotelReservationSystem.Models;
using HotelReservationSystem.Services;
using HotelReservationSystem.Ui;
using HotelReservationSystem.Validation;

namespace HotelReservationSystem
{
    public partial class AddCustomerForm : Form
    {
        private readonly CustomerService customerService = new CustomerService();
        private readonly Customer editCustomer;

        public AddCustomerForm()
        {
            InitializeComponent();
            ThemeApplicator.ApplyDialogForm(
                this, btnSave, btnCancel, FormLayoutKind.DialogMedium);
            InitializePaymentCombo();
            Text = "Add Customer";
        }

        public AddCustomerForm(Customer customer) : this()
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            editCustomer = customer;
            Text = "Edit Customer";
            txtFullName.Text = customer.FullName;
            txtPhone.Text = customer.Phone ?? string.Empty;
            txtEmail.Text = customer.Email ?? string.Empty;

            int paymentIndex = cmbPayment.FindStringExact(customer.PaymentInfo);
            if (paymentIndex >= 0)
                cmbPayment.SelectedIndex = paymentIndex;
        }

        private void InitializePaymentCombo()
        {
            cmbPayment.Items.Clear();
            cmbPayment.Items.Add("Cash");
            cmbPayment.Items.Add("Bank card");
            cmbPayment.Items.Add("Online transfer");
            cmbPayment.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Enter Full Name", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Enter a valid email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidationHelper.IsValidPhone(txtPhone.Text))
            {
                MessageBox.Show("Enter a valid phone number (at least 7 digits).", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var customer = new Customer
            {
                FullName = txtFullName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                PaymentInfo = cmbPayment.SelectedItem.ToString()
            };

            try
            {
                if (editCustomer == null)
                {
                    customerService.AddCustomer(customer);
                }
                else
                {
                    customer.Id = editCustomer.Id;
                    customerService.UpdateCustomer(customer);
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
