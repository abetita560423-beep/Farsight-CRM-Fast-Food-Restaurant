namespace Farsight
{
    partial class RecordModalForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSub;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.FlowLayoutPanel _footerFlow;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Panel _fieldsPanel;
        private System.Windows.Forms.Label _lblFormError;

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
            this._headerPanel = new System.Windows.Forms.Panel();
            this._lblTitle = new System.Windows.Forms.Label();
            this._lblSub = new System.Windows.Forms.Label();
            this._footerPanel = new System.Windows.Forms.Panel();
            this._footerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._fieldsPanel = new System.Windows.Forms.Panel();
            this._lblFormError = new System.Windows.Forms.Label();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._fieldsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._headerPanel.Controls.Add(this._lblTitle);
            this._headerPanel.Controls.Add(this._lblSub);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 12);
            this._headerPanel.Size = new System.Drawing.Size(480, 72);
            this._headerPanel.TabIndex = 0;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(24, 13);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(124, 25);
            this._lblTitle.TabIndex = 0;
            this._lblTitle.Text = "Record Modal";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSub
            // 
            this._lblSub.AutoSize = true;
            this._lblSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this._lblSub.Location = new System.Drawing.Point(25, 42);
            this._lblSub.Name = "_lblSub";
            this._lblSub.Size = new System.Drawing.Size(196, 15);
            this._lblSub.TabIndex = 1;
            this._lblSub.Text = "Complete the required fields below";
            this._lblSub.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 476);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(480, 64);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._footerFlow.Controls.Add(this._btnSave);
            this._footerFlow.Controls.Add(this._btnCancel);
            this._footerFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._footerFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._footerFlow.Location = new System.Drawing.Point(0, 0);
            this._footerFlow.Name = "_footerFlow";
            this._footerFlow.Padding = new System.Windows.Forms.Padding(24, 14, 24, 12);
            this._footerFlow.Size = new System.Drawing.Size(480, 64);
            this._footerFlow.TabIndex = 0;
            this._footerFlow.WrapContents = false;
            // 
            // _btnSave
            // 
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(346, 14);
            this._btnSave.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(110, 36);
            this._btnSave.TabIndex = 0;
            this._btnSave.Text = "Save";
            this._btnSave.UseVisualStyleBackColor = false;
            // 
            // _btnCancel
            // 
            this._btnCancel.BackColor = System.Drawing.Color.White;
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCancel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnCancel.Location = new System.Drawing.Point(242, 14);
            this._btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(94, 36);
            this._btnCancel.TabIndex = 1;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _fieldsPanel
            // 
            this._fieldsPanel.AutoScroll = true;
            this._fieldsPanel.BackColor = System.Drawing.Color.White;
            this._fieldsPanel.Controls.Add(this._lblFormError);
            this._fieldsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._fieldsPanel.Location = new System.Drawing.Point(0, 72);
            this._fieldsPanel.Name = "_fieldsPanel";
            this._fieldsPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 16);
            this._fieldsPanel.Size = new System.Drawing.Size(480, 404);
            this._fieldsPanel.TabIndex = 1;
            // 
            // _lblFormError
            // 
            this._lblFormError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblFormError.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblFormError.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblFormError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this._lblFormError.Location = new System.Drawing.Point(24, 12);
            this._lblFormError.Name = "_lblFormError";
            this._lblFormError.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this._lblFormError.Size = new System.Drawing.Size(432, 38);
            this._lblFormError.TabIndex = 0;
            this._lblFormError.Visible = false;
            // 
            // RecordModalForm
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 540);
            this.Controls.Add(this._fieldsPanel);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RecordModalForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Record Modal";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._fieldsPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
