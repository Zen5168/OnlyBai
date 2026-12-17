using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    /// <summary>
    /// Code-built in-app reader: chapter navigation with page-by-page viewing,
    /// keyboard controls, visible loading/error states, and reading progress
    /// persisted through AppStore. Page images are cached by the service layer.
    /// </summary>
    public class ReaderForm : Form
    {
        private readonly BookInfo _book;
        private List<ChapterInfo> _chapters = new();
        private int _chapterIndex;
        private (string BaseUrl, string Hash, List<string> Files) _pages = ("", "", new List<string>());
        private int _pageIndex;
        private bool _loading;
        private int _loadTicket; // invalidates stale async renders

        private readonly Panel _header = new();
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

            // Header docked top; the page fills everything below it. Docking order
            // (fill added first, top second) guarantees the header never gets covered.
            _page.Dock = DockStyle.Fill;
            _page.SizeMode = PictureBoxSizeMode.Zoom;
            _page.BackColor = Color.FromArgb(8, 12, 24);
            Controls.Add(_page);

            _header.Dock = DockStyle.Top;
            _header.Height = 120;
            _header.BackColor = Color.FromArgb(8, 12, 24);
            Controls.Add(_header);

            _title.Text = _book.Title;
            _title.SetBounds(24, 10, 860, 30);
            _title.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            _title.ForeColor = SystemColors.ControlLightLight;
            _header.Controls.Add(_title);

            _position.Text = "Loading chapters...";
            _position.SetBounds(24, 42, 860, 26);
            _position.Font = new Font("Segoe UI", 10F);
            _position.ForeColor = Color.FromArgb(147, 197, 253);
            _header.Controls.Add(_position);

            StyleButton(_prevChapter, "< Prev chapter", 24, 78);
            StyleButton(_prevPage, "< Page", 200, 78);
            StyleButton(_nextPage, "Page >", 320, 78);
            StyleButton(_nextChapter, "Next chapter >", 420, 78);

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
                else if (e.KeyCode == Keys.R)
                {
                    // Retry reloads chapters when none loaded, otherwise just the page.
                    if (_chapters.Count == 0)
                        _ = OpenAsync(AppStore.GetProgress(_book.MangaId));
                    else
                        _ = ShowPageAsync(force: true);
                }
            };

            Load += (s, e) => _ = OpenAsync(AppStore.GetProgress(_book.MangaId));
        }

        private void StyleButton(Button button, string text, int x, int y)
        {
            button.Text = text;
            button.SetBounds(x, y, 160, 34);
            button.BackColor = Color.FromArgb(18, 35, 63);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.ForeColor = SystemColors.ControlLightLight;
            button.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
            _header.Controls.Add(button);
        }

        /// <summary>Loads chapters and resumes stored progress when present.</summary>
        private async Task OpenAsync(ReadingProgressEntry? resume)
        {
            _position.Text = "Loading chapters...";

            var chapters = await MangaDexService.GetChaptersAsync(_book.MangaId);

            if (chapters.Count == 0)
            {
                _position.Text = MangaDexService.Online
                    ? "No readable chapters are available for this title yet."
                    : "MangaDex API is unreachable right now" +
                      (string.IsNullOrEmpty(MangaDexService.LastBlockReason)
                          ? " - check your connection, then press R to retry."
                          : $" - {MangaDexService.LastBlockReason}. Press R to retry.");
                return;
            }

            _chapters = chapters;
            _chapterIndex = 0;
            if (resume != null)
            {
                int remembered = _chapters.FindIndex(c => c.ChapterId == resume.ChapterId);
                if (remembered >= 0) _chapterIndex = remembered;
            }

            _pageIndex = resume != null && resume.Page > 0 ? resume.Page - 1 : 0;
            await ShowPageAsync();
        }

        private async Task ShowPageAsync(bool force = false)
        {
            if (_loading || _chapterIndex >= _chapters.Count) return;
            _loading = true;
            int ticket = ++_loadTicket;

            try
            {
                var chapter = _chapters[_chapterIndex];
                _title.Text = _book.Title;
                _position.Text = $"{chapter.Label}    loading page {_pageIndex + 1}...";
                _page.Image = null; // keep the area visibly "loading", not a stale page

                _pages = await MangaDexService.GetChapterPagesAsync(chapter.ChapterId);

                if (ticket != _loadTicket) return; // user navigated on meanwhile

                if (_pages.Files.Count == 0)
                {
                    _position.Text = $"{chapter.Label}  —  " +
                        "In-app page reading is not available via Kitsu. " +
                        "Open the title on kitsu.io to read chapters online.";
                    return;
                }

                if (_pageIndex >= _pages.Files.Count) _pageIndex = 0;

                var image = await MangaDexService.GetPageImageAsync(
                    _pages.BaseUrl, _pages.Hash, _pages.Files[_pageIndex]);

                if (ticket != _loadTicket) return;

                if (image == null)
                {
                    _position.Text = $"{chapter.Label}    page {_pageIndex + 1} of {_pages.Files.Count} did not load - press R to retry";
                    return;
                }

                // Images are owned by the service cache: swap only, never dispose.
                _page.Image = image;
                _position.Text = $"{chapter.Label}    page {_pageIndex + 1} of {_pages.Files.Count}";

                AppStore.SaveProgress(_book.MangaId, chapter.ChapterId, chapter.Label, _pageIndex + 1);

                _ = PrefetchNextPagesAsync();
            }
            finally
            {
                _loading = false;
            }
        }

        /// <summary>Warm the next couple of pages so navigation stays fluid on slow links.</summary>
        private async Task PrefetchNextPagesAsync()
        {
            for (int ahead = 1; ahead <= 2; ahead++)
            {
                int index = _pageIndex + ahead;
                if (index >= _pages.Files.Count) break;
                try
                {
                    await MangaDexService.GetPageImageAsync(_pages.BaseUrl, _pages.Hash, _pages.Files[index]);
                }
                catch
                {
                    return; // prefetch is opportunistic
                }
            }
        }

        private void MovePage(int delta)
        {
            if (_pages.Files.Count == 0)
            {
                _ = ShowPageAsync(force: true);
                return;
            }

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
