using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class RejectRequestDialog : Form
    {
        private readonly LoyaltyService _loyaltyService;
        private readonly LoyaltyPointRequestItem _request;
        private bool _focused = false;
        private bool _placeholderActive = true;
        private bool _isSaving = false;

        private const string NotePlaceholder = "Explain why this request is rejected (min 10 chars)...";

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColGreen = Color.FromArgb(22, 101, 52);
        private static readonly Color ColOrange = Color.FromArgb(194, 65, 12);
        private static readonly Color ColOrangeDisabled = Color.FromArgb(253, 186, 116);

        public RejectRequestDialog()
        {
            InitializeComponent();
        }

        public RejectRequestDialog(LoyaltyService loyaltyService, LoyaltyPointRequestItem request) : this()
        {
            _loyaltyService = loyaltyService;
            _request = request;

            _lblSubtitle.Text = $"{request?.CustomerName} • {request?.Points} pts";
            _txtNote.Text = NotePlaceholder;
            _txtNote.ForeColor = ColPlaceholder;
            _placeholderActive = true;

            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };
            _boxNote.Paint += (s, e) =>
            {
                Color c = _focused ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _boxNote.Width - 1, _boxNote.Height - 1);
                }
            };

            _txtNote.Enter += (s, e) =>
            {
                _focused = true;
                _boxNote.Invalidate();
                if (_placeholderActive)
                {
                    _placeholderActive = false;
                    _txtNote.Text = string.Empty;
                    _txtNote.ForeColor = ColNavy;
                }
            };
            _txtNote.Leave += (s, e) =>
            {
                _focused = false;
                _boxNote.Invalidate();
                if (string.IsNullOrWhiteSpace(_txtNote.Text))
                {
                    _placeholderActive = true;
                    _txtNote.Text = NotePlaceholder;
                    _txtNote.ForeColor = ColPlaceholder;
                }
            };
            _txtNote.TextChanged += (s, e) =>
            {
                if (!_placeholderActive) UpdateState(showError: true);
            };

            _btnReject.Click += async (s, e) => await RejectAsync();

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);
            };

            UpdateState(showError: false);
        }

        private string GetNote()
        {
            return _placeholderActive ? string.Empty : (_txtNote.Text ?? string.Empty).Trim();
        }

        private void UpdateState(bool showError)
        {
            string note = GetNote();
            int len = note.Length;
            _lblCounter.Text = $"{len} / {LoyaltyService.MinRejectNoteLength} minimum";
            _lblCounter.ForeColor = len >= LoyaltyService.MinRejectNoteLength ? ColGreen : ColMuted;

            string err = _loyaltyService != null ? _loyaltyService.ValidateRejectNote(note) : null;
            if (showError && !string.IsNullOrWhiteSpace(err))
            {
                _errNote.Text = err;
                _errNote.Visible = true;
            }
            else
            {
                _errNote.Visible = false;
            }

            bool canReject = !_isSaving && string.IsNullOrWhiteSpace(err);
            _btnReject.Enabled = canReject;
            _btnReject.BackColor = canReject ? ColOrange : ColOrangeDisabled;
        }

        private async Task RejectAsync()
        {
            if (_isSaving || _loyaltyService == null || _request == null) return;
            UpdateState(showError: true);
            if (!_btnReject.Enabled) return;

            _isSaving = true;
            _btnReject.Enabled = false;
            _btnReject.Text = "Rejecting...";
            try
            {
                var res = await _loyaltyService.RejectRequestAsync(_request.RequestId, GetNote());
                if (res.Success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
                _errNote.Text = res.FormError ?? "Could not reject request.";
                _errNote.Visible = true;
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnReject.Text = "Reject";
                    UpdateState(showError: false);
                }
            }
        }
    }
}
