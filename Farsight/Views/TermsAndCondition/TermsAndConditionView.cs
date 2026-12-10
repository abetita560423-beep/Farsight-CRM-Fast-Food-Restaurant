using System;
using System.Windows.Forms;

namespace Farsight.Views
{
    public partial class TermsAndConditionView : UserControl
    {
        public event EventHandler SaveRequested;

        public TermsAndConditionView()
        {
            InitializeComponent();
            btnSave.Click += (s, e) => SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        public string TermsContent
        {
            get => txtTerms.Text;
            set => txtTerms.Text = value ?? string.Empty;
        }

        public bool IsEditable
        {
            get => !txtTerms.ReadOnly;
            set
            {
                txtTerms.ReadOnly = !value;
                btnSave.Visible = value;
            }
        }
    }
}
