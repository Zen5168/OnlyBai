using Hachimi.Models;
using Hachimi.Services;
using Hachimi.User_controls;

namespace Hachimi.Forms
{
    public partial class Browse : Form
    {
        private readonly BookDetail _bookDetail = new();
        private bool _searching = false;
        private int _refreshStep = 0;
        private readonly ToolTip _tips = new();
        private Dictionary<string, string> _tagMap = new(StringComparer.OrdinalIgnoreCase);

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

        private readonly ComboBox _statusFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _genreFilter = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button _surprise = new()
        {
            Text = "Surprise me",
            BackColor = Color.FromArgb(18, 35, 63),
            FlatStyle = FlatStyle.Flat,
            ForeColor = SystemColors.ControlLightLight,
            Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
            AutoSize = true,
            TabStop = false
        };

        public Browse()
        {
            InitializeComponent();

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.F)
                {
                    e.SuppressKeyPress = true;
                    text.Focus();
                }
                else if (e.KeyCode == Keys.Escape && _bookDetail.Visible)
                {
                    ShowFeed();
                }
            };

            _bookDetail.Dock = DockStyle.Fill;
            _bookDetail.Visible = false;
            panelContent.Controls.Add(_bookDetail);
            _bookDetail.BringToFront();

            _bookDetail.BackRequested += (s, e) => ShowFeed();
            _bookDetail.AddRequested += (s, e) => OpenAddToCollectionMenu();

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
            panelSearch.Resize += (s, e) =>
            {
                CenterSearchText();
                PositionFilterControls();
            };

            // Tall feeds must scroll their full preferred extent, not just the docked height.
            panelContent.AutoSizeMode = AutoSizeMode.GrowOnly;
            panelContent.AutoScroll = true;
            flowSections.AutoScroll = true;
            flowSections.WrapContents = false;
            flowSections.AutoSize = false;

            // Search filters: status + genre, applied to every search run.
            _statusFilter.Items.AddRange(new object[] { "Any status", "Ongoing", "Completed", "Hiatus", "Cancelled" });
            _statusFilter.SelectedIndex = 0;
            _statusFilter.BackColor = Color.FromArgb(18, 35, 63);
            _statusFilter.ForeColor = SystemColors.Window;
            _statusFilter.Width = 120;

            _genreFilter.Items.Add("Any genre");
            _genreFilter.SelectedIndex = 0;
            _genreFilter.BackColor = Color.FromArgb(18, 35, 63);
            _genreFilter.ForeColor = SystemColors.Window;
            _genreFilter.Width = 150;

            panelSearch.Controls.Add(_statusFilter);
            panelSearch.Controls.Add(_genreFilter);
            PositionFilterControls();

            _surprise.Click += async (s, e) => await SurpriseMeAsync();
            panelTop.Controls.Add(_surprise);
            _tips.SetToolTip(_surprise, "Open a random title");

            panelTop.Controls.Add(_offline);
            _offline.BringToFront();
            _offline.Cursor = Cursors.Hand;
            _offline.Click += async (s, e) =>
            {
                _offline.Text = "Checking MangaDex...";
                bool reachable = await MangaDexService.ProbeAsync();
                _offline.Text = reachable ? "" : "Offline - showing saved titles";
                _offline.Visible = !reachable;
            };

            // The search-icon button doubles as the refresh trigger for the whole feed.
            btnSearch.Enabled = true;
            _tips.SetToolTip(btnSearch, "Refresh contents");
            btnSearch.Click += (s, e) => _ = RefreshFeedAsync();

            // Highlight the search field while it holds focus.
            text.Enter += (s, e) => SetSearchFocus(true);
            text.Leave += (s, e) => SetSearchFocus(false);

            //Align the top bar elements
            Load += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };

            panelTop.Resize += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };

            Load += async (s, e) =>
            {
                await CloudflareSolver.EnsureClearedAsync();
                await LoadFeedAsync();
                await PopulateGenreFilterAsync();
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

        private void PositionFilterControls()
        {
            _statusFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _genreFilter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _statusFilter.Location = new Point(panelSearch.Width - _statusFilter.Width - 6, 8);
            _genreFilter.Location = new Point(_statusFilter.Left - _genreFilter.Width - 8, 8);
            _surprise.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            _surprise.Location = new Point(panelTop.Width - 210, (panelTop.Height - _surprise.Height) / 2);
        }

        private async Task PopulateGenreFilterAsync()
        {
            try
            {
                var tags = await MangaDexService.GetGenresAsync();
                _tagMap = tags;

                var names = tags.Keys
                    .Where(g => !FeedUi.NonGenreTags.Contains(g, StringComparer.OrdinalIgnoreCase))
                    .OrderBy(g => g, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var name in names)
                    _genreFilter.Items.Add(name);
            }
            catch
            {
                // Genre filter stays at "Any genre" when tags cannot load.
            }
        }

        private async Task SurpriseMeAsync()
        {
            ShowFeed();
            flowSections.Controls.Clear();
            flowSections.Controls.Add(new Label
            {
                Text = "Rolling the dice...",
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Margin = new Padding(0, 40, 0, 0)
            });

            int dice = Random.Shared.Next(40) * 10;
            var pool = await MangaDexService.GetLatestAsync(20, dice);
            if (pool.Count == 0)
            {
                UpdateOnlineIndicator();
                return;
            }

            var pick = pool[Random.Shared.Next(pool.Count)];
            OpenDetail(pick);
        }

        private void ShowFeed()
        {
            _bookDetail.Visible = false;
            _bookDetail.SendToBack();
            flowSections.Visible = true;
        }

        private void OpenDetail(BookInfo book)
        {
            AppStore.SaveBook(book);
            flowSections.Visible = false;
            _bookDetail.SetData(book);
            _bookDetail.Visible = true;
            _bookDetail.BringToFront();
        }

        private async Task LoadFeedAsync()
        {
            await LoadFeedAsync(0);
        }

        /// <summary>
        /// Rebuilds the whole feed from a rotated slice of MangaDex content so every
        /// refresh shows a different set of titles and genre sections.
        /// </summary>
        private async Task RefreshFeedAsync()
        {
            _refreshStep++;
            ShowFeed();
            await LoadFeedAsync(_refreshStep);
        }

        private async Task LoadFeedAsync(int step)
        {
            int offset = step * 10;

            flowSections.Controls.Clear();
            flowSections.Controls.Add(new Label
            {
                Text = "Loading manga from MangaDex...",
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Margin = new Padding(0, 40, 0, 0)
            });

            var popular = await MangaDexService.GetPopularAsync(10, offset);
            var latest = await MangaDexService.GetLatestAsync(10, offset);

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
            FeedUi.AddSection(flowSections, "Fresh additions", latest, OpenDetail);
            await FeedUi.AddGenreSectionsAsync(flowSections, popular.Concat(latest).ToList(), OpenDetail);

            UpdateOnlineIndicator();
        }

        private async Task RunSearchAsync()
        {
            if (_searching) return;

            string query = text.Text.Trim();
            if (query.Length == 0) return;

            _searching = true;
            ShowFeed();
            flowSections.Controls.Clear();
            flowSections.Controls.Add(new Label
            {
                Text = "Searching...",
                ForeColor = Color.Silver,
                Font = new Font("Segoe UI", 12),
                AutoSize = true
            });

            string status = SelectedStatus();
            string? tagId = SelectedTagId();

            try
            {
                var results = await MangaDexService.SearchAsync(query, 24, status, tagId);
                flowSections.Controls.Clear();
                if (results.Count == 0)
                {
                    flowSections.Controls.Add(new Label
                    {
                        Text = $"No results for \"{query}\".",
                        ForeColor = Color.Silver,
                        Font = new Font("Segoe UI", 12),
                        AutoSize = true
                    });
                }
                FeedUi.AddSection(flowSections, $"Results for \"{query}\"", results, OpenDetail);
                UpdateOnlineIndicator();
            }
            finally
            {
                _searching = false;
            }
        }

        private string SelectedStatus()
        {
            string choice = _statusFilter.SelectedItem as string ?? "Any status";
            return choice == "Any status" ? "Any" : choice;
        }

        private string? SelectedTagId()
        {
            string? genre = _genreFilter.SelectedItem as string;
            if (string.IsNullOrEmpty(genre) || genre == "Any genre") return null;

            return _tagMap.TryGetValue(genre, out var id) ? id : null;
        }

        private void UpdateOnlineIndicator()
        {
            _offline.Visible = !MangaDexService.Online;
            string reason = string.IsNullOrEmpty(MangaDexService.LastBlockReason)
                ? "Tap here to re-check the MangaDex connection"
                : MangaDexService.LastBlockReason + " - tap here to re-check";
            _tips.SetToolTip(_offline, reason);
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

            menu.Items.Add(new ToolStripMenuItem("Add to collection:") { Enabled = false });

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

        private void OpenShell()
        {
            var home = new Home();
            home.FormClosed += (s, args) =>
            {
                if (!IsDisposed) Close();
            };
            Hide();
            home.Show();
        }

        //Rounds the corners of a control
        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        //Centers the search text box within the panel
        private void CenterSearchText()
        {
            text.Left = 15;
            // Leave room for the two filter combos docked to the right edge.
            text.Width = panelSearch.Width - 30 - 290;
            text.Top = (panelSearch.Height - text.Height) / 2;
        }

        //Aligns the top bar elements vertically
        private void AlignTopBar()
        {
            int mid = panelTop.Height / 2;
            picLogo.Top = mid - picLogo.Height / 2;
            labelAppName.Top = mid - labelAppName.Height / 2;
            panelSearch.Top = mid - panelSearch.Height / 2;
            btnProfile.Top = mid - btnProfile.Height / 2;
            PositionFilterControls();
        }

        //Centers the search panel within the top bar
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

        private void text_TextChanged(object sender, EventArgs e)
        {
        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Browse_Load(object sender, EventArgs e)
        {
        }

        private void labelAppName_Click(object sender, EventArgs e)
        {
            OpenShell();
        }

        private void flowSections_Paint(object sender, PaintEventArgs e)
        {
        }

        // Sidebar navigation: everything except Browse lives in the Home shell.
        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenShell();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            _ = RefreshFeedAsync();
        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {
            OpenShell();
        }

        private void btnBookmarks_Click(object sender, EventArgs e)
        {
            OpenShell();
        }

        private void btnCollections_Click(object sender, EventArgs e)
        {
            OpenShell();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var dialog = new CreateCollection();
            dialog.ShowDialog(this);
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            OpenShell();
        }
    }
}
