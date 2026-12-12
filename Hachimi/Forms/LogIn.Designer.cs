namespace Hachimi.Forms
{
    partial class LogIn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LogIn));
            panel1 = new ReaLTaiizor.Controls.Panel();
            linkSwitchMode = new LinkLabel();
            buttonLogIn = new Button();
            panel3 = new Panel();
            txtPassword = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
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
            panel1.Controls.Add(buttonLogIn);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(lineUsername);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.EdgeColor = Color.FromArgb(20, 38, 64);
            panel1.Location = new Point(265, 29);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(4, 3, 4, 3);
            panel1.Size = new Size(364, 420);
            panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            panel1.TabIndex = 1;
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
            linkSwitchMode.Location = new Point(46, 345);
            linkSwitchMode.Margin = new Padding(2, 0, 2, 0);
            linkSwitchMode.Name = "linkSwitchMode";
            linkSwitchMode.Size = new Size(273, 34);
            linkSwitchMode.TabIndex = 9;
            linkSwitchMode.TabStop = true;
            linkSwitchMode.Text = "Don't have an account? Sign up";
            linkSwitchMode.TextAlign = ContentAlignment.MiddleCenter;
            linkSwitchMode.LinkClicked += linkSwitchMode_LinkClicked;
            // 
            // buttonLogIn
            // 
            buttonLogIn.BackColor = Color.FromArgb(66, 135, 245);
            buttonLogIn.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonLogIn.FlatAppearance.BorderSize = 0;
            buttonLogIn.FlatStyle = FlatStyle.Flat;
            buttonLogIn.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonLogIn.ForeColor = SystemColors.Control;
            buttonLogIn.Location = new Point(46, 289);
            buttonLogIn.Margin = new Padding(2);
            buttonLogIn.Name = "buttonLogIn";
            buttonLogIn.Size = new Size(273, 34);
            buttonLogIn.TabIndex = 6;
            buttonLogIn.Text = "Log In";
            buttonLogIn.UseVisualStyleBackColor = false;
            buttonLogIn.Click += buttonLogIn_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 99, 235);
            panel3.BackgroundImageLayout = ImageLayout.None;
            panel3.Location = new Point(46, 244);
            panel3.Margin = new Padding(2);
            panel3.Name = "panel3";
            panel3.Size = new Size(273, 1);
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
            txtPassword.Margin = new Padding(2);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(262, 22);
            txtPassword.TabIndex = 4;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lineUsername
            // 
            lineUsername.BackColor = Color.FromArgb(37, 99, 235);
            lineUsername.BackgroundImageLayout = ImageLayout.None;
            lineUsername.Location = new Point(46, 189);
            lineUsername.Margin = new Padding(2);
            lineUsername.Name = "lineUsername";
            lineUsername.Size = new Size(273, 1);
            lineUsername.TabIndex = 3;
            lineUsername.Paint += lineUsername_Paint;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(20, 38, 64);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.ContextMenuStrip = contextMenuStrip1;
            txtUsername.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = SystemColors.Window;
            txtUsername.Location = new Point(51, 164);
            txtUsername.Margin = new Padding(2);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(262, 22);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(46, 113);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(273, 35);
            label1.TabIndex = 1;
            label1.Text = "Log in to Hachimi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(148, 49);
            pictureBox1.Margin = new Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(67, 58);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(894, 478);
            Controls.Add(panel1);
            Margin = new Padding(2);
            Name = "LogIn";
            Text = "Hachimi";
            Load += LogIn_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ReaLTaiizor.Controls.Panel panel1;
        private LinkLabel linkSwitchMode;
        private ContextMenuStrip contextMenuStrip1;
        private Button buttonLogIn;
        private Panel panel3;
        private TextBox txtPassword;
        private Panel lineUsername;
        private TextBox txtUsername;
        private Label label1;
        private PictureBox pictureBox1;
    }
}