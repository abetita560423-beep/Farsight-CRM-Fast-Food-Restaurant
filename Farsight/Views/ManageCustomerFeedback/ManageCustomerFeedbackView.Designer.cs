namespace Farsight.Views
{
    partial class ManageCustomerFeedbackView
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlToolbar;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnAddFeedback;
        private System.Windows.Forms.Button btnRequestPoints;
        private System.Windows.Forms.DataGridView dgvFeedback;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlToolbar = new System.Windows.Forms.Panel();
            this.btnRequestPoints = new System.Windows.Forms.Button();
            this.btnAddFeedback = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.dgvFeedback = new System.Windows.Forms.DataGridView();
            this.pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlToolbar
            // 
            this.pnlToolbar.BackColor = System.Drawing.Color.White;
            this.pnlToolbar.Controls.Add(this.btnRequestPoints);
            this.pnlToolbar.Controls.Add(this.btnAddFeedback);
            this.pnlToolbar.Controls.Add(this.lblTitle);
            this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
            this.pnlToolbar.Name = "pnlToolbar";
            this.pnlToolbar.Size = new System.Drawing.Size(960, 64);
            this.pnlToolbar.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(23)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(20, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(268, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Manage Customer Feedback";
            this.lblTitle.UseMnemonic = false;
            // 
            // btnRequestPoints
            // 
            this.btnRequestPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRequestPoints.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnRequestPoints.FlatAppearance.BorderSize = 0;
            this.btnRequestPoints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRequestPoints.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRequestPoints.ForeColor = System.Drawing.Color.White;
            this.btnRequestPoints.Location = new System.Drawing.Point(626, 14);
            this.btnRequestPoints.Name = "btnRequestPoints";
            this.btnRequestPoints.Size = new System.Drawing.Size(166, 36);
            this.btnRequestPoints.TabIndex = 1;
            this.btnRequestPoints.Text = "Request Loyalty Points";
            this.btnRequestPoints.UseVisualStyleBackColor = false;
            // 
            // btnAddFeedback
            // 
            this.btnAddFeedback.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddFeedback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(65)))), ((int)(((byte)(12)))));
            this.btnAddFeedback.FlatAppearance.BorderSize = 0;
            this.btnAddFeedback.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFeedback.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAddFeedback.ForeColor = System.Drawing.Color.White;
            this.btnAddFeedback.Location = new System.Drawing.Point(804, 14);
            this.btnAddFeedback.Name = "btnAddFeedback";
            this.btnAddFeedback.Size = new System.Drawing.Size(136, 36);
            this.btnAddFeedback.TabIndex = 2;
            this.btnAddFeedback.Text = "+ Add Feedback";
            this.btnAddFeedback.UseVisualStyleBackColor = false;
            // 
            // dgvFeedback
            // 
            this.dgvFeedback.AllowUserToAddRows = false;
            this.dgvFeedback.AllowUserToDeleteRows = false;
            this.dgvFeedback.BackgroundColor = System.Drawing.Color.White;
            this.dgvFeedback.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFeedback.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFeedback.Location = new System.Drawing.Point(0, 64);
            this.dgvFeedback.Name = "dgvFeedback";
            this.dgvFeedback.ReadOnly = true;
            this.dgvFeedback.RowHeadersVisible = false;
            this.dgvFeedback.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFeedback.Size = new System.Drawing.Size(960, 496);
            this.dgvFeedback.TabIndex = 1;
            // 
            // ManageCustomerFeedbackView
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.Controls.Add(this.dgvFeedback);
            this.Controls.Add(this.pnlToolbar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "ManageCustomerFeedbackView";
            this.Size = new System.Drawing.Size(960, 560);
            this.pnlToolbar.ResumeLayout(false);
            this.pnlToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeedback)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
