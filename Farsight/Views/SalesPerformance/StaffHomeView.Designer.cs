namespace Farsight
{
    partial class StaffHomeView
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
            this._heroCard = new System.Windows.Forms.Panel();
            this._btnNewOrder = new System.Windows.Forms.Button();
            this._lblHeroTitle = new System.Windows.Forms.Label();
            this._lblHeroSub = new System.Windows.Forms.Label();
            this._kpiRow = new System.Windows.Forms.TableLayoutPanel();
            this._kpiCard1 = new System.Windows.Forms.Panel();
            this._lblTodaySalesTitle = new System.Windows.Forms.Label();
            this._lblTodaySalesVal = new System.Windows.Forms.Label();
            this._lblTodaySalesSub = new System.Windows.Forms.Label();
            this._kpiCard2 = new System.Windows.Forms.Panel();
            this._lblTodayOrdersTitle = new System.Windows.Forms.Label();
            this._lblTodayOrdersVal = new System.Windows.Forms.Label();
            this._lblTodayOrdersSub = new System.Windows.Forms.Label();
            this._kpiCard3 = new System.Windows.Forms.Panel();
            this._lblCustomersTitle = new System.Windows.Forms.Label();
            this._lblCustomersVal = new System.Windows.Forms.Label();
            this._lblCustomersSub = new System.Windows.Forms.Label();
            this._listCard = new System.Windows.Forms.Panel();
            this._lblListTitle = new System.Windows.Forms.Label();
            this._gridHost = new System.Windows.Forms.Panel();
            this._gridToday = new System.Windows.Forms.DataGridView();
            this._lblEmpty = new System.Windows.Forms.Label();
            this._rootLayout.SuspendLayout();
            this._heroCard.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpiCard1.SuspendLayout();
            this._kpiCard2.SuspendLayout();
            this._kpiCard3.SuspendLayout();
            this._listCard.SuspendLayout();
            this._gridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridToday)).BeginInit();
            this.SuspendLayout();
            // 
            // _lblLoading
            // 
            this._lblLoading.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblLoading.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblLoading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._lblLoading.Location = new System.Drawing.Point(0, 0);
            this._lblLoading.Name = "_lblLoading";
            this._lblLoading.Size = new System.Drawing.Size(1000, 22);
            this._lblLoading.TabIndex = 0;
            this._lblLoading.Text = "Loading today\'s counter summary...";
            this._lblLoading.Visible = false;
            // 
            // _rootLayout
            // 
            this._rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._heroCard, 0, 0);
            this._rootLayout.Controls.Add(this._kpiRow, 0, 1);
            this._rootLayout.Controls.Add(this._listCard, 0, 2);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Location = new System.Drawing.Point(0, 0);
            this._rootLayout.Name = "_rootLayout";
            this._rootLayout.RowCount = 3;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 118F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Size = new System.Drawing.Size(1000, 660);
            this._rootLayout.TabIndex = 1;
            // 
            // _heroCard
            // 
            this._heroCard.BackColor = System.Drawing.Color.White;
            this._heroCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._heroCard.Controls.Add(this._btnNewOrder);
            this._heroCard.Controls.Add(this._lblHeroTitle);
            this._heroCard.Controls.Add(this._lblHeroSub);
            this._heroCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._heroCard.Location = new System.Drawing.Point(0, 0);
            this._heroCard.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this._heroCard.Name = "_heroCard";
            this._heroCard.Padding = new System.Windows.Forms.Padding(22, 16, 22, 16);
            this._heroCard.Size = new System.Drawing.Size(1000, 102);
            this._heroCard.TabIndex = 0;
            // 
            // _btnNewOrder
            // 
            this._btnNewOrder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnNewOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this._btnNewOrder.FlatAppearance.BorderSize = 0;
            this._btnNewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnNewOrder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this._btnNewOrder.ForeColor = System.Drawing.Color.White;
            this._btnNewOrder.Location = new System.Drawing.Point(766, 24);
            this._btnNewOrder.Name = "_btnNewOrder";
            this._btnNewOrder.Size = new System.Drawing.Size(210, 52);
            this._btnNewOrder.TabIndex = 0;
            this._btnNewOrder.Text = "+  New Order";
            this._btnNewOrder.UseVisualStyleBackColor = false;
            // 
            // _lblHeroTitle
            // 
            this._lblHeroTitle.AutoSize = true;
            this._lblHeroTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this._lblHeroTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblHeroTitle.Location = new System.Drawing.Point(22, 18);
            this._lblHeroTitle.Name = "_lblHeroTitle";
            this._lblHeroTitle.Size = new System.Drawing.Size(206, 25);
            this._lblHeroTitle.TabIndex = 1;
            this._lblHeroTitle.Text = "Counter Point of Sale";
            // 
            // _lblHeroSub
            // 
            this._lblHeroSub.AutoSize = true;
            this._lblHeroSub.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblHeroSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblHeroSub.Location = new System.Drawing.Point(22, 50);
            this._lblHeroSub.Name = "_lblHeroSub";
            this._lblHeroSub.Size = new System.Drawing.Size(392, 17);
            this._lblHeroSub.TabIndex = 2;
            this._lblHeroSub.Text = "Record customer orders quickly and track today\'s counter totals.";
            // 
            // _kpiRow
            // 
            this._kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._kpiRow.ColumnCount = 5;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this._kpiRow.Controls.Add(this._kpiCard1, 0, 0);
            this._kpiRow.Controls.Add(this._kpiCard2, 2, 0);
            this._kpiRow.Controls.Add(this._kpiCard3, 4, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Location = new System.Drawing.Point(0, 118);
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiRow.Size = new System.Drawing.Size(1000, 130);
            this._kpiRow.TabIndex = 1;
            // 
            // _kpiCard1
            // 
            this._kpiCard1.BackColor = System.Drawing.Color.White;
            this._kpiCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard1.Controls.Add(this._lblTodaySalesSub);
            this._kpiCard1.Controls.Add(this._lblTodaySalesVal);
            this._kpiCard1.Controls.Add(this._lblTodaySalesTitle);
            this._kpiCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard1.Location = new System.Drawing.Point(0, 0);
            this._kpiCard1.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard1.Name = "_kpiCard1";
            this._kpiCard1.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard1.Size = new System.Drawing.Size(322, 130);
            this._kpiCard1.TabIndex = 0;
            // 
            // _lblTodaySalesTitle
            // 
            this._lblTodaySalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodaySalesTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblTodaySalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblTodaySalesTitle.Location = new System.Drawing.Point(18, 14);
            this._lblTodaySalesTitle.Name = "_lblTodaySalesTitle";
            this._lblTodaySalesTitle.Size = new System.Drawing.Size(284, 20);
            this._lblTodaySalesTitle.TabIndex = 0;
            this._lblTodaySalesTitle.Text = "TODAY\'S SALES";
            // 
            // _lblTodaySalesVal
            // 
            this._lblTodaySalesVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodaySalesVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblTodaySalesVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblTodaySalesVal.Location = new System.Drawing.Point(18, 34);
            this._lblTodaySalesVal.Name = "_lblTodaySalesVal";
            this._lblTodaySalesVal.Size = new System.Drawing.Size(284, 44);
            this._lblTodaySalesVal.TabIndex = 1;
            this._lblTodaySalesVal.Text = "—";
            // 
            // _lblTodaySalesSub
            // 
            this._lblTodaySalesSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodaySalesSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTodaySalesSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblTodaySalesSub.Location = new System.Drawing.Point(18, 78);
            this._lblTodaySalesSub.Name = "_lblTodaySalesSub";
            this._lblTodaySalesSub.Size = new System.Drawing.Size(284, 22);
            this._lblTodaySalesSub.TabIndex = 2;
            this._lblTodaySalesSub.Text = "Counter total";
            // 
            // _kpiCard2
            // 
            this._kpiCard2.BackColor = System.Drawing.Color.White;
            this._kpiCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard2.Controls.Add(this._lblTodayOrdersSub);
            this._kpiCard2.Controls.Add(this._lblTodayOrdersVal);
            this._kpiCard2.Controls.Add(this._lblTodayOrdersTitle);
            this._kpiCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard2.Location = new System.Drawing.Point(338, 0);
            this._kpiCard2.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard2.Name = "_kpiCard2";
            this._kpiCard2.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard2.Size = new System.Drawing.Size(322, 130);
            this._kpiCard2.TabIndex = 1;
            // 
            // _lblTodayOrdersTitle
            // 
            this._lblTodayOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodayOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblTodayOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblTodayOrdersTitle.Location = new System.Drawing.Point(18, 14);
            this._lblTodayOrdersTitle.Name = "_lblTodayOrdersTitle";
            this._lblTodayOrdersTitle.Size = new System.Drawing.Size(284, 20);
            this._lblTodayOrdersTitle.TabIndex = 0;
            this._lblTodayOrdersTitle.Text = "TODAY\'S ORDERS";
            // 
            // _lblTodayOrdersVal
            // 
            this._lblTodayOrdersVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodayOrdersVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblTodayOrdersVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblTodayOrdersVal.Location = new System.Drawing.Point(18, 34);
            this._lblTodayOrdersVal.Name = "_lblTodayOrdersVal";
            this._lblTodayOrdersVal.Size = new System.Drawing.Size(284, 44);
            this._lblTodayOrdersVal.TabIndex = 1;
            this._lblTodayOrdersVal.Text = "—";
            // 
            // _lblTodayOrdersSub
            // 
            this._lblTodayOrdersSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblTodayOrdersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblTodayOrdersSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblTodayOrdersSub.Location = new System.Drawing.Point(18, 78);
            this._lblTodayOrdersSub.Name = "_lblTodayOrdersSub";
            this._lblTodayOrdersSub.Size = new System.Drawing.Size(284, 22);
            this._lblTodayOrdersSub.TabIndex = 2;
            this._lblTodayOrdersSub.Text = "Processed today";
            // 
            // _kpiCard3
            // 
            this._kpiCard3.BackColor = System.Drawing.Color.White;
            this._kpiCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard3.Controls.Add(this._lblCustomersSub);
            this._kpiCard3.Controls.Add(this._lblCustomersVal);
            this._kpiCard3.Controls.Add(this._lblCustomersTitle);
            this._kpiCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard3.Location = new System.Drawing.Point(676, 0);
            this._kpiCard3.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard3.Name = "_kpiCard3";
            this._kpiCard3.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard3.Size = new System.Drawing.Size(324, 130);
            this._kpiCard3.TabIndex = 2;
            // 
            // _lblCustomersTitle
            // 
            this._lblCustomersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustomersTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblCustomersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblCustomersTitle.Location = new System.Drawing.Point(18, 14);
            this._lblCustomersTitle.Name = "_lblCustomersTitle";
            this._lblCustomersTitle.Size = new System.Drawing.Size(286, 20);
            this._lblCustomersTitle.TabIndex = 0;
            this._lblCustomersTitle.Text = "ACTIVE CUSTOMERS";
            // 
            // _lblCustomersVal
            // 
            this._lblCustomersVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustomersVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblCustomersVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblCustomersVal.Location = new System.Drawing.Point(18, 34);
            this._lblCustomersVal.Name = "_lblCustomersVal";
            this._lblCustomersVal.Size = new System.Drawing.Size(286, 44);
            this._lblCustomersVal.TabIndex = 1;
            this._lblCustomersVal.Text = "—";
            // 
            // _lblCustomersSub
            // 
            this._lblCustomersSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblCustomersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblCustomersSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblCustomersSub.Location = new System.Drawing.Point(18, 78);
            this._lblCustomersSub.Name = "_lblCustomersSub";
            this._lblCustomersSub.Size = new System.Drawing.Size(286, 22);
            this._lblCustomersSub.TabIndex = 2;
            this._lblCustomersSub.Text = "Registered members";
            // 
            // _listCard
            // 
            this._listCard.BackColor = System.Drawing.Color.White;
            this._listCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._listCard.Controls.Add(this._gridHost);
            this._listCard.Controls.Add(this._lblListTitle);
            this._listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._listCard.Location = new System.Drawing.Point(0, 264);
            this._listCard.Margin = new System.Windows.Forms.Padding(0);
            this._listCard.Name = "_listCard";
            this._listCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this._listCard.Size = new System.Drawing.Size(1000, 396);
            this._listCard.TabIndex = 2;
            // 
            // _lblListTitle
            // 
            this._lblListTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblListTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._lblListTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblListTitle.Location = new System.Drawing.Point(20, 16);
            this._lblListTitle.Name = "_lblListTitle";
            this._lblListTitle.Size = new System.Drawing.Size(958, 32);
            this._lblListTitle.TabIndex = 0;
            this._lblListTitle.Text = "Today\'s Orders";
            // 
            // _gridHost
            // 
            this._gridHost.BackColor = System.Drawing.Color.White;
            this._gridHost.Controls.Add(this._lblEmpty);
            this._gridHost.Controls.Add(this._gridToday);
            this._gridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridHost.Location = new System.Drawing.Point(20, 48);
            this._gridHost.Name = "_gridHost";
            this._gridHost.Size = new System.Drawing.Size(958, 330);
            this._gridHost.TabIndex = 1;
            // 
            // _gridToday
            // 
            this._gridToday.BackgroundColor = System.Drawing.Color.White;
            this._gridToday.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridToday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._gridToday.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridToday.Location = new System.Drawing.Point(0, 0);
            this._gridToday.Name = "_gridToday";
            this._gridToday.Size = new System.Drawing.Size(958, 330);
            this._gridToday.TabIndex = 0;
            // 
            // _lblEmpty
            // 
            this._lblEmpty.BackColor = System.Drawing.Color.White;
            this._lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmpty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblEmpty.Location = new System.Drawing.Point(0, 0);
            this._lblEmpty.Name = "_lblEmpty";
            this._lblEmpty.Size = new System.Drawing.Size(958, 330);
            this._lblEmpty.TabIndex = 1;
            this._lblEmpty.Text = "No sales yet today";
            this._lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmpty.Visible = false;
            // 
            // StaffHomeView
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this._rootLayout);
            this.Controls.Add(this._lblLoading);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "StaffHomeView";
            this.Size = new System.Drawing.Size(1000, 660);
            this._rootLayout.ResumeLayout(false);
            this._heroCard.ResumeLayout(false);
            this._heroCard.PerformLayout();
            this._kpiRow.ResumeLayout(false);
            this._kpiCard1.ResumeLayout(false);
            this._kpiCard2.ResumeLayout(false);
            this._kpiCard3.ResumeLayout(false);
            this._listCard.ResumeLayout(false);
            this._gridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridToday)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _rootLayout;
        private System.Windows.Forms.Panel _heroCard;
        private System.Windows.Forms.Button _btnNewOrder;
        private System.Windows.Forms.Label _lblHeroTitle;
        private System.Windows.Forms.Label _lblHeroSub;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpiCard1;
        private System.Windows.Forms.Label _lblTodaySalesTitle;
        private System.Windows.Forms.Label _lblTodaySalesVal;
        private System.Windows.Forms.Label _lblTodaySalesSub;
        private System.Windows.Forms.Panel _kpiCard2;
        private System.Windows.Forms.Label _lblTodayOrdersTitle;
        private System.Windows.Forms.Label _lblTodayOrdersVal;
        private System.Windows.Forms.Label _lblTodayOrdersSub;
        private System.Windows.Forms.Panel _kpiCard3;
        private System.Windows.Forms.Label _lblCustomersTitle;
        private System.Windows.Forms.Label _lblCustomersVal;
        private System.Windows.Forms.Label _lblCustomersSub;
        private System.Windows.Forms.Panel _listCard;
        private System.Windows.Forms.Label _lblListTitle;
        private System.Windows.Forms.Panel _gridHost;
        private System.Windows.Forms.DataGridView _gridToday;
        private System.Windows.Forms.Label _lblEmpty;
    }
}
