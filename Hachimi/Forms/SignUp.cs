using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class SignUp : Form
    {
        private bool _isSwitching = false;
        private bool _openingShell = false;
        private readonly Size _targetSize;

        public Size TargetSize => _targetSize;

        public SignUp()
        {
            InitializeComponent();

            _targetSize = this.Size;

            // The designer opens this form maximized; card forms look better centered.
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MinimizeBox = true;
            this.MaximizeBox = true;

            RoundControl(buttonSignUp, 8);
            CenterInnerControls(16);
            CenterCard();
            RoundControl(panel1, 8);

            this.Shown += (s, e) => this.ActiveControl = null;

            this.Resize += (s, e) =>
            {
                CenterCard();
                RoundControl(panel1, 8);
            };

            // Sign-up uses an email identity; legacy usernames still log in.
            txtUsername.PlaceholderText = "Email";

            // Enter submits from any field.
            txtUsername.KeyDown += SubmitOnEnter;
            txtPassword.KeyDown += SubmitOnEnter;
            textConfirmPassword.KeyDown += SubmitOnEnter;
        }

        private void SubmitOnEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TrySignUp();
            }
        }

        private void TrySignUp()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = textConfirmPassword.Text;

            if (!CloudAccounts.LooksLikeEmail(username))
            {
                MessageBox.Show("Please sign up with an email address (your Gmail works).", "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsername.Focus();
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("The two passwords do not match.", "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                textConfirmPassword.Focus();
                return;
            }

            if (!AppStore.TrySignUp(username, password, out string error))
            {
                MessageBox.Show(error, "Sign up failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Sign the new account in right away.
            AppStore.TryLogIn(username, password, out _);
            OpenMainShell();
        }

        private void OpenMainShell()
        {
            if (_openingShell) return;
            _openingShell = true;

            var home = new Home();
            home.FormClosed += (s, args) =>
            {
                if (!IsDisposed) Close();
            };

            this.Hide();
            home.Show();
        }

        private void linkSwitchMode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_isSwitching) return;
            _isSwitching = true;

            LogIn loginForm = new LogIn();
            loginForm.StartPosition = FormStartPosition.Manual;
            loginForm.FormBorderStyle = this.FormBorderStyle;
            loginForm.MinimizeBox = this.MinimizeBox;
            loginForm.MaximizeBox = this.MaximizeBox;

            if (this.WindowState == FormWindowState.Maximized)
            {
                loginForm.WindowState = FormWindowState.Maximized;
            }
            else
            {
                loginForm.WindowState = FormWindowState.Normal;
                loginForm.Size = loginForm.TargetSize;
                loginForm.Location = GetAdjustedLocation(loginForm.TargetSize);
            }

            loginForm.FormClosed += (s, args) =>
            {
                if (!_openingShell && !this.IsDisposed)
                {
                    this.Close();
                }
            };

            this.Hide();
            loginForm.Show();
            _isSwitching = false;
        }

        private Point GetAdjustedLocation(Size nextSize)
        {
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;
            int newX = this.Left + (this.Width - nextSize.Width) / 2;
            int newY = this.Top + (this.Height - nextSize.Height) / 2;

            newX = Math.Max(workingArea.Left, Math.Min(newX, workingArea.Right - nextSize.Width));
            newY = Math.Max(workingArea.Top, Math.Min(newY, workingArea.Bottom - nextSize.Height));

            return new Point(newX, newY);
        }

        // Centers the panel in the middle of the form
        private void CenterCard()
        {
            if (panel1.Width <= 0 || panel1.Height <= 0) return;

            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            pictureBox1.Left = (panel1.Width - pictureBox1.Width) / 2;
            label1.Left = (panel1.Width - label1.Width) / 2;
            txtUsername.Left = (panel1.Width - txtUsername.Width) / 2;
            txtPassword.Left = (panel1.Width - txtPassword.Width) / 2;
            textConfirmPassword.Left = (panel1.Width - textConfirmPassword.Width) / 2;
            lineUsername.Left = (panel1.Width - lineUsername.Width) / 2;
            lineConfirm.Left = (panel1.Width - lineConfirm.Width) / 2;
            buttonSignUp.Left = (panel1.Width - buttonSignUp.Width) / 2;
            linkSwitchMode.Left = (panel1.Width - linkSwitchMode.Width) / 2;
        }

        // Rounds the corners of a control
        private void RoundControl(Control control, int radius)
        {
            UiHelper.Round(control, radius);
        }

        // Shifts the inner controls of a panel vertically once on startup
        private void CenterInnerControls(int offsetY = 16)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                ctrl.Top += offsetY;
            }
        }

        private void panel1_Click(object sender, EventArgs e)
        {
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TrySignUp();
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
        }

        private void textConfirmPassword_TextChanged(object sender, EventArgs e)
        {
        }

        private void textConfirmPassword_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void textConfirmPassword_TextChanged_2(object sender, EventArgs e)
        {
        }
    }
}
