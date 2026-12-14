using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace Hachimi
{
    /// <summary>
    /// DPI-safe helpers. Radii are given in 96-DPI units and scaled to the
    /// control's current DPI, and the rounded region is rebuilt whenever the
    /// control changes size (which also happens on every DPI change).
    /// </summary>
    internal static class UiHelper
    {
        private static readonly ConditionalWeakTable<Control, object> _hooked = new();

        public static void Round(Control control, int radius96)
        {
            void Apply()
            {
                if (control.Width <= 0 || control.Height <= 0) return;

                int radius = (int)Math.Round(radius96 * control.DeviceDpi / 96.0);
                int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));

                using var path = new GraphicsPath();
                path.AddArc(0, 0, diameter, diameter, 180, 90);
                path.AddArc(control.Width - diameter, 0, diameter, diameter, 270, 90);
                path.AddArc(control.Width - diameter, control.Height - diameter, diameter, diameter, 0, 90);
                path.AddArc(0, control.Height - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                var old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }

            Apply();

            // hook once per control; SizeChanged fires on resize AND on DPI change
            if (_hooked.TryGetValue(control, out _)) return;
            _hooked.Add(control, new object());
            control.SizeChanged += (s, e) => Apply();
            control.DpiChangedAfterParent += (s, e) => Apply();
        }
    }
}
