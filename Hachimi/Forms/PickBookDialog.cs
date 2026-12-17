using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    /// <summary>
    /// Code-built modal dialog used when adding a manga to a collection:
    /// type a title, search MangaDex, pick a result.
    /// </summary>
    public class PickBookDialog : Form
    {
        private class BookListItem
        {
            public required BookInfo Book { get; init; }
            public override string ToString() => Book.Title;
        }

        private readonly TextBox _query = new();
        private readonly Button _search = new();
        private readonly ListBox _results = new();
        private readonly Button _ok = new();
        private readonly Button _cancel = new();
        private readonly Label _status = new();

        public BookInfo? SelectedBook { get; private set; }

        public PickBookDialog(string collectionName)
        {
            Text = "Add to " + collectionName;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 520);
            BackColor = Color.FromArgb(20, 38, 64);
            ForeColor = SystemColors.Window;

            _query.SetBounds(16, 16, 430, 30);
            _query.BackColor = Color.FromArgb(11, 23, 48);
            _query.ForeColor = Color.White;
            _query.BorderStyle = BorderStyle.FixedSingle;
            _query.Font = new Font("Segoe UI", 11F);
            _query.PlaceholderText = "Search a manga title...";
            Controls.Add(_query);

            _search.SetBounds(456, 14, 88, 34);
            StyleButton(_search, "Search");
            Controls.Add(_search);

            _status.SetBounds(16, 56, 520, 24);
            _status.ForeColor = Color.Silver;
            _status.Font = new Font("Segoe UI", 9F);
            _status.Text = "Type a title and press Search.";
            Controls.Add(_status);

            _results.SetBounds(16, 84, 528, 360);
            _results.BackColor = Color.FromArgb(11, 23, 48);
            _results.ForeColor = Color.White;
            _results.BorderStyle = BorderStyle.FixedSingle;
            _results.Font = new Font("Segoe UI", 11F);
            _results.HorizontalScrollbar = true;
            _results.SelectedIndexChanged += (s, e) => _ok.Enabled = _results.SelectedItem != null;
            Controls.Add(_results);

            _cancel.SetBounds(340, 460, 96, 38);
            StyleButton(_cancel, "Cancel");
            _cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(_cancel);

            _ok.SetBounds(448, 460, 96, 38);
            StyleButton(_ok, "Add");
            _ok.Enabled = false;
            Controls.Add(_ok);

            AcceptButton = _search;
            CancelButton = _cancel;

            _search.Click += (s, e) => { AcceptButton = _ok; _ = RunSearchAsync(); };
            _query.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    AcceptButton = _ok;
                    await RunSearchAsync();
                }
            };
            _results.DoubleClick += (s, e) =>
            {
                if (_results.SelectedItem is BookListItem item)
                {
                    SelectedBook = item.Book;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            _ok.Click += (s, e) =>
            {
                if (_results.SelectedItem is BookListItem item)
                {
                    SelectedBook = item.Book;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
        }

        private static void StyleButton(Button button, string text)
        {
            button.Text = text;
            button.BackColor = Color.FromArgb(66, 135, 245);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.ForeColor = SystemColors.ControlLightLight;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
        }

        private async Task RunSearchAsync()
        {
            string query = _query.Text.Trim();
            if (query.Length == 0) return;

            _status.Text = "Searching...";
            _results.Items.Clear();
            _ok.Enabled = false;

            var books = await MangaDexService.SearchAsync(query, 20);
            foreach (var book in books)
                _results.Items.Add(new BookListItem { Book = book });

            _status.Text = books.Count == 0
                ? "No results. Try a different spelling."
                : $"{books.Count} results found.";
        }
    }
}
