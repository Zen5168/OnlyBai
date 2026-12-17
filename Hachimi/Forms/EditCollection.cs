using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class EditCollection : Form
    {
        private string _collectionId = "";

        /// <summary>True when the user saved changes.</summary>
        public bool Saved { get; private set; }

        public EditCollection()
        {
            InitializeComponent();

            RoundControl(buttonDone, 8);
            RoundControl(buttonCancel, 8);
            RoundControl(buttonClose, 16);

            buttonDone.Click += (s, e) => Save();
            buttonCancel.Click += (s, e) => CancelDialog();
            buttonClose.Click += (s, e) => CancelDialog();

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) CancelDialog();
                else if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Save(); }
            };

            // The designer reuses password-styled textboxes as plain fields here.
            txtPassword.PasswordChar = '\0';
            txtPassword.PlaceholderText = "Collection name";
            textBox1.PlaceholderText = "What belongs in this collection?";
        }

        /// <summary>Pre-fills the dialog from an existing collection.</summary>
        public void SetData(CollectionItem collection)
        {
            _collectionId = collection.Id;
            txtPassword.Text = collection.Name;
            textBox1.Text = collection.Description;
        }

        private void Save()
        {
            string name = txtPassword.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("The collection needs a name.", "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPassword.Focus();
                return;
            }

            AppStore.UpdateCollection(_collectionId, name, textBox1.Text);
            Saved = true;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelDialog()
        {
            Saved = false;
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void EditCollection_Load(object sender, EventArgs e)
        {
        }
    }
}
