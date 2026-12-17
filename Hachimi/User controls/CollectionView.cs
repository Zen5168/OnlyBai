using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.User_controls
{
    public partial class CollectionView : UserControl
    {
        /// <summary>Raised when the user wants to return to the collections list.</summary>
        public event EventHandler? BackRequested;

        /// <summary>Raised after the collection has been deleted.</summary>
        public event EventHandler? DeletedRequested;

        /// <summary>Raised when the user wants to add a book to this collection.</summary>
        public event EventHandler? AddBooksRequested;

        /// <summary>Raised when an entry card is clicked.</summary>
        public event Action<BookInfo>? OpenBookRequested;

        private CollectionItem? _collection;
        private List<BookInfo> _books = new();
        private readonly Button _btnBack = new()
        {
            Text = "<  Collections",
            BackColor = Color.FromArgb(18, 35, 63),
            FlatStyle = FlatStyle.Flat,
            ForeColor = SystemColors.ControlLightLight,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            AutoSize = true,
            TabStop = false
        };

        public CollectionView()
        {
            InitializeComponent();

            //Buttons
            RoundControl(buttonEdit, 8);
            RoundControl(buttonDelete, 8);
            RoundControl(buttonAdd, 8);
            RoundControl(buttonAddBooks, 8);

            //Filter Labels
            RoundControl(labelFilter1, 24);
            RoundControl(labelFilter2, 24);
            RoundControl(labelFilter3, 24);
            RoundControl(labelFilter4, 24);

            // The designer leaves these unwired.
            buttonEdit.Click += (s, e) => EditRequestedByUser();
            labelFilter2.Click += (s, e) => ApplyFilter(labelFilter2.Text);

            _btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);
            panelHeader.Controls.Add(_btnBack);
            _btnBack.Location = new Point(8, 8);
            _btnBack.BringToFront();

            panelEmpty.Resize += (s, e) => CenterEmpty();
            CenterEmpty();
        }

        public CollectionItem? CurrentCollection => _collection;

        private CollectionItem Collection =>
            _collection ?? throw new InvalidOperationException("CollectionView.SetData was never called.");

        public void SetData(CollectionItem collection)
        {
            _collection = collection;

            labelName.Text = collection.Name;
            labelDescription.Text = string.IsNullOrEmpty(collection.Description)
                ? $"{collection.BookIds.Count} {(collection.BookIds.Count == 1 ? "entry" : "entries")}"
                : collection.Description;

            _books = collection.BookIds
                .Select(id => AppStore.GetBook(id))
                .Where(b => b != null)
                .Cast<BookInfo>()
                .ToList();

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
            flowBooks.SuspendLayout();
            flowBooks.Controls.Clear();

            IEnumerable<BookInfo> books = _books;
            if (!string.IsNullOrEmpty(genre) && genre != "—" && genre != "All")
                books = books.Where(b => b.Genres.Contains(genre));

            var ordered = FeedUi.SortByGenre(books);
            foreach (var book in ordered)
                flowBooks.Controls.Add(FeedUi.CreateCard(book, b => OpenBookRequested?.Invoke(b)));

            flowBooks.ResumeLayout(true);

            panelEmpty.Visible = flowBooks.Controls.Count == 0;

            FeedUi.TraceView($"view=collection '{_collection?.Name}' books={_books.Count} gridCards={flowBooks.Controls.Count} gridParented={(Parent != null)}");
        }

        private void EditRequestedByUser()
        {
            if (_collection == null) return;

            using var dialog = new Hachimi.Forms.EditCollection();
            dialog.SetData(_collection);
            if (dialog.ShowDialog(this.FindForm()) == DialogResult.OK)
                SetData(AppStore.Collections.First(c => c.Id == _collection.Id));
        }

        private void AskDelete()
        {
            using var dialog = new Hachimi.Forms.DeleteCollectionDialog();
            if (dialog.ShowDialog(this.FindForm()) != DialogResult.OK) return;

            AppStore.DeleteCollection(Collection.Id);
            _collection = null;
            DeletedRequested?.Invoke(this, EventArgs.Empty);
        }

        private void AskAddBook()
        {
            AddBooksRequested?.Invoke(this, EventArgs.Empty);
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

        private void label1_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            AskDelete();
        }

        private void labelDescription_Click(object sender, EventArgs e)
        {
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AskAddBook();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            AskAddBook();
        }

        private void tableButtons_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {
        }

        private void labelFilter3_Click(object sender, EventArgs e)
        {
            ApplyFilter(labelFilter3.Text);
        }

        private void labelFilter1_Click(object sender, EventArgs e)
        {
            ApplyFilter(null);
        }

        private void labelFilter4_Click(object sender, EventArgs e)
        {
            ApplyFilter(labelFilter4.Text);
        }

        private void panelEmpty_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flowBooks_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flowLayoutEmpty_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
