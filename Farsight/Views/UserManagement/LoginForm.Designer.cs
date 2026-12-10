namespace Farsight
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _topBanner;
        private System.Windows.Forms.Label _lblBrand;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Panel _mainPanel;
        private System.Windows.Forms.Label _lblEmail;
        private System.Windows.Forms.TextBox _txtEmail;
        private System.Windows.Forms.Label _lblPassword;
        private System.Windows.Forms.TextBox _txtPassword;
        private System.Windows.Forms.Button _btnLogin;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Label _lblDemoHeader;
        private System.Windows.Forms.Button _btnDemoSuperAdmin;
        private System.Windows.Forms.Button _btnDemoAdmin;
        private System.Windows.Forms.Button _btnDemoManager;
        private System.Windows.Forms.Button _btnDemoStaff;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._topBanner = new System.Windows.Forms.Panel();
            this._lblSubtitle = new System.Windows.Forms.Label();
            this._lblBrand = new System.Windows.Forms.Label();
            this._mainPanel = new System.Windows.Forms.Panel();
            this._btnDemoStaff = new System.Windows.Forms.Button();
            this._btnDemoManager = new System.Windows.Forms.Button();
            this._btnDemoAdmin = new System.Windows.Forms.Button();
            this._btnDemoSuperAdmin = new System.Windows.Forms.Button();
            this._lblDemoHeader = new System.Windows.Forms.Label();
            this._lblStatus = new System.Windows.Forms.Label();
            this._btnLogin = new System.Windows.Forms.Button();
            this._txtPassword = new System.Windows.Forms.TextBox();
            this._lblPassword = new System.Windows.Forms.Label();
            this._txtEmail = new System.Windows.Forms.TextBox();
            this._lblEmail = new System.Windows.Forms.Label();
            this._topBanner.SuspendLayout();
            this._mainPanel.SuspendLayout();
            this.SuspendLayout();

            // _topBanner
            this._topBanner.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._topBanner.Controls.Add(this._lblSubtitle);
            this._topBanner.Controls.Add(this._lblBrand);
            this._topBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBanner.Location = new System.Drawing.Point(0, 0);
            this._topBanner.Name = "_topBanner";
            this._topBanner.Padding = new System.Windows.Forms.Padding(34, 16, 34, 14);
            this._topBanner.Size = new System.Drawing.Size(444, 84);
            this._topBanner.TabIndex = 0;

            // _lblBrand
            this._lblBrand.AutoSize = true;
            this._lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblBrand.ForeColor = System.Drawing.Color.White;
            this._lblBrand.Location = new System.Drawing.Point(34, 15);
            this._lblBrand.Name = "_lblBrand";
            this._lblBrand.Size = new System.Drawing.Size(197, 32);
            this._lblBrand.TabIndex = 0;
            this._lblBrand.Text = "FARSIGHT CRM";

            // _lblSubtitle
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this._lblSubtitle.Location = new System.Drawing.Point(36, 51);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(222, 15);
            this._lblSubtitle.TabIndex = 1;
            this._lblSubtitle.Text = "Fast Food Franchise Management System";

            // _mainPanel
            this._mainPanel.BackColor = System.Drawing.Color.White;
            this._mainPanel.Controls.Add(this._btnDemoStaff);
            this._mainPanel.Controls.Add(this._btnDemoManager);
            this._mainPanel.Controls.Add(this._btnDemoAdmin);
            this._mainPanel.Controls.Add(this._btnDemoSuperAdmin);
            this._mainPanel.Controls.Add(this._lblDemoHeader);
            this._mainPanel.Controls.Add(this._lblStatus);
            this._mainPanel.Controls.Add(this._btnLogin);
            this._mainPanel.Controls.Add(this._txtPassword);
            this._mainPanel.Controls.Add(this._lblPassword);
            this._mainPanel.Controls.Add(this._txtEmail);
            this._mainPanel.Controls.Add(this._lblEmail);
            this._mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._mainPanel.Location = new System.Drawing.Point(0, 84);
            this._mainPanel.Name = "_mainPanel";
            this._mainPanel.Padding = new System.Windows.Forms.Padding(34, 22, 34, 22);
            this._mainPanel.Size = new System.Drawing.Size(444, 457);
            this._mainPanel.TabIndex = 1;

            // _lblEmail
            this._lblEmail.AutoSize = true;
            this._lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblEmail.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblEmail.Location = new System.Drawing.Point(34, 22);
            this._lblEmail.Name = "_lblEmail";
            this._lblEmail.Size = new System.Drawing.Size(83, 15);
            this._lblEmail.TabIndex = 0;
            this._lblEmail.Text = "Email Address";

            // _txtEmail
            this._txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtEmail.Location = new System.Drawing.Point(34, 44);
            this._txtEmail.Name = "_txtEmail";
            this._txtEmail.Size = new System.Drawing.Size(376, 25);
            this._txtEmail.TabIndex = 1;
            this._txtEmail.Text = "admin@farsight.com";

            // _lblPassword
            this._lblPassword.AutoSize = true;
            this._lblPassword.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblPassword.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblPassword.Location = new System.Drawing.Point(34, 86);
            this._lblPassword.Name = "_lblPassword";
            this._lblPassword.Size = new System.Drawing.Size(60, 15);
            this._lblPassword.TabIndex = 2;
            this._lblPassword.Text = "Password";

            // _txtPassword
            this._txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtPassword.Location = new System.Drawing.Point(34, 108);
            this._txtPassword.Name = "_txtPassword";
            this._txtPassword.PasswordChar = '●';
            this._txtPassword.Size = new System.Drawing.Size(376, 25);
            this._txtPassword.TabIndex = 3;
            this._txtPassword.Text = "Password123!";

            // _btnLogin
            this._btnLogin.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogin.FlatAppearance.BorderSize = 0;
            this._btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogin.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLogin.ForeColor = System.Drawing.Color.White;
            this._btnLogin.Location = new System.Drawing.Point(34, 154);
            this._btnLogin.Name = "_btnLogin";
            this._btnLogin.Size = new System.Drawing.Size(376, 42);
            this._btnLogin.TabIndex = 4;
            this._btnLogin.Text = "Sign In";
            this._btnLogin.UseVisualStyleBackColor = false;

            // _lblStatus
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this._lblStatus.Location = new System.Drawing.Point(34, 204);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(376, 26);
            this._lblStatus.TabIndex = 5;
            this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // _lblDemoHeader
            this._lblDemoHeader.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblDemoHeader.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblDemoHeader.Location = new System.Drawing.Point(34, 240);
            this._lblDemoHeader.Name = "_lblDemoHeader";
            this._lblDemoHeader.Size = new System.Drawing.Size(376, 20);
            this._lblDemoHeader.TabIndex = 6;
            this._lblDemoHeader.Text = "QUICK ACTOR SWITCH (1-CLICK DEMO)";
            this._lblDemoHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // _btnDemoSuperAdmin
            this._btnDemoSuperAdmin.BackColor = System.Drawing.Color.White;
            this._btnDemoSuperAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDemoSuperAdmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnDemoSuperAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDemoSuperAdmin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._btnDemoSuperAdmin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._btnDemoSuperAdmin.Location = new System.Drawing.Point(34, 268);
            this._btnDemoSuperAdmin.Name = "_btnDemoSuperAdmin";
            this._btnDemoSuperAdmin.Size = new System.Drawing.Size(376, 34);
            this._btnDemoSuperAdmin.TabIndex = 7;
            this._btnDemoSuperAdmin.Text = "SuperAdmin (Platform Owner)";
            this._btnDemoSuperAdmin.UseVisualStyleBackColor = false;

            // _btnDemoAdmin
            this._btnDemoAdmin.BackColor = System.Drawing.Color.White;
            this._btnDemoAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDemoAdmin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnDemoAdmin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDemoAdmin.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._btnDemoAdmin.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._btnDemoAdmin.Location = new System.Drawing.Point(34, 308);
            this._btnDemoAdmin.Name = "_btnDemoAdmin";
            this._btnDemoAdmin.Size = new System.Drawing.Size(376, 34);
            this._btnDemoAdmin.TabIndex = 8;
            this._btnDemoAdmin.Text = "Admin (Tenant Franchise Owner)";
            this._btnDemoAdmin.UseVisualStyleBackColor = false;

            // _btnDemoManager
            this._btnDemoManager.BackColor = System.Drawing.Color.White;
            this._btnDemoManager.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDemoManager.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnDemoManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDemoManager.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._btnDemoManager.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._btnDemoManager.Location = new System.Drawing.Point(34, 348);
            this._btnDemoManager.Name = "_btnDemoManager";
            this._btnDemoManager.Size = new System.Drawing.Size(376, 34);
            this._btnDemoManager.TabIndex = 9;
            this._btnDemoManager.Text = "Manager (Branch Supervisor)";
            this._btnDemoManager.UseVisualStyleBackColor = false;

            // _btnDemoStaff
            this._btnDemoStaff.BackColor = System.Drawing.Color.White;
            this._btnDemoStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDemoStaff.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnDemoStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDemoStaff.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._btnDemoStaff.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._btnDemoStaff.Location = new System.Drawing.Point(34, 388);
            this._btnDemoStaff.Name = "_btnDemoStaff";
            this._btnDemoStaff.Size = new System.Drawing.Size(376, 34);
            this._btnDemoStaff.TabIndex = 10;
            this._btnDemoStaff.Text = "Staff (Counter / Cashier)";
            this._btnDemoStaff.UseVisualStyleBackColor = false;

            // LoginForm
            this.AcceptButton = this._btnLogin;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(444, 541);
            this.Controls.Add(this._mainPanel);
            this.Controls.Add(this._topBanner);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Farsight CRM - Sign In";
            this._topBanner.ResumeLayout(false);
            this._topBanner.PerformLayout();
            this._mainPanel.ResumeLayout(false);
            this._mainPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
