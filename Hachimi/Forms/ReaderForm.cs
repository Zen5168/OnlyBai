using System.Diagnostics;
using Hachimi.Models;
using Hachimi.Services;
using Microsoft.Web.WebView2.WinForms;

namespace Hachimi.Forms
{
    /// <summary>
    /// Browser-backed reader. Kitsu (the catalog API) provides real chapter
    /// metadata but not page images, so the reader keeps its chapter list and
    /// reading-progress tracking locally while rendering the title's Kitsu web
    /// page in an embedded WebView2 for actual reading. An "Open in browser"
    /// escape hatch launches the system browser at the same URL.
    /// </summary>
    public class ReaderForm : Form
    {
        private readonly BookInfo _book;
        private List<ChapterInfo> _chapters = new();
        private int _chapterIndex;

        private readonly Panel _header = new();
        private readonly Label _title = new();
        private readonly Label _position = new();
        private readonly Button _prevChapter = new();
        private readonly Button _nextChapter = new();
        private readonly Button _openOnline = new();
        private readonly WebView2 _browser = new();

        public ReaderForm(BookInfo book)
        {
            _book = book;

            Text = _book.Title + " - Hachimi Reader";
            WindowState = FormWindowState.Maximized;
            BackColor = Color.FromArgb(8, 12, 24);
            KeyPreview = true;

            _browser.Dock = DockStyle.Fill;
            Controls.Add(_browser);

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
            StyleButton(_nextChapter, "Next chapter >", 200, 78);
            StyleButton(_openOnline, "Open in browser", 376, 78);

            _prevChapter.Click += (s, e) => MoveChapter(-1);
            _nextChapter.Click += (s, e) => MoveChapter(1);
            _openOnline.Click += (s, e) => OpenOnline();

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Up) MoveChapter(-1);
                else if (e.KeyCode == Keys.Down) MoveChapter(1);
                else if (e.KeyCode == Keys.O) OpenOnline();
                else if (e.KeyCode == Keys.Escape) Close();
                else if (e.KeyCode == Keys.R) _ = LoadChaptersAsync();
            };

            Load += async (s, e) =>
            {
                await LoadChaptersAsync();
                await OpenBrowserAsync();
            };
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

        private async Task LoadChaptersAsync()
        {
            _position.Text = "Loading chapters...";
            _chapters = await MangaDexService.GetChaptersAsync(_book.MangaId);

            if (_chapters.Count == 0)
            {
                _position.Text = MangaDexService.Online
                    ? "No chapter metadata is listed for this title."
                    : "Catalog unreachable - press R to retry.";
                return;
            }

            var resume = AppStore.GetProgress(_book.MangaId);
            _chapterIndex = 0;
            if (resume != null)
            {
                int remembered = _chapters.FindIndex(c => c.ChapterId == resume.ChapterId);
                if (remembered >= 0) _chapterIndex = remembered;
            }

            RefreshPosition();
        }

        private void RefreshPosition()
        {
            if (_chapterIndex >= _chapters.Count) return;
            var chapter = _chapters[_chapterIndex];
            _position.Text = $"Chapter {_chapterIndex + 1} of {_chapters.Count}: {chapter.Label}" +
                             "   |   page reading continues on the site below";
        }

        private async Task OpenBrowserAsync()
        {
            try
            {
                await _browser.EnsureCoreWebView2Async(null);
                _browser.CoreWebView2.Navigate(MangaDexService.WebLink(_book));
            }
            catch
            {
                // WebView2 unavailable: the header link button still works.
                _position.Text = "Embedded browser unavailable - use 'Open in browser'.";
            }
        }

        private void OpenOnline()
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = MangaDexService.WebLink(_book),
                    UseShellExecute = true
                });
            }
            catch
            {
                // Shell launch refused; the embedded view remains usable.
            }
        }

        private void MoveChapter(int delta)
        {
            if (_chapters.Count == 0) return;

            int next = _chapterIndex + delta;
            if (next < 0) return;
            if (next >= _chapters.Count) { _position.Text = "You are at the latest chapter."; return; }

            _chapterIndex = next;
            RefreshPosition();

            var chapter = _chapters[_chapterIndex];
            AppStore.SaveProgress(_book.MangaId, chapter.ChapterId, chapter.Label, 1);
        }
    }
}
