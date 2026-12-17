namespace Hachimi.Forms
{
    /// <summary>
    /// Lightweight native-style toast: a borderless always-on-top chip that slides in,
    /// holds briefly, then fades out. Shown near the bottom of the owning window.
    /// </summary>
    public static class Toast
    {
        public static void Show(Form? owner, string message)
        {
            var host = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                ShowInTaskbar = false,
                TopMost = true,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.FromArgb(11, 23, 48),
                ForeColor = SystemColors.ControlLightLight,
                Size = new Size(Math.Max(220, TextWidth(message) + 48), 46),
                Opacity = 0.0
            };

            var label = new Label
            {
                Dock = DockStyle.Fill,
                Text = message,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(147, 197, 253)
            };
            host.Controls.Add(label);

            Rectangle area = owner?.ClientRectangle ?? Rectangle.Empty;
            Point origin = owner != null ? owner.PointToScreen(new Point(0, 0)) : Cursor.Position;
            host.Location = new Point(
                origin.X + Math.Max(8, (owner?.ClientSize.Width ?? 600) - host.Width) / 2,
                origin.Y + (owner?.ClientSize.Height ?? 600) - host.Height - 70);

            var appear = new System.Windows.Forms.Timer { Interval = 20 };
            var hold = new System.Windows.Forms.Timer { Interval = 1400 };
            var fade = new System.Windows.Forms.Timer { Interval = 30 };

            void CloseAll()
            {
                appear.Stop(); hold.Stop(); fade.Stop();
                appear.Dispose(); hold.Dispose(); fade.Dispose();
                host.Close();
            }

            appear.Tick += (s, e) =>
            {
                if (host.Opacity < 1.0) host.Opacity = Math.Min(1.0, host.Opacity + 0.2);
                else { appear.Stop(); hold.Start(); }
            };
            hold.Tick += (s, e) => { hold.Stop(); fade.Start(); };
            fade.Tick += (s, e) =>
            {
                if (host.Opacity > 0.08) host.Opacity -= 0.08;
                else CloseAll();
            };

            host.Show();
            host.Activate();
            appear.Start();
        }

        private static int TextWidth(string text)
        {
            using var font = new Font("Segoe UI", 10F);
            return TextRenderer.MeasureText(text, font).Width;
        }
    }
}
