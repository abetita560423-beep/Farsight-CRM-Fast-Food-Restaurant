using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class CustomerRegisterDialog : Form
    {
        public string CustomerName => txtName.Text.Trim();
        public string ContactNumber => txtContact.Text.Trim();
        public string EmailAddress => txtEmail.Text.Trim();
        public string Address => txtAddress.Text.Trim();

        public CustomerRegisterDialog()
        {
            InitializeComponent();
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    lblError.Text = "Customer name is required.";
                    lblError.Visible = true;
                    return;
                }
                lblError.Visible = false;
                DialogResult = DialogResult.OK;
                Close();
            };
        }
    }
}
