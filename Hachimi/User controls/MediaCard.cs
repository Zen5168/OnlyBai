namespace Hachimi.User_controls
{
    public partial class MediaCard : UserControl
    {
        private static readonly Color Normal = Color.FromArgb(11, 23, 48);
        private static readonly Color Hover = Color.FromArgb(30, 50, 85);

        public event EventHandler? CardClicked;

        public MediaCard()
        {
            InitializeComponent();

            picCover.SizeMode = PictureBoxSizeMode.Zoom;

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
