using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;
using Hachimi.Services;

namespace Hachimi.Forms
{
    public partial class SignUp : Form
    {
        private bool _isSwitching = false;
        private readonly Size _targetSize;

        public Size TargetSize => _targetSize;

        public SignUp()
        {
            InitializeComponent();

            _targetSize = this.Size;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Normal;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MinimizeBox = true;
            this.MaximizeBox = true;
            this.AcceptButton = buttonSignUp;
            txtUsername.MaxLength = 20;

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
                if (!this.IsDisposed)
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

        private async void button1_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            string? error = AuthService.ValidateUsername(username);
            if (error == null && password.Length < AuthService.MinPasswordLength)
                error = $"Password must be at least {AuthService.MinPasswordLength} characters.";
            if (error == null && password != textConfirmPassword.Text)
                error = "Passwords do not match.";

            if (error != null)
            {
                ShowError(error);
                return;
            }

            SetBusy(true);
            AuthResult result = await AuthService.Instance.SignUpAsync(username, password);
            if (IsDisposed) return;
            SetBusy(false);

            if (result.Success)
            {
                // Account created and signed in. Closing ends the login flow; Program opens the main window.
                Close();
            }
            else
            {
                ShowError(result.Error ?? "Sign up failed.");
            }
        }

        private void SetBusy(bool busy)
        {
            buttonSignUp.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            textConfirmPassword.Enabled = !busy;
            buttonSignUp.Text = busy ? "Creating account..." : "Create Account";
            UseWaitCursor = busy;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hachimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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