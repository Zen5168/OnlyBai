namespace Hachimi.User_controls
{
    public partial class CollectionCard : UserControl
    {
        private static readonly Color Normal = Color.FromArgb(11, 23, 48);
        private static readonly Color Hover = Color.FromArgb(30, 50, 85);

        public event EventHandler? CardClicked;

        public CollectionCard()
        {
            InitializeComponent();

            // The designer declares picCover but never instantiates it, so the card
            // can show the cover of the first book in the collection.
            picCover = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(18, 35, 63),
                TabStop = false
            };
            panelIcon.Controls.Add(picCover);
            panelIcon.Controls.SetChildIndex(picCover, panelIcon.Controls.IndexOf(btnCollections));
            btnCollections.FlatAppearance.BorderColor = Color.FromArgb(18, 35, 63);

            WireEvents(this);
            UiHelper.Round(this, 16);
        }

        public void SetData(string name, int entryCount, Image? cover)
        {
            labelName.Text = string.IsNullOrEmpty(name) ? "Untitled collection" : name;
            labelCount.Text = $" {entryCount} {(entryCount == 1 ? "entry" : "entries")}";

            var previous = picCover.Image;
            picCover.Image = cover;
            if (previous != null && !ReferenceEquals(previous, cover)) previous.Dispose();
        }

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
            if (!on && ClientRectangle.Contains(PointToClient(Cursor.Position))) return;
            tableDescription.BackColor = on ? Hover : Normal;
            BackColor = on ? Hover : Normal;
        }

        private void CollectionCard_Load(object sender, EventArgs e)
        {
        }

        private void panelIcon_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
