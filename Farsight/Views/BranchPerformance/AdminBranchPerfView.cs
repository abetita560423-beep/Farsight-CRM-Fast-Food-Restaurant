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
    public partial class AdminBranchPerfView : UserControl
    {
        private readonly ReportsService _reportsController;

        public AdminBranchPerfView()
        {
            InitializeComponent();
        }

        public AdminBranchPerfView(ReportsService ReportsService) : this()
        {
            _reportsController = ReportsService;
            Theme.ApplyGridTheme(_grid);
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var res = await _reportsController.GetBranchPerformanceAsync();
                if (!res.Success) return;
                var data = res.Data;

                _lblTopBranch.Text = data.LeadingBranch;
                _lblTopSub.Text = data.LeadingBranchSub;
                _lblTopSub.ForeColor = Theme.PositiveGreen;

                _lblAvgOrder.Text = data.AvgOrderValueText;
                _lblAvgSub.Text = data.AvgOrderValueSub;
                _lblAvgSub.ForeColor = Theme.SecondaryText;

                _lblBranchCount.Text = data.ActiveBranchesText;
                _lblCountSub.Text = data.ActiveBranchesSub;
                _lblCountSub.ForeColor = Theme.SecondaryText;

                _barsHost.Controls.Clear();
                if (data.BranchBars.Count == 0)
                {
                    _barsHost.Controls.Add(new Label { Text = "No sales yet", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Theme.SecondaryText });
                }
                else
                {
                    foreach (var r in data.BranchBars)
                    {
                        var row = new HorizontalBarRow
                        {
                            ItemName = r.Label,
                            Value = r.Value,
                            MaxValue = data.BranchBarsMax,
                            ValueText = r.DisplayValue,
                            BarColor = Theme.SidebarNavy,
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
