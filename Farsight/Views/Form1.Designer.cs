namespace Farsight
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _sidebarPanel;
        private System.Windows.Forms.Panel _brandPanel;
        private System.Windows.Forms.Label _lblBrand;
        private System.Windows.Forms.Label _lblBrandSub;
        private System.Windows.Forms.Panel _navListPanel;
        private System.Windows.Forms.Panel _sideFooter;
        private System.Windows.Forms.Label _lblSideUser;
        private System.Windows.Forms.Label _lblSideCompany;
        private System.Windows.Forms.Panel _rightContainer;
        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblPageTitle;
        private System.Windows.Forms.Label _lblPageSubtitle;
        private System.Windows.Forms.FlowLayoutPanel _headerRight;
        private System.Windows.Forms.Label _lblRoleBadge;
        private System.Windows.Forms.Label _lblCompanyInfo;
        private System.Windows.Forms.Button _btnLogout;
        private System.Windows.Forms.Panel _contentPanel;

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
            this._sidebarPanel = new System.Windows.Forms.Panel();
            this._navListPanel = new System.Windows.Forms.Panel();
            this._sideFooter = new System.Windows.Forms.Panel();
            this._lblSideCompany = new System.Windows.Forms.Label();
            this._lblSideUser = new System.Windows.Forms.Label();
            this._brandPanel = new System.Windows.Forms.Panel();
            this._lblBrandSub = new System.Windows.Forms.Label();
            this._lblBrand = new System.Windows.Forms.Label();
            this._rightContainer = new System.Windows.Forms.Panel();
            this._contentPanel = new System.Windows.Forms.Panel();
            this._headerPanel = new System.Windows.Forms.Panel();
            this._headerRight = new System.Windows.Forms.FlowLayoutPanel();
            this._lblRoleBadge = new System.Windows.Forms.Label();
            this._lblCompanyInfo = new System.Windows.Forms.Label();
            this._btnLogout = new System.Windows.Forms.Button();
            this._lblPageSubtitle = new System.Windows.Forms.Label();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._sidebarPanel.SuspendLayout();
            this._sideFooter.SuspendLayout();
            this._brandPanel.SuspendLayout();
            this._rightContainer.SuspendLayout();
            this._headerPanel.SuspendLayout();
            this._headerRight.SuspendLayout();
            this.SuspendLayout();

            // _sidebarPanel
            this._sidebarPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._sidebarPanel.Controls.Add(this._navListPanel);
            this._sidebarPanel.Controls.Add(this._sideFooter);
            this._sidebarPanel.Controls.Add(this._brandPanel);
            this._sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this._sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this._sidebarPanel.Name = "_sidebarPanel";
            this._sidebarPanel.Size = new System.Drawing.Size(220, 781);

            // _brandPanel
            this._brandPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._brandPanel.Controls.Add(this._lblBrandSub);
            this._brandPanel.Controls.Add(this._lblBrand);
            this._brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._brandPanel.Height = 76;
            this._brandPanel.Name = "_brandPanel";

            // _lblBrand
            this._lblBrand.AutoSize = true;
            this._lblBrand.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblBrand.ForeColor = System.Drawing.Color.White;
            this._lblBrand.Location = new System.Drawing.Point(20, 14);
            this._lblBrand.Name = "_lblBrand";
            this._lblBrand.Text = "FARSIGHT";

            // _lblBrandSub
            this._lblBrandSub.AutoSize = true;
            this._lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this._lblBrandSub.Location = new System.Drawing.Point(22, 46);
            this._lblBrandSub.Name = "_lblBrandSub";
            this._lblBrandSub.Text = "FRANCHISE CRM";

            // _sideFooter
            this._sideFooter.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._sideFooter.Controls.Add(this._lblSideCompany);
            this._sideFooter.Controls.Add(this._lblSideUser);
            this._sideFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._sideFooter.Height = 68;
            this._sideFooter.Name = "_sideFooter";

            // _lblSideUser
            this._lblSideUser.AutoSize = true;
            this._lblSideUser.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblSideUser.ForeColor = System.Drawing.Color.White;
            this._lblSideUser.Location = new System.Drawing.Point(18, 14);
            this._lblSideUser.Name = "_lblSideUser";
            this._lblSideUser.Text = "User";

            // _lblSideCompany
            this._lblSideCompany.AutoSize = true;
            this._lblSideCompany.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblSideCompany.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this._lblSideCompany.Location = new System.Drawing.Point(18, 36);
            this._lblSideCompany.Name = "_lblSideCompany";
            this._lblSideCompany.Text = "Company";

            // _navListPanel
            this._navListPanel.AutoScroll = true;
            this._navListPanel.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._navListPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._navListPanel.Name = "_navListPanel";
            this._navListPanel.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);

            // _rightContainer
            this._rightContainer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this._rightContainer.Controls.Add(this._contentPanel);
            this._rightContainer.Controls.Add(this._headerPanel);
            this._rightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightContainer.Name = "_rightContainer";

            // _headerPanel
            this._headerPanel.BackColor = System.Drawing.Color.White;
            this._headerPanel.Controls.Add(this._headerRight);
            this._headerPanel.Controls.Add(this._lblPageSubtitle);
            this._headerPanel.Controls.Add(this._lblPageTitle);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Height = 64;
            this._headerPanel.Name = "_headerPanel";

            // _lblPageTitle
            this._lblPageTitle.AutoSize = true;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblPageTitle.Location = new System.Drawing.Point(28, 6);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Text = "Dashboard";
            this._lblPageTitle.UseMnemonic = false;

            // _lblPageSubtitle
            this._lblPageSubtitle.AutoSize = true;
            this._lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblPageSubtitle.Location = new System.Drawing.Point(30, 41);
            this._lblPageSubtitle.Name = "_lblPageSubtitle";
            this._lblPageSubtitle.Text = "All Branches";
            this._lblPageSubtitle.UseMnemonic = false;

            // _headerRight
            this._headerRight.AutoSize = true;
            this._headerRight.BackColor = System.Drawing.Color.White;
            this._headerRight.Controls.Add(this._lblRoleBadge);
            this._headerRight.Controls.Add(this._lblCompanyInfo);
            this._headerRight.Controls.Add(this._btnLogout);
            this._headerRight.Dock = System.Windows.Forms.DockStyle.Right;
            this._headerRight.Name = "_headerRight";
            this._headerRight.Padding = new System.Windows.Forms.Padding(0, 14, 24, 12);
            this._headerRight.WrapContents = false;

            // _lblRoleBadge
            this._lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblRoleBadge.ForeColor = System.Drawing.Color.White;
            this._lblRoleBadge.Margin = new System.Windows.Forms.Padding(0, 2, 14, 0);
            this._lblRoleBadge.Name = "_lblRoleBadge";
            this._lblRoleBadge.Size = new System.Drawing.Size(92, 32);
            this._lblRoleBadge.Text = "ADMIN";
            this._lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // _lblCompanyInfo
            this._lblCompanyInfo.AutoSize = true;
            this._lblCompanyInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblCompanyInfo.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblCompanyInfo.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this._lblCompanyInfo.Name = "_lblCompanyInfo";
            this._lblCompanyInfo.Padding = new System.Windows.Forms.Padding(0, 6, 14, 0);
            this._lblCompanyInfo.Text = "Company: -";

            // _btnLogout
            this._btnLogout.BackColor = System.Drawing.Color.White;
            this._btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogout.Margin = new System.Windows.Forms.Padding(0);
            this._btnLogout.Name = "_btnLogout";
            this._btnLogout.Size = new System.Drawing.Size(96, 34);
            this._btnLogout.Text = "Logout";
            this._btnLogout.UseVisualStyleBackColor = false;

            // _contentPanel
            this._contentPanel.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this._contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentPanel.Name = "_contentPanel";
            this._contentPanel.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);

            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1264, 781);
            this.Controls.Add(this._rightContainer);
            this.Controls.Add(this._sidebarPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1060, 720);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Farsight CRM - Fast Food Franchise Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this._sidebarPanel.ResumeLayout(false);
            this._sideFooter.ResumeLayout(false);
            this._sideFooter.PerformLayout();
            this._brandPanel.ResumeLayout(false);
            this._brandPanel.PerformLayout();
            this._rightContainer.ResumeLayout(false);
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._headerRight.ResumeLayout(false);
            this._headerRight.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
