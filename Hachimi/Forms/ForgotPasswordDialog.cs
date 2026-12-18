using Hachimi.Services;

namespace Hachimi.Forms
{
    /// <summary>
    /// Code-built dialog that asks for the account email and requests Supabase's
    /// password-reset message. The result line stays neutral regardless of whether
    /// the address is registered (enumeration protection).
    /// </summary>
    public class ForgotPasswordDialog : Form
    {
        private readonly TextBox _email = new();
        private readonly Button _send = new();
        private readonly Button _cancel = new();
        private readonly Label _status = new();

        public ForgotPasswordDialog()
        {
            Text = "Reset password - Hachimi";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(430, 210);
            BackColor = Color.FromArgb(11, 23, 48);
            ForeColor = SystemColors.Window;

            var heading = new Label
            {
                Text = "Enter your account email. We'll send a reset link.",
                ForeColor = SystemColors.ControlLight,
                Font = new Font("Segoe UI", 10F),
                AutoSize = true,
                Location = new Point(18, 16)
            };
            Controls.Add(heading);

            _email.SetBounds(18, 52, 394, 30);
            _email.BackColor = Color.FromArgb(20, 38, 64);
            _email.ForeColor = SystemColors.Window;
            _email.BorderStyle = BorderStyle.FixedSingle;
            _email.Font = new Font("Segoe UI", 11F);
            _email.PlaceholderText = "you@gmail.com";
            Controls.Add(_email);

            _status.SetBounds(18, 92, 394, 22);
            _status.ForeColor = Color.FromArgb(147, 197, 253);
            _status.Font = new Font("Segoe UI", 9F);
            _status.Text = "";
            Controls.Add(_status);

            StyleButton(_cancel, "Cancel", 300, 130);
            _cancel.DialogResult = DialogResult.Cancel;

            StyleButton(_send, "Send reset link", 160, 130);
            _send.Click += (s, e) => Send();

            AcceptButton = _send;
            CancelButton = _cancel;

            _email.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; Send(); }
            };
        }

        private void StyleButton(Button button, string text, int x, int y)
        {
            button.Text = text;
            button.SetBounds(x, y, 150, 38);
            button.BackColor = Color.FromArgb(66, 135, 245);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.ForeColor = SystemColors.ControlLightLight;
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            button.UseVisualStyleBackColor = false;
            Controls.Add(button);
        }

        private void Send()
        {
            string email = _email.Text.Trim();
            if (!CloudAccounts.LooksLikeEmail(email))
            {
                _status.ForeColor = Color.FromArgb(251, 146, 60);
                _status.Text = "That doesn't look like an email address.";
                _email.Focus();
                return;
            }

            _status.ForeColor = Color.FromArgb(147, 197, 253);
            _status.Text = CloudAccounts.Enabled ? "Sending..." : "Cloud accounts are not configured.";
            if (!CloudAccounts.Enabled) return;

            var (outcome, _) = CloudAccounts.RecoverPassword(email);

            _status.Text = outcome == ""
                ? "If that email has an account, a reset link is on its way."
                : "Could not reach the account service - try again shortly.";
        }
    }
}
