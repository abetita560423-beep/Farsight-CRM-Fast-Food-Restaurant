namespace Farsight
{
    partial class PromotionEditorDialog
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
            this._lblError = new System.Windows.Forms.Label();
            this._footerPanel = new System.Windows.Forms.Panel();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSave = new System.Windows.Forms.Button();
            this._bodyPanel = new System.Windows.Forms.Panel();
            this._lblPromoName = new System.Windows.Forms.Label();
            this._txtName = new System.Windows.Forms.TextBox();
            this._lblProducts = new System.Windows.Forms.Label();
            this._chkProducts = new System.Windows.Forms.CheckedListBox();
            this._lblDiscountVal = new System.Windows.Forms.Label();
            this._txtDiscountVal = new System.Windows.Forms.TextBox();
            this._lblStartDate = new System.Windows.Forms.Label();
            this._lblEndDate = new System.Windows.Forms.Label();
            this._dtpStart = new System.Windows.Forms.DateTimePicker();
            this._dtpEnd = new System.Windows.Forms.DateTimePicker();
            this._lblReason = new System.Windows.Forms.Label();
            this._txtReason = new System.Windows.Forms.TextBox();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._bodyPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._headerPanel.Controls.Add(this._lblHeaderTitle);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Size = new System.Drawing.Size(480, 58);
            this._headerPanel.TabIndex = 0;
            // 
            // _lblHeaderTitle
            // 
            this._lblHeaderTitle.AutoSize = true;
            this._lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this._lblHeaderTitle.Location = new System.Drawing.Point(20, 16);
            this._lblHeaderTitle.Name = "_lblHeaderTitle";
            this._lblHeaderTitle.Size = new System.Drawing.Size(156, 25);
            this._lblHeaderTitle.TabIndex = 0;
            this._lblHeaderTitle.Text = "Create Promotion";
            this._lblHeaderTitle.UseMnemonic = false;
            // 
            // _lblError
            // 
            this._lblError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._lblError.Location = new System.Drawing.Point(0, 58);
            this._lblError.Name = "_lblError";
            this._lblError.Padding = new System.Windows.Forms.Padding(20, 6, 20, 6);
            this._lblError.Size = new System.Drawing.Size(480, 40);
            this._lblError.TabIndex = 1;
            this._lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblError.UseMnemonic = false;
            this._lblError.Visible = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._footerPanel.Controls.Add(this._btnCancel);
            this._footerPanel.Controls.Add(this._btnSave);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 582);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(480, 58);
            this._footerPanel.TabIndex = 2;
            // 
            // _btnCancel
            // 
            this._btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnCancel.Location = new System.Drawing.Point(256, 12);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(92, 34);
            this._btnCancel.TabIndex = 0;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _btnSave
            // 
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(356, 12);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(116, 34);
            this._btnSave.TabIndex = 1;
            this._btnSave.Text = "Create Promo";
            this._btnSave.UseVisualStyleBackColor = false;
            // 
            // _bodyPanel
            // 
            this._bodyPanel.AutoScroll = true;
            this._bodyPanel.Controls.Add(this._lblPromoName);
            this._bodyPanel.Controls.Add(this._txtName);
            this._bodyPanel.Controls.Add(this._lblProducts);
            this._bodyPanel.Controls.Add(this._chkProducts);
            this._bodyPanel.Controls.Add(this._lblDiscountVal);
            this._bodyPanel.Controls.Add(this._txtDiscountVal);
            this._bodyPanel.Controls.Add(this._lblStartDate);
            this._bodyPanel.Controls.Add(this._lblEndDate);
            this._bodyPanel.Controls.Add(this._dtpStart);
            this._bodyPanel.Controls.Add(this._dtpEnd);
            this._bodyPanel.Controls.Add(this._lblReason);
            this._bodyPanel.Controls.Add(this._txtReason);
            this._bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyPanel.Location = new System.Drawing.Point(0, 58);
            this._bodyPanel.Name = "_bodyPanel";
            this._bodyPanel.Padding = new System.Windows.Forms.Padding(20, 12, 20, 12);
            this._bodyPanel.Size = new System.Drawing.Size(480, 524);
            this._bodyPanel.TabIndex = 3;
            // 
            // _lblPromoName
            // 
            this._lblPromoName.AutoSize = true;
            this._lblPromoName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblPromoName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblPromoName.Location = new System.Drawing.Point(20, 12);
            this._lblPromoName.Name = "_lblPromoName";
            this._lblPromoName.Size = new System.Drawing.Size(99, 15);
            this._lblPromoName.TabIndex = 0;
            this._lblPromoName.Text = "Promotion Name";
            this._lblPromoName.UseMnemonic = false;
            // 
            // _txtName
            // 
            this._txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtName.Location = new System.Drawing.Point(20, 32);
            this._txtName.Name = "_txtName";
            this._txtName.Size = new System.Drawing.Size(436, 24);
            this._txtName.TabIndex = 1;
            // 
            // _lblProducts
            // 
            this._lblProducts.AutoSize = true;
            this._lblProducts.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblProducts.Location = new System.Drawing.Point(20, 68);
            this._lblProducts.Name = "_lblProducts";
            this._lblProducts.Size = new System.Drawing.Size(222, 15);
            this._lblProducts.TabIndex = 2;
            this._lblProducts.Text = "Products (pick one or more from menu)";
            this._lblProducts.UseMnemonic = false;
            // 
            // _chkProducts
            // 
            this._chkProducts.CheckOnClick = true;
            this._chkProducts.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._chkProducts.FormattingEnabled = true;
            this._chkProducts.Location = new System.Drawing.Point(20, 88);
            this._chkProducts.Name = "_chkProducts";
            this._chkProducts.Size = new System.Drawing.Size(436, 120);
            this._chkProducts.TabIndex = 3;
            // 
            // _lblDiscountVal
            // 
            this._lblDiscountVal.AutoSize = true;
            this._lblDiscountVal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblDiscountVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblDiscountVal.Location = new System.Drawing.Point(20, 218);
            this._lblDiscountVal.Name = "_lblDiscountVal";
            this._lblDiscountVal.Size = new System.Drawing.Size(80, 15);
            this._lblDiscountVal.TabIndex = 4;
            this._lblDiscountVal.Text = "Discount (%)";
            this._lblDiscountVal.UseMnemonic = false;
            // 
            // _txtDiscountVal
            // 
            this._txtDiscountVal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtDiscountVal.Location = new System.Drawing.Point(20, 238);
            this._txtDiscountVal.Name = "_txtDiscountVal";
            this._txtDiscountVal.Size = new System.Drawing.Size(436, 24);
            this._txtDiscountVal.TabIndex = 5;
            this._txtDiscountVal.Text = "15";
            // 
            // _lblStartDate
            // 
            this._lblStartDate.AutoSize = true;
            this._lblStartDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblStartDate.Location = new System.Drawing.Point(20, 276);
            this._lblStartDate.Name = "_lblStartDate";
            this._lblStartDate.Size = new System.Drawing.Size(61, 15);
            this._lblStartDate.TabIndex = 8;
            this._lblStartDate.Text = "Start Date";
            this._lblStartDate.UseMnemonic = false;
            // 
            // _lblEndDate
            // 
            this._lblEndDate.AutoSize = true;
            this._lblEndDate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblEndDate.Location = new System.Drawing.Point(246, 276);
            this._lblEndDate.Name = "_lblEndDate";
            this._lblEndDate.Size = new System.Drawing.Size(55, 15);
            this._lblEndDate.TabIndex = 9;
            this._lblEndDate.Text = "End Date";
            this._lblEndDate.UseMnemonic = false;
            // 
            // _dtpStart
            // 
            this._dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpStart.Location = new System.Drawing.Point(20, 296);
            this._dtpStart.Name = "_dtpStart";
            this._dtpStart.Size = new System.Drawing.Size(210, 24);
            this._dtpStart.TabIndex = 10;
            // 
            // _dtpEnd
            // 
            this._dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpEnd.Location = new System.Drawing.Point(246, 296);
            this._dtpEnd.Name = "_dtpEnd";
            this._dtpEnd.Size = new System.Drawing.Size(210, 24);
            this._dtpEnd.TabIndex = 11;
            // 
            // _lblReason
            // 
            this._lblReason.AutoSize = true;
            this._lblReason.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblReason.Location = new System.Drawing.Point(20, 336);
            this._lblReason.Name = "_lblReason";
            this._lblReason.Size = new System.Drawing.Size(232, 15);
            this._lblReason.TabIndex = 12;
            this._lblReason.Text = "Reason (required, minimum 15 characters)";
            this._lblReason.UseMnemonic = false;
            // 
            // _txtReason
            // 
            this._txtReason.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtReason.Location = new System.Drawing.Point(20, 356);
            this._txtReason.Multiline = true;
            this._txtReason.Name = "_txtReason";
            this._txtReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtReason.Size = new System.Drawing.Size(436, 68);
            this._txtReason.TabIndex = 13;
            // 
            // PromotionEditorDialog
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 640);
            this.Controls.Add(this._bodyPanel);
            this.Controls.Add(this._lblError);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PromotionEditorDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create Promotion";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerPanel.ResumeLayout(false);
            this._bodyPanel.ResumeLayout(false);
            this._bodyPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblHeaderTitle;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Panel _bodyPanel;
        private System.Windows.Forms.Label _lblPromoName;
        private System.Windows.Forms.TextBox _txtName;
        private System.Windows.Forms.Label _lblProducts;
        private System.Windows.Forms.CheckedListBox _chkProducts;
        private System.Windows.Forms.Label _lblDiscountVal;
        private System.Windows.Forms.TextBox _txtDiscountVal;
        private System.Windows.Forms.Label _lblStartDate;
        private System.Windows.Forms.Label _lblEndDate;
        private System.Windows.Forms.DateTimePicker _dtpStart;
        private System.Windows.Forms.DateTimePicker _dtpEnd;
        private System.Windows.Forms.Label _lblReason;
        private System.Windows.Forms.TextBox _txtReason;
    }
}
