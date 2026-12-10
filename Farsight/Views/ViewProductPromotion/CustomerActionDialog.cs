using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class CustomerActionDialog : Form
    {
        private readonly RetentionService _retentionService;
        private readonly string _actionType;
        private readonly List<CustomerActivityRow> _customers;
        private readonly List<MenuProductOption> _menuProducts;
        private readonly int _inactiveDays;
        private readonly string _branchLabel;
        private readonly string _snapshotText;

        private readonly Dictionary<Panel, bool> _focusBorders = new Dictionary<Panel, bool>();
        private bool _reasonPlaceholderActive = true;
        private bool _isSaving = false;

        private const string ReasonPlaceholder = "Why is this action being taken?";

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColSlate = Color.FromArgb(71, 85, 105);
        private static readonly Color ColMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColGreen = Color.FromArgb(22, 101, 52);
        private static readonly Color ColOrange = Color.FromArgb(194, 65, 12);
        private static readonly Color ColOrangeDisabled = Color.FromArgb(253, 186, 116);

        public string ResultMessage { get; private set; }

        public CustomerActionDialog()
        {
            InitializeComponent();
        }

        public CustomerActionDialog(
            RetentionService retentionService,
            string actionType,
            string dialogTitle,
            List<CustomerActivityRow> customers,
            int inactiveDays,
            string branchLabel,
            List<MenuProductOption> menuProducts = null) : this()
        {
            _retentionService = retentionService;
            _actionType = actionType ?? "WinBackOffer";
            _customers = customers ?? new List<CustomerActivityRow>();
            _menuProducts = menuProducts ?? new List<MenuProductOption>();
            _inactiveDays = inactiveDays;
            _branchLabel = branchLabel;
            _snapshotText = _retentionService != null
                ? _retentionService.BuildCustomersSnapshot(_customers, _inactiveDays, _branchLabel)
                : string.Empty;

            SetupHeaderAndContent(dialogTitle);
            WireEvents();
            ApplyDynamicSizing();
            UpdateValidationState(showErrors: false);
        }

        private void SetupHeaderAndContent(string dialogTitle)
        {
            this.Text = dialogTitle ?? "Retention Action";
            _lblTitle.Text = dialogTitle ?? "Retention Action";

            if (_customers.Count == 1)
            {
                var c = _customers[0];
                _lblSubtitle.Text = c.CustomerName;
                _multiBanner.Visible = false;
                _statLastOrder.Text = $"LAST ORDER\r\n{c.LastOrderDateText}";
                _statOrders.Text = $"ORDERS\r\n{c.OrdersCount}";
                _statSpent.Text = $"TOTAL SPENT\r\n{c.TotalSpentText}";
                _statPoints.Text = $"POINTS\r\n{c.LoyaltyPoints} pts";
            }
            else
            {
                _lblSubtitle.Text = $"Applies to {_customers.Count} customers";
                _multiBanner.Visible = true;
                _lblMultiHeading.Text = $"Applies to {_customers.Count} customers";
                var names = new List<string>();
                int totalOrders = 0;
                decimal totalSpent = 0m;
                int totalPts = 0;
                for (int i = 0; i < _customers.Count; i++)
                {
                    if (i < 4) names.Add(_customers[i].CustomerName);
                    totalOrders += _customers[i].OrdersCount;
                    totalSpent += _customers[i].TotalSpent;
                    totalPts += _customers[i].LoyaltyPoints;
                }
                string listText = string.Join(", ", names);
                if (_customers.Count > 4) listText += $" +{_customers.Count - 4} more";
                _lblMultiNames.Text = listText;

                _statLastOrder.Text = $"CUSTOMERS\r\n{_customers.Count} selected";
                _statOrders.Text = $"ORDERS\r\n{totalOrders}";
                _statSpent.Text = $"TOTAL SPENT\r\n₱{totalSpent:N2}";
                _statPoints.Text = $"POINTS\r\n{totalPts} pts";
            }

            _txtTitle.Text = _retentionService != null
                ? _retentionService.BuildDefaultActionTitle(_actionType, _customers)
                : dialogTitle;

            bool isWinBack = string.Equals(_actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase);
            bool isProductReward = string.Equals(_actionType, "ProductReward", StringComparison.OrdinalIgnoreCase);
            bool isBonus = string.Equals(_actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase);
            bool isAdjust = string.Equals(_actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase);

            _productSection.Visible = isProductReward;
            _winBackSection.Visible = isWinBack || isProductReward;
            _bonusSection.Visible = isBonus || isAdjust;

            if (isProductReward)
            {
                _cboRewardProduct.Items.Clear();
                foreach (var mp in _menuProducts) _cboRewardProduct.Items.Add(mp);
                if (_cboRewardProduct.Items.Count > 0) _cboRewardProduct.SelectedIndex = 0;

                _lblDiscount.Text = "Reward Discount (% — 100 = Free)";
                _btnDisc10.Text = "25%";
                _btnDisc15.Text = "50%";
                _btnDisc20.Text = "Free";
                _txtDiscount.Text = "100";
                SyncDiscountChips();
            }

            if (isAdjust)
            {
                _lblBonusPts.Text = "Points Adjustment (use - to deduct, e.g. -50)";
                _btnPts25.Text = "-50";
                _btnPts50.Text = "-25";
                _btnPts100.Text = "+25";
                _txtPoints.Text = "-25";
                SyncPointsChips();
            }

            // Populate suggestion chips
            _chipsFlow.Controls.Clear();
            var suggestions = _retentionService != null
                ? _retentionService.GetReasonSuggestions(_actionType, _inactiveDays)
                : new string[0];
            foreach (string s in suggestions)
            {
                string fullText = s;
                string shortLabel = s.Length > 42 ? s.Substring(0, 39) + "..." : s;
                var chip = new Button
                {
                    Text = "+ " + shortLabel,
                    UseMnemonic = false,
                    AutoSize = true,
                    Height = 24,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = ColSlate,
                    Font = new Font("Segoe UI", 7.75F),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 6, 4)
                };
                chip.FlatAppearance.BorderColor = ColDivider;
                chip.FlatAppearance.BorderSize = 1;
                chip.Click += (sender, args) =>
                {
                    _reasonPlaceholderActive = false;
                    _txtReason.ForeColor = ColNavy;
                    _txtReason.Text = fullText;
                    _txtReason.Focus();
                    _txtReason.SelectionStart = _txtReason.Text.Length;
                    _txtReason.SelectionLength = 0;
                    UpdateValidationState(showErrors: true);
                };
                _chipsFlow.Controls.Add(chip);
            }

            // Reason placeholder
            _txtReason.Text = ReasonPlaceholder;
            _txtReason.ForeColor = ColPlaceholder;
            _reasonPlaceholderActive = true;
        }

        private void WireEvents()
        {
            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };
            _snapshotCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _snapshotCard.Width - 1, _snapshotCard.Height - 1);
                }
            };
            _multiBanner.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(191, 219, 254), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _multiBanner.Width - 1, _multiBanner.Height - 1);
                }
            };

            AttachBorder(_boxTitle, _txtTitle);
            AttachBorder(_boxRewardProduct, _cboRewardProduct);
            AttachBorder(_boxDiscount, _txtDiscount);
            AttachBorder(_boxValidDays, _txtValidDays);
            AttachBorder(_boxPoints, _txtPoints);
            AttachBorder(_boxReason, _txtReason);

            _txtTitle.TextChanged += (s, e) => UpdateValidationState(showErrors: true);
            _cboRewardProduct.SelectedIndexChanged += (s, e) => UpdateValidationState(showErrors: true);

            _txtDiscount.KeyPress += DigitsAndDotOnly;
            _txtDiscount.TextChanged += (s, e) => { SyncDiscountChips(); UpdateValidationState(showErrors: true); };
            _txtValidDays.KeyPress += DigitsOnly;
            _txtValidDays.TextChanged += (s, e) => UpdateValidationState(showErrors: true);

            bool isProductReward = string.Equals(_actionType, "ProductReward", StringComparison.OrdinalIgnoreCase);
            bool isAdjust = string.Equals(_actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase);

            _btnDisc10.Click += (s, e) => { _txtDiscount.Text = isProductReward ? "25" : "10"; SyncDiscountChips(); };
            _btnDisc15.Click += (s, e) => { _txtDiscount.Text = isProductReward ? "50" : "15"; SyncDiscountChips(); };
            _btnDisc20.Click += (s, e) => { _txtDiscount.Text = isProductReward ? "100" : "20"; SyncDiscountChips(); };

            _txtPoints.KeyPress += isAdjust ? (KeyPressEventHandler)SignedDigitsOnly : DigitsOnly;
            _txtPoints.TextChanged += (s, e) => { SyncPointsChips(); UpdateValidationState(showErrors: true); };
            _btnPts25.Click += (s, e) => { _txtPoints.Text = isAdjust ? "-50" : "25"; SyncPointsChips(); };
            _btnPts50.Click += (s, e) => { _txtPoints.Text = isAdjust ? "-25" : "50"; SyncPointsChips(); };
            _btnPts100.Click += (s, e) => { _txtPoints.Text = isAdjust ? "25" : "100"; SyncPointsChips(); };

            _txtReason.Enter += (s, e) =>
            {
                if (_reasonPlaceholderActive)
                {
                    _reasonPlaceholderActive = false;
                    _txtReason.Text = string.Empty;
                    _txtReason.ForeColor = ColNavy;
                }
            };
            _txtReason.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtReason.Text))
                {
                    _reasonPlaceholderActive = true;
                    _txtReason.Text = ReasonPlaceholder;
                    _txtReason.ForeColor = ColPlaceholder;
                }
            };
            _txtReason.TextChanged += (s, e) =>
            {
                if (!_reasonPlaceholderActive) UpdateValidationState(showErrors: true);
            };

            _btnSave.Click += async (s, e) => await SaveAsync();
        }

        private void ApplyDynamicSizing()
        {
            _contentFlow.PerformLayout();
            int desiredH = _headerPanel.Height + _footerPanel.Height + _contentFlow.PreferredSize.Height + 12;
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int maxH = (int)(wa.Height * 0.90);
            this.ClientSize = new Size(520, Math.Min(desiredH, maxH));

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);

                _txtTitle.Focus();
                _txtTitle.SelectionStart = _txtTitle.Text.Length;
                _txtTitle.SelectionLength = 0;
            };
        }

        private void AttachBorder(Panel box, Control input)
        {
            _focusBorders[box] = false;
            box.Paint += (s, e) =>
            {
                Color c = _focusBorders[box] ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
                }
            };
            input.Enter += (s, e) => { _focusBorders[box] = true; box.Invalidate(); };
            input.Leave += (s, e) => { _focusBorders[box] = false; box.Invalidate(); };
        }

        private static void DigitsOnly(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private static void SignedDigitsOnly(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if ((e.KeyChar == '-' || e.KeyChar == '+') && sender is TextBox tb && tb.SelectionStart == 0 && !tb.Text.StartsWith("-") && !tb.Text.StartsWith("+")) return;
            e.Handled = true;
        }

        private static void DigitsAndDotOnly(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == '.' && sender is TextBox tb && tb.Text.IndexOf('.') < 0) return;
            e.Handled = true;
        }

        private void SyncDiscountChips()
        {
            string val = (_txtDiscount.Text ?? string.Empty).Trim();
            bool isReward = string.Equals(_actionType, "ProductReward", StringComparison.OrdinalIgnoreCase);
            StyleChip(_btnDisc10, val == (isReward ? "25" : "10"));
            StyleChip(_btnDisc15, val == (isReward ? "50" : "15"));
            StyleChip(_btnDisc20, val == (isReward ? "100" : "20"));
        }

        private void SyncPointsChips()
        {
            string val = (_txtPoints.Text ?? string.Empty).Trim();
            bool isAdjust = string.Equals(_actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase);
            StyleChip(_btnPts25, val == (isAdjust ? "-50" : "25"));
            StyleChip(_btnPts50, val == (isAdjust ? "-25" : "50"));
            StyleChip(_btnPts100, val == (isAdjust ? "25" : "100") || (isAdjust && val == "+25"));
        }

        private static void StyleChip(Button btn, bool active)
        {
            btn.BackColor = active ? ColBlue : Color.White;
            btn.ForeColor = active ? Color.White : ColSlate;
            btn.FlatAppearance.BorderColor = active ? ColBlue : ColBorder;
        }

        private string GetReasonText()
        {
            return _reasonPlaceholderActive ? string.Empty : (_txtReason.Text ?? string.Empty).Trim();
        }

        private int? GetSelectedRewardProductId()
        {
            var opt = _cboRewardProduct.SelectedItem as MenuProductOption;
            return opt != null && opt.ProductId > 0 ? (int?)opt.ProductId : null;
        }

        private void UpdateValidationState(bool showErrors)
        {
            string reason = GetReasonText();
            int len = reason.Length;
            _lblReasonCounter.Text = $"{len} / {RetentionService.MinReasonLength} minimum";
            _lblReasonCounter.ForeColor = len >= RetentionService.MinReasonLength ? ColGreen : ColMuted;

            if (_retentionService == null) return;

            var errors = _retentionService.ValidateCustomerActionInput(
                _actionType,
                _txtTitle.Text,
                reason,
                _txtPoints.Text,
                _txtDiscount.Text,
                _txtValidDays.Text,
                GetSelectedRewardProductId());

            if (showErrors)
            {
                ApplyErrors(errors);
            }
            else
            {
                _errTitle.Visible = false;
                _errProduct.Visible = false;
                _errWinBack.Visible = false;
                _errPoints.Visible = false;
                _errReason.Visible = false;
            }

            bool canSave = !_isSaving && errors.Count == 0;
            _btnSave.Enabled = canSave;
            _btnSave.BackColor = canSave ? ColOrange : ColOrangeDisabled;
        }

        private void ApplyErrors(Dictionary<string, string> errors)
        {
            SetErr(_errTitle, errors != null && errors.ContainsKey("title") ? errors["title"] : null);
            SetErr(_errProduct, errors != null && errors.ContainsKey("product") ? errors["product"] : null);
            SetErr(_errPoints, errors != null && errors.ContainsKey("points") ? errors["points"] : null);
            SetErr(_errReason, errors != null && errors.ContainsKey("reason") ? errors["reason"] : null);

            string wbErr = null;
            if (errors != null)
            {
                if (errors.ContainsKey("discount")) wbErr = errors["discount"];
                else if (errors.ContainsKey("validDays")) wbErr = errors["validDays"];
            }
            SetErr(_errWinBack, wbErr);
        }

        private static void SetErr(Label lbl, string msg)
        {
            lbl.Text = msg ?? string.Empty;
            lbl.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        private async Task SaveAsync()
        {
            if (_isSaving || _retentionService == null) return;
            UpdateValidationState(showErrors: true);
            if (!_btnSave.Enabled) return;

            var ids = new List<int>();
            foreach (var c in _customers) ids.Add(c.CustomerId);

            _isSaving = true;
            _btnSave.Enabled = false;
            _btnSave.Text = "Saving...";
            _lblFormError.Visible = false;
            try
            {
                bool sendPoints = string.Equals(_actionType, "BonusPoints", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(_actionType, "AdjustPoints", StringComparison.OrdinalIgnoreCase);
                bool sendDisc = string.Equals(_actionType, "WinBackOffer", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(_actionType, "ProductReward", StringComparison.OrdinalIgnoreCase);
                bool sendProd = string.Equals(_actionType, "ProductReward", StringComparison.OrdinalIgnoreCase);

                var res = await _retentionService.CreateCustomerActionAsync(
                    _actionType,
                    _txtTitle.Text,
                    GetReasonText(),
                    _snapshotText,
                    ids,
                    sendPoints ? _txtPoints.Text : null,
                    sendDisc ? _txtDiscount.Text : null,
                    sendDisc ? _txtValidDays.Text : null,
                    sendProd ? GetSelectedRewardProductId() : null);

                if (res.Success)
                {
                    ResultMessage = res.InfoMessage;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                if (res.FieldErrors != null && res.FieldErrors.Count > 0) ApplyErrors(res.FieldErrors);
                if (!string.IsNullOrWhiteSpace(res.FormError))
                {
                    _lblFormError.Text = res.FormError;
                    _lblFormError.Visible = true;
                }
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnSave.Text = "Save action";
                    UpdateValidationState(showErrors: false);
                }
            }
        }
    }
}
