using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class CreateCollection : Form
    {
        /// <summary>Set when the user confirms creation; null otherwise.</summary>
        public CollectionItem? Created { get; private set; }

        private readonly CheckBox _smart = new()
        {
            Text = "Smart collection",
            ForeColor = SystemColors.ControlLight,
            Font = new Font("Segoe UI", 10F),
            AutoSize = true,
            TabStop = false
        };

        private readonly ComboBox _genre = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _status = new() { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Label _rule = new()
        {
            Text = "Genre / status rule:",
            ForeColor = SystemColors.ControlLight,
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            TabStop = false
        };

        public CreateCollection()
        {
            InitializeComponent();

            RoundControl(buttonCreate, 8);
            RoundControl(buttonCancel, 8);
            RoundControl(buttonClose, 16);

            buttonCreate.Click += (s, e) => Create();
            buttonCancel.Click += (s, e) => CancelDialog();
            buttonClose.Click += (s, e) => CancelDialog();

            // KeyPreview is on in the designer: Esc closes the dialog.
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) CancelDialog();
                else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Create(); }
            };

            // Smart-collection rule controls below the description field.
            _status.Items.AddRange(new object[] { "Any", "Ongoing", "Completed", "Hiatus", "Cancelled" });
            _status.SelectedIndex = 0;
            _status.SetBounds(330, 312, 114, 26);
            _status.BackColor = Color.FromArgb(20, 38, 64);
            _status.ForeColor = SystemColors.Window;

            _genre.SetBounds(190, 312, 136, 26);
            _genre.BackColor = Color.FromArgb(20, 38, 64);
            _genre.ForeColor = SystemColors.Window;
            _genre.Items.Add("Any");
            _genre.SelectedIndex = 0;

            _rule.SetBounds(37, 316, 160, 20);

            _smart.SetBounds(37, 292, 150, 22);
            _smart.CheckedChanged += (s, e) =>
            {
                bool on = _smart.Checked;
                _genre.Visible = on;
                _status.Visible = on;
                _rule.Visible = on;
            };

            Controls.AddRange(new Control[] { _smart, _rule, _genre, _status });
            _genre.Visible = _status.Visible = _rule.Visible = false;

            _ = PopulateGenresAsync();

            // The designer reuses a password-styled textbox as the name field.
            txtPassword.PasswordChar = '\0';
            txtPassword.PlaceholderText = "Collection name";
            textBox1.PlaceholderText = "What belongs in this collection?";
        }

        private void Create()
        {
            string name = txtPassword.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("Give the collection a name first.", "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }

            Created = AppStore.AddCollection(name, textBox1.Text);

            if (_smart.Checked)
            {
                string genre = _genre.SelectedItem as string ?? "Any";
                string status = _status.SelectedItem as string ?? "Any";
                AppStore.SetCollectionRule(Created, true, genre, status);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private async Task PopulateGenresAsync()
        {
            try
            {
                var tags = await MangaDexService.GetGenresAsync();
                var names = tags.Keys
                    .Where(g => !FeedUi.NonGenreTags.Contains(g, StringComparer.OrdinalIgnoreCase))
                    .OrderBy(g => g, StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (names.Count == 0) return;

                _genre.Items.Clear();
                _genre.Items.Add("Any");
                foreach (var name in names) _genre.Items.Add(name);
                _genre.SelectedIndex = _smart.Checked ? 1 : 0;
            }
            catch
            {
                // Genre rule stays "Any" when the tag list cannot load.
            }
        }

        private void CancelDialog()
        {
            Created = null;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        // Rounds the corners of a control
        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }
    }
}
