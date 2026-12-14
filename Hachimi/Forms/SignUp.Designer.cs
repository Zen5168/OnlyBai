namespace Hachimi.Forms
{
    partial class SignUp
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SignUp));
            panel1 = new ReaLTaiizor.Controls.Panel();
            linkSwitchMode = new LinkLabel();
            buttonSignUp = new Button();
            lineConfirm = new Panel();
            textConfirmPassword = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            panel3 = new Panel();
            txtPassword = new TextBox();
            lineUsername = new Panel();
            txtUsername = new TextBox();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(20, 38, 64);
            panel1.Controls.Add(linkSwitchMode);
            panel1.Controls.Add(buttonSignUp);
            panel1.Controls.Add(lineConfirm);
            panel1.Controls.Add(textConfirmPassword);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(lineUsername);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.EdgeColor = Color.FromArgb(20, 38, 64);
            panel1.Location = new Point(266, 22);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(364, 459);
            panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            panel1.TabIndex = 0;
            panel1.Text = "ff";
            panel1.Click += panel1_Click;
            // 
            // linkSwitchMode
            // 
            linkSwitchMode.ActiveLinkColor = Color.FromArgb(147, 197, 253);
            linkSwitchMode.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkSwitchMode.ForeColor = Color.FromArgb(148, 163, 184);
            linkSwitchMode.LinkBehavior = LinkBehavior.HoverUnderline;
            linkSwitchMode.LinkColor = Color.FromArgb(59, 130, 246);
            linkSwitchMode.Location = new Point(46, 388);
            linkSwitchMode.Name = "linkSwitchMode";
            linkSwitchMode.Size = new Size(273, 34);
            linkSwitchMode.TabIndex = 9;
            linkSwitchMode.TabStop = true;
            linkSwitchMode.Text = "Already have an account? Log in";
            linkSwitchMode.TextAlign = ContentAlignment.MiddleCenter;
            linkSwitchMode.LinkClicked += linkSwitchMode_LinkClicked;
            // 
            // buttonSignUp
            // 
            buttonSignUp.BackColor = Color.FromArgb(66, 135, 245);
            buttonSignUp.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonSignUp.FlatAppearance.BorderSize = 0;
            buttonSignUp.FlatStyle = FlatStyle.Flat;
            buttonSignUp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonSignUp.Location = new Point(46, 332);
            buttonSignUp.Name = "buttonSignUp";
            buttonSignUp.Size = new Size(273, 34);
            buttonSignUp.TabIndex = 6;
            buttonSignUp.Text = "Create Account";
            buttonSignUp.UseVisualStyleBackColor = false;
            buttonSignUp.Click += button1_Click;
            // 
            // lineConfirm
            // 
            lineConfirm.BackColor = Color.FromArgb(37, 99, 235);
            lineConfirm.BackgroundImageLayout = ImageLayout.None;
            lineConfirm.Location = new Point(46, 302);
            lineConfirm.Name = "lineConfirm";
            lineConfirm.Size = new Size(262, 2);
            lineConfirm.TabIndex = 8;
            lineConfirm.Paint += panel4_Paint;
            // 
            // textConfirmPassword
            // 
            textConfirmPassword.BackColor = Color.FromArgb(20, 38, 64);
            textConfirmPassword.BorderStyle = BorderStyle.None;
            textConfirmPassword.ContextMenuStrip = contextMenuStrip1;
            textConfirmPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textConfirmPassword.ForeColor = SystemColors.Window;
            textConfirmPassword.Location = new Point(51, 274);
            textConfirmPassword.Name = "textConfirmPassword";
            textConfirmPassword.PasswordChar = '*';
            textConfirmPassword.PlaceholderText = "Confirm Password";
            textConfirmPassword.Size = new Size(262, 22);
            textConfirmPassword.TabIndex = 7;
            textConfirmPassword.TextChanged += textConfirmPassword_TextChanged_2;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 99, 235);
            panel3.BackgroundImageLayout = ImageLayout.None;
            panel3.Location = new Point(46, 247);
            panel3.Name = "panel3";
            panel3.Size = new Size(262, 2);
            panel3.TabIndex = 5;
            panel3.Paint += panel3_Paint;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(20, 38, 64);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.ContextMenuStrip = contextMenuStrip1;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = SystemColors.Window;
            txtPassword.Location = new Point(51, 219);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(262, 22);
            txtPassword.TabIndex = 4;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // lineUsername
            // 
            lineUsername.BackColor = Color.FromArgb(37, 99, 235);
            lineUsername.BackgroundImageLayout = ImageLayout.None;
            lineUsername.Location = new Point(46, 192);
            lineUsername.Name = "lineUsername";
            lineUsername.Size = new Size(262, 2);
            lineUsername.TabIndex = 3;
            lineUsername.Paint += panel2_Paint;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(20, 38, 64);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.ContextMenuStrip = contextMenuStrip1;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = SystemColors.Window;
            txtUsername.Location = new Point(51, 164);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(262, 22);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 113);
            label1.Name = "label1";
            label1.Size = new Size(273, 35);
            label1.TabIndex = 1;
            label1.Text = "Join Hachimi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(148, 49);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(67, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // SignUp
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(894, 508);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlLight;
            MinimumSize = new Size(261, 61);
            Name = "SignUp";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hachimi";
            TransparencyKey = Color.Fuchsia;
            WindowState = FormWindowState.Maximized;
            Load += LoginForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.Panel panel1;
        private PictureBox pictureBox1;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtUsername;
        private Panel lineUsername;
        private Panel panel3;
        private TextBox txtPassword;
        private Button buttonSignUp;
        private Panel lineConfirm;
        private TextBox textConfirmPassword;
        private LinkLabel linkSwitchMode;
    }
}