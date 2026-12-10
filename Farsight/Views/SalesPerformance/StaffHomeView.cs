using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class StaffHomeView : UserControl
    {
        private readonly DashboardService _dashboardController;
        private readonly Func<Task> _onNewOrderAsync;

        public StaffHomeView()
        {
            InitializeComponent();
        }

        public StaffHomeView(DashboardService DashboardService, Func<Task> onNewOrderAsync) : this()
        {
            _dashboardController = DashboardService;
            _onNewOrderAsync = onNewOrderAsync;
            Theme.ApplyPrimaryButton(_btnNewOrder);
            _btnNewOrder.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            _btnNewOrder.Click += async (s, e) =>
            {
                if (_onNewOrderAsync != null)
                {
                    await _onNewOrderAsync();
                    await LoadDataAsync();
                }
            };
            Theme.ApplyGridTheme(_gridToday);
        }

        public async Task LoadDataAsync()
        {
            _lblLoading.Visible = true;
            try
            {
                var res = await _dashboardController.GetStaffHomeAsync();
                if (!res.Success || res.Data == null) return;
                var data = res.Data;

                _lblTodaySalesVal.Text = data.TodaySalesText;
                _lblTodaySalesSub.Text = data.TodaySalesSub;
                _lblTodaySalesSub.ForeColor = Theme.PositiveGreen;

                _lblTodayOrdersVal.Text = data.TodayOrdersText;
                _lblTodayOrdersSub.Text = data.TodayOrdersSub;
                _lblTodayOrdersSub.ForeColor = Theme.SecondaryText;

                _lblCustomersVal.Text = data.ActiveCustomersText;
                _lblCustomersSub.Text = data.ActiveCustomersSub;
                _lblCustomersSub.ForeColor = Theme.SecondaryText;

                if (data.TodayOrders == null || data.TodayOrders.Count == 0)
                {
                    _gridToday.DataSource = null;
                    _lblEmpty.Visible = true;
                    _lblEmpty.BringToFront();
                }
                else
                {
                    _lblEmpty.Visible = false;
                    _gridToday.DataSource = data.TodayOrders;
                }
            }
            finally
            {
                if (!this.IsDisposed) _lblLoading.Visible = false;
            }
        }
    }
}
