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
            flowSections = new FlowLayoutPanel();
            panelTab = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            labelTab4 = new Label();
            labelTab2 = new Label();
            labelTab1 = new Label();
            labelTab3 = new Label();
            labelTab5 = new Label();
            panelUnderline = new Panel();
            panelSearch = new Panel();
            text = new TextBox();
            btnSearch = new Button();
            panelSidebar = new Panel();
            flowSideBar = new FlowLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            btnCollections = new Button();
            btnBookmarks = new Button();
            btnFavorite = new Button();
            btnHome = new Button();
            btnAdd = new Button();
            panelTop = new Panel();
            labelAppName = new Label();
            picLogo = new PictureBox();
            btnProfile = new Button();
            panelContent.SuspendLayout();
            panelTab.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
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
            panelContent.Controls.Add(flowSections);
            panelContent.Controls.Add(panelTab);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(220, 112);
            panelContent.Margin = new Padding(2);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1064, 589);
            panelContent.TabIndex = 0;
            panelContent.Paint += panelContent_Paint;
            // 
            // flowSections
            // 
            flowSections.AutoScroll = true;
            flowSections.Dock = DockStyle.Fill;
            flowSections.FlowDirection = FlowDirection.TopDown;
            flowSections.Location = new Point(0, 60);
            flowSections.Margin = new Padding(2);
            flowSections.Name = "flowSections";
            flowSections.Padding = new Padding(30, 0, 30, 40);
            flowSections.Size = new Size(1064, 529);
            flowSections.TabIndex = 0;
            flowSections.WrapContents = false;
            flowSections.Paint += flowSections_Paint;
            // 
            // panelTab
            // 
            panelTab.Controls.Add(tableLayoutPanel3);
            panelTab.Controls.Add(panelUnderline);
            panelTab.Dock = DockStyle.Top;
            panelTab.Location = new Point(0, 0);
            panelTab.Margin = new Padding(2);
            panelTab.Name = "panelTab";
            panelTab.Size = new Size(1064, 60);
            panelTab.TabIndex = 3;
            panelTab.Paint += panel1_Paint_1;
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
            tableLayoutPanel3.Controls.Add(labelTab2, 1, 1);
            tableLayoutPanel3.Controls.Add(labelTab1, 0, 1);
            tableLayoutPanel3.Controls.Add(labelTab3, 2, 1);
            tableLayoutPanel3.Controls.Add(labelTab5, 4, 1);
            tableLayoutPanel3.Location = new Point(32, 0);
            tableLayoutPanel3.Margin = new Padding(2);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 2;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 0F));
            tableLayoutPanel3.Size = new Size(941, 46);
            tableLayoutPanel3.TabIndex = 1;
            tableLayoutPanel3.Paint += tableLayoutPanel3_Paint;
            // 
            // labelTab4
            // 
            labelTab4.Dock = DockStyle.Fill;
            labelTab4.Font = new Font("Segoe UI", 16F);
            labelTab4.ForeColor = SystemColors.ControlLight;
            labelTab4.Location = new Point(566, 0);
            labelTab4.Margin = new Padding(2, 0, 2, 0);
            labelTab4.Name = "labelTab4";
            labelTab4.Padding = new Padding(7, 0, 0, 0);
            labelTab4.Size = new Size(184, 46);
            labelTab4.TabIndex = 10;
            labelTab4.Text = "Placeholder";
            labelTab4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTab2
            // 
            labelTab2.Dock = DockStyle.Fill;
            labelTab2.Font = new Font("Segoe UI", 16F);
            labelTab2.ForeColor = SystemColors.ControlLight;
            labelTab2.Location = new Point(190, 0);
            labelTab2.Margin = new Padding(2, 0, 2, 0);
            labelTab2.Name = "labelTab2";
            labelTab2.Padding = new Padding(7, 0, 0, 0);
            labelTab2.Size = new Size(184, 46);
            labelTab2.TabIndex = 11;
            labelTab2.Text = "Placeholder";
            labelTab2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTab1
            // 
            labelTab1.Dock = DockStyle.Fill;
            labelTab1.Font = new Font("Segoe UI", 16F);
            labelTab1.ForeColor = SystemColors.ControlLight;
            labelTab1.Location = new Point(2, 0);
            labelTab1.Margin = new Padding(2, 0, 2, 0);
            labelTab1.Name = "labelTab1";
            labelTab1.Padding = new Padding(7, 0, 0, 0);
            labelTab1.Size = new Size(184, 46);
            labelTab1.TabIndex = 12;
            labelTab1.Text = "Placeholder";
            labelTab1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // labelTab3
            // 
            labelTab3.Dock = DockStyle.Fill;
            labelTab3.Font = new Font("Segoe UI", 16F);
            labelTab3.ForeColor = SystemColors.ControlLight;
            labelTab3.Location = new Point(378, 0);
            labelTab3.Margin = new Padding(2, 0, 2, 0);
            labelTab3.Name = "labelTab3";
            labelTab3.Padding = new Padding(7, 0, 0, 0);
            labelTab3.Size = new Size(184, 46);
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
            labelTab5.Location = new Point(754, 0);
            labelTab5.Margin = new Padding(2, 0, 2, 0);
            labelTab5.Name = "labelTab5";
            labelTab5.Padding = new Padding(7, 0, 0, 0);
            labelTab5.Size = new Size(185, 46);
            labelTab5.TabIndex = 9;
            labelTab5.Text = "Placeholder";
            labelTab5.TextAlign = ContentAlignment.MiddleLeft;
            labelTab5.Click += labelTab5_Click;
            // 
            // panelUnderline
            // 
            panelUnderline.BackColor = Color.FromArgb(37, 99, 235);
            panelUnderline.Location = new Point(32, 48);
            panelUnderline.Margin = new Padding(2);
            panelUnderline.Name = "panelUnderline";
            panelUnderline.Size = new Size(179, 2);
            panelUnderline.TabIndex = 4;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.FromArgb(18, 35, 63);
            panelSearch.Controls.Add(text);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Location = new Point(422, 37);
            panelSearch.Margin = new Padding(2);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(550, 60);
            panelSearch.TabIndex = 2;
            // 
            // text
            // 
            text.BackColor = Color.FromArgb(18, 35, 63);
            text.BorderStyle = BorderStyle.None;
            text.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            text.ForeColor = SystemColors.Window;
            text.Location = new Point(69, 19);
            text.Margin = new Padding(2);
            text.Name = "text";
            text.PlaceholderText = "Search...";
            text.Size = new Size(467, 22);
            text.TabIndex = 4;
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
            btnSearch.Location = new Point(15, 3);
            btnSearch.Margin = new Padding(0, 0, 0, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Padding = new Padding(11, 19, 11, 19);
            btnSearch.Size = new Size(41, 43);
            btnSearch.TabIndex = 9;
            btnSearch.TextAlign = ContentAlignment.BottomCenter;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // panelSidebar
            // 
            panelSidebar.Controls.Add(flowSideBar);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 112);
            panelSidebar.Margin = new Padding(2);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(220, 589);
            panelSidebar.TabIndex = 1;
            panelSidebar.Paint += panel1_Paint;
            // 
            // flowSideBar
            // 
            flowSideBar.BackColor = Color.FromArgb(18, 35, 63);
            flowSideBar.Controls.Add(tableLayoutPanel1);
            flowSideBar.FlowDirection = FlowDirection.TopDown;
            flowSideBar.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            flowSideBar.Location = new Point(50, 28);
            flowSideBar.Margin = new Padding(0);
            flowSideBar.Name = "flowSideBar";
            flowSideBar.Padding = new Padding(11, 14, 17, 10);
            flowSideBar.Size = new Size(100, 407);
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
            tableLayoutPanel1.Controls.Add(btnBookmarks, 0, 4);
            tableLayoutPanel1.Controls.Add(btnFavorite, 0, 3);
            tableLayoutPanel1.Controls.Add(btnHome, 0, 1);
            tableLayoutPanel1.Controls.Add(btnAdd, 0, 2);
            tableLayoutPanel1.Location = new Point(13, 16);
            tableLayoutPanel1.Margin = new Padding(2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(74, 378);
            tableLayoutPanel1.TabIndex = 2;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // btnCollections
            // 
            btnCollections.BackColor = Color.FromArgb(18, 35, 63);
            btnCollections.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnCollections.FlatAppearance.BorderSize = 0;
            btnCollections.FlatStyle = FlatStyle.Flat;
            btnCollections.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCollections.ForeColor = SystemColors.Control;
            btnCollections.Image = (Image)resources.GetObject("btnCollections.Image");
            btnCollections.Location = new Point(0, 294);
            btnCollections.Margin = new Padding(0, 0, 0, 29);
            btnCollections.Name = "btnCollections";
            btnCollections.Padding = new Padding(11, 19, 11, 19);
            btnCollections.Size = new Size(74, 38);
            btnCollections.TabIndex = 11;
            btnCollections.UseVisualStyleBackColor = false;
            // 
            // btnBookmarks
            // 
            btnBookmarks.BackColor = Color.FromArgb(18, 35, 63);
            btnBookmarks.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnBookmarks.FlatAppearance.BorderSize = 0;
            btnBookmarks.FlatStyle = FlatStyle.Flat;
            btnBookmarks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBookmarks.ForeColor = SystemColors.Control;
            btnBookmarks.Image = (Image)resources.GetObject("btnBookmarks.Image");
            btnBookmarks.Location = new Point(0, 224);
            btnBookmarks.Margin = new Padding(0, 0, 0, 29);
            btnBookmarks.Name = "btnBookmarks";
            btnBookmarks.Padding = new Padding(11, 19, 11, 19);
            btnBookmarks.Size = new Size(74, 38);
            btnBookmarks.TabIndex = 10;
            btnBookmarks.UseVisualStyleBackColor = false;
            btnBookmarks.Click += btnBookmarks_Click;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.FromArgb(18, 35, 63);
            btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorite.ForeColor = SystemColors.Control;
            btnFavorite.Image = (Image)resources.GetObject("btnFavorite.Image");
            btnFavorite.Location = new Point(0, 154);
            btnFavorite.Margin = new Padding(0, 0, 0, 29);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Padding = new Padding(11, 19, 11, 19);
            btnFavorite.Size = new Size(74, 38);
            btnFavorite.TabIndex = 12;
            btnFavorite.UseVisualStyleBackColor = false;
            btnFavorite.Click += btnFavorite_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(18, 35, 63);
            btnHome.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = SystemColors.Control;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.Location = new Point(0, 14);
            btnHome.Margin = new Padding(0, 0, 0, 29);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(11, 19, 11, 19);
            btnHome.Size = new Size(74, 38);
            btnHome.TabIndex = 8;
            btnHome.TextAlign = ContentAlignment.BottomCenter;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(18, 35, 63);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.Control;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.Location = new Point(0, 84);
            btnAdd.Margin = new Padding(0, 0, 0, 29);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(11, 19, 11, 19);
            btnAdd.Size = new Size(74, 38);
            btnAdd.TabIndex = 9;
            btnAdd.TextImageRelation = TextImageRelation.ImageAboveText;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // panelTop
            // 
            panelTop.AccessibleRole = AccessibleRole.SplitButton;
            panelTop.Controls.Add(labelAppName);
            panelTop.Controls.Add(panelSearch);
            panelTop.Controls.Add(picLogo);
            panelTop.Controls.Add(btnProfile);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(2);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(10, 7, 10, 7);
            panelTop.Size = new Size(1284, 112);
            panelTop.TabIndex = 2;
            panelTop.Paint += panelTop_Paint_2;
            // 
            // labelAppName
            // 
            labelAppName.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAppName.ForeColor = SystemColors.ControlLight;
            labelAppName.Location = new Point(137, 59);
            labelAppName.Margin = new Padding(2, 0, 2, 0);
            labelAppName.Name = "labelAppName";
            labelAppName.Size = new Size(127, 38);
            labelAppName.TabIndex = 2;
            labelAppName.Text = "Hachimi";
            labelAppName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(66, 40);
            picLogo.Margin = new Padding(2);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(67, 58);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // btnProfile
            // 
            btnProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProfile.BackColor = Color.FromArgb(11, 23, 48);
            btnProfile.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnProfile.ForeColor = SystemColors.Control;
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.Location = new Point(1190, 37);
            btnProfile.Margin = new Padding(2);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(74, 60);
            btnProfile.TabIndex = 7;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click_1;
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
        private Button btnProfile;
        private FlowLayoutPanel flowSideBar;
        private Button btnHome;
        private Button btnAdd;
        private Button btnBookmarks;
        private Button btnCollections;
        private TableLayoutPanel tableLayoutPanel1;
        private Button btnFavorite;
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
        private FlowLayoutPanel flowSections;
    }
}