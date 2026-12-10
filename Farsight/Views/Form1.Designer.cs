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
        private System.Windows.Forms.Panel _userCard;
        private System.Windows.Forms.Label _lblAvatar;
        private System.Windows.Forms.Label _lblSideUser;
        private System.Windows.Forms.Label _lblRoleBadge;
        private System.Windows.Forms.Label _lblSideCompany;
        private System.Windows.Forms.Button _btnLogout;
        private System.Windows.Forms.Panel _rightContainer;
        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblPageTitle;
        private System.Windows.Forms.Label _lblPageSubtitle;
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
            this._btnLogout = new System.Windows.Forms.Button();
            this._userCard = new System.Windows.Forms.Panel();
            this._lblSideCompany = new System.Windows.Forms.Label();
            this._lblRoleBadge = new System.Windows.Forms.Label();
            this._lblSideUser = new System.Windows.Forms.Label();
            this._lblAvatar = new System.Windows.Forms.Label();
            this._brandPanel = new System.Windows.Forms.Panel();
            this._lblBrandSub = new System.Windows.Forms.Label();
            this._lblBrand = new System.Windows.Forms.Label();
            this._rightContainer = new System.Windows.Forms.Panel();
            this._contentPanel = new System.Windows.Forms.Panel();
            this._headerPanel = new System.Windows.Forms.Panel();
            this._lblPageSubtitle = new System.Windows.Forms.Label();
            this._lblPageTitle = new System.Windows.Forms.Label();
            this._sidebarPanel.SuspendLayout();
            this._sideFooter.SuspendLayout();
            this._userCard.SuspendLayout();
            this._brandPanel.SuspendLayout();
            this._rightContainer.SuspendLayout();
            this._headerPanel.SuspendLayout();
            this.SuspendLayout();

            // _sidebarPanel
            this._sidebarPanel.BackColor = System.Drawing.Color.FromArgb(74, 4, 4);
            this._sidebarPanel.Controls.Add(this._navListPanel);
            this._sidebarPanel.Controls.Add(this._sideFooter);
            this._sidebarPanel.Controls.Add(this._brandPanel);
            this._sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this._sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this._sidebarPanel.Name = "_sidebarPanel";
            this._sidebarPanel.Size = new System.Drawing.Size(220, 781);

            // _brandPanel
            this._brandPanel.BackColor = System.Drawing.Color.FromArgb(74, 4, 4);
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
            this._lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(200, 170, 155);
            this._lblBrandSub.Location = new System.Drawing.Point(22, 46);
            this._lblBrandSub.Name = "_lblBrandSub";
            this._lblBrandSub.Text = "FRANCHISE CRM";

            // _sideFooter
            this._sideFooter.BackColor = System.Drawing.Color.FromArgb(74, 4, 4);
            this._sideFooter.Controls.Add(this._btnLogout);
            this._sideFooter.Controls.Add(this._userCard);
            this._sideFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._sideFooter.Height = 150;
            this._sideFooter.Name = "_sideFooter";

            // _userCard
            this._userCard.BackColor = System.Drawing.Color.FromArgb(92, 24, 24);
            this._userCard.Controls.Add(this._lblSideCompany);
            this._userCard.Controls.Add(this._lblRoleBadge);
            this._userCard.Controls.Add(this._lblSideUser);
            this._userCard.Controls.Add(this._lblAvatar);
            this._userCard.Location = new System.Drawing.Point(12, 14);
            this._userCard.Name = "_userCard";
            this._userCard.Size = new System.Drawing.Size(196, 76);

            // _lblAvatar
            this._lblAvatar.BackColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this._lblAvatar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblAvatar.ForeColor = System.Drawing.Color.FromArgb(58, 3, 3);
            this._lblAvatar.Location = new System.Drawing.Point(10, 20);
            this._lblAvatar.Name = "_lblAvatar";
            this._lblAvatar.Size = new System.Drawing.Size(36, 36);
            this._lblAvatar.Text = "U";
            this._lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblAvatar.UseMnemonic = false;

            // _lblSideUser
            this._lblSideUser.AutoEllipsis = true;
            this._lblSideUser.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblSideUser.ForeColor = System.Drawing.Color.White;
            this._lblSideUser.Location = new System.Drawing.Point(54, 8);
            this._lblSideUser.Name = "_lblSideUser";
            this._lblSideUser.Size = new System.Drawing.Size(134, 20);
            this._lblSideUser.Text = "User";
            this._lblSideUser.UseMnemonic = false;

            // _lblRoleBadge
            this._lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this._lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this._lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(58, 3, 3);
            this._lblRoleBadge.Location = new System.Drawing.Point(54, 31);
            this._lblRoleBadge.Name = "_lblRoleBadge";
            this._lblRoleBadge.Size = new System.Drawing.Size(76, 16);
            this._lblRoleBadge.Text = "ADMIN";
            this._lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblRoleBadge.UseMnemonic = false;

            // _lblSideCompany
            this._lblSideCompany.AutoEllipsis = true;
            this._lblSideCompany.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSideCompany.ForeColor = System.Drawing.Color.FromArgb(200, 170, 155);
            this._lblSideCompany.Location = new System.Drawing.Point(54, 52);
            this._lblSideCompany.Name = "_lblSideCompany";
            this._lblSideCompany.Size = new System.Drawing.Size(134, 18);
            this._lblSideCompany.Text = "Company";
            this._lblSideCompany.UseMnemonic = false;

            // _btnLogout
            this._btnLogout.BackColor = System.Drawing.Color.FromArgb(74, 4, 4);
            this._btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(150, 90, 80);
            this._btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(107, 15, 15);
            this._btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(107, 15, 15);
            this._btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnLogout.ForeColor = System.Drawing.Color.FromArgb(245, 230, 216);
            this._btnLogout.Location = new System.Drawing.Point(12, 100);
            this._btnLogout.Name = "_btnLogout";
            this._btnLogout.Size = new System.Drawing.Size(196, 36);
            this._btnLogout.Text = "Log out";
            this._btnLogout.UseMnemonic = false;
            this._btnLogout.UseVisualStyleBackColor = false;

            // _navListPanel
            this._navListPanel.AutoScroll = true;
            this._navListPanel.BackColor = System.Drawing.Color.FromArgb(74, 4, 4);
            this._navListPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._navListPanel.Name = "_navListPanel";
            this._navListPanel.Padding = new System.Windows.Forms.Padding(12, 12, 12, 12);

            // _rightContainer
            this._rightContainer.BackColor = System.Drawing.Color.FromArgb(251, 249, 246);
            this._rightContainer.Controls.Add(this._contentPanel);
            this._rightContainer.Controls.Add(this._headerPanel);
            this._rightContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightContainer.Name = "_rightContainer";

            // _headerPanel
            this._headerPanel.BackColor = System.Drawing.Color.White;
            this._headerPanel.Controls.Add(this._lblPageSubtitle);
            this._headerPanel.Controls.Add(this._lblPageTitle);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Height = 64;
            this._headerPanel.Name = "_headerPanel";

            // _lblPageTitle
            this._lblPageTitle.AutoSize = true;
            this._lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(28, 25, 23);
            this._lblPageTitle.Location = new System.Drawing.Point(28, 6);
            this._lblPageTitle.Name = "_lblPageTitle";
            this._lblPageTitle.Text = "Dashboard";
            this._lblPageTitle.UseMnemonic = false;

            // _lblPageSubtitle
            this._lblPageSubtitle.AutoSize = true;
            this._lblPageSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblPageSubtitle.ForeColor = System.Drawing.Color.FromArgb(87, 83, 78);
            this._lblPageSubtitle.Location = new System.Drawing.Point(30, 41);
            this._lblPageSubtitle.Name = "_lblPageSubtitle";
            this._lblPageSubtitle.Text = "All Branches";
            this._lblPageSubtitle.UseMnemonic = false;

            // _contentPanel
            this._contentPanel.BackColor = System.Drawing.Color.FromArgb(251, 249, 246);
            this._contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._contentPanel.Name = "_contentPanel";
            this._contentPanel.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);

            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(251, 249, 246);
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
            this._userCard.ResumeLayout(false);
            this._brandPanel.ResumeLayout(false);
            this._brandPanel.PerformLayout();
            this._rightContainer.ResumeLayout(false);
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
