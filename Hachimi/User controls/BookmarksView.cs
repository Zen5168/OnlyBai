using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.User_controls
{
    public partial class BookmarksView : UserControl
    {
        /// <summary>Raised when the user wants to jump back to browsing.</summary>
        public event EventHandler? BrowseRequested;

        /// <summary>Raised when a saved bookmark card is clicked.</summary>
        public event Action<BookInfo>? OpenBookRequested;

        private List<BookInfo> _books = new();
        private readonly FlowLayoutPanel _grid;

        public BookmarksView()
        {
            InitializeComponent();

            //Filter Labels
            RoundControl(labelFilter1, 24);
            RoundControl(labelFilter2, 24);
            RoundControl(labelFilter3, 24);
            RoundControl(labelFilter4, 24);
            RoundControl(buttonBrowse, 8);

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

            buttonBrowse.Click += (s, e) => BrowseRequested?.Invoke(this, EventArgs.Empty);

            labelFilter1.Click += (s, e) => ApplyFilter(null);
            labelFilter2.Click += (s, e) => ApplyFilter(labelFilter2.Text);
            labelFilter3.Click += (s, e) => ApplyFilter(labelFilter3.Text);
            labelFilter4.Click += (s, e) => ApplyFilter(labelFilter4.Text);
        }

        /// <summary>Rebuilds the view from the persisted bookmarks.</summary>
        public void Reload()
        {
            _books = AppStore.BookmarkBooks();
            BindFilterChips();
            ApplyFilter(null);
        }

        private void BindFilterChips()
        {
            var genres = _books
                .SelectMany(b => b.Genres)
                .GroupBy(g => g)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .Take(3)
                .ToList();

            labelFilter1.Text = "All";
            labelFilter2.Text = genres.Count > 0 ? genres[0] : "—";
            labelFilter3.Text = genres.Count > 1 ? genres[1] : "—";
            labelFilter4.Text = genres.Count > 2 ? genres[2] : "—";
        }

        private void ApplyFilter(string? genre)
        {
            _grid.SuspendLayout();
            _grid.Controls.Clear();

            IEnumerable<BookInfo> books = _books;
            if (!string.IsNullOrEmpty(genre) && genre != "—" && genre != "All")
                books = books.Where(b => b.Genres.Contains(genre));

            var ordered = FeedUi.SortByGenre(books);
            foreach (var book in ordered)
                _grid.Controls.Add(FeedUi.CreateCard(book, b => OpenBookRequested?.Invoke(b)));

            _grid.ResumeLayout(true);

            bool empty = _grid.Controls.Count == 0;
            _grid.Visible = !empty;
            flowLayoutEmpty.Visible = empty;

            labelDescription.Text = $"{_books.Count} saved {(_books.Count == 1 ? "entry" : "entries")}";

            FeedUi.TraceView($"view=bookmarks books={_books.Count} gridCards={_grid.Controls.Count} gridParented={(panelEmpty.Parent != null)}");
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

        private void BookmarksView_Load(object sender, EventArgs e)
        {
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void labelName_Click(object sender, EventArgs e)
        {
        }

        private void btnBookmarks_Click(object sender, EventArgs e)
        {
        }

        private void labelName_Click_1(object sender, EventArgs e)
        {
        }

        private void labelDescription_Click(object sender, EventArgs e)
        {
        }

        private void panelEmpty_Paint(object sender, PaintEventArgs e)
        {
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            BrowseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void labelEmpty_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void panelBooksBar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
