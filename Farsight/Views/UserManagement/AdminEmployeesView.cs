using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class AdminEmployeesView : UserControl
    {
        private readonly EmployeesService _employeesController;

        public AdminEmployeesView()
        {
            InitializeComponent();
        }

        public AdminEmployeesView(EmployeesService EmployeesService) : this()
        {
            _employeesController = EmployeesService;
            Theme.ApplyPrimaryButton(_btnCreate);
            Theme.ApplySecondaryButton(_btnEdit);
            Theme.ApplySecondaryButton(_btnResetPwd);
            Theme.ApplyGridTheme(_grid);

            _btnCreate.Click += async (s, e) => await OpenCreateDialogAsync();
            _btnEdit.Click += async (s, e) => await OpenEditDialogAsync();
            _btnResetPwd.Click += async (s, e) => await OpenResetPasswordDialogAsync();
        }

        private void ShowInlineStatus(string message, bool isError)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                _lblStatus.Visible = false;
                _lblStatus.Text = string.Empty;
                return;
            }
            _lblStatus.ForeColor = isError ? Theme.NegativeRed : Theme.PositiveGreen;
            _lblStatus.Text = message;
            _lblStatus.Visible = true;
        }

        public async Task LoadDataAsync()
        {
            var res = await _employeesController.GetAllAsync();
            if (res.Success)
            {
                _grid.DataSource = null;
                _grid.DataSource = res.Data;
            }
            else
            {
                ShowInlineStatus(res.FormError, true);
            }
        }

        private async Task OpenCreateDialogAsync()
        {
            using (var modal = new RecordModalForm("Create Employee", "Create a Manager or Staff account (assign branch in Branches)"))
            {
                modal.AddTextBox("fullName", "Full Name:", defaultValue: "", placeholder: "e.g. Juan Santos");
                modal.AddTextBox("email", "Email:", defaultValue: "", placeholder: "e.g. juan@company.com");
                modal.AddTextBox("password", "Temporary Password:", defaultValue: "", isPassword: true, placeholder: "Min 8 chars, upper, lower, number");
                modal.AddComboBox("role", "Role:", _employeesController.GetAllowedRoles(), "Staff");
                modal.AddComboBox("status", "Status:", new[] { "Active", "Archived" }, "Active");

                modal.OnSubmitAsync = m => _employeesController.CreateEmployeeAsync(
                    m.GetString("fullName"),
                    m.GetString("email"),
                    m.GetString("password"),
                    m.GetString("role"),
                    null,
                    string.Equals(m.GetString("status"), "Active", StringComparison.OrdinalIgnoreCase));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowInlineStatus("Employee created successfully. Assign them to a branch in the Branches tab.", false);
                    await LoadDataAsync();
                }
            }
        }

        private async Task OpenEditDialogAsync()
        {
            if (!(_grid.CurrentRow?.DataBoundItem is EmployeeItem emp))
            {
                ShowInlineStatus("Select an employee row to edit.", true);
                return;
            }

            using (var modal = new RecordModalForm("Edit Employee", $"Update account details for {emp.FullName}"))
            {
                modal.AddTextBox("fullName", "Full Name:", emp.FullName, placeholder: "e.g. Juan Santos");
                modal.AddTextBox("email", "Email:", emp.Email, placeholder: "e.g. juan@company.com");
                modal.AddComboBox("role", "Role:", _employeesController.GetAllowedRoles(), emp.Role);
                modal.AddComboBox("status", "Status:", new[] { "Active", "Archived" }, emp.IsActive ? "Active" : "Archived");

                modal.OnSubmitAsync = m => _employeesController.UpdateEmployeeAsync(
                    emp.UserId,
                    m.GetString("fullName"),
                    m.GetString("email"),
                    m.GetString("role"),
                    emp.Branch,
                    string.Equals(m.GetString("status"), "Active", StringComparison.OrdinalIgnoreCase));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowInlineStatus($"Employee '{emp.FullName}' updated.", false);
                    await LoadDataAsync();
                }
            }
        }

        private async Task OpenResetPasswordDialogAsync()
        {
            if (!(_grid.CurrentRow?.DataBoundItem is EmployeeItem emp))
            {
                ShowInlineStatus("Select an employee row to reset their password.", true);
                return;
            }

            using (var modal = new RecordModalForm("Reset Employee Password", $"Set a new temporary password for {emp.FullName}"))
            {
                modal.AddTextBox("password", "Temporary Password:", defaultValue: "", isPassword: true, placeholder: "Min 8 chars, upper, lower, number");
                modal.AddTextBox("confirm", "Confirm Password:", defaultValue: "", isPassword: true, placeholder: "Re-enter temporary password");

                modal.OnSubmitAsync = m => _employeesController.ResetEmployeePasswordAsync(
                    emp.UserId,
                    emp.FullName,
                    m.GetString("password"),
                    m.GetString("confirm"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    ShowInlineStatus($"Temporary password reset for '{emp.FullName}'.", false);
                    await LoadDataAsync();
                }
            }
        }
    }
}
