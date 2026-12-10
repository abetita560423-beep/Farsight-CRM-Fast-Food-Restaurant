namespace Farsight
{
    partial class ProductEditorDialog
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
            this._bodyPanel = new System.Windows.Forms.Panel();
            this._lblFormError = new System.Windows.Forms.Label();
            this._lblName = new System.Windows.Forms.Label();
            this._boxName = new System.Windows.Forms.Panel();
            this._txtName = new System.Windows.Forms.TextBox();
            this._errName = new System.Windows.Forms.Label();
            this._lblCategoryField = new System.Windows.Forms.Label();
            this._boxCategory = new System.Windows.Forms.Panel();
            this._cboCategory = new System.Windows.Forms.ComboBox();
            this._lblPrice = new System.Windows.Forms.Label();
            this._boxPrice = new System.Windows.Forms.Panel();
            this._lblPesoPrefix = new System.Windows.Forms.Label();
            this._txtPrice = new System.Windows.Forms.TextBox();
            this._errPrice = new System.Windows.Forms.Label();
            this._lblStatus = new System.Windows.Forms.Label();
            this._statusFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnStatusActive = new System.Windows.Forms.Button();
            this._btnStatusArchived = new System.Windows.Forms.Button();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._bodyPanel.SuspendLayout();
            this._boxName.SuspendLayout();
            this._boxCategory.SuspendLayout();
            this._boxPrice.SuspendLayout();
            this._statusFlow.SuspendLayout();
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
            this._headerPanel.Size = new System.Drawing.Size(480, 80);
            this._headerPanel.TabIndex = 0;
            // 
            // _lblCategory
            // 
            this._lblCategory.AutoSize = true;
            this._lblCategory.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this._lblCategory.Location = new System.Drawing.Point(24, 12);
            this._lblCategory.Name = "_lblCategory";
            this._lblCategory.Size = new System.Drawing.Size(42, 13);
            this._lblCategory.TabIndex = 0;
            this._lblCategory.Text = "MENU";
            this._lblCategory.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(22, 26);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(172, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Add Menu Product";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(184, 15);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Add a new food or beverage item";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 358);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(480, 62);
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
            this._footerFlow.Padding = new System.Windows.Forms.Padding(24, 13, 24, 11);
            this._footerFlow.Size = new System.Drawing.Size(480, 62);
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
            this._btnSave.Location = new System.Drawing.Point(346, 13);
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
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnCancel.Location = new System.Drawing.Point(242, 13);
            this._btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(94, 36);
            this._btnCancel.TabIndex = 1;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _bodyPanel
            // 
            this._bodyPanel.BackColor = System.Drawing.Color.White;
            this._bodyPanel.Controls.Add(this._lblFormError);
            this._bodyPanel.Controls.Add(this._lblName);
            this._bodyPanel.Controls.Add(this._boxName);
            this._bodyPanel.Controls.Add(this._errName);
            this._bodyPanel.Controls.Add(this._lblCategoryField);
            this._bodyPanel.Controls.Add(this._boxCategory);
            this._bodyPanel.Controls.Add(this._lblPrice);
            this._bodyPanel.Controls.Add(this._boxPrice);
            this._bodyPanel.Controls.Add(this._errPrice);
            this._bodyPanel.Controls.Add(this._lblStatus);
            this._bodyPanel.Controls.Add(this._statusFlow);
            this._bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyPanel.Location = new System.Drawing.Point(0, 80);
            this._bodyPanel.Name = "_bodyPanel";
            this._bodyPanel.Size = new System.Drawing.Size(480, 278);
            this._bodyPanel.TabIndex = 1;
            // 
            // _lblFormError
            // 
            this._lblFormError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblFormError.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblFormError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblFormError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this._lblFormError.Location = new System.Drawing.Point(24, 10);
            this._lblFormError.Name = "_lblFormError";
            this._lblFormError.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this._lblFormError.Size = new System.Drawing.Size(432, 30);
            this._lblFormError.TabIndex = 0;
            this._lblFormError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblFormError.UseMnemonic = false;
            this._lblFormError.Visible = false;
            // 
            // _lblName
            // 
            this._lblName.AutoSize = true;
            this._lblName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblName.Location = new System.Drawing.Point(24, 20);
            this._lblName.Name = "_lblName";
            this._lblName.Size = new System.Drawing.Size(96, 15);
            this._lblName.TabIndex = 1;
            this._lblName.Text = "Product Name *";
            this._lblName.UseMnemonic = false;
            // 
            // _boxName
            // 
            this._boxName.BackColor = System.Drawing.Color.White;
            this._boxName.Controls.Add(this._txtName);
            this._boxName.Location = new System.Drawing.Point(24, 40);
            this._boxName.Name = "_boxName";
            this._boxName.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxName.Size = new System.Drawing.Size(432, 40);
            this._boxName.TabIndex = 2;
            // 
            // _txtName
            // 
            this._txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtName.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtName.Location = new System.Drawing.Point(12, 9);
            this._txtName.MaxLength = 150;
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(408, 18);
            this._txtName.TabIndex = 0;
            // 
            // _errName
            // 
            this._errName.AutoSize = true;
            this._errName.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errName.Location = new System.Drawing.Point(24, 83);
            this._errName.Name = "_errName";
            this._errName.Size = new System.Drawing.Size(0, 13);
            this._errName.TabIndex = 3;
            this._errName.UseMnemonic = false;
            this._errName.Visible = false;
            // 
            // _lblCategoryField
            // 
            this._lblCategoryField.AutoSize = true;
            this._lblCategoryField.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblCategoryField.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblCategoryField.Location = new System.Drawing.Point(24, 106);
            this._lblCategoryField.Name = "_lblCategoryField";
            this._lblCategoryField.Size = new System.Drawing.Size(60, 15);
            this._lblCategoryField.TabIndex = 4;
            this._lblCategoryField.Text = "Category *";
            this._lblCategoryField.UseMnemonic = false;
            // 
            // _boxCategory
            // 
            this._boxCategory.BackColor = System.Drawing.Color.White;
            this._boxCategory.Controls.Add(this._cboCategory);
            this._boxCategory.Location = new System.Drawing.Point(24, 126);
            this._boxCategory.Name = "_boxCategory";
            this._boxCategory.Padding = new System.Windows.Forms.Padding(10, 7, 10, 6);
            this._boxCategory.Size = new System.Drawing.Size(432, 40);
            this._boxCategory.TabIndex = 5;
            // 
            // _cboCategory
            // 
            this._cboCategory.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboCategory.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._cboCategory.FormattingEnabled = true;
            this._cboCategory.Location = new System.Drawing.Point(10, 7);
            this._cboCategory.Name = "_cboCategory";
            this._cboCategory.Size = new System.Drawing.Size(412, 25);
            this._cboCategory.TabIndex = 0;
            // 
            // _lblPrice
            // 
            this._lblPrice.AutoSize = true;
            this._lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblPrice.Location = new System.Drawing.Point(24, 180);
            this._lblPrice.Name = "_lblPrice";
            this._lblPrice.Size = new System.Drawing.Size(74, 15);
            this._lblPrice.TabIndex = 6;
            this._lblPrice.Text = "Unit Price *";
            this._lblPrice.UseMnemonic = false;
            // 
            // _boxPrice
            // 
            this._boxPrice.BackColor = System.Drawing.Color.White;
            this._boxPrice.Controls.Add(this._txtPrice);
            this._boxPrice.Controls.Add(this._lblPesoPrefix);
            this._boxPrice.Location = new System.Drawing.Point(24, 200);
            this._boxPrice.Name = "_boxPrice";
            this._boxPrice.Padding = new System.Windows.Forms.Padding(10, 9, 12, 8);
            this._boxPrice.Size = new System.Drawing.Size(432, 40);
            this._boxPrice.TabIndex = 7;
            // 
            // _lblPesoPrefix
            // 
            this._lblPesoPrefix.Dock = System.Windows.Forms.DockStyle.Left;
            this._lblPesoPrefix.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblPesoPrefix.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblPesoPrefix.Location = new System.Drawing.Point(10, 9);
            this._lblPesoPrefix.Name = "_lblPesoPrefix";
            this._lblPesoPrefix.Size = new System.Drawing.Size(22, 23);
            this._lblPesoPrefix.TabIndex = 0;
            this._lblPesoPrefix.Text = "₱";
            this._lblPesoPrefix.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblPesoPrefix.UseMnemonic = false;
            // 
            // _txtPrice
            // 
            this._txtPrice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtPrice.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._txtPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtPrice.Location = new System.Drawing.Point(32, 9);
            this._txtPrice.MaxLength = 12;
            this._txtPrice.Name = "_txtPrice";
            this._txtPrice.Size = new System.Drawing.Size(388, 18);
            this._txtPrice.TabIndex = 1;
            // 
            // _errPrice
            // 
            this._errPrice.AutoSize = true;
            this._errPrice.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errPrice.Location = new System.Drawing.Point(24, 243);
            this._errPrice.Name = "_errPrice";
            this._errPrice.Size = new System.Drawing.Size(0, 13);
            this._errPrice.TabIndex = 8;
            this._errPrice.UseMnemonic = false;
            this._errPrice.Visible = false;
            // 
            // _lblStatus
            // 
            this._lblStatus.AutoSize = true;
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblStatus.Location = new System.Drawing.Point(24, 266);
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Size = new System.Drawing.Size(44, 15);
            this._lblStatus.TabIndex = 9;
            this._lblStatus.Text = "Status";
            this._lblStatus.UseMnemonic = false;
            // 
            // _statusFlow
            // 
            this._statusFlow.BackColor = System.Drawing.Color.White;
            this._statusFlow.Controls.Add(this._btnStatusActive);
            this._statusFlow.Controls.Add(this._btnStatusArchived);
            this._statusFlow.Location = new System.Drawing.Point(24, 286);
            this._statusFlow.Name = "_statusFlow";
            this._statusFlow.Size = new System.Drawing.Size(236, 40);
            this._statusFlow.TabIndex = 8;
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
            this._btnStatusActive.Size = new System.Drawing.Size(110, 38);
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
            this._btnStatusArchived.Size = new System.Drawing.Size(110, 38);
            this._btnStatusArchived.TabIndex = 1;
            this._btnStatusArchived.Text = "Archived";
            this._btnStatusArchived.UseMnemonic = false;
            this._btnStatusArchived.UseVisualStyleBackColor = false;
            // 
            // ProductEditorDialog
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 420);
            this.Controls.Add(this._bodyPanel);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add Menu Product";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._bodyPanel.ResumeLayout(false);
            this._bodyPanel.PerformLayout();
            this._boxName.ResumeLayout(false);
            this._boxName.PerformLayout();
            this._boxCategory.ResumeLayout(false);
            this._boxPrice.ResumeLayout(false);
            this._boxPrice.PerformLayout();
            this._statusFlow.ResumeLayout(false);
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
        private System.Windows.Forms.Panel _bodyPanel;
        private System.Windows.Forms.Label _lblFormError;
        private System.Windows.Forms.Label _lblName;
        private System.Windows.Forms.Panel _boxName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _errName;
        private System.Windows.Forms.Label _lblCategoryField;
        private System.Windows.Forms.Panel _boxCategory;
        private System.Windows.Forms.ComboBox _cboCategory;
        private System.Windows.Forms.Label _lblPrice;
        private System.Windows.Forms.Panel _boxPrice;
        private System.Windows.Forms.Label _lblPesoPrefix;
        private System.Windows.Forms.TextBox _txtPrice;
        private System.Windows.Forms.Label _errPrice;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.FlowLayoutPanel _statusFlow;
        private System.Windows.Forms.Button _btnStatusActive;
        private System.Windows.Forms.Button _btnStatusArchived;
    }
}
