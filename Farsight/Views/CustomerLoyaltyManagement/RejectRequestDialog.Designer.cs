namespace Farsight
{
    partial class RejectRequestDialog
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
            this._btnReject = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._bodyPanel = new System.Windows.Forms.Panel();
            this._lblNote = new System.Windows.Forms.Label();
            this._lblCounter = new System.Windows.Forms.Label();
            this._boxNote = new System.Windows.Forms.Panel();
            this._txtNote = new System.Windows.Forms.TextBox();
            this._errNote = new System.Windows.Forms.Label();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._bodyPanel.SuspendLayout();
            this._boxNote.SuspendLayout();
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
            this._lblCategory.Size = new System.Drawing.Size(134, 13);
            this._lblCategory.TabIndex = 0;
            this._lblCategory.Text = "LOYALTY POINT REQUEST";
            this._lblCategory.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(22, 26);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(136, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Reject Request";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(120, 15);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Customer • 50 pts";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 240);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(480, 62);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.White;
            this._footerFlow.Controls.Add(this._btnReject);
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
            // _btnReject
            // 
            this._btnReject.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnReject.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnReject.FlatAppearance.BorderSize = 0;
            this._btnReject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnReject.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnReject.ForeColor = System.Drawing.Color.White;
            this._btnReject.Location = new System.Drawing.Point(346, 13);
            this._btnReject.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._btnReject.Name = "_btnReject";
            this._btnReject.Size = new System.Drawing.Size(110, 36);
            this._btnReject.TabIndex = 0;
            this._btnReject.Text = "Reject";
            this._btnReject.UseMnemonic = false;
            this._btnReject.UseVisualStyleBackColor = false;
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
            this._bodyPanel.Controls.Add(this._errNote);
            this._bodyPanel.Controls.Add(this._boxNote);
            this._bodyPanel.Controls.Add(this._lblCounter);
            this._bodyPanel.Controls.Add(this._lblNote);
            this._bodyPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyPanel.Location = new System.Drawing.Point(0, 80);
            this._bodyPanel.Name = "_bodyPanel";
            this._bodyPanel.Size = new System.Drawing.Size(480, 160);
            this._bodyPanel.TabIndex = 1;
            // 
            // _lblNote
            // 
            this._lblNote.AutoSize = true;
            this._lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblNote.Location = new System.Drawing.Point(24, 18);
            this._lblNote.Name = "_lblNote";
            this._lblNote.Size = new System.Drawing.Size(88, 15);
            this._lblNote.TabIndex = 0;
            this._lblNote.Text = "Review Note *";
            this._lblNote.UseMnemonic = false;
            // 
            // _lblCounter
            // 
            this._lblCounter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblCounter.Location = new System.Drawing.Point(280, 19);
            this._lblCounter.Name = "_lblCounter";
            this._lblCounter.Size = new System.Drawing.Size(176, 15);
            this._lblCounter.TabIndex = 1;
            this._lblCounter.Text = "0 / 10 minimum";
            this._lblCounter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._lblCounter.UseMnemonic = false;
            // 
            // _boxNote
            // 
            this._boxNote.BackColor = System.Drawing.Color.White;
            this._boxNote.Controls.Add(this._txtNote);
            this._boxNote.Location = new System.Drawing.Point(24, 38);
            this._boxNote.Name = "_boxNote";
            this._boxNote.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._boxNote.Size = new System.Drawing.Size(432, 86);
            this._boxNote.TabIndex = 2;
            // 
            // _txtNote
            // 
            this._txtNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtNote.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtNote.Location = new System.Drawing.Point(12, 8);
            this._txtNote.MaxLength = 900;
            this._txtNote.Multiline = true;
            this._txtNote.Name = "_txtNote";
            this._txtNote.Size = new System.Drawing.Size(408, 70);
            this._txtNote.TabIndex = 0;
            // 
            // _errNote
            // 
            this._errNote.AutoSize = true;
            this._errNote.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errNote.Location = new System.Drawing.Point(24, 128);
            this._errNote.Name = "_errNote";
            this._errNote.Size = new System.Drawing.Size(0, 13);
            this._errNote.TabIndex = 3;
            this._errNote.UseMnemonic = false;
            this._errNote.Visible = false;
            // 
            // RejectRequestDialog
            // 
            this.AcceptButton = this._btnReject;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 302);
            this.Controls.Add(this._bodyPanel);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RejectRequestDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reject Request";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._bodyPanel.ResumeLayout(false);
            this._bodyPanel.PerformLayout();
            this._boxNote.ResumeLayout(false);
            this._boxNote.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblCategory;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.FlowLayoutPanel _footerFlow;
        private System.Windows.Forms.Button _btnReject;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Panel _bodyPanel;
        private System.Windows.Forms.Label _lblNote;
        private System.Windows.Forms.Label _lblCounter;
        private System.Windows.Forms.Panel _boxNote;
        private System.Windows.Forms.TextBox _txtNote;
        private System.Windows.Forms.Label _errNote;
    }
}
