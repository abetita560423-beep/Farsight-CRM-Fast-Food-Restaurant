using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class AdminPromotionsView : UserControl
    {
        private readonly PromotionsService _promotionsController;

        public AdminPromotionsView()
        {
            InitializeComponent();
        }

        public AdminPromotionsView(PromotionsService PromotionsService) : this()
        {
            _promotionsController = PromotionsService;
            Theme.ApplySecondaryButton(_btnRefresh);
            Theme.ApplyGridTheme(_grid);
            _btnRefresh.Click += async (s, e) => await LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            if (_promotionsController == null) return;
            var res = await _promotionsController.GetActivePromotionsAsync();
            if (res.Success && res.Data != null)
            {
                bool hasRows = res.Data.Count > 0;
                _lblEmpty.Visible = !hasRows;
                _grid.Visible = hasRows;
                _grid.DataSource = null;
                if (hasRows)
                {
                    _grid.DataSource = res.Data;
                }
            }
        }
    }
}
