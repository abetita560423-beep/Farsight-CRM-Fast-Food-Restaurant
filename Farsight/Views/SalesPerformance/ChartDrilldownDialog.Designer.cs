namespace Farsight
{
    partial class ChartDrilldownDialog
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
            this._headerTable = new System.Windows.Forms.TableLayoutPanel();
            this._headerTextPanel = new System.Windows.Forms.TableLayoutPanel();
            this._lblGraphTag = new System.Windows.Forms.Label();
            this._lblTitle = new System.Windows.Forms.Label();
            this._lblSubtitle = new System.Windows.Forms.Label();
            this._headerNavFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnCloseX = new System.Windows.Forms.Button();
            this._btnNext = new System.Windows.Forms.Button();
            this._btnPrev = new System.Windows.Forms.Button();
            this._lblLoading = new System.Windows.Forms.Label();
            this._footerPanel = new System.Windows.Forms.Panel();
            this._footerTable = new System.Windows.Forms.TableLayoutPanel();
            this._btnViewAll = new System.Windows.Forms.Button();
            this._btnClose = new System.Windows.Forms.Button();
            this._scrollHost = new System.Windows.Forms.Panel();
            this._bodyTable = new System.Windows.Forms.TableLayoutPanel();
            this._kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this._kpiCard1 = new System.Windows.Forms.Panel();
            this._lblKpi1Title = new System.Windows.Forms.Label();
            this._lblKpi1Val = new System.Windows.Forms.Label();
            this._lblKpi1Sub = new System.Windows.Forms.Label();
            this._kpiCard2 = new System.Windows.Forms.Panel();
            this._lblKpi2Title = new System.Windows.Forms.Label();
            this._lblKpi2Val = new System.Windows.Forms.Label();
            this._lblKpi2Sub = new System.Windows.Forms.Label();
            this._kpiCard3 = new System.Windows.Forms.Panel();
            this._lblKpi3Title = new System.Windows.Forms.Label();
            this._lblKpi3Val = new System.Windows.Forms.Label();
            this._lblKpi3Sub = new System.Windows.Forms.Label();
            this._kpiCard4 = new System.Windows.Forms.Panel();
            this._lblKpi4Title = new System.Windows.Forms.Label();
            this._lblKpi4Val = new System.Windows.Forms.Label();
            this._lblKpi4Sub = new System.Windows.Forms.Label();
            this._midRow = new System.Windows.Forms.TableLayoutPanel();
            this._breakdownCard = new System.Windows.Forms.Panel();
            this._lblBreakdownTitle = new System.Windows.Forms.Label();
            this._breakdownCanvas = new System.Windows.Forms.Panel();
            this._insightCard = new System.Windows.Forms.Panel();
            this._lblInsightHeading = new System.Windows.Forms.Label();
            this._lblInsightText = new System.Windows.Forms.Label();
            this._bottomRow = new System.Windows.Forms.TableLayoutPanel();
            this._ordersCard = new System.Windows.Forms.Panel();
            this._ordersHeaderTable = new System.Windows.Forms.TableLayoutPanel();
            this._lblOrdersTitle = new System.Windows.Forms.Label();
            this._lblOrdersCaption = new System.Windows.Forms.Label();
            this._ordersGridHost = new System.Windows.Forms.Panel();
            this._gridOrders = new System.Windows.Forms.DataGridView();
            this._lblOrdersEmpty = new System.Windows.Forms.Label();
            this._rightStack = new System.Windows.Forms.TableLayoutPanel();
            this._topItemsCard = new System.Windows.Forms.Panel();
            this._lblTopItemsTitle = new System.Windows.Forms.Label();
            this._topItemsCanvas = new System.Windows.Forms.Panel();
            this._branchCard = new System.Windows.Forms.Panel();
            this._lblBranchTitle = new System.Windows.Forms.Label();
            this._branchCanvas = new System.Windows.Forms.Panel();
            this._headerPanel.SuspendLayout();
            this._headerTable.SuspendLayout();
            this._headerTextPanel.SuspendLayout();
            this._headerNavFlow.SuspendLayout();
            this._footerPanel.SuspendLayout();
            this._footerTable.SuspendLayout();
            this._scrollHost.SuspendLayout();
            this._bodyTable.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpiCard1.SuspendLayout();
            this._kpiCard2.SuspendLayout();
            this._kpiCard3.SuspendLayout();
            this._kpiCard4.SuspendLayout();
            this._midRow.SuspendLayout();
            this._breakdownCard.SuspendLayout();
            this._insightCard.SuspendLayout();
            this._bottomRow.SuspendLayout();
            this._ordersCard.SuspendLayout();
            this._ordersHeaderTable.SuspendLayout();
            this._ordersGridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).BeginInit();
            this._rightStack.SuspendLayout();
            this._topItemsCard.SuspendLayout();
            this._branchCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // _headerPanel
            // 
            this._headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._headerPanel.Controls.Add(this._headerTable);
            this._headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._headerPanel.Location = new System.Drawing.Point(0, 0);
            this._headerPanel.Name = "_headerPanel";
            this._headerPanel.Padding = new System.Windows.Forms.Padding(18, 10, 14, 10);
            this._headerPanel.Size = new System.Drawing.Size(960, 86);
            this._headerPanel.TabIndex = 0;
            // 
            // _headerTable
            // 
            this._headerTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._headerTable.ColumnCount = 2;
            this._headerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._headerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._headerTable.Controls.Add(this._headerTextPanel, 0, 0);
            this._headerTable.Controls.Add(this._headerNavFlow, 1, 0);
            this._headerTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this._headerTable.Location = new System.Drawing.Point(18, 10);
            this._headerTable.Name = "_headerTable";
            this._headerTable.RowCount = 1;
            this._headerTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._headerTable.Size = new System.Drawing.Size(928, 66);
            this._headerTable.TabIndex = 0;
            // 
            // _headerTextPanel
            // 
            this._headerTextPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._headerTextPanel.ColumnCount = 1;
            this._headerTextPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._headerTextPanel.Controls.Add(this._lblGraphTag, 0, 0);
            this._headerTextPanel.Controls.Add(this._lblTitle, 0, 1);
            this._headerTextPanel.Controls.Add(this._lblSubtitle, 0, 2);
            this._headerTextPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._headerTextPanel.Location = new System.Drawing.Point(0, 0);
            this._headerTextPanel.Margin = new System.Windows.Forms.Padding(0);
            this._headerTextPanel.Name = "_headerTextPanel";
            this._headerTextPanel.RowCount = 3;
            this._headerTextPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._headerTextPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this._headerTextPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._headerTextPanel.Size = new System.Drawing.Size(690, 66);
            this._headerTextPanel.TabIndex = 0;
            // 
            // _lblGraphTag
            // 
            this._lblGraphTag.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblGraphTag.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblGraphTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(197)))), ((int)(((byte)(253)))));
            this._lblGraphTag.Location = new System.Drawing.Point(0, 0);
            this._lblGraphTag.Margin = new System.Windows.Forms.Padding(0);
            this._lblGraphTag.Name = "_lblGraphTag";
            this._lblGraphTag.Size = new System.Drawing.Size(690, 16);
            this._lblGraphTag.TabIndex = 0;
            this._lblGraphTag.Text = "SALES TREND";
            this._lblGraphTag.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoEllipsis = true;
            this._lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(0, 16);
            this._lblTitle.Margin = new System.Windows.Forms.Padding(0);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(690, 28);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Tuesday, December 02, 2026";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoEllipsis = true;
            this._lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(0, 44);
            this._lblSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(690, 22);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Period Dec 01 - Dec 07, 2026 - All branches - 10 orders";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _headerNavFlow
            // 
            this._headerNavFlow.AutoSize = true;
            this._headerNavFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._headerNavFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._headerNavFlow.Controls.Add(this._btnCloseX);
            this._headerNavFlow.Controls.Add(this._btnNext);
            this._headerNavFlow.Controls.Add(this._btnPrev);
            this._headerNavFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._headerNavFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._headerNavFlow.Location = new System.Drawing.Point(690, 0);
            this._headerNavFlow.Margin = new System.Windows.Forms.Padding(0);
            this._headerNavFlow.Name = "_headerNavFlow";
            this._headerNavFlow.Padding = new System.Windows.Forms.Padding(0, 16, 0, 0);
            this._headerNavFlow.Size = new System.Drawing.Size(238, 66);
            this._headerNavFlow.TabIndex = 1;
            this._headerNavFlow.WrapContents = false;
            // 
            // _btnCloseX
            // 
            this._btnCloseX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._btnCloseX.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCloseX.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._btnCloseX.FlatAppearance.BorderSize = 0;
            this._btnCloseX.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCloseX.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._btnCloseX.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._btnCloseX.Location = new System.Drawing.Point(204, 16);
            this._btnCloseX.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnCloseX.Name = "_btnCloseX";
            this._btnCloseX.Size = new System.Drawing.Size(34, 32);
            this._btnCloseX.TabIndex = 0;
            this._btnCloseX.Text = "×";
            this._btnCloseX.UseMnemonic = false;
            this._btnCloseX.UseVisualStyleBackColor = false;
            // 
            // _btnNext
            // 
            this._btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this._btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNext.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnNext.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnNext.ForeColor = System.Drawing.Color.White;
            this._btnNext.Location = new System.Drawing.Point(116, 16);
            this._btnNext.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnNext.Name = "_btnNext";
            this._btnNext.Size = new System.Drawing.Size(80, 32);
            this._btnNext.TabIndex = 1;
            this._btnNext.Text = "next >";
            this._btnNext.UseMnemonic = false;
            this._btnNext.UseVisualStyleBackColor = false;
            // 
            // _btnPrev
            // 
            this._btnPrev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this._btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPrev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnPrev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPrev.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnPrev.ForeColor = System.Drawing.Color.White;
            this._btnPrev.Location = new System.Drawing.Point(12, 16);
            this._btnPrev.Margin = new System.Windows.Forms.Padding(0);
            this._btnPrev.Name = "_btnPrev";
            this._btnPrev.Size = new System.Drawing.Size(96, 32);
            this._btnPrev.TabIndex = 2;
            this._btnPrev.Text = "< previous";
            this._btnPrev.UseMnemonic = false;
            this._btnPrev.UseVisualStyleBackColor = false;
            // 
            // _lblLoading
            // 
            this._lblLoading.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(234)))), ((int)(((byte)(254)))));
            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._lblLoading.Location = new System.Drawing.Point(0, 86);
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this._lblLoading.Size = new System.Drawing.Size(960, 24);
            this._lblLoading.TabIndex = 1;
            this._lblLoading.Text = "Loading drill-down data...";
            this._lblLoading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblLoading.UseMnemonic = false;
            this._lblLoading.Visible = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerTable);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 644);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Padding = new System.Windows.Forms.Padding(16, 11, 16, 11);
            this._footerPanel.Size = new System.Drawing.Size(960, 56);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerTable
            // 
            this._footerTable.BackColor = System.Drawing.Color.White;
            this._footerTable.ColumnCount = 3;
            this._footerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._footerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._footerTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this._footerTable.Controls.Add(this._btnViewAll, 0, 0);
            this._footerTable.Controls.Add(this._btnClose, 2, 0);
            this._footerTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this._footerTable.Location = new System.Drawing.Point(16, 11);
            this._footerTable.Name = "_footerTable";
            this._footerTable.RowCount = 1;
            this._footerTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._footerTable.Size = new System.Drawing.Size(928, 34);
            this._footerTable.TabIndex = 0;
            // 
            // _btnViewAll
            // 
            this._btnViewAll.BackColor = System.Drawing.Color.White;
            this._btnViewAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnViewAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnViewAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnViewAll.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnViewAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnViewAll.Location = new System.Drawing.Point(0, 0);
            this._btnViewAll.Margin = new System.Windows.Forms.Padding(0);
            this._btnViewAll.Name = "_btnViewAll";
            this._btnViewAll.Size = new System.Drawing.Size(166, 34);
            this._btnViewAll.TabIndex = 0;
            this._btnViewAll.Text = "View all 10 orders";
            this._btnViewAll.UseMnemonic = false;
            this._btnViewAll.UseVisualStyleBackColor = false;
            // 
            // _btnClose
            // 
            this._btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnClose.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._btnClose.FlatAppearance.BorderSize = 0;
            this._btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnClose.ForeColor = System.Drawing.Color.White;
            this._btnClose.Location = new System.Drawing.Point(832, 0);
            this._btnClose.Margin = new System.Windows.Forms.Padding(0);
            this._btnClose.Name = "_btnClose";
            this._btnClose.Size = new System.Drawing.Size(96, 34);
            this._btnClose.TabIndex = 1;
            this._btnClose.Text = "Close";
            this._btnClose.UseMnemonic = false;
            this._btnClose.UseVisualStyleBackColor = false;
            // 
            // _scrollHost
            // 
            this._scrollHost.AutoScroll = true;
            this._scrollHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._scrollHost.Controls.Add(this._bodyTable);
            this._scrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._scrollHost.Location = new System.Drawing.Point(0, 86);
            this._scrollHost.Name = "_scrollHost";
            this._scrollHost.Size = new System.Drawing.Size(960, 558);
            this._scrollHost.TabIndex = 3;
            // 
            // _bodyTable
            // 
            this._bodyTable.AutoSize = true;
            this._bodyTable.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._bodyTable.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._bodyTable.ColumnCount = 1;
            this._bodyTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._bodyTable.Controls.Add(this._kpiRow, 0, 0);
            this._bodyTable.Controls.Add(this._midRow, 0, 1);
            this._bodyTable.Controls.Add(this._bottomRow, 0, 2);
            this._bodyTable.Dock = System.Windows.Forms.DockStyle.Top;
            this._bodyTable.Location = new System.Drawing.Point(0, 0);
            this._bodyTable.Name = "_bodyTable";
            this._bodyTable.Padding = new System.Windows.Forms.Padding(16);
            this._bodyTable.RowCount = 3;
            this._bodyTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this._bodyTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 212F));
            this._bodyTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._bodyTable.Size = new System.Drawing.Size(960, 620);
            this._bodyTable.TabIndex = 0;
            // 
            // _kpiRow
            // 
            this._kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._kpiRow.ColumnCount = 7;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.Controls.Add(this._kpiCard1, 0, 0);
            this._kpiRow.Controls.Add(this._kpiCard2, 2, 0);
            this._kpiRow.Controls.Add(this._kpiCard3, 4, 0);
            this._kpiRow.Controls.Add(this._kpiCard4, 6, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Location = new System.Drawing.Point(16, 16);
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiRow.Size = new System.Drawing.Size(928, 84);
            this._kpiRow.TabIndex = 0;
            // 
            // _kpiCard1
            // 
            this._kpiCard1.BackColor = System.Drawing.Color.White;
            this._kpiCard1.Controls.Add(this._lblKpi1Sub);
            this._kpiCard1.Controls.Add(this._lblKpi1Val);
            this._kpiCard1.Controls.Add(this._lblKpi1Title);
            this._kpiCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard1.Location = new System.Drawing.Point(0, 0);
            this._kpiCard1.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard1.Name = "_kpiCard1";
            this._kpiCard1.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._kpiCard1.Size = new System.Drawing.Size(223, 84);
            this._kpiCard1.TabIndex = 0;
            // 
            // _lblKpi1Title
            // 
            this._lblKpi1Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi1Title.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblKpi1Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi1Title.Location = new System.Drawing.Point(12, 8);
            this._lblKpi1Title.Name = "_lblKpi1Title";
            this._lblKpi1Title.Size = new System.Drawing.Size(199, 16);
            this._lblKpi1Title.TabIndex = 0;
            this._lblKpi1Title.Text = "TOTAL SALES";
            this._lblKpi1Title.UseMnemonic = false;
            // 
            // _lblKpi1Val
            // 
            this._lblKpi1Val.AutoEllipsis = true;
            this._lblKpi1Val.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi1Val.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this._lblKpi1Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpi1Val.Location = new System.Drawing.Point(12, 24);
            this._lblKpi1Val.Name = "_lblKpi1Val";
            this._lblKpi1Val.Size = new System.Drawing.Size(199, 32);
            this._lblKpi1Val.TabIndex = 1;
            this._lblKpi1Val.Text = "₱0.00";
            this._lblKpi1Val.UseMnemonic = false;
            // 
            // _lblKpi1Sub
            // 
            this._lblKpi1Sub.AutoEllipsis = true;
            this._lblKpi1Sub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi1Sub.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblKpi1Sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblKpi1Sub.Location = new System.Drawing.Point(12, 56);
            this._lblKpi1Sub.Name = "_lblKpi1Sub";
            this._lblKpi1Sub.Size = new System.Drawing.Size(199, 18);
            this._lblKpi1Sub.TabIndex = 2;
            this._lblKpi1Sub.Text = "0.0% of period revenue";
            this._lblKpi1Sub.UseMnemonic = false;
            // 
            // _kpiCard2
            // 
            this._kpiCard2.BackColor = System.Drawing.Color.White;
            this._kpiCard2.Controls.Add(this._lblKpi2Sub);
            this._kpiCard2.Controls.Add(this._lblKpi2Val);
            this._kpiCard2.Controls.Add(this._lblKpi2Title);
            this._kpiCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard2.Location = new System.Drawing.Point(235, 0);
            this._kpiCard2.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard2.Name = "_kpiCard2";
            this._kpiCard2.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._kpiCard2.Size = new System.Drawing.Size(223, 84);
            this._kpiCard2.TabIndex = 1;
            // 
            // _lblKpi2Title
            // 
            this._lblKpi2Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi2Title.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblKpi2Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi2Title.Location = new System.Drawing.Point(12, 8);
            this._lblKpi2Title.Name = "_lblKpi2Title";
            this._lblKpi2Title.Size = new System.Drawing.Size(199, 16);
            this._lblKpi2Title.TabIndex = 0;
            this._lblKpi2Title.Text = "ORDERS";
            this._lblKpi2Title.UseMnemonic = false;
            // 
            // _lblKpi2Val
            // 
            this._lblKpi2Val.AutoEllipsis = true;
            this._lblKpi2Val.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi2Val.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this._lblKpi2Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpi2Val.Location = new System.Drawing.Point(12, 24);
            this._lblKpi2Val.Name = "_lblKpi2Val";
            this._lblKpi2Val.Size = new System.Drawing.Size(199, 32);
            this._lblKpi2Val.TabIndex = 1;
            this._lblKpi2Val.Text = "0";
            this._lblKpi2Val.UseMnemonic = false;
            // 
            // _lblKpi2Sub
            // 
            this._lblKpi2Sub.AutoEllipsis = true;
            this._lblKpi2Sub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi2Sub.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._lblKpi2Sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi2Sub.Location = new System.Drawing.Point(12, 56);
            this._lblKpi2Sub.Name = "_lblKpi2Sub";
            this._lblKpi2Sub.Size = new System.Drawing.Size(199, 18);
            this._lblKpi2Sub.TabIndex = 2;
            this._lblKpi2Sub.Text = "0 branches";
            this._lblKpi2Sub.UseMnemonic = false;
            // 
            // _kpiCard3
            // 
            this._kpiCard3.BackColor = System.Drawing.Color.White;
            this._kpiCard3.Controls.Add(this._lblKpi3Sub);
            this._kpiCard3.Controls.Add(this._lblKpi3Val);
            this._kpiCard3.Controls.Add(this._lblKpi3Title);
            this._kpiCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard3.Location = new System.Drawing.Point(470, 0);
            this._kpiCard3.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard3.Name = "_kpiCard3";
            this._kpiCard3.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._kpiCard3.Size = new System.Drawing.Size(223, 84);
            this._kpiCard3.TabIndex = 2;
            // 
            // _lblKpi3Title
            // 
            this._lblKpi3Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi3Title.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblKpi3Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi3Title.Location = new System.Drawing.Point(12, 8);
            this._lblKpi3Title.Name = "_lblKpi3Title";
            this._lblKpi3Title.Size = new System.Drawing.Size(199, 16);
            this._lblKpi3Title.TabIndex = 0;
            this._lblKpi3Title.Text = "AVG ORDER VALUE";
            this._lblKpi3Title.UseMnemonic = false;
            // 
            // _lblKpi3Val
            // 
            this._lblKpi3Val.AutoEllipsis = true;
            this._lblKpi3Val.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi3Val.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this._lblKpi3Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpi3Val.Location = new System.Drawing.Point(12, 24);
            this._lblKpi3Val.Name = "_lblKpi3Val";
            this._lblKpi3Val.Size = new System.Drawing.Size(199, 32);
            this._lblKpi3Val.TabIndex = 1;
            this._lblKpi3Val.Text = "₱0.00";
            this._lblKpi3Val.UseMnemonic = false;
            // 
            // _lblKpi3Sub
            // 
            this._lblKpi3Sub.AutoEllipsis = true;
            this._lblKpi3Sub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi3Sub.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._lblKpi3Sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi3Sub.Location = new System.Drawing.Point(12, 56);
            this._lblKpi3Sub.Name = "_lblKpi3Sub";
            this._lblKpi3Sub.Size = new System.Drawing.Size(199, 18);
            this._lblKpi3Sub.TabIndex = 2;
            this._lblKpi3Sub.Text = "per receipt";
            this._lblKpi3Sub.UseMnemonic = false;
            // 
            // _kpiCard4
            // 
            this._kpiCard4.BackColor = System.Drawing.Color.White;
            this._kpiCard4.Controls.Add(this._lblKpi4Sub);
            this._kpiCard4.Controls.Add(this._lblKpi4Val);
            this._kpiCard4.Controls.Add(this._lblKpi4Title);
            this._kpiCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard4.Location = new System.Drawing.Point(705, 0);
            this._kpiCard4.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard4.Name = "_kpiCard4";
            this._kpiCard4.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._kpiCard4.Size = new System.Drawing.Size(223, 84);
            this._kpiCard4.TabIndex = 3;
            // 
            // _lblKpi4Title
            // 
            this._lblKpi4Title.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi4Title.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._lblKpi4Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi4Title.Location = new System.Drawing.Point(12, 8);
            this._lblKpi4Title.Name = "_lblKpi4Title";
            this._lblKpi4Title.Size = new System.Drawing.Size(199, 16);
            this._lblKpi4Title.TabIndex = 0;
            this._lblKpi4Title.Text = "PEAK HOUR";
            this._lblKpi4Title.UseMnemonic = false;
            // 
            // _lblKpi4Val
            // 
            this._lblKpi4Val.AutoEllipsis = true;
            this._lblKpi4Val.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi4Val.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this._lblKpi4Val.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpi4Val.Location = new System.Drawing.Point(12, 24);
            this._lblKpi4Val.Name = "_lblKpi4Val";
            this._lblKpi4Val.Size = new System.Drawing.Size(199, 32);
            this._lblKpi4Val.TabIndex = 1;
            this._lblKpi4Val.Text = "—";
            this._lblKpi4Val.UseMnemonic = false;
            // 
            // _lblKpi4Sub
            // 
            this._lblKpi4Sub.AutoEllipsis = true;
            this._lblKpi4Sub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpi4Sub.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._lblKpi4Sub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpi4Sub.Location = new System.Drawing.Point(12, 56);
            this._lblKpi4Sub.Name = "_lblKpi4Sub";
            this._lblKpi4Sub.Size = new System.Drawing.Size(199, 18);
            this._lblKpi4Sub.TabIndex = 2;
            this._lblKpi4Sub.Text = "0 orders";
            this._lblKpi4Sub.UseMnemonic = false;
            // 
            // _midRow
            // 
            this._midRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._midRow.ColumnCount = 3;
            this._midRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.33F));
            this._midRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._midRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.67F));
            this._midRow.Controls.Add(this._breakdownCard, 0, 0);
            this._midRow.Controls.Add(this._insightCard, 2, 0);
            this._midRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._midRow.Location = new System.Drawing.Point(16, 112);
            this._midRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._midRow.Name = "_midRow";
            this._midRow.RowCount = 1;
            this._midRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._midRow.Size = new System.Drawing.Size(928, 200);
            this._midRow.TabIndex = 1;
            // 
            // _breakdownCard
            // 
            this._breakdownCard.BackColor = System.Drawing.Color.White;
            this._breakdownCard.Controls.Add(this._breakdownCanvas);
            this._breakdownCard.Controls.Add(this._lblBreakdownTitle);
            this._breakdownCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._breakdownCard.Location = new System.Drawing.Point(0, 0);
            this._breakdownCard.Margin = new System.Windows.Forms.Padding(0);
            this._breakdownCard.Name = "_breakdownCard";
            this._breakdownCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._breakdownCard.Size = new System.Drawing.Size(534, 200);
            this._breakdownCard.TabIndex = 0;
            // 
            // _lblBreakdownTitle
            // 
            this._lblBreakdownTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblBreakdownTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblBreakdownTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblBreakdownTitle.Location = new System.Drawing.Point(14, 10);
            this._lblBreakdownTitle.Name = "_lblBreakdownTitle";
            this._lblBreakdownTitle.Size = new System.Drawing.Size(506, 22);
            this._lblBreakdownTitle.TabIndex = 0;
            this._lblBreakdownTitle.Text = "Orders by hour";
            this._lblBreakdownTitle.UseMnemonic = false;
            // 
            // _breakdownCanvas
            // 
            this._breakdownCanvas.BackColor = System.Drawing.Color.White;
            this._breakdownCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._breakdownCanvas.Location = new System.Drawing.Point(14, 32);
            this._breakdownCanvas.Name = "_breakdownCanvas";
            this._breakdownCanvas.Size = new System.Drawing.Size(506, 158);
            this._breakdownCanvas.TabIndex = 1;
            // 
            // _insightCard
            // 
            this._insightCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._insightCard.AutoSize = true;
            this._insightCard.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._insightCard.BackColor = System.Drawing.Color.White;
            this._insightCard.Controls.Add(this._lblInsightText);
            this._insightCard.Controls.Add(this._lblInsightHeading);
            this._insightCard.Location = new System.Drawing.Point(546, 0);
            this._insightCard.Margin = new System.Windows.Forms.Padding(0);
            this._insightCard.Name = "_insightCard";
            this._insightCard.Padding = new System.Windows.Forms.Padding(14, 12, 14, 14);
            this._insightCard.Size = new System.Drawing.Size(382, 96);
            this._insightCard.TabIndex = 1;
            // 
            // _lblInsightHeading
            // 
            this._lblInsightHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblInsightHeading.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblInsightHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblInsightHeading.Location = new System.Drawing.Point(14, 12);
            this._lblInsightHeading.Name = "_lblInsightHeading";
            this._lblInsightHeading.Size = new System.Drawing.Size(354, 22);
            this._lblInsightHeading.TabIndex = 0;
            this._lblInsightHeading.Text = "Insight";
            this._lblInsightHeading.UseMnemonic = false;
            // 
            // _lblInsightText
            // 
            this._lblInsightText.AutoSize = true;
            this._lblInsightText.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblInsightText.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblInsightText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._lblInsightText.Location = new System.Drawing.Point(14, 34);
            this._lblInsightText.MaximumSize = new System.Drawing.Size(354, 0);
            this._lblInsightText.Name = "_lblInsightText";
            this._lblInsightText.Padding = new System.Windows.Forms.Padding(0, 4, 0, 2);
            this._lblInsightText.Size = new System.Drawing.Size(270, 21);
            this._lblInsightText.TabIndex = 1;
            this._lblInsightText.Text = "Summary of period performance and peak activity.";
            this._lblInsightText.UseMnemonic = false;
            // 
            // _bottomRow
            // 
            this._bottomRow.AutoSize = true;
            this._bottomRow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._bottomRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._bottomRow.ColumnCount = 3;
            this._bottomRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.33F));
            this._bottomRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._bottomRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.67F));
            this._bottomRow.Controls.Add(this._ordersCard, 0, 0);
            this._bottomRow.Controls.Add(this._rightStack, 2, 0);
            this._bottomRow.Dock = System.Windows.Forms.DockStyle.Top;
            this._bottomRow.Location = new System.Drawing.Point(16, 324);
            this._bottomRow.Margin = new System.Windows.Forms.Padding(0);
            this._bottomRow.Name = "_bottomRow";
            this._bottomRow.RowCount = 1;
            this._bottomRow.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this._bottomRow.Size = new System.Drawing.Size(928, 280);
            this._bottomRow.TabIndex = 2;
            // 
            // _ordersCard
            // 
            this._ordersCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._ordersCard.BackColor = System.Drawing.Color.White;
            this._ordersCard.Controls.Add(this._ordersGridHost);
            this._ordersCard.Controls.Add(this._ordersHeaderTable);
            this._ordersCard.Location = new System.Drawing.Point(0, 0);
            this._ordersCard.Margin = new System.Windows.Forms.Padding(0);
            this._ordersCard.Name = "_ordersCard";
            this._ordersCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 12);
            this._ordersCard.Size = new System.Drawing.Size(534, 260);
            this._ordersCard.TabIndex = 0;
            // 
            // _ordersHeaderTable
            // 
            this._ordersHeaderTable.BackColor = System.Drawing.Color.White;
            this._ordersHeaderTable.ColumnCount = 2;
            this._ordersHeaderTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._ordersHeaderTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._ordersHeaderTable.Controls.Add(this._lblOrdersTitle, 0, 0);
            this._ordersHeaderTable.Controls.Add(this._lblOrdersCaption, 1, 0);
            this._ordersHeaderTable.Dock = System.Windows.Forms.DockStyle.Top;
            this._ordersHeaderTable.Location = new System.Drawing.Point(14, 10);
            this._ordersHeaderTable.Name = "_ordersHeaderTable";
            this._ordersHeaderTable.RowCount = 1;
            this._ordersHeaderTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._ordersHeaderTable.Size = new System.Drawing.Size(506, 26);
            this._ordersHeaderTable.TabIndex = 0;
            // 
            // _lblOrdersTitle
            // 
            this._lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblOrdersTitle.Location = new System.Drawing.Point(0, 0);
            this._lblOrdersTitle.Margin = new System.Windows.Forms.Padding(0);
            this._lblOrdersTitle.Name = "_lblOrdersTitle";
            this._lblOrdersTitle.Size = new System.Drawing.Size(253, 26);
            this._lblOrdersTitle.TabIndex = 0;
            this._lblOrdersTitle.Text = "Orders";
            this._lblOrdersTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblOrdersTitle.UseMnemonic = false;
            // 
            // _lblOrdersCaption
            // 
            this._lblOrdersCaption.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOrdersCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblOrdersCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblOrdersCaption.Location = new System.Drawing.Point(253, 0);
            this._lblOrdersCaption.Margin = new System.Windows.Forms.Padding(0);
            this._lblOrdersCaption.Name = "_lblOrdersCaption";
            this._lblOrdersCaption.Size = new System.Drawing.Size(253, 26);
            this._lblOrdersCaption.TabIndex = 1;
            this._lblOrdersCaption.Text = "showing 5 of 10";
            this._lblOrdersCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this._lblOrdersCaption.UseMnemonic = false;
            // 
            // _ordersGridHost
            // 
            this._ordersGridHost.BackColor = System.Drawing.Color.White;
            this._ordersGridHost.Controls.Add(this._gridOrders);
            this._ordersGridHost.Controls.Add(this._lblOrdersEmpty);
            this._ordersGridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._ordersGridHost.Location = new System.Drawing.Point(14, 36);
            this._ordersGridHost.Name = "_ordersGridHost";
            this._ordersGridHost.Size = new System.Drawing.Size(506, 212);
            this._ordersGridHost.TabIndex = 1;
            // 
            // _gridOrders
            // 
            this._gridOrders.AllowUserToAddRows = false;
            this._gridOrders.AllowUserToDeleteRows = false;
            this._gridOrders.AllowUserToResizeRows = false;
            this._gridOrders.BackgroundColor = System.Drawing.Color.White;
            this._gridOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridOrders.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this._gridOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this._gridOrders.ColumnHeadersHeight = 32;
            this._gridOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this._gridOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridOrders.EnableHeadersVisualStyles = false;
            this._gridOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this._gridOrders.Location = new System.Drawing.Point(0, 0);
            this._gridOrders.MultiSelect = false;
            this._gridOrders.Name = "_gridOrders";
            this._gridOrders.ReadOnly = true;
            this._gridOrders.RowHeadersVisible = false;
            this._gridOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._gridOrders.Size = new System.Drawing.Size(506, 212);
            this._gridOrders.TabIndex = 0;
            // 
            // _lblOrdersEmpty
            // 
            this._lblOrdersEmpty.BackColor = System.Drawing.Color.White;
            this._lblOrdersEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblOrdersEmpty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblOrdersEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblOrdersEmpty.Location = new System.Drawing.Point(0, 0);
            this._lblOrdersEmpty.Name = "_lblOrdersEmpty";
            this._lblOrdersEmpty.Size = new System.Drawing.Size(506, 212);
            this._lblOrdersEmpty.TabIndex = 1;
            this._lblOrdersEmpty.Text = "No orders in this period";
            this._lblOrdersEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblOrdersEmpty.UseMnemonic = false;
            this._lblOrdersEmpty.Visible = false;
            // 
            // _rightStack
            // 
            this._rightStack.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this._rightStack.AutoSize = true;
            this._rightStack.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._rightStack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._rightStack.ColumnCount = 1;
            this._rightStack.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rightStack.Controls.Add(this._topItemsCard, 0, 0);
            this._rightStack.Controls.Add(this._branchCard, 0, 1);
            this._rightStack.Location = new System.Drawing.Point(546, 0);
            this._rightStack.Margin = new System.Windows.Forms.Padding(0);
            this._rightStack.Name = "_rightStack";
            this._rightStack.RowCount = 2;
            this._rightStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 168F));
            this._rightStack.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this._rightStack.Size = new System.Drawing.Size(382, 300);
            this._rightStack.TabIndex = 1;
            // 
            // _topItemsCard
            // 
            this._topItemsCard.BackColor = System.Drawing.Color.White;
            this._topItemsCard.Controls.Add(this._topItemsCanvas);
            this._topItemsCard.Controls.Add(this._lblTopItemsTitle);
            this._topItemsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._topItemsCard.Location = new System.Drawing.Point(0, 0);
            this._topItemsCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._topItemsCard.Name = "_topItemsCard";
            this._topItemsCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._topItemsCard.Size = new System.Drawing.Size(382, 156);
            this._topItemsCard.TabIndex = 0;
            // 
            // _lblTopItemsTitle
            // 
            this._lblTopItemsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTopItemsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblTopItemsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblTopItemsTitle.Location = new System.Drawing.Point(14, 10);
            this._lblTopItemsTitle.Name = "_lblTopItemsTitle";
            this._lblTopItemsTitle.Size = new System.Drawing.Size(354, 22);
            this._lblTopItemsTitle.TabIndex = 0;
            this._lblTopItemsTitle.Text = "Top items that day";
            this._lblTopItemsTitle.UseMnemonic = false;
            // 
            // _topItemsCanvas
            // 
            this._topItemsCanvas.BackColor = System.Drawing.Color.White;
            this._topItemsCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._topItemsCanvas.Location = new System.Drawing.Point(14, 32);
            this._topItemsCanvas.Name = "_topItemsCanvas";
            this._topItemsCanvas.Size = new System.Drawing.Size(354, 114);
            this._topItemsCanvas.TabIndex = 1;
            // 
            // _branchCard
            // 
            this._branchCard.BackColor = System.Drawing.Color.White;
            this._branchCard.Controls.Add(this._branchCanvas);
            this._branchCard.Controls.Add(this._lblBranchTitle);
            this._branchCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._branchCard.Location = new System.Drawing.Point(0, 168);
            this._branchCard.Margin = new System.Windows.Forms.Padding(0);
            this._branchCard.Name = "_branchCard";
            this._branchCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._branchCard.Size = new System.Drawing.Size(382, 132);
            this._branchCard.TabIndex = 1;
            // 
            // _lblBranchTitle
            // 
            this._lblBranchTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblBranchTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblBranchTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblBranchTitle.Location = new System.Drawing.Point(14, 10);
            this._lblBranchTitle.Name = "_lblBranchTitle";
            this._lblBranchTitle.Size = new System.Drawing.Size(354, 22);
            this._lblBranchTitle.TabIndex = 0;
            this._lblBranchTitle.Text = "By branch";
            this._lblBranchTitle.UseMnemonic = false;
            // 
            // _branchCanvas
            // 
            this._branchCanvas.BackColor = System.Drawing.Color.White;
            this._branchCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this._branchCanvas.Location = new System.Drawing.Point(14, 32);
            this._branchCanvas.Name = "_branchCanvas";
            this._branchCanvas.Size = new System.Drawing.Size(354, 90);
            this._branchCanvas.TabIndex = 1;
            // 
            // ChartDrilldownDialog
            // 
            this.AcceptButton = this._btnClose;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.CancelButton = this._btnClose;
            this.ClientSize = new System.Drawing.Size(960, 700);
            this.Controls.Add(this._scrollHost);
            this.Controls.Add(this._lblLoading);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChartDrilldownDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Graph Drill-Down";
            this._headerPanel.ResumeLayout(false);
            this._headerTable.ResumeLayout(false);
            this._headerTable.PerformLayout();
            this._headerTextPanel.ResumeLayout(false);
            this._headerNavFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._footerTable.ResumeLayout(false);
            this._scrollHost.ResumeLayout(false);
            this._scrollHost.PerformLayout();
            this._bodyTable.ResumeLayout(false);
            this._bodyTable.PerformLayout();
            this._kpiRow.ResumeLayout(false);
            this._kpiCard1.ResumeLayout(false);
            this._kpiCard2.ResumeLayout(false);
            this._kpiCard3.ResumeLayout(false);
            this._kpiCard4.ResumeLayout(false);
            this._midRow.ResumeLayout(false);
            this._midRow.PerformLayout();
            this._breakdownCard.ResumeLayout(false);
            this._insightCard.ResumeLayout(false);
            this._insightCard.PerformLayout();
            this._bottomRow.ResumeLayout(false);
            this._bottomRow.PerformLayout();
            this._ordersCard.ResumeLayout(false);
            this._ordersHeaderTable.ResumeLayout(false);
            this._ordersGridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridOrders)).EndInit();
            this._rightStack.ResumeLayout(false);
            this._topItemsCard.ResumeLayout(false);
            this._branchCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel _headerPanel;
        private System.Windows.Forms.TableLayoutPanel _headerTable;
        private System.Windows.Forms.TableLayoutPanel _headerTextPanel;
        private System.Windows.Forms.Label _lblGraphTag;
        private System.Windows.Forms.Label _lblTitle;
        private System.Windows.Forms.Label _lblSubtitle;
        private System.Windows.Forms.FlowLayoutPanel _headerNavFlow;
        private System.Windows.Forms.Button _btnCloseX;
        private System.Windows.Forms.Button _btnNext;
        private System.Windows.Forms.Button _btnPrev;
        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.Panel _footerPanel;
        private System.Windows.Forms.TableLayoutPanel _footerTable;
        private System.Windows.Forms.Button _btnViewAll;
        private System.Windows.Forms.Button _btnClose;
        private System.Windows.Forms.Panel _scrollHost;
        private System.Windows.Forms.TableLayoutPanel _bodyTable;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpiCard1;
        private System.Windows.Forms.Label _lblKpi1Title;
        private System.Windows.Forms.Label _lblKpi1Val;
        private System.Windows.Forms.Label _lblKpi1Sub;
        private System.Windows.Forms.Panel _kpiCard2;
        private System.Windows.Forms.Label _lblKpi2Title;
        private System.Windows.Forms.Label _lblKpi2Val;
        private System.Windows.Forms.Label _lblKpi2Sub;
        private System.Windows.Forms.Panel _kpiCard3;
        private System.Windows.Forms.Label _lblKpi3Title;
        private System.Windows.Forms.Label _lblKpi3Val;
        private System.Windows.Forms.Label _lblKpi3Sub;
        private System.Windows.Forms.Panel _kpiCard4;
        private System.Windows.Forms.Label _lblKpi4Title;
        private System.Windows.Forms.Label _lblKpi4Val;
        private System.Windows.Forms.Label _lblKpi4Sub;
        private System.Windows.Forms.TableLayoutPanel _midRow;
        private System.Windows.Forms.Panel _breakdownCard;
        private System.Windows.Forms.Label _lblBreakdownTitle;
        private System.Windows.Forms.Panel _breakdownCanvas;
        private System.Windows.Forms.Panel _insightCard;
        private System.Windows.Forms.Label _lblInsightHeading;
        private System.Windows.Forms.Label _lblInsightText;
        private System.Windows.Forms.TableLayoutPanel _bottomRow;
        private System.Windows.Forms.Panel _ordersCard;
        private System.Windows.Forms.TableLayoutPanel _ordersHeaderTable;
        private System.Windows.Forms.Label _lblOrdersTitle;
        private System.Windows.Forms.Label _lblOrdersCaption;
        private System.Windows.Forms.Panel _ordersGridHost;
        private System.Windows.Forms.DataGridView _gridOrders;
        private System.Windows.Forms.Label _lblOrdersEmpty;
        private System.Windows.Forms.TableLayoutPanel _rightStack;
        private System.Windows.Forms.Panel _topItemsCard;
        private System.Windows.Forms.Label _lblTopItemsTitle;
        private System.Windows.Forms.Panel _topItemsCanvas;
        private System.Windows.Forms.Panel _branchCard;
        private System.Windows.Forms.Label _lblBranchTitle;
        private System.Windows.Forms.Panel _branchCanvas;
    }
}
