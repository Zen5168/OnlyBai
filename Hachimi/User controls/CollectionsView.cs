using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.User_controls
{
    public partial class CollectionsView : UserControl
    {
        /// <summary>Raised when the user asks to create a new collection.</summary>
        public event EventHandler? CreateRequested;

        /// <summary>Raised when a collection card is clicked.</summary>
        public event Action<CollectionItem>? OpenCollectionRequested;

        private readonly FlowLayoutPanel _grid;

        public CollectionsView()
        {
            InitializeComponent();

            RoundControl(buttonAdd, 8);
            RoundControl(buttonCreate, 8);

            _grid = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = BackColor,
                Padding = new Padding(30, 10, 10, 30)
            };
            panelEmpty.Controls.Add(_grid);

            panelEmpty.Resize += (s, e) => CenterEmpty();
            CenterEmpty();

            buttonAdd.Click += (s, e) => CreateRequested?.Invoke(this, EventArgs.Empty);
            buttonCreate.Click += (s, e) => CreateRequested?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Rebuilds the collection list from the store.</summary>
        public void Reload()
        {
            _grid.SuspendLayout();
            _grid.Controls.Clear();

            foreach (var collection in AppStore.Collections)
            {
                var card = new CollectionCard();
                card.SetData(collection.Name, collection.BookIds.Count, null);
                card.CardClicked += (s, e) => OpenCollectionRequested?.Invoke(collection);
                _grid.Controls.Add(card);
                LoadCoverAsync(card, collection);
            }

            _grid.ResumeLayout(true);

            bool empty = _grid.Controls.Count == 0;
            _grid.Visible = !empty;
            flowLayoutEmpty.Visible = empty;

            int count = AppStore.Collections.Count;
            labelDescription.Text = $"{count} {(count == 1 ? "collection" : "collections")}";
        }

        private static async void LoadCoverAsync(CollectionCard card, CollectionItem collection)
        {
            try
            {
                string? firstId = collection.BookIds.FirstOrDefault();
                if (firstId == null) return;

                var book = AppStore.GetBook(firstId);
                if (book == null) return;

                var image = await MangaDexService.GetCoverAsync(book);
                if (image != null && !card.IsDisposed)
                    card.SetData(collection.Name, collection.BookIds.Count, image);
                else
                    image?.Dispose();
            }
            catch
            {
                // Covers are decorative; failures are ignored.
            }
        }

        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void CenterEmpty()
        {
            flowLayoutEmpty.Left = (panelEmpty.Width - flowLayoutEmpty.Width) / 2;
            flowLayoutEmpty.Top = Math.Max(40, (panelEmpty.Height - flowLayoutEmpty.Height) / 3);
        }

        private void labelDescription_Click(object sender, EventArgs e)
        {
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void buttonAddBooks_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CreateRequested?.Invoke(this, EventArgs.Empty);
        }

        private void labelName_Click(object sender, EventArgs e)
        {
        }

        private void labelDescription_Click_1(object sender, EventArgs e)
        {
        }

        private void CollectionsView_Load(object sender, EventArgs e)
        {
        }

        private void CollectionsView_Load_1(object sender, EventArgs e)
        {
        }

        private void panelHeader_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void panelHeader_Paint_2(object sender, PaintEventArgs e)
        {
        }

        private void labelBookmarks_Click(object sender, EventArgs e)
        {
        }
    }
}
