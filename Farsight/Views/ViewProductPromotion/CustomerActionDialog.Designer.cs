namespace Farsight
{
    partial class CustomerActionDialog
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
            this._btnSave = new System.Windows.Forms.Button();
            this._btnCancel = new System.Windows.Forms.Button();
            this._scrollHost = new System.Windows.Forms.Panel();
            this._contentFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._lblFormError = new System.Windows.Forms.Label();
            this._multiBanner = new System.Windows.Forms.Panel();
            this._lblMultiHeading = new System.Windows.Forms.Label();
            this._lblMultiNames = new System.Windows.Forms.Label();
            this._snapshotCard = new System.Windows.Forms.Panel();
            this._snapshotGrid = new System.Windows.Forms.TableLayoutPanel();
            this._statLastOrder = new System.Windows.Forms.Label();
            this._statOrders = new System.Windows.Forms.Label();
            this._statSpent = new System.Windows.Forms.Label();
            this._statPoints = new System.Windows.Forms.Label();
            this._lblSnapFoot = new System.Windows.Forms.Label();
            this._titleSection = new System.Windows.Forms.Panel();
            this._lblActionTitle = new System.Windows.Forms.Label();
            this._boxTitle = new System.Windows.Forms.Panel();
            this._txtTitle = new System.Windows.Forms.TextBox();
            this._errTitle = new System.Windows.Forms.Label();
            this._productSection = new System.Windows.Forms.Panel();
            this._lblRewardProduct = new System.Windows.Forms.Label();
            this._boxRewardProduct = new System.Windows.Forms.Panel();
            this._cboRewardProduct = new System.Windows.Forms.ComboBox();
            this._errProduct = new System.Windows.Forms.Label();
            this._winBackSection = new System.Windows.Forms.Panel();
            this._lblDiscount = new System.Windows.Forms.Label();
            this._lblValidDays = new System.Windows.Forms.Label();
            this._btnDisc10 = new System.Windows.Forms.Button();
            this._btnDisc15 = new System.Windows.Forms.Button();
            this._btnDisc20 = new System.Windows.Forms.Button();
            this._boxDiscount = new System.Windows.Forms.Panel();
            this._txtDiscount = new System.Windows.Forms.TextBox();
            this._boxValidDays = new System.Windows.Forms.Panel();
            this._txtValidDays = new System.Windows.Forms.TextBox();
            this._errWinBack = new System.Windows.Forms.Label();
            this._bonusSection = new System.Windows.Forms.Panel();
            this._lblBonusPts = new System.Windows.Forms.Label();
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
            this._multiBanner.SuspendLayout();
            this._snapshotCard.SuspendLayout();
            this._snapshotGrid.SuspendLayout();
            this._titleSection.SuspendLayout();
            this._boxTitle.SuspendLayout();
            this._productSection.SuspendLayout();
            this._boxRewardProduct.SuspendLayout();
            this._winBackSection.SuspendLayout();
            this._boxDiscount.SuspendLayout();
            this._boxValidDays.SuspendLayout();
            this._bonusSection.SuspendLayout();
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
            this._lblCategory.Size = new System.Drawing.Size(108, 13);
            this._lblCategory.TabIndex = 0;
            this._lblCategory.Text = "RETENTION ACTION";
            this._lblCategory.UseMnemonic = false;
            // 
            // _lblTitle
            // 
            this._lblTitle.AutoSize = true;
            this._lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblTitle.ForeColor = System.Drawing.Color.White;
            this._lblTitle.Location = new System.Drawing.Point(22, 26);
            this._lblTitle.Name = "_lblTitle";
            this._lblTitle.Size = new System.Drawing.Size(188, 25);
            this._lblTitle.TabIndex = 1;
            this._lblTitle.Text = "Send win-back offer";
            this._lblTitle.UseMnemonic = false;
            // 
            // _lblSubtitle
            // 
            this._lblSubtitle.AutoSize = true;
            this._lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this._lblSubtitle.Location = new System.Drawing.Point(24, 54);
            this._lblSubtitle.Name = "_lblSubtitle";
            this._lblSubtitle.Size = new System.Drawing.Size(110, 15);
            this._lblSubtitle.TabIndex = 2;
            this._lblSubtitle.Text = "Customer Name";
            this._lblSubtitle.UseMnemonic = false;
            // 
            // _footerPanel
            // 
            this._footerPanel.BackColor = System.Drawing.Color.White;
            this._footerPanel.Controls.Add(this._footerFlow);
            this._footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footerPanel.Location = new System.Drawing.Point(0, 560);
            this._footerPanel.Name = "_footerPanel";
            this._footerPanel.Size = new System.Drawing.Size(520, 62);
            this._footerPanel.TabIndex = 2;
            // 
            // _footerFlow
            // 
            this._footerFlow.BackColor = System.Drawing.Color.White;
            this._footerFlow.Controls.Add(this._btnSave);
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
            // _btnSave
            // 
            this._btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnSave.FlatAppearance.BorderSize = 0;
            this._btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSave.ForeColor = System.Drawing.Color.White;
            this._btnSave.Location = new System.Drawing.Point(374, 13);
            this._btnSave.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this._btnSave.Name = "_btnSave";
            this._btnSave.Size = new System.Drawing.Size(122, 36);
            this._btnSave.TabIndex = 0;
            this._btnSave.Text = "Save action";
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
            this._btnCancel.Location = new System.Drawing.Point(270, 13);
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
            this._scrollHost.Size = new System.Drawing.Size(520, 480);
            this._scrollHost.TabIndex = 1;
            // 
            // _contentFlow
            // 
            this._contentFlow.AutoSize = true;
            this._contentFlow.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this._contentFlow.BackColor = System.Drawing.Color.White;
            this._contentFlow.Controls.Add(this._lblFormError);
            this._contentFlow.Controls.Add(this._multiBanner);
            this._contentFlow.Controls.Add(this._snapshotCard);
            this._contentFlow.Controls.Add(this._titleSection);
            this._contentFlow.Controls.Add(this._productSection);
            this._contentFlow.Controls.Add(this._winBackSection);
            this._contentFlow.Controls.Add(this._bonusSection);
            this._contentFlow.Controls.Add(this._reasonSection);
            this._contentFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this._contentFlow.Location = new System.Drawing.Point(0, 0);
            this._contentFlow.Name = "_contentFlow";
            this._contentFlow.Padding = new System.Windows.Forms.Padding(24, 16, 24, 16);
            this._contentFlow.Size = new System.Drawing.Size(500, 560);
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
            // _multiBanner
            // 
            this._multiBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(246)))), ((int)(((byte)(255)))));
            this._multiBanner.Controls.Add(this._lblMultiNames);
            this._multiBanner.Controls.Add(this._lblMultiHeading);
            this._multiBanner.Location = new System.Drawing.Point(24, 16);
            this._multiBanner.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12);
            this._multiBanner.Name = "_multiBanner";
            this._multiBanner.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this._multiBanner.Size = new System.Drawing.Size(454, 52);
            this._multiBanner.TabIndex = 1;
            this._multiBanner.Visible = false;
            // 
            // _lblMultiHeading
            // 
            this._lblMultiHeading.AutoSize = true;
            this._lblMultiHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblMultiHeading.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblMultiHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._lblMultiHeading.Location = new System.Drawing.Point(12, 8);
            this._lblMultiHeading.Name = "_lblMultiHeading";
            this._lblMultiHeading.Size = new System.Drawing.Size(134, 15);
            this._lblMultiHeading.TabIndex = 0;
            this._lblMultiHeading.Text = "Applies to 2 customers";
            this._lblMultiHeading.UseMnemonic = false;
            // 
            // _lblMultiNames
            // 
            this._lblMultiNames.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblMultiNames.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._lblMultiNames.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._lblMultiNames.Location = new System.Drawing.Point(12, 23);
            this._lblMultiNames.Name = "_lblMultiNames";
            this._lblMultiNames.Size = new System.Drawing.Size(430, 21);
            this._lblMultiNames.TabIndex = 1;
            this._lblMultiNames.UseMnemonic = false;
            // 
            // _snapshotCard
            // 
            this._snapshotCard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._snapshotCard.Controls.Add(this._lblSnapFoot);
            this._snapshotCard.Controls.Add(this._snapshotGrid);
            this._snapshotCard.Location = new System.Drawing.Point(24, 16);
            this._snapshotCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 14);
            this._snapshotCard.Name = "_snapshotCard";
            this._snapshotCard.Padding = new System.Windows.Forms.Padding(12, 10, 12, 8);
            this._snapshotCard.Size = new System.Drawing.Size(454, 78);
            this._snapshotCard.TabIndex = 2;
            // 
            // _snapshotGrid
            // 
            this._snapshotGrid.BackColor = System.Drawing.Color.Transparent;
            this._snapshotGrid.ColumnCount = 4;
            this._snapshotGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27F));
            this._snapshotGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 19F));
            this._snapshotGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this._snapshotGrid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22F));
            this._snapshotGrid.Controls.Add(this._statLastOrder, 0, 0);
            this._snapshotGrid.Controls.Add(this._statOrders, 1, 0);
            this._snapshotGrid.Controls.Add(this._statSpent, 2, 0);
            this._snapshotGrid.Controls.Add(this._statPoints, 3, 0);
            this._snapshotGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this._snapshotGrid.Location = new System.Drawing.Point(12, 10);
            this._snapshotGrid.Name = "_snapshotGrid";
            this._snapshotGrid.RowCount = 1;
            this._snapshotGrid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._snapshotGrid.Size = new System.Drawing.Size(430, 42);
            this._snapshotGrid.TabIndex = 0;
            // 
            // _statLastOrder
            // 
            this._statLastOrder.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statLastOrder.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._statLastOrder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._statLastOrder.Location = new System.Drawing.Point(3, 0);
            this._statLastOrder.Name = "_statLastOrder";
            this._statLastOrder.Size = new System.Drawing.Size(110, 42);
            this._statLastOrder.TabIndex = 0;
            this._statLastOrder.Text = "LAST ORDER\r\nNever";
            this._statLastOrder.UseMnemonic = false;
            // 
            // _statOrders
            // 
            this._statOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statOrders.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._statOrders.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._statOrders.Location = new System.Drawing.Point(119, 0);
            this._statOrders.Name = "_statOrders";
            this._statOrders.Size = new System.Drawing.Size(75, 42);
            this._statOrders.TabIndex = 1;
            this._statOrders.Text = "ORDERS\r\n0";
            this._statOrders.UseMnemonic = false;
            // 
            // _statSpent
            // 
            this._statSpent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statSpent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._statSpent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._statSpent.Location = new System.Drawing.Point(200, 0);
            this._statSpent.Name = "_statSpent";
            this._statSpent.Size = new System.Drawing.Size(131, 42);
            this._statSpent.TabIndex = 2;
            this._statSpent.Text = "TOTAL SPENT\r\n₱0.00";
            this._statSpent.UseMnemonic = false;
            // 
            // _statPoints
            // 
            this._statPoints.Dock = System.Windows.Forms.DockStyle.Fill;
            this._statPoints.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._statPoints.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._statPoints.Location = new System.Drawing.Point(337, 0);
            this._statPoints.Name = "_statPoints";
            this._statPoints.Size = new System.Drawing.Size(90, 42);
            this._statPoints.TabIndex = 3;
            this._statPoints.Text = "POINTS\r\n0 pts";
            this._statPoints.UseMnemonic = false;
            // 
            // _lblSnapFoot
            // 
            this._lblSnapFoot.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._lblSnapFoot.Font = new System.Drawing.Font("Segoe UI", 7.75F, System.Drawing.FontStyle.Italic);
            this._lblSnapFoot.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblSnapFoot.Location = new System.Drawing.Point(12, 54);
            this._lblSnapFoot.Name = "_lblSnapFoot";
            this._lblSnapFoot.Size = new System.Drawing.Size(430, 16);
            this._lblSnapFoot.TabIndex = 1;
            this._lblSnapFoot.Text = "Auto-captured from your data";
            this._lblSnapFoot.UseMnemonic = false;
            // 
            // _titleSection
            // 
            this._titleSection.BackColor = System.Drawing.Color.White;
            this._titleSection.Controls.Add(this._errTitle);
            this._titleSection.Controls.Add(this._boxTitle);
            this._titleSection.Controls.Add(this._lblActionTitle);
            this._titleSection.Location = new System.Drawing.Point(24, 108);
            this._titleSection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._titleSection.Name = "_titleSection";
            this._titleSection.Size = new System.Drawing.Size(454, 78);
            this._titleSection.TabIndex = 3;
            // 
            // _lblActionTitle
            // 
            this._lblActionTitle.AutoSize = true;
            this._lblActionTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblActionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblActionTitle.Location = new System.Drawing.Point(0, 0);
            this._lblActionTitle.Name = "_lblActionTitle";
            this._lblActionTitle.Size = new System.Drawing.Size(78, 15);
            this._lblActionTitle.TabIndex = 0;
            this._lblActionTitle.Text = "Action Title *";
            this._lblActionTitle.UseMnemonic = false;
            // 
            // _boxTitle
            // 
            this._boxTitle.BackColor = System.Drawing.Color.White;
            this._boxTitle.Controls.Add(this._txtTitle);
            this._boxTitle.Location = new System.Drawing.Point(0, 20);
            this._boxTitle.Name = "_boxTitle";
            this._boxTitle.Padding = new System.Windows.Forms.Padding(12, 9, 12, 8);
            this._boxTitle.Size = new System.Drawing.Size(454, 40);
            this._boxTitle.TabIndex = 1;
            // 
            // _txtTitle
            // 
            this._txtTitle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._txtTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtTitle.Location = new System.Drawing.Point(12, 9);
            this._txtTitle.Name = "_txtTitle";
            this._txtTitle.Size = new System.Drawing.Size(430, 18);
            this._txtTitle.TabIndex = 0;
            // 
            // _errTitle
            // 
            this._errTitle.AutoSize = true;
            this._errTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errTitle.Location = new System.Drawing.Point(0, 62);
            this._errTitle.Name = "_errTitle";
            this._errTitle.Size = new System.Drawing.Size(0, 13);
            this._errTitle.TabIndex = 2;
            this._errTitle.UseMnemonic = false;
            this._errTitle.Visible = false;
            // 
            // _productSection
            // 
            this._productSection.BackColor = System.Drawing.Color.White;
            this._productSection.Controls.Add(this._errProduct);
            this._productSection.Controls.Add(this._boxRewardProduct);
            this._productSection.Controls.Add(this._lblRewardProduct);
            this._productSection.Location = new System.Drawing.Point(24, 196);
            this._productSection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._productSection.Name = "_productSection";
            this._productSection.Size = new System.Drawing.Size(454, 78);
            this._productSection.TabIndex = 4;
            this._productSection.Visible = false;
            // 
            // _lblRewardProduct
            // 
            this._lblRewardProduct.AutoSize = true;
            this._lblRewardProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblRewardProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblRewardProduct.Location = new System.Drawing.Point(0, 0);
            this._lblRewardProduct.Name = "_lblRewardProduct";
            this._lblRewardProduct.Size = new System.Drawing.Size(134, 15);
            this._lblRewardProduct.TabIndex = 0;
            this._lblRewardProduct.Text = "Reward Meal / Item *";
            this._lblRewardProduct.UseMnemonic = false;
            // 
            // _boxRewardProduct
            // 
            this._boxRewardProduct.BackColor = System.Drawing.Color.White;
            this._boxRewardProduct.Controls.Add(this._cboRewardProduct);
            this._boxRewardProduct.Location = new System.Drawing.Point(0, 20);
            this._boxRewardProduct.Name = "_boxRewardProduct";
            this._boxRewardProduct.Padding = new System.Windows.Forms.Padding(10, 7, 10, 6);
            this._boxRewardProduct.Size = new System.Drawing.Size(454, 40);
            this._boxRewardProduct.TabIndex = 1;
            // 
            // _cboRewardProduct
            // 
            this._cboRewardProduct.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cboRewardProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboRewardProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._cboRewardProduct.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._cboRewardProduct.FormattingEnabled = true;
            this._cboRewardProduct.Location = new System.Drawing.Point(10, 7);
            this._cboRewardProduct.Name = "_cboRewardProduct";
            this._cboRewardProduct.Size = new System.Drawing.Size(434, 25);
            this._cboRewardProduct.TabIndex = 0;
            // 
            // _errProduct
            // 
            this._errProduct.AutoSize = true;
            this._errProduct.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errProduct.Location = new System.Drawing.Point(0, 62);
            this._errProduct.Name = "_errProduct";
            this._errProduct.Size = new System.Drawing.Size(0, 13);
            this._errProduct.TabIndex = 2;
            this._errProduct.UseMnemonic = false;
            this._errProduct.Visible = false;
            // 
            // _winBackSection
            // 
            this._winBackSection.BackColor = System.Drawing.Color.White;
            this._winBackSection.Controls.Add(this._errWinBack);
            this._winBackSection.Controls.Add(this._boxValidDays);
            this._winBackSection.Controls.Add(this._boxDiscount);
            this._winBackSection.Controls.Add(this._btnDisc20);
            this._winBackSection.Controls.Add(this._btnDisc15);
            this._winBackSection.Controls.Add(this._btnDisc10);
            this._winBackSection.Controls.Add(this._lblValidDays);
            this._winBackSection.Controls.Add(this._lblDiscount);
            this._winBackSection.Location = new System.Drawing.Point(24, 196);
            this._winBackSection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._winBackSection.Name = "_winBackSection";
            this._winBackSection.Size = new System.Drawing.Size(454, 78);
            this._winBackSection.TabIndex = 4;
            // 
            // _lblDiscount
            // 
            this._lblDiscount.AutoSize = true;
            this._lblDiscount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblDiscount.Location = new System.Drawing.Point(0, 0);
            this._lblDiscount.Name = "_lblDiscount";
            this._lblDiscount.Size = new System.Drawing.Size(80, 15);
            this._lblDiscount.TabIndex = 0;
            this._lblDiscount.Text = "Discount (%)";
            this._lblDiscount.UseMnemonic = false;
            // 
            // _lblValidDays
            // 
            this._lblValidDays.AutoSize = true;
            this._lblValidDays.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblValidDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblValidDays.Location = new System.Drawing.Point(324, 0);
            this._lblValidDays.Name = "_lblValidDays";
            this._lblValidDays.Size = new System.Drawing.Size(96, 15);
            this._lblValidDays.TabIndex = 1;
            this._lblValidDays.Text = "Valid for (days)";
            this._lblValidDays.UseMnemonic = false;
            // 
            // _btnDisc10
            // 
            this._btnDisc10.BackColor = System.Drawing.Color.White;
            this._btnDisc10.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDisc10.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnDisc10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisc10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnDisc10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnDisc10.Location = new System.Drawing.Point(0, 20);
            this._btnDisc10.Name = "_btnDisc10";
            this._btnDisc10.Size = new System.Drawing.Size(60, 40);
            this._btnDisc10.TabIndex = 2;
            this._btnDisc10.Text = "10%";
            this._btnDisc10.UseMnemonic = false;
            this._btnDisc10.UseVisualStyleBackColor = false;
            // 
            // _btnDisc15
            // 
            this._btnDisc15.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnDisc15.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDisc15.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnDisc15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisc15.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnDisc15.ForeColor = System.Drawing.Color.White;
            this._btnDisc15.Location = new System.Drawing.Point(68, 20);
            this._btnDisc15.Name = "_btnDisc15";
            this._btnDisc15.Size = new System.Drawing.Size(60, 40);
            this._btnDisc15.TabIndex = 3;
            this._btnDisc15.Text = "15%";
            this._btnDisc15.UseMnemonic = false;
            this._btnDisc15.UseVisualStyleBackColor = false;
            // 
            // _btnDisc20
            // 
            this._btnDisc20.BackColor = System.Drawing.Color.White;
            this._btnDisc20.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnDisc20.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnDisc20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisc20.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnDisc20.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnDisc20.Location = new System.Drawing.Point(136, 20);
            this._btnDisc20.Name = "_btnDisc20";
            this._btnDisc20.Size = new System.Drawing.Size(60, 40);
            this._btnDisc20.TabIndex = 4;
            this._btnDisc20.Text = "20%";
            this._btnDisc20.UseMnemonic = false;
            this._btnDisc20.UseVisualStyleBackColor = false;
            // 
            // _boxDiscount
            // 
            this._boxDiscount.BackColor = System.Drawing.Color.White;
            this._boxDiscount.Controls.Add(this._txtDiscount);
            this._boxDiscount.Location = new System.Drawing.Point(206, 20);
            this._boxDiscount.Name = "_boxDiscount";
            this._boxDiscount.Padding = new System.Windows.Forms.Padding(10, 9, 10, 8);
            this._boxDiscount.Size = new System.Drawing.Size(102, 40);
            this._boxDiscount.TabIndex = 5;
            // 
            // _txtDiscount
            // 
            this._txtDiscount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtDiscount.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtDiscount.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._txtDiscount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtDiscount.Location = new System.Drawing.Point(10, 9);
            this._txtDiscount.MaxLength = 5;
            this._txtDiscount.Name = "_txtDiscount";
            this._txtDiscount.Size = new System.Drawing.Size(82, 18);
            this._txtDiscount.TabIndex = 0;
            this._txtDiscount.Text = "15";
            // 
            // _boxValidDays
            // 
            this._boxValidDays.BackColor = System.Drawing.Color.White;
            this._boxValidDays.Controls.Add(this._txtValidDays);
            this._boxValidDays.Location = new System.Drawing.Point(324, 20);
            this._boxValidDays.Name = "_boxValidDays";
            this._boxValidDays.Padding = new System.Windows.Forms.Padding(10, 9, 10, 8);
            this._boxValidDays.Size = new System.Drawing.Size(130, 40);
            this._boxValidDays.TabIndex = 6;
            // 
            // _txtValidDays
            // 
            this._txtValidDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtValidDays.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtValidDays.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this._txtValidDays.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtValidDays.Location = new System.Drawing.Point(10, 9);
            this._txtValidDays.MaxLength = 3;
            this._txtValidDays.Name = "_txtValidDays";
            this._txtValidDays.Size = new System.Drawing.Size(110, 18);
            this._txtValidDays.TabIndex = 0;
            this._txtValidDays.Text = "14";
            // 
            // _errWinBack
            // 
            this._errWinBack.AutoSize = true;
            this._errWinBack.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this._errWinBack.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this._errWinBack.Location = new System.Drawing.Point(0, 62);
            this._errWinBack.Name = "_errWinBack";
            this._errWinBack.Size = new System.Drawing.Size(0, 13);
            this._errWinBack.TabIndex = 7;
            this._errWinBack.UseMnemonic = false;
            this._errWinBack.Visible = false;
            // 
            // _bonusSection
            // 
            this._bonusSection.BackColor = System.Drawing.Color.White;
            this._bonusSection.Controls.Add(this._errPoints);
            this._bonusSection.Controls.Add(this._boxPoints);
            this._bonusSection.Controls.Add(this._btnPts100);
            this._bonusSection.Controls.Add(this._btnPts50);
            this._bonusSection.Controls.Add(this._btnPts25);
            this._bonusSection.Controls.Add(this._lblBonusPts);
            this._bonusSection.Location = new System.Drawing.Point(24, 284);
            this._bonusSection.Margin = new System.Windows.Forms.Padding(0, 0, 0, 10);
            this._bonusSection.Name = "_bonusSection";
            this._bonusSection.Size = new System.Drawing.Size(454, 78);
            this._bonusSection.TabIndex = 5;
            this._bonusSection.Visible = false;
            // 
            // _lblBonusPts
            // 
            this._lblBonusPts.AutoSize = true;
            this._lblBonusPts.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblBonusPts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblBonusPts.Location = new System.Drawing.Point(0, 0);
            this._lblBonusPts.Name = "_lblBonusPts";
            this._lblBonusPts.Size = new System.Drawing.Size(86, 15);
            this._lblBonusPts.TabIndex = 0;
            this._lblBonusPts.Text = "Bonus Points";
            this._lblBonusPts.UseMnemonic = false;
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
            this._txtPoints.MaxLength = 6;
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
            this._reasonSection.Location = new System.Drawing.Point(24, 372);
            this._reasonSection.Margin = new System.Windows.Forms.Padding(0);
            this._reasonSection.Name = "_reasonSection";
            this._reasonSection.Size = new System.Drawing.Size(454, 188);
            this._reasonSection.TabIndex = 6;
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
            // CustomerActionDialog
            // 
            this.AcceptButton = this._btnSave;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this._btnCancel;
            this.ClientSize = new System.Drawing.Size(520, 622);
            this.Controls.Add(this._scrollHost);
            this.Controls.Add(this._footerPanel);
            this.Controls.Add(this._headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CustomerActionDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Retention Action";
            this._headerPanel.ResumeLayout(false);
            this._headerPanel.PerformLayout();
            this._footerFlow.ResumeLayout(false);
            this._footerPanel.ResumeLayout(false);
            this._scrollHost.ResumeLayout(false);
            this._scrollHost.PerformLayout();
            this._contentFlow.ResumeLayout(false);
            this._contentFlow.PerformLayout();
            this._multiBanner.ResumeLayout(false);
            this._multiBanner.PerformLayout();
            this._snapshotCard.ResumeLayout(false);
            this._snapshotGrid.ResumeLayout(false);
            this._titleSection.ResumeLayout(false);
            this._titleSection.PerformLayout();
            this._boxTitle.ResumeLayout(false);
            this._boxTitle.PerformLayout();
            this._productSection.ResumeLayout(false);
            this._productSection.PerformLayout();
            this._boxRewardProduct.ResumeLayout(false);
            this._winBackSection.ResumeLayout(false);
            this._winBackSection.PerformLayout();
            this._boxDiscount.ResumeLayout(false);
            this._boxDiscount.PerformLayout();
            this._boxValidDays.ResumeLayout(false);
            this._boxValidDays.PerformLayout();
            this._bonusSection.ResumeLayout(false);
            this._bonusSection.PerformLayout();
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
        private System.Windows.Forms.Button _btnSave;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Panel _scrollHost;
        private System.Windows.Forms.FlowLayoutPanel _contentFlow;
        private System.Windows.Forms.Label _lblFormError;
        private System.Windows.Forms.Panel _multiBanner;
        private System.Windows.Forms.Label _lblMultiHeading;
        private System.Windows.Forms.Label _lblMultiNames;
        private System.Windows.Forms.Panel _snapshotCard;
        private System.Windows.Forms.TableLayoutPanel _snapshotGrid;
        private System.Windows.Forms.Label _statLastOrder;
        private System.Windows.Forms.Label _statOrders;
        private System.Windows.Forms.Label _statSpent;
        private System.Windows.Forms.Label _statPoints;
        private System.Windows.Forms.Label _lblSnapFoot;
        private System.Windows.Forms.Panel _titleSection;
        private System.Windows.Forms.Label _lblActionTitle;
        private System.Windows.Forms.Panel _boxTitle;
        private System.Windows.Forms.TextBox _txtTitle;
        private System.Windows.Forms.Label _errTitle;
        private System.Windows.Forms.Panel _productSection;
        private System.Windows.Forms.Label _lblRewardProduct;
        private System.Windows.Forms.Panel _boxRewardProduct;
        private System.Windows.Forms.ComboBox _cboRewardProduct;
        private System.Windows.Forms.Label _errProduct;
        private System.Windows.Forms.Panel _winBackSection;
        private System.Windows.Forms.Label _lblDiscount;
        private System.Windows.Forms.Label _lblValidDays;
        private System.Windows.Forms.Button _btnDisc10;
        private System.Windows.Forms.Button _btnDisc15;
        private System.Windows.Forms.Button _btnDisc20;
        private System.Windows.Forms.Panel _boxDiscount;
        private System.Windows.Forms.TextBox _txtDiscount;
        private System.Windows.Forms.Panel _boxValidDays;
        private System.Windows.Forms.TextBox _txtValidDays;
        private System.Windows.Forms.Label _errWinBack;
        private System.Windows.Forms.Panel _bonusSection;
        private System.Windows.Forms.Label _lblBonusPts;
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
