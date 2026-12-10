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
    public partial class AdminProductPerfView : UserControl
    {
        private readonly ReportsService _reportsController;

        public AdminProductPerfView()
        {
            InitializeComponent();
        }

        public AdminProductPerfView(ReportsService ReportsService) : this()
        {
            _reportsController = ReportsService;
            Theme.ApplyGridTheme(_grid);
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var res = await _reportsController.GetProductPerformanceAsync();
                if (!res.Success)
                {
                    _lblTopProduct.Text = "No sales yet";
                    _lblTopSub.Text = res.FormError;
                    return;
                }

                var data = res.Data;
                _lblTopProduct.Text = data.TopProductName;
                _lblTopSub.Text = data.TopProductSub;
                _lblTopSub.ForeColor = Theme.PositiveGreen;

                _lblUnitsSold.Text = data.UnitsSoldText;
                _lblUnitsSub.Text = data.UnitsSoldSub;
                _lblUnitsSub.ForeColor = Theme.SecondaryText;

                _lblTotalRev.Text = data.TotalRevenueText;
                _lblRevSub.Text = data.TotalRevenueSub;
                _lblRevSub.ForeColor = Theme.PositiveGreen;

                _barsHost.Controls.Clear();
                if (data.TopRevenueBars.Count == 0)
                {
                    _barsHost.Controls.Add(new Label { Text = "No sales yet", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.SecondaryText });
                }
                else
                {
                    foreach (var r in data.TopRevenueBars)
                    {
                        var row = new HorizontalBarRow
                        {
                            ItemName = r.Label,
                            Value = r.Value,
                            MaxValue = data.TopRevenueMax,
                            ValueText = r.DisplayValue,
                            BarColor = Theme.PrimaryBlue,
                            Dock = DockStyle.Top,
                            Height = 36
                        };
                        _barsHost.Controls.Add(row);
                        row.BringToFront();
                    }
                }

                _grid.DataSource = null;
                _grid.DataSource = data.Rows;
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }
    }

}
