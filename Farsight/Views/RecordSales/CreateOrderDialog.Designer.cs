namespace Farsight
{
    partial class CreateOrderDialog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _header;
        private System.Windows.Forms.Label _lblHeaderTitle;
        private System.Windows.Forms.Label _lblError;
        private System.Windows.Forms.Panel _footer;
        private System.Windows.Forms.Button _btnCancel;
        private System.Windows.Forms.Button _btnSubmit;
        private System.Windows.Forms.Panel _summaryPanel;
        private System.Windows.Forms.Label _lblSubtotal;
        private System.Windows.Forms.Label _lblPromo;
        private System.Windows.Forms.Label _lblPointsDisc;
        private System.Windows.Forms.Label _lblTotal;
        private System.Windows.Forms.Panel _body;
        private System.Windows.Forms.Panel _topInputs;
        private System.Windows.Forms.Label _lblCustomer;
        private System.Windows.Forms.ComboBox _cboCustomer;
        private System.Windows.Forms.Label _lblPointsAvail;
        private System.Windows.Forms.Label _lblRedeem;
        private System.Windows.Forms.NumericUpDown _numRedeemPoints;
        private System.Windows.Forms.Label _lblActivePromos;
        private System.Windows.Forms.ComboBox _cboPromo;
        private System.Windows.Forms.Button _btnAddPromo;
        private System.Windows.Forms.Label _lblMenuProduct;
        private System.Windows.Forms.ComboBox _cboProduct;
        private System.Windows.Forms.Label _lblQty;
        private System.Windows.Forms.NumericUpDown _numQty;
        private System.Windows.Forms.Button _btnAdd;
        private System.Windows.Forms.Button _btnRemove;
        private System.Windows.Forms.DataGridView _gridCart;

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
            this._header = new System.Windows.Forms.Panel();
            this._lblHeaderTitle = new System.Windows.Forms.Label();
            this._lblError = new System.Windows.Forms.Label();
            this._footer = new System.Windows.Forms.Panel();
            this._btnCancel = new System.Windows.Forms.Button();
            this._btnSubmit = new System.Windows.Forms.Button();
            this._summaryPanel = new System.Windows.Forms.Panel();
            this._lblTotal = new System.Windows.Forms.Label();
            this._lblPointsDisc = new System.Windows.Forms.Label();
            this._lblPromo = new System.Windows.Forms.Label();
            this._lblSubtotal = new System.Windows.Forms.Label();
            this._body = new System.Windows.Forms.Panel();
            this._gridCart = new System.Windows.Forms.DataGridView();
            this._topInputs = new System.Windows.Forms.Panel();
            this._btnRemove = new System.Windows.Forms.Button();
            this._btnAdd = new System.Windows.Forms.Button();
            this._numQty = new System.Windows.Forms.NumericUpDown();
            this._lblQty = new System.Windows.Forms.Label();
            this._cboProduct = new System.Windows.Forms.ComboBox();
            this._lblMenuProduct = new System.Windows.Forms.Label();
            this._btnAddPromo = new System.Windows.Forms.Button();
            this._cboPromo = new System.Windows.Forms.ComboBox();
            this._lblActivePromos = new System.Windows.Forms.Label();
            this._numRedeemPoints = new System.Windows.Forms.NumericUpDown();
            this._lblRedeem = new System.Windows.Forms.Label();
            this._lblPointsAvail = new System.Windows.Forms.Label();
            this._cboCustomer = new System.Windows.Forms.ComboBox();
            this._lblCustomer = new System.Windows.Forms.Label();
            this._header.SuspendLayout();
            this._footer.SuspendLayout();
            this._summaryPanel.SuspendLayout();
            this._body.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._gridCart)).BeginInit();
            this._topInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numQty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._numRedeemPoints)).BeginInit();
            this.SuspendLayout();

            // _header
            this._header.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._header.Controls.Add(this._lblHeaderTitle);
            this._header.Dock = System.Windows.Forms.DockStyle.Top;
            this._header.Height = 58;
            this._header.Name = "_header";

            // _lblHeaderTitle
            this._lblHeaderTitle.AutoSize = true;
            this._lblHeaderTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblHeaderTitle.ForeColor = System.Drawing.Color.White;
            this._lblHeaderTitle.Location = new System.Drawing.Point(20, 16);
            this._lblHeaderTitle.Name = "_lblHeaderTitle";
            this._lblHeaderTitle.Text = "Create New Customer Order";
            this._lblHeaderTitle.UseMnemonic = false;

            // _lblError
            this._lblError.BackColor = System.Drawing.Color.FromArgb(254, 242, 242);
            this._lblError.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblError.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblError.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this._lblError.Height = 36;
            this._lblError.Name = "_lblError";
            this._lblError.Padding = new System.Windows.Forms.Padding(20, 6, 20, 6);
            this._lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this._lblError.UseMnemonic = false;
            this._lblError.Visible = false;

            // _footer
            this._footer.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this._footer.Controls.Add(this._btnCancel);
            this._footer.Controls.Add(this._btnSubmit);
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Height = 62;
            this._footer.Name = "_footer";

            // _btnCancel
            this._btnCancel.BackColor = System.Drawing.Color.White;
            this._btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancel.Location = new System.Drawing.Point(446, 13);
            this._btnCancel.Name = "_btnCancel";
            this._btnCancel.Size = new System.Drawing.Size(92, 36);
            this._btnCancel.Text = "Cancel";
            this._btnCancel.UseVisualStyleBackColor = false;

            // _btnSubmit
            this._btnSubmit.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._btnSubmit.FlatAppearance.BorderSize = 0;
            this._btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnSubmit.ForeColor = System.Drawing.Color.White;
            this._btnSubmit.Location = new System.Drawing.Point(546, 13);
            this._btnSubmit.Name = "_btnSubmit";
            this._btnSubmit.Size = new System.Drawing.Size(118, 36);
            this._btnSubmit.Text = "Record Order";
            this._btnSubmit.UseVisualStyleBackColor = false;

            // _summaryPanel
            this._summaryPanel.BackColor = System.Drawing.Color.FromArgb(255, 247, 237);
            this._summaryPanel.Controls.Add(this._lblSubtotal);
            this._summaryPanel.Controls.Add(this._lblPromo);
            this._summaryPanel.Controls.Add(this._lblPointsDisc);
            this._summaryPanel.Controls.Add(this._lblTotal);
            this._summaryPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._summaryPanel.Height = 104;
            this._summaryPanel.Name = "_summaryPanel";
            this._summaryPanel.Padding = new System.Windows.Forms.Padding(20, 8, 20, 8);

            // _lblSubtotal
            this._lblSubtotal.AutoSize = true;
            this._lblSubtotal.Location = new System.Drawing.Point(20, 8);
            this._lblSubtotal.Name = "_lblSubtotal";
            this._lblSubtotal.Text = "Subtotal: ₱0.00";
            this._lblSubtotal.UseMnemonic = false;

            // _lblPromo
            this._lblPromo.AutoSize = true;
            this._lblPromo.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblPromo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblPromo.Location = new System.Drawing.Point(20, 32);
            this._lblPromo.Name = "_lblPromo";
            this._lblPromo.Text = "Promo Discount: None";
            this._lblPromo.UseMnemonic = false;

            // _lblPointsDisc
            this._lblPointsDisc.AutoSize = true;
            this._lblPointsDisc.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblPointsDisc.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblPointsDisc.Location = new System.Drawing.Point(20, 52);
            this._lblPointsDisc.Name = "_lblPointsDisc";
            this._lblPointsDisc.Text = "Loyalty Points Discount: ₱0.00";
            this._lblPointsDisc.UseMnemonic = false;

            // _lblTotal
            this._lblTotal.AutoSize = true;
            this._lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this._lblTotal.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this._lblTotal.Location = new System.Drawing.Point(20, 74);
            this._lblTotal.Name = "_lblTotal";
            this._lblTotal.Text = "Total: ₱0.00";
            this._lblTotal.UseMnemonic = false;

            // _body
            this._body.Controls.Add(this._gridCart);
            this._body.Controls.Add(this._topInputs);
            this._body.Dock = System.Windows.Forms.DockStyle.Fill;
            this._body.Name = "_body";
            this._body.Padding = new System.Windows.Forms.Padding(20, 12, 20, 10);

            // _topInputs
            this._topInputs.BackColor = System.Drawing.Color.White;
            this._topInputs.Controls.Add(this._lblCustomer);
            this._topInputs.Controls.Add(this._cboCustomer);
            this._topInputs.Controls.Add(this._lblPointsAvail);
            this._topInputs.Controls.Add(this._lblRedeem);
            this._topInputs.Controls.Add(this._numRedeemPoints);
            this._topInputs.Controls.Add(this._lblActivePromos);
            this._topInputs.Controls.Add(this._cboPromo);
            this._topInputs.Controls.Add(this._btnAddPromo);
            this._topInputs.Controls.Add(this._lblMenuProduct);
            this._topInputs.Controls.Add(this._cboProduct);
            this._topInputs.Controls.Add(this._lblQty);
            this._topInputs.Controls.Add(this._numQty);
            this._topInputs.Controls.Add(this._btnAdd);
            this._topInputs.Controls.Add(this._btnRemove);
            this._topInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this._topInputs.Height = 232;
            this._topInputs.Name = "_topInputs";

            // _lblCustomer
            this._lblCustomer.AutoSize = true;
            this._lblCustomer.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblCustomer.Location = new System.Drawing.Point(0, 0);
            this._lblCustomer.Name = "_lblCustomer";
            this._lblCustomer.Text = "Customer";
            this._lblCustomer.UseMnemonic = false;

            // _cboCustomer
            this._cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboCustomer.Location = new System.Drawing.Point(0, 20);
            this._cboCustomer.Name = "_cboCustomer";
            this._cboCustomer.Size = new System.Drawing.Size(640, 25);

            // _lblPointsAvail
            this._lblPointsAvail.AutoSize = true;
            this._lblPointsAvail.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblPointsAvail.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this._lblPointsAvail.Location = new System.Drawing.Point(0, 62);
            this._lblPointsAvail.Name = "_lblPointsAvail";
            this._lblPointsAvail.Text = "Loyalty Points: Walk-in customer (not eligible)";
            this._lblPointsAvail.UseMnemonic = false;

            // _lblRedeem
            this._lblRedeem.AutoSize = true;
            this._lblRedeem.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblRedeem.Location = new System.Drawing.Point(360, 62);
            this._lblRedeem.Name = "_lblRedeem";
            this._lblRedeem.Text = "Redeem Pts (1 pt = ₱1):";
            this._lblRedeem.UseMnemonic = false;

            // _numRedeemPoints
            this._numRedeemPoints.Enabled = false;
            this._numRedeemPoints.Location = new System.Drawing.Point(522, 58);
            this._numRedeemPoints.Maximum = new decimal(new int[] { 0, 0, 0, 0 });
            this._numRedeemPoints.Name = "_numRedeemPoints";
            this._numRedeemPoints.Size = new System.Drawing.Size(118, 25);

            // _lblActivePromos
            this._lblActivePromos.AutoSize = true;
            this._lblActivePromos.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblActivePromos.ForeColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._lblActivePromos.Location = new System.Drawing.Point(0, 102);
            this._lblActivePromos.Name = "_lblActivePromos";
            this._lblActivePromos.Text = "Active Promotions (click Add Bundle to include all promo items)";
            this._lblActivePromos.UseMnemonic = false;

            // _cboPromo
            this._cboPromo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboPromo.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this._cboPromo.Location = new System.Drawing.Point(0, 122);
            this._cboPromo.Name = "_cboPromo";
            this._cboPromo.Size = new System.Drawing.Size(516, 23);

            // _btnAddPromo
            this._btnAddPromo.BackColor = System.Drawing.Color.FromArgb(194, 65, 12);
            this._btnAddPromo.FlatAppearance.BorderSize = 0;
            this._btnAddPromo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAddPromo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAddPromo.ForeColor = System.Drawing.Color.White;
            this._btnAddPromo.Location = new System.Drawing.Point(524, 121);
            this._btnAddPromo.Name = "_btnAddPromo";
            this._btnAddPromo.Size = new System.Drawing.Size(116, 28);
            this._btnAddPromo.Text = "Add Bundle";
            this._btnAddPromo.UseVisualStyleBackColor = false;

            // _lblMenuProduct
            this._lblMenuProduct.AutoSize = true;
            this._lblMenuProduct.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblMenuProduct.Location = new System.Drawing.Point(0, 162);
            this._lblMenuProduct.Name = "_lblMenuProduct";
            this._lblMenuProduct.Text = "Menu Product";
            this._lblMenuProduct.UseMnemonic = false;

            // _cboProduct
            this._cboProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboProduct.Location = new System.Drawing.Point(0, 182);
            this._cboProduct.Name = "_cboProduct";
            this._cboProduct.Size = new System.Drawing.Size(340, 25);

            // _lblQty
            this._lblQty.AutoSize = true;
            this._lblQty.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this._lblQty.Location = new System.Drawing.Point(350, 162);
            this._lblQty.Name = "_lblQty";
            this._lblQty.Text = "Qty";
            this._lblQty.UseMnemonic = false;

            // _numQty
            this._numQty.Location = new System.Drawing.Point(350, 182);
            this._numQty.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this._numQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this._numQty.Name = "_numQty";
            this._numQty.Size = new System.Drawing.Size(68, 25);
            this._numQty.Value = new decimal(new int[] { 1, 0, 0, 0 });

            // _btnAdd
            this._btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this._btnAdd.FlatAppearance.BorderSize = 0;
            this._btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAdd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnAdd.ForeColor = System.Drawing.Color.White;
            this._btnAdd.Location = new System.Drawing.Point(428, 181);
            this._btnAdd.Name = "_btnAdd";
            this._btnAdd.Size = new System.Drawing.Size(102, 30);
            this._btnAdd.Text = "Add Item";
            this._btnAdd.UseVisualStyleBackColor = false;

            // _btnRemove
            this._btnRemove.BackColor = System.Drawing.Color.White;
            this._btnRemove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this._btnRemove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRemove.Location = new System.Drawing.Point(538, 181);
            this._btnRemove.Name = "_btnRemove";
            this._btnRemove.Size = new System.Drawing.Size(102, 30);
            this._btnRemove.Text = "Remove";
            this._btnRemove.UseVisualStyleBackColor = false;

            // _gridCart
            this._gridCart.BackgroundColor = System.Drawing.Color.White;
            this._gridCart.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._gridCart.Dock = System.Windows.Forms.DockStyle.Fill;
            this._gridCart.Name = "_gridCart";
            this._gridCart.ReadOnly = true;
            this._gridCart.RowHeadersVisible = false;

            // CreateOrderDialog
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(680, 680);
            this.Controls.Add(this._body);
            this.Controls.Add(this._summaryPanel);
            this.Controls.Add(this._lblError);
            this.Controls.Add(this._footer);
            this.Controls.Add(this._header);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateOrderDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create New Customer Order";
            this._header.ResumeLayout(false);
            this._header.PerformLayout();
            this._footer.ResumeLayout(false);
            this._summaryPanel.ResumeLayout(false);
            this._summaryPanel.PerformLayout();
            this._body.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._gridCart)).EndInit();
            this._topInputs.ResumeLayout(false);
            this._topInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._numQty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._numRedeemPoints)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
