namespace Hachimi.Forms
{
    public partial class DeleteCollectionDialog : Form
    {
        public DeleteCollectionDialog()
        {
            InitializeComponent();

            RoundControl(buttonDelete, 8);
            RoundControl(buttonCancel, 8);

            buttonDelete.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            buttonCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
                else if (e.KeyCode == Keys.Enter) { DialogResult = DialogResult.OK; Close(); }
            };
        }

        // Rounds the corners of a control
        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        private void DeleteCollectionDialog_Load(object sender, EventArgs e)
        {
        }
    }
}
