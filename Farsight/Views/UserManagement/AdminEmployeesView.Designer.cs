namespace Farsight
{
    partial class AdminEmployeesView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _card;
        private System.Windows.Forms.Panel _topBar;
        private System.Windows.Forms.Button _btnCreate;
        private System.Windows.Forms.Button _btnEdit;
        private System.Windows.Forms.Button _btnResetPwd;
        private System.Windows.Forms.Label _lblStatus;
        private System.Windows.Forms.DataGridView _grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._card = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._lblStatus = new System.Windows.Forms.Label();
            this._topBar = new System.Windows.Forms.Panel();
            this._btnCreate = new System.Windows.Forms.Button();
            this._btnEdit = new System.Windows.Forms.Button();
            this._btnResetPwd = new System.Windows.Forms.Button();
            this._card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._topBar.SuspendLayout();
            this.SuspendLayout();

            this._card.BackColor = System.Drawing.Color.White;
            this._card.Controls.Add(this._grid);
            this._card.Controls.Add(this._lblStatus);
            this._card.Controls.Add(this._topBar);
            this._card.Dock = System.Windows.Forms.DockStyle.Fill;
            this._card.Name = "_card";
            this._card.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);

            this._topBar.BackColor = System.Drawing.Color.White;
            this._topBar.Controls.Add(this._btnCreate);
            this._topBar.Controls.Add(this._btnEdit);
            this._topBar.Controls.Add(this._btnResetPwd);
            this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBar.Height = 48;
            this._topBar.Name = "_topBar";

            this._btnCreate.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._btnCreate.FlatAppearance.BorderSize = 0;
            this._btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCreate.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCreate.ForeColor = System.Drawing.Color.White;
            this._btnCreate.Location = new System.Drawing.Point(0, 5);
            this._btnCreate.Name = "_btnCreate";
            this._btnCreate.Size = new System.Drawing.Size(148, 34);
            this._btnCreate.Text = "Create Employee";
            this._btnCreate.UseVisualStyleBackColor = false;

            this._btnEdit.BackColor = System.Drawing.Color.White;
            this._btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(234, 223, 211);
            this._btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEdit.Location = new System.Drawing.Point(158, 5);
            this._btnEdit.Name = "_btnEdit";
            this._btnEdit.Size = new System.Drawing.Size(124, 34);
            this._btnEdit.Text = "Edit Employee";
            this._btnEdit.UseVisualStyleBackColor = false;

            this._btnResetPwd.BackColor = System.Drawing.Color.White;
            this._btnResetPwd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(234, 223, 211);
            this._btnResetPwd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnResetPwd.Location = new System.Drawing.Point(292, 5);
            this._btnResetPwd.Name = "_btnResetPwd";
            this._btnResetPwd.Size = new System.Drawing.Size(134, 34);
            this._btnResetPwd.Text = "Reset Password";
            this._btnResetPwd.UseVisualStyleBackColor = false;

            this._lblStatus.BackColor = System.Drawing.Color.FromArgb(252, 244, 236);
            this._lblStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblStatus.ForeColor = System.Drawing.Color.FromArgb(122, 26, 26);
            this._lblStatus.Height = 30;
            this._lblStatus.Name = "_lblStatus";
            this._lblStatus.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblStatus.Visible = false;

            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;

            this.BackColor = System.Drawing.Color.FromArgb(251, 249, 246);
            this.Controls.Add(this._card);
            this.Name = "AdminEmployeesView";
            this.Size = new System.Drawing.Size(980, 620);
            this._card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._topBar.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
