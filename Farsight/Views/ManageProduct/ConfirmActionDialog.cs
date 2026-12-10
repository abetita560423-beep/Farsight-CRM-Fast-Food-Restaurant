using System;
using System.Drawing;
using System.Windows.Forms;

namespace Farsight
{
    public partial class ConfirmActionDialog : Form
    {
        private static readonly Color ColDivider = Color.FromArgb(226, 232, 240);

        public ConfirmActionDialog()
        {
            InitializeComponent();
        }

        public ConfirmActionDialog(string category, string title, string message, string confirmText) : this()
        {
            this.Text = title ?? "Confirm Action";
            _lblCategory.Text = (category ?? "CONFIRM").ToUpperInvariant();
            _lblTitle.Text = title ?? "Confirm Action";
            _lblMessage.Text = message ?? string.Empty;
            _btnConfirm.Text = string.IsNullOrWhiteSpace(confirmText) ? "Confirm" : confirmText;

            _footerPanel.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColDivider, 1))
                {
                    e.Graphics.DrawLine(pen, 0, 0, _footerPanel.Width, 0);
                }
            };

            this.Shown += (s, e) =>
            {
                Rectangle area = Screen.FromControl(this.Owner ?? this).WorkingArea;
                int x = Math.Max(area.Left, Math.Min(this.Left, area.Right - this.Width));
                int y = Math.Max(area.Top, Math.Min(this.Top, area.Bottom - this.Height));
                this.Location = new Point(x, y);
            };
        }
    }
}
