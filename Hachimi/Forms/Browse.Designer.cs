namespace Hachimi.Forms
{
    partial class Browse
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Browse));
            panelTop = new Panel();
            labelAppName = new Label();
            panelSearch = new Panel();
            text = new TextBox();
            btnSearch = new Button();
            picLogo = new PictureBox();
            btnProfile = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnHome = new Button();
            btnBrowse = new Button();
            btnAdd = new Button();
            btnFavorite = new Button();
            btnCollections = new Button();
            btnBookmarks = new Button();
            panelSidebar = new Panel();
            panelContent = new Panel();
            flowSections = new FlowLayoutPanel();
            panelTop.SuspendLayout();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.AccessibleRole = AccessibleRole.SplitButton;
            panelTop.BackColor = Color.Transparent;
            panelTop.Controls.Add(labelAppName);
            panelTop.Controls.Add(panelSearch);
            panelTop.Controls.Add(picLogo);
            panelTop.Controls.Add(btnProfile);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(2);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(54, 7, 10, 7);
            panelTop.Size = new Size(1284, 112);
            panelTop.TabIndex = 3;
            panelTop.Paint += panelTop_Paint;
            // 
            // labelAppName
            // 
            labelAppName.Dock = DockStyle.Left;
            labelAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAppName.ForeColor = SystemColors.ControlLight;
            labelAppName.Location = new Point(150, 7);
            labelAppName.Margin = new Padding(2, 0, 2, 0);
            labelAppName.Name = "labelAppName";
            labelAppName.Padding = new Padding(0, 22, 0, 0);
            labelAppName.Size = new Size(127, 98);
            labelAppName.TabIndex = 2;
            labelAppName.Text = "Hachimi";
            labelAppName.TextAlign = ContentAlignment.MiddleLeft;
            labelAppName.Click += labelAppName_Click;
            // 
            // panelSearch
            // 
            panelSearch.Anchor = AnchorStyles.Top;
            panelSearch.BackColor = Color.FromArgb(18, 35, 63);
            panelSearch.Controls.Add(text);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Location = new Point(326, 51);
            panelSearch.Margin = new Padding(2);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(8, 8, 0, 0);
            panelSearch.Size = new Size(550, 52);
            panelSearch.TabIndex = 2;
            // 
            // text
            // 
            text.BackColor = Color.FromArgb(18, 35, 63);
            text.BorderStyle = BorderStyle.None;
            text.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text.ForeColor = SystemColors.Window;
            text.Location = new Point(64, 20);
            text.Margin = new Padding(2);
            text.Name = "text";
            text.PlaceholderText = "Search...";
            text.Size = new Size(467, 22);
            text.TabIndex = 4;
            text.TextChanged += text_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Transparent;
            btnSearch.Dock = DockStyle.Left;
            btnSearch.Enabled = false;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.Control;
            btnSearch.Image = (Image)resources.GetObject("btnSearch.Image");
            btnSearch.Location = new Point(8, 8);
            btnSearch.Margin = new Padding(0);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(11, 19, 11, 19);
            btnSearch.Size = new Size(54, 44);
            btnSearch.TabIndex = 9;
            btnSearch.TextAlign = ContentAlignment.BottomCenter;
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // picLogo
            // 
            picLogo.Dock = DockStyle.Left;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(54, 7);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(96, 98);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.FromArgb(11, 23, 48);
            btnProfile.Dock = DockStyle.Right;
            btnProfile.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProfile.ForeColor = SystemColors.Control;
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.Location = new Point(1191, 7);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(83, 98);
            btnProfile.TabIndex = 7;
            btnProfile.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = Color.FromArgb(18, 35, 63);
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(btnHome, 0, 0);
            tableLayoutPanel1.Controls.Add(btnBrowse, 0, 1);
            tableLayoutPanel1.Controls.Add(btnAdd, 0, 2);
            tableLayoutPanel1.Controls.Add(btnFavorite, 0, 3);
            tableLayoutPanel1.Controls.Add(btnCollections, 0, 5);
            tableLayoutPanel1.Controls.Add(btnBookmarks, 0, 4);
            tableLayoutPanel1.Dock = DockStyle.Top;
            tableLayoutPanel1.Location = new Point(40, 24);
            tableLayoutPanel1.Margin = new Padding(0, 0, 0, 40);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 6;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            tableLayoutPanel1.Size = new Size(126, 442);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // btnHome
            // 
            btnHome.AllowDrop = true;
            btnHome.Anchor = AnchorStyles.None;
            btnHome.BackColor = Color.FromArgb(18, 35, 63);
            btnHome.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = SystemColors.Control;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(31, 17);
            btnHome.Margin = new Padding(0);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(64, 37);
            btnHome.TabIndex = 8;
            btnHome.TextAlign = ContentAlignment.BottomCenter;
            btnHome.UseCompatibleTextRendering = true;
            btnHome.UseVisualStyleBackColor = false;
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.None;
            btnBrowse.BackColor = Color.FromArgb(18, 35, 63);
            btnBrowse.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnBrowse.FlatAppearance.BorderSize = 0;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = SystemColors.Control;
            btnBrowse.Image = (Image)resources.GetObject("btnBrowse.Image");
            btnBrowse.Location = new Point(31, 89);
            btnBrowse.Margin = new Padding(0);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(64, 37);
            btnBrowse.TabIndex = 13;
            btnBrowse.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.AllowDrop = true;
            btnAdd.Anchor = AnchorStyles.None;
            btnAdd.BackColor = Color.FromArgb(18, 35, 63);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Control;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.Location = new Point(31, 161);
            btnAdd.Margin = new Padding(0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(64, 37);
            btnAdd.TabIndex = 9;
            btnAdd.TextImageRelation = TextImageRelation.ImageAboveText;
            btnAdd.UseCompatibleTextRendering = true;
            btnAdd.UseVisualStyleBackColor = false;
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
            btnFavorite.Location = new Point(31, 233);
            btnFavorite.Margin = new Padding(0);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Size = new Size(64, 37);
            btnFavorite.TabIndex = 12;
            btnFavorite.UseVisualStyleBackColor = false;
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
            btnCollections.Location = new Point(31, 382);
            btnCollections.Margin = new Padding(0);
            btnCollections.Name = "btnCollections";
            btnCollections.Size = new Size(64, 37);
            btnCollections.TabIndex = 11;
            btnCollections.UseVisualStyleBackColor = false;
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
            btnBookmarks.Location = new Point(31, 305);
            btnBookmarks.Margin = new Padding(0);
            btnBookmarks.Name = "btnBookmarks";
            btnBookmarks.Size = new Size(64, 37);
            btnBookmarks.TabIndex = 10;
            btnBookmarks.UseVisualStyleBackColor = false;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.Transparent;
            panelSidebar.Controls.Add(tableLayoutPanel1);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 112);
            panelSidebar.Margin = new Padding(0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Padding = new Padding(40, 24, 40, 24);
            panelSidebar.Size = new Size(206, 589);
            panelSidebar.TabIndex = 4;
            // 
            // panelContent
            // 
            panelContent.AutoScroll = true;
            panelContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelContent.BackColor = Color.FromArgb(0, 2, 45, 48);
            panelContent.Controls.Add(flowSections);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(206, 112);
            panelContent.Margin = new Padding(2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1078, 589);
            panelContent.TabIndex = 5;
            // 
            // flowSections
            // 
            flowSections.AutoScroll = true;
            flowSections.Dock = DockStyle.Fill;
            flowSections.FlowDirection = FlowDirection.TopDown;
            flowSections.Location = new Point(0, 0);
            flowSections.Margin = new Padding(0, 0, 0, 40);
            flowSections.Name = "flowSections";
            flowSections.Padding = new Padding(30, 10, 10, 60);
            flowSections.Size = new Size(1078, 589);
            flowSections.TabIndex = 6;
            flowSections.WrapContents = false;
            flowSections.Paint += flowSections_Paint;
            // 
            // Browse
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(1284, 701);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Controls.Add(panelTop);
            MinimumSize = new Size(900, 600);
            Name = "Browse";
            Text = "Browse";
            WindowState = FormWindowState.Maximized;
            Load += Browse_Load;
            panelTop.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelAppName;
        private Panel panelSearch;
        private TextBox text;
        private Button btnSearch;
        private PictureBox picLogo;
        private Button btnProfile;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnHome;
        private Button btnBrowse;
        private Button btnAdd;
        private Button btnFavorite;
        private Button btnCollections;
        private Button btnBookmarks;
        public Panel panelSidebar;
        private Panel panelContent;
        private FlowLayoutPanel flowSections;
    }
}