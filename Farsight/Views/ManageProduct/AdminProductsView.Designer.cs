namespace Farsight
{
    partial class AdminProductsView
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
            this._rootLayout = new System.Windows.Forms.TableLayoutPanel();
            this._productsCard = new System.Windows.Forms.Panel();
            this._gridProducts = new System.Windows.Forms.DataGridView();
            this._lblEmptyProducts = new System.Windows.Forms.Label();
            this._lblToast = new System.Windows.Forms.Label();
            this._toolbarPanel = new System.Windows.Forms.Panel();
            this._leftTools = new System.Windows.Forms.FlowLayoutPanel();
            this._searchBox = new System.Windows.Forms.Panel();
            this._txtSearch = new System.Windows.Forms.TextBox();
            this._cboCategoryFilter = new System.Windows.Forms.ComboBox();
            this._btnChipActive = new System.Windows.Forms.Button();
            this._btnChipArchived = new System.Windows.Forms.Button();
            this._btnChipAll = new System.Windows.Forms.Button();
            this._rightTools = new System.Windows.Forms.FlowLayoutPanel();
            this._btnEditProduct = new System.Windows.Forms.Button();
            this._btnAddProduct = new System.Windows.Forms.Button();
            this._pagerPanel = new System.Windows.Forms.Panel();
            this._lblPageSummary = new System.Windows.Forms.Label();
            this._pagerRightFlow = new System.Windows.Forms.FlowLayoutPanel();
            this._btnNextPage = new System.Windows.Forms.Button();
            this._lblPageInfo = new System.Windows.Forms.Label();
            this._btnPrevPage = new System.Windows.Forms.Button();
            this._promoCard = new System.Windows.Forms.Panel();
            this._gridMenuPromos = new System.Windows.Forms.DataGridView();
            this._lblMenuPromosEmpty = new System.Windows.Forms.Label();
            this._lblPromoTitle = new System.Windows.Forms.Label();
            this._rootLayout.SuspendLayout();
            this._productsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridProducts)).BeginInit();
            this._toolbarPanel.SuspendLayout();
            this._leftTools.SuspendLayout();
            this._searchBox.SuspendLayout();
            this._rightTools.SuspendLayout();
            this._pagerPanel.SuspendLayout();
            this._pagerRightFlow.SuspendLayout();
            this._promoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridMenuPromos)).BeginInit();
            this.SuspendLayout();
            // 
            // _rootLayout
            // 
            this._rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._productsCard, 0, 0);
            this._rootLayout.Controls.Add(this._promoCard, 0, 2);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Location = new System.Drawing.Point(0, 0);
            this._rootLayout.Name = "_rootLayout";
            this._rootLayout.RowCount = 3;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 236F));
            this._rootLayout.Size = new System.Drawing.Size(1020, 680);
            this._rootLayout.TabIndex = 0;
            // 
            // _productsCard
            // 
            this._productsCard.BackColor = System.Drawing.Color.White;
            this._productsCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._productsCard.Controls.Add(this._gridProducts);
            this._productsCard.Controls.Add(this._lblEmptyProducts);
            this._productsCard.Controls.Add(this._lblToast);
            this._productsCard.Controls.Add(this._pagerPanel);
            this._productsCard.Controls.Add(this._toolbarPanel);
            this._productsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._productsCard.Location = new System.Drawing.Point(0, 0);
            this._productsCard.Margin = new System.Windows.Forms.Padding(0);
            this._productsCard.Name = "_productsCard";
            this._productsCard.Padding = new System.Windows.Forms.Padding(18, 14, 18, 16);
            this._productsCard.Size = new System.Drawing.Size(1020, 430);
            this._productsCard.TabIndex = 0;
            // 
            // _toolbarPanel
            // 
            this._toolbarPanel.BackColor = System.Drawing.Color.White;
            this._toolbarPanel.Controls.Add(this._rightTools);
            this._toolbarPanel.Controls.Add(this._leftTools);
            this._toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._toolbarPanel.Location = new System.Drawing.Point(18, 14);
            this._toolbarPanel.Name = "_toolbarPanel";
            this._toolbarPanel.Size = new System.Drawing.Size(982, 48);
            this._toolbarPanel.TabIndex = 0;
            // 
            // _leftTools
            // 
            this._leftTools.BackColor = System.Drawing.Color.White;
            this._leftTools.Controls.Add(this._searchBox);
            this._leftTools.Controls.Add(this._cboCategoryFilter);
            this._leftTools.Controls.Add(this._btnChipActive);
            this._leftTools.Controls.Add(this._btnChipArchived);
            this._leftTools.Controls.Add(this._btnChipAll);
            this._leftTools.Dock = System.Windows.Forms.DockStyle.Left;
            this._leftTools.Location = new System.Drawing.Point(0, 0);
            this._leftTools.Name = "_leftTools";
            this._leftTools.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._leftTools.Size = new System.Drawing.Size(558, 48);
            this._leftTools.TabIndex = 0;
            this._leftTools.WrapContents = false;
            // 
            // _searchBox
            // 
            this._searchBox.BackColor = System.Drawing.Color.White;
            this._searchBox.Controls.Add(this._txtSearch);
            this._searchBox.Location = new System.Drawing.Point(0, 4);
            this._searchBox.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this._searchBox.Name = "_searchBox";
            this._searchBox.Padding = new System.Windows.Forms.Padding(10, 7, 10, 6);
            this._searchBox.Size = new System.Drawing.Size(176, 34);
            this._searchBox.TabIndex = 0;
            // 
            // _txtSearch
            // 
            this._txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this._txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._txtSearch.Location = new System.Drawing.Point(10, 7);
            this._txtSearch.Name = "_txtSearch";
            this._txtSearch.Size = new System.Drawing.Size(156, 17);
            this._txtSearch.TabIndex = 0;
            // 
            // _cboCategoryFilter
            // 
            this._cboCategoryFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCategoryFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._cboCategoryFilter.FormattingEnabled = true;
            this._cboCategoryFilter.Location = new System.Drawing.Point(184, 8);
            this._cboCategoryFilter.Margin = new System.Windows.Forms.Padding(0, 4, 10, 0);
            this._cboCategoryFilter.Name = "_cboCategoryFilter";
            this._cboCategoryFilter.Size = new System.Drawing.Size(142, 23);
            this._cboCategoryFilter.TabIndex = 1;
            // 
            // _btnChipActive
            // 
            this._btnChipActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnChipActive.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChipActive.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this._btnChipActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChipActive.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnChipActive.ForeColor = System.Drawing.Color.White;
            this._btnChipActive.Location = new System.Drawing.Point(232, 6);
            this._btnChipActive.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this._btnChipActive.Name = "_btnChipActive";
            this._btnChipActive.Size = new System.Drawing.Size(68, 30);
            this._btnChipActive.TabIndex = 1;
            this._btnChipActive.Text = "Active";
            this._btnChipActive.UseMnemonic = false;
            this._btnChipActive.UseVisualStyleBackColor = false;
            // 
            // _btnChipArchived
            // 
            this._btnChipArchived.BackColor = System.Drawing.Color.White;
            this._btnChipArchived.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChipArchived.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnChipArchived.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChipArchived.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnChipArchived.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._btnChipArchived.Location = new System.Drawing.Point(306, 6);
            this._btnChipArchived.Margin = new System.Windows.Forms.Padding(0, 2, 6, 0);
            this._btnChipArchived.Name = "_btnChipArchived";
            this._btnChipArchived.Size = new System.Drawing.Size(78, 30);
            this._btnChipArchived.TabIndex = 2;
            this._btnChipArchived.Text = "Archived";
            this._btnChipArchived.UseMnemonic = false;
            this._btnChipArchived.UseVisualStyleBackColor = false;
            // 
            // _btnChipAll
            // 
            this._btnChipAll.BackColor = System.Drawing.Color.White;
            this._btnChipAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnChipAll.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnChipAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnChipAll.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnChipAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._btnChipAll.Location = new System.Drawing.Point(390, 6);
            this._btnChipAll.Margin = new System.Windows.Forms.Padding(0, 2, 0, 0);
            this._btnChipAll.Name = "_btnChipAll";
            this._btnChipAll.Size = new System.Drawing.Size(52, 30);
            this._btnChipAll.TabIndex = 3;
            this._btnChipAll.Text = "All";
            this._btnChipAll.UseMnemonic = false;
            this._btnChipAll.UseVisualStyleBackColor = false;
            // 
            // _rightTools
            // 
            this._rightTools.BackColor = System.Drawing.Color.White;
            this._rightTools.Controls.Add(this._btnEditProduct);
            this._rightTools.Controls.Add(this._btnAddProduct);
            this._rightTools.Dock = System.Windows.Forms.DockStyle.Right;
            this._rightTools.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._rightTools.Location = new System.Drawing.Point(738, 0);
            this._rightTools.Name = "_rightTools";
            this._rightTools.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._rightTools.Size = new System.Drawing.Size(244, 48);
            this._rightTools.TabIndex = 1;
            this._rightTools.WrapContents = false;
            // 
            // _btnEditProduct
            // 
            this._btnEditProduct.BackColor = System.Drawing.Color.White;
            this._btnEditProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEditProduct.Enabled = false;
            this._btnEditProduct.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnEditProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEditProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnEditProduct.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnEditProduct.Location = new System.Drawing.Point(134, 4);
            this._btnEditProduct.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this._btnEditProduct.Name = "_btnEditProduct";
            this._btnEditProduct.Size = new System.Drawing.Size(110, 34);
            this._btnEditProduct.TabIndex = 1;
            this._btnEditProduct.Text = "Edit Product";
            this._btnEditProduct.UseMnemonic = false;
            this._btnEditProduct.UseVisualStyleBackColor = false;
            // 
            // _btnAddProduct
            // 
            this._btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this._btnAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAddProduct.FlatAppearance.BorderSize = 0;
            this._btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._btnAddProduct.ForeColor = System.Drawing.Color.White;
            this._btnAddProduct.Location = new System.Drawing.Point(12, 4);
            this._btnAddProduct.Margin = new System.Windows.Forms.Padding(0);
            this._btnAddProduct.Name = "_btnAddProduct";
            this._btnAddProduct.Size = new System.Drawing.Size(114, 34);
            this._btnAddProduct.TabIndex = 0;
            this._btnAddProduct.Text = "Add Product";
            this._btnAddProduct.UseMnemonic = false;
            this._btnAddProduct.UseVisualStyleBackColor = false;
            // 
            // _pagerPanel
            // 
            this._pagerPanel.BackColor = System.Drawing.Color.White;
            this._pagerPanel.Controls.Add(this._pagerRightFlow);
            this._pagerPanel.Controls.Add(this._lblPageSummary);
            this._pagerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pagerPanel.Location = new System.Drawing.Point(18, 372);
            this._pagerPanel.Name = "_pagerPanel";
            this._pagerPanel.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this._pagerPanel.Size = new System.Drawing.Size(982, 40);
            this._pagerPanel.TabIndex = 4;
            // 
            // _lblPageSummary
            // 
            this._lblPageSummary.AutoSize = true;
            this._lblPageSummary.Dock = System.Windows.Forms.DockStyle.Left;
            this._lblPageSummary.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblPageSummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblPageSummary.Location = new System.Drawing.Point(0, 8);
            this._lblPageSummary.Name = "_lblPageSummary";
            this._lblPageSummary.Size = new System.Drawing.Size(138, 32);
            this._lblPageSummary.TabIndex = 0;
            this._lblPageSummary.Text = "Showing 0 of 0 products";
            this._lblPageSummary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblPageSummary.UseMnemonic = false;
            // 
            // _pagerRightFlow
            // 
            this._pagerRightFlow.BackColor = System.Drawing.Color.White;
            this._pagerRightFlow.Controls.Add(this._btnNextPage);
            this._pagerRightFlow.Controls.Add(this._lblPageInfo);
            this._pagerRightFlow.Controls.Add(this._btnPrevPage);
            this._pagerRightFlow.Dock = System.Windows.Forms.DockStyle.Right;
            this._pagerRightFlow.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._pagerRightFlow.Location = new System.Drawing.Point(682, 8);
            this._pagerRightFlow.Name = "_pagerRightFlow";
            this._pagerRightFlow.Size = new System.Drawing.Size(300, 32);
            this._pagerRightFlow.TabIndex = 1;
            this._pagerRightFlow.WrapContents = false;
            // 
            // _btnNextPage
            // 
            this._btnNextPage.BackColor = System.Drawing.Color.White;
            this._btnNextPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnNextPage.Enabled = false;
            this._btnNextPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnNextPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnNextPage.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnNextPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnNextPage.Location = new System.Drawing.Point(222, 1);
            this._btnNextPage.Margin = new System.Windows.Forms.Padding(8, 1, 0, 0);
            this._btnNextPage.Name = "_btnNextPage";
            this._btnNextPage.Size = new System.Drawing.Size(78, 28);
            this._btnNextPage.TabIndex = 0;
            this._btnNextPage.Text = "Next >";
            this._btnNextPage.UseMnemonic = false;
            this._btnNextPage.UseVisualStyleBackColor = false;
            // 
            // _lblPageInfo
            // 
            this._lblPageInfo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblPageInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._lblPageInfo.Location = new System.Drawing.Point(122, 1);
            this._lblPageInfo.Margin = new System.Windows.Forms.Padding(8, 1, 0, 0);
            this._lblPageInfo.Name = "_lblPageInfo";
            this._lblPageInfo.Size = new System.Drawing.Size(92, 28);
            this._lblPageInfo.TabIndex = 1;
            this._lblPageInfo.Text = "Page 1 of 1";
            this._lblPageInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblPageInfo.UseMnemonic = false;
            // 
            // _btnPrevPage
            // 
            this._btnPrevPage.BackColor = System.Drawing.Color.White;
            this._btnPrevPage.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPrevPage.Enabled = false;
            this._btnPrevPage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnPrevPage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnPrevPage.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnPrevPage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this._btnPrevPage.Location = new System.Drawing.Point(22, 1);
            this._btnPrevPage.Margin = new System.Windows.Forms.Padding(0, 1, 0, 0);
            this._btnPrevPage.Name = "_btnPrevPage";
            this._btnPrevPage.Size = new System.Drawing.Size(92, 28);
            this._btnPrevPage.TabIndex = 2;
            this._btnPrevPage.Text = "< Previous";
            this._btnPrevPage.UseMnemonic = false;
            this._btnPrevPage.UseVisualStyleBackColor = false;
            // 
            // _lblToast
            // 
            this._lblToast.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(253)))), ((int)(((byte)(245)))));
            this._lblToast.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblToast.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this._lblToast.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(6)))), ((int)(((byte)(95)))), ((int)(((byte)(70)))));
            this._lblToast.Location = new System.Drawing.Point(18, 62);
            this._lblToast.Name = "_lblToast";
            this._lblToast.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this._lblToast.Size = new System.Drawing.Size(982, 28);
            this._lblToast.TabIndex = 1;
            this._lblToast.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblToast.UseMnemonic = false;
            this._lblToast.Visible = false;
            // 
            // _lblEmptyProducts
            // 
            this._lblEmptyProducts.BackColor = System.Drawing.Color.White;
            this._lblEmptyProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmptyProducts.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblEmptyProducts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblEmptyProducts.Location = new System.Drawing.Point(18, 62);
            this._lblEmptyProducts.Name = "_lblEmptyProducts";
            this._lblEmptyProducts.Size = new System.Drawing.Size(982, 350);
            this._lblEmptyProducts.TabIndex = 2;
            this._lblEmptyProducts.Text = "No products match your filter.";
            this._lblEmptyProducts.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmptyProducts.UseMnemonic = false;
            this._lblEmptyProducts.Visible = false;
            // 
            // _gridProducts
            // 
            this._gridProducts.BackgroundColor = System.Drawing.Color.White;
            this._gridProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridProducts.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridProducts.Location = new System.Drawing.Point(18, 62);
            this._gridProducts.Name = "_gridProducts";
            this._gridProducts.Size = new System.Drawing.Size(982, 350);
            this._gridProducts.TabIndex = 3;
            // 
            // _promoCard
            // 
            this._promoCard.BackColor = System.Drawing.Color.White;
            this._promoCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._promoCard.Controls.Add(this._gridMenuPromos);
            this._promoCard.Controls.Add(this._lblMenuPromosEmpty);
            this._promoCard.Controls.Add(this._lblPromoTitle);
            this._promoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._promoCard.Location = new System.Drawing.Point(0, 444);
            this._promoCard.Margin = new System.Windows.Forms.Padding(0);
            this._promoCard.Name = "_promoCard";
            this._promoCard.Padding = new System.Windows.Forms.Padding(18, 12, 18, 14);
            this._promoCard.Size = new System.Drawing.Size(1020, 236);
            this._promoCard.TabIndex = 1;
            // 
            // _lblPromoTitle
            // 
            this._lblPromoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblPromoTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this._lblPromoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblPromoTitle.Location = new System.Drawing.Point(18, 12);
            this._lblPromoTitle.Name = "_lblPromoTitle";
            this._lblPromoTitle.Size = new System.Drawing.Size(982, 28);
            this._lblPromoTitle.TabIndex = 0;
            this._lblPromoTitle.Text = "Active Promotions & Bundles on Menu";
            this._lblPromoTitle.UseMnemonic = false;
            // 
            // _lblMenuPromosEmpty
            // 
            this._lblMenuPromosEmpty.BackColor = System.Drawing.Color.White;
            this._lblMenuPromosEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblMenuPromosEmpty.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._lblMenuPromosEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblMenuPromosEmpty.Location = new System.Drawing.Point(18, 40);
            this._lblMenuPromosEmpty.Name = "_lblMenuPromosEmpty";
            this._lblMenuPromosEmpty.Size = new System.Drawing.Size(982, 180);
            this._lblMenuPromosEmpty.TabIndex = 1;
            this._lblMenuPromosEmpty.Text = "No active promotions on the menu right now.";
            this._lblMenuPromosEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblMenuPromosEmpty.UseMnemonic = false;
            this._lblMenuPromosEmpty.Visible = false;
            // 
            // _gridMenuPromos
            // 
            this._gridMenuPromos.BackgroundColor = System.Drawing.Color.White;
            this._gridMenuPromos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridMenuPromos.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridMenuPromos.Location = new System.Drawing.Point(18, 40);
            this._gridMenuPromos.Name = "_gridMenuPromos";
            this._gridMenuPromos.Size = new System.Drawing.Size(982, 180);
            this._gridMenuPromos.TabIndex = 2;
            // 
            // AdminProductsView
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this._rootLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "AdminProductsView";
            this.Size = new System.Drawing.Size(1020, 680);
            this._rootLayout.ResumeLayout(false);
            this._productsCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridProducts)).EndInit();
            this._toolbarPanel.ResumeLayout(false);
            this._leftTools.ResumeLayout(false);
            this._searchBox.ResumeLayout(false);
            this._searchBox.PerformLayout();
            this._rightTools.ResumeLayout(false);
            this._pagerPanel.ResumeLayout(false);
            this._pagerPanel.PerformLayout();
            this._pagerRightFlow.ResumeLayout(false);
            this._promoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridMenuPromos)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel _rootLayout;
        private System.Windows.Forms.Panel _productsCard;
        private System.Windows.Forms.Panel _toolbarPanel;
        private System.Windows.Forms.FlowLayoutPanel _leftTools;
        private System.Windows.Forms.Panel _searchBox;
        private System.Windows.Forms.TextBox _txtSearch;
        private System.Windows.Forms.ComboBox _cboCategoryFilter;
        private System.Windows.Forms.Button _btnChipActive;
        private System.Windows.Forms.Button _btnChipArchived;
        private System.Windows.Forms.Button _btnChipAll;
        private System.Windows.Forms.FlowLayoutPanel _rightTools;
        private System.Windows.Forms.Button _btnAddProduct;
        private System.Windows.Forms.Button _btnEditProduct;
        private System.Windows.Forms.Panel _pagerPanel;
        private System.Windows.Forms.Label _lblPageSummary;
        private System.Windows.Forms.FlowLayoutPanel _pagerRightFlow;
        private System.Windows.Forms.Button _btnPrevPage;
        private System.Windows.Forms.Label _lblPageInfo;
        private System.Windows.Forms.Button _btnNextPage;
        private System.Windows.Forms.Label _lblToast;
        private System.Windows.Forms.Label _lblEmptyProducts;
        private System.Windows.Forms.DataGridView _gridProducts;
        private System.Windows.Forms.Panel _promoCard;
        private System.Windows.Forms.Label _lblPromoTitle;
        private System.Windows.Forms.Label _lblMenuPromosEmpty;
        private System.Windows.Forms.DataGridView _gridMenuPromos;
    }
}
