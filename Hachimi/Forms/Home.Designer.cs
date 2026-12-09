namespace Hachimi.Forms
{
    partial class Home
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Home));
            panelContent = new Panel();
            textBox1 = new TextBox();
            panelSearch = new Panel();
            txtSearch = new ReaLTaiizor.Controls.ForeverTextBox();
            btnSearch = new Button();
            panelSidebar = new Panel();
            flowSideBar = new FlowLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnCollections = new Button();
            btnAdd = new Button();
            btnBookmarks = new Button();
            btnFavorite = new Button();
            btnHome = new Button();
            panelTop = new Panel();
            btnProfile = new Button();
            labelAppName = new Label();
            picLogo = new PictureBox();
            panelTabs = new Panel();
            panelContent.SuspendLayout();
            panelSearch.SuspendLayout();
            panelSidebar.SuspendLayout();
            flowSideBar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelContent
            // 
            panelContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelContent.BackColor = Color.FromArgb(0, 2, 45, 48);
            panelContent.Controls.Add(textBox1);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1852, 922);
            panelContent.TabIndex = 0;
            panelContent.Paint += panelContent_Paint;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(49, 3);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 31);
            textBox1.TabIndex = 0;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.FromArgb(18, 35, 63);
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Location = new Point(603, 77);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(785, 85);
            panelSearch.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.None;
            txtSearch.BackColor = Color.Transparent;
            txtSearch.BaseColor = Color.FromArgb(18, 35, 63);
            txtSearch.BorderColor = Color.FromArgb(18, 35, 63);
            txtSearch.FocusOnHover = false;
            txtSearch.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.ForeColor = Color.FromArgb(192, 192, 192);
            txtSearch.Location = new Point(82, 24);
            txtSearch.MaxLength = 32767;
            txtSearch.Multiline = false;
            txtSearch.Name = "txtSearch";
            txtSearch.ReadOnly = false;
            txtSearch.Size = new Size(695, 43);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Search...";
            txtSearch.TextAlign = HorizontalAlignment.Left;
            txtSearch.UseSystemPasswordChar = false;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.None;
            btnSearch.BackColor = Color.FromArgb(18, 35, 63);
            btnSearch.Enabled = false;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.Control;
            btnSearch.Image = (Image)resources.GetObject("btnSearch.Image");
            btnSearch.Location = new Point(21, 17);
            btnSearch.Margin = new Padding(0, 0, 0, 48);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(16, 32, 16, 32);
            btnSearch.Size = new Size(58, 51);
            btnSearch.TabIndex = 9;
            btnSearch.TextAlign = ContentAlignment.BottomCenter;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // panelSidebar
            // 
            panelSidebar.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelSidebar.Controls.Add(flowSideBar);
            panelSidebar.Location = new Point(0, 249);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(291, 670);
            panelSidebar.TabIndex = 1;
            panelSidebar.Paint += panel1_Paint;
            // 
            // flowSideBar
            // 
            flowSideBar.BackColor = Color.FromArgb(18, 35, 63);
            flowSideBar.Controls.Add(tableLayoutPanel1);
            flowSideBar.FlowDirection = FlowDirection.TopDown;
            flowSideBar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flowSideBar.Location = new Point(71, 54);
            flowSideBar.Margin = new Padding(0);
            flowSideBar.Name = "flowSideBar";
            flowSideBar.Padding = new Padding(16, 24, 24, 16);
            flowSideBar.Size = new Size(143, 579);
            flowSideBar.TabIndex = 1;
            flowSideBar.WrapContents = false;
            flowSideBar.Paint += flowSideBar_Paint;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btnCollections, 0, 5);
            tableLayoutPanel1.Controls.Add(btnAdd, 0, 2);
            tableLayoutPanel1.Controls.Add(btnBookmarks, 0, 4);
            tableLayoutPanel1.Controls.Add(btnFavorite, 0, 3);
            tableLayoutPanel1.Controls.Add(btnHome, 0, 1);
            tableLayoutPanel1.Location = new Point(19, 27);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(106, 547);
            tableLayoutPanel1.TabIndex = 2;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // btnCollections
            // 
            btnCollections.Anchor = AnchorStyles.None;
            btnCollections.BackColor = Color.FromArgb(18, 35, 63);
            btnCollections.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnCollections.FlatAppearance.BorderSize = 0;
            btnCollections.FlatStyle = FlatStyle.Flat;
            btnCollections.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCollections.ForeColor = SystemColors.Control;
            btnCollections.Image = (Image)resources.GetObject("btnCollections.Image");
            btnCollections.Location = new Point(21, 442);
            btnCollections.Margin = new Padding(0, 0, 0, 48);
            btnCollections.Name = "btnCollections";
            btnCollections.Padding = new Padding(16, 32, 16, 32);
            btnCollections.Size = new Size(64, 64);
            btnCollections.TabIndex = 11;
            btnCollections.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.None;
            btnAdd.BackColor = Color.FromArgb(18, 35, 63);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Control;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.Location = new Point(21, 106);
            btnAdd.Margin = new Padding(0, 0, 0, 48);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(16, 32, 16, 32);
            btnAdd.Size = new Size(64, 64);
            btnAdd.TabIndex = 9;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnBookmarks
            // 
            btnBookmarks.Anchor = AnchorStyles.None;
            btnBookmarks.BackColor = Color.FromArgb(18, 35, 63);
            btnBookmarks.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnBookmarks.FlatAppearance.BorderSize = 0;
            btnBookmarks.FlatStyle = FlatStyle.Flat;
            btnBookmarks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookmarks.ForeColor = SystemColors.Control;
            btnBookmarks.Image = (Image)resources.GetObject("btnBookmarks.Image");
            btnBookmarks.Location = new Point(21, 330);
            btnBookmarks.Margin = new Padding(0, 0, 0, 48);
            btnBookmarks.Name = "btnBookmarks";
            btnBookmarks.Padding = new Padding(16, 32, 16, 32);
            btnBookmarks.Size = new Size(64, 64);
            btnBookmarks.TabIndex = 10;
            btnBookmarks.UseVisualStyleBackColor = false;
            btnBookmarks.Click += btnBookmarks_Click;
            // 
            // btnFavorite
            // 
            btnFavorite.Anchor = AnchorStyles.None;
            btnFavorite.BackColor = Color.FromArgb(18, 35, 63);
            btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorite.ForeColor = SystemColors.Control;
            btnFavorite.Image = (Image)resources.GetObject("btnFavorite.Image");
            btnFavorite.Location = new Point(21, 218);
            btnFavorite.Margin = new Padding(0, 0, 0, 48);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Padding = new Padding(16, 32, 16, 32);
            btnFavorite.Size = new Size(64, 64);
            btnFavorite.TabIndex = 12;
            btnFavorite.UseVisualStyleBackColor = false;
            btnFavorite.Click += btnFavorite_Click;
            // 
            // btnHome
            // 
            btnHome.Anchor = AnchorStyles.None;
            btnHome.BackColor = Color.FromArgb(18, 35, 63);
            btnHome.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = SystemColors.Control;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(21, -6);
            btnHome.Margin = new Padding(0, 0, 0, 48);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(16, 32, 16, 32);
            btnHome.Size = new Size(64, 64);
            btnHome.TabIndex = 8;
            btnHome.TextAlign = ContentAlignment.BottomCenter;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(panelSearch);
            panelTop.Controls.Add(btnProfile);
            panelTop.Controls.Add(labelAppName);
            panelTop.Controls.Add(picLogo);
            panelTop.Controls.Add(panelTabs);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(15, 12, 15, 12);
            panelTop.Size = new Size(1852, 285);
            panelTop.TabIndex = 2;
            panelTop.Paint += panelTop_Paint_2;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.FromArgb(11, 23, 48);
            btnProfile.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProfile.ForeColor = SystemColors.Control;
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.Location = new Point(1751, 90);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(83, 72);
            btnProfile.TabIndex = 7;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click_1;
            // 
            // labelAppName
            // 
            labelAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAppName.ForeColor = SystemColors.ControlLight;
            labelAppName.Location = new Point(196, 98);
            labelAppName.Name = "labelAppName";
            labelAppName.Size = new Size(181, 64);
            labelAppName.TabIndex = 2;
            labelAppName.Text = "Hachimi";
            labelAppName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(94, 66);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(96, 96);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // panelTabs
            // 
            panelTabs.Dock = DockStyle.Top;
            panelTabs.Location = new Point(15, 12);
            panelTabs.Name = "panelTabs";
            panelTabs.Size = new Size(1822, 246);
            panelTabs.TabIndex = 8;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(1852, 922);
            Controls.Add(panelTop);
            Controls.Add(panelSidebar);
            Controls.Add(panelContent);
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hachimi";
            Load += Home_Load;
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            flowSideBar.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContent;
        private Panel panelSidebar;
        private Panel panelTop;
        private PictureBox picLogo;
        private Label labelAppName;
        private TextBox textBox1;
        private Button btnProfile;
        private FlowLayoutPanel flowSideBar;
        private Button btnHome;
        private Button btnAdd;
        private Button btnBookmarks;
        private Button btnCollections;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnFavorite;
        private ReaLTaiizor.Controls.ForeverTextBox txtSearch;
        private Panel panelSearch;
        private Button btnSearch;
        private Panel panelTabs;
    }
}