namespace Farsight
{
    partial class TenantDetailsDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._headerPanel = new System.Windows.Forms.Panel();
            this._lblHeaderTitle = new System.Windows.Forms.Label();
            this._bodyHost = new System.Windows.Forms.Panel();
            this._infoCard = new System.Windows.Forms.Panel();
            this._capCompanyName = new System.Windows.Forms.Label();
            this._lblCompanyName = new System.Windows.Forms.Label();
            this._capCompanyCode = new System.Windows.Forms.Label();
            this._lblCompanyCode = new System.Windows.Forms.Label();
            this._capCreatedDate = new System.Windows.Forms.Label();
            this._lblCreatedDate = new System.Windows.Forms.Label();
            this._capStatus = new System.Windows.Forms.Label();
            this._lblStatus = new System.Windows.Forms.Label();
            this._sepOwner = new System.Windows.Forms.Label();
            this._capOwnerName = new System.Windows.Forms.Label();
            this._lblOwnerName = new System.Windows.Forms.Label();
            this._capOwnerEmail = new System.Windows.Forms.Label();
            this._lblOwnerEmail = new System.Windows.Forms.Label();
            this._sepSubscription = new System.Windows.Forms.Label();
            this._capPlan = new System.Windows.Forms.Label();
            this._lblPlan = new System.Windows.Forms.Label();
            this._capDatabase = new System.Windows.Forms.Label();
            this._lblDatabase = new System.Windows.Forms.Label();
            this._capServer = new System.Windows.Forms.Label();
            this._lblServer = new System.Windows.Forms.Label();
            this._sepCounts = new System.Windows.Forms.Label();
            this._lblCounts = new System.Windows.Forms.Label();
            this._btnPanel = new System.Windows.Forms.Panel();
            this._btnEdit = new System.Windows.Forms.Button();
            this._btnToggleStatus = new System.Windows.Forms.Button();
            this._btnResetPwd = new System.Windows.Forms.Button();
            this._btnTestDb = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this._headerPanel.SuspendLayout();
            this._bodyHost.SuspendLayout();
            this._infoCard.SuspendLayout();
            this._btnPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._headerPanel.Controls.Add(this._lblHeaderTitle);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Size = new System.Drawing.Size(524, 62);
            this._headerPanel.TabIndex = 0;
            // 
            // _lblHeaderTitle
            // 
            this._lblHeaderTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this._lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this._lblHeaderTitle.Location = new System.Drawing.Point(0, 0);
            this._lblHeaderTitle.Name = "_lblHeaderTitle";
            this._lblHeaderTitle.Size = new System.Drawing.Size(524, 62);
            this._lblHeaderTitle.TabIndex = 0;
            this._lblHeaderTitle.Text = "  Tenant Details";
            this._lblHeaderTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // _bodyHost
            // 
            this._bodyHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._bodyHost.Controls.Add(this._infoCard);
            this._bodyHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyHost.Location = new System.Drawing.Point(0, 62);
            this._bodyHost.Name = "_bodyHost";
            this._bodyHost.Padding = new System.Windows.Forms.Padding(18, 16, 18, 16);
            this._bodyHost.Size = new System.Drawing.Size(524, 371);
            this._bodyHost.TabIndex = 2;
            // 
            // _infoCard
            // 
            this._infoCard.BackColor = System.Drawing.Color.White;
            this._infoCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._infoCard.Controls.Add(this._capCompanyName);
            this._infoCard.Controls.Add(this._lblCompanyName);
            this._infoCard.Controls.Add(this._capCompanyCode);
            this._infoCard.Controls.Add(this._lblCompanyCode);
            this._infoCard.Controls.Add(this._capCreatedDate);
            this._infoCard.Controls.Add(this._lblCreatedDate);
            this._infoCard.Controls.Add(this._capStatus);
            this._infoCard.Controls.Add(this._lblStatus);
            this._infoCard.Controls.Add(this._sepOwner);
            this._infoCard.Controls.Add(this._capOwnerName);
            this._infoCard.Controls.Add(this._lblOwnerName);
            this._infoCard.Controls.Add(this._capOwnerEmail);
            this._infoCard.Controls.Add(this._lblOwnerEmail);
            this._infoCard.Controls.Add(this._sepSubscription);
            this._infoCard.Controls.Add(this._capPlan);
            this._infoCard.Controls.Add(this._lblPlan);
            this._infoCard.Controls.Add(this._capDatabase);
            this._infoCard.Controls.Add(this._lblDatabase);
            this._infoCard.Controls.Add(this._capServer);
            this._infoCard.Controls.Add(this._lblServer);
            this._infoCard.Controls.Add(this._sepCounts);
            this._infoCard.Controls.Add(this._lblCounts);
            this._infoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._infoCard.Location = new System.Drawing.Point(18, 16);
            this._infoCard.Name = "_infoCard";
            this._infoCard.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this._infoCard.Size = new System.Drawing.Size(488, 339);
            this._infoCard.TabIndex = 0;
            // 
            // _capCompanyName
            // 
            this._capCompanyName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capCompanyName.Location = new System.Drawing.Point(20, 16);
            this._capCompanyName.Name = "_capCompanyName";
            this._capCompanyName.Size = new System.Drawing.Size(148, 22);
            this._capCompanyName.TabIndex = 0;
            this._capCompanyName.Text = "Company Name:";
            // 
            // _lblCompanyName
            // 
            this._lblCompanyName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblCompanyName.Location = new System.Drawing.Point(172, 16);
            this._lblCompanyName.Name = "_lblCompanyName";
            this._lblCompanyName.Size = new System.Drawing.Size(290, 22);
            this._lblCompanyName.TabIndex = 1;
            this._lblCompanyName.Text = "—";
            // 
            // _capCompanyCode
            // 
            this._capCompanyCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capCompanyCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capCompanyCode.Location = new System.Drawing.Point(20, 46);
            this._capCompanyCode.Name = "_capCompanyCode";
            this._capCompanyCode.Size = new System.Drawing.Size(148, 22);
            this._capCompanyCode.TabIndex = 2;
            this._capCompanyCode.Text = "Company Code:";
            // 
            // _lblCompanyCode
            // 
            this._lblCompanyCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblCompanyCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblCompanyCode.Location = new System.Drawing.Point(172, 46);
            this._lblCompanyCode.Name = "_lblCompanyCode";
            this._lblCompanyCode.Size = new System.Drawing.Size(290, 22);
            this._lblCompanyCode.TabIndex = 3;
            this._lblCompanyCode.Text = "—";
            // 
            // _capCreatedDate
            // 
            this._capCreatedDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capCreatedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capCreatedDate.Location = new System.Drawing.Point(20, 76);
            this._capCreatedDate.Name = "_capCreatedDate";
            this._capCreatedDate.Size = new System.Drawing.Size(148, 22);
            this._capCreatedDate.TabIndex = 4;
            this._capCreatedDate.Text = "Registered:";
            // 
            // _lblCreatedDate
            // 
            this._lblCreatedDate.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblCreatedDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblCreatedDate.Location = new System.Drawing.Point(172, 76);
            this._lblCreatedDate.Name = "_lblCreatedDate";
            this._lblCreatedDate.Size = new System.Drawing.Size(290, 22);
            this._lblCreatedDate.TabIndex = 5;
            this._lblCreatedDate.Text = "—";
            // 
            // _capStatus
            // 
            this._capStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capStatus.Location = new System.Drawing.Point(20, 106);
            this._capStatus.Name = "_capStatus";
            this._capStatus.Size = new System.Drawing.Size(148, 22);
            this._capStatus.TabIndex = 6;
            this._capStatus.Text = "Status:";
            // 
            // _lblStatus
            // 
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblStatus.Location = new System.Drawing.Point(172, 106);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(290, 22);
            this._lblStatus.TabIndex = 7;
            this._lblStatus.Text = "—";
            // 
            // _sepOwner
            // 
            this._sepOwner.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._sepOwner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._sepOwner.Location = new System.Drawing.Point(20, 140);
            this._sepOwner.Name = "_sepOwner";
            this._sepOwner.Size = new System.Drawing.Size(440, 20);
            this._sepOwner.TabIndex = 8;
            this._sepOwner.Text = "OWNER ACCOUNT";
            // 
            // _capOwnerName
            // 
            this._capOwnerName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capOwnerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capOwnerName.Location = new System.Drawing.Point(20, 164);
            this._capOwnerName.Name = "_capOwnerName";
            this._capOwnerName.Size = new System.Drawing.Size(148, 22);
            this._capOwnerName.TabIndex = 9;
            this._capOwnerName.Text = "Owner Name:";
            // 
            // _lblOwnerName
            // 
            this._lblOwnerName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblOwnerName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblOwnerName.Location = new System.Drawing.Point(172, 164);
            this._lblOwnerName.Name = "_lblOwnerName";
            this._lblOwnerName.Size = new System.Drawing.Size(290, 22);
            this._lblOwnerName.TabIndex = 10;
            this._lblOwnerName.Text = "—";
            // 
            // _capOwnerEmail
            // 
            this._capOwnerEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capOwnerEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capOwnerEmail.Location = new System.Drawing.Point(20, 194);
            this._capOwnerEmail.Name = "_capOwnerEmail";
            this._capOwnerEmail.Size = new System.Drawing.Size(148, 22);
            this._capOwnerEmail.TabIndex = 11;
            this._capOwnerEmail.Text = "Owner Email:";
            // 
            // _lblOwnerEmail
            // 
            this._lblOwnerEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblOwnerEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblOwnerEmail.Location = new System.Drawing.Point(172, 194);
            this._lblOwnerEmail.Name = "_lblOwnerEmail";
            this._lblOwnerEmail.Size = new System.Drawing.Size(290, 22);
            this._lblOwnerEmail.TabIndex = 12;
            this._lblOwnerEmail.Text = "—";
            // 
            // _sepSubscription
            // 
            this._sepSubscription.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._sepSubscription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._sepSubscription.Location = new System.Drawing.Point(20, 228);
            this._sepSubscription.Name = "_sepSubscription";
            this._sepSubscription.Size = new System.Drawing.Size(440, 20);
            this._sepSubscription.TabIndex = 13;
            this._sepSubscription.Text = "SUBSCRIPTION & DATABASE";
            this._sepSubscription.UseMnemonic = false;
            // 
            // _capPlan
            // 
            this._capPlan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capPlan.Location = new System.Drawing.Point(20, 252);
            this._capPlan.Name = "_capPlan";
            this._capPlan.Size = new System.Drawing.Size(148, 22);
            this._capPlan.TabIndex = 14;
            this._capPlan.Text = "Plan:";
            // 
            // _lblPlan
            // 
            this._lblPlan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblPlan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblPlan.Location = new System.Drawing.Point(172, 252);
            this._lblPlan.Name = "_lblPlan";
            this._lblPlan.Size = new System.Drawing.Size(290, 22);
            this._lblPlan.TabIndex = 15;
            this._lblPlan.Text = "—";
            // 
            // _capDatabase
            // 
            this._capDatabase.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capDatabase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capDatabase.Location = new System.Drawing.Point(20, 282);
            this._capDatabase.Name = "_capDatabase";
            this._capDatabase.Size = new System.Drawing.Size(148, 22);
            this._capDatabase.TabIndex = 16;
            this._capDatabase.Text = "Database:";
            // 
            // _lblDatabase
            // 
            this._lblDatabase.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblDatabase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblDatabase.Location = new System.Drawing.Point(172, 282);
            this._lblDatabase.Name = "_lblDatabase";
            this._lblDatabase.Size = new System.Drawing.Size(290, 22);
            this._lblDatabase.TabIndex = 17;
            this._lblDatabase.Text = "—";
            // 
            // _capServer
            // 
            this._capServer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._capServer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._capServer.Location = new System.Drawing.Point(20, 312);
            this._capServer.Name = "_capServer";
            this._capServer.Size = new System.Drawing.Size(148, 22);
            this._capServer.TabIndex = 18;
            this._capServer.Text = "Server:";
            // 
            // _lblServer
            // 
            this._lblServer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblServer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblServer.Location = new System.Drawing.Point(172, 312);
            this._lblServer.Name = "_lblServer";
            this._lblServer.Size = new System.Drawing.Size(290, 22);
            this._lblServer.TabIndex = 19;
            this._lblServer.Text = "—";
            // 
            // _sepCounts
            // 
            this._sepCounts.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._sepCounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._sepCounts.Location = new System.Drawing.Point(20, 346);
            this._sepCounts.Name = "_sepCounts";
            this._sepCounts.Size = new System.Drawing.Size(440, 20);
            this._sepCounts.TabIndex = 20;
            this._sepCounts.Text = "TENANT RECORD COUNTS";
            // 
            // _lblCounts
            // 
            this._lblCounts.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblCounts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblCounts.Location = new System.Drawing.Point(20, 370);
            this._lblCounts.Name = "_lblCounts";
            this._lblCounts.Size = new System.Drawing.Size(440, 24);
            this._lblCounts.TabIndex = 21;
            this._lblCounts.Text = "Customers: —    Products: —    Orders: —";
            // 
            // _btnPanel
            // 
            this._btnPanel.BackColor = System.Drawing.Color.White;
            this._btnPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._btnPanel.Controls.Add(this._btnEdit);
            this._btnPanel.Controls.Add(this._btnToggleStatus);
            this._btnPanel.Controls.Add(this._btnResetPwd);
            this._btnPanel.Controls.Add(this._btnTestDb);
            this._btnPanel.Controls.Add(this._btnClose);
            this._btnPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._btnPanel.Location = new System.Drawing.Point(0, 433);
            this._btnPanel.Name = "_btnPanel";
            this._btnPanel.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this._btnPanel.Size = new System.Drawing.Size(524, 108);
            this._btnPanel.TabIndex = 1;
            // 
            // _btnEdit
            // 
            this._btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnEdit.FlatAppearance.BorderSize = 0;
            this._btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnEdit.ForeColor = System.Drawing.Color.White;
            this._btnEdit.Location = new System.Drawing.Point(18, 12);
            this._btnEdit.Name = "_btnEdit";
            this._btnEdit.Size = new System.Drawing.Size(118, 36);
            this._btnEdit.TabIndex = 0;
            this._btnEdit.Text = "Edit";
            this._btnEdit.UseVisualStyleBackColor = false;
            // 
            // _btnToggleStatus
            // 
            this._btnToggleStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._btnToggleStatus.FlatAppearance.BorderSize = 0;
            this._btnToggleStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnToggleStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnToggleStatus.ForeColor = System.Drawing.Color.White;
            this._btnToggleStatus.Location = new System.Drawing.Point(146, 12);
            this._btnToggleStatus.Name = "_btnToggleStatus";
            this._btnToggleStatus.Size = new System.Drawing.Size(124, 36);
            this._btnToggleStatus.TabIndex = 1;
            this._btnToggleStatus.Text = "Archive";
            this._btnToggleStatus.UseVisualStyleBackColor = false;
            // 
            // _btnResetPwd
            // 
            this._btnResetPwd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnResetPwd.FlatAppearance.BorderSize = 0;
            this._btnResetPwd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnResetPwd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnResetPwd.ForeColor = System.Drawing.Color.White;
            this._btnResetPwd.Location = new System.Drawing.Point(280, 12);
            this._btnResetPwd.Name = "_btnResetPwd";
            this._btnResetPwd.Size = new System.Drawing.Size(140, 36);
            this._btnResetPwd.TabIndex = 2;
            this._btnResetPwd.Text = "Reset Password";
            this._btnResetPwd.UseVisualStyleBackColor = false;
            // 
            // _btnTestDb
            // 
            this._btnTestDb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._btnTestDb.FlatAppearance.BorderSize = 0;
            this._btnTestDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTestDb.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnTestDb.ForeColor = System.Drawing.Color.White;
            this._btnTestDb.Location = new System.Drawing.Point(18, 56);
            this._btnTestDb.Name = "_btnTestDb";
            this._btnTestDb.Size = new System.Drawing.Size(168, 36);
            this._btnTestDb.TabIndex = 3;
            this._btnTestDb.Text = "Test DB Connection";
            this._btnTestDb.UseVisualStyleBackColor = false;
            // 
            // _btnClose
            // 
            this._btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnClose.Location = new System.Drawing.Point(406, 56);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(100, 36);
            this._btnClose.TabIndex = 4;
            this._btnClose.Text = "Close";
            this._btnClose.UseVisualStyleBackColor = false;
            // 
            // TenantDetailsDialog
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(524, 580);
            this.Controls.Add(this._bodyHost);
            this.Controls.Add(this._btnPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TenantDetailsDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tenant Details";
            this._headerPanel.ResumeLayout(false);
            this._bodyHost.ResumeLayout(false);
            this._infoCard.ResumeLayout(false);
            this._btnPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblHeaderTitle;
        private System.Windows.Forms.Panel _bodyHost;
        private System.Windows.Forms.Panel _infoCard;
        private System.Windows.Forms.Label _capCompanyName;
        private System.Windows.Forms.Label _lblCompanyName;
        private System.Windows.Forms.Label _capCompanyCode;
        private System.Windows.Forms.Label _lblCompanyCode;
        private System.Windows.Forms.Label _capCreatedDate;
        private System.Windows.Forms.Label _lblCreatedDate;
        private System.Windows.Forms.Label _capStatus;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.Label _sepOwner;
        private System.Windows.Forms.Label _capOwnerName;
        private System.Windows.Forms.Label _lblOwnerName;
        private System.Windows.Forms.Label _capOwnerEmail;
        private System.Windows.Forms.Label _lblOwnerEmail;
        private System.Windows.Forms.Label _sepSubscription;
        private System.Windows.Forms.Label _capPlan;
        private System.Windows.Forms.Label _lblPlan;
        private System.Windows.Forms.Label _capDatabase;
        private System.Windows.Forms.Label _lblDatabase;
        private System.Windows.Forms.Label _capServer;
        private System.Windows.Forms.Label _lblServer;
        private System.Windows.Forms.Label _sepCounts;
        private System.Windows.Forms.Label _lblCounts;
        private System.Windows.Forms.Panel _btnPanel;
        private System.Windows.Forms.Button _btnEdit;
        private System.Windows.Forms.Button _btnToggleStatus;
        private System.Windows.Forms.Button _btnResetPwd;
        private System.Windows.Forms.Button _btnTestDb;
        private System.Windows.Forms.Button _btnClose;
    }
}
