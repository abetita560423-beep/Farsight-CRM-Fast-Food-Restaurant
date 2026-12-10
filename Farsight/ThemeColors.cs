using System.Drawing;
using System.Windows.Forms;

namespace Farsight
{
    public static class ThemeColors
    {
        public static readonly Color RoyalBlue = Theme.PrimaryBlue;
        public static readonly Color DarkNavy = Theme.SidebarNavy;
        public static readonly Color VividOrange = Theme.ActionOrange;
        public static readonly Color VividOrangeHover = Theme.ActionOrangeHover;
        public static readonly Color CanvasWhite = Theme.CardWhite;
        public static readonly Color LightTint = Theme.LightTint;
        public static readonly Color BorderGray = Theme.CardBorder;
        public static readonly Color MutedText = Theme.SecondaryText;
        public static readonly Color SuccessGreen = Theme.PositiveGreen;
        public static readonly Color DangerRed = Theme.NegativeRed;
        public static readonly Color RowAltColor = Theme.RowAltColor;

        public static void ApplyPrimaryButton(Button btn) => Theme.ApplyPrimaryButton(btn);
        public static void ApplySecondaryButton(Button btn) => Theme.ApplySecondaryButton(btn);
        public static void ApplyDangerButton(Button btn) => Theme.ApplyDangerButton(btn);
        public static void ApplyGridTheme(DataGridView dgv) => Theme.ApplyGridTheme(dgv);
    }
}
