using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class AddCustomerFeedbackDialog : Form
    {
        public string FeedbackType => cboType.SelectedItem?.ToString() ?? "Feedback";
        public string Subject => txtSubject.Text.Trim();
        public string Comments => txtComments.Text.Trim();
        public int Rating => (int)numRating.Value;

        public AddCustomerFeedbackDialog()
        {
            InitializeComponent();
            cboType.SelectedIndex = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtComments.Text))
                {
                    lblError.Text = "Comments are required.";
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
