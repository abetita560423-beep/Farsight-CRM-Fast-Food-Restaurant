using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class RetentionPromotionsView : UserControl
    {
        private readonly RetentionService _retentionController;
        private readonly PromotionsService _promotionsController;
        private readonly LoyaltyService _loyaltyController;

        private RetentionFilter _filter;
        private RetentionWorkspaceData _workspace;
        private List<LoyaltyPointRequestItem> _requests = new List<LoyaltyPointRequestItem>();
        private bool _suppressEvents = false;
        private bool _branchesLoaded = false;
        private bool _custSearchPlaceholder = true;

        private const string CustomerSearchPlaceholder = "Search customers";
        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColDivider = Color.FromArgb(241, 245, 249);
        private static readonly Color ColSelectedBg = Color.FromArgb(239, 246, 255);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);

        private readonly Dictionary<string, Button> _periodButtons = new Dictionary<string, Button>();

        public RetentionPromotionsView()
        {
            InitializeComponent();
        }

        public RetentionPromotionsView(RetentionService RetentionService, PromotionsService PromotionsService, LoyaltyService LoyaltyService = null) : this()
        {
            _retentionController = RetentionService;
            _promotionsController = PromotionsService;
            _loyaltyController = LoyaltyService ?? new LoyaltyService();
            _filter = _retentionController.CreateDefaultFilter();
            WireRuntimeControlsAndEvents();
        }

        private void WireRuntimeControlsAndEvents()
        {
            _suppressEvents = true;
            try
            {
                _periodButtons["Day"] = _btnPeriodDay;
                _periodButtons["Week"] = _btnPeriodWeek;
                _periodButtons["Month"] = _btnPeriodMonth;
                _periodButtons["Year"] = _btnPeriodYear;
                _periodButtons["Custom"] = _btnPeriodCustom;

                foreach (var kv in _periodButtons)
                {
                    string p = kv.Key;
                    kv.Value.Click += async (s, e) => await SelectPeriodAsync(p);
                }

                _dtpFrom.Value = _filter.FromDate;
                _dtpTo.Value = _filter.ToDate;
                _dtpLogFrom.Value = _filter.LogFromDate;
                _dtpLogTo.Value = _filter.LogToDate;
                _numInactiveDays.Value = _filter.InactiveDays;
                _chkInactiveOnly.Text = $"Not ordered in {_filter.InactiveDays} days";
                _chkInactiveOnly.Checked = _filter.InactiveOnly;

                _txtCustomerSearch.Text = CustomerSearchPlaceholder;
                _txtCustomerSearch.ForeColor = ColPlaceholder;
                _custSearchPlaceholder = true;

                _cboLogType.Items.Clear();
                _cboLogType.Items.AddRange(_retentionController != null ? _retentionController.GetActionTypeFilters() : new[] { "All", "WinBackOffer", "BonusPoints", "SlowProductPromo", "FollowUpFeedback" });
                _cboLogType.SelectedIndex = 0;

                _cboLogStatus.Items.Clear();
                _cboLogStatus.Items.AddRange(_retentionController != null ? _retentionController.GetStatusFilters() : new[] { "All", "Planned", "Done", "Cancelled" });
                _cboLogStatus.SelectedIndex = 0;
            }
            finally
            {
                _suppressEvents = false;
            }

            StyleKpiAccentBars();
            ConfigureCustomersGrid();
            ConfigureRequestsGrid();
            StyleFlatGrid(_gridActionLog, 36, multiSelect: false);

            Theme.ApplyPrimaryButton(_btnCreateSuggestedPromo);
            Theme.ApplyGridTheme(_gridLowestSellers);
            Theme.ApplyGridTheme(_gridBestSellers);
            Theme.ApplyPrimaryButton(_btnCreatePromo);
            Theme.ApplyBlueButton(_btnEditPromo);
            Theme.ApplySecondaryButton(_btnTogglePromo);
            Theme.ApplyDangerButton(_btnDeletePromo);
            Theme.ApplyGridTheme(_gridPromotions);

            Theme.ApplySuccessButton(_btnApproveAction);
            Theme.ApplyBlueButton(_btnUpdateLogStatus);
            Theme.ApplyGridTheme(_gridActionLog);

            _dtpFrom.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();
            _dtpTo.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();
            _cboBranch.SelectedIndexChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                if (_cboBranch.SelectedItem is BranchFilterOption opt)
                {
                    _filter.BranchId = opt.BranchId > 0 ? (int?)opt.BranchId : null;
                    await LoadDataAsync();
                }
            };

            _txtCustomerSearch.Enter += (s, e) =>
            {
                if (_custSearchPlaceholder)
                {
                    _custSearchPlaceholder = false;
                    _txtCustomerSearch.Text = string.Empty;
                    _txtCustomerSearch.ForeColor = ColNavy;
                }
            };
            _txtCustomerSearch.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtCustomerSearch.Text))
                {
                    _custSearchPlaceholder = true;
                    _txtCustomerSearch.Text = CustomerSearchPlaceholder;
                    _txtCustomerSearch.ForeColor = ColPlaceholder;
                }
            };
            _txtCustomerSearch.TextChanged += (s, e) =>
            {
                if (!_custSearchPlaceholder) BindCustomers();
            };

            _chkInactiveOnly.CheckedChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                _filter.InactiveOnly = _chkInactiveOnly.Checked;
                await LoadDataAsync();
            };
            _numInactiveDays.ValueChanged += async (s, e) =>
            {
                if (_suppressEvents) return;
                _filter.InactiveDays = (int)_numInactiveDays.Value;
                _chkInactiveOnly.Text = $"Not ordered in {_filter.InactiveDays} days";
                await LoadDataAsync();
            };
            _btnWinBack.Click += async (s, e) => await OpenCustomerActionModalAsync("WinBackOffer", "Send win-back offer");
            _btnBonus.Click += async (s, e) => await OpenCustomerActionModalAsync("BonusPoints", "Give bonus points");
            _btnAdjustPoints.Click += async (s, e) => await OpenCustomerActionModalAsync("AdjustPoints", "Adjust loyalty points");
            _btnProductReward.Click += async (s, e) => await OpenCustomerActionModalAsync("ProductReward", "Reward meal / item");

            _btnApproveReq.Click += async (s, e) => await ApproveSelectedRequestAsync();
            _btnRejectReq.Click += async (s, e) => await RejectSelectedRequestAsync();

            _btnCreateSuggestedPromo.Click += async (s, e) =>
            {
                var preselectIds = _workspace?.BundleSuggestion?.SuggestedProductIds;
                string snapshot = _workspace?.BundleSuggestion?.SnapshotText ?? string.Empty;
                await OpenPromotionEditorModalAsync(null, preselectIds, snapshot);
            };
            _btnCreatePromo.Click += async (s, e) => await OpenPromotionEditorModalAsync(null, null, string.Empty);
            _btnEditPromo.Click += async (s, e) => await EditSelectedPromotionAsync();
            _btnTogglePromo.Click += async (s, e) => await ToggleSelectedPromotionAsync();
            _btnDeletePromo.Click += async (s, e) => await DeleteSelectedPromotionAsync();
            _gridPromotions.DataBindingComplete += (s, e) => HighlightTestPromotions();

            _dtpLogFrom.ValueChanged += async (s, e) => { if (!_suppressEvents) { _filter.LogFromDate = _dtpLogFrom.Value.Date; await LoadDataAsync(); } };
            _dtpLogTo.ValueChanged += async (s, e) => { if (!_suppressEvents) { _filter.LogToDate = _dtpLogTo.Value.Date; await LoadDataAsync(); } };
            _cboLogType.SelectedIndexChanged += async (s, e) => { if (!_suppressEvents) { _filter.LogActionType = _cboLogType.SelectedItem?.ToString() ?? "All"; await LoadDataAsync(); } };
            _cboLogStatus.SelectedIndexChanged += async (s, e) => { if (!_suppressEvents) { _filter.LogStatus = _cboLogStatus.SelectedItem?.ToString() ?? "All"; await LoadDataAsync(); } };
            _btnApproveAction.Click += async (s, e) => await ApproveSelectedActionAsync();
            _btnUpdateLogStatus.Click += async (s, e) => await OpenUpdateStatusModalAsync();

            UpdatePeriodButtonStyles();
        }

        private void UpdatePeriodButtonStyles()
        {
            foreach (var kv in _periodButtons)
            {
                bool active = string.Equals(kv.Key, _filter.Period, StringComparison.OrdinalIgnoreCase);
                kv.Value.BackColor = active ? Theme.PrimaryBlue : Theme.CardWhite;
                kv.Value.ForeColor = active ? Color.White : Theme.BodyText;
                kv.Value.FlatAppearance.BorderColor = active ? Theme.PrimaryBlue : Theme.CardBorder;
                kv.Value.FlatAppearance.BorderSize = 1;
            }
        }

        private async Task SelectPeriodAsync(string period)
        {
            _filter = _retentionController.CreatePresetFilter(period, _filter);
            _suppressEvents = true;
            _dtpFrom.Value = _filter.FromDate;
            _dtpTo.Value = _filter.ToDate;
            _suppressEvents = false;
            UpdatePeriodButtonStyles();
            await LoadDataAsync();
        }

        private async Task OnCustomDateChangedAsync()
        {
            if (_suppressEvents) return;
            _filter.Period = "Custom";
            _filter.FromDate = _dtpFrom.Value.Date;
            _filter.ToDate = _dtpTo.Value.Date;
            if (_filter.ToDate < _filter.FromDate)
            {
                _suppressEvents = true;
                _filter.ToDate = _filter.FromDate;
                _dtpTo.Value = _filter.ToDate;
                _suppressEvents = false;
            }
            UpdatePeriodButtonStyles();
            await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var result = await _retentionController.GetWorkspaceAsync(_filter);
                if (!result.Success)
                {
                    MessageBox.Show(result.FormError, "Retention & Promotions Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _workspace = result.Data ?? new RetentionWorkspaceData();

                if (!_branchesLoaded && _workspace.Branches != null && _workspace.Branches.Count > 0)
                {
                    _suppressEvents = true;
                    _cboBranch.Items.Clear();
                    foreach (var b in _workspace.Branches) _cboBranch.Items.Add(b);
                    _cboBranch.SelectedIndex = 0;
                    _cboBranch.Enabled = !_workspace.IsBranchLocked;
                    _branchesLoaded = true;
                    _suppressEvents = false;
                }

                BindOverview();
                BindCustomers();
                BindProductsAndPromotions();
                BindActionLog();
                await LoadRequestsAsync();
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }

        private void BindOverview()
        {
            _lblRepeatVal.Text = _workspace.RepeatRateText ?? "0.0%";
            _lblRepeatSub.Text = _workspace.RepeatRateSub ?? string.Empty;

            _lblAtRiskVal.Text = _workspace.AtRiskCustomersCount.ToString("N0");
            _lblAtRiskSub.Text = _workspace.AtRiskCustomersSub ?? string.Empty;

            string activeLabel = string.IsNullOrWhiteSpace(_workspace.ActivePromotionsLabel)
                ? (_workspace.ActivePromotionsCount == 1 ? "ACTIVE PROMOTION" : "ACTIVE PROMOTIONS")
                : _workspace.ActivePromotionsLabel.ToUpperInvariant();
            _lblActivePromosTitle.Text = activeLabel;
            _lblActivePromosVal.Text = _workspace.ActivePromotionsCount.ToString("N0");
            _lblActivePromosSub.Text = _workspace.ActivePromotionsCount == 1 ? "1 active campaign" : $"{_workspace.ActivePromotionsCount} active campaigns";

            _lblPromoSalesVal.Text = _workspace.PromoSalesText ?? "₱0.00";
            _lblPromoSalesSub.Text = _workspace.PromoSalesSub ?? string.Empty;

            _nextStepsPanel.Controls.Clear();
            if (_workspace.NextSteps == null || _workspace.NextSteps.Count == 0)
            {
                _nextStepsPanel.Controls.Add(new Label
                {
                    Text = "Everything looks healthy for this period. No urgent actions required.",
                    UseMnemonic = false,
                    Font = Theme.BodyFont,
                    ForeColor = Theme.SecondaryText,
                    AutoSize = true,
                    Padding = new Padding(0, 12, 0, 0)
                });
                return;
            }

            foreach (var step in _workspace.NextSteps)
            {
                var captured = step;
                var rowPanel = new Panel
                {
                    Width = Math.Max(680, _nextStepsPanel.ClientSize.Width - 24),
                    Height = 68,
                    BackColor = Theme.RowAltColor,
                    Padding = new Padding(14, 10, 14, 10),
                    Margin = new Padding(0, 0, 0, 10)
                };

                var btnGo = new Button
                {
                    Text = captured.ButtonText ?? "Open",
                    UseMnemonic = false,
                    Size = new Size(185, 34),
                    Dock = DockStyle.Right
                };
                Theme.ApplyPrimaryButton(btnGo);
                btnGo.Click += async (s, e) => await NavigateToSuggestionAsync(captured);

                var textPanel = new Panel { Dock = DockStyle.Fill, BackColor = Theme.RowAltColor };
                var lblT = new Label { Text = captured.Title ?? string.Empty, UseMnemonic = false, Font = Theme.BodyBoldFont, ForeColor = Theme.BodyText, Dock = DockStyle.Top, Height = 22 };
                var lblD = new Label { Text = captured.Detail ?? string.Empty, UseMnemonic = false, Font = Theme.SmallFont, ForeColor = Theme.SecondaryText, Dock = DockStyle.Top, Height = 22 };
                textPanel.Controls.Add(lblD);
                textPanel.Controls.Add(lblT);

                rowPanel.Controls.Add(textPanel);
                rowPanel.Controls.Add(btnGo);
                _nextStepsPanel.Controls.Add(rowPanel);
            }
        }

        private async Task NavigateToSuggestionAsync(NextStepSuggestionItem step)
        {
            if (step == null) return;
            if (string.Equals(step.TargetTab, "Customers", StringComparison.OrdinalIgnoreCase))
            {
                _tabs.SelectedIndex = 0;
                if (step.FilterInactiveOnly)
                {
                    _suppressEvents = true;
                    _chkInactiveOnly.Checked = true;
                    _filter.InactiveOnly = true;
                    _suppressEvents = false;
                    await LoadDataAsync();
                }
            }
            else if (string.Equals(step.TargetTab, "Products & Promotions", StringComparison.OrdinalIgnoreCase))
            {
                _tabs.SelectedIndex = 1;
                if (step.TargetProductId.HasValue && step.TargetProductId.Value > 0)
                {
                    var ids = new List<int> { step.TargetProductId.Value };
                    if (_workspace?.BundleSuggestion?.SuggestedProductIds != null && _workspace.BundleSuggestion.SuggestedProductIds.Count > 0)
                    {
                        ids = _workspace.BundleSuggestion.SuggestedProductIds;
                    }
                    await OpenPromotionEditorModalAsync(null, ids, _workspace?.BundleSuggestion?.SnapshotText ?? string.Empty);
                }
            }
        }

        private void ConfigureCustomersGrid()
        {
            StyleFlatGrid(_gridCustomers, 40, multiSelect: true);
            _gridCustomers.AutoGenerateColumns = false;
            _gridCustomers.Columns.Clear();

            var colName = new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                DataPropertyName = "CustomerName",
                HeaderText = "Customer",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                MinimumWidth = 180
            };
            var colLast = new DataGridViewTextBoxColumn
            {
                Name = "LastOrderDateText",
                DataPropertyName = "LastOrderDateText",
                HeaderText = "Last order",
                Width = 126,
                MinimumWidth = 110,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            var colDays = new DataGridViewTextBoxColumn
            {
                Name = "DaysSinceText",
                DataPropertyName = "DaysSinceText",
                HeaderText = "Days since",
                Width = 104,
                MinimumWidth = 90,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colDays.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDays.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colOrders = new DataGridViewTextBoxColumn
            {
                Name = "OrdersCount",
                DataPropertyName = "OrdersCount",
                HeaderText = "Orders",
                Width = 86,
                MinimumWidth = 76,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colOrders.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colOrders.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colSpent = new DataGridViewTextBoxColumn
            {
                Name = "TotalSpentText",
                DataPropertyName = "TotalSpentText",
                HeaderText = "Total spent",
                Width = 132,
                MinimumWidth = 112,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colSpent.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSpent.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            colSpent.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            var colPoints = new DataGridViewTextBoxColumn
            {
                Name = "LoyaltyPoints",
                DataPropertyName = "LoyaltyPoints",
                HeaderText = "Points",
                Width = 90,
                MinimumWidth = 80,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            colPoints.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPoints.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            _gridCustomers.Columns.AddRange(new DataGridViewColumn[]
            {
                colName, colLast, colDays, colOrders, colSpent, colPoints
            });

            _gridCustomers.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == 0 && _gridCustomers.Rows[e.RowIndex].DataBoundItem is CustomerActivityRow row)
                {
                    e.ToolTipText = row.CustomerName;
                }
            };
            _gridCustomers.SelectionChanged += (s, e) => UpdateCustomerActionButtons();
        }

        private void ConfigureRequestsGrid()
        {
            StyleFlatGrid(_gridRequests, 40, multiSelect: false);
            _gridRequests.AutoGenerateColumns = false;
            _gridRequests.Columns.Clear();

            var colCust = new DataGridViewTextBoxColumn { Name = "CustomerName", DataPropertyName = "CustomerName", HeaderText = "Customer", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 18, MinimumWidth = 130 };
            var colBranch = new DataGridViewTextBoxColumn { Name = "BranchName", DataPropertyName = "BranchName", HeaderText = "Branch", Width = 120, MinimumWidth = 100, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            var colReqBy = new DataGridViewTextBoxColumn { Name = "RequestedByName", DataPropertyName = "RequestedByName", HeaderText = "Requested by", Width = 126, MinimumWidth = 100, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            var colFbType = new DataGridViewTextBoxColumn { Name = "FeedbackType", DataPropertyName = "FeedbackType", HeaderText = "Feedback type", Width = 106, MinimumWidth = 92, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            var colPts = new DataGridViewTextBoxColumn { Name = "Points", DataPropertyName = "Points", HeaderText = "Points", Width = 72, MinimumWidth = 64, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            colPts.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colPts.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            colPts.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            var colReason = new DataGridViewTextBoxColumn { Name = "Reason", DataPropertyName = "Reason", HeaderText = "Reason", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, FillWeight = 28, MinimumWidth = 160 };
            var colDate = new DataGridViewTextBoxColumn { Name = "CreatedDateText", DataPropertyName = "CreatedDateText", HeaderText = "Date", Width = 100, MinimumWidth = 88, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            var colStatus = new DataGridViewTextBoxColumn { Name = "Status", DataPropertyName = "Status", HeaderText = "Status", Width = 100, MinimumWidth = 88, AutoSizeMode = DataGridViewAutoSizeColumnMode.None };
            colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            _gridRequests.Columns.AddRange(new DataGridViewColumn[]
            {
                colCust, colBranch, colReqBy, colFbType, colPts, colReason, colDate, colStatus
            });

            _gridRequests.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {
                    object val = _gridRequests.Rows[e.RowIndex].Cells[e.ColumnIndex].FormattedValue;
                    e.ToolTipText = val != null ? val.ToString() : string.Empty;
                }
            };
            _gridRequests.CellPainting += OnRequestsGridCellPainting;
            _gridRequests.SelectionChanged += (s, e) => UpdateRequestButtons();
        }

        private static void StyleFlatGrid(DataGridView grid, int rowHeight, bool multiSelect)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = ColDivider;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = multiSelect;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.RowTemplate.Height = rowHeight;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 36;
            grid.ShowCellToolTips = true;

            grid.ColumnHeadersDefaultCellStyle.BackColor = ColBlue;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColBlue;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = ColNavy;
            grid.DefaultCellStyle.SelectionBackColor = ColSelectedBg;
            grid.DefaultCellStyle.SelectionForeColor = ColNavy;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = ColNavy;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColSelectedBg;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColNavy;
        }

        private void OnRequestsGridCellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || _gridRequests.Columns[e.ColumnIndex].Name != "Status") return;
            var item = _gridRequests.Rows[e.RowIndex].DataBoundItem as LoyaltyPointRequestItem;
            if (item == null) return;

            e.PaintBackground(e.CellBounds, true);
            Color bg = Color.FromArgb(226, 232, 240);
            Color fg = Color.FromArgb(51, 65, 85);
            if (string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                bg = Color.FromArgb(254, 243, 199);
                fg = Color.FromArgb(180, 83, 9);
            }
            else if (string.Equals(item.Status, "Approved", StringComparison.OrdinalIgnoreCase))
            {
                bg = Color.FromArgb(220, 252, 231);
                fg = Color.FromArgb(22, 101, 52);
            }

            var rect = new Rectangle(e.CellBounds.X + (e.CellBounds.Width - 78) / 2, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, 78, 22);
            using (var brush = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
            using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, item.Status ?? string.Empty, font, rect, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            using (var pen = new Pen(ColDivider, 1))
            {
                e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            }
            e.Handled = true;
        }

        private void StyleKpiAccentBars()
        {
            PaintTopAccent(_kpiCard1, Color.FromArgb(37, 99, 235));   // Blue - Repeat Rate
            PaintTopAccent(_kpiCard2, Color.FromArgb(217, 119, 6));   // Amber - At-Risk
            PaintTopAccent(_kpiCard3, Color.FromArgb(22, 163, 74));   // Green - Active Promos
            PaintTopAccent(_kpiCard4, Color.FromArgb(194, 65, 12));   // Orange - Promo Sales
        }

        private static void PaintTopAccent(Panel card, Color accent)
        {
            if (card == null) return;
            card.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(accent))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, card.Width, 4);
                }
            };
        }

        private void UpdateCustomerActionButtons()
        {
            bool hasSelection = GetSelectedCustomers().Count > 0;
            _btnWinBack.Enabled = hasSelection;
            _btnBonus.Enabled = hasSelection;
            _btnAdjustPoints.Enabled = hasSelection;
            _btnProductReward.Enabled = hasSelection;
        }

        private void UpdateRequestButtons()
        {
            var selected = _gridRequests.CurrentRow?.DataBoundItem as LoyaltyPointRequestItem;
            bool isPending = selected != null && string.Equals(selected.Status, "Pending", StringComparison.OrdinalIgnoreCase);
            _btnApproveReq.Enabled = isPending;
            _btnRejectReq.Enabled = isPending;
        }

        private void BindCustomers()
        {
            if (_workspace == null || _retentionController == null) return;
            string search = _custSearchPlaceholder ? string.Empty : _txtCustomerSearch.Text;
            var list = _retentionController.FilterCustomers(_workspace.Customers, search, _filter.InactiveOnly);

            bool hasRows = list.Count > 0;
            _lblCustomersEmpty.Visible = !hasRows;
            _gridCustomers.Visible = hasRows;
            _gridCustomers.DataSource = null;
            if (hasRows)
            {
                _gridCustomers.DataSource = list;
            }
            UpdateCustomerActionButtons();
        }

        private async Task LoadRequestsAsync()
        {
            if (_loyaltyController == null) return;
            var res = await _loyaltyController.GetAllRequestsAsync();
            if (res.Success && res.Data != null)
            {
                _requests = res.Data;
                int pending = _loyaltyController.CountPending(_requests);
                _tabRequests.Text = pending > 0 ? $"Requests & Action Log ({pending})" : "Requests & Action Log";

                bool hasRows = _requests.Count > 0;
                _lblRequestsEmpty.Visible = !hasRows;
                _gridRequests.Visible = hasRows;
                _gridRequests.DataSource = null;
                if (hasRows)
                {
                    _gridRequests.DataSource = _requests;
                }
                UpdateRequestButtons();
            }
        }

        private async Task ApproveSelectedRequestAsync()
        {
            var item = _gridRequests.CurrentRow?.DataBoundItem as LoyaltyPointRequestItem;
            if (item == null || !string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase)) return;

            var res = await _loyaltyController.ApproveRequestAsync(item.RequestId);
            if (res.Success)
            {
                ShowActionToast(res.InfoMessage ?? "Loyalty point request approved.");
                await LoadDataAsync();
            }
            else
            {
                ShowActionToast(res.FormError ?? "Could not approve request.");
            }
        }

        private async Task RejectSelectedRequestAsync()
        {
            var item = _gridRequests.CurrentRow?.DataBoundItem as LoyaltyPointRequestItem;
            if (item == null || !string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase)) return;

            using (var dlg = new RejectRequestDialog(_loyaltyController, item))
            {
                if (dlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    ShowActionToast($"Rejected loyalty point request for {item.CustomerName}.");
                    await LoadDataAsync();
                }
            }
        }

        private void BindProductsAndPromotions()
        {
            _lblSuggestionText.Text = _workspace.BundleSuggestion?.SummaryText ?? "No sales in this period to suggest a bundle.";
            _btnCreateSuggestedPromo.Enabled = _workspace.MenuProducts != null && _workspace.MenuProducts.Count > 0;

            bool hasLowest = _workspace.LowestSellers != null && _workspace.LowestSellers.Count > 0;
            _lblLowestEmpty.Visible = !hasLowest;
            _gridLowestSellers.Visible = hasLowest;
            _gridLowestSellers.DataSource = null;
            if (hasLowest)
            {
                _gridLowestSellers.DataSource = _workspace.LowestSellers;
                ConfigureRankedGrid(_gridLowestSellers);
            }

            bool hasBest = _workspace.BestSellers != null && _workspace.BestSellers.Count > 0;
            _lblBestEmpty.Visible = !hasBest;
            _gridBestSellers.Visible = hasBest;
            _gridBestSellers.DataSource = null;
            if (hasBest)
            {
                _gridBestSellers.DataSource = _workspace.BestSellers;
                ConfigureRankedGrid(_gridBestSellers);
            }

            _gridPromotions.DataSource = null;
            _gridPromotions.DataSource = _workspace.Promotions ?? new List<PromotionSummaryItem>();
            HideColumn(_gridPromotions, "PromotionId");
            HideColumn(_gridPromotions, "PromoCode");
            HideColumn(_gridPromotions, "ProductIds");
            HideColumn(_gridPromotions, "IsLegacyText");
            HideColumn(_gridPromotions, "IsTestData");
            HideColumn(_gridPromotions, "DiscountPercent");
            HideColumn(_gridPromotions, "StartDate");
            HideColumn(_gridPromotions, "EndDate");
            HideColumn(_gridPromotions, "Active");
            RenameColumn(_gridPromotions, "PromoName", "Promotion");
            RenameColumn(_gridPromotions, "ProductsDisplay", "Products");
            RenameColumn(_gridPromotions, "DiscountDisplay", "Discount");
            RenameColumn(_gridPromotions, "StartDateText", "Start Date");
            RenameColumn(_gridPromotions, "EndDateText", "End Date");
            RenameColumn(_gridPromotions, "Status", "Status");
            RenameColumn(_gridPromotions, "TestDataFlag", "Flag");
            HighlightTestPromotions();
        }

        private static void ConfigureRankedGrid(DataGridView grid)
        {
            HideColumn(grid, "Rank");
            HideColumn(grid, "ProductId");
            HideColumn(grid, "Revenue");
            HideColumn(grid, "PctOfTopSeller");
            HideColumn(grid, "PeriodLabel");
            HideColumn(grid, "BranchLabel");
            RenameColumn(grid, "ProductName", "Product");
            RenameColumn(grid, "UnitsSold", "Units Sold");
            RenameColumn(grid, "PctOfTopSellerText", "% of Top");
            RenameColumn(grid, "RevenueText", "Revenue");
        }

        private void HighlightTestPromotions()
        {
            foreach (DataGridViewRow row in _gridPromotions.Rows)
            {
                if (row.DataBoundItem is PromotionSummaryItem item && item.IsTestData)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 243, 199);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                }
            }
        }

        private void BindActionLog()
        {
            _gridActionLog.DataSource = null;
            _gridActionLog.DataSource = _workspace.ActionLog ?? new List<BusinessActionItem>();
            HideColumn(_gridActionLog, "ActionId");
            HideColumn(_gridActionLog, "TargetCustomerId");
            HideColumn(_gridActionLog, "TargetCustomerIds");
            HideColumn(_gridActionLog, "TargetProductId");
            HideColumn(_gridActionLog, "PromotionId");
            HideColumn(_gridActionLog, "CreatedByUserId");
            HideColumn(_gridActionLog, "ApprovedByUserId");
            HideColumn(_gridActionLog, "CreatedDate");
            HideColumn(_gridActionLog, "ActionSummary");
            RenameColumn(_gridActionLog, "CreatedDateText", "Date");
            RenameColumn(_gridActionLog, "ActionType", "Type");
            RenameColumn(_gridActionLog, "Title", "Title");
            RenameColumn(_gridActionLog, "TargetDisplay", "Target");
            RenameColumn(_gridActionLog, "RequestedByName", "Requested By");
            RenameColumn(_gridActionLog, "ApprovedByName", "Approved By");
            RenameColumn(_gridActionLog, "Reason", "Reason");
            RenameColumn(_gridActionLog, "InsightSnapshot", "Insight Snapshot");
            RenameColumn(_gridActionLog, "MeasuredOutcome", "Measured Outcome");
            RenameColumn(_gridActionLog, "Status", "Status");
            RenameColumn(_gridActionLog, "OutcomeNote", "Outcome Note");
        }

        private List<CustomerActivityRow> GetSelectedCustomers()
        {
            var list = new List<CustomerActivityRow>();
            foreach (DataGridViewRow row in _gridCustomers.SelectedRows)
            {
                if (row.DataBoundItem is CustomerActivityRow c)
                {
                    list.Add(c);
                }
            }
            if (list.Count == 0 && _gridCustomers.CurrentRow?.DataBoundItem is CustomerActivityRow current)
            {
                list.Add(current);
            }
            return list;
        }

        private async Task OpenCustomerActionModalAsync(string actionType, string modalTitle)
        {
            var selected = GetSelectedCustomers();
            if (selected.Count == 0) return;

            using (var dlg = new CustomerActionDialog(
                _retentionController,
                actionType,
                modalTitle,
                selected,
                _filter.InactiveDays,
                _workspace?.BranchLabel,
                _workspace?.MenuProducts))
            {
                if (dlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    ShowActionToast(dlg.ResultMessage ?? "Action completed and logged.");
                    await LoadDataAsync();
                }
            }
        }

        private async Task ApproveSelectedActionAsync()
        {
            if (!(_gridActionLog.CurrentRow?.DataBoundItem is BusinessActionItem item))
            {
                MessageBox.Show("Select an action from the Action Log first.", "Approve Action", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = await _retentionController.ApproveActionAsync(item.ActionId);
            if (res.Success)
            {
                ShowActionToast(res.InfoMessage ?? "Action approved.");
                await LoadDataAsync();
            }
            else
            {
                MessageBox.Show(res.FormError, "Approval Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowActionToast(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;
            _lblActionToast.Text = "✓ " + message;
            _lblActionToast.Visible = true;
        }

        private async Task EditSelectedPromotionAsync()
        {
            if (!(_gridPromotions.CurrentRow?.DataBoundItem is PromotionSummaryItem item))
            {
                MessageBox.Show("Select a promotion to edit.", "Edit Promotion", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            await OpenPromotionEditorModalAsync(item, item.ProductIds, string.Empty);
        }

        private async Task ToggleSelectedPromotionAsync()
        {
            if (_gridPromotions.CurrentRow?.DataBoundItem is PromotionSummaryItem item)
            {
                var res = await _promotionsController.TogglePromotionAsync(item.PromotionId);
                if (!res.Success) MessageBox.Show(res.FormError, "Promotion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadDataAsync();
            }
        }

        private async Task DeleteSelectedPromotionAsync()
        {
            if (_gridPromotions.CurrentRow?.DataBoundItem is PromotionSummaryItem item)
            {
                if (MessageBox.Show($"Archive promotion \"{item.PromoName}\"?", "Confirm Archive", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
                var res = await _promotionsController.DeletePromotionAsync(item.PromotionId);
                if (!res.Success) MessageBox.Show(res.FormError, "Promotion Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                await LoadDataAsync();
            }
        }

        private async Task OpenPromotionEditorModalAsync(PromotionSummaryItem existing, List<int> preselectProductIds, string insightSnapshot)
        {
            var menuProducts = _workspace?.MenuProducts ?? new List<MenuProductOption>();
            using (var dlg = new PromotionEditorDialog(_promotionsController, menuProducts, existing, preselectProductIds, insightSnapshot))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadDataAsync();
                }
            }
        }

        private async Task OpenUpdateStatusModalAsync()
        {
            if (!(_gridActionLog.CurrentRow?.DataBoundItem is BusinessActionItem item))
            {
                MessageBox.Show("Select an action from the Action Log first.", "Update Action", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var modal = new RecordModalForm("Update Action Status & Outcome", item.Title, "Update"))
            {
                modal.AddTextBox("measured", "Measured Outcome (auto-calculated)", item.MeasuredOutcome ?? string.Empty, isReadOnly: true, isMultiline: true);
                modal.AddComboBox("status", "Status", _retentionController.GetEditableStatuses(), item.Status);
                modal.AddTextBox("outcome", "Outcome Note", item.OutcomeNote ?? string.Empty, isMultiline: true, placeholder: "Add notes on execution or results...");

                modal.OnSubmitAsync = m => _retentionController.UpdateActionStatusAsync(
                    item.ActionId,
                    m.GetString("status"),
                    m.GetString("outcome"));

                if (modal.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadDataAsync();
                }
            }
        }

        public async Task OpenFromExternalPromoSuggestionAsync(string lowest, string side, string drink)
        {
            await LoadDataAsync();
            _tabs.SelectedIndex = 1;
            var ids = _workspace?.BundleSuggestion?.SuggestedProductIds;
            string snapshot = _workspace?.BundleSuggestion?.SnapshotText ?? $"Bundle suggestion: {lowest} + {side} + {drink}";
            await OpenPromotionEditorModalAsync(null, ids, snapshot);
        }

        private static void HideColumn(DataGridView grid, string colName)
        {
            if (grid.Columns.Contains(colName)) grid.Columns[colName].Visible = false;
        }

        private static void RenameColumn(DataGridView grid, string colName, string header)
        {
            if (grid.Columns.Contains(colName)) grid.Columns[colName].HeaderText = header;
        }
    }
}
