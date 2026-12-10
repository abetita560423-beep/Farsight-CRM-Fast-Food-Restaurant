using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class LoginForm : Form
    {
        private const string EmailPlaceholder = "Enter your Email";
        private const string PasswordPlaceholder = "Enter your password";

        private static readonly Color InputTextColor = Color.FromArgb(28, 25, 23);
        private static readonly Color PlaceholderColor = Color.FromArgb(168, 162, 158);

        private readonly LoginService _loginController;
        private bool _isPasswordVisible;
        private bool _emailIsPlaceholder;
        private bool _passwordIsPlaceholder;

        public LoginForm()
        {
            InitializeComponent();
        }

        public LoginForm(LoginService LoginService) : this()
        {
            _loginController = LoginService;
            WireUiInteractions();
        }

        private void WireUiInteractions()
        {
            this.Load += (s, e) =>
            {
                SetEmailPlaceholder();
                SetPasswordPlaceholder();
                this.ActiveControl = lblTitle;
            };

            _txtEmail.Enter += (s, e) =>
            {
                if (_emailIsPlaceholder)
                {
                    _emailIsPlaceholder = false;
                    _txtEmail.Text = string.Empty;
                    _txtEmail.ForeColor = InputTextColor;
                }
            };

            _txtEmail.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtEmail.Text))
                {
                    SetEmailPlaceholder();
                }
            };

            _txtPassword.Enter += (s, e) =>
            {
                if (_passwordIsPlaceholder)
                {
                    _passwordIsPlaceholder = false;
                    _txtPassword.Text = string.Empty;
                    _txtPassword.ForeColor = InputTextColor;
                    _txtPassword.UseSystemPasswordChar = !_isPasswordVisible;
                }
            };

            _txtPassword.Leave += (s, e) =>
            {
                if (string.IsNullOrEmpty(_txtPassword.Text))
                {
                    SetPasswordPlaceholder();
                }
            };

            btnTogglePassword.Click += (s, e) =>
            {
                _isPasswordVisible = !_isPasswordVisible;
                btnTogglePassword.Text = _isPasswordVisible ? "Hide" : "Show";
                if (!_passwordIsPlaceholder)
                {
                    _txtPassword.UseSystemPasswordChar = !_isPasswordVisible;
                    _txtPassword.Focus();
                    _txtPassword.SelectionStart = _txtPassword.TextLength;
                }
            };

            _txtEmail.TextChanged += (s, e) => ClearError();
            _txtPassword.TextChanged += (s, e) => ClearError();

            _btnLogin.Click += async (s, e) => await DoLoginAsync();
        }

        private void SetEmailPlaceholder()
        {
            _emailIsPlaceholder = true;
            _txtEmail.ForeColor = PlaceholderColor;
            _txtEmail.Text = EmailPlaceholder;
        }

        private void SetPasswordPlaceholder()
        {
            _passwordIsPlaceholder = true;
            _txtPassword.UseSystemPasswordChar = false;
            _txtPassword.ForeColor = PlaceholderColor;
            _txtPassword.Text = PasswordPlaceholder;
        }

        private void ClearError()
        {
            if (!string.IsNullOrEmpty(lblError.Text))
            {
                lblError.Text = string.Empty;
            }
        }

        private async Task DoLoginAsync()
        {
            if (_loginController == null) return;

            string email = _emailIsPlaceholder ? string.Empty : _txtEmail.Text.Trim();
            string password = _passwordIsPlaceholder ? string.Empty : _txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                lblError.ForeColor = Color.FromArgb(185, 28, 28);
                lblError.Text = "Please enter both your email address and password.";
                if (string.IsNullOrWhiteSpace(email)) _txtEmail.Focus();
                else _txtPassword.Focus();
                return;
            }

            lblError.ForeColor = Color.FromArgb(120, 113, 108);
            lblError.Text = "Signing in...";
            _btnLogin.Enabled = false;

            try
            {
                var result = await _loginController.LoginAsync(email, password);
                if (result.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    lblError.ForeColor = Color.FromArgb(185, 28, 28);
                    lblError.Text = result.FormError ?? "Invalid email address or password.";
                }
            }
            finally
            {
                if (!this.IsDisposed) _btnLogin.Enabled = true;
            }
        }

        private void pnlRight_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
