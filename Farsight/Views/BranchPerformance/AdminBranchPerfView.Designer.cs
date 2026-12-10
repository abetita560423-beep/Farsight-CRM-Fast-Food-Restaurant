namespace Farsight
{
    partial class AdminBranchPerfView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _layout;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpi1;
        private System.Windows.Forms.Label _lblKpi1Title;
        private System.Windows.Forms.Label _lblTopBranch;
        private System.Windows.Forms.Label _lblTopSub;
        private System.Windows.Forms.Panel _kpi2;
        private System.Windows.Forms.Label _lblKpi2Title;
        private System.Windows.Forms.Label _lblAvgOrder;
        private System.Windows.Forms.Label _lblAvgSub;
        private System.Windows.Forms.Panel _kpi3;
        private System.Windows.Forms.Label _lblKpi3Title;
        private System.Windows.Forms.Label _lblBranchCount;
        private System.Windows.Forms.Label _lblCountSub;
        private System.Windows.Forms.Panel _chartCard;
        private System.Windows.Forms.Label _lblChart;
        private System.Windows.Forms.Panel _barsHost;
        private System.Windows.Forms.Panel _gridCard;
        private System.Windows.Forms.Label _lblGrid;
        private System.Windows.Forms.DataGridView _grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._lblLoading = new System.Windows.Forms.Label();
            this._layout = new System.Windows.Forms.TableLayoutPanel();
            this._kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this._kpi1 = new System.Windows.Forms.Panel();
            this._lblKpi1Title = new System.Windows.Forms.Label();
            this._lblTopBranch = new System.Windows.Forms.Label();
            this._lblTopSub = new System.Windows.Forms.Label();
            this._kpi2 = new System.Windows.Forms.Panel();
            this._lblKpi2Title = new System.Windows.Forms.Label();
            this._lblAvgOrder = new System.Windows.Forms.Label();
            this._lblAvgSub = new System.Windows.Forms.Label();
            this._kpi3 = new System.Windows.Forms.Panel();
            this._lblKpi3Title = new System.Windows.Forms.Label();
            this._lblBranchCount = new System.Windows.Forms.Label();
            this._lblCountSub = new System.Windows.Forms.Label();
            this._chartCard = new System.Windows.Forms.Panel();
            this._barsHost = new System.Windows.Forms.Panel();
            this._lblChart = new System.Windows.Forms.Label();
            this._gridCard = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this._lblGrid = new System.Windows.Forms.Label();
            this._layout.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpi1.SuspendLayout();
            this._kpi2.SuspendLayout();
            this._kpi3.SuspendLayout();
            this._chartCard.SuspendLayout();
            this._gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this.SuspendLayout();

            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._lblLoading.Height = 22;
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Text = "Loading branch performance...";
            this._lblLoading.Visible = false;

            this._layout.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this._layout.ColumnCount = 1;
            this._layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._layout.Controls.Add(this._kpiRow, 0, 0);
            this._layout.Controls.Add(this._chartCard, 0, 1);
            this._layout.Controls.Add(this._gridCard, 0, 2);
            this._layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._layout.Name = "_layout";
            this._layout.RowCount = 3;
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 190F));
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this._kpiRow.ColumnCount = 5;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this._kpiRow.Controls.Add(this._kpi1, 0, 0);
            this._kpiRow.Controls.Add(this._kpi2, 2, 0);
            this._kpiRow.Controls.Add(this._kpi3, 4, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            this._kpi1.BackColor = System.Drawing.Color.White;
            this._kpi1.Controls.Add(this._lblTopSub);
            this._kpi1.Controls.Add(this._lblTopBranch);
            this._kpi1.Controls.Add(this._lblKpi1Title);
            this._kpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi1.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi1.Name = "_kpi1";

            this._lblKpi1Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi1Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi1Title.Height = 22;
            this._lblKpi1Title.Name = "_lblKpi1Title";
            this._lblKpi1Title.Text = "LEADING BRANCH";

            this._lblTopBranch.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopBranch.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this._lblTopBranch.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblTopBranch.Height = 46;
            this._lblTopBranch.Name = "_lblTopBranch";
            this._lblTopBranch.Text = "-";

            this._lblTopSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblTopSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblTopSub.Height = 22;
            this._lblTopSub.Name = "_lblTopSub";

            this._kpi2.BackColor = System.Drawing.Color.White;
            this._kpi2.Controls.Add(this._lblAvgSub);
            this._kpi2.Controls.Add(this._lblAvgOrder);
            this._kpi2.Controls.Add(this._lblKpi2Title);
            this._kpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi2.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi2.Name = "_kpi2";

            this._lblKpi2Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi2Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi2Title.Height = 22;
            this._lblKpi2Title.Name = "_lblKpi2Title";
            this._lblKpi2Title.Text = "AVG ORDER VALUE";

            this._lblAvgOrder.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAvgOrder.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this._lblAvgOrder.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblAvgOrder.Height = 46;
            this._lblAvgOrder.Name = "_lblAvgOrder";
            this._lblAvgOrder.Text = "₱0.00";

            this._lblAvgSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAvgSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblAvgSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblAvgSub.Height = 22;
            this._lblAvgSub.Name = "_lblAvgSub";

            this._kpi3.BackColor = System.Drawing.Color.White;
            this._kpi3.Controls.Add(this._lblCountSub);
            this._kpi3.Controls.Add(this._lblBranchCount);
            this._kpi3.Controls.Add(this._lblKpi3Title);
            this._kpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi3.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi3.Name = "_kpi3";

            this._lblKpi3Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi3Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi3Title.Height = 22;
            this._lblKpi3Title.Name = "_lblKpi3Title";
            this._lblKpi3Title.Text = "ACTIVE BRANCHES";

            this._lblBranchCount.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblBranchCount.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this._lblBranchCount.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblBranchCount.Height = 46;
            this._lblBranchCount.Name = "_lblBranchCount";
            this._lblBranchCount.Text = "0";

            this._lblCountSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCountSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblCountSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblCountSub.Height = 22;
            this._lblCountSub.Name = "_lblCountSub";

            this._chartCard.BackColor = System.Drawing.Color.White;
            this._chartCard.Controls.Add(this._barsHost);
            this._chartCard.Controls.Add(this._lblChart);
            this._chartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._chartCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this._chartCard.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this._chartCard.Name = "_chartCard";

            this._lblChart.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblChart.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblChart.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblChart.Height = 28;
            this._lblChart.Name = "_lblChart";
            this._lblChart.Text = "Sales by Branch";

            this._barsHost.BackColor = System.Drawing.Color.White;
            this._barsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._barsHost.Name = "_barsHost";

            this._gridCard.BackColor = System.Drawing.Color.White;
            this._gridCard.Controls.Add(this._grid);
            this._gridCard.Controls.Add(this._lblGrid);
            this._gridCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCard.Padding = new System.Windows.Forms.Padding(20, 14, 20, 14);
            this._gridCard.Name = "_gridCard";

            this._lblGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblGrid.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblGrid.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblGrid.Height = 32;
            this._lblGrid.Name = "_lblGrid";
            this._lblGrid.Text = "Branch Comparison Table";

            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this._layout);
            this.Controls.Add(this._lblLoading);
            this.Name = "AdminBranchPerfView";
            this.Size = new System.Drawing.Size(1000, 660);
            this._layout.ResumeLayout(false);
            this._kpiRow.ResumeLayout(false);
            this._kpi1.ResumeLayout(false);
            this._kpi2.ResumeLayout(false);
            this._kpi3.ResumeLayout(false);
            this._chartCard.ResumeLayout(false);
            this._gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
