using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class CreateOrderDialog : Form
    {
        private readonly OrdersService _ordersController;
        private readonly OrderDialogData _data;
        private readonly List<OrderCartLine> _cart = new List<OrderCartLine>();
        private int? _selectedPromotionId = null;
        private bool _updatingPointsBound = false;

        public CreateOrderDialog()
        {
            InitializeComponent();
        }

        public CreateOrderDialog(OrdersService OrdersService, OrderDialogData data) : this()
        {
            _ordersController = OrdersService;
            _data = data ?? new OrderDialogData();

            Theme.ApplySecondaryButton(_btnCancel);
            Theme.ApplyPrimaryButton(_btnSubmit);
            Theme.ApplyPrimaryButton(_btnAddPromo);
            Theme.ApplyBlueButton(_btnAdd);
            Theme.ApplySecondaryButton(_btnRemove);
            Theme.ApplyGridTheme(_gridCart);

            BindLookups();
            WireEvents();
            UpdateCustomerPointsState();
            RefreshCartAndSummary();
        }

        private void BindLookups()
        {
            _cboCustomer.Items.Clear();
            _cboCustomer.Items.Add(new CustomerChoiceItem(null));
            foreach (var c in _data.Customers)
            {
                _cboCustomer.Items.Add(new CustomerChoiceItem(c));
            }
            _cboCustomer.SelectedIndex = 0;

            _cboPromo.Items.Clear();
            if (_data.ActivePromotions != null && _data.ActivePromotions.Count > 0)
            {
                foreach (var promo in _data.ActivePromotions)
                {
                    _cboPromo.Items.Add(new PromoChoiceItem(promo));
                }
                _cboPromo.SelectedIndex = 0;
                _cboPromo.Enabled = true;
                _btnAddPromo.Enabled = true;
            }
            else
            {
                _cboPromo.Items.Add("No active promotions right now");
                _cboPromo.SelectedIndex = 0;
                _cboPromo.Enabled = false;
                _btnAddPromo.Enabled = false;
            }

            _cboProduct.Items.Clear();
            foreach (var p in _data.Products)
            {
                _cboProduct.Items.Add(new ProductChoiceItem(p));
            }
            if (_cboProduct.Items.Count > 0) _cboProduct.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            _cboCustomer.SelectedIndexChanged += (s, e) =>
            {
                UpdateCustomerPointsState();
                RefreshCartAndSummary();
            };
            _numRedeemPoints.ValueChanged += (s, e) => { if (!_updatingPointsBound) RefreshCartAndSummary(); };
            _cboPromo.SelectedIndexChanged += (s, e) => RefreshCartAndSummary();
            _btnAddPromo.Click += (s, e) => AddSelectedPromoBundle();
            _btnAdd.Click += (s, e) => AddSelectedProduct();
            _btnRemove.Click += (s, e) => RemoveSelectedLine();
            _btnSubmit.Click += async (s, e) => await SubmitAsync();
        }

        private CustomerItem GetSelectedCustomer()
        {
            if (_cboCustomer.SelectedItem is CustomerChoiceItem choice)
            {
                return choice.Customer;
            }
            return null;
        }

        private void UpdateCustomerPointsState()
        {
            var cust = GetSelectedCustomer();
            if (cust == null)
            {
                _lblPointsAvail.Text = "Loyalty Points: Walk-in customer (not eligible)";
                _lblPointsAvail.ForeColor = Theme.SecondaryText;
                _numRedeemPoints.Value = 0;
                _numRedeemPoints.Maximum = 0;
                _numRedeemPoints.Enabled = false;
            }
            else
            {
                int pts = Math.Max(0, cust.LoyaltyPoints);
                _lblPointsAvail.Text = $"Available Loyalty Points: {pts:N0} pts (worth up to ₱{pts:N2})";
                _lblPointsAvail.ForeColor = pts > 0 ? Theme.PrimaryBlue : Theme.SecondaryText;
                _numRedeemPoints.Maximum = pts;
                if (_numRedeemPoints.Value > pts) _numRedeemPoints.Value = pts;
                _numRedeemPoints.Enabled = pts > 0;
            }
        }

        private void AddSelectedPromoBundle()
        {
            if (!(_cboPromo.SelectedItem is PromoChoiceItem promoChoice)) return;
            var promo = promoChoice.Promotion;
            if (promo == null || promo.ProductIds == null || promo.ProductIds.Count == 0) return;
            _selectedPromotionId = promo.PromotionId;

            foreach (int pid in promo.ProductIds)
            {
                var prod = _data.Products.Find(p => p.ProductId == pid);
                if (prod == null) continue;

                var existing = _cart.Find(x => x.ProductId == prod.ProductId);
                if (existing != null) existing.Quantity += 1;
                else
                {
                    _cart.Add(new OrderCartLine
                    {
                        ProductId = prod.ProductId,
                        ProductName = prod.ProductName,
                        UnitPrice = prod.UnitPrice,
                        Quantity = 1
                    });
                }
            }

            _lblError.Visible = false;
            RefreshCartAndSummary();
        }

        private void AddSelectedProduct()
        {
            if (!(_cboProduct.SelectedItem is ProductChoiceItem choice)) return;
            int qty = (int)_numQty.Value;
            if (qty <= 0) return;

            var existing = _cart.Find(x => x.ProductId == choice.Product.ProductId);
            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
                _cart.Add(new OrderCartLine
                {
                    ProductId = choice.Product.ProductId,
                    ProductName = choice.Product.ProductName,
                    UnitPrice = choice.Product.UnitPrice,
                    Quantity = qty
                });
            }

            _lblError.Visible = false;
            RefreshCartAndSummary();
        }

        private void RemoveSelectedLine()
        {
            if (_gridCart.CurrentRow?.DataBoundItem is OrderCartLine line)
            {
                _cart.Remove(line);
                RefreshCartAndSummary();
            }
        }

        private void RefreshCartAndSummary()
        {
            _gridCart.DataSource = null;
            _gridCart.DataSource = new List<OrderCartLine>(_cart);
            if (_gridCart.Columns.Contains("ProductId")) _gridCart.Columns["ProductId"].Visible = false;
            if (_gridCart.Columns.Contains("ProductName")) _gridCart.Columns["ProductName"].HeaderText = "Product";
            if (_gridCart.Columns.Contains("UnitPrice")) _gridCart.Columns["UnitPrice"].HeaderText = "Unit Price";
            if (_gridCart.Columns.Contains("Quantity")) _gridCart.Columns["Quantity"].HeaderText = "Qty";
            if (_gridCart.Columns.Contains("LineTotal")) _gridCart.Columns["LineTotal"].HeaderText = "Line Total";

            var cust = GetSelectedCustomer();
            int custPts = cust != null ? Math.Max(0, cust.LoyaltyPoints) : 0;

            int redeem = _numRedeemPoints.Enabled ? (int)_numRedeemPoints.Value : 0;
            var preview = _ordersController.CalculatePromoPreview(_cart, _data.ActivePromotions, redeem, _selectedPromotionId);

            if (cust != null)
            {
                int capPts = Math.Min(custPts, preview.MaxRedeemablePoints);
                _updatingPointsBound = true;
                try
                {
                    _numRedeemPoints.Maximum = capPts;
                    if (_numRedeemPoints.Value > capPts) _numRedeemPoints.Value = capPts;
                    _numRedeemPoints.Enabled = capPts > 0;
                }
                finally
                {
                    _updatingPointsBound = false;
                }

                _lblPointsAvail.Text = $"Loyalty Points: {custPts:N0} pts avail • Max {capPts:N0} pts (50% order limit)";
                _lblPointsAvail.ForeColor = capPts > 0 ? Theme.PrimaryBlue : Theme.SecondaryText;

                int clampedRedeem = _numRedeemPoints.Enabled ? (int)_numRedeemPoints.Value : 0;
                if (clampedRedeem != redeem)
                {
                    preview = _ordersController.CalculatePromoPreview(_cart, _data.ActivePromotions, clampedRedeem, _selectedPromotionId);
                }
            }

            _lblSubtotal.Text = $"Subtotal: ₱{preview.Subtotal:N2}";
            if (!string.IsNullOrWhiteSpace(preview.AppliedPromoName) && preview.PromoDiscount > 0m)
            {
                _lblPromo.Text = $"Promo Applied: {preview.AppliedPromoName} (-₱{preview.PromoDiscount:N2})";
                _lblPromo.ForeColor = Theme.PositiveGreen;
            }
            else
            {
                _lblPromo.Text = "Promo Discount: None";
                _lblPromo.ForeColor = Theme.SecondaryText;
            }

            if (preview.PointsDiscount > 0m)
            {
                _lblPointsDisc.Text = $"Loyalty Points Redeemed (max 50%): -₱{preview.PointsDiscount:N2}";
                _lblPointsDisc.ForeColor = Theme.PrimaryBlue;
            }
            else
            {
                _lblPointsDisc.Text = "Loyalty Points Redeemed: ₱0.00";
                _lblPointsDisc.ForeColor = Theme.SecondaryText;
            }

            _lblTotal.Text = $"Total: ₱{preview.FinalTotal:N2}";
        }

        private async Task SubmitAsync()
        {
            if (_ordersController == null) return;
            _btnSubmit.Enabled = false;
            _lblError.Visible = false;
            try
            {
                var cust = GetSelectedCustomer();
                int? customerId = cust != null ? (int?)cust.CustomerId : null;
                int redeemPoints = _numRedeemPoints.Enabled ? (int)_numRedeemPoints.Value : 0;

                var res = await _ordersController.CreateMultiItemAsync(customerId, _cart, redeemPoints, _selectedPromotionId);
                if (res.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    _lblError.Text = !string.IsNullOrWhiteSpace(res.FormError)
                        ? res.FormError
                        : string.Join(" ", res.FieldErrors.Values);
                    _lblError.Visible = true;
                }
            }
            finally
            {
                if (!this.IsDisposed) _btnSubmit.Enabled = true;
            }
        }

        private sealed class CustomerChoiceItem
        {
            public CustomerItem Customer { get; }
            public CustomerChoiceItem(CustomerItem customer) { Customer = customer; }
            public override string ToString()
            {
                if (Customer == null) return "None (Walk-in / Unregistered)";
                return $"{Customer.CustomerName} ({Customer.CustomerCode}) — {Customer.LoyaltyPoints} pts";
            }
        }

        private sealed class PromoChoiceItem
        {
            public PromotionItem Promotion { get; }
            public PromoChoiceItem(PromotionItem promo) { Promotion = promo; }
            public override string ToString()
            {
                string disc = Promotion.DiscountPercent >= 100m
                    ? "Free item"
                    : $"{Promotion.DiscountPercent:0.##}% off";
                return $"{Promotion.PromoName} ({disc}) — {Promotion.BundledProducts}";
            }
        }

        private sealed class ProductChoiceItem
        {
            public ProductItem Product { get; }
            public ProductChoiceItem(ProductItem product) { Product = product; }
            public override string ToString() => $"{Product.ProductName} (₱{Product.UnitPrice:N2})";
        }
    }
}
