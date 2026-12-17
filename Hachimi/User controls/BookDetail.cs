using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.User_controls
{
    public partial class BookDetail : UserControl
    {
        /// <summary>Raised when the user asks to add this book to a collection.</summary>
        public event EventHandler? AddRequested;

        /// <summary>Raised when the user wants to return to the previous screen.</summary>
        public event EventHandler? BackRequested;

        private BookInfo? _book;

        // Transient confirmation shown when a toggle happens.
        private readonly Label _feedback = new()
        {
            Text = "",
            AutoSize = false,
            Size = new Size(300, 20),
            Location = new Point(290, 345),
            BackColor = Color.FromArgb(11, 23, 48),
            ForeColor = Color.FromArgb(147, 197, 253),
            Font = new Font("Segoe UI", 9F, FontStyle.Italic),
            Visible = false
        };
        private readonly System.Windows.Forms.Timer _feedbackTimer = new() { Interval = 1600 };
        private readonly ToolTip _tips = new();

        private readonly Button _btnRead = new()
        {
            Text = "Read",
            BackColor = Color.FromArgb(66, 135, 245),
            FlatStyle = FlatStyle.Flat,
            ForeColor = SystemColors.ControlLightLight,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Size = new Size(90, 39),
            TabStop = false
        };

        private readonly Button _btnBack = new()
        {
            Text = "<  Back",
            BackColor = Color.FromArgb(18, 35, 63),
            FlatStyle = FlatStyle.Flat,
            ForeColor = SystemColors.ControlLightLight,
            Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold),
            Size = new Size(96, 32),
            Location = new Point(16, 10),
            TabStop = false
        };

        public BookDetail()
        {
            InitializeComponent();

            picCover.SizeMode = PictureBoxSizeMode.Zoom;
            labelDescription.MaximumSize = new Size(540, 0);

            // The designer has no back button; add one to the banner header.
            panel1.Controls.Add(_btnBack);
            _btnBack.BringToFront();
            _btnBack.Click += (s, e) => BackRequested?.Invoke(this, EventArgs.Empty);

            RoundControl(picCover, 8);
            RoundControl(btnAdd, 8);
            RoundControl(btnFavorite, 16);
            RoundControl(btnBookmark, 16);
            RoundControl(labelGenre1, 16);
            RoundControl(labelGenre2, 16);
            RoundControl(labelGenre3, 16);

            // Favorite / bookmark buttons were never wired in the designer.
            btnFavorite.Click += (s, e) => ToggleFavorite();
            btnBookmark.Click += (s, e) => ToggleBookmark();

            // Shift the state buttons right to make room for a Read launcher.
            btnFavorite.Location = new Point(623, btnAdd.Top);
            btnBookmark.Location = new Point(683, btnAdd.Top);
            panelBanner.Controls.Add(_btnRead);
            _btnRead.Location = new Point(523, btnAdd.Top);
            _btnRead.BringToFront();
            _btnRead.Click += (s, e) => OpenReader();

            panelBanner.Controls.Add(_feedback);
            _feedback.BringToFront();
            _feedbackTimer.Tick += (s, e) =>
            {
                _feedbackTimer.Stop();
                _feedback.Visible = false;
            };

            _tips.SetToolTip(btnFavorite, "Favorite");
            _tips.SetToolTip(btnBookmark, "Bookmark");
            _tips.SetToolTip(_btnBack, "Back");
        }

        public BookInfo? CurrentBook => _book;

        public async void SetData(BookInfo book)
        {
            _book = book;

            LabelTtile.Text = string.IsNullOrEmpty(book.Title) ? "Untitled" : book.Title;
            LabelTtile.AutoEllipsis = true;
            LabelTtile.MaximumSize = new Size(900, 0);

            authorName.Text = string.IsNullOrEmpty(book.Author) ? "Unknown" : book.Author;
            releaseDate.Text = string.IsNullOrEmpty(book.Year) ? "Unknown" : book.Year;
            status.Text = string.IsNullOrEmpty(book.Status) ? "Unknown" : book.Status;

            SetGenre(labelGenre1, book.Genres, 0);
            SetGenre(labelGenre2, book.Genres, 1);
            SetGenre(labelGenre3, book.Genres, 2);

            string description = book.Description?.Replace("<br>", "\n").Replace("<br />", "\n") ?? "";
            if (description.Length > 520) description = description[..520].TrimEnd() + "...";
            labelDescription.Text = string.IsNullOrEmpty(description)
                ? "No description available for this title yet."
                : description;

            picCover.Image = null;
            RefreshStateButtons();

            try
            {
                var cover = await MangaDexService.GetCoverAsync(book);
                if (!IsDisposed && cover != null)
                    picCover.Image = cover;
            }
            catch
            {
                // Leave the cover placeholder empty when offline.
            }
        }

        private static void SetGenre(Button chip, List<string> genres, int index)
        {
            bool has = genres.Count > index;
            chip.Visible = has;
            if (has) chip.Text = genres[index];
        }

        private void RefreshStateButtons()
        {
            if (_book == null) return;

            StyleStateButton(btnFavorite, AppStore.IsFavorite(_book.MangaId));
            StyleStateButton(btnBookmark, AppStore.IsBookmarked(_book.MangaId));
        }

        private static void StyleStateButton(Button button, bool active)
        {
            button.BackColor = active ? Color.FromArgb(66, 135, 245) : Color.FromArgb(18, 35, 63);
            button.FlatAppearance.BorderSize = active ? 2 : 0;
            button.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
        }

        private void Flash(string message)
        {
            _feedback.Text = message;
            _feedback.Visible = true;
            _feedbackTimer.Stop();
            _feedbackTimer.Start();
            Hachimi.Forms.Toast.Show(FindForm(), message);
        }

        private void OpenReader()
        {
            if (_book == null) return;
            AppStore.SaveBook(_book);
            var reader = new Hachimi.Forms.ReaderForm(_book);
            reader.FormClosed += (s, e) =>
            {
                // Progress may have changed while reading: refresh the badge states.
                RefreshStateButtons();
            };
            reader.Show(FindForm());
        }

        private void ToggleFavorite()
        {
            if (_book == null) return;
            bool added = AppStore.ToggleFavorite(_book);
            RefreshStateButtons();
            Flash(added ? $"Added \"{ShortTitle()}\" to favorites" : "Removed from favorites");
        }

        private void ToggleBookmark()
        {
            if (_book == null) return;
            bool added = AppStore.ToggleBookmark(_book);
            RefreshStateButtons();
            Flash(added ? $"Saved \"{ShortTitle()}\" to bookmarks" : "Removed from bookmarks");
        }

        private string ShortTitle()
        {
            var title = _book?.Title ?? "";
            return title.Length > 32 ? title[..32] + "..." : title;
        }

        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddRequested?.Invoke(this, EventArgs.Empty);
        }

        private void panelBanner_Paint(object sender, PaintEventArgs e)
        {
        }

        private void labelDescription_Click(object sender, EventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void labelGenre2_Click(object sender, EventArgs e)
        {
        }

        private void labelGenre1_Click(object sender, EventArgs e)
        {
        }
    }
}
