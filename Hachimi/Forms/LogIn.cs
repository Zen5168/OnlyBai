using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class LogIn : Form
    {
        private bool _isSwitching = false;
        private bool _openingShell = false;
        private readonly Size _targetSize;

        public Size TargetSize => _targetSize;

        public LogIn()
        {
            InitializeComponent();

            _targetSize = this.Size;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MinimizeBox = true;
            this.MaximizeBox = true;

            RoundControl(buttonLogIn, 8);
            CenterInnerControls(16);
            CenterCard();
            RoundControl(panel1, 8);

            this.Shown += (s, e) => this.ActiveControl = null;

            this.Resize += (s, e) =>
            {
                CenterCard();
                RoundControl(panel1, 8);
            };

            // Email/Gmail is the identity; legacy usernames still resolve locally.
            txtUsername.PlaceholderText = "Email";

            // Pressing Enter in either field submits the form.
            txtUsername.KeyDown += SubmitOnEnter;
            txtPassword.KeyDown += SubmitOnEnter;

            // Remember-me toggle lives just below the switch link.
            _remember.Location = new Point(46, linkSwitchMode.Top - 26);
            panel1.Controls.Add(_remember);

            // Forgot-password entry sits beside the remember toggle.
            _forgot.Location = new Point(240, linkSwitchMode.Top - 24);
            panel1.Controls.Add(_forgot);
            _forgot.LinkClicked += (s, e) =>
            {
                using var dialog = new ForgotPasswordDialog();
                dialog.ShowDialog(this);
            };
        }

        private void SubmitOnEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TryLogIn();
            }
        }

        private void TryLogIn()
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter your email and password.", "Hachimi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!AppStore.TryLogIn(username, password, out string error))
            {
                MessageBox.Show(error, "Log in failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.SelectAll();
                txtPassword.Focus();
                return;
            }

            AppStore.SetSession(username, _remember.Checked);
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

        private readonly CheckBox _remember = new()
        {
            Text = "Remember me on this device",
            ForeColor = Color.FromArgb(148, 163, 184),
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            TabStop = false
        };

        private readonly LinkLabel _forgot = new()
        {
            Text = "Forgot password?",
            LinkColor = Color.FromArgb(59, 130, 246),
            ActiveLinkColor = Color.FromArgb(147, 197, 253),
            LinkBehavior = LinkBehavior.HoverUnderline,
            Font = new Font("Segoe UI", 9F),
            AutoSize = true,
            TabStop = false
        };

        private void linkSwitchMode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (_isSwitching) return;
            _isSwitching = true;

            SignUp signUpForm = new SignUp();
            signUpForm.StartPosition = FormStartPosition.Manual;
            signUpForm.FormBorderStyle = this.FormBorderStyle;
            signUpForm.MinimizeBox = this.MinimizeBox;
            signUpForm.MaximizeBox = this.MaximizeBox;

            if (this.WindowState == FormWindowState.Maximized)
            {
                signUpForm.WindowState = FormWindowState.Maximized;
            }
            else
            {
                signUpForm.WindowState = FormWindowState.Normal;
                signUpForm.Size = signUpForm.TargetSize;
                signUpForm.Location = GetAdjustedLocation(signUpForm.TargetSize);
            }

            signUpForm.FormClosed += (s, args) =>
            {
                if (!_openingShell && !this.IsDisposed)
                {
                    this.Close();
                }
            };

            this.Hide();
            signUpForm.Show();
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
            lineUsername.Left = (panel1.Width - lineUsername.Width) / 2;
            buttonLogIn.Left = (panel1.Width - buttonLogIn.Width) / 2;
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

        private void LogIn_Load(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Click(object sender, EventArgs e)
        {
        }

        private void lineConfirm_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lineUsername_Paint(object sender, PaintEventArgs e)
        {
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
        }

        private void buttonLogIn_Click(object sender, EventArgs e)
        {
            TryLogIn();
        }
    }
}
