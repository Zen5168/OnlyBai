namespace Hachimi.User_controls
{
    public partial class MediaCard : UserControl
    {
        private static readonly Color Normal = Color.FromArgb(11, 23, 48);
        private static readonly Color Hover = Color.FromArgb(30, 50, 85);

        public event EventHandler? CardClicked;

        private readonly Label _progressBadge = new()
        {
            Text = "",
            Visible = false,
            AutoSize = false,
            Size = new Size(84, 20),
            BackColor = Color.FromArgb(66, 135, 245),
            ForeColor = SystemColors.ControlLightLight,
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(8, 8)
        };

        public MediaCard()
        {
            InitializeComponent();

            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            // Skeleton: until the cover streams in, the image area shows a
            // slightly lighter tile so the layout reads as "loading", not broken.
            picCover.BackColor = Color.FromArgb(18, 35, 63);

            Controls.Add(_progressBadge);
            _progressBadge.BringToFront();

            WireEvents(this);
            RoundControl(this, 16);
        }

        public void SetData(Image? cover, string title)
        {
            var previous = picCover.Image;
            picCover.Image = cover;
            // Dispose only images we replaced that are not freshly assigned.
            if (previous != null && !ReferenceEquals(previous, cover)) previous.Dispose();

            labelTitle.Text = title;
        }

        /// <summary>Shows a "last read" badge on the card; pass null to clear it.</summary>
        public void SetProgress(string? chapterLabel)
        {
            _progressBadge.Visible = !string.IsNullOrEmpty(chapterLabel);
            _progressBadge.Text = chapterLabel ?? "";
        }

        // Child controls swallow mouse events, so hook every one of them
        private void WireEvents(Control c)
        {
            c.MouseEnter += (s, e) => SetHover(true);
            c.MouseLeave += (s, e) => SetHover(false);
            c.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);
            c.Cursor = Cursors.Hand;

            foreach (Control child in c.Controls)
                WireEvents(child);
        }

        private void SetHover(bool on)
        {
            // Only un-hover when the mouse really left the whole card
            if (!on && ClientRectangle.Contains(PointToClient(Cursor.Position))) return;
            BackColor = on ? Hover : Normal;
            labelTitle.BackColor = BackColor;
        }

        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
        }

        private void picCover_Click(object sender, EventArgs e)
        {
        }
    }
}
