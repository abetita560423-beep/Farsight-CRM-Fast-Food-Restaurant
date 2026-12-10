using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class ChartDrilldownDialog : Form
    {
        private readonly DashboardService _dashboardService;
        private readonly string _graphType;
        private readonly BiDashboardFilter _filter;

        private DashboardDrilldownData _data;
        private List<DrilldownOrderRow> _displayedOrders = new List<DrilldownOrderRow>();
        private bool _showAllOrders = false;

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);       // #2563EB
        private static readonly Color ColLightBlue = Color.FromArgb(191, 219, 254); // #BFDBFE
        private static readonly Color ColMidBlue = Color.FromArgb(147, 197, 253);   // #93C5FD
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);         // #0F172A
        private static readonly Color ColBorder = Color.FromArgb(226, 232, 240);    // #E2E8F0
        private static readonly Color ColMuted = Color.FromArgb(100, 116, 139);     // #64748B
        private static readonly Color ColDisabledNav = Color.FromArgb(148, 163, 184); // #94A3B8

        public ChartDrilldownDialog()
        {
            InitializeComponent();
        }

        public ChartDrilldownDialog(
            DashboardService dashboardService,
            string graphType,
            BiDashboardFilter filter,
            DashboardDrilldownData initialData) : this()
        {
            _dashboardService = dashboardService;
            _graphType = graphType;
            _filter = filter;

            WireStylingAndEvents();
            ApplyScreenSizing();
            ApplyData(initialData ?? new DashboardDrilldownData());
        }

        private void ApplyScreenSizing()
        {
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int targetW = Math.Min(960, (int)(wa.Width * 0.90));
            int targetH = Math.Min(700, (int)(wa.Height * 0.90));
            this.ClientSize = new Size(Math.Max(680, targetW), Math.Max(520, targetH));

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);
                UpdateInsightWrapWidth();
            };
        }

        private void WireStylingAndEvents()
        {
            ApplyRoundedCardPaint(_kpiCard1, ColBorder, 10);
            ApplyRoundedCardPaint(_kpiCard2, ColBorder, 10);
            ApplyRoundedCardPaint(_kpiCard3, ColBorder, 10);
            ApplyRoundedCardPaint(_kpiCard4, ColBorder, 10);
            ApplyRoundedCardPaint(_breakdownCard, ColBorder, 10);
            ApplyRoundedCardPaint(_insightCard, ColBorder, 10);
            ApplyRoundedCardPaint(_ordersCard, ColBorder, 10);
            ApplyRoundedCardPaint(_topItemsCard, ColBorder, 10);
            ApplyRoundedCardPaint(_branchCard, ColBorder, 10);

            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColBorder, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };

            ConfigureOrdersGrid();

            _breakdownCanvas.Paint += PaintBreakdownChart;
            _breakdownCanvas.Resize += (s, e) => _breakdownCanvas.Invalidate();
            _topItemsCanvas.Paint += PaintTopItems;
            _topItemsCanvas.Resize += (s, e) => _topItemsCanvas.Invalidate();
            _branchCanvas.Paint += PaintBranchStackedBar;
            _branchCanvas.Resize += (s, e) => _branchCanvas.Invalidate();
            _insightCard.SizeChanged += (s, e) => UpdateInsightWrapWidth();

            _btnPrev.Click += async (s, e) =>
            {
                if (_data != null && !string.IsNullOrWhiteSpace(_data.PrevBucket))
                {
                    await ReloadBucketAsync(_data.PrevBucket);
                }
            };
            _btnNext.Click += async (s, e) =>
            {
                if (_data != null && !string.IsNullOrWhiteSpace(_data.NextBucket))
                {
                    await ReloadBucketAsync(_data.NextBucket);
                }
            };
            _btnViewAll.Click += (s, e) =>
            {
                _showAllOrders = !_showAllOrders;
                BindOrdersGrid();
            };
            _gridOrders.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _displayedOrders.Count)
                {
                    ShowOrderItemsDialog(_displayedOrders[e.RowIndex]);
                }
            };
        }

        private void UpdateInsightWrapWidth()
        {
            if (_insightCard == null || _lblInsightText == null) return;
            int maxW = Math.Max(160, _insightCard.ClientSize.Width - _insightCard.Padding.Horizontal);
            _lblInsightText.MaximumSize = new Size(maxW, 0);
        }

        private void ConfigureOrdersGrid()
        {
            _gridOrders.AutoGenerateColumns = false;
            _gridOrders.Columns.Clear();
            _gridOrders.RowTemplate.Height = 36;
            _gridOrders.BackgroundColor = Color.White;
            _gridOrders.GridColor = ColBorder;
            _gridOrders.EnableHeadersVisualStyles = false;
            _gridOrders.ScrollBars = ScrollBars.Vertical;

            _gridOrders.DefaultCellStyle.Font = new Font("Segoe UI", 9f);
            _gridOrders.DefaultCellStyle.ForeColor = ColNavy;
            _gridOrders.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            _gridOrders.DefaultCellStyle.SelectionForeColor = ColNavy;
            _gridOrders.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            _gridOrders.ColumnHeadersDefaultCellStyle.BackColor = ColBlue;
            _gridOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _gridOrders.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColBlue;
            _gridOrders.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            _gridOrders.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.25f, FontStyle.Bold);
            _gridOrders.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _gridOrders.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            _gridOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Receipt",
                HeaderText = "RECEIPT",
                DataPropertyName = "Receipt",
                FillWeight = 20,
                MinimumWidth = 86,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            _gridOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Time",
                HeaderText = "TIME",
                DataPropertyName = "Time",
                FillWeight = 15,
                MinimumWidth = 68,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            _gridOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Customer",
                HeaderText = "CUSTOMER",
                DataPropertyName = "Customer",
                FillWeight = 21,
                MinimumWidth = 90,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            _gridOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Branch",
                HeaderText = "BRANCH",
                DataPropertyName = "Branch",
                FillWeight = 26,
                MinimumWidth = 136,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });

            var colTotal = new DataGridViewTextBoxColumn
            {
                Name = "TotalText",
                HeaderText = "TOTAL",
                DataPropertyName = "TotalText",
                FillWeight = 18,
                MinimumWidth = 82,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };
            colTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            colTotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.HeaderCell.Style.BackColor = ColBlue;
            colTotal.HeaderCell.Style.ForeColor = Color.White;
            colTotal.HeaderCell.Style.SelectionBackColor = ColBlue;
            colTotal.HeaderCell.Style.SelectionForeColor = Color.White;
            _gridOrders.Columns.Add(colTotal);
        }

        private async Task ReloadBucketAsync(string bucket)
        {
            if (_dashboardService == null) return;
            _lblLoading.Visible = true;
            SetNavButtonState(_btnPrev, false, _btnPrev.Visible);
            SetNavButtonState(_btnNext, false, _btnNext.Visible);
            try
            {
                var res = await _dashboardService.GetDrilldown(_graphType, bucket, _filter);
                if (res.Success && res.Data != null)
                {
                    _showAllOrders = false;
                    ApplyData(res.Data);
                }
                else
                {
                    MessageBox.Show(res.FormError ?? "Could not load bucket details.", "Graph Drill-Down", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    _lblLoading.Visible = false;
                    bool hasPrev = _data != null && !string.IsNullOrWhiteSpace(_data.PrevBucket);
                    bool hasNext = _data != null && !string.IsNullOrWhiteSpace(_data.NextBucket);
                    SetNavButtonState(_btnPrev, hasPrev, hasPrev);
                    SetNavButtonState(_btnNext, hasNext, hasNext);
                }
            }
        }

        private static void SetNavButtonState(Button btn, bool enabled, bool visible)
        {
            btn.Visible = visible;
            btn.Enabled = enabled;
            btn.ForeColor = enabled ? Color.White : ColDisabledNav;
        }

        private void ApplyData(DashboardDrilldownData data)
        {
            _data = data ?? new DashboardDrilldownData();

            this.Text = $"{_data.GraphTag ?? "DRILL-DOWN"} — {_data.Title ?? "Details"}";
            _lblGraphTag.Text = _data.GraphTag ?? "ANALYTICS";
            _lblTitle.Text = _data.Title ?? "Summary";
            _lblSubtitle.Text = _data.Subtitle ?? string.Empty;

            bool hasPrev = !string.IsNullOrWhiteSpace(_data.PrevBucket);
            bool hasNext = !string.IsNullOrWhiteSpace(_data.NextBucket);
            SetNavButtonState(_btnPrev, hasPrev, hasPrev);
            SetNavButtonState(_btnNext, hasNext, hasNext);

            _lblKpi1Val.Text = _data.TotalSalesText ?? "₱0.00";
            _lblKpi1Sub.Text = _data.TotalSalesSub ?? "0.0% of period revenue";
            _lblKpi2Val.Text = _data.OrdersCountText ?? "0";
            _lblKpi2Sub.Text = _data.OrdersCountSub ?? "0 branches";
            _lblKpi3Val.Text = _data.AvgOrderValueText ?? "₱0.00";
            _lblKpi3Sub.Text = _data.AvgOrderValueSub ?? "per receipt";
            _lblKpi4Val.Text = _data.PeakHourText ?? "—";
            _lblKpi4Sub.Text = _data.PeakHourSub ?? "0 orders";

            _lblBreakdownTitle.Text = string.IsNullOrWhiteSpace(_data.BreakdownTitle) ? "Orders by hour" : _data.BreakdownTitle;
            _lblInsightText.Text = _data.InsightText ?? string.Empty;
            UpdateInsightWrapWidth();
            _lblTopItemsTitle.Text = string.IsNullOrWhiteSpace(_data.TopItemsTitle) ? "Top items that day" : _data.TopItemsTitle;

            int branchRows = _data.BranchShares != null ? Math.Max(1, _data.BranchShares.Count) : 1;
            _rightStack.RowStyles[1].Height = 84 + branchRows * 22;

            BindOrdersGrid();

            _breakdownCanvas.Invalidate();
            _topItemsCanvas.Invalidate();
            _branchCanvas.Invalidate();
        }

        private void BindOrdersGrid()
        {
            var all = _data?.Orders ?? new List<DrilldownOrderRow>();
            int total = _data != null ? _data.TotalOrderCount : all.Count;

            if (all.Count == 0)
            {
                _displayedOrders = new List<DrilldownOrderRow>();
                _gridOrders.DataSource = null;
                _lblOrdersCaption.Text = "showing 0 of 0";
                _lblOrdersEmpty.Visible = true;
                _lblOrdersEmpty.BringToFront();
                _btnViewAll.Visible = false;
                _ordersCard.Height = 132;
                return;
            }

            _lblOrdersEmpty.Visible = false;
            int takeCount = _showAllOrders ? all.Count : Math.Min(5, all.Count);
            _displayedOrders = all.GetRange(0, takeCount);
            _gridOrders.DataSource = null;
            _gridOrders.DataSource = _displayedOrders;
            _gridOrders.ClearSelection();

            int visibleRows = Math.Min(5, _displayedOrders.Count);
            int gridNeededHeight = _gridOrders.ColumnHeadersHeight + (visibleRows * 36) + 6;
            _ordersCard.Height = _ordersCard.Padding.Vertical + _ordersHeaderTable.Height + gridNeededHeight;

            _lblOrdersCaption.Text = $"showing {_displayedOrders.Count} of {total}";
            _btnViewAll.Visible = all.Count > 5;
            _btnViewAll.Text = _showAllOrders ? "Show top 5 orders" : $"View all {total} orders";
        }

        private void ShowOrderItemsDialog(DrilldownOrderRow order)
        {
            if (order == null) return;

            using (var dlg = new Form
            {
                Text = $"Order {order.Receipt} — {order.Customer}",
                ClientSize = new Size(560, 360),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9.5f)
            })
            {
                var header = new Panel { Dock = DockStyle.Top, Height = 58, BackColor = ColNavy, Padding = new Padding(16, 10, 16, 10) };
                header.Controls.Add(new Label
                {
                    Text = $"{order.Receipt}  •  {order.Customer} ({order.Branch})",
                    UseMnemonic = false,
                    Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                    ForeColor = Color.White,
                    AutoSize = true,
                    Location = new Point(16, 10)
                });
                header.Controls.Add(new Label
                {
                    Text = $"{order.DateTimeText}  •  Total: {order.TotalText}",
                    UseMnemonic = false,
                    Font = new Font("Segoe UI", 8.5f),
                    ForeColor = ColDisabledNav,
                    AutoSize = true,
                    Location = new Point(17, 34)
                });

                var grid = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    ReadOnly = true,
                    RowHeadersVisible = false,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.None,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                Theme.ApplyGridTheme(grid);
                var items = order.Items ?? new List<OrderItemDetail>();
                var displayRows = new List<object>();
                foreach (var it in items)
                {
                    displayRows.Add(new
                    {
                        Item = it.ProductName,
                        Qty = it.Quantity,
                        UnitPrice = $"₱{it.UnitPrice:#,##0.00}",
                        LineTotal = $"₱{it.LineTotal:#,##0.00}"
                    });
                }
                grid.DataSource = displayRows;

                var footer = new Panel { Dock = DockStyle.Bottom, Height = 48, BackColor = Color.FromArgb(248, 250, 252) };
                var btnOk = new Button { Text = "Close", UseMnemonic = false, Size = new Size(88, 30), Location = new Point(456, 9), DialogResult = DialogResult.OK };
                Theme.ApplyPrimaryButton(btnOk);
                footer.Controls.Add(btnOk);

                dlg.Controls.Add(grid);
                dlg.Controls.Add(footer);
                dlg.Controls.Add(header);
                dlg.AcceptButton = btnOk;
                dlg.CancelButton = btnOk;
                dlg.ShowDialog(this);
            }
        }

        private void PaintBreakdownChart(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            var points = _data?.BreakdownPoints;
            if (_data == null || !_data.HasOrders || points == null || points.Count == 0)
            {
                DrawCenteredEmptyText(g, _breakdownCanvas.ClientRectangle, "No orders in this period");
                return;
            }

            int maxCount = 1;
            foreach (var p in points)
            {
                if (p.Count > maxCount) maxCount = p.Count;
            }

            Rectangle rect = _breakdownCanvas.ClientRectangle;
            int topPad = 22;
            int bottomPad = 26;
            int sidePad = 8;
            int chartHeight = Math.Max(20, rect.Height - topPad - bottomPad);
            int availW = Math.Max(40, rect.Width - sidePad * 2);

            float slotW = (float)availW / points.Count;
            float barW = Math.Min(34f, Math.Max(10f, slotW * 0.58f));

            using (var peakBrush = new SolidBrush(ColBlue))
            using (var normalBrush = new SolidBrush(ColLightBlue))
            using (var countFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var labelFont = new Font("Segoe UI", 8f))
            using (var navyBrush = new SolidBrush(ColNavy))
            using (var mutedBrush = new SolidBrush(ColMuted))
            using (var axisPen = new Pen(ColBorder, 1))
            {
                int baseY = rect.Height - bottomPad;
                g.DrawLine(axisPen, sidePad, baseY, rect.Width - sidePad, baseY);

                for (int i = 0; i < points.Count; i++)
                {
                    var pt = points[i];
                    float cx = sidePad + slotW * i + slotW / 2f;
                    float h = (float)pt.Count / maxCount * chartHeight;
                    if (h < 4f && pt.Count > 0) h = 4f;

                    var barRect = new RectangleF(cx - barW / 2f, baseY - h, barW, h);
                    using (var path = CreateTopRoundedRect(barRect, 5f))
                    {
                        g.FillPath(pt.IsPeak ? peakBrush : normalBrush, path);
                    }

                    string cntStr = pt.Count.ToString();
                    var cntSize = g.MeasureString(cntStr, countFont);
                    g.DrawString(cntStr, countFont, pt.IsPeak ? peakBrush : navyBrush, cx - cntSize.Width / 2f, barRect.Top - cntSize.Height - 2f);

                    string lblStr = pt.Label ?? string.Empty;
                    var lblSize = g.MeasureString(lblStr, labelFont);
                    g.DrawString(lblStr, labelFont, mutedBrush, cx - lblSize.Width / 2f, baseY + 5f);
                }
            }
        }

        private void PaintTopItems(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            var items = _data?.TopItems;
            if (_data == null || !_data.HasOrders || items == null || items.Count == 0)
            {
                DrawCenteredEmptyText(g, _topItemsCanvas.ClientRectangle, "No orders in this period");
                return;
            }

            Rectangle rect = _topItemsCanvas.ClientRectangle;
            int rowH = Math.Max(26, rect.Height / Math.Max(1, items.Count));
            int y = 2;

            using (var nameFont = new Font("Segoe UI", 8.5f))
            using (var qtyFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var navyBrush = new SolidBrush(ColNavy))
            using (var trackBrush = new SolidBrush(ColBorder))
            using (var barBrush = new SolidBrush(ColBlue))
            {
                foreach (var item in items)
                {
                    string qtyStr = item.Quantity.ToString();
                    var qtySize = g.MeasureString(qtyStr, qtyFont);
                    int qtyX = rect.Width - (int)Math.Ceiling(qtySize.Width) - 2;

                    g.DrawString(item.Name ?? string.Empty, nameFont, navyBrush, new RectangleF(0, y, Math.Max(40, qtyX - 8), 16));
                    g.DrawString(qtyStr, qtyFont, navyBrush, qtyX, y);

                    int barY = y + 17;
                    int trackW = Math.Max(20, rect.Width - 2);
                    int maxQ = Math.Max(1, item.MaxQuantity);
                    int fillW = Math.Max(6, (int)((double)item.Quantity / maxQ * trackW));

                    using (var trackPath = CreateRoundedRect(new RectangleF(0, barY, trackW, 6), 3f))
                    {
                        g.FillPath(trackBrush, trackPath);
                    }
                    using (var fillPath = CreateRoundedRect(new RectangleF(0, barY, fillW, 6), 3f))
                    {
                        g.FillPath(barBrush, fillPath);
                    }

                    y += rowH;
                }
            }
        }

        private void PaintBranchStackedBar(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            var shares = _data?.BranchShares;
            if (_data == null || !_data.HasOrders || shares == null || shares.Count == 0)
            {
                DrawCenteredEmptyText(g, _branchCanvas.ClientRectangle, "No orders in this period");
                return;
            }

            Rectangle rect = _branchCanvas.ClientRectangle;
            Color[] palette = { ColNavy, ColBlue, ColMidBlue, ColLightBlue };

            int barX = 0;
            int barY = 6;
            int barW = Math.Max(40, rect.Width - 2);
            int barH = 16;

            decimal totalPct = 0m;
            foreach (var s in shares) totalPct += s.SharePercent;
            if (totalPct <= 0m) totalPct = 100m;

            float curX = barX;
            for (int i = 0; i < shares.Count; i++)
            {
                float segW = i == shares.Count - 1
                    ? (barX + barW - curX)
                    : (float)(shares[i].SharePercent / totalPct) * barW;
                if (segW < 2f) segW = 2f;

                using (var b = new SolidBrush(palette[i % palette.Length]))
                {
                    g.FillRectangle(b, curX, barY, segW, barH);
                }
                curX += segW;
            }

            int legendY = barY + barH + 10;
            using (var nameFont = new Font("Segoe UI", 8.5f))
            using (var amtFont = new Font("Segoe UI", 8.5f, FontStyle.Bold))
            using (var navyBrush = new SolidBrush(ColNavy))
            using (var mutedBrush = new SolidBrush(ColMuted))
            using (var sfLeft = new StringFormat { Trimming = StringTrimming.None, FormatFlags = StringFormatFlags.NoWrap })
            {
                for (int i = 0; i < shares.Count; i++)
                {
                    var sh = shares[i];
                    using (var dotBrush = new SolidBrush(palette[i % palette.Length]))
                    {
                        g.FillEllipse(dotBrush, 0, legendY + 4, 8, 8);
                    }

                    string amtText = sh.AmountText ?? "₱0.00";
                    var amtSize = g.MeasureString(amtText, amtFont);
                    float amtX = rect.Width - amtSize.Width - 2;
                    float nameW = Math.Max(60, amtX - 20);

                    g.DrawString(sh.BranchName ?? "Branch", nameFont, mutedBrush, new RectangleF(14, legendY, nameW, 18), sfLeft);
                    g.DrawString(amtText, amtFont, navyBrush, amtX, legendY);
                    legendY += 20;
                }
            }
        }

        private static void DrawCenteredEmptyText(Graphics g, Rectangle rect, string text)
        {
            using (var f = new Font("Segoe UI", 9f))
            using (var b = new SolidBrush(ColMuted))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(text, f, b, rect, sf);
            }
        }

        private static void ApplyRoundedCardPaint(Panel panel, Color borderColor, int radius)
        {
            panel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new RectangleF(0.5f, 0.5f, panel.Width - 1.5f, panel.Height - 1.5f);
                using (var path = CreateRoundedRect(rect, radius))
                using (var pen = new Pen(borderColor, 1f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };
        }

        private static GraphicsPath CreateRoundedRect(RectangleF r, float radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath();
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static GraphicsPath CreateTopRoundedRect(RectangleF r, float radius)
        {
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            if (d <= 0f)
            {
                path.AddRectangle(r);
                return path;
            }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
