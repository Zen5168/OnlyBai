using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    /// <summary>
    /// Code-built in-app reader: chapter navigation with page-by-page viewing,
    /// keyboard controls, and reading progress persisted through AppStore.
    /// </summary>
    public class ReaderForm : Form
    {
        private readonly BookInfo _book;
        private List<ChapterInfo> _chapters = new();
        private int _chapterIndex;
        private (string BaseUrl, string Hash, List<string> Files) _pages = ("", "", new List<string>());
        private int _pageIndex;
        private bool _loading;

        private readonly Label _title = new();
        private readonly Label _position = new();
        private readonly PictureBox _page = new();
        private readonly Button _prevChapter = new();
        private readonly Button _nextChapter = new();
        private readonly Button _prevPage = new();
        private readonly Button _nextPage = new();

        public ReaderForm(BookInfo book)
        {
            _book = book;

            Text = _book.Title + " - Hachimi Reader";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(8, 12, 24);
            KeyPreview = true;

            _title.SetBounds(24, 12, 700, 30);
            _title.Text = _book.Title;
            _title.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            _title.ForeColor = SystemColors.ControlLightLight;
            Controls.Add(_title);

            _position.SetBounds(24, 42, 700, 24);
            _position.Font = new Font("Segoe UI", 10F);
            _position.ForeColor = Color.FromArgb(147, 197, 253);
            Controls.Add(_position);

            _page.Dock = DockStyle.Fill;
            _page.SizeMode = PictureBoxSizeMode.Zoom;
            _page.BackColor = Color.FromArgb(8, 12, 24);
            Controls.Add(_page);
            _page.BringToFront();

            StyleButton(_prevChapter, "< Prev chapter", (24, 80));
            StyleButton(_prevPage, "< Page", (200, 80));
            StyleButton(_nextPage, "Page >", (320, 80));
            StyleButton(_nextChapter, "Next chapter >", (420, 80));

            _prevChapter.Click += (s, e) => MoveChapter(-1);
            _nextChapter.Click += (s, e) => MoveChapter(1);
            _prevPage.Click += (s, e) => MovePage(-1);
            _nextPage.Click += (s, e) => MovePage(1);

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Left) MovePage(-1);
                else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Space) { e.SuppressKeyPress = true; MovePage(1); }
                else if (e.KeyCode == Keys.Up) MoveChapter(-1);
                else if (e.KeyCode == Keys.Down) MoveChapter(1);
                else if (e.KeyCode == Keys.Escape) Close();
            };

            Load += async (s, e) => await OpenAsync(null);
        }

        private void StyleButton(Button button, string text, (int X, int Y) location)
        {
            button.Text = text;
            button.SetBounds(location.X, location.Y, 160, 34);
            button.BackColor = Color.FromArgb(18, 35, 63);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.ForeColor = SystemColors.ControlLightLight;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
            Controls.Add(button);
            button.BringToFront();
        }

        /// <summary>Loads chapters, optionally resuming stored progress.</summary>
        private async Task OpenAsync(ReadingProgressEntry? resume)
        {
            _position.Text = "Loading chapters...";
            _chapters = await MangaDexService.GetChaptersAsync(_book.MangaId);

            if (_chapters.Count == 0)
            {
                _position.Text = "No readable chapters are available for this title yet.";
                return;
            }

            _chapterIndex = 0;
            if (resume != null)
            {
                int remembered = _chapters.FindIndex(c => c.ChapterId == resume.ChapterId);
                if (remembered >= 0) _chapterIndex = remembered;
            }

            _pageIndex = resume != null && resume.Page > 0 ? resume.Page - 1 : 0;
            await ShowPageAsync(persist: false);
        }

        /// <summary>Called by BookDetail to resume where the user stopped.</summary>
        public Task OpenAsync()
        {
            return OpenAsync(AppStore.GetProgress(_book.MangaId));
        }

        private async Task ShowPageAsync(bool persist = true)
        {
            if (_loading || _chapterIndex >= _chapters.Count) return;
            _loading = true;

            try
            {
                var chapter = _chapters[_chapterIndex];
                _pages = await MangaDexService.GetChapterPagesAsync(chapter.ChapterId);

                if (_pages.Files.Count == 0)
                {
                    _position.Text = chapter.Label + " - pages unavailable right now.";
                    return;
                }

                if (_pageIndex >= _pages.Files.Count) _pageIndex = 0;

                var image = await MangaDexService.GetPageImageAsync(
                    _pages.BaseUrl, _pages.Hash, _pages.Files[_pageIndex]);

                var previous = _page.Image;
                _page.Image = image;
                if (previous != null) previous.Dispose();

                _position.Text = $"{chapter.Label}    page {_pageIndex + 1} of {_pages.Files.Count}";

                if (persist)
                    AppStore.SaveProgress(_book.MangaId, chapter.ChapterId, chapter.Label, _pageIndex + 1);
            }
            finally
            {
                _loading = false;
            }
        }

        private void MovePage(int delta)
        {
            if (_pages.Files.Count == 0) return;
            int next = _pageIndex + delta;
            if (next < 0) { MoveChapter(-1); return; }
            if (next >= _pages.Files.Count) { MoveChapter(1); return; }
            _pageIndex = next;
            _ = ShowPageAsync();
        }

        private void MoveChapter(int delta)
        {
            int next = _chapterIndex + delta;
            if (next < 0) return;
            if (next >= _chapters.Count) { _position.Text = "You are at the latest chapter."; return; }

            _chapterIndex = next;
            _pageIndex = 0;
            _ = ShowPageAsync();
        }
    }
}
