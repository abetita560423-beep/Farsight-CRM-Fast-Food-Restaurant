namespace Farsight
{
    partial class AdminPromotionsView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _card;
        private System.Windows.Forms.Panel _topBar;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Button _btnRefresh;
        private System.Windows.Forms.Label _lblEmpty;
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
            this._lblEmpty = new System.Windows.Forms.Label();
            this._topBar = new System.Windows.Forms.Panel();
            this._btnRefresh = new System.Windows.Forms.Button();
            this._lblTitle = new System.Windows.Forms.Label();
            this._card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._topBar.SuspendLayout();
            this.SuspendLayout();

            this._card.BackColor = System.Drawing.Color.White;
            this._card.Controls.Add(this._grid);
            this._card.Controls.Add(this._lblEmpty);
            this._card.Controls.Add(this._topBar);
            this._card.Dock = System.Windows.Forms.DockStyle.Fill;
            this._card.Name = "_card";
            this._card.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);

            this._topBar.BackColor = System.Drawing.Color.White;
            this._topBar.Controls.Add(this._lblTitle);
            this._topBar.Controls.Add(this._btnRefresh);
            this._topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._topBar.Height = 46;
            this._topBar.Name = "_topBar";

            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.FromArgb(28, 25, 23);
            this._lblTitle.Location = new System.Drawing.Point(0, 9);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Text = "Active Promotions (Read-Only)";
            this._lblTitle.UseMnemonic = false;

            this._btnRefresh.BackColor = System.Drawing.Color.White;
            this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(234, 223, 211);
            this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRefresh.Location = new System.Drawing.Point(280, 4);
            this._btnRefresh.Name = "_btnRefresh";
            this._btnRefresh.Size = new System.Drawing.Size(94, 34);
            this._btnRefresh.Text = "Refresh";
            this._btnRefresh.UseVisualStyleBackColor = false;

            this._lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmpty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this._lblEmpty.ForeColor = System.Drawing.Color.FromArgb(120, 113, 108);
            this._lblEmpty.Name = "_lblEmpty";
            this._lblEmpty.Text = "No active promotions right now.";
            this._lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmpty.UseMnemonic = false;
            this._lblEmpty.Visible = false;

            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;

            this.BackColor = System.Drawing.Color.FromArgb(251, 249, 246);
            this.Controls.Add(this._card);
            this.Name = "AdminPromotionsView";
            this.Size = new System.Drawing.Size(980, 600);
            this._card.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._topBar.ResumeLayout(false);
            this._topBar.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
