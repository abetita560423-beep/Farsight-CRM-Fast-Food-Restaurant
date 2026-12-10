namespace Farsight
{
    partial class ManagerDashboardView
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
            this._lblSalesTitle = new System.Windows.Forms.Label();
            this._lblSalesVal = new System.Windows.Forms.Label();
            this._lblSalesSub = new System.Windows.Forms.Label();
            this._kpiCard2 = new System.Windows.Forms.Panel();
            this._lblOrdersTitle = new System.Windows.Forms.Label();
            this._lblOrdersVal = new System.Windows.Forms.Label();
            this._lblOrdersSub = new System.Windows.Forms.Label();
            this._kpiCard3 = new System.Windows.Forms.Panel();
            this._lblFeedbackTitle = new System.Windows.Forms.Label();
            this._lblFeedbackVal = new System.Windows.Forms.Label();
            this._lblFeedbackSub = new System.Windows.Forms.Label();
            this._kpiCard4 = new System.Windows.Forms.Panel();
            this._lblMembersTitle = new System.Windows.Forms.Label();
            this._lblMembersVal = new System.Windows.Forms.Label();
            this._lblMembersSub = new System.Windows.Forms.Label();
            this._recentCard = new System.Windows.Forms.Panel();
            this._lblRecentTitle = new System.Windows.Forms.Label();
            this._gridHost = new System.Windows.Forms.Panel();
            this._gridRecent = new System.Windows.Forms.DataGridView();
            this._lblEmpty = new System.Windows.Forms.Label();
            this._rootLayout.SuspendLayout();
            this._kpiRow.SuspendLayout();
            this._kpiCard1.SuspendLayout();
            this._kpiCard2.SuspendLayout();
            this._kpiCard3.SuspendLayout();
            this._kpiCard4.SuspendLayout();
            this._recentCard.SuspendLayout();
            this._gridHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridRecent)).BeginInit();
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
            this._lblLoading.Text = "Loading branch metrics...";
            this._lblLoading.Visible = false;
            // 
            // _rootLayout
            // 
            this._rootLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._rootLayout.ColumnCount = 1;
            this._rootLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Controls.Add(this._kpiRow, 0, 0);
            this._rootLayout.Controls.Add(this._recentCard, 0, 1);
            this._rootLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rootLayout.Location = new System.Drawing.Point(0, 0);
            this._rootLayout.Name = "_rootLayout";
            this._rootLayout.RowCount = 2;
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 146F));
            this._rootLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._rootLayout.Size = new System.Drawing.Size(1000, 660);
            this._rootLayout.TabIndex = 1;
            // 
            // _kpiRow
            // 
            this._kpiRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._kpiRow.ColumnCount = 7;
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this._kpiRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this._kpiRow.Controls.Add(this._kpiCard1, 0, 0);
            this._kpiRow.Controls.Add(this._kpiCard2, 2, 0);
            this._kpiRow.Controls.Add(this._kpiCard3, 4, 0);
            this._kpiRow.Controls.Add(this._kpiCard4, 6, 0);
            this._kpiRow.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiRow.Location = new System.Drawing.Point(0, 0);
            this._kpiRow.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            this._kpiRow.Name = "_kpiRow";
            this._kpiRow.RowCount = 1;
            this._kpiRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._kpiRow.Size = new System.Drawing.Size(1000, 130);
            this._kpiRow.TabIndex = 0;
            // 
            // _kpiCard1
            // 
            this._kpiCard1.BackColor = System.Drawing.Color.White;
            this._kpiCard1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard1.Controls.Add(this._lblSalesSub);
            this._kpiCard1.Controls.Add(this._lblSalesVal);
            this._kpiCard1.Controls.Add(this._lblSalesTitle);
            this._kpiCard1.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard1.Location = new System.Drawing.Point(0, 0);
            this._kpiCard1.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard1.Name = "_kpiCard1";
            this._kpiCard1.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard1.Size = new System.Drawing.Size(238, 130);
            this._kpiCard1.TabIndex = 0;
            // 
            // _lblSalesTitle
            // 
            this._lblSalesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblSalesTitle.Location = new System.Drawing.Point(18, 14);
            this._lblSalesTitle.Name = "_lblSalesTitle";
            this._lblSalesTitle.Size = new System.Drawing.Size(200, 20);
            this._lblSalesTitle.TabIndex = 0;
            this._lblSalesTitle.Text = "TODAY\'S SALES";
            // 
            // _lblSalesVal
            // 
            this._lblSalesVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblSalesVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblSalesVal.Location = new System.Drawing.Point(18, 34);
            this._lblSalesVal.Name = "_lblSalesVal";
            this._lblSalesVal.Size = new System.Drawing.Size(200, 44);
            this._lblSalesVal.TabIndex = 1;
            this._lblSalesVal.Text = "—";
            // 
            // _lblSalesSub
            // 
            this._lblSalesSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblSalesSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSalesSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblSalesSub.Location = new System.Drawing.Point(18, 78);
            this._lblSalesSub.Name = "_lblSalesSub";
            this._lblSalesSub.Size = new System.Drawing.Size(200, 22);
            this._lblSalesSub.TabIndex = 2;
            this._lblSalesSub.Text = "Branch total";
            // 
            // _kpiCard2
            // 
            this._kpiCard2.BackColor = System.Drawing.Color.White;
            this._kpiCard2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard2.Controls.Add(this._lblOrdersSub);
            this._kpiCard2.Controls.Add(this._lblOrdersVal);
            this._kpiCard2.Controls.Add(this._lblOrdersTitle);
            this._kpiCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard2.Location = new System.Drawing.Point(254, 0);
            this._kpiCard2.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard2.Name = "_kpiCard2";
            this._kpiCard2.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard2.Size = new System.Drawing.Size(238, 130);
            this._kpiCard2.TabIndex = 1;
            // 
            // _lblOrdersTitle
            // 
            this._lblOrdersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblOrdersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblOrdersTitle.Location = new System.Drawing.Point(18, 14);
            this._lblOrdersTitle.Name = "_lblOrdersTitle";
            this._lblOrdersTitle.Size = new System.Drawing.Size(200, 20);
            this._lblOrdersTitle.TabIndex = 0;
            this._lblOrdersTitle.Text = "ORDERS";
            // 
            // _lblOrdersVal
            // 
            this._lblOrdersVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblOrdersVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblOrdersVal.Location = new System.Drawing.Point(18, 34);
            this._lblOrdersVal.Name = "_lblOrdersVal";
            this._lblOrdersVal.Size = new System.Drawing.Size(200, 44);
            this._lblOrdersVal.TabIndex = 1;
            this._lblOrdersVal.Text = "—";
            // 
            // _lblOrdersSub
            // 
            this._lblOrdersSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblOrdersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblOrdersSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblOrdersSub.Location = new System.Drawing.Point(18, 78);
            this._lblOrdersSub.Name = "_lblOrdersSub";
            this._lblOrdersSub.Size = new System.Drawing.Size(200, 22);
            this._lblOrdersSub.TabIndex = 2;
            this._lblOrdersSub.Text = "Completed today";
            // 
            // _kpiCard3
            // 
            this._kpiCard3.BackColor = System.Drawing.Color.White;
            this._kpiCard3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard3.Controls.Add(this._lblFeedbackSub);
            this._kpiCard3.Controls.Add(this._lblFeedbackVal);
            this._kpiCard3.Controls.Add(this._lblFeedbackTitle);
            this._kpiCard3.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard3.Location = new System.Drawing.Point(508, 0);
            this._kpiCard3.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard3.Name = "_kpiCard3";
            this._kpiCard3.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard3.Size = new System.Drawing.Size(238, 130);
            this._kpiCard3.TabIndex = 2;
            // 
            // _lblFeedbackTitle
            // 
            this._lblFeedbackTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblFeedbackTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblFeedbackTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblFeedbackTitle.Location = new System.Drawing.Point(18, 14);
            this._lblFeedbackTitle.Name = "_lblFeedbackTitle";
            this._lblFeedbackTitle.Size = new System.Drawing.Size(200, 20);
            this._lblFeedbackTitle.TabIndex = 0;
            this._lblFeedbackTitle.Text = "OPEN FEEDBACK";
            // 
            // _lblFeedbackVal
            // 
            this._lblFeedbackVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblFeedbackVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblFeedbackVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblFeedbackVal.Location = new System.Drawing.Point(18, 34);
            this._lblFeedbackVal.Name = "_lblFeedbackVal";
            this._lblFeedbackVal.Size = new System.Drawing.Size(200, 44);
            this._lblFeedbackVal.TabIndex = 1;
            this._lblFeedbackVal.Text = "—";
            // 
            // _lblFeedbackSub
            // 
            this._lblFeedbackSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblFeedbackSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblFeedbackSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblFeedbackSub.Location = new System.Drawing.Point(18, 78);
            this._lblFeedbackSub.Name = "_lblFeedbackSub";
            this._lblFeedbackSub.Size = new System.Drawing.Size(200, 22);
            this._lblFeedbackSub.TabIndex = 2;
            this._lblFeedbackSub.Text = "Needs follow-up";
            // 
            // _kpiCard4
            // 
            this._kpiCard4.BackColor = System.Drawing.Color.White;
            this._kpiCard4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._kpiCard4.Controls.Add(this._lblMembersSub);
            this._kpiCard4.Controls.Add(this._lblMembersVal);
            this._kpiCard4.Controls.Add(this._lblMembersTitle);
            this._kpiCard4.Dock = System.Windows.Forms.DockStyle.Fill;
            this._kpiCard4.Location = new System.Drawing.Point(762, 0);
            this._kpiCard4.Margin = new System.Windows.Forms.Padding(0);
            this._kpiCard4.Name = "_kpiCard4";
            this._kpiCard4.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this._kpiCard4.Size = new System.Drawing.Size(238, 130);
            this._kpiCard4.TabIndex = 3;
            // 
            // _lblMembersTitle
            // 
            this._lblMembersTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblMembersTitle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._lblMembersTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this._lblMembersTitle.Location = new System.Drawing.Point(18, 14);
            this._lblMembersTitle.Name = "_lblMembersTitle";
            this._lblMembersTitle.Size = new System.Drawing.Size(200, 20);
            this._lblMembersTitle.TabIndex = 0;
            this._lblMembersTitle.Text = "LOYALTY MEMBERS";
            // 
            // _lblMembersVal
            // 
            this._lblMembersVal.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblMembersVal.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this._lblMembersVal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblMembersVal.Location = new System.Drawing.Point(18, 34);
            this._lblMembersVal.Name = "_lblMembersVal";
            this._lblMembersVal.Size = new System.Drawing.Size(200, 44);
            this._lblMembersVal.TabIndex = 1;
            this._lblMembersVal.Text = "—";
            // 
            // _lblMembersSub
            // 
            this._lblMembersSub.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblMembersSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblMembersSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this._lblMembersSub.Location = new System.Drawing.Point(18, 78);
            this._lblMembersSub.Name = "_lblMembersSub";
            this._lblMembersSub.Size = new System.Drawing.Size(200, 22);
            this._lblMembersSub.TabIndex = 2;
            this._lblMembersSub.Text = "Active profiles";
            // 
            // _recentCard
            // 
            this._recentCard.BackColor = System.Drawing.Color.White;
            this._recentCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._recentCard.Controls.Add(this._gridHost);
            this._recentCard.Controls.Add(this._lblRecentTitle);
            this._recentCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this._recentCard.Location = new System.Drawing.Point(0, 146);
            this._recentCard.Margin = new System.Windows.Forms.Padding(0);
            this._recentCard.Name = "_recentCard";
            this._recentCard.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this._recentCard.Size = new System.Drawing.Size(1000, 514);
            this._recentCard.TabIndex = 1;
            // 
            // _lblRecentTitle
            // 
            this._lblRecentTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblRecentTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this._lblRecentTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this._lblRecentTitle.Location = new System.Drawing.Point(20, 16);
            this._lblRecentTitle.Name = "_lblRecentTitle";
            this._lblRecentTitle.Size = new System.Drawing.Size(958, 34);
            this._lblRecentTitle.TabIndex = 0;
            this._lblRecentTitle.Text = "Recent Orders (Double-click to view items)";
            // 
            // _gridHost
            // 
            this._gridHost.BackColor = System.Drawing.Color.White;
            this._gridHost.Controls.Add(this._lblEmpty);
            this._gridHost.Controls.Add(this._gridRecent);
            this._gridHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridHost.Location = new System.Drawing.Point(20, 50);
            this._gridHost.Name = "_gridHost";
            this._gridHost.Size = new System.Drawing.Size(958, 446);
            this._gridHost.TabIndex = 1;
            // 
            // _gridRecent
            // 
            this._gridRecent.BackgroundColor = System.Drawing.Color.White;
            this._gridRecent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridRecent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this._gridRecent.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridRecent.Location = new System.Drawing.Point(0, 0);
            this._gridRecent.Name = "_gridRecent";
            this._gridRecent.Size = new System.Drawing.Size(958, 446);
            this._gridRecent.TabIndex = 0;
            // 
            // _lblEmpty
            // 
            this._lblEmpty.BackColor = System.Drawing.Color.White;
            this._lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblEmpty.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._lblEmpty.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this._lblEmpty.Location = new System.Drawing.Point(0, 0);
            this._lblEmpty.Name = "_lblEmpty";
            this._lblEmpty.Size = new System.Drawing.Size(958, 446);
            this._lblEmpty.TabIndex = 1;
            this._lblEmpty.Text = "No sales yet";
            this._lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this._lblEmpty.Visible = false;
            // 
            // ManagerDashboardView
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this._rootLayout);
            this.Controls.Add(this._lblLoading);
            this.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Name = "ManagerDashboardView";
            this.Size = new System.Drawing.Size(1000, 660);
            this._rootLayout.ResumeLayout(false);
            this._kpiRow.ResumeLayout(false);
            this._kpiCard1.ResumeLayout(false);
            this._kpiCard2.ResumeLayout(false);
            this._kpiCard3.ResumeLayout(false);
            this._kpiCard4.ResumeLayout(false);
            this._recentCard.ResumeLayout(false);
            this._gridHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridRecent)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label _lblLoading;
        private System.Windows.Forms.TableLayoutPanel _rootLayout;
        private System.Windows.Forms.TableLayoutPanel _kpiRow;
        private System.Windows.Forms.Panel _kpiCard1;
        private System.Windows.Forms.Label _lblSalesTitle;
        private System.Windows.Forms.Label _lblSalesVal;
        private System.Windows.Forms.Label _lblSalesSub;
        private System.Windows.Forms.Panel _kpiCard2;
        private System.Windows.Forms.Label _lblOrdersTitle;
        private System.Windows.Forms.Label _lblOrdersVal;
        private System.Windows.Forms.Label _lblOrdersSub;
        private System.Windows.Forms.Panel _kpiCard3;
        private System.Windows.Forms.Label _lblFeedbackTitle;
        private System.Windows.Forms.Label _lblFeedbackVal;
        private System.Windows.Forms.Label _lblFeedbackSub;
        private System.Windows.Forms.Panel _kpiCard4;
        private System.Windows.Forms.Label _lblMembersTitle;
        private System.Windows.Forms.Label _lblMembersVal;
        private System.Windows.Forms.Label _lblMembersSub;
        private System.Windows.Forms.Panel _recentCard;
        private System.Windows.Forms.Label _lblRecentTitle;
        private System.Windows.Forms.Panel _gridHost;
        private System.Windows.Forms.DataGridView _gridRecent;
        private System.Windows.Forms.Label _lblEmpty;
    }
}
