using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DNSChanger.Controls
{
    /// <summary>
    /// The app's colors and fonts. In Windows high-contrast mode every color
    /// falls back to the system's, so the window stays readable.
    /// </summary>
    internal static class Theme
    {
        public static bool HighContrast
        {
            get { return SystemInformation.HighContrast; }
        }

        public static Color Background { get { return Pick(Color.White, SystemColors.Window); } }

        public static Color Surface { get { return Pick(Color.FromArgb(246, 247, 249), SystemColors.Control); } }

        public static Color Border { get { return Pick(Color.FromArgb(222, 226, 231), SystemColors.ControlDark); } }

        public static Color Text { get { return Pick(Color.FromArgb(31, 35, 40), SystemColors.WindowText); } }

        public static Color MutedText { get { return Pick(Color.FromArgb(96, 104, 115), SystemColors.GrayText); } }

        public static Color Accent { get { return Pick(Color.FromArgb(37, 99, 235), SystemColors.Highlight); } }

        public static Color AccentHover { get { return Pick(Color.FromArgb(29, 78, 216), SystemColors.Highlight); } }

        public static Color AccentPressed { get { return Pick(Color.FromArgb(30, 64, 175), SystemColors.Highlight); } }

        public static Color AccentText { get { return Pick(Color.White, SystemColors.HighlightText); } }

        public static Color AccentDisabled { get { return Pick(Color.FromArgb(165, 190, 245), SystemColors.Control); } }

        public static Color AccentTint { get { return Pick(Color.FromArgb(232, 240, 254), SystemColors.Highlight); } }

        public static Color SelectedRow { get { return Pick(Color.FromArgb(219, 232, 254), SystemColors.Highlight); } }

        public static Color SelectedRowText { get { return Pick(Color.FromArgb(31, 35, 40), SystemColors.HighlightText); } }

        public static Color HoverFill { get { return Pick(Color.FromArgb(238, 241, 245), SystemColors.ControlLight); } }

        public static Color Warning { get { return Pick(Color.FromArgb(146, 84, 0), SystemColors.WindowText); } }

        public static Color WarningFill { get { return Pick(Color.FromArgb(255, 247, 222), SystemColors.Window); } }

        public static Color Success { get { return Pick(Color.FromArgb(26, 127, 55), SystemColors.WindowText); } }

        public static Color Error { get { return Pick(Color.FromArgb(207, 34, 46), SystemColors.WindowText); } }

        private static Color Pick(Color normal, Color highContrast)
        {
            return HighContrast ? highContrast : normal;
        }

        /// <summary>A flat button: white with a thin border, or filled with the accent color.</summary>
        public static void StyleButton(Button button, bool primary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;

            if (primary)
            {
                button.FlatAppearance.BorderSize = 0;
                button.FlatAppearance.MouseOverBackColor = AccentHover;
                button.FlatAppearance.MouseDownBackColor = AccentPressed;
                button.ForeColor = AccentText;
                ApplyPrimaryColors(button);
                button.EnabledChanged += (sender, e) => ApplyPrimaryColors(button);
            }
            else
            {
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = HoverFill;
                button.FlatAppearance.MouseDownBackColor = Border;
                button.BackColor = Background;
                button.ForeColor = Text;
            }
        }

        private static void ApplyPrimaryColors(Button button)
        {
            button.BackColor = button.Enabled ? Accent : AccentDisabled;
        }

        public static GraphicsPath RoundedRectangle(RectangleF bounds, float radius)
        {
            var path = new GraphicsPath();
            float diameter = radius * 2;
            if (diameter <= 0 || bounds.Width < diameter || bounds.Height < diameter)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
