namespace Farsight
{
    partial class LoyaltyPointRequestDialog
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
            this._btnSubmit = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._scrollHost = new System.Windows.Forms.Panel();
            this._contentFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._lblFormError = new System.Windows.Forms.Label();
            this._feedbackCard = new System.Windows.Forms.Panel();
            this._lblTypeChip = new System.Windows.Forms.Label();
            this._lblMeta = new System.Windows.Forms.Label();
            this._lblPreview = new System.Windows.Forms.Label();
            this._pointsSection = new System.Windows.Forms.Panel();
            this._lblPoints = new System.Windows.Forms.Label();
            this._btnPts25 = new System.Windows.Forms.Button();
            this._btnPts50 = new System.Windows.Forms.Button();
            this._btnPts100 = new System.Windows.Forms.Button();
            this._boxPoints = new System.Windows.Forms.Panel();
            this._txtPoints = new System.Windows.Forms.TextBox();
            this._errPoints = new System.Windows.Forms.Label();
            this._reasonSection = new System.Windows.Forms.Panel();
            this._lblReason = new System.Windows.Forms.Label();
            this._lblReasonCounter = new System.Windows.Forms.Label();
            this._chipsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._boxReason = new System.Windows.Forms.Panel();
            this._txtReason = new System.Windows.Forms.TextBox();
            this._errReason = new System.Windows.Forms.Label();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._scrollHost.SuspendLayout();
            this._contentFlow.SuspendLayout();
            this._feedbackCard.SuspendLayout();
            this._pointsSection.SuspendLayout();
            this._boxPoints.SuspendLayout();
            this._reasonSection.SuspendLayout();
            this._boxReason.SuspendLayout();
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
            this._headerPanel.Size = new System.Drawing.Size(520, 80);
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
            this._lblTitle.Size = new System.Drawing.Size(210, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Request Loyalty Points";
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
            this._lblSubtitle.Text = "Customer Name";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 498);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(520, 62);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.White;
            this._footerFlow.Controls.Add(this._btnSubmit);
            this._footerFlow.Controls.Add(this._btnCancel);
            this._footerFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._footerFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._footerFlow.Location = new System.Drawing.Point(0, 0);
            this._footerFlow.Name = "_footerFlow";
            this._footerFlow.Padding = new System.Windows.Forms.Padding(24, 13, 24, 11);
            this._footerFlow.Size = new System.Drawing.Size(520, 62);
            this._footerFlow.TabIndex = 0;
            this._footerFlow.WrapContents = false;
            // 
            // _btnSubmit
            // 
            this._btnSubmit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnSubmit.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSubmit.FlatAppearance.BorderSize = 0;
            this._btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSubmit.ForeColor = System.Drawing.Color.White;
            this._btnSubmit.Location = new System.Drawing.Point(362, 13);
            this._btnSubmit.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._btnSubmit.Name = "_btnSubmit";
            this._btnSubmit.Size = new System.Drawing.Size(134, 36);
            this._btnSubmit.TabIndex = 0;
            this._btnSubmit.Text = "Submit request";
            this._btnSubmit.UseMnemonic = false;
            this._btnSubmit.UseVisualStyleBackColor = false;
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
            this._btnCancel.Location = new System.Drawing.Point(258, 13);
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
            this._scrollHost.Controls.Add(this._contentFlow);
            this._scrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scrollHost.Location = new System.Drawing.Point(0, 80);
            this._scrollHost.Name = "_scrollHost";
            this._scrollHost.Size = new System.Drawing.Size(520, 418);
            this._scrollHost.TabIndex = 1;
            // 
            // _contentFlow
            // 
            this._contentFlow.AutoSize = true;
            this._contentFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._contentFlow.BackColor = System.Drawing.Color.White;
            this._contentFlow.Controls.Add(this._lblFormError);
            this._contentFlow.Controls.Add(this._feedbackCard);
            this._contentFlow.Controls.Add(this._pointsSection);
            this._contentFlow.Controls.Add(this._reasonSection);
            this._contentFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._contentFlow.Location = new System.Drawing.Point(0, 0);
            this._contentFlow.Name = "_contentFlow";
            this._contentFlow.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this._contentFlow.Size = new System.Drawing.Size(500, 412);
            this._contentFlow.TabIndex = 0;
            this._contentFlow.WrapContents = false;
            // 
            // _lblFormError
            // 
            this._lblFormError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblFormError.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblFormError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblFormError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this._lblFormError.Location = new System.Drawing.Point(24, 16);
            this._lblFormError.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._lblFormError.Name = "_lblFormError";
            this._lblFormError.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this._lblFormError.Size = new System.Drawing.Size(454, 32);
            this._lblFormError.TabIndex = 0;
            this._lblFormError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblFormError.UseMnemonic = false;
            this._lblFormError.Visible = false;
            // 
            // _feedbackCard
            // 
            this._feedbackCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._feedbackCard.Controls.Add(this._lblPreview);
            this._feedbackCard.Controls.Add(this._lblMeta);
            this._feedbackCard.Controls.Add(this._lblTypeChip);
            this._feedbackCard.Location = new System.Drawing.Point(24, 16);
            this._feedbackCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._feedbackCard.Name = "_feedbackCard";
            this._feedbackCard.Padding = new System.Windows.Forms.Padding(12, 10, 12, 10);
            this._feedbackCard.Size = new System.Drawing.Size(454, 96);
            this._feedbackCard.TabIndex = 1;
            // 
            // _lblTypeChip
            // 
            this._lblTypeChip.AutoSize = true;
            this._lblTypeChip.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this._lblTypeChip.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblTypeChip.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._lblTypeChip.Location = new System.Drawing.Point(12, 10);
            this._lblTypeChip.Name = "_lblTypeChip";
            this._lblTypeChip.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this._lblTypeChip.Size = new System.Drawing.Size(66, 17);
            this._lblTypeChip.TabIndex = 0;
            this._lblTypeChip.Text = "Feedback";
            this._lblTypeChip.UseMnemonic = false;
            // 
            // _lblMeta
            // 
            this._lblMeta.AutoSize = true;
            this._lblMeta.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._lblMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblMeta.Location = new System.Drawing.Point(110, 12);
            this._lblMeta.Name = "_lblMeta";
            this._lblMeta.Size = new System.Drawing.Size(140, 13);
            this._lblMeta.TabIndex = 1;
            this._lblMeta.Text = "Dec 09, 2026 • Open";
            this._lblMeta.UseMnemonic = false;
            // 
            // _lblPreview
            // 
            this._lblPreview.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblPreview.Location = new System.Drawing.Point(12, 36);
            this._lblPreview.Name = "_lblPreview";
            this._lblPreview.Size = new System.Drawing.Size(430, 50);
            this._lblPreview.TabIndex = 2;
            this._lblPreview.Text = "Feedback preview";
            this._lblPreview.UseMnemonic = false;
            // 
            // _pointsSection
            // 
            this._pointsSection.BackColor = System.Drawing.Color.White;
            this._pointsSection.Controls.Add(this._errPoints);
            this._pointsSection.Controls.Add(this._boxPoints);
            this._pointsSection.Controls.Add(this._btnPts100);
            this._pointsSection.Controls.Add(this._btnPts50);
            this._pointsSection.Controls.Add(this._btnPts25);
            this._pointsSection.Controls.Add(this._lblPoints);
            this._pointsSection.Location = new System.Drawing.Point(24, 126);
            this._pointsSection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._pointsSection.Name = "_pointsSection";
            this._pointsSection.Size = new System.Drawing.Size(454, 78);
            this._pointsSection.TabIndex = 2;
            // 
            // _lblPoints
            // 
            this._lblPoints.AutoSize = true;
            this._lblPoints.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblPoints.Location = new System.Drawing.Point(0, 0);
            this._lblPoints.Name = "_lblPoints";
            this._lblPoints.Size = new System.Drawing.Size(172, 15);
            this._lblPoints.TabIndex = 0;
            this._lblPoints.Text = "Requested Points (max 100) *";
            this._lblPoints.UseMnemonic = false;
            // 
            // _btnPts25
            // 
            this._btnPts25.BackColor = System.Drawing.Color.White;
            this._btnPts25.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPts25.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnPts25.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPts25.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnPts25.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnPts25.Location = new System.Drawing.Point(0, 20);
            this._btnPts25.Name = "_btnPts25";
            this._btnPts25.Size = new System.Drawing.Size(72, 40);
            this._btnPts25.TabIndex = 1;
            this._btnPts25.Text = "25 pts";
            this._btnPts25.UseMnemonic = false;
            this._btnPts25.UseVisualStyleBackColor = false;
            // 
            // _btnPts50
            // 
            this._btnPts50.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnPts50.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPts50.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnPts50.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPts50.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnPts50.ForeColor = System.Drawing.Color.White;
            this._btnPts50.Location = new System.Drawing.Point(80, 20);
            this._btnPts50.Name = "_btnPts50";
            this._btnPts50.Size = new System.Drawing.Size(72, 40);
            this._btnPts50.TabIndex = 2;
            this._btnPts50.Text = "50 pts";
            this._btnPts50.UseMnemonic = false;
            this._btnPts50.UseVisualStyleBackColor = false;
            // 
            // _btnPts100
            // 
            this._btnPts100.BackColor = System.Drawing.Color.White;
            this._btnPts100.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPts100.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnPts100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPts100.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnPts100.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnPts100.Location = new System.Drawing.Point(160, 20);
            this._btnPts100.Name = "_btnPts100";
            this._btnPts100.Size = new System.Drawing.Size(78, 40);
            this._btnPts100.TabIndex = 3;
            this._btnPts100.Text = "100 pts";
            this._btnPts100.UseMnemonic = false;
            this._btnPts100.UseVisualStyleBackColor = false;
            // 
            // _boxPoints
            // 
            this._boxPoints.BackColor = System.Drawing.Color.White;
            this._boxPoints.Controls.Add(this._txtPoints);
            this._boxPoints.Location = new System.Drawing.Point(248, 20);
            this._boxPoints.Name = "_boxPoints";
            this._boxPoints.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxPoints.Size = new System.Drawing.Size(206, 40);
            this._boxPoints.TabIndex = 4;
            // 
            // _txtPoints
            // 
            this._txtPoints.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtPoints.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._txtPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtPoints.Location = new System.Drawing.Point(12, 9);
            this._txtPoints.MaxLength = 3;
            this._txtPoints.Name = "_txtPoints";
            this._txtPoints.Size = new System.Drawing.Size(182, 18);
            this._txtPoints.TabIndex = 0;
            this._txtPoints.Text = "50";
            // 
            // _errPoints
            // 
            this._errPoints.AutoSize = true;
            this._errPoints.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errPoints.Location = new System.Drawing.Point(0, 62);
            this._errPoints.Name = "_errPoints";
            this._errPoints.Size = new System.Drawing.Size(0, 13);
            this._errPoints.TabIndex = 5;
            this._errPoints.UseMnemonic = false;
            this._errPoints.Visible = false;
            // 
            // _reasonSection
            // 
            this._reasonSection.BackColor = System.Drawing.Color.White;
            this._reasonSection.Controls.Add(this._errReason);
            this._reasonSection.Controls.Add(this._boxReason);
            this._reasonSection.Controls.Add(this._chipsFlow);
            this._reasonSection.Controls.Add(this._lblReasonCounter);
            this._reasonSection.Controls.Add(this._lblReason);
            this._reasonSection.Location = new System.Drawing.Point(24, 216);
            this._reasonSection.Margin = new System.Windows.Forms.Padding(0);
            this._reasonSection.Name = "_reasonSection";
            this._reasonSection.Size = new System.Drawing.Size(454, 188);
            this._reasonSection.TabIndex = 3;
            // 
            // _lblReason
            // 
            this._lblReason.AutoSize = true;
            this._lblReason.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblReason.Location = new System.Drawing.Point(0, 0);
            this._lblReason.Name = "_lblReason";
            this._lblReason.Size = new System.Drawing.Size(58, 15);
            this._lblReason.TabIndex = 0;
            this._lblReason.Text = "Reason *";
            this._lblReason.UseMnemonic = false;
            // 
            // _lblReasonCounter
            // 
            this._lblReasonCounter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblReasonCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblReasonCounter.Location = new System.Drawing.Point(280, 1);
            this._lblReasonCounter.Name = "_lblReasonCounter";
            this._lblReasonCounter.Size = new System.Drawing.Size(174, 15);
            this._lblReasonCounter.TabIndex = 1;
            this._lblReasonCounter.Text = "0 / 15 minimum";
            this._lblReasonCounter.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._lblReasonCounter.UseMnemonic = false;
            // 
            // _chipsFlow
            // 
            this._chipsFlow.BackColor = System.Drawing.Color.White;
            this._chipsFlow.Location = new System.Drawing.Point(0, 22);
            this._chipsFlow.Name = "_chipsFlow";
            this._chipsFlow.Size = new System.Drawing.Size(454, 56);
            this._chipsFlow.TabIndex = 2;
            // 
            // _boxReason
            // 
            this._boxReason.BackColor = System.Drawing.Color.White;
            this._boxReason.Controls.Add(this._txtReason);
            this._boxReason.Location = new System.Drawing.Point(0, 84);
            this._boxReason.Name = "_boxReason";
            this._boxReason.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._boxReason.Size = new System.Drawing.Size(454, 82);
            this._boxReason.TabIndex = 3;
            // 
            // _txtReason
            // 
            this._txtReason.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtReason.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtReason.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtReason.Location = new System.Drawing.Point(12, 8);
            this._txtReason.MaxLength = 900;
            this._txtReason.Multiline = true;
            this._txtReason.Name = "_txtReason";
            this._txtReason.Size = new System.Drawing.Size(430, 66);
            this._txtReason.TabIndex = 0;
            // 
            // _errReason
            // 
            this._errReason.AutoSize = true;
            this._errReason.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errReason.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errReason.Location = new System.Drawing.Point(0, 170);
            this._errReason.Name = "_errReason";
            this._errReason.Size = new System.Drawing.Size(0, 13);
            this._errReason.TabIndex = 4;
            this._errReason.UseMnemonic = false;
            this._errReason.Visible = false;
            // 
            // LoyaltyPointRequestDialog
            // 
            this.AcceptButton = this._btnSubmit;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 560);
            this.Controls.Add(this._scrollHost);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoyaltyPointRequestDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Request Loyalty Points";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._scrollHost.ResumeLayout(false);
            this._scrollHost.PerformLayout();
            this._contentFlow.ResumeLayout(false);
            this._contentFlow.PerformLayout();
            this._feedbackCard.ResumeLayout(false);
            this._feedbackCard.PerformLayout();
            this._pointsSection.ResumeLayout(false);
            this._pointsSection.PerformLayout();
            this._boxPoints.ResumeLayout(false);
            this._boxPoints.PerformLayout();
            this._reasonSection.ResumeLayout(false);
            this._reasonSection.PerformLayout();
            this._boxReason.ResumeLayout(false);
            this._boxReason.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblCategory;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.FlowLayoutPanel _footerFlow;
        private System.Windows.Forms.Button _btnSubmit;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Panel _scrollHost;
        private System.Windows.Forms.FlowLayoutPanel _contentFlow;
        private System.Windows.Forms.Label _lblFormError;
        private System.Windows.Forms.Panel _feedbackCard;
        private System.Windows.Forms.Label _lblTypeChip;
        private System.Windows.Forms.Label _lblMeta;
        private System.Windows.Forms.Label _lblPreview;
        private System.Windows.Forms.Panel _pointsSection;
        private System.Windows.Forms.Label _lblPoints;
        private System.Windows.Forms.Button _btnPts25;
        private System.Windows.Forms.Button _btnPts50;
        private System.Windows.Forms.Button _btnPts100;
        private System.Windows.Forms.Panel _boxPoints;
        private System.Windows.Forms.TextBox _txtPoints;
        private System.Windows.Forms.Label _errPoints;
        private System.Windows.Forms.Panel _reasonSection;
        private System.Windows.Forms.Label _lblReason;
        private System.Windows.Forms.Label _lblReasonCounter;
        private System.Windows.Forms.FlowLayoutPanel _chipsFlow;
        private System.Windows.Forms.Panel _boxReason;
        private System.Windows.Forms.TextBox _txtReason;
        private System.Windows.Forms.Label _errReason;
    }
}
