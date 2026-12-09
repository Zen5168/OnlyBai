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
            button1 = new Button();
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
            panel1.Controls.Add(button1);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(lineUsername);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(pictureBox1);
            panel1.EdgeColor = Color.FromArgb(20, 38, 64);
            panel1.Location = new Point(378, 48);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(5);
            panel1.Size = new Size(520, 700);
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
            linkSwitchMode.Location = new Point(87, 550);
            linkSwitchMode.Name = "linkSwitchMode";
            linkSwitchMode.Size = new Size(338, 30);
            linkSwitchMode.TabIndex = 9;
            linkSwitchMode.TabStop = true;
            linkSwitchMode.Text = "Don't have an account? Sign up";
            linkSwitchMode.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(66, 135, 245);
            button1.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(65, 482);
            button1.Name = "button1";
            button1.Size = new Size(390, 56);
            button1.TabIndex = 6;
            button1.Text = "Log In";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(37, 99, 235);
            panel3.BackgroundImageLayout = ImageLayout.None;
            panel3.Location = new Point(65, 407);
            panel3.Name = "panel3";
            panel3.Size = new Size(390, 2);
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
            txtPassword.Location = new Point(73, 365);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(374, 32);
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
            lineUsername.Location = new Point(65, 315);
            lineUsername.Name = "lineUsername";
            lineUsername.Size = new Size(390, 2);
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
            txtUsername.Location = new Point(73, 273);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(374, 32);
            txtUsername.TabIndex = 2;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(65, 188);
            label1.Name = "label1";
            label1.Size = new Size(390, 58);
            label1.TabIndex = 1;
            label1.Text = "Log in to Hachimi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(212, 82);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(96, 96);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(1277, 797);
            Controls.Add(panel1);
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
        private Button button1;
        private Panel panel3;
        private TextBox txtPassword;
        private Panel lineUsername;
        private TextBox txtUsername;
        private Label label1;
        private PictureBox pictureBox1;
    }
}