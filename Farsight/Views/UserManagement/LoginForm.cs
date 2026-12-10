using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class LoginForm : Form
    {
        private readonly LoginService _loginController;

        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(LoginService LoginService) : this()
        {
            _loginController = LoginService;
            Theme.ApplyPrimaryButton(_btnLogin);
            Theme.ApplySecondaryButton(_btnDemoSuperAdmin);
            Theme.ApplySecondaryButton(_btnDemoAdmin);
            Theme.ApplySecondaryButton(_btnDemoManager);
            Theme.ApplySecondaryButton(_btnDemoStaff);

            _btnLogin.Click += async (s, e) => await DoLoginAsync();
            _btnDemoSuperAdmin.Click += async (s, e) => await QuickLoginAsync("superadmin@farsight.com", "Password123!");
            _btnDemoAdmin.Click += async (s, e) => await QuickLoginAsync("admin@farsight.com", "Password123!");
            _btnDemoManager.Click += async (s, e) => await QuickLoginAsync("manager@farsight.com", "Password123!");
            _btnDemoStaff.Click += async (s, e) => await QuickLoginAsync("staff@farsight.com", "Password123!");
        }

        private async Task QuickLoginAsync(string email, string password)
        {
            _txtEmail.Text = email;
            _txtPassword.Text = password;
            await DoLoginAsync();
        }

        private async Task DoLoginAsync()
        {
            if (_loginController == null) return;
            _lblStatus.ForeColor = Theme.PrimaryBlue;
            _lblStatus.Text = "Authenticating...";
            _btnLogin.Enabled = false;

            try
            {
                var result = await _loginController.LoginAsync(_txtEmail.Text, _txtPassword.Text);
                if (result.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    _lblStatus.ForeColor = Theme.NegativeRed;
                    _lblStatus.Text = result.FormError ?? "Authentication failed.";
                }
            }
            finally
            {
                if (!this.IsDisposed) _btnLogin.Enabled = true;
            }
        }
    }
}
