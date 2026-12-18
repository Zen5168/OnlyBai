using Hachimi.Models;
using Hachimi.Services;
using Hachimi.User_controls;

namespace Hachimi.Forms
{
    public partial class Home : Form
    {
        private enum ShellTab
        {
            Feed,
            Browse,
            Collections,
            Bookmarks,
            Favorites
        }

        private readonly CollectionsView _collectionsView = new();
        private readonly CollectionView _collectionView = new();
        private readonly BookmarksView _bookmarksView = new();
        private readonly FavoritesView _favoritesView = new();
        private readonly BookDetail _bookDetail = new();

        private readonly ToolTip _offlineTip = new();
        private readonly Label _offline = new()
        {
            Text = "Offline - showing saved titles",
            Dock = DockStyle.Right,
            Width = 210,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = Color.FromArgb(251, 146, 60),
            Font = new Font("Segoe UI", 9F, FontStyle.Italic),
            Visible = false
        };

        private FlowLayoutPanel _browseFlow = null!;
        private ShellTab _currentTab = ShellTab.Feed;
        private bool _browseLoaded = false;
        private bool _searching = false;

        public Home()
        {
            InitializeComponent();

            KeyPreview = true;
            KeyDown += Home_KeyDown;

            //Round the corners of controls
            RoundControl(text, 16);
            RoundControl(tableLayoutPanel1, 24);
            RoundControl(btnAdd, 32);
            RoundControl(btnProfile, 32);
            RoundControl(btnHome, 32);
            RoundControl(btnFavorite, 32);
            RoundControl(btnBookmarks, 32);
            RoundControl(btnCollections, 32);
            RoundControl(btnBrowse, 32);
            RoundControl(panelSearch, 16);

            panelTop.Controls.Add(_offline);
            _offline.BringToFront();
            _offline.Cursor = Cursors.Hand;
            _offline.Click += (s, e) => _ = RecheckOnlineAsync();

            //Center the search text box within the panel
            panelSearch.Click += (s, e) => text.Focus();
            panelSearch.Resize += (s, e) => CenterSearchText();

            // Highlight the search field while it holds focus.
            text.Enter += (s, e) => SetSearchFocus(true);
            text.Leave += (s, e) => SetSearchFocus(false);

            // The genre feed grows taller than the window: make sure the content
            // panel stops auto-shrinking and the flow panel scrolls its full extent.
            panelContent.AutoSizeMode = AutoSizeMode.GrowOnly;
            panelContent.AutoScroll = true;
            flowSections.AutoScroll = true;
            flowSections.WrapContents = false;
            flowSections.AutoSize = false;

            SetupTabs();
            SetupShellViews();
            SetupBookDetail();

            // The designer never wired these two buttons.
            btnBrowse.Click += btnBrowse_Click;

            Load += async (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
                // Let WebView2 solve Cloudflare before the first feed requests.
                await CloudflareSolver.EnsureClearedAsync();
                await LoadFeedAsync();
                _ = PrefetchWhenIdleAsync();
            };

            text.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await RunSearchAsync();
                }
            };

            if (Theme.IsLight)
                Theme.Apply(this);
        }

        // ---------- keyboard shortcuts ----------

        private void Home_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                e.SuppressKeyPress = true;
                text.Focus();
                return;
            }

            if (e.Control)
            {
                var tab = e.KeyCode switch
                {
                    Keys.D1 => ShellTab.Feed,
                    Keys.D2 => ShellTab.Browse,
                    Keys.D3 => ShellTab.Collections,
                    Keys.D4 => ShellTab.Bookmarks,
                    Keys.D5 => ShellTab.Favorites,
                    _ => (ShellTab?)null
                };
                if (tab != null)
                {
                    e.SuppressKeyPress = true;
                    ShowTab(tab.Value);
                    return;
                }
            }

            if (e.KeyCode == Keys.Escape && _bookDetail.Visible)
            {
                ShowTab(_currentTab);
            }
        }

        // ---------- shell construction ----------

        private void SetupTabs()
        {
            labelTab1.Text = "Home";
            labelTab2.Text = "Browse";
            labelTab3.Text = "Collections";
            labelTab4.Text = "Bookmarks";
            labelTab5.Text = "Favorites";

            // labelTab4 has no designer wiring; the others reuse their handlers.
            labelTab4.Click += labelTab4_Click;

            MoveUnderline(labelTab1);
        }

        private void SetupShellViews()
        {
            _browseFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = flowSections.BackColor,
                Padding = new Padding(30, 10, 10, 60)
            };

            foreach (var view in new Control[] { _browseFlow, _collectionsView, _collectionView, _bookmarksView, _favoritesView })
            {
                view.Dock = DockStyle.Fill;
                view.Visible = false;
                panelContent.Controls.Add(view);
            }

            _collectionsView.CreateRequested += (s, e) => OpenCreateCollection();
            _collectionsView.OpenCollectionRequested += OpenCollection;
            _collectionView.BackRequested += (s, e) => ShowTab(ShellTab.Collections);
            _collectionView.DeletedRequested += (s, e) => ShowTab(ShellTab.Collections);
            _collectionView.AddBooksRequested += (s, e) => OpenAddBookPicker();
            _collectionView.OpenBookRequested += OpenDetail;
            _bookmarksView.BrowseRequested += (s, e) => ShowTab(ShellTab.Browse);
            _bookmarksView.OpenBookRequested += OpenDetail;
            _favoritesView.BrowseRequested += (s, e) => ShowTab(ShellTab.Browse);
            _favoritesView.OpenBookRequested += OpenDetail;
        }

        private void SetupBookDetail()
        {
            _bookDetail.Dock = DockStyle.Fill;
            _bookDetail.Visible = false;
            panelContent.Controls.Add(_bookDetail);

            _bookDetail.BackRequested += (s, e) => ShowTab(_currentTab);
            _bookDetail.AddRequested += (s, e) => OpenAddToCollectionMenu();
        }

        // ---------- navigation ----------

        private void ShowTab(ShellTab tab)
        {
            _currentTab = tab;

            foreach (Control view in new Control[]
            {
                flowSections, _browseFlow, _collectionsView, _collectionView,
                _bookmarksView, _favoritesView, _bookDetail
            })
            {
                view.Visible = false;
            }

            Control target = tab switch
            {
                ShellTab.Feed => flowSections,
                ShellTab.Browse => _browseFlow,
                ShellTab.Collections => _collectionsView,
                ShellTab.Bookmarks => _bookmarksView,
                ShellTab.Favorites => _favoritesView,
                _ => flowSections
            };
            target.Visible = true;
            target.BringToFront();

            MoveUnderline(tab switch
            {
                ShellTab.Feed => labelTab1,
                ShellTab.Browse => labelTab2,
                ShellTab.Collections => labelTab3,
                ShellTab.Bookmarks => labelTab4,
                ShellTab.Favorites => labelTab5,
                _ => labelTab1
            });

            switch (tab)
            {
                case ShellTab.Browse:
                    if (!_browseLoaded) _ = LoadBrowseGridAsync();
                    break;
                case ShellTab.Collections:
                    _ = RefreshCollectionsAsync();
                    break;
                case ShellTab.Bookmarks:
                    _bookmarksView.Reload();
                    break;
                case ShellTab.Favorites:
                    _favoritesView.Reload();
                    break;
            }
        }

        private void MoveUnderline(Label tab)
        {
            // panelUnderline lives in panelTab; the labels live inside tableLayoutPanel3.
            panelUnderline.Left = tableLayoutPanel3.Left + tab.Left + tab.Padding.Left + 4;
            panelUnderline.Width = Math.Max(40, tab.Width - 16);
            panelUnderline.Top = tab.Bottom + 6;

            // The active tab reads bold so the selected section is obvious at a glance.
            foreach (var label in new[] { labelTab1, labelTab2, labelTab3, labelTab4, labelTab5 })
            {
                bool active = ReferenceEquals(label, tab);
                label.Font = new Font("Segoe UI", 16F, active ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void OpenDetail(BookInfo book)
        {
            AppStore.SaveBook(book);
            _bookDetail.SetData(book);
            foreach (Control view in new Control[]
            {
                flowSections, _browseFlow, _collectionsView, _collectionView,
                _bookmarksView, _favoritesView
            })
            {
                view.Visible = false;
            }
            _bookDetail.Visible = true;
            _bookDetail.BringToFront();
        }

        private void OpenCollection(CollectionItem collection)
        {
            _collectionView.SetData(collection);
            foreach (Control view in new Control[]
            {
                flowSections, _browseFlow, _collectionsView, _bookmarksView,
                _favoritesView, _bookDetail
            })
            {
                view.Visible = false;
            }
            _collectionView.Visible = true;
            _collectionView.BringToFront();
        }

        // ---------- data loading ----------

        private async Task LoadFeedAsync()
        {
            flowSections.Controls.Clear();
            flowSections.Controls.Add(new Label
            {
                Text = "Loading manga from MangaDex...",
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Margin = new Padding(0, 40, 0, 0)
            });

            AddContinueReadingSection();

            var popular = await MangaDexService.GetPopularAsync(10);
            var latest = await MangaDexService.GetLatestAsync(10);

            flowSections.Controls.Clear();

            if (popular.Count == 0 && latest.Count == 0)
            {
                flowSections.Controls.Add(new Label
                {
                    Text = "Could not reach MangaDex. Check your connection and reopen the app.",
                    ForeColor = Color.Silver,
                    Font = new Font("Segoe UI", 12),
                    AutoSize = true,
                    Margin = new Padding(0, 40, 0, 0)
                });
                UpdateOnlineIndicator();
                return;
            }

            FeedUi.AddSection(flowSections, "Popular right now", popular, OpenDetail);

            await AddTrendingSectionAsync();
            FeedUi.AddSection(flowSections, "Fresh additions", latest, OpenDetail);
            await FeedUi.AddGenreSectionsAsync(flowSections, popular.Concat(latest).ToList(), OpenDetail);
            await AddBecauseYouLikedSectionAsync();

            UpdateOnlineIndicator();
        }

        private void AddContinueReadingSection()
        {
            var resume = AppStore.RecentReadingIds(4)
                .Select(id => AppStore.GetBook(id))
                .Where(b => b != null)
                .Cast<BookInfo>()
                .ToList();

            if (resume.Count > 0)
                FeedUi.AddSection(flowSections, "Jump back in", resume, OpenDetail);
        }

        private async Task AddTrendingSectionAsync()
        {
            try
            {
                var pool = await MangaDexService.GetPopularAsync(20);
                if (pool.Count == 0) return;

                var ratings = await MangaDexService.GetRatingsAsync(pool.Select(b => b.MangaId));
                if (ratings.Count == 0) return;

                var trending = pool
                    .OrderByDescending(b => ratings.TryGetValue(b.MangaId, out var score) ? score : 0)
                    .Take(10)
                    .ToList();

                FeedUi.AddSection(flowSections, "Trending this week", trending, OpenDetail);
            }
            catch
            {
                // Trending is an optional ordering over the popular pool.
            }
        }

        private async Task AddBecauseYouLikedSectionAsync()
        {
            try
            {
                string? seedId = AppStore.Data.FavoriteIds.LastOrDefault();
                if (seedId == null) return;

                var seed = AppStore.GetBook(seedId);
                if (seed == null || seed.Genres.Count == 0) return;

                var tagMap = await MangaDexService.GetGenresAsync();
                string? genre = seed.Genres.FirstOrDefault(g =>
                    tagMap.ContainsKey(g) &&
                    !FeedUi.NonGenreTags.Contains(g, StringComparer.OrdinalIgnoreCase));
                if (genre == null) return;

                var candidates = await MangaDexService.GetByGenreAsync(tagMap[genre], 12);

                var alreadySaved = AppStore.Data.FavoriteIds
                    .Concat(AppStore.Data.BookmarkIds)
                    .Concat(AppStore.Data.Collections.SelectMany(c => c.BookIds))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                var picks = candidates
                    .Where(b => !alreadySaved.Contains(b.MangaId) && b.MangaId != seed.MangaId)
                    .Take(6)
                    .ToList();

                if (picks.Count > 0)
                    FeedUi.AddSection(flowSections, $"Because you liked {seed.Title}", picks, OpenDetail);
            }
            catch
            {
                // Recommendation row is best-effort.
            }
        }

        private async Task RefreshCollectionsAsync()
        {
            foreach (var collection in AppStore.Collections.Where(c => c.IsSmart))
                await SmartCollections.EnsureFreshAsync(collection);

            _collectionsView.Reload();
        }

        private async Task LoadBrowseGridAsync()
        {
            _browseLoaded = true;
            var popular = await MangaDexService.GetPopularAsync(24);
            _browseFlow.Controls.Clear();
            foreach (var book in popular)
                _browseFlow.Controls.Add(FeedUi.CreateCard(book, OpenDetail));
            UpdateOnlineIndicator();
        }

        private async Task RunSearchAsync()
        {
            if (_searching) return;

            string query = text.Text.Trim();
            if (query.Length == 0) return;

            _searching = true;
            ShowTab(ShellTab.Browse);
            _browseFlow.Controls.Clear();
            _browseFlow.Controls.Add(new Label
            {
                Text = "Searching...",
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            });

            try
            {
                var results = await MangaDexService.SearchAsync(query, 24);
                _browseFlow.Controls.Clear();
                if (results.Count == 0)
                {
                    _browseFlow.Controls.Add(new Label
                    {
                        Text = $"No results for \"{query}\".",
                        ForeColor = Color.Silver,
                        Font = new Font("Segoe UI", 12),
                        AutoSize = true
                    });
                }
                foreach (var book in results)
                    _browseFlow.Controls.Add(FeedUi.CreateCard(book, OpenDetail));
                UpdateOnlineIndicator();
            }
            finally
            {
                _searching = false;
            }
        }

        private async Task PrefetchWhenIdleAsync()
        {
            try
            {
                await Task.Delay(2500);
                await MangaDexService.PrefetchCoversAsync();
            }
            catch
            {
                // Prefetch is opportunistic.
            }
        }

        private void UpdateOnlineIndicator()
        {
            _offline.Visible = !MangaDexService.Online;
            string reason = string.IsNullOrEmpty(MangaDexService.LastBlockReason)
                ? "Tap here to re-check the MangaDex connection"
                : MangaDexService.LastBlockReason + " - tap here to re-check";
            _offlineTip.SetToolTip(_offline, reason);
        }

        private async Task RecheckOnlineAsync()
        {
            _offline.Text = "Checking MangaDex...";
            bool reachable = await MangaDexService.ProbeAsync();
            _offline.Text = reachable ? "" : "Offline - showing saved titles";
            _offline.Visible = !reachable;
            if (reachable) _offlineTip.SetToolTip(_offline, "");
        }

        // ---------- collections ----------

        private void OpenCreateCollection()
        {
            using var dialog = new CreateCollection();
            if (dialog.ShowDialog(this) == DialogResult.OK)
                _ = RefreshCollectionsAsync();
        }

        private void OpenAddBookPicker()
        {
            var collection = _collectionView.CurrentCollection;
            if (collection == null) return;

            using var dialog = new PickBookDialog(collection.Name);
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SelectedBook == null) return;

            AppStore.AddBookToCollection(collection.Id, dialog.SelectedBook);
            _collectionView.SetData(AppStore.Collections.First(c => c.Id == collection.Id));
        }

        private void OpenAddToCollectionMenu()
        {
            var book = _bookDetail.CurrentBook;
            if (book == null) return;

            var menu = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(20, 38, 64),
                ForeColor = SystemColors.Window,
                ShowImageMargin = false,
                Font = new Font("Segoe UI", 10F)
            };

            var header = new ToolStripMenuItem("Add to collection:") { Enabled = false };
            menu.Items.Add(header);

            foreach (var collection in AppStore.Collections)
            {
                var target = collection;
                menu.Items.Add(collection.Name + (collection.IsSmart ? "  (smart)" : ""), null, (s, e) =>
                {
                    if (AppStore.AddBookToCollection(target.Id, book))
                        Toast.Show(this, $"Added \"{book.Title}\" to {target.Name}");
                    else
                        Toast.Show(this, $"\"{book.Title}\" is already in {target.Name}");
                });
            }

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("New collection...", null, (s, e) =>
            {
                using var dialog = new CreateCollection();
                if (dialog.ShowDialog(this) == DialogResult.OK && dialog.Created != null)
                    AppStore.AddBookToCollection(dialog.Created.Id, book);
            });

            menu.Show(this, PointToClient(Cursor.Position));
        }

        // ---------- profile ----------

        private void ShowProfileMenu()
        {
            var menu = new ContextMenuStrip
            {
                BackColor = Color.FromArgb(20, 38, 64),
                ForeColor = SystemColors.Window,
                ShowImageMargin = false,
                Font = new Font("Segoe UI", 10F)
            };

            menu.Items.Add(new ToolStripMenuItem($"Signed in as {AppStore.CurrentUser?.Username ?? "guest"}")
            {
                Enabled = false
            });
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(Theme.IsLight ? "Switch to dark theme" : "Switch to light theme", null, (s, e) =>
            {
                AppStore.ThemeLight = !AppStore.ThemeLight;
                Theme.Apply(this);
            });
            menu.Items.Add("Export library...", null, (s, e) => ExportLibrary());
            menu.Items.Add("Import library...", null, (s, e) => ImportLibrary());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Log out", null, (s, e) =>
            {
                AppStore.ClearSession();
                AppFlow.LogOut(this);
            });

            menu.Show(btnProfile, new Point(0, btnProfile.Height));
        }

        private void ExportLibrary()
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Export Hachimi library",
                Filter = "Hachimi library (*.json)|*.json",
                FileName = "hachimi-library.json"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                AppStore.Export(dialog.FileName);
                Toast.Show(this, "Library exported");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export failed: " + ex.Message, "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ImportLibrary()
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Import Hachimi library",
                Filter = "Hachimi library (*.json)|*.json|All files (*.*)|*.*"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var counts = AppStore.Import(dialog.FileName);
                Toast.Show(this, $"Imported {counts.collections} collections and {counts.books} titles");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Import failed: " + ex.Message, "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ---------- layout helpers ----------

        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void CenterSearchText()
        {
            text.Left = 15;
            text.Width = panelSearch.Width - 30;
            text.Top = (panelSearch.Height - text.Height) / 2;
        }

        private void AlignTopBar()
        {
            int mid = panelTop.Height / 2;
            picLogo.Top = mid - picLogo.Height / 2;
            labelAppName.Top = mid - labelAppName.Height / 2;
            panelSearch.Top = mid - panelSearch.Height / 2;
            btnProfile.Top = mid - btnProfile.Height / 2;
        }

        private void CenterSearch()
        {
            panelSearch.Left = (panelTop.Width - panelSearch.Width) / 2;
            panelSearch.Top = (panelTop.Height - panelSearch.Height) / 2;
        }

        private void SetSearchFocus(bool focused)
        {
            Color back = focused ? Color.FromArgb(24, 45, 80) : Color.FromArgb(18, 35, 63);
            panelSearch.BackColor = back;
            text.BackColor = back;
        }

        // ---------- designer-wired handlers ----------

        private void Home_Load(object sender, EventArgs e)
        {
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void flowSections_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelUnderline_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void panelSearch_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelTop_Paint_2(object sender, PaintEventArgs e)
        {
        }

        private void labelTab1_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Feed);
        }

        private void labelTab2_Click_1(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Browse);
        }

        private void labelTab3_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Collections);
        }

        private void labelTab4_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Bookmarks);
        }

        private void labelTab5_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Favorites);
        }

        private void labelAppName_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Feed);
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Feed);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Feed);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Browse);
        }

        private void btnCollections_Click_1(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Collections);
        }

        private void btnBookmarks_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Bookmarks);
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            ShowTab(ShellTab.Favorites);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            OpenCreateCollection();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            _ = RunSearchAsync();
        }

        private void btnProfile_Click_1(object sender, EventArgs e)
        {
            ShowProfileMenu();
        }
    }
}
