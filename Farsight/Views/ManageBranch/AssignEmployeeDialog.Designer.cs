namespace Farsight
{
    partial class AssignEmployeeDialog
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
            this._lblSelectedCount = new System.Windows.Forms.Label();
            this._footerFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnSave = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._topControlsPanel = new System.Windows.Forms.Panel();
            this._boxSearch = new System.Windows.Forms.Panel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._chipsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._chipAll = new System.Windows.Forms.Button();
            this._chipUnassigned = new System.Windows.Forms.Button();
            this._chipManagers = new System.Windows.Forms.Button();
            this._chipStaff = new System.Windows.Forms.Button();
            this._lblManagerNotice = new System.Windows.Forms.Label();
            this._lblFormError = new System.Windows.Forms.Label();
            this._listScrollHost = new System.Windows.Forms.Panel();
            this._cardsFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._lblEmptyState = new System.Windows.Forms.Label();
            this._headerPanel.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerFlow.SuspendLayout();
            this._topControlsPanel.SuspendLayout();
            this._boxSearch.SuspendLayout();
            this._chipsFlow.SuspendLayout();
            this._listScrollHost.SuspendLayout();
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
            this._lblCategory.Size = new System.Drawing.Size(86, 13);
            this._lblCategory.TabIndex = 0;
            this._lblCategory.Text = "BRANCH TEAM";
            this._lblCategory.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(22, 26);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(166, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Assign Employees";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(218, 15);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Select team members to assign to this branch";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._lblSelectedCount);
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 576);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(560, 64);
            this._footerPanel.TabIndex = 3;
            // 
            // _lblSelectedCount
            // 
            this._lblSelectedCount.AutoSize = true;
            this._lblSelectedCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblSelectedCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblSelectedCount.Location = new System.Drawing.Point(24, 24);
            this._lblSelectedCount.Name = "_lblSelectedCount";
            this._lblSelectedCount.Size = new System.Drawing.Size(66, 15);
            this._lblSelectedCount.TabIndex = 0;
            this._lblSelectedCount.Text = "0 selected";
            this._lblSelectedCount.UseMnemonic = false;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.White;
            this._footerFlow.Controls.Add(this._btnSave);
            this._footerFlow.Controls.Add(this._btnCancel);
            this._footerFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this._footerFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._footerFlow.Location = new System.Drawing.Point(280, 0);
            this._footerFlow.Name = "_footerFlow";
            this._footerFlow.Padding = new System.Windows.Forms.Padding(12, 14, 24, 12);
            this._footerFlow.Size = new System.Drawing.Size(280, 64);
            this._footerFlow.TabIndex = 1;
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
            this._btnSave.Location = new System.Drawing.Point(146, 14);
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
            this._btnCancel.Location = new System.Drawing.Point(42, 14);
            this._btnCancel.Margin = new System.Windows.Forms.Padding(0);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(94, 36);
            this._btnCancel.TabIndex = 1;
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseMnemonic = false;
            this._btnCancel.UseVisualStyleBackColor = false;
            // 
            // _topControlsPanel
            // 
            this._topControlsPanel.BackColor = System.Drawing.Color.White;
            this._topControlsPanel.Controls.Add(this._lblFormError);
            this._topControlsPanel.Controls.Add(this._lblManagerNotice);
            this._topControlsPanel.Controls.Add(this._chipsFlow);
            this._topControlsPanel.Controls.Add(this._boxSearch);
            this._topControlsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topControlsPanel.Location = new System.Drawing.Point(0, 80);
            this._topControlsPanel.Name = "_topControlsPanel";
            this._topControlsPanel.Padding = new System.Windows.Forms.Padding(24, 14, 24, 10);
            this._topControlsPanel.Size = new System.Drawing.Size(560, 108);
            this._topControlsPanel.TabIndex = 1;
            // 
            // _boxSearch
            // 
            this._boxSearch.BackColor = System.Drawing.Color.White;
            this._boxSearch.Controls.Add(this._txtSearch);
            this._boxSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this._boxSearch.Location = new System.Drawing.Point(24, 14);
            this._boxSearch.Name = "_boxSearch";
            this._boxSearch.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxSearch.Size = new System.Drawing.Size(512, 40);
            this._boxSearch.TabIndex = 0;
            // 
            // _txtSearch
            // 
            this._txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtSearch.Location = new System.Drawing.Point(12, 9);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Size = new System.Drawing.Size(488, 18);
            this._txtSearch.TabIndex = 0;
            // 
            // _chipsFlow
            // 
            this._chipsFlow.BackColor = System.Drawing.Color.White;
            this._chipsFlow.Controls.Add(this._chipAll);
            this._chipsFlow.Controls.Add(this._chipUnassigned);
            this._chipsFlow.Controls.Add(this._chipManagers);
            this._chipsFlow.Controls.Add(this._chipStaff);
            this._chipsFlow.Dock = System.Windows.Forms.DockStyle.Top;
            this._chipsFlow.Location = new System.Drawing.Point(24, 54);
            this._chipsFlow.Name = "_chipsFlow";
            this._chipsFlow.Padding = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this._chipsFlow.Size = new System.Drawing.Size(512, 42);
            this._chipsFlow.TabIndex = 1;
            this._chipsFlow.WrapContents = false;
            // 
            // _chipAll
            // 
            this._chipAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._chipAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._chipAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._chipAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chipAll.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._chipAll.ForeColor = System.Drawing.Color.White;
            this._chipAll.Location = new System.Drawing.Point(0, 10);
            this._chipAll.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._chipAll.Name = "_chipAll";
            this._chipAll.Size = new System.Drawing.Size(56, 28);
            this._chipAll.TabIndex = 0;
            this._chipAll.Text = "All";
            this._chipAll.UseMnemonic = false;
            this._chipAll.UseVisualStyleBackColor = false;
            // 
            // _chipUnassigned
            // 
            this._chipUnassigned.BackColor = System.Drawing.Color.White;
            this._chipUnassigned.Cursor = System.Windows.Forms.Cursors.Hand;
            this._chipUnassigned.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._chipUnassigned.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chipUnassigned.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._chipUnassigned.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._chipUnassigned.Location = new System.Drawing.Point(64, 10);
            this._chipUnassigned.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._chipUnassigned.Name = "_chipUnassigned";
            this._chipUnassigned.Size = new System.Drawing.Size(96, 28);
            this._chipUnassigned.TabIndex = 1;
            this._chipUnassigned.Text = "Unassigned";
            this._chipUnassigned.UseMnemonic = false;
            this._chipUnassigned.UseVisualStyleBackColor = false;
            // 
            // _chipManagers
            // 
            this._chipManagers.BackColor = System.Drawing.Color.White;
            this._chipManagers.Cursor = System.Windows.Forms.Cursors.Hand;
            this._chipManagers.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._chipManagers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chipManagers.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._chipManagers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._chipManagers.Location = new System.Drawing.Point(168, 10);
            this._chipManagers.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._chipManagers.Name = "_chipManagers";
            this._chipManagers.Size = new System.Drawing.Size(88, 28);
            this._chipManagers.TabIndex = 2;
            this._chipManagers.Text = "Managers";
            this._chipManagers.UseMnemonic = false;
            this._chipManagers.UseVisualStyleBackColor = false;
            // 
            // _chipStaff
            // 
            this._chipStaff.BackColor = System.Drawing.Color.White;
            this._chipStaff.Cursor = System.Windows.Forms.Cursors.Hand;
            this._chipStaff.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._chipStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._chipStaff.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._chipStaff.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._chipStaff.Location = new System.Drawing.Point(264, 10);
            this._chipStaff.Margin = new System.Windows.Forms.Padding(0);
            this._chipStaff.Name = "_chipStaff";
            this._chipStaff.Size = new System.Drawing.Size(64, 28);
            this._chipStaff.TabIndex = 3;
            this._chipStaff.Text = "Staff";
            this._chipStaff.UseMnemonic = false;
            this._chipStaff.UseVisualStyleBackColor = false;
            // 
            // _lblManagerNotice
            // 
            this._lblManagerNotice.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(235)))));
            this._lblManagerNotice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblManagerNotice.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblManagerNotice.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblManagerNotice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(83)))), ((int)(((byte)(9)))));
            this._lblManagerNotice.Location = new System.Drawing.Point(24, 96);
            this._lblManagerNotice.Name = "_lblManagerNotice";
            this._lblManagerNotice.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblManagerNotice.Size = new System.Drawing.Size(512, 30);
            this._lblManagerNotice.TabIndex = 2;
            this._lblManagerNotice.Text = "Replaces current manager";
            this._lblManagerNotice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblManagerNotice.UseMnemonic = false;
            this._lblManagerNotice.Visible = false;
            // 
            // _lblFormError
            // 
            this._lblFormError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(242)))), ((int)(((byte)(242)))));
            this._lblFormError.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._lblFormError.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblFormError.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblFormError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this._lblFormError.Location = new System.Drawing.Point(24, 126);
            this._lblFormError.Name = "_lblFormError";
            this._lblFormError.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblFormError.Size = new System.Drawing.Size(512, 30);
            this._lblFormError.TabIndex = 3;
            this._lblFormError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblFormError.UseMnemonic = false;
            this._lblFormError.Visible = false;
            // 
            // _listScrollHost
            // 
            this._listScrollHost.AutoScroll = true;
            this._listScrollHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._listScrollHost.Controls.Add(this._cardsFlow);
            this._listScrollHost.Controls.Add(this._lblEmptyState);
            this._listScrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._listScrollHost.Location = new System.Drawing.Point(0, 188);
            this._listScrollHost.Name = "_listScrollHost";
            this._listScrollHost.Padding = new System.Windows.Forms.Padding(24, 12, 24, 12);
            this._listScrollHost.Size = new System.Drawing.Size(560, 388);
            this._listScrollHost.TabIndex = 2;
            // 
            // _cardsFlow
            // 
            this._cardsFlow.AutoSize = true;
            this._cardsFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._cardsFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._cardsFlow.Dock = System.Windows.Forms.DockStyle.Top;
            this._cardsFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._cardsFlow.Location = new System.Drawing.Point(24, 12);
            this._cardsFlow.Name = "_cardsFlow";
            this._cardsFlow.Size = new System.Drawing.Size(512, 0);
            this._cardsFlow.TabIndex = 0;
            this._cardsFlow.WrapContents = false;
            // 
            // _lblEmptyState
            // 
            this._lblEmptyState.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._lblEmptyState.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmptyState.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblEmptyState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblEmptyState.Location = new System.Drawing.Point(24, 12);
            this._lblEmptyState.Name = "_lblEmptyState";
            this._lblEmptyState.Size = new System.Drawing.Size(512, 364);
            this._lblEmptyState.TabIndex = 1;
            this._lblEmptyState.Text = "No employees to assign. Create employees in User Accounts.";
            this._lblEmptyState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmptyState.UseMnemonic = false;
            this._lblEmptyState.Visible = false;
            // 
            // AssignEmployeeDialog
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(560, 640);
            this.Controls.Add(this._listScrollHost);
            this.Controls.Add(this._topControlsPanel);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AssignEmployeeDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Assign Employees";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._footerPanel.PerformLayout();
            this._topControlsPanel.ResumeLayout(false);
            this._boxSearch.ResumeLayout(false);
            this._boxSearch.PerformLayout();
            this._chipsFlow.ResumeLayout(false);
            this._listScrollHost.ResumeLayout(false);
            this._listScrollHost.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.Label _lblCategory;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.Label _lblSelectedCount;
        private System.Windows.Forms.FlowLayoutPanel _footerFlow;
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Panel _topControlsPanel;
        private System.Windows.Forms.Panel _boxSearch;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.FlowLayoutPanel _chipsFlow;
        private System.Windows.Forms.Button _chipAll;
        private System.Windows.Forms.Button _chipUnassigned;
        private System.Windows.Forms.Button _chipManagers;
        private System.Windows.Forms.Button _chipStaff;
        private System.Windows.Forms.Label _lblManagerNotice;
        private System.Windows.Forms.Label _lblFormError;
        private System.Windows.Forms.Panel _listScrollHost;
        private System.Windows.Forms.FlowLayoutPanel _cardsFlow;
        private System.Windows.Forms.Label _lblEmptyState;
    }
}
