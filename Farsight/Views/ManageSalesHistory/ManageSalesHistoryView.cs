using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class ManageSalesHistoryView : UserControl
    {
        public event EventHandler RecordSaleRequested;
        public event EventHandler EditSaleRequested;

        public ManageSalesHistoryView()
        {
            InitializeComponent();
            btnNewSale.Click += (s, e) => RecordSaleRequested?.Invoke(this, EventArgs.Empty);
            btnEditSale.Click += (s, e) => EditSaleRequested?.Invoke(this, EventArgs.Empty);
        }

        public DataGridView OrdersGrid => dgvOrders;
    }
}
