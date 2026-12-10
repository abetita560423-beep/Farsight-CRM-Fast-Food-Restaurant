using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class TenantDetailsDialog : Form
    {
        private readonly TenantsService _tenantsController;
        private readonly int _companyId;
        private TenantDetailsItem _details;

        public TenantDetailsDialog()
        {
            InitializeComponent();
        }

        public TenantDetailsDialog(TenantsService TenantsService, int companyId) : this()
        {
            _tenantsController = TenantsService;
            _companyId = companyId;

            Theme.ApplyBlueButton(_btnEdit);
            Theme.ApplyDangerButton(_btnToggleStatus);
            Theme.ApplyPrimaryButton(_btnResetPwd);
            Theme.ApplySuccessButton(_btnTestDb);
            Theme.ApplySecondaryButton(_btnClose);

            _btnEdit.Click += async (s, e) => await EditTenantAsync();
            _btnToggleStatus.Click += async (s, e) => await ToggleStatusAsync();
            _btnResetPwd.Click += async (s, e) => await ResetOwnerPasswordAsync();
            _btnTestDb.Click += async (s, e) => await TestConnectionAsync();
            _btnClose.Click += (s, e) => this.Close();
            this.Load += async (s, e) => await LoadDetailsAsync();
        }

        private async Task LoadDetailsAsync()
        {
            var result = await _tenantsController.GetTenantDetailsAsync(_companyId);
            if (result.Success)
            {
                _details = result.Data;
                PopulateFields();
            }
            else
            {
                MessageBox.Show($"Could not load tenant details:\n{result.FormError}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PopulateFields()
        {
            if (_details == null) return;

            _lblHeaderTitle.Text = $"  {_details.CompanyName}";
            _lblCompanyName.Text = _details.CompanyName;
            _lblCompanyCode.Text = _details.CompanyCode;
            _lblCreatedDate.Text = _details.CreatedDate.Year >= 2000
                ? _details.CreatedDate.ToString("MMM dd, yyyy")
                : "—";
            _lblStatus.Text = _details.IsActive ? "Active" : "Archived";
            _lblStatus.ForeColor = _details.IsActive ? Theme.PositiveGreen : Theme.NegativeRed;
            _lblOwnerName.Text = _details.OwnerName ?? "—";
            _lblOwnerEmail.Text = _details.OwnerEmail ?? "—";
            _lblPlan.Text = _details.SubscriptionPlan ?? "—";
            _lblDatabase.Text = _details.DatabaseName ?? "—";
            _lblServer.Text = _details.ServerName ?? "—";
            _lblCounts.Text = $"Customers: {_details.CustomerCount}    Products: {_details.ProductCount}    Orders: {_details.OrderCount}";

            _btnToggleStatus.Text = _details.IsActive ? "Archive" : "Restore";
            if (_details.IsActive) Theme.ApplyDangerButton(_btnToggleStatus);
            else Theme.ApplySuccessButton(_btnToggleStatus);
        }

        private async Task EditTenantAsync()
        {
            if (_details == null) return;

            using (var modal = new RecordModalForm("Edit Tenant", $"Update company: {_details.CompanyName}"))
            {
                modal.AddTextBox("name", "Company Name:", _details.CompanyName, placeholder: "e.g. Farsight Burger Franchise");
                modal.AddComboBox("plan", "Subscription Plan:", new[] { "Standard", "Basic", "Premium", "Enterprise" }, _details.SubscriptionPlan ?? "Standard");

                modal.OnSubmitAsync = m => _tenantsController.UpdateTenantAsync(_companyId, m.GetString("name"), m.GetString("plan"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadDetailsAsync();
                    this.DialogResult = DialogResult.OK;
                }
            }
        }

        private async Task ToggleStatusAsync()
        {
            if (_details == null) return;

            string action = _details.IsActive ? "archive" : "restore";
            if (MessageBox.Show($"Are you sure you want to {action} '{_details.CompanyName}'?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var result = await _tenantsController.ToggleTenantStatusAsync(_companyId);
            if (result.Success)
            {
                await LoadDetailsAsync();
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(result.FormError, "Action Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task ResetOwnerPasswordAsync()
        {
            if (_details == null) return;

            using (var modal = new RecordModalForm("Reset Owner Password", $"Set a new password for {_details.OwnerEmail}"))
            {
                modal.AddTextBox("pwd", "New Password:", isPassword: true, placeholder: "Minimum 6 characters");
                modal.AddTextBox("confirm", "Confirm Password:", isPassword: true, placeholder: "Re-enter new password");

                modal.OnSubmitAsync = m => _tenantsController.ResetOwnerPasswordAsync(_companyId, m.GetString("pwd"), m.GetString("confirm"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    MessageBox.Show("Owner password has been reset successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private async Task TestConnectionAsync()
        {
            _btnTestDb.Enabled = false;
            _btnTestDb.Text = "Testing...";
            try
            {
                var res = await _tenantsController.TestConnectionAsync(_companyId);
                if (!res.Success)
                {
                    MessageBox.Show($"Connection test error:\n{res.FormError}", "Test Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool ok = res.Data != null && res.Data.Success;
                string msg = res.Data != null && !string.IsNullOrEmpty(res.Data.Message)
                    ? res.Data.Message
                    : (ok ? "Connection successful." : "Connection failed.");
                MessageBox.Show(msg, ok ? "Connection OK" : "Connection Failed",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally
            {
                _btnTestDb.Enabled = true;
                _btnTestDb.Text = "Test DB Connection";
            }
        }
    }

    public class TestConnectionResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
    }
}
