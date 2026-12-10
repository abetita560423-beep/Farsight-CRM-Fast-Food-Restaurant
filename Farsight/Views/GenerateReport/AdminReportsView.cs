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
    public partial class AdminReportsView : UserControl
    {
        private readonly ReportsService _reportsController;
        private BiDashboardFilter _filter;
        private bool _suppressFilterEvents = false;
        private bool _branchesLoaded = false;
        private ReportTableData _currentReport;
        private int _printRowIndex = 0;

        private readonly Dictionary<string, Button> _periodButtons = new Dictionary<string, Button>();

        public AdminReportsView()
        {
            InitializeComponent();
        }

        public AdminReportsView(ReportsService ReportsService) : this()
        {
            _reportsController = ReportsService;
            _filter = _reportsController.CreatePresetFilter("Month");

            _periodButtons["Day"] = _btnDay;
            _periodButtons["Week"] = _btnWeek;
            _periodButtons["Month"] = _btnMonth;
            _periodButtons["Year"] = _btnYear;
            _periodButtons["Custom"] = _btnCustom;

            Theme.ApplyPrimaryButton(_btnExport);
            Theme.ApplyGridTheme(_grid);

            _suppressFilterEvents = true;
            _cboReportType.Items.Clear();
            _cboReportType.Items.AddRange(_reportsController.GetReportTypes());
            _cboReportType.SelectedIndex = 0;
            _dtpFrom.Value = _filter.FromDate;
            _dtpTo.Value = _filter.ToDate;
            _suppressFilterEvents = false;

            _cboReportType.SelectedIndexChanged += async (s, e) => await LoadDataAsync();
            _btnDay.Click += async (s, e) => await SelectPeriodAsync("Day");
            _btnWeek.Click += async (s, e) => await SelectPeriodAsync("Week");
            _btnMonth.Click += async (s, e) => await SelectPeriodAsync("Month");
            _btnYear.Click += async (s, e) => await SelectPeriodAsync("Year");
            _btnCustom.Click += async (s, e) => await SelectPeriodAsync("Custom");
            _btnExport.Click += (s, e) => ExportPdf();
            _dtpFrom.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();
            _dtpTo.ValueChanged += async (s, e) => await OnCustomDateChangedAsync();
            _cboBranch.SelectedIndexChanged += async (s, e) => await OnBranchChangedAsync();
            _grid.DataBindingComplete += (s, e) => StyleTotalsRow();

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
            if (string.Equals(period, "Custom", StringComparison.OrdinalIgnoreCase))
            {
                _filter.Period = "Custom";
                _filter.FromDate = _dtpFrom.Value.Date;
                _filter.ToDate = _dtpTo.Value.Date;
                UpdatePeriodButtonStyles();
                await LoadDataAsync();
                return;
            }

            _filter = _reportsController.CreatePresetFilter(period, _filter.BranchId);
            _suppressFilterEvents = true;
            _dtpFrom.Value = _filter.FromDate;
            _dtpTo.Value = _filter.ToDate;
            _suppressFilterEvents = false;
            UpdatePeriodButtonStyles();
            await LoadDataAsync();
        }

        private async Task OnCustomDateChangedAsync()
        {
            if (_suppressFilterEvents) return;
            _filter.Period = "Custom";
            _filter.FromDate = _dtpFrom.Value.Date;
            _filter.ToDate = _dtpTo.Value.Date;
            if (_filter.ToDate < _filter.FromDate)
            {
                _suppressFilterEvents = true;
                _filter.ToDate = _filter.FromDate;
                _dtpTo.Value = _filter.ToDate;
                _suppressFilterEvents = false;
            }
            UpdatePeriodButtonStyles();
            await LoadDataAsync();
        }

        private async Task OnBranchChangedAsync()
        {
            if (_suppressFilterEvents) return;
            if (_cboBranch.SelectedItem is BranchFilterOption opt)
            {
                _filter.BranchId = opt.BranchId > 0 ? (int?)opt.BranchId : null;
                await LoadDataAsync();
            }
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                string selected = _cboReportType.SelectedItem?.ToString() ?? "Sales";
                var result = await _reportsController.GetReportTableAsync(selected, _filter);
                if (!result.Success)
                {
                    MessageBox.Show(result.FormError, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _currentReport = result.Data ?? new ReportTableData();
                _lblSummary.Text = _currentReport.FilterSummary ?? string.Empty;

                if (!_branchesLoaded && _currentReport.Branches != null && _currentReport.Branches.Count > 0)
                {
                    _suppressFilterEvents = true;
                    _cboBranch.Items.Clear();
                    foreach (var b in _currentReport.Branches)
                    {
                        _cboBranch.Items.Add(b);
                    }
                    _cboBranch.SelectedIndex = 0;
                    _cboBranch.Enabled = !_currentReport.IsBranchLocked;
                    _branchesLoaded = true;
                    _suppressFilterEvents = false;
                }

                var table = new DataTable();
                if (_currentReport.Headers != null)
                {
                    foreach (string header in _currentReport.Headers)
                    {
                        table.Columns.Add(header);
                    }
                }

                if (_currentReport.Rows != null)
                {
                    foreach (var row in _currentReport.Rows)
                    {
                        var dr = table.NewRow();
                        for (int i = 0; i < table.Columns.Count && i < row.Count; i++)
                        {
                            dr[i] = row[i];
                        }
                        table.Rows.Add(dr);
                    }
                }

                if (_currentReport.TotalsRow != null && _currentReport.TotalsRow.Count > 0 && table.Columns.Count > 0)
                {
                    var totalDr = table.NewRow();
                    for (int i = 0; i < table.Columns.Count && i < _currentReport.TotalsRow.Count; i++)
                    {
                        totalDr[i] = _currentReport.TotalsRow[i];
                    }
                    table.Rows.Add(totalDr);
                }

                _grid.DataSource = null;
                _grid.DataSource = table;
                StyleTotalsRow();
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }

        private void StyleTotalsRow()
        {
            if (_currentReport == null || _currentReport.TotalsRow == null || _currentReport.TotalsRow.Count == 0) return;
            if (_grid.Rows.Count == 0) return;

            var lastRow = _grid.Rows[_grid.Rows.Count - 1];
            lastRow.DefaultCellStyle.Font = Theme.BodyBoldFont;
            lastRow.DefaultCellStyle.BackColor = Color.FromArgb(252, 244, 236);
            lastRow.DefaultCellStyle.ForeColor = Theme.BodyText;
            lastRow.DefaultCellStyle.SelectionBackColor = Color.FromArgb(246, 231, 218);
            lastRow.DefaultCellStyle.SelectionForeColor = Theme.BodyText;
        }

        private void ExportPdf()
        {
            if (_currentReport == null || _currentReport.Headers == null || _currentReport.Headers.Count == 0)
            {
                MessageBox.Show("No report data to export.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string safeTitle = (_currentReport.ReportTitle ?? "farsight_report").Replace(" ", "_").ToLowerInvariant();
            using (var sfd = new SaveFileDialog { Filter = "PDF Files (*.pdf)|*.pdf", FileName = safeTitle + ".pdf" })
            {
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                _printRowIndex = 0;
                using (var doc = new PrintDocument())
                {
                    doc.DocumentName = _currentReport.ReportTitle ?? "Farsight Report";
                    doc.DefaultPageSettings.Landscape = true;
                    doc.PrintPage += OnPrintPage;
                    doc.PrintController = new StandardPrintController();

                    doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
                    if (!doc.PrinterSettings.IsValid)
                    {
                        MessageBox.Show("Microsoft Print to PDF printer is not available on this computer.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    doc.PrinterSettings.PrintToFile = true;
                    doc.PrinterSettings.PrintFileName = sfd.FileName;
                    doc.Print();
                }

                MessageBox.Show("PDF report exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            int left = e.MarginBounds.Left;
            int top = e.MarginBounds.Top;
            int width = e.MarginBounds.Width;
            int y = top;

            using (var titleFont = new Font("Segoe UI", 14f, FontStyle.Bold))
            using (var subFont = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            using (var headerFont = new Font("Segoe UI", 9f, FontStyle.Bold))
            using (var cellFont = new Font("Segoe UI", 9f, FontStyle.Regular))
            using (var linePen = new Pen(Color.FromArgb(214, 203, 190), 1f))
            {
                g.DrawString(_currentReport.ReportTitle ?? "Farsight Report", titleFont, Brushes.Black, left, y);
                y += 26;
                g.DrawString(_currentReport.FilterSummary ?? string.Empty, subFont, Brushes.DimGray, left, y);
                y += 24;

                int colCount = _currentReport.Headers.Count;
                int colWidth = colCount > 0 ? Math.Max(70, width / colCount) : width;

                for (int i = 0; i < colCount; i++)
                {
                    g.DrawString(_currentReport.Headers[i], headerFont, Brushes.Black, new RectangleF(left + (i * colWidth), y, colWidth - 4, 22));
                }
                y += 24;
                g.DrawLine(linePen, left, y, left + width, y);
                y += 6;

                var allRows = new List<List<string>>();
                if (_currentReport.Rows != null) allRows.AddRange(_currentReport.Rows);
                bool hasTotals = _currentReport.TotalsRow != null && _currentReport.TotalsRow.Count > 0;
                if (hasTotals) allRows.Add(_currentReport.TotalsRow);

                while (_printRowIndex < allRows.Count)
                {
                    if (y + 24 > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    bool isTotal = hasTotals && _printRowIndex == allRows.Count - 1;
                    if (isTotal)
                    {
                        g.DrawLine(linePen, left, y, left + width, y);
                        y += 4;
                    }

                    var row = allRows[_printRowIndex];
                    var font = isTotal ? headerFont : cellFont;
                    for (int i = 0; i < colCount && i < row.Count; i++)
                    {
                        g.DrawString(row[i] ?? string.Empty, font, Brushes.Black, new RectangleF(left + (i * colWidth), y, colWidth - 4, 20));
                    }

                    y += 22;
                    _printRowIndex++;
                }

                e.HasMorePages = false;
            }
        }
    }

}
