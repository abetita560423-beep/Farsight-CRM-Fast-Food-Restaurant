namespace Farsight
{
    partial class AdminReportsView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.Panel _filterCard;
        private System.Windows.Forms.FlowLayoutPanel _row1;
        private System.Windows.Forms.Label _lblReport;
        private System.Windows.Forms.ComboBox _cboReportType;
        private System.Windows.Forms.Button _btnDay;
        private System.Windows.Forms.Button _btnWeek;
        private System.Windows.Forms.Button _btnMonth;
        private System.Windows.Forms.Button _btnYear;
        private System.Windows.Forms.Button _btnCustom;
        private System.Windows.Forms.Button _btnExport;
        private System.Windows.Forms.FlowLayoutPanel _row2;
        private System.Windows.Forms.Label _lblFrom;
        private System.Windows.Forms.DateTimePicker _dtpFrom;
        private System.Windows.Forms.Label _lblTo;
        private System.Windows.Forms.DateTimePicker _dtpTo;
        private System.Windows.Forms.Label _lblBranch;
        private System.Windows.Forms.ComboBox _cboBranch;
        private System.Windows.Forms.Label _lblSummary;
        private System.Windows.Forms.Panel _spacer;
        private System.Windows.Forms.Panel _gridCard;
        private System.Windows.Forms.DataGridView _grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._lblLoading = new System.Windows.Forms.Label();
            this._filterCard = new System.Windows.Forms.Panel();
            this._row2 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblFrom = new System.Windows.Forms.Label();
            this._dtpFrom = new System.Windows.Forms.DateTimePicker();
            this._lblTo = new System.Windows.Forms.Label();
            this._dtpTo = new System.Windows.Forms.DateTimePicker();
            this._lblBranch = new System.Windows.Forms.Label();
            this._cboBranch = new System.Windows.Forms.ComboBox();
            this._lblSummary = new System.Windows.Forms.Label();
            this._row1 = new System.Windows.Forms.FlowLayoutPanel();
            this._lblReport = new System.Windows.Forms.Label();
            this._cboReportType = new System.Windows.Forms.ComboBox();
            this._btnDay = new System.Windows.Forms.Button();
            this._btnWeek = new System.Windows.Forms.Button();
            this._btnMonth = new System.Windows.Forms.Button();
            this._btnYear = new System.Windows.Forms.Button();
            this._btnCustom = new System.Windows.Forms.Button();
            this._btnExport = new System.Windows.Forms.Button();
            this._spacer = new System.Windows.Forms.Panel();
            this._gridCard = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._filterCard.SuspendLayout();
            this._row2.SuspendLayout();
            this._row1.SuspendLayout();
            this._gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._lblLoading.Height = 22;
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Text = "Generating report...";
            this._lblLoading.Visible = false;

            this._filterCard.BackColor = System.Drawing.Color.White;
            this._filterCard.Controls.Add(this._row2);
            this._filterCard.Controls.Add(this._row1);
            this._filterCard.Dock = System.Windows.Forms.DockStyle.Top;
            this._filterCard.Height = 104;
            this._filterCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this._filterCard.Name = "_filterCard";

            this._row1.BackColor = System.Drawing.Color.White;
            this._row1.Controls.Add(this._lblReport);
            this._row1.Controls.Add(this._cboReportType);
            this._row1.Controls.Add(this._btnDay);
            this._row1.Controls.Add(this._btnWeek);
            this._row1.Controls.Add(this._btnMonth);
            this._row1.Controls.Add(this._btnYear);
            this._row1.Controls.Add(this._btnCustom);
            this._row1.Controls.Add(this._btnExport);
            this._row1.Dock = System.Windows.Forms.DockStyle.Top;
            this._row1.Height = 42;
            this._row1.WrapContents = false;
            this._row1.Name = "_row1";

            this._lblReport.AutoSize = true;
            this._lblReport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblReport.Margin = new System.Windows.Forms.Padding(0, 8, 6, 0);
            this._lblReport.Name = "_lblReport";
            this._lblReport.Text = "Report:";

            this._cboReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboReportType.Items.AddRange(new object[] { "Sales", "Product Performance", "Branch Performance", "Customer Retention" });
            this._cboReportType.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this._cboReportType.Name = "_cboReportType";
            this._cboReportType.Width = 200;

            this._btnDay.BackColor = System.Drawing.Color.White;
            this._btnDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDay.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._btnDay.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._btnDay.Name = "_btnDay";
            this._btnDay.Size = new System.Drawing.Size(62, 30);
            this._btnDay.Text = "Day";

            this._btnWeek.BackColor = System.Drawing.Color.White;
            this._btnWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnWeek.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._btnWeek.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._btnWeek.Name = "_btnWeek";
            this._btnWeek.Size = new System.Drawing.Size(62, 30);
            this._btnWeek.Text = "Week";

            this._btnMonth.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._btnMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnMonth.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._btnMonth.ForeColor = System.Drawing.Color.White;
            this._btnMonth.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._btnMonth.Name = "_btnMonth";
            this._btnMonth.Size = new System.Drawing.Size(62, 30);
            this._btnMonth.Text = "Month";

            this._btnYear.BackColor = System.Drawing.Color.White;
            this._btnYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnYear.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._btnYear.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._btnYear.Name = "_btnYear";
            this._btnYear.Size = new System.Drawing.Size(62, 30);
            this._btnYear.Text = "Year";

            this._btnCustom.BackColor = System.Drawing.Color.White;
            this._btnCustom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCustom.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._btnCustom.Margin = new System.Windows.Forms.Padding(0, 3, 4, 0);
            this._btnCustom.Name = "_btnCustom";
            this._btnCustom.Size = new System.Drawing.Size(74, 30);
            this._btnCustom.Text = "Custom";

            this._btnExport.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._btnExport.FlatAppearance.BorderSize = 0;
            this._btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnExport.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnExport.ForeColor = System.Drawing.Color.White;
            this._btnExport.Margin = new System.Windows.Forms.Padding(14, 2, 6, 0);
            this._btnExport.Name = "_btnExport";
            this._btnExport.Size = new System.Drawing.Size(106, 32);
            this._btnExport.Text = "Export PDF";
            this._btnExport.UseVisualStyleBackColor = false;

            this._row2.BackColor = System.Drawing.Color.White;
            this._row2.Controls.Add(this._lblFrom);
            this._row2.Controls.Add(this._dtpFrom);
            this._row2.Controls.Add(this._lblTo);
            this._row2.Controls.Add(this._dtpTo);
            this._row2.Controls.Add(this._lblBranch);
            this._row2.Controls.Add(this._cboBranch);
            this._row2.Controls.Add(this._lblSummary);
            this._row2.Dock = System.Windows.Forms.DockStyle.Top;
            this._row2.Height = 40;
            this._row2.WrapContents = false;
            this._row2.Name = "_row2";

            this._lblFrom.AutoSize = true;
            this._lblFrom.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblFrom.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblFrom.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblFrom.Name = "_lblFrom";
            this._lblFrom.Text = "From:";

            this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpFrom.Margin = new System.Windows.Forms.Padding(0, 4, 12, 0);
            this._dtpFrom.Name = "_dtpFrom";
            this._dtpFrom.Width = 112;

            this._lblTo.AutoSize = true;
            this._lblTo.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblTo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblTo.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblTo.Name = "_lblTo";
            this._lblTo.Text = "To:";

            this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpTo.Margin = new System.Windows.Forms.Padding(0, 4, 16, 0);
            this._dtpTo.Name = "_dtpTo";
            this._dtpTo.Width = 112;

            this._lblBranch.AutoSize = true;
            this._lblBranch.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblBranch.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblBranch.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this._lblBranch.Name = "_lblBranch";
            this._lblBranch.Text = "Branch:";

            this._cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboBranch.Margin = new System.Windows.Forms.Padding(0, 4, 14, 0);
            this._cboBranch.Name = "_cboBranch";
            this._cboBranch.Width = 190;

            this._lblSummary.AutoSize = true;
            this._lblSummary.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblSummary.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblSummary.Margin = new System.Windows.Forms.Padding(8, 8, 0, 0);
            this._lblSummary.Name = "_lblSummary";

            this._spacer.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this._spacer.Dock = System.Windows.Forms.DockStyle.Top;
            this._spacer.Height = 12;
            this._spacer.Name = "_spacer";

            this._gridCard.BackColor = System.Drawing.Color.White;
            this._gridCard.Controls.Add(this._grid);
            this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 16);
            this._gridCard.Name = "_gridCard";

            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this._gridCard);
            this.Controls.Add(this._spacer);
            this.Controls.Add(this._filterCard);
            this.Controls.Add(this._lblLoading);
            this.Name = "AdminReportsView";
            this.Size = new System.Drawing.Size(1020, 680);
            this._filterCard.ResumeLayout(false);
            this._row2.ResumeLayout(false);
            this._row2.PerformLayout();
            this._row1.ResumeLayout(false);
            this._row1.PerformLayout();
            this._gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
