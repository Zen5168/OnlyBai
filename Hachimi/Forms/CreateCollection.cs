using Hachimi.Models;
using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class CreateCollection : Form
    {
        /// <summary>Set when the user confirms creation; null otherwise.</summary>
        public CollectionItem? Created { get; private set; }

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
            DialogResult = DialogResult.OK;
            Close();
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
