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
            panelTab = new Panel();
            panelUnderline = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            labelTab4 = new Label();
            labelTab1 = new Label();
            labelTab2 = new Label();
            labelTab3 = new Label();
            labelTab5 = new Label();
            panelSearch = new Panel();
            text = new TextBox();
            btnSearch = new Button();
            panelSidebar = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnHome = new Button();
            btnBrowse = new Button();
            btnAdd = new Button();
            btnFavorite = new Button();
            btnCollections = new Button();
            btnBookmarks = new Button();
            panelTop = new Panel();
            labelAppName = new Label();
            picLogo = new PictureBox();
            btnProfile = new Button();
            panelCardArea = new Panel();
            flowSections = new FlowLayoutPanel();
            panelContent.SuspendLayout();
            panelTab.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            panelSearch.SuspendLayout();
            panelSidebar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelContent
            // 
            panelContent.AutoScroll = true;
            panelContent.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelContent.BackColor = Color.FromArgb(0, 2, 45, 48);
            panelContent.Controls.Add(flowSections);
            panelContent.Controls.Add(panelTab);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(206, 112);
            panelContent.Margin = new Padding(2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1078, 589);
            panelContent.TabIndex = 0;
            panelContent.Paint += panelContent_Paint;
            // 
            // panelTab
            // 
            panelTab.Controls.Add(panelUnderline);
            panelTab.Controls.Add(tableLayoutPanel3);
            panelTab.Dock = DockStyle.Top;
            panelTab.Location = new Point(0, 0);
            panelTab.Margin = new Padding(2);
            panelTab.Name = "panelTab";
            panelTab.Padding = new Padding(40, 0, 0, 0);
            panelTab.Size = new Size(1078, 88);
            panelTab.TabIndex = 3;
            panelTab.Paint += panel1_Paint_1;
            // 
            // panelUnderline
            // 
            panelUnderline.BackColor = Color.FromArgb(37, 99, 235);
            panelUnderline.Location = new Point(42, 63);
            panelUnderline.Margin = new Padding(2);
            panelUnderline.Name = "panelUnderline";
            panelUnderline.Size = new Size(200, 3);
            panelUnderline.TabIndex = 4;
            panelUnderline.Paint += panelUnderline_Paint_1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 5;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel3.Controls.Add(labelTab4, 3, 1);
            tableLayoutPanel3.Controls.Add(labelTab1, 0, 1);
            tableLayoutPanel3.Controls.Add(labelTab2, 1, 1);
            tableLayoutPanel3.Controls.Add(labelTab3, 2, 1);
            tableLayoutPanel3.Controls.Add(labelTab5, 4, 1);
            tableLayoutPanel3.Dock = DockStyle.Top;
            tableLayoutPanel3.Location = new Point(40, 0);
            tableLayoutPanel3.Margin = new Padding(2);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(1038, 59);
            tableLayoutPanel3.TabIndex = 1;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // labelTab4
            // 
            labelTab4.Dock = DockStyle.Fill;
            labelTab4.Font = new Font("Segoe UI", 16F);
            labelTab4.ForeColor = SystemColors.ControlLight;
            labelTab4.Location = new Point(623, 0);
            labelTab4.Margin = new Padding(2, 0, 2, 0);
            labelTab4.Name = "labelTab4";
            labelTab4.Padding = new Padding(10, 0, 0, 0);
            labelTab4.Size = new Size(203, 59);
            labelTab4.TabIndex = 10;
            labelTab4.Text = "Placeholder";
            labelTab4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTab1
            // 
            labelTab1.Dock = DockStyle.Fill;
            labelTab1.Font = new Font("Segoe UI", 16F);
            labelTab1.ForeColor = SystemColors.ControlLight;
            labelTab1.Location = new Point(2, 0);
            labelTab1.Margin = new Padding(2, 0, 2, 0);
            labelTab1.Name = "labelTab1";
            labelTab1.Padding = new Padding(10, 0, 0, 0);
            labelTab1.Size = new Size(203, 59);
            labelTab1.TabIndex = 12;
            labelTab1.Text = "Placeholder";
            labelTab1.TextAlign = ContentAlignment.MiddleLeft;
            labelTab1.Click += labelTab1_Click;
            // 
            // labelTab2
            // 
            labelTab2.Dock = DockStyle.Fill;
            labelTab2.Font = new Font("Segoe UI", 16F);
            labelTab2.ForeColor = SystemColors.ControlLight;
            labelTab2.Location = new Point(209, 0);
            labelTab2.Margin = new Padding(2, 0, 2, 0);
            labelTab2.Name = "labelTab2";
            labelTab2.Padding = new Padding(10, 0, 0, 0);
            labelTab2.Size = new Size(203, 59);
            labelTab2.TabIndex = 11;
            labelTab2.Text = "Placeholder";
            labelTab2.TextAlign = ContentAlignment.MiddleLeft;
            labelTab2.Click += labelTab2_Click_1;
            // 
            // labelTab3
            // 
            labelTab3.Dock = DockStyle.Fill;
            labelTab3.Font = new Font("Segoe UI", 16F);
            labelTab3.ForeColor = SystemColors.ControlLight;
            labelTab3.Location = new Point(416, 0);
            labelTab3.Margin = new Padding(2, 0, 2, 0);
            labelTab3.Name = "labelTab3";
            labelTab3.Padding = new Padding(10, 0, 0, 0);
            labelTab3.Size = new Size(203, 59);
            labelTab3.TabIndex = 9;
            labelTab3.Text = "Placeholder";
            labelTab3.TextAlign = ContentAlignment.MiddleLeft;
            labelTab3.Click += labelTab3_Click;
            // 
            // labelTab5
            // 
            labelTab5.Dock = DockStyle.Fill;
            labelTab5.Font = new Font("Segoe UI", 16F);
            labelTab5.ForeColor = SystemColors.ControlLight;
            labelTab5.Location = new Point(830, 0);
            labelTab5.Margin = new Padding(2, 0, 2, 0);
            labelTab5.Name = "labelTab5";
            labelTab5.Padding = new Padding(10, 0, 0, 0);
            labelTab5.Size = new Size(206, 59);
            labelTab5.TabIndex = 9;
            labelTab5.Text = "Placeholder";
            labelTab5.TextAlign = ContentAlignment.MiddleLeft;
            labelTab5.Click += labelTab5_Click;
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
            panelSearch.Paint += panelSearch_Paint;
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
            btnSearch.Click += btnSearch_Click;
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
            panelSidebar.TabIndex = 1;
            panelSidebar.Paint += panel1_Paint;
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
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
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
            btnHome.Click += btnHome_Click;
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
            btnAdd.Click += btnAdd_Click;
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
            btnFavorite.Click += btnFavorite_Click;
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
            btnCollections.Click += btnCollections_Click_1;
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
            btnBookmarks.Click += btnBookmarks_Click;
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
            panelTop.TabIndex = 2;
            panelTop.Paint += panelTop_Paint_2;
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
            picLogo.Click += picLogo_Click;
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
            btnProfile.Click += btnProfile_Click_1;
            // 
            // panelCardArea
            // 
            panelCardArea.AutoScroll = true;
            panelCardArea.Location = new Point(326, 360);
            panelCardArea.Name = "panelCardArea";
            panelCardArea.Padding = new Padding(0, 0, 0, 30);
            panelCardArea.Size = new Size(1598, 653);
            panelCardArea.TabIndex = 5;
            // 
            // flowSections
            // 
            flowSections.Dock = DockStyle.Fill;
            flowSections.FlowDirection = FlowDirection.TopDown;
            flowSections.Location = new Point(0, 88);
            flowSections.Margin = new Padding(0, 0, 0, 40);
            flowSections.Name = "flowSections";
            flowSections.Padding = new Padding(30, 10, 10, 60);
            flowSections.Size = new Size(1078, 501);
            flowSections.TabIndex = 6;
            flowSections.WrapContents = false;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            ClientSize = new Size(1284, 701);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Controls.Add(panelTop);
            Margin = new Padding(2);
            MinimumSize = new Size(900, 600);
            Name = "Home";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hachimi";
            WindowState = FormWindowState.Maximized;
            Load += Home_Load;
            panelContent.ResumeLayout(false);
            panelTab.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelSidebar.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelContent;
        private Panel panelTop;
        private PictureBox picLogo;
        private Label labelAppName;
        private Button btnProfile;
        private Panel panelSearch;
        private Button btnSearch;
        private Panel panelTab;
        private TableLayoutPanel tableLayoutPanel3;
        private Label labelTab1;
        private Label labelTab2;
        private Label labelTab3;
        private Label labelTab5;
        private Panel panelUnderline;
        private TextBox text;
        private Label labelTab4;
      
        private Panel panelCardArea;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnBookmarks;
        private Button btnFavorite;
        private Button btnHome;
        private Button btnAdd;
        private Button btnCollections;
        public Panel panelSidebar;
        private Button btnBrowse;
        private FlowLayoutPanel flowSections;
    }
}