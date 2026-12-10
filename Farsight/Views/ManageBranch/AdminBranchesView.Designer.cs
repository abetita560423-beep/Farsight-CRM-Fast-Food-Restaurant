namespace Farsight
{
    partial class AdminBranchesView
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this._lblLoading = new System.Windows.Forms.Label();
            this._rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this._kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this._kpiCard1 = new System.Windows.Forms.Panel();
            this._lblKpiActiveSub = new System.Windows.Forms.Label();
            this._lblKpiActiveVal = new System.Windows.Forms.Label();
            this._lblKpiActiveTitle = new System.Windows.Forms.Label();
            this._kpiCard2 = new System.Windows.Forms.Panel();
            this._lblKpiTeamSub = new System.Windows.Forms.Label();
            this._lblKpiTeamVal = new System.Windows.Forms.Label();
            this._lblKpiTeamTitle = new System.Windows.Forms.Label();
            this._kpiCard3 = new System.Windows.Forms.Panel();
            this._lblKpiTopSub = new System.Windows.Forms.Label();
            this._lblKpiTopVal = new System.Windows.Forms.Label();
            this._lblKpiTopTitle = new System.Windows.Forms.Label();
            this._mainSplit = new System.Windows.Forms.TableLayoutPanel();
            this._leftCard = new System.Windows.Forms.Panel();
            this._gridBranches = new System.Windows.Forms.DataGridView();
            this._lblEmptyBranches = new System.Windows.Forms.Label();
            this._lblToast = new System.Windows.Forms.Label();
            this._leftToolbar = new System.Windows.Forms.Panel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._lblStatusFilter = new System.Windows.Forms.Label();
            this._cboStatusFilter = new System.Windows.Forms.ComboBox();
            this._btnAddBranch = new System.Windows.Forms.Button();
            this._btnRefresh = new System.Windows.Forms.Button();
            this._rightCard = new System.Windows.Forms.Panel();
            this._gridTeam = new System.Windows.Forms.DataGridView();
            this._lblEmptyTeam = new System.Windows.Forms.Label();
            this._teamHeaderPanel = new System.Windows.Forms.Panel();
            this._lblTeamTitle = new System.Windows.Forms.Label();
            this._btnAssignEmployee = new System.Windows.Forms.Button();
            this._btnRemoveEmployee = new System.Windows.Forms.Button();
            this._detailTopPanel = new System.Windows.Forms.Panel();
            this._crudFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnEditBranch = new System.Windows.Forms.Button();
            this._btnToggleStatus = new System.Windows.Forms.Button();
            this._btnDeleteBranch = new System.Windows.Forms.Button();
            this._lblDetPhone = new System.Windows.Forms.Label();
            this._lblDetManager = new System.Windows.Forms.Label();
            this._pulseRow = new System.Windows.Forms.TableLayoutPanel();
            this._pulseSalesBox = new System.Windows.Forms.Panel();
            this._lblDetSales = new System.Windows.Forms.Label();
            this._lblPulseSalesCap = new System.Windows.Forms.Label();
            this._pulseOrdersBox = new System.Windows.Forms.Panel();
            this._lblDetOrders = new System.Windows.Forms.Label();
            this._lblPulseOrdersCap = new System.Windows.Forms.Label();
            this._lblDetLocation = new System.Windows.Forms.Label();
            this._lblDetName = new System.Windows.Forms.Label();
            this._lblDetStatus = new System.Windows.Forms.Label();
            this._lblDetCode = new System.Windows.Forms.Label();
            this._rootLayout.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpiCard1.SuspendLayout();
            this._kpiCard2.SuspendLayout();
            this._kpiCard3.SuspendLayout();
            this._mainSplit.SuspendLayout();
            this._leftCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridBranches)).BeginInit();
            this._leftToolbar.SuspendLayout();
            this._rightCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridTeam)).BeginInit();
            this._teamHeaderPanel.SuspendLayout();
            this._detailTopPanel.SuspendLayout();
            this._crudFlow.SuspendLayout();
            this._pulseRow.SuspendLayout();
            this._pulseSalesBox.SuspendLayout();
            this._pulseOrdersBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // _lblLoading
            // 
            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._lblLoading.Location = new System.Drawing.Point(0, 0);
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Size = new System.Drawing.Size(1025, 22);
            this._lblLoading.TabIndex = 0;
            this._lblLoading.Text = "Loading branches & team...";
            this._lblLoading.Visible = false;
            // 
            // _rootLayout
            // 
            this._rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._kpiRow, 0, 0);
            this._rootLayout.Controls.Add(this._mainSplit, 0, 1);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Location = new System.Drawing.Point(0, 22);
            this._rootLayout.Name = "_rootLayout";
            this._rootLayout.RowCount = 2;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 114F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Size = new System.Drawing.Size(1025, 844);
            this._rootLayout.TabIndex = 1;
            // 
            // _kpiRow
            // 
            this._kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._kpiRow.ColumnCount = 5;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this._kpiRow.Controls.Add(this._kpiCard1, 0, 0);
            this._kpiRow.Controls.Add(this._kpiCard2, 2, 0);
            this._kpiRow.Controls.Add(this._kpiCard3, 4, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Location = new System.Drawing.Point(0, 0);
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiRow.Size = new System.Drawing.Size(1025, 100);
            this._kpiRow.TabIndex = 0;
            // 
            // _kpiCard1
            // 
            this._kpiCard1.BackColor = System.Drawing.Color.White;
            this._kpiCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard1.Controls.Add(this._lblKpiActiveSub);
            this._kpiCard1.Controls.Add(this._lblKpiActiveVal);
            this._kpiCard1.Controls.Add(this._lblKpiActiveTitle);
            this._kpiCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard1.Location = new System.Drawing.Point(0, 0);
            this._kpiCard1.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard1.Name = "_kpiCard1";
            this._kpiCard1.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpiCard1.Size = new System.Drawing.Size(332, 100);
            this._kpiCard1.TabIndex = 0;
            // 
            // _lblKpiActiveSub
            // 
            this._lblKpiActiveSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiActiveSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblKpiActiveSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblKpiActiveSub.Location = new System.Drawing.Point(16, 66);
            this._lblKpiActiveSub.Name = "_lblKpiActiveSub";
            this._lblKpiActiveSub.Size = new System.Drawing.Size(298, 20);
            this._lblKpiActiveSub.TabIndex = 2;
            this._lblKpiActiveSub.Text = "All branches active";
            // 
            // _lblKpiActiveVal
            // 
            this._lblKpiActiveVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiActiveVal.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this._lblKpiActiveVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpiActiveVal.Location = new System.Drawing.Point(16, 30);
            this._lblKpiActiveVal.Name = "_lblKpiActiveVal";
            this._lblKpiActiveVal.Size = new System.Drawing.Size(298, 36);
            this._lblKpiActiveVal.TabIndex = 1;
            this._lblKpiActiveVal.Text = "0 / 0";
            // 
            // _lblKpiActiveTitle
            // 
            this._lblKpiActiveTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiActiveTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblKpiActiveTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpiActiveTitle.Location = new System.Drawing.Point(16, 12);
            this._lblKpiActiveTitle.Name = "_lblKpiActiveTitle";
            this._lblKpiActiveTitle.Size = new System.Drawing.Size(298, 18);
            this._lblKpiActiveTitle.TabIndex = 0;
            this._lblKpiActiveTitle.Text = "ACTIVE BRANCHES";
            // 
            // _kpiCard2
            // 
            this._kpiCard2.BackColor = System.Drawing.Color.White;
            this._kpiCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard2.Controls.Add(this._lblKpiTeamSub);
            this._kpiCard2.Controls.Add(this._lblKpiTeamVal);
            this._kpiCard2.Controls.Add(this._lblKpiTeamTitle);
            this._kpiCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard2.Location = new System.Drawing.Point(346, 0);
            this._kpiCard2.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard2.Name = "_kpiCard2";
            this._kpiCard2.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpiCard2.Size = new System.Drawing.Size(332, 100);
            this._kpiCard2.TabIndex = 1;
            // 
            // _lblKpiTeamSub
            // 
            this._lblKpiTeamSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTeamSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblKpiTeamSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblKpiTeamSub.Location = new System.Drawing.Point(16, 66);
            this._lblKpiTeamSub.Name = "_lblKpiTeamSub";
            this._lblKpiTeamSub.Size = new System.Drawing.Size(298, 20);
            this._lblKpiTeamSub.TabIndex = 2;
            this._lblKpiTeamSub.Text = "0 unassigned in User Accounts";
            // 
            // _lblKpiTeamVal
            // 
            this._lblKpiTeamVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTeamVal.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this._lblKpiTeamVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpiTeamVal.Location = new System.Drawing.Point(16, 30);
            this._lblKpiTeamVal.Name = "_lblKpiTeamVal";
            this._lblKpiTeamVal.Size = new System.Drawing.Size(298, 36);
            this._lblKpiTeamVal.TabIndex = 1;
            this._lblKpiTeamVal.Text = "0 Assigned";
            // 
            // _lblKpiTeamTitle
            // 
            this._lblKpiTeamTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTeamTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblKpiTeamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpiTeamTitle.Location = new System.Drawing.Point(16, 12);
            this._lblKpiTeamTitle.Name = "_lblKpiTeamTitle";
            this._lblKpiTeamTitle.Size = new System.Drawing.Size(298, 18);
            this._lblKpiTeamTitle.TabIndex = 0;
            this._lblKpiTeamTitle.Text = "ASSIGNED TEAM";
            // 
            // _kpiCard3
            // 
            this._kpiCard3.BackColor = System.Drawing.Color.White;
            this._kpiCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard3.Controls.Add(this._lblKpiTopSub);
            this._kpiCard3.Controls.Add(this._lblKpiTopVal);
            this._kpiCard3.Controls.Add(this._lblKpiTopTitle);
            this._kpiCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard3.Location = new System.Drawing.Point(692, 0);
            this._kpiCard3.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard3.Name = "_kpiCard3";
            this._kpiCard3.Padding = new System.Windows.Forms.Padding(16, 12, 16, 10);
            this._kpiCard3.Size = new System.Drawing.Size(333, 100);
            this._kpiCard3.TabIndex = 2;
            // 
            // _lblKpiTopSub
            // 
            this._lblKpiTopSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTopSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblKpiTopSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblKpiTopSub.Location = new System.Drawing.Point(16, 64);
            this._lblKpiTopSub.Name = "_lblKpiTopSub";
            this._lblKpiTopSub.Size = new System.Drawing.Size(299, 20);
            this._lblKpiTopSub.TabIndex = 2;
            this._lblKpiTopSub.Text = "No sales yet today";
            // 
            // _lblKpiTopVal
            // 
            this._lblKpiTopVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTopVal.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this._lblKpiTopVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblKpiTopVal.Location = new System.Drawing.Point(16, 30);
            this._lblKpiTopVal.Name = "_lblKpiTopVal";
            this._lblKpiTopVal.Size = new System.Drawing.Size(299, 34);
            this._lblKpiTopVal.TabIndex = 1;
            this._lblKpiTopVal.Text = "—";
            // 
            // _lblKpiTopTitle
            // 
            this._lblKpiTopTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblKpiTopTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblKpiTopTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblKpiTopTitle.Location = new System.Drawing.Point(16, 12);
            this._lblKpiTopTitle.Name = "_lblKpiTopTitle";
            this._lblKpiTopTitle.Size = new System.Drawing.Size(299, 18);
            this._lblKpiTopTitle.TabIndex = 0;
            this._lblKpiTopTitle.Text = "TOP BRANCH (TODAY)";
            // 
            // _mainSplit
            // 
            this._mainSplit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._mainSplit.ColumnCount = 3;
            this._mainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this._mainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._mainSplit.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this._mainSplit.Controls.Add(this._leftCard, 0, 0);
            this._mainSplit.Controls.Add(this._rightCard, 2, 0);
            this._mainSplit.Dock = System.Windows.Forms.DockStyle.Fill;
            this._mainSplit.Location = new System.Drawing.Point(0, 114);
            this._mainSplit.Margin = new System.Windows.Forms.Padding(0);
            this._mainSplit.Name = "_mainSplit";
            this._mainSplit.RowCount = 1;
            this._mainSplit.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._mainSplit.Size = new System.Drawing.Size(1025, 730);
            this._mainSplit.TabIndex = 1;
            // 
            // _leftCard
            // 
            this._leftCard.BackColor = System.Drawing.Color.White;
            this._leftCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._leftCard.Controls.Add(this._gridBranches);
            this._leftCard.Controls.Add(this._lblEmptyBranches);
            this._leftCard.Controls.Add(this._lblToast);
            this._leftCard.Controls.Add(this._leftToolbar);
            this._leftCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._leftCard.Location = new System.Drawing.Point(0, 0);
            this._leftCard.Margin = new System.Windows.Forms.Padding(0);
            this._leftCard.Name = "_leftCard";
            this._leftCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this._leftCard.Size = new System.Drawing.Size(606, 730);
            this._leftCard.TabIndex = 0;
            // 
            // _gridBranches
            // 
            this._gridBranches.BackgroundColor = System.Drawing.Color.White;
            this._gridBranches.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridBranches.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._gridBranches.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridBranches.Location = new System.Drawing.Point(16, 58);
            this._gridBranches.Name = "_gridBranches";
            this._gridBranches.RowHeadersWidth = 51;
            this._gridBranches.Size = new System.Drawing.Size(572, 656);
            this._gridBranches.TabIndex = 2;
            // 
            // _lblEmptyBranches
            // 
            this._lblEmptyBranches.BackColor = System.Drawing.Color.White;
            this._lblEmptyBranches.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmptyBranches.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblEmptyBranches.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblEmptyBranches.Location = new System.Drawing.Point(16, 58);
            this._lblEmptyBranches.Name = "_lblEmptyBranches";
            this._lblEmptyBranches.Size = new System.Drawing.Size(572, 656);
            this._lblEmptyBranches.TabIndex = 1;
            this._lblEmptyBranches.Text = "No branches match your filter.";
            this._lblEmptyBranches.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmptyBranches.Visible = false;
            // 
            // _lblToast
            // 
            this._lblToast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this._lblToast.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblToast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblToast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this._lblToast.Location = new System.Drawing.Point(16, 58);
            this._lblToast.Name = "_lblToast";
            this._lblToast.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblToast.Size = new System.Drawing.Size(572, 28);
            this._lblToast.TabIndex = 3;
            this._lblToast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblToast.Visible = false;
            // 
            // _leftToolbar
            // 
            this._leftToolbar.BackColor = System.Drawing.Color.White;
            this._leftToolbar.Controls.Add(this._txtSearch);
            this._leftToolbar.Controls.Add(this._lblStatusFilter);
            this._leftToolbar.Controls.Add(this._cboStatusFilter);
            this._leftToolbar.Controls.Add(this._btnAddBranch);
            this._leftToolbar.Controls.Add(this._btnRefresh);
            this._leftToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this._leftToolbar.Location = new System.Drawing.Point(16, 12);
            this._leftToolbar.Name = "_leftToolbar";
            this._leftToolbar.Size = new System.Drawing.Size(572, 46);
            this._leftToolbar.TabIndex = 0;
            // 
            // _txtSearch
            // 
            this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtSearch.Location = new System.Drawing.Point(0, 7);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Size = new System.Drawing.Size(178, 29);
            this._txtSearch.TabIndex = 0;
            // 
            // _lblStatusFilter
            // 
            this._lblStatusFilter.AutoSize = true;
            this._lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblStatusFilter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblStatusFilter.Location = new System.Drawing.Point(186, 11);
            this._lblStatusFilter.Name = "_lblStatusFilter";
            this._lblStatusFilter.Size = new System.Drawing.Size(42, 15);
            this._lblStatusFilter.TabIndex = 4;
            this._lblStatusFilter.Text = "Status:";
            // 
            // _cboStatusFilter
            // 
            this._cboStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboStatusFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._cboStatusFilter.FormattingEnabled = true;
            this._cboStatusFilter.Items.AddRange(new object[] {
            "All",
            "Active",
            "Archived"});
            this._cboStatusFilter.Location = new System.Drawing.Point(232, 7);
            this._cboStatusFilter.Name = "_cboStatusFilter";
            this._cboStatusFilter.Size = new System.Drawing.Size(96, 28);
            this._cboStatusFilter.TabIndex = 1;
            // 
            // _btnAddBranch
            // 
            this._btnAddBranch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAddBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnAddBranch.FlatAppearance.BorderSize = 0;
            this._btnAddBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddBranch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnAddBranch.ForeColor = System.Drawing.Color.White;
            this._btnAddBranch.Location = new System.Drawing.Point(366, 4);
            this._btnAddBranch.Name = "_btnAddBranch";
            this._btnAddBranch.Size = new System.Drawing.Size(118, 32);
            this._btnAddBranch.TabIndex = 2;
            this._btnAddBranch.Text = "+ Add Branch";
            this._btnAddBranch.UseVisualStyleBackColor = false;
            // 
            // _btnRefresh
            // 
            this._btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnRefresh.Location = new System.Drawing.Point(492, 4);
            this._btnRefresh.Name = "_btnRefresh";
            this._btnRefresh.Size = new System.Drawing.Size(80, 32);
            this._btnRefresh.TabIndex = 3;
            this._btnRefresh.Text = "Refresh";
            this._btnRefresh.UseVisualStyleBackColor = false;
            // 
            // _rightCard
            // 
            this._rightCard.BackColor = System.Drawing.Color.White;
            this._rightCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._rightCard.Controls.Add(this._gridTeam);
            this._rightCard.Controls.Add(this._lblEmptyTeam);
            this._rightCard.Controls.Add(this._teamHeaderPanel);
            this._rightCard.Controls.Add(this._detailTopPanel);
            this._rightCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightCard.Location = new System.Drawing.Point(620, 0);
            this._rightCard.Margin = new System.Windows.Forms.Padding(0);
            this._rightCard.Name = "_rightCard";
            this._rightCard.Padding = new System.Windows.Forms.Padding(16, 14, 16, 14);
            this._rightCard.Size = new System.Drawing.Size(405, 730);
            this._rightCard.TabIndex = 1;
            // 
            // _gridTeam
            // 
            this._gridTeam.BackgroundColor = System.Drawing.Color.White;
            this._gridTeam.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridTeam.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._gridTeam.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridTeam.Location = new System.Drawing.Point(16, 308);
            this._gridTeam.Name = "_gridTeam";
            this._gridTeam.RowHeadersWidth = 51;
            this._gridTeam.Size = new System.Drawing.Size(371, 406);
            this._gridTeam.TabIndex = 3;
            // 
            // _lblEmptyTeam
            // 
            this._lblEmptyTeam.BackColor = System.Drawing.Color.White;
            this._lblEmptyTeam.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmptyTeam.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblEmptyTeam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblEmptyTeam.Location = new System.Drawing.Point(16, 308);
            this._lblEmptyTeam.Name = "_lblEmptyTeam";
            this._lblEmptyTeam.Size = new System.Drawing.Size(371, 406);
            this._lblEmptyTeam.TabIndex = 2;
            this._lblEmptyTeam.Text = "No employees assigned to this branch yet.\r\nClick + Assign Staff to add existing t" +
    "eam members.";
            this._lblEmptyTeam.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmptyTeam.Visible = false;
            // 
            // _teamHeaderPanel
            // 
            this._teamHeaderPanel.BackColor = System.Drawing.Color.White;
            this._teamHeaderPanel.Controls.Add(this._lblTeamTitle);
            this._teamHeaderPanel.Controls.Add(this._btnAssignEmployee);
            this._teamHeaderPanel.Controls.Add(this._btnRemoveEmployee);
            this._teamHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._teamHeaderPanel.Location = new System.Drawing.Point(16, 264);
            this._teamHeaderPanel.Name = "_teamHeaderPanel";
            this._teamHeaderPanel.Size = new System.Drawing.Size(371, 44);
            this._teamHeaderPanel.TabIndex = 1;
            // 
            // _lblTeamTitle
            // 
            this._lblTeamTitle.AutoSize = true;
            this._lblTeamTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblTeamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblTeamTitle.Location = new System.Drawing.Point(0, 12);
            this._lblTeamTitle.Name = "_lblTeamTitle";
            this._lblTeamTitle.Size = new System.Drawing.Size(124, 21);
            this._lblTeamTitle.TabIndex = 0;
            this._lblTeamTitle.Text = "Assigned Team";
            // 
            // _btnAssignEmployee
            // 
            this._btnAssignEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAssignEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnAssignEmployee.FlatAppearance.BorderSize = 0;
            this._btnAssignEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAssignEmployee.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnAssignEmployee.ForeColor = System.Drawing.Color.White;
            this._btnAssignEmployee.Location = new System.Drawing.Point(175, 7);
            this._btnAssignEmployee.Name = "_btnAssignEmployee";
            this._btnAssignEmployee.Size = new System.Drawing.Size(114, 28);
            this._btnAssignEmployee.TabIndex = 1;
            this._btnAssignEmployee.Text = "+ Assign Staff";
            this._btnAssignEmployee.UseVisualStyleBackColor = false;
            // 
            // _btnRemoveEmployee
            // 
            this._btnRemoveEmployee.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnRemoveEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._btnRemoveEmployee.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnRemoveEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRemoveEmployee.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnRemoveEmployee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._btnRemoveEmployee.Location = new System.Drawing.Point(295, 7);
            this._btnRemoveEmployee.Name = "_btnRemoveEmployee";
            this._btnRemoveEmployee.Size = new System.Drawing.Size(76, 28);
            this._btnRemoveEmployee.TabIndex = 2;
            this._btnRemoveEmployee.Text = "Remove";
            this._btnRemoveEmployee.UseVisualStyleBackColor = false;
            // 
            // _detailTopPanel
            // 
            this._detailTopPanel.BackColor = System.Drawing.Color.White;
            this._detailTopPanel.Controls.Add(this._crudFlow);
            this._detailTopPanel.Controls.Add(this._lblDetPhone);
            this._detailTopPanel.Controls.Add(this._lblDetManager);
            this._detailTopPanel.Controls.Add(this._pulseRow);
            this._detailTopPanel.Controls.Add(this._lblDetLocation);
            this._detailTopPanel.Controls.Add(this._lblDetName);
            this._detailTopPanel.Controls.Add(this._lblDetStatus);
            this._detailTopPanel.Controls.Add(this._lblDetCode);
            this._detailTopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._detailTopPanel.Location = new System.Drawing.Point(16, 14);
            this._detailTopPanel.Name = "_detailTopPanel";
            this._detailTopPanel.Size = new System.Drawing.Size(371, 250);
            this._detailTopPanel.TabIndex = 0;
            // 
            // _crudFlow
            // 
            this._crudFlow.BackColor = System.Drawing.Color.White;
            this._crudFlow.Controls.Add(this._btnEditBranch);
            this._crudFlow.Controls.Add(this._btnToggleStatus);
            this._crudFlow.Controls.Add(this._btnDeleteBranch);
            this._crudFlow.Location = new System.Drawing.Point(0, 208);
            this._crudFlow.Name = "_crudFlow";
            this._crudFlow.Size = new System.Drawing.Size(374, 36);
            this._crudFlow.TabIndex = 7;
            this._crudFlow.WrapContents = false;
            // 
            // _btnEditBranch
            // 
            this._btnEditBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnEditBranch.FlatAppearance.BorderSize = 0;
            this._btnEditBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditBranch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnEditBranch.ForeColor = System.Drawing.Color.White;
            this._btnEditBranch.Location = new System.Drawing.Point(0, 0);
            this._btnEditBranch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._btnEditBranch.Name = "_btnEditBranch";
            this._btnEditBranch.Size = new System.Drawing.Size(96, 30);
            this._btnEditBranch.TabIndex = 0;
            this._btnEditBranch.Text = "Edit Branch";
            this._btnEditBranch.UseVisualStyleBackColor = false;
            // 
            // _btnToggleStatus
            // 
            this._btnToggleStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._btnToggleStatus.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnToggleStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnToggleStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnToggleStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnToggleStatus.Location = new System.Drawing.Point(104, 0);
            this._btnToggleStatus.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._btnToggleStatus.Name = "_btnToggleStatus";
            this._btnToggleStatus.Size = new System.Drawing.Size(108, 30);
            this._btnToggleStatus.TabIndex = 1;
            this._btnToggleStatus.Text = "Archive";
            this._btnToggleStatus.UseVisualStyleBackColor = false;
            // 
            // _btnDeleteBranch
            // 
            this._btnDeleteBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._btnDeleteBranch.FlatAppearance.BorderSize = 0;
            this._btnDeleteBranch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDeleteBranch.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnDeleteBranch.ForeColor = System.Drawing.Color.White;
            this._btnDeleteBranch.Location = new System.Drawing.Point(220, 0);
            this._btnDeleteBranch.Margin = new System.Windows.Forms.Padding(0);
            this._btnDeleteBranch.Name = "_btnDeleteBranch";
            this._btnDeleteBranch.Size = new System.Drawing.Size(76, 30);
            this._btnDeleteBranch.TabIndex = 2;
            this._btnDeleteBranch.Text = "Archive";
            this._btnDeleteBranch.UseVisualStyleBackColor = false;
            this._btnDeleteBranch.Visible = false;
            // 
            // _lblDetPhone
            // 
            this._lblDetPhone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblDetPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._lblDetPhone.Location = new System.Drawing.Point(0, 178);
            this._lblDetPhone.Name = "_lblDetPhone";
            this._lblDetPhone.Size = new System.Drawing.Size(374, 20);
            this._lblDetPhone.TabIndex = 6;
            this._lblDetPhone.Text = "Contact: —";
            this._lblDetPhone.UseMnemonic = false;
            // 
            // _lblDetManager
            // 
            this._lblDetManager.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblDetManager.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._lblDetManager.Location = new System.Drawing.Point(0, 156);
            this._lblDetManager.Name = "_lblDetManager";
            this._lblDetManager.Size = new System.Drawing.Size(374, 20);
            this._lblDetManager.TabIndex = 5;
            this._lblDetManager.Text = "Manager: —";
            this._lblDetManager.UseMnemonic = false;
            // 
            // _pulseRow
            // 
            this._pulseRow.BackColor = System.Drawing.Color.White;
            this._pulseRow.ColumnCount = 3;
            this._pulseRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._pulseRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 10F));
            this._pulseRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._pulseRow.Controls.Add(this._pulseSalesBox, 0, 0);
            this._pulseRow.Controls.Add(this._pulseOrdersBox, 2, 0);
            this._pulseRow.Location = new System.Drawing.Point(0, 84);
            this._pulseRow.Name = "_pulseRow";
            this._pulseRow.RowCount = 1;
            this._pulseRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._pulseRow.Size = new System.Drawing.Size(374, 62);
            this._pulseRow.TabIndex = 4;
            // 
            // _pulseSalesBox
            // 
            this._pulseSalesBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._pulseSalesBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pulseSalesBox.Controls.Add(this._lblDetSales);
            this._pulseSalesBox.Controls.Add(this._lblPulseSalesCap);
            this._pulseSalesBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pulseSalesBox.Location = new System.Drawing.Point(0, 0);
            this._pulseSalesBox.Margin = new System.Windows.Forms.Padding(0);
            this._pulseSalesBox.Name = "_pulseSalesBox";
            this._pulseSalesBox.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this._pulseSalesBox.Size = new System.Drawing.Size(182, 62);
            this._pulseSalesBox.TabIndex = 0;
            // 
            // _lblDetSales
            // 
            this._lblDetSales.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblDetSales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblDetSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblDetSales.Location = new System.Drawing.Point(10, 24);
            this._lblDetSales.Name = "_lblDetSales";
            this._lblDetSales.Size = new System.Drawing.Size(160, 30);
            this._lblDetSales.TabIndex = 1;
            this._lblDetSales.Text = "₱0.00";
            // 
            // _lblPulseSalesCap
            // 
            this._lblPulseSalesCap.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblPulseSalesCap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblPulseSalesCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblPulseSalesCap.Location = new System.Drawing.Point(10, 8);
            this._lblPulseSalesCap.Name = "_lblPulseSalesCap";
            this._lblPulseSalesCap.Size = new System.Drawing.Size(160, 16);
            this._lblPulseSalesCap.TabIndex = 0;
            this._lblPulseSalesCap.Text = "TODAY\'S SALES";
            // 
            // _pulseOrdersBox
            // 
            this._pulseOrdersBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._pulseOrdersBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._pulseOrdersBox.Controls.Add(this._lblDetOrders);
            this._pulseOrdersBox.Controls.Add(this._lblPulseOrdersCap);
            this._pulseOrdersBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pulseOrdersBox.Location = new System.Drawing.Point(192, 0);
            this._pulseOrdersBox.Margin = new System.Windows.Forms.Padding(0);
            this._pulseOrdersBox.Name = "_pulseOrdersBox";
            this._pulseOrdersBox.Padding = new System.Windows.Forms.Padding(10, 8, 10, 6);
            this._pulseOrdersBox.Size = new System.Drawing.Size(182, 62);
            this._pulseOrdersBox.TabIndex = 1;
            // 
            // _lblDetOrders
            // 
            this._lblDetOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblDetOrders.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._lblDetOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblDetOrders.Location = new System.Drawing.Point(10, 24);
            this._lblDetOrders.Name = "_lblDetOrders";
            this._lblDetOrders.Size = new System.Drawing.Size(160, 30);
            this._lblDetOrders.TabIndex = 1;
            this._lblDetOrders.Text = "0";
            // 
            // _lblPulseOrdersCap
            // 
            this._lblPulseOrdersCap.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblPulseOrdersCap.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblPulseOrdersCap.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblPulseOrdersCap.Location = new System.Drawing.Point(10, 8);
            this._lblPulseOrdersCap.Name = "_lblPulseOrdersCap";
            this._lblPulseOrdersCap.Size = new System.Drawing.Size(160, 16);
            this._lblPulseOrdersCap.TabIndex = 0;
            this._lblPulseOrdersCap.Text = "ORDERS TODAY";
            // 
            // _lblDetLocation
            // 
            this._lblDetLocation.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblDetLocation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblDetLocation.Location = new System.Drawing.Point(0, 56);
            this._lblDetLocation.Name = "_lblDetLocation";
            this._lblDetLocation.Size = new System.Drawing.Size(374, 20);
            this._lblDetLocation.TabIndex = 3;
            this._lblDetLocation.Text = "Click a branch on the left to manage details and team.";
            this._lblDetLocation.UseMnemonic = false;
            // 
            // _lblDetName
            // 
            this._lblDetName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblDetName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblDetName.Location = new System.Drawing.Point(0, 28);
            this._lblDetName.Name = "_lblDetName";
            this._lblDetName.Size = new System.Drawing.Size(374, 28);
            this._lblDetName.TabIndex = 2;
            this._lblDetName.Text = "Select a branch";
            this._lblDetName.UseMnemonic = false;
            // 
            // _lblDetStatus
            // 
            this._lblDetStatus.AutoSize = true;
            this._lblDetStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this._lblDetStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblDetStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblDetStatus.Location = new System.Drawing.Point(0, 2);
            this._lblDetStatus.Name = "_lblDetStatus";
            this._lblDetStatus.Padding = new System.Windows.Forms.Padding(8, 2, 8, 2);
            this._lblDetStatus.Size = new System.Drawing.Size(69, 24);
            this._lblDetStatus.TabIndex = 1;
            this._lblDetStatus.Text = "Active";
            // 
            // _lblDetCode
            // 
            this._lblDetCode.AutoSize = true;
            this._lblDetCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._lblDetCode.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblDetCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._lblDetCode.Location = new System.Drawing.Point(0, 2);
            this._lblDetCode.Name = "_lblDetCode";
            this._lblDetCode.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this._lblDetCode.Size = new System.Drawing.Size(74, 24);
            this._lblDetCode.TabIndex = 0;
            this._lblDetCode.Text = "BR-001";
            this._lblDetCode.Visible = false;
            // 
            // AdminBranchesView
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this._rootLayout);
            this.Controls.Add(this._lblLoading);
            this.Name = "AdminBranchesView";
            this.Size = new System.Drawing.Size(1025, 866);
            this._rootLayout.ResumeLayout(false);
            this._kpiRow.ResumeLayout(false);
            this._kpiCard1.ResumeLayout(false);
            this._kpiCard2.ResumeLayout(false);
            this._kpiCard3.ResumeLayout(false);
            this._mainSplit.ResumeLayout(false);
            this._leftCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridBranches)).EndInit();
            this._leftToolbar.ResumeLayout(false);
            this._leftToolbar.PerformLayout();
            this._rightCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridTeam)).EndInit();
            this._teamHeaderPanel.ResumeLayout(false);
            this._teamHeaderPanel.PerformLayout();
            this._detailTopPanel.ResumeLayout(false);
            this._detailTopPanel.PerformLayout();
            this._crudFlow.ResumeLayout(false);
            this._pulseRow.ResumeLayout(false);
            this._pulseSalesBox.ResumeLayout(false);
            this._pulseOrdersBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _rootLayout;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpiCard1;
        private System.Windows.Forms.Label _lblKpiActiveTitle;
        private System.Windows.Forms.Label _lblKpiActiveVal;
        private System.Windows.Forms.Label _lblKpiActiveSub;
        private System.Windows.Forms.Panel _kpiCard2;
        private System.Windows.Forms.Label _lblKpiTeamTitle;
        private System.Windows.Forms.Label _lblKpiTeamVal;
        private System.Windows.Forms.Label _lblKpiTeamSub;
        private System.Windows.Forms.Panel _kpiCard3;
        private System.Windows.Forms.Label _lblKpiTopTitle;
        private System.Windows.Forms.Label _lblKpiTopVal;
        private System.Windows.Forms.Label _lblKpiTopSub;
        private System.Windows.Forms.TableLayoutPanel _mainSplit;
        private System.Windows.Forms.Panel _leftCard;
        private System.Windows.Forms.Panel _leftToolbar;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.Label _lblStatusFilter;
        private System.Windows.Forms.ComboBox _cboStatusFilter;
        private System.Windows.Forms.Button _btnAddBranch;
        private System.Windows.Forms.Button _btnRefresh;
        private System.Windows.Forms.DataGridView _gridBranches;
        private System.Windows.Forms.Label _lblEmptyBranches;
        private System.Windows.Forms.Label _lblToast;
        private System.Windows.Forms.Panel _rightCard;
        private System.Windows.Forms.Panel _detailTopPanel;
        private System.Windows.Forms.Label _lblDetCode;
        private System.Windows.Forms.Label _lblDetStatus;
        private System.Windows.Forms.Label _lblDetName;
        private System.Windows.Forms.Label _lblDetLocation;
        private System.Windows.Forms.TableLayoutPanel _pulseRow;
        private System.Windows.Forms.Panel _pulseSalesBox;
        private System.Windows.Forms.Label _lblPulseSalesCap;
        private System.Windows.Forms.Label _lblDetSales;
        private System.Windows.Forms.Panel _pulseOrdersBox;
        private System.Windows.Forms.Label _lblPulseOrdersCap;
        private System.Windows.Forms.Label _lblDetOrders;
        private System.Windows.Forms.Label _lblDetManager;
        private System.Windows.Forms.Label _lblDetPhone;
        private System.Windows.Forms.FlowLayoutPanel _crudFlow;
        private System.Windows.Forms.Button _btnEditBranch;
        private System.Windows.Forms.Button _btnToggleStatus;
        private System.Windows.Forms.Button _btnDeleteBranch;
        private System.Windows.Forms.Panel _teamHeaderPanel;
        private System.Windows.Forms.Label _lblTeamTitle;
        private System.Windows.Forms.Button _btnAssignEmployee;
        private System.Windows.Forms.Button _btnRemoveEmployee;
        private System.Windows.Forms.DataGridView _gridTeam;
        private System.Windows.Forms.Label _lblEmptyTeam;
    }
}
