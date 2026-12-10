using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class ManagerDashboardView : UserControl
    {
        private readonly DashboardService _dashboardController;
        private readonly Action<OrderItem> _onOrderDoubleClick;
        private List<OrderItem> _loadedOrders = new List<OrderItem>();

        public ManagerDashboardView()
        {
            InitializeComponent();
        }

        public ManagerDashboardView(DashboardService DashboardService, Action<OrderItem> onOrderDoubleClick) : this()
        {
            _dashboardController = DashboardService;
            _onOrderDoubleClick = onOrderDoubleClick;
            Theme.ApplyGridTheme(_gridRecent);
            _gridRecent.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.RowIndex < _loadedOrders.Count)
                {
                    _onOrderDoubleClick?.Invoke(_loadedOrders[e.RowIndex]);
                }
            };
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var res = await _dashboardController.GetManagerDashboardAsync();
                if (!res.Success || res.Data == null) return;
                var data = res.Data;

                _lblSalesVal.Text = data.TodaySalesText;
                _lblSalesSub.Text = data.TodaySalesSub;
                _lblSalesSub.ForeColor = Theme.PositiveGreen;

                _lblOrdersVal.Text = data.OrdersCountText;
                _lblOrdersSub.Text = data.OrdersCountSub;
                _lblOrdersSub.ForeColor = Theme.SecondaryText;

                _lblFeedbackVal.Text = data.OpenFeedbackText;
                _lblFeedbackSub.Text = data.OpenFeedbackSub;
                _lblFeedbackSub.ForeColor = data.HasOpenFeedback ? Theme.ActionOrange : Theme.PositiveGreen;

                _lblMembersVal.Text = data.LoyaltyMembersText;
                _lblMembersSub.Text = data.LoyaltyMembersSub;
                _lblMembersSub.ForeColor = Theme.PositiveGreen;

                _loadedOrders = data.SourceOrders ?? new List<OrderItem>();
                if (data.RecentOrders == null || data.RecentOrders.Count == 0)
                {
                    _gridRecent.DataSource = null;
                    _lblEmpty.Visible = true;
                    _lblEmpty.BringToFront();
                }
                else
                {
                    _lblEmpty.Visible = false;
                    _gridRecent.DataSource = data.RecentOrders;
                }
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }
    }

}
