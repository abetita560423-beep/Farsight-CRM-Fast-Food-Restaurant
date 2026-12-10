using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Farsight.Services;

namespace Farsight
{
    public partial class AdminDashboardView : UserControl
    {
        private readonly DashboardService _dashboardController;

        private BiDashboardFilter _filter;
        private bool _suppressFilterEvents = false;
        private bool _branchesLoaded = false;

        private readonly Dictionary<string, Button> _periodButtons = new Dictionary<string, Button>();

        private Chart _chartSalesTrend;
        private Label _lblTrendEmpty;
        private Chart _chartBestSellers;
        private Label _lblBestEmpty;
        private Chart _chartLowestSellers;
        private Label _lblLowEmpty;
        private Chart _chartBranchSales;
        private Label _lblBranchEmpty;
        private Chart _chartCategoryShare;
        private Label _lblCatEmpty;
        private Chart _chartNewVsReturning;
        private Label _lblNewRetEmpty;

        public AdminDashboardView()
        {
            InitializeComponent();
        }

        public AdminDashboardView(DashboardService DashboardService, Action<string, string, string> onCreatePromo) : this()
        {
            _dashboardController = DashboardService;
            _filter = _dashboardController.CreatePresetFilter("Month");

            InitializeRuntimeChartsAndEvents();
            SyncFilterControls();
        }

        private void InitializeRuntimeChartsAndEvents()
        {
            _periodButtons["Day"] = _btnDay;
            _periodButtons["Week"] = _btnWeek;
            _periodButtons["Month"] = _btnMonth;
            _periodButtons["Year"] = _btnYear;
            _periodButtons["Custom"] = _btnCustom;

            _btnDay.Click += async (s, e) => await OnPeriodButtonClickedAsync("Day");
            _btnWeek.Click += async (s, e) => await OnPeriodButtonClickedAsync("Week");
            _btnMonth.Click += async (s, e) => await OnPeriodButtonClickedAsync("Month");
            _btnYear.Click += async (s, e) => await OnPeriodButtonClickedAsync("Year");
            _btnCustom.Click += async (s, e) => await OnPeriodButtonClickedAsync("Custom");

            _dtpFrom.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();
            _dtpTo.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();

            _cboBranch.Items.Clear();
            _cboBranch.Items.Add(new BranchFilterOption { BranchId = null, BranchName = "All Branches" });
            _cboBranch.SelectedIndex = 0;
            _cboBranch.SelectedIndexChanged += async (s, e) => await OnBranchChangedAsync();

            WireKpiDrilldown(_kpi1, "Total Sales");
            WireKpiDrilldown(_kpi2, "Orders");
            WireKpiDrilldown(_kpi3, "Customers");
            WireKpiDrilldown(_kpi4, "Avg Order Value");
            WireKpiDrilldown(_kpi5, "Repeat Rate");

            _trendHost.Controls.Clear();
            _chartSalesTrend = CreateStyledChart("Sales Trend", "Date", "Sales (₱)");
            _lblTrendEmpty = CreateEmptyStateLabel("No sales in this period");
            _trendHost.Controls.Add(_chartSalesTrend);
            _trendHost.Controls.Add(_lblTrendEmpty);
            _trendHost.Controls.Add(CreateChartDescriptionLabel("Revenue movement over time — click any point for period analytics."));
            _lblTrendEmpty.BringToFront();

            _bestHost.Controls.Clear();
            _chartBestSellers = CreateStyledChart("Best Sellers (Top 5)", "Product", "Quantity Sold");
            _lblBestEmpty = CreateEmptyStateLabel("No sales in this period");
            _bestHost.Controls.Add(_chartBestSellers);
            _bestHost.Controls.Add(_lblBestEmpty);
            _bestHost.Controls.Add(CreateChartDescriptionLabel("Top-selling menu items by quantity — click any bar for product analytics."));
            _lblBestEmpty.BringToFront();

            _lowHost.Controls.Clear();
            _chartLowestSellers = CreateStyledChart("Lowest Sellers (Bottom 5)", "Product", "Quantity Sold");
            _lblLowEmpty = CreateEmptyStateLabel("No sales in this period");
            _lowHost.Controls.Add(_chartLowestSellers);
            _lowHost.Controls.Add(_lblLowEmpty);
            _lowHost.Controls.Add(CreateChartDescriptionLabel("Slow-moving items needing promo focus — click any bar for analytics."));
            _lblLowEmpty.BringToFront();

            _branchHost.Controls.Clear();
            _chartBranchSales = CreateStyledChart("Sales by Branch", "Branch", "Sales (₱)");
            _lblBranchEmpty = CreateEmptyStateLabel("No sales in this period");
            _branchHost.Controls.Add(_chartBranchSales);
            _branchHost.Controls.Add(_lblBranchEmpty);
            _branchHost.Controls.Add(CreateChartDescriptionLabel("Gross sales comparison across branches — click a branch for analytics."));
            _lblBranchEmpty.BringToFront();

            _catHost.Controls.Clear();
            _chartCategoryShare = CreateStyledChart("Sales share by product", "", "");
            _chartCategoryShare.Legends.Add(new Legend("Main") { Docking = Docking.Bottom, Font = Theme.SmallFont, BackColor = Theme.CardWhite });
            _lblCatEmpty = CreateEmptyStateLabel("No sales in this period");
            _catHost.Controls.Add(_chartCategoryShare);
            _catHost.Controls.Add(_lblCatEmpty);
            _catHost.Controls.Add(CreateChartDescriptionLabel("Revenue share of top 5 products and others — click any slice for product analytics."));
            _lblCatEmpty.BringToFront();

            _newRetHost.Controls.Clear();
            _chartNewVsReturning = CreateStyledChart("New vs Returning Customers", "Date", "Customers");
            _chartNewVsReturning.Legends.Add(new Legend("Main") { Docking = Docking.Bottom, Font = Theme.SmallFont, BackColor = Theme.CardWhite });
            _lblNewRetEmpty = CreateEmptyStateLabel("No sales in this period");
            _newRetHost.Controls.Add(_chartNewVsReturning);
            _newRetHost.Controls.Add(_lblNewRetEmpty);
            _newRetHost.Controls.Add(CreateChartDescriptionLabel("First-time vs repeat customer visits — click any point for retention insights."));
            _lblNewRetEmpty.BringToFront();

            WireChartDrilldown(_chartSalesTrend, "SalesTrend");
            WireChartDrilldown(_chartBestSellers, "BestSellers");
            WireChartDrilldown(_chartLowestSellers, "LowestSellers");
            WireChartDrilldown(_chartBranchSales, "BranchSales");
            WireChartDrilldown(_chartCategoryShare, "ProductShare");
            WireChartDrilldown(_chartNewVsReturning, "NewVsReturning");
        }

        private static Label CreateChartDescriptionLabel(string description)
        {
            return new Label
            {
                Text = description,
                UseMnemonic = false,
                Font = new Font("Segoe UI", 8f, FontStyle.Italic),
                ForeColor = Theme.MutedText,
                BackColor = Theme.CardWhite,
                Dock = DockStyle.Bottom,
                Height = 20,
                TextAlign = ContentAlignment.MiddleLeft
            };
        }

        private void WireKpiDrilldown(Panel card, string kpiLabel)
        {
            if (card == null) return;
            card.Cursor = Cursors.Hand;
            Color hoverBg = Color.FromArgb(252, 248, 244);

            EventHandler onClick = async (s, e) => await OpenChartDrilldownAsync("KpiSummary", kpiLabel);
            EventHandler onEnter = (s, e) => card.BackColor = hoverBg;
            EventHandler onLeave = (s, e) =>
            {
                if (!card.ClientRectangle.Contains(card.PointToClient(System.Windows.Forms.Cursor.Position)))
                    card.BackColor = Color.White;
            };

            card.Click += onClick;
            card.MouseEnter += onEnter;
            card.MouseLeave += onLeave;

            foreach (Control child in card.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += onClick;
                child.MouseEnter += onEnter;
                child.MouseLeave += onLeave;
            }
        }

        private void WireChartDrilldown(Chart chart, string chartKey)
        {
            chart.MouseMove += (s, e) =>
            {
                var hit = chart.HitTest(e.X, e.Y);
                bool overPoint = hit.ChartElementType == ChartElementType.DataPoint ||
                                 hit.ChartElementType == ChartElementType.DataPointLabel ||
                                 hit.ChartElementType == ChartElementType.LegendItem;
                chart.Cursor = overPoint ? Cursors.Hand : Cursors.Default;
            };

            chart.MouseClick += async (s, e) =>
            {
                var hit = chart.HitTest(e.X, e.Y);
                string label = null;

                if (hit.Series != null && hit.PointIndex >= 0 && hit.PointIndex < hit.Series.Points.Count)
                {
                    var pt = hit.Series.Points[hit.PointIndex];
                    label = !string.IsNullOrWhiteSpace(pt.AxisLabel) ? pt.AxisLabel : pt.LegendText;
                }
                else if (hit.Object is LegendItem legendItem && !string.IsNullOrWhiteSpace(legendItem.Name))
                {
                    label = legendItem.Name;
                }

                if (!string.IsNullOrWhiteSpace(label))
                {
                    await OpenChartDrilldownAsync(chartKey, label);
                }
            };
        }

        private async Task OpenChartDrilldownAsync(string chartKey, string label)
        {
            _lblLoading.Text = $"Loading details for {label}...";
            _lblLoading.Visible = true;
            try
            {
                var res = await _dashboardController.GetDrilldown(chartKey, label, _filter);
                if (res.Success && res.Data != null)
                {
                    using (var dlg = new ChartDrilldownDialog(_dashboardController, chartKey, _filter, res.Data))
                    {
                        dlg.ShowDialog(this);
                    }
                }
                else
                {
                    MessageBox.Show(res.FormError ?? "Could not load graph details.", "Graph Summary", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _lblLoading.Text = "Loading dashboard analytics...";
                    _lblLoading.Visible = false;
                }
            }
        }

        private static RoundedCardPanel CreateBiKpiCard(string title, out Label valLbl, out Label cmpLbl)
        {
            var card = KpiCardFactory.Create(title, out valLbl, out cmpLbl);
            valLbl.Font = new Font("Segoe UI", 21f, FontStyle.Bold);
            valLbl.Location = new Point(16, 40);
            cmpLbl.Location = new Point(16, 90);
            return card;
        }

        private sealed class SafeChart : Chart
        {
            protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
            {
                if (width < 1) width = 1;
                if (height < 1) height = 1;
                base.SetBoundsCore(x, y, width, height, specified);
            }
        }

        private static Chart CreateStyledChart(string titleText, string xAxisTitle, string yAxisTitle)
        {
            var chart = new SafeChart
            {
                Dock = DockStyle.Fill,
                BackColor = Theme.CardWhite,
                MinimumSize = new Size(1, 1)
            };

            var title = new Title(titleText, Docking.Top, Theme.CardTitleFont, Theme.BodyText)
            {
                Alignment = ContentAlignment.MiddleLeft
            };
            chart.Titles.Add(title);

            var area = new ChartArea("Main")
            {
                BackColor = Theme.CardWhite
            };
            area.AxisX.Title = xAxisTitle;
            area.AxisX.TitleFont = Theme.SmallBoldFont;
            area.AxisX.TitleForeColor = Theme.SecondaryText;
            area.AxisX.LabelStyle.Font = Theme.SmallFont;
            area.AxisX.LabelStyle.ForeColor = Theme.SecondaryText;
            area.AxisX.LineColor = Theme.CardBorder;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(251, 249, 246);
            area.AxisX.MajorTickMark.LineColor = Theme.CardBorder;
            area.AxisX.Interval = 1;

            area.AxisY.Title = yAxisTitle;
            area.AxisY.TitleFont = Theme.SmallBoldFont;
            area.AxisY.TitleForeColor = Theme.SecondaryText;
            area.AxisY.LabelStyle.Font = Theme.SmallFont;
            area.AxisY.LabelStyle.ForeColor = Theme.SecondaryText;
            area.AxisY.LineColor = Theme.CardBorder;
            area.AxisY.MajorGrid.LineColor = Theme.CardBorder;
            area.AxisY.MajorTickMark.LineColor = Theme.CardBorder;

            chart.ChartAreas.Add(area);
            return chart;
        }

        private static Label CreateEmptyStateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = Theme.BodyFont,
                ForeColor = Theme.SecondaryText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Theme.CardWhite,
                Visible = false
            };
        }

        private void SyncFilterControls()
        {
            _suppressFilterEvents = true;
            try
            {
                foreach (var kv in _periodButtons)
                {
                    bool active = string.Equals(kv.Key, _filter.Period, StringComparison.OrdinalIgnoreCase);
                    if (active) Theme.ApplyBlueButton(kv.Value);
                    else Theme.ApplySecondaryButton(kv.Value);
                }
                _dtpFrom.Value = _filter.FromDate;
                _dtpTo.Value = _filter.ToDate;
            }
            finally
            {
                _suppressFilterEvents = false;
            }
        }

        private async Task OnPeriodButtonClickedAsync(string period)
        {
            if (_suppressFilterEvents) return;
            if (string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                _filter.Period = "Custom";
                _filter.FromDate = _dtpFrom.Value.Date;
                _filter.ToDate = _dtpTo.Value.Date >= _filter.FromDate ? _dtpTo.Value.Date : _filter.FromDate;
            }
            else
            {
                _filter = _dashboardController.CreatePresetFilter(period, _filter.BranchId);
            }
            SyncFilterControls();
            await LoadDataAsync();
        }

        private async Task OnCustomDateChangedAsync()
        {
            if (_suppressFilterEvents) return;
            _filter.Period = "Custom";
            _filter.FromDate = _dtpFrom.Value.Date;
            _filter.ToDate = _dtpTo.Value.Date >= _filter.FromDate ? _dtpTo.Value.Date : _filter.FromDate;
            SyncFilterControls();
            await LoadDataAsync();
        }

        private async Task OnBranchChangedAsync()
        {
            if (_suppressFilterEvents) return;
            if (_cboBranch.SelectedItem is BranchFilterOption opt)
            {
                _filter.BranchId = opt.BranchId;
                await LoadDataAsync();
            }
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.ForeColor = Theme.PrimaryBlue;
            _lblLoading.Text = "Loading BI dashboard...";
            _lblLoading.Visible = true;
            bool failed = false;
            try
            {
                var res = await _dashboardController.GetAdminDashboardAsync(_filter);
                if (res.Success && res.Data != null)
                {
                    DisplayDashboard(res.Data);
                }
                else
                {
                    failed = true;
                    _lblLoading.ForeColor = Theme.NegativeRed;
                    _lblLoading.Text = res.FormError ?? "Could not load dashboard data.";
                    _lblLoading.Visible = true;
                }
            }
            finally
            {
                if (!this.IsDisposed && !failed) _lblLoading.Visible = false;
            }
        }

        private void DisplayDashboard(AdminDashboardData data)
        {
            // Sync Branch dropdown once branches arrive
            if (!_branchesLoaded && data.Branches != null)
            {
                _suppressFilterEvents = true;
                try
                {
                    _cboBranch.Items.Clear();
                    _cboBranch.Items.Add(new BranchFilterOption { BranchId = null, BranchName = "All Branches" });
                    foreach (var b in data.Branches)
                    {
                        _cboBranch.Items.Add(b);
                    }
                    _cboBranch.SelectedIndex = 0;
                    _branchesLoaded = true;
                }
                finally
                {
                    _suppressFilterEvents = false;
                }
            }

            // 5 KPI cards
            _lblSalesVal.Text = data.TotalSalesText ?? "₱0.00";
            _lblSalesCmp.Text = data.TotalSalesCompareText ?? string.Empty;
            _lblSalesCmp.ForeColor = ResolveCompareColor(data.TotalSalesComparePositive, data.TotalSalesCompareNeutral);

            _lblOrdersVal.Text = data.OrdersText ?? "0";
            _lblOrdersCmp.Text = data.OrdersCompareText ?? string.Empty;
            _lblOrdersCmp.ForeColor = ResolveCompareColor(data.OrdersComparePositive, data.OrdersCompareNeutral);

            _lblCustVal.Text = data.CustomersText ?? "0";
            _lblCustCmp.Text = data.CustomersCompareText ?? string.Empty;
            _lblCustCmp.ForeColor = ResolveCompareColor(data.CustomersComparePositive, data.CustomersCompareNeutral);

            _lblAovVal.Text = data.AvgOrderValueText ?? "₱0.00";
            _lblAovCmp.Text = data.AvgOrderValueCompareText ?? string.Empty;
            _lblAovCmp.ForeColor = ResolveCompareColor(data.AvgOrderValueComparePositive, data.AvgOrderValueCompareNeutral);

            _lblRepeatVal.Text = data.RepeatRateText ?? "0.0%";
            _lblRepeatCmp.Text = data.RepeatRateCompareText ?? string.Empty;
            _lblRepeatCmp.ForeColor = ResolveCompareColor(data.RepeatRateComparePositive, data.RepeatRateCompareNeutral);


            // Graph (1): Sales Trend Line Chart
            BindLineChart(_chartSalesTrend, _lblTrendEmpty, data.SalesTrend, data.TrendXAxisTitle ?? "Date");

            // Graph (2): Best Sellers Horizontal Bar Chart (#7A1A1A)
            BindHorizontalBarChart(_chartBestSellers, _lblBestEmpty, data.BestSellers, Theme.PrimaryBlue);

            // Graph (3): Lowest Sellers Horizontal Bar Chart (#C2410C)
            BindHorizontalBarChart(_chartLowestSellers, _lblLowEmpty, data.LowestSellers, Theme.ActionOrange);

            // Graph (4): Sales by Branch (Column/Bar in Navy)
            BindColumnChart(_chartBranchSales, _lblBranchEmpty, data.BranchSales, Theme.SidebarNavy);

            // Graph (5): Sales Share by Category (Donut)
            BindDonutChart(_chartCategoryShare, _lblCatEmpty, data.ProductShare);

            // Graph (6): New vs Returning Customers Over Time (Dual Line)
            BindDualLineChart(_chartNewVsReturning, _lblNewRetEmpty, data.NewCustomersSeries, data.ReturningCustomersSeries, data.TrendXAxisTitle ?? "Date");
        }

        private static void BindColumnChart(Chart chart, Label emptyLbl, List<BarMetricItem> items, Color barColor)
        {
            chart.Series.Clear();
            if (items == null || items.Count == 0)
            {
                emptyLbl.Visible = true;
                emptyLbl.BringToFront();
                return;
            }

            emptyLbl.Visible = false;
            var series = new Series("Sales")
            {
                ChartType = SeriesChartType.Column,
                Color = barColor,
                IsValueShownAsLabel = true,
                Font = Theme.SmallBoldFont,
                LabelForeColor = Theme.BodyText
            };
            series["PointWidth"] = "0.5";
            series["LabelStyle"] = "Top";
            series.SmartLabelStyle.Enabled = false;

            double maxVal = 0;
            foreach (var item in items)
            {
                int idx = series.Points.AddXY(item.Label, item.Value);
                series.Points[idx].Label = item.DisplayValue;
                if ((double)item.Value > maxVal) maxVal = (double)item.Value;
            }

            var area = chart.ChartAreas[0];
            area.AxisX.Interval = 1;
            area.AxisY.LabelStyle.Format = "₱#,##0";
            if (maxVal > 0)
            {
                double padded = maxVal * 1.25;
                double step = padded >= 10000 ? 5000 : (padded >= 2000 ? 1000 : (padded >= 500 ? 500 : 100));
                area.AxisY.Maximum = Math.Ceiling(padded / step) * step;
            }
            else
            {
                area.AxisY.Maximum = double.NaN;
            }
            chart.Series.Add(series);
            area.RecalculateAxesScale();
        }

        private static void BindDonutChart(Chart chart, Label emptyLbl, List<BarMetricItem> items)
        {
            chart.Series.Clear();
            if (items == null || items.Count == 0)
            {
                emptyLbl.Visible = true;
                emptyLbl.BringToFront();
                return;
            }

            emptyLbl.Visible = false;
            var series = new Series("Product")
            {
                ChartType = SeriesChartType.Doughnut,
                Font = Theme.SmallBoldFont,
                LabelForeColor = Color.White
            };
            series["DoughnutRadius"] = "55";
            series["PieLabelStyle"] = "Outside";

            Color[] palette = new[]
            {
                Theme.PrimaryBlue,
                Theme.ActionOrange,
                Theme.PositiveGreen,
                ColorTranslator.FromHtml("#D97706"),
                ColorTranslator.FromHtml("#7C3AED"),
                ColorTranslator.FromHtml("#0891B2")
            };

            for (int i = 0; i < items.Count; i++)
            {
                int idx = series.Points.AddXY(items[i].Label, items[i].Value);
                series.Points[idx].Color = palette[i % palette.Length];
                series.Points[idx].Label = items[i].DisplayValue;
                series.Points[idx].LegendText = $"{items[i].Label} ({items[i].DisplayValue})";
            }

            chart.Series.Add(series);
        }

        private static void BindDualLineChart(Chart chart, Label emptyLbl, List<BarMetricItem> newCust, List<BarMetricItem> retCust, string xAxisTitle)
        {
            chart.Series.Clear();
            chart.ChartAreas[0].AxisX.Title = xAxisTitle;

            if (newCust == null || newCust.Count == 0)
            {
                emptyLbl.Visible = true;
                emptyLbl.BringToFront();
                return;
            }

            emptyLbl.Visible = false;

            var sNew = new Series("New")
            {
                ChartType = SeriesChartType.Line,
                Color = Theme.PrimaryBlue,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 5
            };
            var sRet = new Series("Returning")
            {
                ChartType = SeriesChartType.Line,
                Color = Theme.PositiveGreen,
                BorderWidth = 2,
                MarkerStyle = MarkerStyle.Square,
                MarkerSize = 5
            };

            foreach (var pt in newCust)
            {
                sNew.Points.AddXY(pt.Label, pt.Value);
            }
            if (retCust != null)
            {
                foreach (var pt in retCust)
                {
                    sRet.Points.AddXY(pt.Label, pt.Value);
                }
            }

            chart.ChartAreas[0].AxisX.Interval = newCust.Count > 10 ? Math.Max(1, newCust.Count / 6) : 1;
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.Series.Add(sNew);
            chart.Series.Add(sRet);
            chart.ChartAreas[0].RecalculateAxesScale();
        }

        private static void BindLineChart(Chart chart, Label emptyLbl, List<BarMetricItem> points, string xAxisTitle)
        {
            chart.Series.Clear();
            chart.ChartAreas[0].AxisX.Title = xAxisTitle;

            if (points == null || points.Count == 0)
            {
                emptyLbl.Visible = true;
                emptyLbl.BringToFront();
                return;
            }

            emptyLbl.Visible = false;
            var series = new Series("Sales")
            {
                ChartType = SeriesChartType.Line,
                Color = Theme.PrimaryBlue,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 7,
                MarkerColor = Theme.PrimaryBlue,
                IsValueShownAsLabel = false
            };

            foreach (var pt in points)
            {
                int idx = series.Points.AddXY(pt.Label, pt.Value);
                series.Points[idx].ToolTip = $"{pt.Label}: {pt.DisplayValue}";
            }

            chart.ChartAreas[0].AxisX.Interval = points.Count > 14 ? Math.Max(1, points.Count / 10) : 1;
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "₱#,##0";
            chart.Series.Add(series);
            chart.ChartAreas[0].RecalculateAxesScale();
        }

        private static void BindHorizontalBarChart(Chart chart, Label emptyLbl, List<BarMetricItem> items, Color barColor)
        {
            chart.Series.Clear();

            if (items == null || items.Count == 0)
            {
                emptyLbl.Visible = true;
                emptyLbl.BringToFront();
                return;
            }

            emptyLbl.Visible = false;
            var series = new Series("Units")
            {
                ChartType = SeriesChartType.Bar,
                Color = barColor,
                IsValueShownAsLabel = true,
                Font = Theme.SmallBoldFont,
                LabelForeColor = Theme.BodyText
            };
            series["PointWidth"] = "0.55";

            // Add in reverse order so the top item appears at the top of the horizontal bar chart
            for (int i = items.Count - 1; i >= 0; i--)
            {
                int idx = series.Points.AddXY(items[i].Label, items[i].Value);
                series.Points[idx].Label = items[i].DisplayValue;
            }

            chart.ChartAreas[0].AxisX.Interval = 1;
            chart.ChartAreas[0].AxisX.IsReversed = true;
            chart.ChartAreas[0].AxisY.LabelStyle.Format = "#,##0";
            chart.Series.Add(series);
            chart.ChartAreas[0].RecalculateAxesScale();
        }

        private static Color ResolveCompareColor(bool isPositive, bool isNeutral)
        {
            if (isNeutral) return Theme.SecondaryText;
            return isPositive ? Theme.PositiveGreen : Theme.NegativeRed;
        }

        private void _lblLowPreview_Click(object sender, EventArgs e)
        {

        }
    }

}
