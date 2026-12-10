using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class EditSalesRecordDialog : Form
    {
        public bool IsOrderActive
        {
            get => cboStatus.SelectedIndex == 0;
            set => cboStatus.SelectedIndex = value ? 0 : 1;
        }

        public EditSalesRecordDialog()
        {
            InitializeComponent();
            cboStatus.SelectedIndex = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
        }

        public void LoadOrder(string orderCode, string customerName, string totalFormatted, bool isActive)
        {
            lblOrderSummary.Text = $"{orderCode}  •  {customerName}  •  {totalFormatted}";
            IsOrderActive = isActive;
        }
    }
}
