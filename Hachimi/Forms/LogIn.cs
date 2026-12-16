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
    public partial class LogIn : Form
    {
        private bool _isSwitching = false;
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
            this.AcceptButton = buttonLogIn;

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
        }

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
                if (!this.IsDisposed)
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

        private async void buttonLogIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Length == 0 || password.Length == 0)
            {
                ShowError("Enter your username and password.");
                return;
            }

            SetBusy(true);
            AuthResult result = await AuthService.Instance.SignInAsync(username, password);
            if (IsDisposed) return;
            SetBusy(false);

            if (result.Success)
            {
                // Closing ends the login flow then the progam opens the main window.
                Close();
            }
            else
            {
                ShowError(result.Error ?? "Login failed.");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void SetBusy(bool busy)
        {
            buttonLogIn.Enabled = !busy;
            txtUsername.Enabled = !busy;
            txtPassword.Enabled = !busy;
            buttonLogIn.Text = busy ? "Logging in..." : "Log In";
            UseWaitCursor = busy;
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Hachimi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}