using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartClientManager.Helpers
{
    /// <summary>
    /// Centralizes colors, typography, and consistent control styling across all WinForms screens.
    /// </summary>
    public static class ThemeHelper
    {
        public static readonly Color SidebarBackground = Color.FromArgb(15, 23, 42);
        public static readonly Color SidebarHover = Color.FromArgb(30, 41, 59);
        public static readonly Color SidebarActive = Color.FromArgb(37, 99, 235);

        public static readonly Color PageBackground = Color.FromArgb(248, 250, 252);
        public static readonly Color CardBackground = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);

        public static readonly Color PrimaryBlue = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryBlueDark = Color.FromArgb(29, 78, 216);
        public static readonly Color SuccessGreen = Color.FromArgb(22, 163, 74);
        public static readonly Color DangerRed = Color.FromArgb(220, 38, 38);
        public static readonly Color WarningAmber = Color.FromArgb(217, 119, 6);

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static readonly Font TitleFont = new("Segoe UI", 16f, FontStyle.Bold);
        public static readonly Font SubtitleFont = new("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font SectionFont = new("Segoe UI", 11.5f, FontStyle.Bold);
        public static readonly Font BodyFont = new("Segoe UI", 9.5f, FontStyle.Regular);
        public static readonly Font ButtonFont = new("Segoe UI", 9.5f, FontStyle.Bold);

        public static void StylePrimaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = PrimaryBlue;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSuccessButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = SuccessGreen;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleDangerButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = DangerRed;
            button.ForeColor = Color.White;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = BorderColor;
            button.BackColor = Color.White;
            button.ForeColor = TextPrimary;
            button.Font = BodyFont;
            button.Cursor = Cursors.Hand;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = BorderColor;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 36;

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle.BackColor = SidebarBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = TextPrimary;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = TextPrimary;
            grid.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }
    }
}
