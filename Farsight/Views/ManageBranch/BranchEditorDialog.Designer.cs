namespace Farsight
{
    partial class BranchEditorDialog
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
            this._lblCategory = new System.Windows.Forms.Label();
            this._lblTitle = new System.Windows.Forms.Label();
            this._lblSubtitle = new System.Windows.Forms.Label();
            this._footerPanel = new System.Windows.Forms.Panel();
            this._footerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._scrollHost = new System.Windows.Forms.Panel();
            this._formPanel = new System.Windows.Forms.Panel();
            this._lblFormError = new System.Windows.Forms.Label();
            this._lblSec1 = new System.Windows.Forms.Label();
            this._div1 = new System.Windows.Forms.Panel();
            this._lblName = new System.Windows.Forms.Label();
            this._boxName = new System.Windows.Forms.Panel();
            this._txtName = new System.Windows.Forms.TextBox();
            this._errName = new System.Windows.Forms.Label();
            this._lblStatus = new System.Windows.Forms.Label();
            this._statusFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnStatusActive = new System.Windows.Forms.Button();
            this._btnStatusArchived = new System.Windows.Forms.Button();
            this._lblSec2 = new System.Windows.Forms.Label();
            this._div2 = new System.Windows.Forms.Panel();
            this._lblAddress = new System.Windows.Forms.Label();
            this._boxAddress = new System.Windows.Forms.Panel();
            this._txtAddress = new System.Windows.Forms.TextBox();
            this._lblCity = new System.Windows.Forms.Label();
            this._boxCity = new System.Windows.Forms.Panel();
            this._txtCity = new System.Windows.Forms.TextBox();
            this._lblContact = new System.Windows.Forms.Label();
            this._boxContact = new System.Windows.Forms.Panel();
            this._txtContact = new System.Windows.Forms.TextBox();
            this._lblEmail = new System.Windows.Forms.Label();
            this._boxEmail = new System.Windows.Forms.Panel();
            this._txtEmail = new System.Windows.Forms.TextBox();
            this._errEmail = new System.Windows.Forms.Label();
            this._lblSec3 = new System.Windows.Forms.Label();
            this._div3 = new System.Windows.Forms.Panel();
            this._lblManager = new System.Windows.Forms.Label();
            this._boxManager = new System.Windows.Forms.Panel();
            this._cboManager = new System.Windows.Forms.ComboBox();
            this._lblOpenTime = new System.Windows.Forms.Label();
            this._dtpOpen = new System.Windows.Forms.DateTimePicker();
            this._lblCloseTime = new System.Windows.Forms.Label();
            this._dtpClose = new System.Windows.Forms.DateTimePicker();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._scrollHost.SuspendLayout();
            this._formPanel.SuspendLayout();
            this._boxName.SuspendLayout();
            this._statusFlow.SuspendLayout();
            this._boxAddress.SuspendLayout();
            this._boxCity.SuspendLayout();
            this._boxContact.SuspendLayout();
            this._boxEmail.SuspendLayout();
            this._boxManager.SuspendLayout();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._headerPanel.Controls.Add(this._lblSubtitle);
            this._headerPanel.Controls.Add(this._lblTitle);
            this._headerPanel.Controls.Add(this._lblCategory);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Size = new System.Drawing.Size(560, 80);
            this._headerPanel.TabIndex = 0;
            // 
            // _lblCategory
            // 
            this._lblCategory.AutoSize = true;
            this._lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this._lblCategory.Location = new System.Drawing.Point(24, 12);
            this._lblCategory.Name = "_lblCategory";
            this._lblCategory.Size = new System.Drawing.Size(52, 13);
            this._lblCategory.TabIndex = 0;
            this._lblCategory.Text = "BRANCH";
            this._lblCategory.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(22, 26);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(112, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Edit Branch";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(186, 15);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Register or update store location";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 616);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(560, 64);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.White;
            this._footerFlow.Controls.Add(this._btnSave);
            this._footerFlow.Controls.Add(this._btnCancel);
            this._footerFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._footerFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._footerFlow.Location = new System.Drawing.Point(0, 0);
            this._footerFlow.Name = "_footerFlow";
            this._footerFlow.Padding = new System.Windows.Forms.Padding(24, 14, 24, 12);
            this._footerFlow.Size = new System.Drawing.Size(560, 64);
            this._footerFlow.TabIndex = 0;
            this._footerFlow.WrapContents = false;
            // 
            // _btnSave
            // 
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(426, 14);
            this._btnSave.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(110, 36);
            this._btnSave.TabIndex = 0;
            this._btnSave.Text = "Save";
            this._btnSave.UseMnemonic = false;
            this._btnSave.UseVisualStyleBackColor = false;
            // 
            // _btnCancel
            // 
            this._btnCancel.BackColor = System.Drawing.Color.White;
            this._btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnCancel.Location = new System.Drawing.Point(322, 14);
            this._btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(94, 36);
            this._btnCancel.TabIndex = 1;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _scrollHost
            // 
            this._scrollHost.AutoScroll = true;
            this._scrollHost.BackColor = System.Drawing.Color.White;
            this._scrollHost.Controls.Add(this._formPanel);
            this._scrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scrollHost.Location = new System.Drawing.Point(0, 80);
            this._scrollHost.Name = "_scrollHost";
            this._scrollHost.Size = new System.Drawing.Size(560, 536);
            this._scrollHost.TabIndex = 1;
            // 
            // _formPanel
            // 
            this._formPanel.BackColor = System.Drawing.Color.White;
            this._formPanel.Controls.Add(this._lblFormError);
            this._formPanel.Controls.Add(this._lblSec1);
            this._formPanel.Controls.Add(this._div1);
            this._formPanel.Controls.Add(this._lblName);
            this._formPanel.Controls.Add(this._boxName);
            this._formPanel.Controls.Add(this._errName);
            this._formPanel.Controls.Add(this._lblStatus);
            this._formPanel.Controls.Add(this._statusFlow);
            this._formPanel.Controls.Add(this._lblSec2);
            this._formPanel.Controls.Add(this._div2);
            this._formPanel.Controls.Add(this._lblAddress);
            this._formPanel.Controls.Add(this._boxAddress);
            this._formPanel.Controls.Add(this._lblCity);
            this._formPanel.Controls.Add(this._boxCity);
            this._formPanel.Controls.Add(this._lblContact);
            this._formPanel.Controls.Add(this._boxContact);
            this._formPanel.Controls.Add(this._lblEmail);
            this._formPanel.Controls.Add(this._boxEmail);
            this._formPanel.Controls.Add(this._errEmail);
            this._formPanel.Controls.Add(this._lblSec3);
            this._formPanel.Controls.Add(this._div3);
            this._formPanel.Controls.Add(this._lblManager);
            this._formPanel.Controls.Add(this._boxManager);
            this._formPanel.Controls.Add(this._lblOpenTime);
            this._formPanel.Controls.Add(this._dtpOpen);
            this._formPanel.Controls.Add(this._lblCloseTime);
            this._formPanel.Controls.Add(this._dtpClose);
            this._formPanel.Location = new System.Drawing.Point(0, 0);
            this._formPanel.Name = "_formPanel";
            this._formPanel.Size = new System.Drawing.Size(536, 656);
            this._formPanel.TabIndex = 0;
            // 
            // _lblFormError
            // 
            this._lblFormError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblFormError.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblFormError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblFormError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this._lblFormError.Location = new System.Drawing.Point(24, 12);
            this._lblFormError.Name = "_lblFormError";
            this._lblFormError.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this._lblFormError.Size = new System.Drawing.Size(488, 34);
            this._lblFormError.TabIndex = 0;
            this._lblFormError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblFormError.UseMnemonic = false;
            this._lblFormError.Visible = false;
            // 
            // _lblSec1
            // 
            this._lblSec1.AutoSize = true;
            this._lblSec1.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblSec1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._lblSec1.Location = new System.Drawing.Point(24, 18);
            this._lblSec1.Name = "_lblSec1";
            this._lblSec1.Size = new System.Drawing.Size(68, 13);
            this._lblSec1.TabIndex = 1;
            this._lblSec1.Text = "BASIC INFO";
            this._lblSec1.UseMnemonic = false;
            // 
            // _div1
            // 
            this._div1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this._div1.Location = new System.Drawing.Point(24, 36);
            this._div1.Name = "_div1";
            this._div1.Size = new System.Drawing.Size(488, 1);
            this._div1.TabIndex = 2;
            // 
            // _lblName
            // 
            this._lblName.AutoSize = true;
            this._lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblName.Location = new System.Drawing.Point(24, 48);
            this._lblName.Name = "_lblName";
            this._lblName.Size = new System.Drawing.Size(96, 15);
            this._lblName.TabIndex = 3;
            this._lblName.Text = "Branch Name *";
            this._lblName.UseMnemonic = false;
            // 
            // _boxName
            // 
            this._boxName.BackColor = System.Drawing.Color.White;
            this._boxName.Controls.Add(this._txtName);
            this._boxName.Location = new System.Drawing.Point(24, 68);
            this._boxName.Name = "_boxName";
            this._boxName.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxName.Size = new System.Drawing.Size(488, 40);
            this._boxName.TabIndex = 4;
            // 
            // _txtName
            // 
            this._txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtName.Location = new System.Drawing.Point(12, 9);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(464, 18);
            this._txtName.TabIndex = 0;
            // 
            // _errName
            // 
            this._errName.AutoSize = true;
            this._errName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errName.Location = new System.Drawing.Point(24, 110);
            this._errName.Name = "_errName";
            this._errName.Size = new System.Drawing.Size(0, 13);
            this._errName.TabIndex = 5;
            this._errName.Visible = false;
            // 
            // _lblStatus
            // 
            this._lblStatus.AutoSize = true;
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblStatus.Location = new System.Drawing.Point(24, 130);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(44, 15);
            this._lblStatus.TabIndex = 6;
            this._lblStatus.Text = "Status";
            this._lblStatus.UseMnemonic = false;
            // 
            // _statusFlow
            // 
            this._statusFlow.BackColor = System.Drawing.Color.White;
            this._statusFlow.Controls.Add(this._btnStatusActive);
            this._statusFlow.Controls.Add(this._btnStatusArchived);
            this._statusFlow.Location = new System.Drawing.Point(24, 150);
            this._statusFlow.Name = "_statusFlow";
            this._statusFlow.Size = new System.Drawing.Size(236, 40);
            this._statusFlow.TabIndex = 7;
            this._statusFlow.WrapContents = false;
            // 
            // _btnStatusActive
            // 
            this._btnStatusActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnStatusActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnStatusActive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnStatusActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnStatusActive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnStatusActive.ForeColor = System.Drawing.Color.White;
            this._btnStatusActive.Location = new System.Drawing.Point(0, 0);
            this._btnStatusActive.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._btnStatusActive.Name = "_btnStatusActive";
            this._btnStatusActive.Size = new System.Drawing.Size(110, 40);
            this._btnStatusActive.TabIndex = 0;
            this._btnStatusActive.Text = "Active";
            this._btnStatusActive.UseMnemonic = false;
            this._btnStatusActive.UseVisualStyleBackColor = false;
            // 
            // _btnStatusArchived
            // 
            this._btnStatusArchived.BackColor = System.Drawing.Color.White;
            this._btnStatusArchived.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnStatusArchived.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnStatusArchived.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnStatusArchived.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnStatusArchived.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._btnStatusArchived.Location = new System.Drawing.Point(118, 0);
            this._btnStatusArchived.Margin = new System.Windows.Forms.Padding(0);
            this._btnStatusArchived.Name = "_btnStatusArchived";
            this._btnStatusArchived.Size = new System.Drawing.Size(110, 40);
            this._btnStatusArchived.TabIndex = 1;
            this._btnStatusArchived.Text = "Archived";
            this._btnStatusArchived.UseMnemonic = false;
            this._btnStatusArchived.UseVisualStyleBackColor = false;
            // 
            // _lblSec2
            // 
            this._lblSec2.AutoSize = true;
            this._lblSec2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblSec2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._lblSec2.Location = new System.Drawing.Point(24, 218);
            this._lblSec2.Name = "_lblSec2";
            this._lblSec2.Size = new System.Drawing.Size(134, 13);
            this._lblSec2.TabIndex = 11;
            this._lblSec2.Text = "LOCATION AND CONTACT";
            this._lblSec2.UseMnemonic = false;
            // 
            // _div2
            // 
            this._div2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this._div2.Location = new System.Drawing.Point(24, 236);
            this._div2.Name = "_div2";
            this._div2.Size = new System.Drawing.Size(488, 1);
            this._div2.TabIndex = 12;
            // 
            // _lblAddress
            // 
            this._lblAddress.AutoSize = true;
            this._lblAddress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblAddress.Location = new System.Drawing.Point(24, 248);
            this._lblAddress.Name = "_lblAddress";
            this._lblAddress.Size = new System.Drawing.Size(55, 15);
            this._lblAddress.TabIndex = 13;
            this._lblAddress.Text = "Address";
            this._lblAddress.UseMnemonic = false;
            // 
            // _boxAddress
            // 
            this._boxAddress.BackColor = System.Drawing.Color.White;
            this._boxAddress.Controls.Add(this._txtAddress);
            this._boxAddress.Location = new System.Drawing.Point(24, 268);
            this._boxAddress.Name = "_boxAddress";
            this._boxAddress.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxAddress.Size = new System.Drawing.Size(488, 40);
            this._boxAddress.TabIndex = 14;
            // 
            // _txtAddress
            // 
            this._txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtAddress.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtAddress.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtAddress.Location = new System.Drawing.Point(12, 9);
            this._txtAddress.Name = "_txtAddress";
            this._txtAddress.Size = new System.Drawing.Size(464, 18);
            this._txtAddress.TabIndex = 0;
            // 
            // _lblCity
            // 
            this._lblCity.AutoSize = true;
            this._lblCity.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblCity.Location = new System.Drawing.Point(24, 320);
            this._lblCity.Name = "_lblCity";
            this._lblCity.Size = new System.Drawing.Size(30, 15);
            this._lblCity.TabIndex = 15;
            this._lblCity.Text = "City";
            this._lblCity.UseMnemonic = false;
            // 
            // _boxCity
            // 
            this._boxCity.BackColor = System.Drawing.Color.White;
            this._boxCity.Controls.Add(this._txtCity);
            this._boxCity.Location = new System.Drawing.Point(24, 340);
            this._boxCity.Name = "_boxCity";
            this._boxCity.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxCity.Size = new System.Drawing.Size(236, 40);
            this._boxCity.TabIndex = 16;
            // 
            // _txtCity
            // 
            this._txtCity.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtCity.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtCity.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtCity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtCity.Location = new System.Drawing.Point(12, 9);
            this._txtCity.Name = "_txtCity";
            this._txtCity.Size = new System.Drawing.Size(212, 18);
            this._txtCity.TabIndex = 0;
            // 
            // _lblContact
            // 
            this._lblContact.AutoSize = true;
            this._lblContact.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblContact.Location = new System.Drawing.Point(276, 320);
            this._lblContact.Name = "_lblContact";
            this._lblContact.Size = new System.Drawing.Size(104, 15);
            this._lblContact.TabIndex = 17;
            this._lblContact.Text = "Contact Number";
            this._lblContact.UseMnemonic = false;
            // 
            // _boxContact
            // 
            this._boxContact.BackColor = System.Drawing.Color.White;
            this._boxContact.Controls.Add(this._txtContact);
            this._boxContact.Location = new System.Drawing.Point(276, 340);
            this._boxContact.Name = "_boxContact";
            this._boxContact.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxContact.Size = new System.Drawing.Size(236, 40);
            this._boxContact.TabIndex = 18;
            // 
            // _txtContact
            // 
            this._txtContact.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtContact.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtContact.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtContact.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtContact.Location = new System.Drawing.Point(12, 9);
            this._txtContact.Name = "_txtContact";
            this._txtContact.Size = new System.Drawing.Size(212, 18);
            this._txtContact.TabIndex = 0;
            // 
            // _lblEmail
            // 
            this._lblEmail.AutoSize = true;
            this._lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblEmail.Location = new System.Drawing.Point(24, 392);
            this._lblEmail.Name = "_lblEmail";
            this._lblEmail.Size = new System.Drawing.Size(102, 15);
            this._lblEmail.TabIndex = 19;
            this._lblEmail.Text = "Email (optional)";
            this._lblEmail.UseMnemonic = false;
            // 
            // _boxEmail
            // 
            this._boxEmail.BackColor = System.Drawing.Color.White;
            this._boxEmail.Controls.Add(this._txtEmail);
            this._boxEmail.Location = new System.Drawing.Point(24, 412);
            this._boxEmail.Name = "_boxEmail";
            this._boxEmail.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxEmail.Size = new System.Drawing.Size(488, 40);
            this._boxEmail.TabIndex = 20;
            // 
            // _txtEmail
            // 
            this._txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtEmail.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtEmail.Location = new System.Drawing.Point(12, 9);
            this._txtEmail.Name = "_txtEmail";
            this._txtEmail.Size = new System.Drawing.Size(464, 18);
            this._txtEmail.TabIndex = 0;
            // 
            // _errEmail
            // 
            this._errEmail.AutoSize = true;
            this._errEmail.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errEmail.Location = new System.Drawing.Point(24, 454);
            this._errEmail.Name = "_errEmail";
            this._errEmail.Size = new System.Drawing.Size(0, 13);
            this._errEmail.TabIndex = 21;
            this._errEmail.Visible = false;
            // 
            // _lblSec3
            // 
            this._lblSec3.AutoSize = true;
            this._lblSec3.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblSec3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._lblSec3.Location = new System.Drawing.Point(24, 480);
            this._lblSec3.Name = "_lblSec3";
            this._lblSec3.Size = new System.Drawing.Size(74, 13);
            this._lblSec3.TabIndex = 22;
            this._lblSec3.Text = "OPERATIONS";
            this._lblSec3.UseMnemonic = false;
            // 
            // _div3
            // 
            this._div3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this._div3.Location = new System.Drawing.Point(24, 498);
            this._div3.Name = "_div3";
            this._div3.Size = new System.Drawing.Size(488, 1);
            this._div3.TabIndex = 23;
            // 
            // _lblManager
            // 
            this._lblManager.AutoSize = true;
            this._lblManager.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblManager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblManager.Location = new System.Drawing.Point(24, 510);
            this._lblManager.Name = "_lblManager";
            this._lblManager.Size = new System.Drawing.Size(102, 15);
            this._lblManager.TabIndex = 24;
            this._lblManager.Text = "Branch Manager";
            this._lblManager.UseMnemonic = false;
            // 
            // _boxManager
            // 
            this._boxManager.BackColor = System.Drawing.Color.White;
            this._boxManager.Controls.Add(this._cboManager);
            this._boxManager.Location = new System.Drawing.Point(24, 530);
            this._boxManager.Name = "_boxManager";
            this._boxManager.Padding = new System.Windows.Forms.Padding(10, 7, 10, 6);
            this._boxManager.Size = new System.Drawing.Size(488, 40);
            this._boxManager.TabIndex = 25;
            // 
            // _cboManager
            // 
            this._cboManager.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboManager.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboManager.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboManager.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._cboManager.FormattingEnabled = true;
            this._cboManager.Location = new System.Drawing.Point(10, 7);
            this._cboManager.Name = "_cboManager";
            this._cboManager.Size = new System.Drawing.Size(468, 25);
            this._cboManager.TabIndex = 0;
            // 
            // _lblOpenTime
            // 
            this._lblOpenTime.AutoSize = true;
            this._lblOpenTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblOpenTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblOpenTime.Location = new System.Drawing.Point(24, 582);
            this._lblOpenTime.Name = "_lblOpenTime";
            this._lblOpenTime.Size = new System.Drawing.Size(88, 15);
            this._lblOpenTime.TabIndex = 26;
            this._lblOpenTime.Text = "Opening Time";
            this._lblOpenTime.UseMnemonic = false;
            // 
            // _dtpOpen
            // 
            this._dtpOpen.CustomFormat = "HH:mm";
            this._dtpOpen.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._dtpOpen.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpOpen.Location = new System.Drawing.Point(24, 602);
            this._dtpOpen.Name = "_dtpOpen";
            this._dtpOpen.ShowUpDown = true;
            this._dtpOpen.Size = new System.Drawing.Size(236, 25);
            this._dtpOpen.TabIndex = 27;
            // 
            // _lblCloseTime
            // 
            this._lblCloseTime.AutoSize = true;
            this._lblCloseTime.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblCloseTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblCloseTime.Location = new System.Drawing.Point(276, 582);
            this._lblCloseTime.Name = "_lblCloseTime";
            this._lblCloseTime.Size = new System.Drawing.Size(82, 15);
            this._lblCloseTime.TabIndex = 28;
            this._lblCloseTime.Text = "Closing Time";
            this._lblCloseTime.UseMnemonic = false;
            // 
            // _dtpClose
            // 
            this._dtpClose.CustomFormat = "HH:mm";
            this._dtpClose.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._dtpClose.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this._dtpClose.Location = new System.Drawing.Point(276, 602);
            this._dtpClose.Name = "_dtpClose";
            this._dtpClose.ShowUpDown = true;
            this._dtpClose.Size = new System.Drawing.Size(236, 25);
            this._dtpClose.TabIndex = 29;
            // 
            // BranchEditorDialog
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 680);
            this.Controls.Add(this._scrollHost);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BranchEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Branch";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._scrollHost.ResumeLayout(false);
            this._formPanel.ResumeLayout(false);
            this._formPanel.PerformLayout();
            this._boxName.ResumeLayout(false);
            this._boxName.PerformLayout();
            this._statusFlow.ResumeLayout(false);
            this._boxAddress.ResumeLayout(false);
            this._boxAddress.PerformLayout();
            this._boxCity.ResumeLayout(false);
            this._boxCity.PerformLayout();
            this._boxContact.ResumeLayout(false);
            this._boxContact.PerformLayout();
            this._boxEmail.ResumeLayout(false);
            this._boxEmail.PerformLayout();
            this._boxManager.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblCategory;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.FlowLayoutPanel _footerFlow;
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Panel _scrollHost;
        private System.Windows.Forms.Panel _formPanel;
        private System.Windows.Forms.Label _lblFormError;
        private System.Windows.Forms.Label _lblSec1;
        private System.Windows.Forms.Panel _div1;
        private System.Windows.Forms.Label _lblName;
        private System.Windows.Forms.Panel _boxName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _errName;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.FlowLayoutPanel _statusFlow;
        private System.Windows.Forms.Button _btnStatusActive;
        private System.Windows.Forms.Button _btnStatusArchived;
        private System.Windows.Forms.Label _lblSec2;
        private System.Windows.Forms.Panel _div2;
        private System.Windows.Forms.Label _lblAddress;
        private System.Windows.Forms.Panel _boxAddress;
        private System.Windows.Forms.TextBox _txtAddress;
        private System.Windows.Forms.Label _lblCity;
        private System.Windows.Forms.Panel _boxCity;
        private System.Windows.Forms.TextBox _txtCity;
        private System.Windows.Forms.Label _lblContact;
        private System.Windows.Forms.Panel _boxContact;
        private System.Windows.Forms.TextBox _txtContact;
        private System.Windows.Forms.Label _lblEmail;
        private System.Windows.Forms.Panel _boxEmail;
        private System.Windows.Forms.TextBox _txtEmail;
        private System.Windows.Forms.Label _errEmail;
        private System.Windows.Forms.Label _lblSec3;
        private System.Windows.Forms.Panel _div3;
        private System.Windows.Forms.Label _lblManager;
        private System.Windows.Forms.Panel _boxManager;
        private System.Windows.Forms.ComboBox _cboManager;
        private System.Windows.Forms.Label _lblOpenTime;
        private System.Windows.Forms.DateTimePicker _dtpOpen;
        private System.Windows.Forms.Label _lblCloseTime;
        private System.Windows.Forms.DateTimePicker _dtpClose;
    }
}
