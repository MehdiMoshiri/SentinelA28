using System;
using System.Drawing;
using System.Windows.Forms;

namespace SentinelTester
{
    /// <summary>Keeps the windows usable on a small screen such as a 800x480 Raspberry Pi display.</summary>
    internal static class ScreenFit
    {
        /// <summary>Makes the window no larger than the usable screen and moves it fully onto it.</summary>
        public static void Clamp(Form form)
        {
            Rectangle area = Screen.FromControl(form).WorkingArea;
            form.Width = Math.Min(form.Width, area.Width);
            form.Height = Math.Min(form.Height, area.Height);
            form.Left = Math.Max(area.Left, Math.Min(form.Left, area.Right - form.Width));
            form.Top = Math.Max(area.Top, Math.Min(form.Top, area.Bottom - form.Height));
        }

        /// <summary>Gives a wrapping row the height its buttons need at the given width.</summary>
        public static void FitRow(FlowLayoutPanel row, int width)
        {
            row.Height = row.GetPreferredSize(new Size(width, 0)).Height;
        }
    }
}
