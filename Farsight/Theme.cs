using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Farsight
{
    public static class Theme
    {
        // Palette
        public static readonly Color PrimaryBlue = ColorTranslator.FromHtml("#7A1A1A");
        public static readonly Color PrimaryBlueHover = ColorTranslator.FromHtml("#5E1010");
        public static readonly Color SidebarNavy = ColorTranslator.FromHtml("#4A0404");
        public static readonly Color SidebarHover = ColorTranslator.FromHtml("#6B0F0F");
        public static readonly Color SidebarDivider = ColorTranslator.FromHtml("#6A2A2A");
        public static readonly Color SidebarMutedText = ColorTranslator.FromHtml("#C8AA9B");
        public static readonly Color SidebarItemText = ColorTranslator.FromHtml("#F5E6D8");
        public static readonly Color SidebarCard = ColorTranslator.FromHtml("#5C1818");
        public static readonly Color SidebarAccent = ColorTranslator.FromHtml("#FBBF24");
        public static readonly Color SidebarAccentText = ColorTranslator.FromHtml("#3A0303");
        public static readonly Color PageBackground = ColorTranslator.FromHtml("#FBF9F6");
        public static readonly Color CardWhite = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color CardBorder = ColorTranslator.FromHtml("#EADFD3");
        public static readonly Color TrackGray = ColorTranslator.FromHtml("#EADFD3");
        public static readonly Color BodyText = ColorTranslator.FromHtml("#1C1917");
        public static readonly Color SecondaryText = ColorTranslator.FromHtml("#57534E");
        public static readonly Color MutedText = ColorTranslator.FromHtml("#78716C");
        public static readonly Color ActionOrange = ColorTranslator.FromHtml("#C2410C");
        public static readonly Color ActionOrangeHover = ColorTranslator.FromHtml("#9A3412");
        public static readonly Color PositiveGreen = ColorTranslator.FromHtml("#15803D");
        public static readonly Color NegativeRed = ColorTranslator.FromHtml("#B91C1C");
        public static readonly Color NegativeRedHover = ColorTranslator.FromHtml("#991B1B");
        public static readonly Color PromoBack = ColorTranslator.FromHtml("#FFF7ED");
        public static readonly Color PromoBorder = ColorTranslator.FromHtml("#FED7AA");
        public static readonly Color RowAltColor = ColorTranslator.FromHtml("#FCF8F4");
        public static readonly Color LightTint = ColorTranslator.FromHtml("#F6E7DA");

        // Typography
        public static readonly Font BodyFont = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static readonly Font PageTitleFont = new Font("Segoe UI", 20f, FontStyle.Bold);
        public static readonly Font CardTitleFont = new Font("Segoe UI", 11.5f, FontStyle.Bold);
        public static readonly Font KpiNumberFont = new Font("Segoe UI", 30f, FontStyle.Bold);
        public static readonly Font KpiLabelFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        public static readonly Font SidebarTitleFont = new Font("Segoe UI", 18f, FontStyle.Bold);
        public static readonly Font SmallFont = new Font("Segoe UI", 8.75f, FontStyle.Regular);
        public static readonly Font SmallBoldFont = new Font("Segoe UI", 8.75f, FontStyle.Bold);

        public static void ApplyPrimaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ActionOrangeHover;
            btn.FlatAppearance.MouseDownBackColor = ActionOrangeHover;
            btn.BackColor = ActionOrange;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void ApplyBlueButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = PrimaryBlueHover;
            btn.FlatAppearance.MouseDownBackColor = PrimaryBlueHover;
            btn.BackColor = PrimaryBlue;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void ApplySecondaryButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = CardBorder;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.MouseOverBackColor = PageBackground;
            btn.FlatAppearance.MouseDownBackColor = CardBorder;
            btn.BackColor = CardWhite;
            btn.ForeColor = BodyText;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void ApplyDangerButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = NegativeRedHover;
            btn.FlatAppearance.MouseDownBackColor = NegativeRedHover;
            btn.BackColor = NegativeRed;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void ApplySuccessButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            Color hover = ColorTranslator.FromHtml("#166534");
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
            btn.BackColor = PositiveGreen;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleSidebarButton(Button btn, bool isActive)
        {
            btn.UseMnemonic = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(11, 0, 11, 0);
            btn.Cursor = Cursors.Hand;
            btn.UseVisualStyleBackColor = false;

            if (isActive)
            {
                btn.BackColor = SidebarAccent;
                btn.ForeColor = SidebarAccentText;
                btn.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                btn.FlatAppearance.MouseOverBackColor = SidebarAccent;
                btn.FlatAppearance.MouseDownBackColor = SidebarAccent;
            }
            else
            {
                btn.BackColor = SidebarNavy;
                btn.ForeColor = SidebarItemText;
                btn.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
                btn.FlatAppearance.MouseOverBackColor = SidebarHover;
                btn.FlatAppearance.MouseDownBackColor = SidebarHover;
            }
        }

        public static void ApplyGridTheme(DataGridView dgv)
        {
            dgv.BackgroundColor = CardWhite;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = CardBorder;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 40;

            dgv.DefaultCellStyle.BackColor = CardWhite;
            dgv.DefaultCellStyle.ForeColor = BodyText;
            dgv.DefaultCellStyle.SelectionBackColor = LightTint;
            dgv.DefaultCellStyle.SelectionForeColor = PrimaryBlue;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.RowTemplate.Height = 40;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = RowAltColor;

            dgv.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    var propName = col.DataPropertyName ?? col.Name ?? string.Empty;

                    if (string.Equals(propName, "CompanyId", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Company";
                        col.Visible = true;
                    }
                    else if (string.Equals(propName, "IsActive", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "Active", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Active";
                    }
                    else if (string.Equals(propName, "CreatedDate", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "CreatedAt", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Registered";
                    }
                    else if (string.Equals(propName, "OrderDate", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Date";
                    }
                    else if (string.Equals(propName, "OwnerEmail", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Owner Email";
                        col.MinimumWidth = 220;
                        col.FillWeight = 220;
                        col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    }
                    else if (string.Equals(propName, "UnitPrice", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "TotalAmount", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "LineTotal", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "Total", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "Revenue", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "TotalSales", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "AvgOrderValue", StringComparison.OrdinalIgnoreCase))
                    {
                        col.DefaultCellStyle.Format = "₱#,##0.00";
                    }
                    else if (string.Equals(propName, "FullName", StringComparison.OrdinalIgnoreCase))
                    {
                        col.HeaderText = "Full Name";
                    }
                    else if (string.Equals(propName, "UserId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "CustomerId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "ProductId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "CustomerOrderId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "FeedbackId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "CompanyDatabaseId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "CustomerOrderItemId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "BranchId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "PromotionId", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(propName, "MustChangePassword", StringComparison.OrdinalIgnoreCase))
                    {
                        col.Visible = false;
                    }
                }

                // Ensure existing rows match 40px height
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    row.Height = 40;
                }
            };

            dgv.CellFormatting += (s, e) =>
            {
                if (e.Value is DateTime dt)
                {
                    if (dt.Year < 2000)
                    {
                        e.Value = string.Empty;
                        e.FormattingApplied = true;
                    }
                    else
                    {
                        e.Value = dt.ToString("MMM dd, yyyy");
                        e.FormattingApplied = true;
                    }
                }
            };
        }

        public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (radius <= 0 || bounds.Width <= 0 || bounds.Height <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            d = Math.Min(d, Math.Min(bounds.Width, bounds.Height));
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// White rounded card container with 1px #E2E8F0 border and 10px corner radius.
    /// </summary>
    public class RoundedCardPanel : Panel
    {
        public Color CardFillColor { get; set; } = Theme.CardWhite;
        public Color CardBorderColor { get; set; } = Theme.CardBorder;
        public int CornerRadius { get; set; } = 10;

        public RoundedCardPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Color parentBack = this.Parent != null ? this.Parent.BackColor : Theme.PageBackground;
            if (parentBack == Color.Transparent) parentBack = Theme.PageBackground;
            using (var bgBrush = new SolidBrush(parentBack))
            {
                e.Graphics.FillRectangle(bgBrush, this.ClientRectangle);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            if (rect.Width <= 1 || rect.Height <= 1) return;

            using (var path = Theme.CreateRoundedRectPath(rect, CornerRadius))
            using (var fillBrush = new SolidBrush(CardFillColor))
            using (var borderPen = new Pen(CardBorderColor, 1f))
            {
                e.Graphics.FillPath(fillBrush, path);
                e.Graphics.DrawPath(borderPen, path);
            }
        }
    }

    /// <summary>
    /// Custom-painted proportional horizontal bar row:
    /// label left, 10px rounded bar on #E2E8F0 track, numeric/currency value right.
    /// </summary>
    public class HorizontalBarRow : Control
    {
        public string ItemName { get; set; } = string.Empty;
        public string ValueText { get; set; } = "0";
        public double Value { get; set; }
        public double MaxValue { get; set; } = 1;
        public Color BarColor { get; set; } = Theme.PrimaryBlue;
        public Color TrackColor { get; set; } = Theme.TrackGray;

        public HorizontalBarRow()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.Height = 36;
            this.BackColor = Theme.CardWhite;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = this.Parent != null ? this.Parent.BackColor : Theme.CardWhite;
            if (bg == Color.Transparent && this.Parent is RoundedCardPanel rcp) bg = rcp.CardFillColor;
            using (var clearBrush = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(clearBrush, this.ClientRectangle);
            }

            int w = this.ClientSize.Width;
            if (w <= 40) return;

            // Measure value text on right
            using (var valFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
            using (var nameFont = new Font("Segoe UI", 9.5f, FontStyle.Regular))
            using (var nameBrush = new SolidBrush(Theme.BodyText))
            using (var valBrush = new SolidBrush(Theme.BodyText))
            {
                SizeF valSize = e.Graphics.MeasureString(ValueText ?? "0", valFont);
                int valColWidth = Math.Max(56, (int)Math.Ceiling(valSize.Width) + 8);
                int nameWidth = Math.Max(90, Math.Min(185, (int)(w * 0.42)));
                int trackLeft = nameWidth + 10;
                int trackRight = w - valColWidth - 10;
                int trackWidth = Math.Max(40, trackRight - trackLeft);

                // Draw item name (truncated cleanly)
                var nameRect = new Rectangle(0, 0, nameWidth, this.Height);
                TextRenderer.DrawText(e.Graphics, ItemName ?? string.Empty, nameFont, nameRect, Theme.BodyText,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

                // Draw 10px rounded track
                int barHeight = 10;
                int barTop = (this.Height - barHeight) / 2;
                var trackRect = new Rectangle(trackLeft, barTop, trackWidth, barHeight);
                using (var trackPath = Theme.CreateRoundedRectPath(trackRect, 5))
                using (var trackBrush = new SolidBrush(TrackColor))
                {
                    e.Graphics.FillPath(trackBrush, trackPath);
                }

                // Draw proportional fill bar
                double ratio = MaxValue > 0 ? Math.Max(0.0, Math.Min(1.0, Value / MaxValue)) : 0.0;
                if (ratio > 0)
                {
                    int fillWidth = Math.Max(10, (int)Math.Round(trackWidth * ratio));
                    var fillRect = new Rectangle(trackLeft, barTop, fillWidth, barHeight);
                    using (var fillPath = Theme.CreateRoundedRectPath(fillRect, 5))
                    using (var fillBrush = new SolidBrush(BarColor))
                    {
                        e.Graphics.FillPath(fillBrush, fillPath);
                    }
                }

                // Draw right-aligned value
                var valRect = new Rectangle(w - valColWidth, 0, valColWidth, this.Height);
                TextRenderer.DrawText(e.Graphics, ValueText ?? "0", valFont, valRect, Theme.BodyText,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public static class KpiCardFactory
    {
        public static RoundedCardPanel Create(string title, out Label valueLabel, out Label compareLabel)
        {
            var card = new RoundedCardPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 14),
                Margin = new Padding(0)
            };

            var lblTitle = new Label
            {
                Text = (title ?? string.Empty).ToUpperInvariant(),
                Font = Theme.KpiLabelFont,
                ForeColor = Theme.SecondaryText,
                AutoSize = true,
                Location = new Point(18, 16),
                BackColor = Color.Transparent
            };
            card.Controls.Add(lblTitle);

            valueLabel = new Label
            {
                Text = "0",
                Font = Theme.KpiNumberFont,
                ForeColor = Theme.BodyText,
                AutoSize = true,
                Location = new Point(16, 38),
                BackColor = Color.Transparent
            };
            card.Controls.Add(valueLabel);

            compareLabel = new Label
            {
                Text = " ",
                Font = Theme.SmallBoldFont,
                ForeColor = Theme.SecondaryText,
                AutoSize = true,
                Location = new Point(18, 96),
                BackColor = Color.Transparent
            };
            card.Controls.Add(compareLabel);

            return card;
        }
    }
}
