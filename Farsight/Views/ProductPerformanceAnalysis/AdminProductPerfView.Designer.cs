namespace Farsight
{
    partial class AdminProductPerfView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _layout;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpi1;
        private System.Windows.Forms.Label _lblKpi1Title;
        private System.Windows.Forms.Label _lblTopProduct;
        private System.Windows.Forms.Label _lblTopSub;
        private System.Windows.Forms.Panel _kpi2;
        private System.Windows.Forms.Label _lblKpi2Title;
        private System.Windows.Forms.Label _lblUnitsSold;
        private System.Windows.Forms.Label _lblUnitsSub;
        private System.Windows.Forms.Panel _kpi3;
        private System.Windows.Forms.Label _lblKpi3Title;
        private System.Windows.Forms.Label _lblTotalRev;
        private System.Windows.Forms.Label _lblRevSub;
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
            this._lblTopProduct = new System.Windows.Forms.Label();
            this._lblTopSub = new System.Windows.Forms.Label();
            this._kpi2 = new System.Windows.Forms.Panel();
            this._lblKpi2Title = new System.Windows.Forms.Label();
            this._lblUnitsSold = new System.Windows.Forms.Label();
            this._lblUnitsSub = new System.Windows.Forms.Label();
            this._kpi3 = new System.Windows.Forms.Panel();
            this._lblKpi3Title = new System.Windows.Forms.Label();
            this._lblTotalRev = new System.Windows.Forms.Label();
            this._lblRevSub = new System.Windows.Forms.Label();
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
            this._lblLoading.Text = "Loading product performance...";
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
            this._layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 210F));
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
            this._kpi1.Controls.Add(this._lblTopProduct);
            this._kpi1.Controls.Add(this._lblKpi1Title);
            this._kpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi1.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi1.Name = "_kpi1";

            this._lblKpi1Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi1Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi1Title.Height = 22;
            this._lblKpi1Title.Name = "_lblKpi1Title";
            this._lblKpi1Title.Text = "TOP PERFORMING ITEM";

            this._lblTopProduct.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopProduct.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this._lblTopProduct.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblTopProduct.Height = 46;
            this._lblTopProduct.Name = "_lblTopProduct";
            this._lblTopProduct.Text = "-";

            this._lblTopSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblTopSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblTopSub.Height = 22;
            this._lblTopSub.Name = "_lblTopSub";

            this._kpi2.BackColor = System.Drawing.Color.White;
            this._kpi2.Controls.Add(this._lblUnitsSub);
            this._kpi2.Controls.Add(this._lblUnitsSold);
            this._kpi2.Controls.Add(this._lblKpi2Title);
            this._kpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi2.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi2.Name = "_kpi2";

            this._lblKpi2Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi2Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi2Title.Height = 22;
            this._lblKpi2Title.Name = "_lblKpi2Title";
            this._lblKpi2Title.Text = "TOTAL UNITS SOLD";

            this._lblUnitsSold.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblUnitsSold.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this._lblUnitsSold.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblUnitsSold.Height = 46;
            this._lblUnitsSold.Name = "_lblUnitsSold";
            this._lblUnitsSold.Text = "0";

            this._lblUnitsSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblUnitsSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblUnitsSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblUnitsSub.Height = 22;
            this._lblUnitsSub.Name = "_lblUnitsSub";

            this._kpi3.BackColor = System.Drawing.Color.White;
            this._kpi3.Controls.Add(this._lblRevSub);
            this._kpi3.Controls.Add(this._lblTotalRev);
            this._kpi3.Controls.Add(this._lblKpi3Title);
            this._kpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi3.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpi3.Name = "_kpi3";

            this._lblKpi3Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi3Title.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this._lblKpi3Title.Height = 22;
            this._lblKpi3Title.Name = "_lblKpi3Title";
            this._lblKpi3Title.Text = "CATALOG REVENUE";

            this._lblTotalRev.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTotalRev.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this._lblTotalRev.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblTotalRev.Height = 46;
            this._lblTotalRev.Name = "_lblTotalRev";
            this._lblTotalRev.Text = "₱0.00";

            this._lblRevSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRevSub.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._lblRevSub.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblRevSub.Height = 22;
            this._lblRevSub.Name = "_lblRevSub";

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
            this._lblChart.Text = "Revenue by Menu Item (Top 4)";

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
            this._lblGrid.Text = "All Menu Products Breakdown";

            this._grid.BackgroundColor = System.Drawing.Color.White;
            this._grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.Controls.Add(this._layout);
            this.Controls.Add(this._lblLoading);
            this.Name = "AdminProductPerfView";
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
