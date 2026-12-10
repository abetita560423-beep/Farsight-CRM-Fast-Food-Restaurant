using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class ManageCustomerFeedbackView : UserControl
    {
        public event EventHandler AddFeedbackRequested;
        public event EventHandler RequestLoyaltyPointsRequested;

        public ManageCustomerFeedbackView()
        {
            InitializeComponent();
            btnAddFeedback.Click += (s, e) => AddFeedbackRequested?.Invoke(this, EventArgs.Empty);
            btnRequestPoints.Click += (s, e) => RequestLoyaltyPointsRequested?.Invoke(this, EventArgs.Empty);
        }

        public DataGridView FeedbackGrid => dgvFeedback;
    }
}
