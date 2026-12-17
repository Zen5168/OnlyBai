using Hachimi.Models;
using Hachimi.User_controls;

namespace Hachimi.Services
{
    /// <summary>Shared helpers for building card feeds bound to MangaDex data.</summary>
    public static class FeedUi
    {
        private static readonly ToolTip CardTips = new();

        /// <summary>Diagnostic trail for cover loads on stored-tab cards; written
        /// under %AppData%\Hachimi\covertrace.log so real-app behavior is observable.</summary>
        private static void Trace(string line)
        {
            try
            {
                var path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Hachimi", "covertrace.log");
                File.AppendAllText(path,
                    $"{DateTime.Now:HH:mm:ss.fff} {line}{Environment.NewLine}");
            }
            catch { /* tracing must never break the UI */ }
        }

        /// <summary>Creates a card for the book and starts loading its cover asynchronously.</summary>
        public static MediaCard CreateCard(BookInfo book, Action<BookInfo> open)
        {
            var card = new MediaCard();
            card.SetData(null, book.Title);
            card.Margin = new Padding(0, 0, 16, 16);

            string tip = book.Title;
            if (!string.IsNullOrEmpty(book.Author)) tip += "\r\nby " + book.Author;
            if (!string.IsNullOrEmpty(book.Status)) tip += "\r\n" + Capitalize(book.Status);
            CardTips.SetToolTip(card, tip);

            // Reading-progress badge: shows where the user left this title.
            var progress = AppStore.GetProgress(book.MangaId);
            if (progress != null)
                card.SetProgress(progress.ChapterLabel);

            card.CardClicked += (s, e) => open(book);
            LoadCoverAsync(card, book);
            return card;
        }

        public static string Capitalize(string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return char.ToUpper(value[0]) + value.Substring(1);
        }

        public static async void LoadCoverAsync(MediaCard card, BookInfo book)
        {
            try
            {
                Trace($"start id={book.MangaId} title='{book.Title}' cover={(string.IsNullOrEmpty(book.CoverFileName) ? "none" : book.CoverFileName)}");
                var image = await MangaDexService.GetCoverAsync(book);
                Trace($"loaded id={book.MangaId} image={(image == null ? "NULL" : $"{image.Width}x{image.Height}")} disposed={card.IsDisposed} parent={(card.Parent == null ? "NULL" : card.Parent.GetType().Name)}");
                if (image == null || card.IsDisposed) { image?.Dispose(); return; }

                // Assign on the UI thread regardless of which thread the await
                // resumed on: stored-tab covers previously raced here and the
                // assignment could be lost when the continuation left the UI context.
                void Apply()
                {
                    try
                    {
                        if (card.IsDisposed)
                        {
                            image.Dispose();
                            Trace($"disposed-skip id={book.MangaId}");
                            return;
                        }

                        // Assign even while the card is momentarily parentless:
                        // a PictureBox keeps its Image once the card is attached,
                        // so transient reload churn can no longer drop a cover.
                        card.SetData(image, book.Title);
                        Trace($"assigned id={book.MangaId} parent={(card.Parent == null ? "orphan" : card.Parent.GetType().Name)}");
                    }
                    catch (Exception ex)
                    {
                        image.Dispose();
                        Trace($"assign-failed id={book.MangaId} :: {ex.GetType().Name}: {ex.Message}");
                    }
                }

                if (card.InvokeRequired) card.BeginInvoke(Apply);
                else Apply();
            }
            catch (Exception ex)
            {
                Trace($"outer-failed id={book.MangaId} :: {ex.GetType().Name}: {ex.Message}");
            }
        }

        /// <summary>Per-view rebuild trace used by the stored tabs.</summary>
        public static void TraceView(string line) => Trace(line);

        /// <summary>Appends a titled horizontal row of cards to a top-down feed panel.</summary>
        public static void AddSection(FlowLayoutPanel flow, string title, IReadOnlyList<BookInfo> books, Action<BookInfo> open)
        {
            if (books.Count == 0) return;

            int S(int v) => (int)Math.Round(v * flow.DeviceDpi / 96.0);

            // Header: small accent bar beside a semibold title, laid out horizontally.
            var header = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0, S(24), 0, S(4)),
                BackColor = flow.BackColor
            };

            var bar = new Panel
            {
                BackColor = Color.FromArgb(66, 135, 245),
                Size = new Size(4, S(24)),
                Margin = new Padding(0, S(4), S(10), 0)
            };

            var label = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(226, 232, 240),
                Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0)
            };

            header.Controls.Add(bar);
            header.Controls.Add(label);

            var row = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(S(4), 0, 0, S(6)),
                BackColor = flow.BackColor
            };

            foreach (var book in books)
                row.Controls.Add(CreateCard(book, open));

            flow.Controls.Add(header);
            flow.Controls.Add(row);
        }

        // Tags that describe format, not content; they should not become sections.
        public static readonly string[] NonGenreTags =
        {
            "Web Comic", "Long Strip", "Full Color", "Official Colored", "Adaptation",
            "Award Winning", "User Created", "Anthology", "Oneshot", "4-Koma"
        };

        /// <summary>
        /// Appends one section per genre, sorted alphabetically. Sections are filled from the
        /// books already loaded, topped up from MangaDex genre queries when possible.
        /// </summary>
        public static async Task AddGenreSectionsAsync(FlowLayoutPanel flow, IReadOnlyList<BookInfo> pool, Action<BookInfo> open)
        {
            var books = pool.DistinctBy(b => b.MangaId).ToList();
            if (books.Count == 0) return;

            var genres = books
                .SelectMany(b => b.Genres)
                .Where(g => !NonGenreTags.Contains(g, StringComparer.OrdinalIgnoreCase))
                .GroupBy(g => g, StringComparer.OrdinalIgnoreCase)
                .Where(g => g.Count() >= 2)
                .Select(g => g.Key)
                .OrderBy(g => g, StringComparer.OrdinalIgnoreCase)
                .Take(4)
                .ToList();

            var tagMap = await MangaDexService.GetGenresAsync();

            foreach (var genre in genres)
            {
                var sectionBooks = books
                    .Where(b => b.Genres.Contains(genre, StringComparer.OrdinalIgnoreCase))
                    .ToList();

                if (sectionBooks.Count < 4 && tagMap.TryGetValue(genre, out var tagId))
                {
                    try
                    {
                        var fetched = await MangaDexService.GetByGenreAsync(tagId, 10);
                        sectionBooks = sectionBooks.Concat(fetched)
                            .DistinctBy(b => b.MangaId)
                            .ToList();
                    }
                    catch
                    {
                        // Genre top-up is optional.
                    }
                }

                sectionBooks = sectionBooks
                    .OrderBy(b => b.Title, StringComparer.OrdinalIgnoreCase)
                    .Take(8)
                    .ToList();

                if (sectionBooks.Count > 0)
                    AddSection(flow, genre, sectionBooks, open);
            }
        }

        /// <summary>
        /// Sorts entries so titles cluster under their primary genre, then by title.
        /// Used by the bookmarks, favorites and collection entry grids.
        /// </summary>
        public static List<BookInfo> SortByGenre(IEnumerable<BookInfo> books)
        {
            static string PrimaryGenre(BookInfo book)
            {
                var meaningful = book.Genres.FirstOrDefault(
                    g => !NonGenreTags.Contains(g, StringComparer.OrdinalIgnoreCase));
                return meaningful ?? book.Genres.FirstOrDefault() ?? "\uFFFF";
            }

            return books
                .OrderBy(PrimaryGenre, StringComparer.OrdinalIgnoreCase)
                .ThenBy(b => b.Title, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
}
