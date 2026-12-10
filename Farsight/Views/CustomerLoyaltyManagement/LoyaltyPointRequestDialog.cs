using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Farsight.Services;

namespace Farsight
{
    public partial class LoyaltyPointRequestDialog : Form
    {
        private readonly LoyaltyService _loyaltyService;
        private readonly FeedbackItem _feedback;
        private readonly Dictionary<Panel, bool> _focusBorders = new Dictionary<Panel, bool>();
        private bool _reasonPlaceholderActive = true;
        private bool _isSaving = false;

        private const string ReasonPlaceholder = "Why is this customer being awarded bonus points?";

        private static readonly Color ColBlue = Color.FromArgb(37, 99, 235);
        private static readonly Color ColBorder = Color.FromArgb(203, 213, 225);
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);
        private static readonly Color ColNavy = Color.FromArgb(15, 23, 42);
        private static readonly Color ColSlate = Color.FromArgb(71, 85, 105);
        private static readonly Color ColMuted = Color.FromArgb(100, 116, 139);
        private static readonly Color ColPlaceholder = Color.FromArgb(148, 163, 184);
        private static readonly Color ColGreen = Color.FromArgb(22, 101, 52);
        private static readonly Color ColOrange = Color.FromArgb(194, 65, 12);
        private static readonly Color ColOrangeDisabled = Color.FromArgb(253, 186, 116);

        public string ResultMessage { get; private set; }

        public LoyaltyPointRequestDialog()
        {
            InitializeComponent();
        }

        public LoyaltyPointRequestDialog(LoyaltyService loyaltyService, FeedbackItem feedback) : this()
        {
            _loyaltyService = loyaltyService;
            _feedback = feedback;

            SetupContent();
            WireEvents();
            ApplyDynamicSizing();
            UpdateValidationState(showErrors: false);
        }

        private void SetupContent()
        {
            string custName = !string.IsNullOrWhiteSpace(_feedback?.CustomerName)
                ? _feedback.CustomerName
                : $"Customer #{_feedback?.CustomerId}";
            _lblSubtitle.Text = custName;

            string fbType = string.IsNullOrWhiteSpace(_feedback?.FeedbackType) ? "Feedback" : _feedback.FeedbackType;
            _lblTypeChip.Text = fbType;
            StyleTypeChip(fbType);

            string dt = _feedback != null ? _feedback.CreatedAt.ToString("MMM dd, yyyy") : string.Empty;
            string st = _feedback?.Status ?? "Open";
            _lblMeta.Text = $"{dt} • {st}";
            _lblMeta.Left = _lblTypeChip.Right + 10;

            string preview = string.Empty;
            if (!string.IsNullOrWhiteSpace(_feedback?.Subject)) preview = _feedback.Subject;
            if (!string.IsNullOrWhiteSpace(_feedback?.Comments))
            {
                preview = string.IsNullOrEmpty(preview)
                    ? _feedback.Comments
                    : $"{preview} — {_feedback.Comments}";
            }
            if (preview.Length > 160) preview = preview.Substring(0, 157) + "...";
            _lblPreview.Text = string.IsNullOrWhiteSpace(preview) ? "(No message details)" : preview;

            _lblPoints.Text = $"Requested Points (max {LoyaltyService.MaxPointsPerRequest}) *";

            _chipsFlow.Controls.Clear();
            var suggestions = _loyaltyService != null
                ? _loyaltyService.GetFeedbackRewardSuggestions(fbType)
                : new string[0];
            foreach (string s in suggestions)
            {
                string fullText = s;
                string shortLabel = s.Length > 42 ? s.Substring(0, 39) + "..." : s;
                var chip = new Button
                {
                    Text = "+ " + shortLabel,
                    UseMnemonic = false,
                    AutoSize = true,
                    Height = 24,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(241, 245, 249),
                    ForeColor = ColSlate,
                    Font = new Font("Segoe UI", 7.75F),
                    Cursor = Cursors.Hand,
                    Margin = new Padding(0, 0, 6, 4)
                };
                chip.FlatAppearance.BorderColor = ColDivider;
                chip.FlatAppearance.BorderSize = 1;
                chip.Click += (sender, args) =>
                {
                    _reasonPlaceholderActive = false;
                    _txtReason.ForeColor = ColNavy;
                    _txtReason.Text = fullText;
                    _txtReason.Focus();
                    _txtReason.SelectionStart = _txtReason.Text.Length;
                    _txtReason.SelectionLength = 0;
                    UpdateValidationState(showErrors: true);
                };
                _chipsFlow.Controls.Add(chip);
            }

            _txtReason.Text = ReasonPlaceholder;
            _txtReason.ForeColor = ColPlaceholder;
            _reasonPlaceholderActive = true;
        }

        private void StyleTypeChip(string fbType)
        {
            if (string.Equals(fbType, "Complaint", StringComparison.OrdinalIgnoreCase))
            {
                _lblTypeChip.BackColor = Color.FromArgb(254, 226, 226);
                _lblTypeChip.ForeColor = Color.FromArgb(185, 28, 28);
            }
            else if (string.Equals(fbType, "Suggestion", StringComparison.OrdinalIgnoreCase))
            {
                _lblTypeChip.BackColor = Color.FromArgb(237, 233, 254);
                _lblTypeChip.ForeColor = Color.FromArgb(109, 40, 217);
            }
            else if (string.Equals(fbType, "Inquiry", StringComparison.OrdinalIgnoreCase))
            {
                _lblTypeChip.BackColor = Color.FromArgb(254, 243, 199);
                _lblTypeChip.ForeColor = Color.FromArgb(180, 83, 9);
            }
            else
            {
                _lblTypeChip.BackColor = Color.FromArgb(219, 234, 254);
                _lblTypeChip.ForeColor = Color.FromArgb(29, 78, 216);
            }
        }

        private void WireEvents()
        {
            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };
            _feedbackCard.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, _feedbackCard.Width - 1, _feedbackCard.Height - 1);
                }
            };

            AttachBorder(_boxPoints, _txtPoints);
            AttachBorder(_boxReason, _txtReason);

            _txtPoints.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
            };
            _txtPoints.TextChanged += (s, e) => { SyncPointsChips(); UpdateValidationState(showErrors: true); };

            _btnPts25.Click += (s, e) => { _txtPoints.Text = "25"; SyncPointsChips(); };
            _btnPts50.Click += (s, e) => { _txtPoints.Text = "50"; SyncPointsChips(); };
            _btnPts100.Click += (s, e) => { _txtPoints.Text = "100"; SyncPointsChips(); };

            _txtReason.Enter += (s, e) =>
            {
                if (_reasonPlaceholderActive)
                {
                    _reasonPlaceholderActive = false;
                    _txtReason.Text = string.Empty;
                    _txtReason.ForeColor = ColNavy;
                }
            };
            _txtReason.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(_txtReason.Text))
                {
                    _reasonPlaceholderActive = true;
                    _txtReason.Text = ReasonPlaceholder;
                    _txtReason.ForeColor = ColPlaceholder;
                }
            };
            _txtReason.TextChanged += (s, e) =>
            {
                if (!_reasonPlaceholderActive) UpdateValidationState(showErrors: true);
            };

            _btnSubmit.Click += async (s, e) => await SubmitAsync();
        }

        private void ApplyDynamicSizing()
        {
            _contentFlow.PerformLayout();
            int desiredH = _headerPanel.Height + _footerPanel.Height + _contentFlow.PreferredSize.Height + 12;
            Rectangle wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int maxH = (int)(wa.Height * 0.90);
            this.ClientSize = new Size(520, Math.Min(desiredH, maxH));

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);

                _txtPoints.Focus();
                _txtPoints.SelectionStart = _txtPoints.Text.Length;
                _txtPoints.SelectionLength = 0;
            };
        }

        private void AttachBorder(Panel box, Control input)
        {
            _focusBorders[box] = false;
            box.Paint += (s, e) =>
            {
                Color c = _focusBorders[box] ? ColBlue : ColBorder;
                using (var pen = new Pen(c, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, box.Width - 1, box.Height - 1);
                }
            };
            input.Enter += (s, e) => { _focusBorders[box] = true; box.Invalidate(); };
            input.Leave += (s, e) => { _focusBorders[box] = false; box.Invalidate(); };
        }

        private void SyncPointsChips()
        {
            string val = (_txtPoints.Text ?? string.Empty).Trim();
            StyleChip(_btnPts25, val == "25");
            StyleChip(_btnPts50, val == "50");
            StyleChip(_btnPts100, val == "100");
        }

        private static void StyleChip(Button btn, bool active)
        {
            btn.BackColor = active ? ColBlue : Color.White;
            btn.ForeColor = active ? Color.White : ColSlate;
            btn.FlatAppearance.BorderColor = active ? ColBlue : ColBorder;
        }

        private string GetReasonText()
        {
            return _reasonPlaceholderActive ? string.Empty : (_txtReason.Text ?? string.Empty).Trim();
        }

        private void UpdateValidationState(bool showErrors)
        {
            string reason = GetReasonText();
            int len = reason.Length;
            _lblReasonCounter.Text = $"{len} / {LoyaltyService.MinReasonLength} minimum";
            _lblReasonCounter.ForeColor = len >= LoyaltyService.MinReasonLength ? ColGreen : ColMuted;

            if (_loyaltyService == null) return;
            var errors = _loyaltyService.ValidateRequestInput(_feedback, _txtPoints.Text, reason);

            if (showErrors)
            {
                ApplyErrors(errors);
            }
            else
            {
                _errPoints.Visible = false;
                _errReason.Visible = false;
            }

            bool canSubmit = !_isSaving && errors.Count == 0;
            _btnSubmit.Enabled = canSubmit;
            _btnSubmit.BackColor = canSubmit ? ColOrange : ColOrangeDisabled;
        }

        private void ApplyErrors(Dictionary<string, string> errors)
        {
            SetErr(_errPoints, errors != null && errors.ContainsKey("points") ? errors["points"] : null);
            SetErr(_errReason, errors != null && errors.ContainsKey("reason") ? errors["reason"] : null);
            if (errors != null && errors.ContainsKey("feedback"))
            {
                _lblFormError.Text = errors["feedback"];
                _lblFormError.Visible = true;
            }
        }

        private static void SetErr(Label lbl, string msg)
        {
            lbl.Text = msg ?? string.Empty;
            lbl.Visible = !string.IsNullOrWhiteSpace(msg);
        }

        private async Task SubmitAsync()
        {
            if (_isSaving || _loyaltyService == null) return;
            UpdateValidationState(showErrors: true);
            if (!_btnSubmit.Enabled) return;

            _isSaving = true;
            _btnSubmit.Enabled = false;
            _btnSubmit.Text = "Submitting...";
            _lblFormError.Visible = false;
            try
            {
                var res = await _loyaltyService.CreateRequestAsync(_feedback, _txtPoints.Text, GetReasonText());
                if (res.Success)
                {
                    ResultMessage = res.InfoMessage;
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                if (res.FieldErrors != null && res.FieldErrors.Count > 0) ApplyErrors(res.FieldErrors);
                if (!string.IsNullOrWhiteSpace(res.FormError))
                {
                    _lblFormError.Text = res.FormError;
                    _lblFormError.Visible = true;
                }
            }
            finally
            {
                _isSaving = false;
                if (!this.IsDisposed)
                {
                    _btnSubmit.Text = "Submit request";
                    UpdateValidationState(showErrors: false);
                }
            }
        }
    }
}
