namespace Farsight
{
    partial class AdminDashboardView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _root;
        private System.Windows.Forms.Panel _filterCard;
        private System.Windows.Forms.FlowLayoutPanel _filterFlow;
        private System.Windows.Forms.Button _btnDay;
        private System.Windows.Forms.Button _btnWeek;
        private System.Windows.Forms.Button _btnMonth;
        private System.Windows.Forms.Button _btnYear;
        private System.Windows.Forms.Button _btnCustom;
        private System.Windows.Forms.Label _lblFrom;
        private System.Windows.Forms.DateTimePicker _dtpFrom;
        private System.Windows.Forms.Label _lblTo;
        private System.Windows.Forms.DateTimePicker _dtpTo;
        private System.Windows.Forms.Label _lblBranch;
        private System.Windows.Forms.ComboBox _cboBranch;

        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpi1, _kpi2, _kpi3, _kpi4, _kpi5;
        private System.Windows.Forms.Label _lblSalesTitle, _lblSalesVal, _lblSalesCmp;
        private System.Windows.Forms.Label _lblOrdersTitle, _lblOrdersVal, _lblOrdersCmp;
        private System.Windows.Forms.Label _lblCustTitle, _lblCustVal, _lblCustCmp;
        private System.Windows.Forms.Label _lblAovTitle, _lblAovVal, _lblAovCmp;
        private System.Windows.Forms.Label _lblRepeatTitle, _lblRepeatVal, _lblRepeatCmp;

        private System.Windows.Forms.Panel _trendCard;
        private System.Windows.Forms.Panel _trendHost;
        private System.Windows.Forms.Label _lblTrendPreview;

        private System.Windows.Forms.TableLayoutPanel _botRow;
        private System.Windows.Forms.Panel _bestCard;
        private System.Windows.Forms.Panel _bestHost;
        private System.Windows.Forms.Label _lblBestPreview;
        private System.Windows.Forms.Panel _lowCard;
        private System.Windows.Forms.Panel _lowHost;
        private System.Windows.Forms.Label _lblLowPreview;

        private System.Windows.Forms.TableLayoutPanel _triRow;
        private System.Windows.Forms.Panel _branchCard;
        private System.Windows.Forms.Panel _branchHost;
        private System.Windows.Forms.Label _lblBranchPreview;
        private System.Windows.Forms.Panel _catCard;
        private System.Windows.Forms.Panel _catHost;
        private System.Windows.Forms.Label _lblCatPreview;
        private System.Windows.Forms.Panel _newRetCard;
        private System.Windows.Forms.Panel _newRetHost;
        private System.Windows.Forms.Label _lblNewRetPreview;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._lblLoading = new System.Windows.Forms.Label();
            this._root = new System.Windows.Forms.TableLayoutPanel();
            this._filterCard = new System.Windows.Forms.Panel();
            this._filterFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnDay = new System.Windows.Forms.Button();
            this._btnWeek = new System.Windows.Forms.Button();
            this._btnMonth = new System.Windows.Forms.Button();
            this._btnYear = new System.Windows.Forms.Button();
            this._btnCustom = new System.Windows.Forms.Button();
            this._lblFrom = new System.Windows.Forms.Label();
            this._dtpFrom = new System.Windows.Forms.DateTimePicker();
            this._lblTo = new System.Windows.Forms.Label();
            this._dtpTo = new System.Windows.Forms.DateTimePicker();
            this._lblBranch = new System.Windows.Forms.Label();
            this._cboBranch = new System.Windows.Forms.ComboBox();
            this._kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this._kpi1 = new System.Windows.Forms.Panel();
            this._lblSalesCmp = new System.Windows.Forms.Label();
            this._lblSalesVal = new System.Windows.Forms.Label();
            this._lblSalesTitle = new System.Windows.Forms.Label();
            this._kpi2 = new System.Windows.Forms.Panel();
            this._lblOrdersCmp = new System.Windows.Forms.Label();
            this._lblOrdersVal = new System.Windows.Forms.Label();
            this._lblOrdersTitle = new System.Windows.Forms.Label();
            this._kpi3 = new System.Windows.Forms.Panel();
            this._lblCustCmp = new System.Windows.Forms.Label();
            this._lblCustVal = new System.Windows.Forms.Label();
            this._lblCustTitle = new System.Windows.Forms.Label();
            this._kpi4 = new System.Windows.Forms.Panel();
            this._lblAovCmp = new System.Windows.Forms.Label();
            this._lblAovVal = new System.Windows.Forms.Label();
            this._lblAovTitle = new System.Windows.Forms.Label();
            this._kpi5 = new System.Windows.Forms.Panel();
            this._lblRepeatCmp = new System.Windows.Forms.Label();
            this._lblRepeatVal = new System.Windows.Forms.Label();
            this._lblRepeatTitle = new System.Windows.Forms.Label();
            this._trendCard = new System.Windows.Forms.Panel();
            this._trendHost = new System.Windows.Forms.Panel();
            this._lblTrendPreview = new System.Windows.Forms.Label();
            this._botRow = new System.Windows.Forms.TableLayoutPanel();
            this._bestCard = new System.Windows.Forms.Panel();
            this._bestHost = new System.Windows.Forms.Panel();
            this._lblBestPreview = new System.Windows.Forms.Label();
            this._lowCard = new System.Windows.Forms.Panel();
            this._lowHost = new System.Windows.Forms.Panel();
            this._lblLowPreview = new System.Windows.Forms.Label();
            this._triRow = new System.Windows.Forms.TableLayoutPanel();
            this._branchCard = new System.Windows.Forms.Panel();
            this._branchHost = new System.Windows.Forms.Panel();
            this._lblBranchPreview = new System.Windows.Forms.Label();
            this._catCard = new System.Windows.Forms.Panel();
            this._catHost = new System.Windows.Forms.Panel();
            this._lblCatPreview = new System.Windows.Forms.Label();
            this._newRetCard = new System.Windows.Forms.Panel();
            this._newRetHost = new System.Windows.Forms.Panel();
            this._lblNewRetPreview = new System.Windows.Forms.Label();
            this._root.SuspendLayout();
            this._filterCard.SuspendLayout();
            this._filterFlow.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpi1.SuspendLayout();
            this._kpi2.SuspendLayout();
            this._kpi3.SuspendLayout();
            this._kpi4.SuspendLayout();
            this._kpi5.SuspendLayout();
            this._trendCard.SuspendLayout();
            this._trendHost.SuspendLayout();
            this._botRow.SuspendLayout();
            this._bestCard.SuspendLayout();
            this._bestHost.SuspendLayout();
            this._lowCard.SuspendLayout();
            this._lowHost.SuspendLayout();
            this._triRow.SuspendLayout();
            this._branchCard.SuspendLayout();
            this._branchHost.SuspendLayout();
            this._catCard.SuspendLayout();
            this._catHost.SuspendLayout();
            this._newRetCard.SuspendLayout();
            this._newRetHost.SuspendLayout();
            this.SuspendLayout();
            // 
            // _lblLoading
            // 
            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._lblLoading.Location = new System.Drawing.Point(0, 0);
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Size = new System.Drawing.Size(1060, 24);
            this._lblLoading.TabIndex = 1;
            this._lblLoading.Text = "Loading BI dashboard...";
            this._lblLoading.Visible = false;
            // 
            // _root
            // 
            this._root.AutoSize = true;
            this._root.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._root.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._root.ColumnCount = 1;
            this._root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._root.Controls.Add(this._filterCard, 0, 0);
            this._root.Controls.Add(this._kpiRow, 0, 1);
            this._root.Controls.Add(this._trendCard, 0, 2);
            this._root.Controls.Add(this._botRow, 0, 3);
            this._root.Controls.Add(this._triRow, 0, 4);
            this._root.Dock = System.Windows.Forms.DockStyle.Top;
            this._root.Location = new System.Drawing.Point(0, 24);
            this._root.Name = "_root";
            this._root.RowCount = 5;
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 64F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 132F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 270F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 330F));
            this._root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this._root.Size = new System.Drawing.Size(1060, 1096);
            this._root.TabIndex = 0;
            // 
            // _filterCard
            // 
            this._filterCard.BackColor = System.Drawing.Color.White;
            this._filterCard.Controls.Add(this._filterFlow);
            this._filterCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._filterCard.Location = new System.Drawing.Point(0, 0);
            this._filterCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._filterCard.Name = "_filterCard";
            this._filterCard.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._filterCard.Size = new System.Drawing.Size(1060, 52);
            this._filterCard.TabIndex = 0;
            // 
            // _filterFlow
            // 
            this._filterFlow.BackColor = System.Drawing.Color.White;
            this._filterFlow.Controls.Add(this._btnDay);
            this._filterFlow.Controls.Add(this._btnWeek);
            this._filterFlow.Controls.Add(this._btnMonth);
            this._filterFlow.Controls.Add(this._btnYear);
            this._filterFlow.Controls.Add(this._btnCustom);
            this._filterFlow.Controls.Add(this._lblFrom);
            this._filterFlow.Controls.Add(this._dtpFrom);
            this._filterFlow.Controls.Add(this._lblTo);
            this._filterFlow.Controls.Add(this._dtpTo);
            this._filterFlow.Controls.Add(this._lblBranch);
            this._filterFlow.Controls.Add(this._cboBranch);
            this._filterFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._filterFlow.Location = new System.Drawing.Point(12, 8);
            this._filterFlow.Name = "_filterFlow";
            this._filterFlow.Size = new System.Drawing.Size(1036, 36);
            this._filterFlow.TabIndex = 0;
            this._filterFlow.WrapContents = false;
            // 
            // _btnDay
            // 
            this._btnDay.BackColor = System.Drawing.Color.White;
            this._btnDay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDay.Location = new System.Drawing.Point(0, 3);
            this._btnDay.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnDay.Name = "_btnDay";
            this._btnDay.Size = new System.Drawing.Size(60, 30);
            this._btnDay.TabIndex = 0;
            this._btnDay.Text = "Day";
            this._btnDay.UseVisualStyleBackColor = false;
            // 
            // _btnWeek
            // 
            this._btnWeek.BackColor = System.Drawing.Color.White;
            this._btnWeek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnWeek.Location = new System.Drawing.Point(66, 3);
            this._btnWeek.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnWeek.Name = "_btnWeek";
            this._btnWeek.Size = new System.Drawing.Size(60, 30);
            this._btnWeek.TabIndex = 1;
            this._btnWeek.Text = "Week";
            this._btnWeek.UseVisualStyleBackColor = false;
            // 
            // _btnMonth
            // 
            this._btnMonth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnMonth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnMonth.ForeColor = System.Drawing.Color.White;
            this._btnMonth.Location = new System.Drawing.Point(132, 3);
            this._btnMonth.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnMonth.Name = "_btnMonth";
            this._btnMonth.Size = new System.Drawing.Size(66, 30);
            this._btnMonth.TabIndex = 2;
            this._btnMonth.Text = "Month";
            this._btnMonth.UseVisualStyleBackColor = false;
            // 
            // _btnYear
            // 
            this._btnYear.BackColor = System.Drawing.Color.White;
            this._btnYear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnYear.Location = new System.Drawing.Point(204, 3);
            this._btnYear.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
            this._btnYear.Name = "_btnYear";
            this._btnYear.Size = new System.Drawing.Size(60, 30);
            this._btnYear.TabIndex = 3;
            this._btnYear.Text = "Year";
            this._btnYear.UseVisualStyleBackColor = false;
            // 
            // _btnCustom
            // 
            this._btnCustom.BackColor = System.Drawing.Color.White;
            this._btnCustom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCustom.Location = new System.Drawing.Point(270, 3);
            this._btnCustom.Margin = new System.Windows.Forms.Padding(0, 3, 12, 0);
            this._btnCustom.Name = "_btnCustom";
            this._btnCustom.Size = new System.Drawing.Size(72, 30);
            this._btnCustom.TabIndex = 4;
            this._btnCustom.Text = "Custom";
            this._btnCustom.UseVisualStyleBackColor = false;
            // 
            // _lblFrom
            // 
            this._lblFrom.AutoSize = true;
            this._lblFrom.Location = new System.Drawing.Point(357, 0);
            this._lblFrom.Name = "_lblFrom";
            this._lblFrom.Padding = new System.Windows.Forms.Padding(4, 9, 4, 0);
            this._lblFrom.Size = new System.Drawing.Size(49, 25);
            this._lblFrom.TabIndex = 5;
            this._lblFrom.Text = "From:";
            // 
            // _dtpFrom
            // 
            this._dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpFrom.Location = new System.Drawing.Point(409, 4);
            this._dtpFrom.Margin = new System.Windows.Forms.Padding(0, 4, 8, 0);
            this._dtpFrom.Name = "_dtpFrom";
            this._dtpFrom.Size = new System.Drawing.Size(104, 22);
            this._dtpFrom.TabIndex = 6;
            // 
            // _lblTo
            // 
            this._lblTo.AutoSize = true;
            this._lblTo.Location = new System.Drawing.Point(524, 0);
            this._lblTo.Name = "_lblTo";
            this._lblTo.Padding = new System.Windows.Forms.Padding(4, 9, 4, 0);
            this._lblTo.Size = new System.Drawing.Size(35, 25);
            this._lblTo.TabIndex = 7;
            this._lblTo.Text = "To:";
            // 
            // _dtpTo
            // 
            this._dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpTo.Location = new System.Drawing.Point(562, 4);
            this._dtpTo.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this._dtpTo.Name = "_dtpTo";
            this._dtpTo.Size = new System.Drawing.Size(104, 22);
            this._dtpTo.TabIndex = 8;
            // 
            // _lblBranch
            // 
            this._lblBranch.AutoSize = true;
            this._lblBranch.Location = new System.Drawing.Point(679, 0);
            this._lblBranch.Name = "_lblBranch";
            this._lblBranch.Padding = new System.Windows.Forms.Padding(4, 9, 4, 0);
            this._lblBranch.Size = new System.Drawing.Size(60, 25);
            this._lblBranch.TabIndex = 9;
            this._lblBranch.Text = "Branch:";
            // 
            // _cboBranch
            // 
            this._cboBranch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboBranch.Location = new System.Drawing.Point(742, 4);
            this._cboBranch.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._cboBranch.Name = "_cboBranch";
            this._cboBranch.Size = new System.Drawing.Size(170, 24);
            this._cboBranch.TabIndex = 10;
            // 
            // _kpiRow
            // 
            this._kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._kpiRow.ColumnCount = 9;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 12F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this._kpiRow.Controls.Add(this._kpi1, 0, 0);
            this._kpiRow.Controls.Add(this._kpi2, 2, 0);
            this._kpiRow.Controls.Add(this._kpi3, 4, 0);
            this._kpiRow.Controls.Add(this._kpi4, 6, 0);
            this._kpiRow.Controls.Add(this._kpi5, 8, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Location = new System.Drawing.Point(0, 64);
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiRow.Size = new System.Drawing.Size(1060, 118);
            this._kpiRow.TabIndex = 1;
            // 
            // _kpi1
            // 
            this._kpi1.BackColor = System.Drawing.Color.White;
            this._kpi1.Controls.Add(this._lblSalesCmp);
            this._kpi1.Controls.Add(this._lblSalesVal);
            this._kpi1.Controls.Add(this._lblSalesTitle);
            this._kpi1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi1.Location = new System.Drawing.Point(3, 3);
            this._kpi1.Name = "_kpi1";
            this._kpi1.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this._kpi1.Size = new System.Drawing.Size(196, 112);
            this._kpi1.TabIndex = 0;
            // 
            // _lblSalesCmp
            // 
            this._lblSalesCmp.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesCmp.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSalesCmp.Location = new System.Drawing.Point(14, 72);
            this._lblSalesCmp.Name = "_lblSalesCmp";
            this._lblSalesCmp.Size = new System.Drawing.Size(168, 20);
            this._lblSalesCmp.TabIndex = 0;
            this._lblSalesCmp.Text = "vs prev period";
            // 
            // _lblSalesVal
            // 
            this._lblSalesVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblSalesVal.Location = new System.Drawing.Point(14, 30);
            this._lblSalesVal.Name = "_lblSalesVal";
            this._lblSalesVal.Size = new System.Drawing.Size(168, 42);
            this._lblSalesVal.TabIndex = 1;
            this._lblSalesVal.Text = "₱0.00";
            // 
            // _lblSalesTitle
            // 
            this._lblSalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblSalesTitle.Location = new System.Drawing.Point(14, 10);
            this._lblSalesTitle.Name = "_lblSalesTitle";
            this._lblSalesTitle.Size = new System.Drawing.Size(168, 20);
            this._lblSalesTitle.TabIndex = 2;
            this._lblSalesTitle.Text = "TOTAL SALES";
            // 
            // _kpi2
            // 
            this._kpi2.BackColor = System.Drawing.Color.White;
            this._kpi2.Controls.Add(this._lblOrdersCmp);
            this._kpi2.Controls.Add(this._lblOrdersVal);
            this._kpi2.Controls.Add(this._lblOrdersTitle);
            this._kpi2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi2.Location = new System.Drawing.Point(217, 3);
            this._kpi2.Name = "_kpi2";
            this._kpi2.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this._kpi2.Size = new System.Drawing.Size(196, 112);
            this._kpi2.TabIndex = 1;
            // 
            // _lblOrdersCmp
            // 
            this._lblOrdersCmp.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersCmp.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblOrdersCmp.Location = new System.Drawing.Point(14, 72);
            this._lblOrdersCmp.Name = "_lblOrdersCmp";
            this._lblOrdersCmp.Size = new System.Drawing.Size(168, 20);
            this._lblOrdersCmp.TabIndex = 0;
            this._lblOrdersCmp.Text = "vs prev period";
            // 
            // _lblOrdersVal
            // 
            this._lblOrdersVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblOrdersVal.Location = new System.Drawing.Point(14, 30);
            this._lblOrdersVal.Name = "_lblOrdersVal";
            this._lblOrdersVal.Size = new System.Drawing.Size(168, 42);
            this._lblOrdersVal.TabIndex = 1;
            this._lblOrdersVal.Text = "0";
            // 
            // _lblOrdersTitle
            // 
            this._lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblOrdersTitle.Location = new System.Drawing.Point(14, 10);
            this._lblOrdersTitle.Name = "_lblOrdersTitle";
            this._lblOrdersTitle.Size = new System.Drawing.Size(168, 20);
            this._lblOrdersTitle.TabIndex = 2;
            this._lblOrdersTitle.Text = "ORDERS";
            // 
            // _kpi3
            // 
            this._kpi3.BackColor = System.Drawing.Color.White;
            this._kpi3.Controls.Add(this._lblCustCmp);
            this._kpi3.Controls.Add(this._lblCustVal);
            this._kpi3.Controls.Add(this._lblCustTitle);
            this._kpi3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi3.Location = new System.Drawing.Point(431, 3);
            this._kpi3.Name = "_kpi3";
            this._kpi3.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this._kpi3.Size = new System.Drawing.Size(196, 112);
            this._kpi3.TabIndex = 2;
            // 
            // _lblCustCmp
            // 
            this._lblCustCmp.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustCmp.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblCustCmp.Location = new System.Drawing.Point(14, 72);
            this._lblCustCmp.Name = "_lblCustCmp";
            this._lblCustCmp.Size = new System.Drawing.Size(168, 20);
            this._lblCustCmp.TabIndex = 0;
            this._lblCustCmp.Text = "vs prev period";
            // 
            // _lblCustVal
            // 
            this._lblCustVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblCustVal.Location = new System.Drawing.Point(14, 30);
            this._lblCustVal.Name = "_lblCustVal";
            this._lblCustVal.Size = new System.Drawing.Size(168, 42);
            this._lblCustVal.TabIndex = 1;
            this._lblCustVal.Text = "0";
            // 
            // _lblCustTitle
            // 
            this._lblCustTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblCustTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblCustTitle.Location = new System.Drawing.Point(14, 10);
            this._lblCustTitle.Name = "_lblCustTitle";
            this._lblCustTitle.Size = new System.Drawing.Size(168, 20);
            this._lblCustTitle.TabIndex = 2;
            this._lblCustTitle.Text = "CUSTOMERS";
            // 
            // _kpi4
            // 
            this._kpi4.BackColor = System.Drawing.Color.White;
            this._kpi4.Controls.Add(this._lblAovCmp);
            this._kpi4.Controls.Add(this._lblAovVal);
            this._kpi4.Controls.Add(this._lblAovTitle);
            this._kpi4.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi4.Location = new System.Drawing.Point(645, 3);
            this._kpi4.Name = "_kpi4";
            this._kpi4.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this._kpi4.Size = new System.Drawing.Size(196, 112);
            this._kpi4.TabIndex = 3;
            // 
            // _lblAovCmp
            // 
            this._lblAovCmp.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAovCmp.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblAovCmp.Location = new System.Drawing.Point(14, 72);
            this._lblAovCmp.Name = "_lblAovCmp";
            this._lblAovCmp.Size = new System.Drawing.Size(168, 20);
            this._lblAovCmp.TabIndex = 0;
            this._lblAovCmp.Text = "vs prev period";
            // 
            // _lblAovVal
            // 
            this._lblAovVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAovVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblAovVal.Location = new System.Drawing.Point(14, 30);
            this._lblAovVal.Name = "_lblAovVal";
            this._lblAovVal.Size = new System.Drawing.Size(168, 42);
            this._lblAovVal.TabIndex = 1;
            this._lblAovVal.Text = "₱0.00";
            // 
            // _lblAovTitle
            // 
            this._lblAovTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblAovTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblAovTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblAovTitle.Location = new System.Drawing.Point(14, 10);
            this._lblAovTitle.Name = "_lblAovTitle";
            this._lblAovTitle.Size = new System.Drawing.Size(168, 20);
            this._lblAovTitle.TabIndex = 2;
            this._lblAovTitle.Text = "AVG ORDER VALUE";
            // 
            // _kpi5
            // 
            this._kpi5.BackColor = System.Drawing.Color.White;
            this._kpi5.Controls.Add(this._lblRepeatCmp);
            this._kpi5.Controls.Add(this._lblRepeatVal);
            this._kpi5.Controls.Add(this._lblRepeatTitle);
            this._kpi5.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpi5.Location = new System.Drawing.Point(859, 3);
            this._kpi5.Name = "_kpi5";
            this._kpi5.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this._kpi5.Size = new System.Drawing.Size(198, 112);
            this._kpi5.TabIndex = 4;
            // 
            // _lblRepeatCmp
            // 
            this._lblRepeatCmp.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRepeatCmp.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblRepeatCmp.Location = new System.Drawing.Point(14, 72);
            this._lblRepeatCmp.Name = "_lblRepeatCmp";
            this._lblRepeatCmp.Size = new System.Drawing.Size(170, 20);
            this._lblRepeatCmp.TabIndex = 0;
            this._lblRepeatCmp.Text = "vs prev period";
            // 
            // _lblRepeatVal
            // 
            this._lblRepeatVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRepeatVal.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this._lblRepeatVal.Location = new System.Drawing.Point(14, 30);
            this._lblRepeatVal.Name = "_lblRepeatVal";
            this._lblRepeatVal.Size = new System.Drawing.Size(170, 42);
            this._lblRepeatVal.TabIndex = 1;
            this._lblRepeatVal.Text = "0.0%";
            // 
            // _lblRepeatTitle
            // 
            this._lblRepeatTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRepeatTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblRepeatTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblRepeatTitle.Location = new System.Drawing.Point(14, 10);
            this._lblRepeatTitle.Name = "_lblRepeatTitle";
            this._lblRepeatTitle.Size = new System.Drawing.Size(170, 20);
            this._lblRepeatTitle.TabIndex = 2;
            this._lblRepeatTitle.Text = "REPEAT RATE";
            // 
            // _trendCard
            // 
            this._trendCard.BackColor = System.Drawing.Color.White;
            this._trendCard.Controls.Add(this._trendHost);
            this._trendCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._trendCard.Location = new System.Drawing.Point(0, 196);
            this._trendCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._trendCard.Name = "_trendCard";
            this._trendCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._trendCard.Size = new System.Drawing.Size(1060, 256);
            this._trendCard.TabIndex = 2;
            // 
            // _trendHost
            // 
            this._trendHost.BackColor = System.Drawing.Color.White;
            this._trendHost.Controls.Add(this._lblTrendPreview);
            this._trendHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._trendHost.Location = new System.Drawing.Point(16, 12);
            this._trendHost.Name = "_trendHost";
            this._trendHost.Size = new System.Drawing.Size(1028, 232);
            this._trendHost.TabIndex = 0;
            // 
            // _lblTrendPreview
            // 
            this._lblTrendPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblTrendPreview.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._lblTrendPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblTrendPreview.Location = new System.Drawing.Point(0, 0);
            this._lblTrendPreview.Name = "_lblTrendPreview";
            this._lblTrendPreview.Size = new System.Drawing.Size(1028, 232);
            this._lblTrendPreview.TabIndex = 0;
            this._lblTrendPreview.Text = "Sales Trend (Line Chart)";
            this._lblTrendPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _botRow
            // 
            this._botRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._botRow.ColumnCount = 3;
            this._botRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._botRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._botRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._botRow.Controls.Add(this._bestCard, 0, 0);
            this._botRow.Controls.Add(this._lowCard, 2, 0);
            this._botRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._botRow.Location = new System.Drawing.Point(0, 466);
            this._botRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._botRow.Name = "_botRow";
            this._botRow.RowCount = 1;
            this._botRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._botRow.Size = new System.Drawing.Size(1060, 316);
            this._botRow.TabIndex = 3;
            // 
            // _bestCard
            // 
            this._bestCard.BackColor = System.Drawing.Color.White;
            this._bestCard.Controls.Add(this._bestHost);
            this._bestCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bestCard.Location = new System.Drawing.Point(3, 3);
            this._bestCard.Name = "_bestCard";
            this._bestCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._bestCard.Size = new System.Drawing.Size(517, 310);
            this._bestCard.TabIndex = 0;
            // 
            // _bestHost
            // 
            this._bestHost.BackColor = System.Drawing.Color.White;
            this._bestHost.Controls.Add(this._lblBestPreview);
            this._bestHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bestHost.Location = new System.Drawing.Point(16, 12);
            this._bestHost.Name = "_bestHost";
            this._bestHost.Size = new System.Drawing.Size(485, 286);
            this._bestHost.TabIndex = 0;
            // 
            // _lblBestPreview
            // 
            this._lblBestPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblBestPreview.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._lblBestPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblBestPreview.Location = new System.Drawing.Point(0, 0);
            this._lblBestPreview.Name = "_lblBestPreview";
            this._lblBestPreview.Size = new System.Drawing.Size(485, 286);
            this._lblBestPreview.TabIndex = 0;
            this._lblBestPreview.Text = "Best Sellers (Top 5 Horizontal Bar Chart)";
            this._lblBestPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lowCard
            // 
            this._lowCard.BackColor = System.Drawing.Color.White;
            this._lowCard.Controls.Add(this._lowHost);
            this._lowCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lowCard.Location = new System.Drawing.Point(540, 3);
            this._lowCard.Name = "_lowCard";
            this._lowCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this._lowCard.Size = new System.Drawing.Size(517, 310);
            this._lowCard.TabIndex = 1;
            // 
            // _lowHost
            // 
            this._lowHost.BackColor = System.Drawing.Color.White;
            this._lowHost.Controls.Add(this._lblLowPreview);
            this._lowHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lowHost.Location = new System.Drawing.Point(16, 12);
            this._lowHost.Name = "_lowHost";
            this._lowHost.Size = new System.Drawing.Size(485, 286);
            this._lowHost.TabIndex = 0;
            // 
            // _lblLowPreview
            // 
            this._lblLowPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblLowPreview.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._lblLowPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblLowPreview.Location = new System.Drawing.Point(0, 0);
            this._lblLowPreview.Name = "_lblLowPreview";
            this._lblLowPreview.Size = new System.Drawing.Size(485, 286);
            this._lblLowPreview.TabIndex = 0;
            this._lblLowPreview.Text = "Lowest Sellers (Bottom 5 Horizontal Bar Chart)";
            this._lblLowPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblLowPreview.Click += new System.EventHandler(this._lblLowPreview_Click);
            // 
            // _triRow
            // 
            this._triRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._triRow.ColumnCount = 5;
            this._triRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._triRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._triRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._triRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._triRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this._triRow.Controls.Add(this._branchCard, 0, 0);
            this._triRow.Controls.Add(this._catCard, 2, 0);
            this._triRow.Controls.Add(this._newRetCard, 4, 0);
            this._triRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._triRow.Location = new System.Drawing.Point(3, 799);
            this._triRow.Name = "_triRow";
            this._triRow.RowCount = 1;
            this._triRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._triRow.Size = new System.Drawing.Size(1054, 294);
            this._triRow.TabIndex = 4;
            // 
            // _branchCard
            // 
            this._branchCard.BackColor = System.Drawing.Color.White;
            this._branchCard.Controls.Add(this._branchHost);
            this._branchCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._branchCard.Location = new System.Drawing.Point(3, 3);
            this._branchCard.Name = "_branchCard";
            this._branchCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._branchCard.Size = new System.Drawing.Size(335, 288);
            this._branchCard.TabIndex = 0;
            // 
            // _branchHost
            // 
            this._branchHost.BackColor = System.Drawing.Color.White;
            this._branchHost.Controls.Add(this._lblBranchPreview);
            this._branchHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._branchHost.Location = new System.Drawing.Point(14, 10);
            this._branchHost.Name = "_branchHost";
            this._branchHost.Size = new System.Drawing.Size(307, 268);
            this._branchHost.TabIndex = 0;
            // 
            // _lblBranchPreview
            // 
            this._lblBranchPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblBranchPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblBranchPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblBranchPreview.Location = new System.Drawing.Point(0, 0);
            this._lblBranchPreview.Name = "_lblBranchPreview";
            this._lblBranchPreview.Size = new System.Drawing.Size(307, 268);
            this._lblBranchPreview.TabIndex = 0;
            this._lblBranchPreview.Text = "Sales by Branch (Bar Chart)";
            this._lblBranchPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _catCard
            // 
            this._catCard.BackColor = System.Drawing.Color.White;
            this._catCard.Controls.Add(this._catHost);
            this._catCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._catCard.Location = new System.Drawing.Point(358, 3);
            this._catCard.Name = "_catCard";
            this._catCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._catCard.Size = new System.Drawing.Size(335, 288);
            this._catCard.TabIndex = 1;
            // 
            // _catHost
            // 
            this._catHost.BackColor = System.Drawing.Color.White;
            this._catHost.Controls.Add(this._lblCatPreview);
            this._catHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._catHost.Location = new System.Drawing.Point(14, 10);
            this._catHost.Name = "_catHost";
            this._catHost.Size = new System.Drawing.Size(307, 268);
            this._catHost.TabIndex = 0;
            // 
            // _lblCatPreview
            // 
            this._lblCatPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblCatPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblCatPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblCatPreview.Location = new System.Drawing.Point(0, 0);
            this._lblCatPreview.Name = "_lblCatPreview";
            this._lblCatPreview.Size = new System.Drawing.Size(307, 268);
            this._lblCatPreview.TabIndex = 0;
            this._lblCatPreview.Text = "Sales share by product (Donut Chart)";
            this._lblCatPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _newRetCard
            // 
            this._newRetCard.BackColor = System.Drawing.Color.White;
            this._newRetCard.Controls.Add(this._newRetHost);
            this._newRetCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._newRetCard.Location = new System.Drawing.Point(713, 3);
            this._newRetCard.Name = "_newRetCard";
            this._newRetCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this._newRetCard.Size = new System.Drawing.Size(338, 288);
            this._newRetCard.TabIndex = 2;
            // 
            // _newRetHost
            // 
            this._newRetHost.BackColor = System.Drawing.Color.White;
            this._newRetHost.Controls.Add(this._lblNewRetPreview);
            this._newRetHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._newRetHost.Location = new System.Drawing.Point(14, 10);
            this._newRetHost.Name = "_newRetHost";
            this._newRetHost.Size = new System.Drawing.Size(310, 268);
            this._newRetHost.TabIndex = 0;
            // 
            // _lblNewRetPreview
            // 
            this._lblNewRetPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblNewRetPreview.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this._lblNewRetPreview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblNewRetPreview.Location = new System.Drawing.Point(0, 0);
            this._lblNewRetPreview.Name = "_lblNewRetPreview";
            this._lblNewRetPreview.Size = new System.Drawing.Size(310, 268);
            this._lblNewRetPreview.TabIndex = 0;
            this._lblNewRetPreview.Text = "New vs Returning Customers (Line Chart)";
            this._lblNewRetPreview.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AdminDashboardView
            // 
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this._root);
            this.Controls.Add(this._lblLoading);
            this.Name = "AdminDashboardView";
            this.Size = new System.Drawing.Size(1060, 1120);
            this._root.ResumeLayout(false);
            this._filterCard.ResumeLayout(false);
            this._filterFlow.ResumeLayout(false);
            this._filterFlow.PerformLayout();
            this._kpiRow.ResumeLayout(false);
            this._kpi1.ResumeLayout(false);
            this._kpi2.ResumeLayout(false);
            this._kpi3.ResumeLayout(false);
            this._kpi4.ResumeLayout(false);
            this._kpi5.ResumeLayout(false);
            this._trendCard.ResumeLayout(false);
            this._trendHost.ResumeLayout(false);
            this._botRow.ResumeLayout(false);
            this._bestCard.ResumeLayout(false);
            this._bestHost.ResumeLayout(false);
            this._lowCard.ResumeLayout(false);
            this._lowHost.ResumeLayout(false);
            this._triRow.ResumeLayout(false);
            this._branchCard.ResumeLayout(false);
            this._branchHost.ResumeLayout(false);
            this._catCard.ResumeLayout(false);
            this._catHost.ResumeLayout(false);
            this._newRetCard.ResumeLayout(false);
            this._newRetHost.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
