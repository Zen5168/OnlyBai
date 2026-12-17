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

        public Browse()
        {
            InitializeComponent();

            _bookDetail.Dock = DockStyle.Fill;
            _bookDetail.Visible = false;
            panelContent.Controls.Add(_bookDetail);
            _bookDetail.BringToFront();

            _bookDetail.BackRequested += (s, e) => ShowFeed();
            _bookDetail.AddRequested += (s, e) => OpenAddToCollectionMenu();

            // The designer never wired the sidebar buttons in this form.
            btnHome.Click += btnHome_Click;
            btnBrowse.Click += btnBrowse_Click;
            btnAdd.Click += btnAdd_Click;
            btnFavorite.Click += btnFavorite_Click;
            btnBookmarks.Click += btnBookmarks_Click;
            btnCollections.Click += btnCollections_Click;
            btnProfile.Click += btnProfile_Click;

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

            // Tall feeds must scroll their full preferred extent, not just the docked height.
            panelContent.AutoSizeMode = AutoSizeMode.GrowOnly;
            panelContent.AutoScroll = true;
            flowSections.AutoScroll = true;
            flowSections.WrapContents = false;
            flowSections.AutoSize = false;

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

            Load += async (s, e) => await LoadFeedAsync();

            text.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await RunSearchAsync();
                }
            };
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
                return;
            }

            FeedUi.AddSection(flowSections, "Popular right now", popular, OpenDetail);
            FeedUi.AddSection(flowSections, "Fresh additions", latest, OpenDetail);
            await FeedUi.AddGenreSectionsAsync(flowSections, popular.Concat(latest).ToList(), OpenDetail);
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

            try
            {
                var results = await MangaDexService.SearchAsync(query, 24);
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
            }
            finally
            {
                _searching = false;
            }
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
            text.Width = panelSearch.Width - 30;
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
