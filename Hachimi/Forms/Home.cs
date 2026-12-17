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

        private FlowLayoutPanel _browseFlow = null!;
        private ShellTab _currentTab = ShellTab.Feed;
        private bool _browseLoaded = false;
        private bool _searching = false;

        public Home()
        {
            InitializeComponent();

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

            //Center the search text box within the panel
            panelSearch.Click += (s, e) => text.Focus();
            panelSearch.Resize += (s, e) => CenterSearchText();

            // The genre feed grows taller than the window: make sure the content
            // panel stops auto-shrinking and the flow panel scrolls its full extent.
            panelContent.AutoSizeMode = AutoSizeMode.GrowOnly;
            panelContent.AutoScroll = true;
            flowSections.AutoScroll = true;
            flowSections.WrapContents = false;
            flowSections.AutoSize = false;

            // Highlight the search field while it holds focus.
            text.Enter += (s, e) => SetSearchFocus(true);
            text.Leave += (s, e) => SetSearchFocus(false);

            //Align the top bar elements
            panelTop.Resize += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };

            SetupTabs();
            SetupShellViews();
            SetupBookDetail();

            // The designer never wired these two buttons.
            btnBrowse.Click += btnBrowse_Click;

            Load += async (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
                await LoadFeedAsync();
            };

            text.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await RunSearchAsync();
                }
            };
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
                    _collectionsView.Reload();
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
                return;
            }

            FeedUi.AddSection(flowSections, "Popular right now", popular, OpenDetail);
            FeedUi.AddSection(flowSections, "Fresh additions", latest, OpenDetail);
            await FeedUi.AddGenreSectionsAsync(flowSections, popular.Concat(latest).ToList(), OpenDetail);
        }

        private async Task LoadBrowseGridAsync()
        {
            _browseLoaded = true;
            var popular = await MangaDexService.GetPopularAsync(24);
            _browseFlow.Controls.Clear();
            foreach (var book in popular)
                _browseFlow.Controls.Add(FeedUi.CreateCard(book, OpenDetail));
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
            }
            finally
            {
                _searching = false;
            }
        }

        // ---------- collections ----------

        private void OpenCreateCollection()
        {
            using var dialog = new CreateCollection();
            if (dialog.ShowDialog(this) == DialogResult.OK)
                ShowTab(ShellTab.Collections);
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
                menu.Items.Add(collection.Name, null, (s, e) =>
                {
                    if (AppStore.AddBookToCollection(target.Id, book))
                        MessageBox.Show($"Added \"{book.Title}\" to {target.Name}.", "Hachimi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show($"\"{book.Title}\" is already in {target.Name}.", "Hachimi",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            menu.Items.Add("Log out", null, (s, e) => Close());

            menu.Show(btnProfile, new Point(0, btnProfile.Height));
        }

        // ---------- layout helpers (unchanged behaviour) ----------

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
