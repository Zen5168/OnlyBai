namespace Hachimi.User_controls
{
    partial class BookDetail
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookDetail));
            panel1 = new Panel();
            LabelTtile = new Label();
            picCover = new PictureBox();
            btnAdd = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            labelGenre3 = new Button();
            labelGenre2 = new Button();
            labelGenre1 = new Button();
            btnFavorite = new Button();
            btnBookmark = new Button();
            panelInfo = new TableLayoutPanel();
            status = new Label();
            releaseDate = new Label();
            authorName = new Label();
            labelAuthor = new Label();
            labelRelease = new Label();
            labelStatus = new Label();
            labelDescription = new Label();
            panelBanner = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
            tableLayoutPanel1.SuspendLayout();
            panelInfo.SuspendLayout();
            panelBanner.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 35, 63);
            panel1.Controls.Add(LabelTtile);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1400, 236);
            panel1.TabIndex = 1;
            // 
            // LabelTtile
            // 
            LabelTtile.AutoSize = true;
            LabelTtile.BackColor = Color.Transparent;
            LabelTtile.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelTtile.ForeColor = SystemColors.ControlLightLight;
            LabelTtile.Location = new Point(278, 178);
            LabelTtile.Margin = new Padding(1, 0, 1, 0);
            LabelTtile.Name = "LabelTtile";
            LabelTtile.Size = new Size(83, 45);
            LabelTtile.TabIndex = 0;
            LabelTtile.Text = "Title";
            // 
            // picCover
            // 
            picCover.BackColor = Color.FromArgb(18, 35, 63);
            picCover.Location = new Point(16, 73);
            picCover.Margin = new Padding(1);
            picCover.Name = "picCover";
            picCover.Size = new Size(245, 264);
            picCover.TabIndex = 1;
            picCover.TabStop = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ControlLightLight;
            btnAdd.Image = (Image)resources.GetObject("btnAdd.Image");
            btnAdd.ImageAlign = ContentAlignment.MiddleLeft;
            btnAdd.Location = new Point(290, 299);
            btnAdd.Margin = new Padding(1);
            btnAdd.Name = "btnAdd";
            btnAdd.Padding = new Padding(16, 4, 8, 4);
            btnAdd.Size = new Size(223, 39);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add to Collection";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(labelGenre3, 2, 0);
            tableLayoutPanel1.Controls.Add(labelGenre2, 1, 0);
            tableLayoutPanel1.Controls.Add(labelGenre1, 0, 0);
            tableLayoutPanel1.Location = new Point(286, 248);
            tableLayoutPanel1.Margin = new Padding(1);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(295, 44);
            tableLayoutPanel1.TabIndex = 9;
            tableLayoutPanel1.Paint += tableLayoutPanel1_Paint;
            // 
            // labelGenre3
            // 
            labelGenre3.Anchor = AnchorStyles.Left;
            labelGenre3.BackColor = Color.FromArgb(18, 35, 63);
            labelGenre3.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelGenre3.FlatAppearance.BorderSize = 0;
            labelGenre3.FlatStyle = FlatStyle.Flat;
            labelGenre3.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenre3.ForeColor = SystemColors.ControlLightLight;
            labelGenre3.Location = new Point(197, 9);
            labelGenre3.Margin = new Padding(1, 1, 0, 1);
            labelGenre3.Name = "labelGenre3";
            labelGenre3.Size = new Size(80, 25);
            labelGenre3.TabIndex = 10;
            labelGenre3.Text = "Placeholder";
            labelGenre3.UseCompatibleTextRendering = true;
            labelGenre3.UseVisualStyleBackColor = false;
            // 
            // labelGenre2
            // 
            labelGenre2.Anchor = AnchorStyles.Left;
            labelGenre2.BackColor = Color.FromArgb(18, 35, 63);
            labelGenre2.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelGenre2.FlatAppearance.BorderSize = 0;
            labelGenre2.FlatStyle = FlatStyle.Flat;
            labelGenre2.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenre2.ForeColor = SystemColors.ControlLightLight;
            labelGenre2.Location = new Point(99, 9);
            labelGenre2.Margin = new Padding(1, 1, 0, 1);
            labelGenre2.Name = "labelGenre2";
            labelGenre2.Size = new Size(80, 25);
            labelGenre2.TabIndex = 9;
            labelGenre2.Text = "Placeholder";
            labelGenre2.UseVisualStyleBackColor = false;
            labelGenre2.Click += labelGenre2_Click;
            // 
            // labelGenre1
            // 
            labelGenre1.Anchor = AnchorStyles.Left;
            labelGenre1.BackColor = Color.FromArgb(18, 35, 63);
            labelGenre1.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelGenre1.FlatAppearance.BorderSize = 0;
            labelGenre1.FlatStyle = FlatStyle.Flat;
            labelGenre1.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelGenre1.ForeColor = SystemColors.ControlLightLight;
            labelGenre1.Location = new Point(3, 9);
            labelGenre1.Margin = new Padding(3, 2, 0, 2);
            labelGenre1.Name = "labelGenre1";
            labelGenre1.Size = new Size(80, 25);
            labelGenre1.TabIndex = 8;
            labelGenre1.Text = "Placeholder";
            labelGenre1.UseVisualStyleBackColor = false;
            labelGenre1.Click += labelGenre1_Click;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.FromArgb(18, 35, 63);
            btnFavorite.BackgroundImageLayout = ImageLayout.Zoom;
            btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFavorite.ForeColor = SystemColors.ControlLightLight;
            btnFavorite.Image = (Image)resources.GetObject("btnFavorite.Image");
            btnFavorite.Location = new Point(523, 299);
            btnFavorite.Margin = new Padding(1);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Size = new Size(49, 39);
            btnFavorite.TabIndex = 10;
            btnFavorite.UseVisualStyleBackColor = false;
            // 
            // btnBookmark
            // 
            btnBookmark.BackColor = Color.FromArgb(18, 35, 63);
            btnBookmark.BackgroundImageLayout = ImageLayout.Zoom;
            btnBookmark.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnBookmark.FlatAppearance.BorderSize = 0;
            btnBookmark.FlatStyle = FlatStyle.Flat;
            btnBookmark.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBookmark.ForeColor = SystemColors.ControlLightLight;
            btnBookmark.Image = (Image)resources.GetObject("btnBookmark.Image");
            btnBookmark.Location = new Point(583, 299);
            btnBookmark.Margin = new Padding(1);
            btnBookmark.Name = "btnBookmark";
            btnBookmark.Size = new Size(49, 39);
            btnBookmark.TabIndex = 11;
            btnBookmark.UseVisualStyleBackColor = false;
            // 
            // panelInfo
            // 
            panelInfo.ColumnCount = 2;
            panelInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44.35484F));
            panelInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55.64516F));
            panelInfo.Controls.Add(status, 1, 2);
            panelInfo.Controls.Add(releaseDate, 1, 1);
            panelInfo.Controls.Add(authorName, 1, 0);
            panelInfo.Controls.Add(labelAuthor, 0, 0);
            panelInfo.Controls.Add(labelRelease, 0, 1);
            panelInfo.Controls.Add(labelStatus, 0, 2);
            panelInfo.Location = new Point(16, 356);
            panelInfo.Margin = new Padding(1);
            panelInfo.Name = "panelInfo";
            panelInfo.RowCount = 3;
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 12F));
            panelInfo.Size = new Size(256, 109);
            panelInfo.TabIndex = 12;
            // 
            // status
            // 
            status.AutoSize = true;
            status.Font = new Font("Segoe UI", 10F);
            status.ForeColor = SystemColors.ControlLightLight;
            status.Location = new Point(114, 72);
            status.Margin = new Padding(1, 0, 1, 0);
            status.Name = "status";
            status.Padding = new Padding(0, 0, 0, 3);
            status.Size = new Size(79, 22);
            status.TabIndex = 18;
            status.Text = "Placeholder";
            // 
            // releaseDate
            // 
            releaseDate.AutoSize = true;
            releaseDate.Font = new Font("Segoe UI", 10F);
            releaseDate.ForeColor = SystemColors.ControlLightLight;
            releaseDate.Location = new Point(114, 36);
            releaseDate.Margin = new Padding(1, 0, 1, 0);
            releaseDate.Name = "releaseDate";
            releaseDate.Padding = new Padding(0, 0, 0, 3);
            releaseDate.Size = new Size(79, 22);
            releaseDate.TabIndex = 17;
            releaseDate.Text = "Placeholder";
            // 
            // authorName
            // 
            authorName.AutoSize = true;
            authorName.Font = new Font("Segoe UI", 10F);
            authorName.ForeColor = SystemColors.ControlLightLight;
            authorName.Location = new Point(114, 0);
            authorName.Margin = new Padding(1, 0, 1, 0);
            authorName.Name = "authorName";
            authorName.Padding = new Padding(0, 0, 0, 3);
            authorName.Size = new Size(79, 22);
            authorName.TabIndex = 16;
            authorName.Text = "Placeholder";
            // 
            // labelAuthor
            // 
            labelAuthor.AutoSize = true;
            labelAuthor.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelAuthor.ForeColor = SystemColors.ControlLightLight;
            labelAuthor.Location = new Point(1, 0);
            labelAuthor.Margin = new Padding(1, 0, 1, 0);
            labelAuthor.Name = "labelAuthor";
            labelAuthor.Padding = new Padding(0, 0, 0, 3);
            labelAuthor.Size = new Size(62, 23);
            labelAuthor.TabIndex = 13;
            labelAuthor.Text = "Author:";
            // 
            // labelRelease
            // 
            labelRelease.AutoSize = true;
            labelRelease.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelRelease.ForeColor = SystemColors.ControlLightLight;
            labelRelease.Location = new Point(1, 36);
            labelRelease.Margin = new Padding(1, 0, 1, 0);
            labelRelease.Name = "labelRelease";
            labelRelease.Padding = new Padding(0, 0, 0, 3);
            labelRelease.Size = new Size(104, 23);
            labelRelease.TabIndex = 14;
            labelRelease.Text = "Release Date :";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelStatus.ForeColor = SystemColors.ControlLightLight;
            labelStatus.Location = new Point(1, 72);
            labelStatus.Margin = new Padding(1, 0, 1, 0);
            labelStatus.Name = "labelStatus";
            labelStatus.Padding = new Padding(0, 0, 0, 3);
            labelStatus.Size = new Size(54, 23);
            labelStatus.TabIndex = 15;
            labelStatus.Text = "Status:";
            // 
            // labelDescription
            // 
            labelDescription.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.ForeColor = SystemColors.ControlLightLight;
            labelDescription.Location = new Point(290, 357);
            labelDescription.Margin = new Padding(1, 0, 1, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(555, 119);
            labelDescription.TabIndex = 13;
            labelDescription.Text = resources.GetString("labelDescription.Text");
            labelDescription.Click += labelDescription_Click;
            // 
            // panelBanner
            // 
            panelBanner.BackColor = Color.FromArgb(11, 23, 48);
            panelBanner.Controls.Add(labelDescription);
            panelBanner.Controls.Add(panelInfo);
            panelBanner.Controls.Add(btnBookmark);
            panelBanner.Controls.Add(btnFavorite);
            panelBanner.Controls.Add(tableLayoutPanel1);
            panelBanner.Controls.Add(btnAdd);
            panelBanner.Controls.Add(picCover);
            panelBanner.Controls.Add(panel1);
            panelBanner.Font = new Font("Microsoft Sans Serif", 8.25F);
            panelBanner.Location = new Point(0, 0);
            panelBanner.Margin = new Padding(1);
            panelBanner.Name = "panelBanner";
            panelBanner.Padding = new Padding(0, 0, 0, 8);
            panelBanner.Size = new Size(1400, 804);
            panelBanner.TabIndex = 0;
            panelBanner.Paint += panelBanner_Paint;
            // 
            // BookDetail
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(11, 23, 48);
            BackgroundImageLayout = ImageLayout.Zoom;
            Controls.Add(panelBanner);
            Margin = new Padding(2);
            Name = "BookDetail";
            Size = new Size(1400, 814);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            tableLayoutPanel1.ResumeLayout(false);
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            panelBanner.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button button4;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel panel1;
        private Label LabelTtile;
        private PictureBox picCover;
        private Button btnAdd;
        private TableLayoutPanel tableLayoutPanel1;
        private Button labelGenre3;
        private Button labelGenre2;
        private Button labelGenre1;
        private Button btnFavorite;
        private Button btnBookmark;
        private TableLayoutPanel panelInfo;
        private Label status;
        private Label releaseDate;
        private Label authorName;
        private Label labelAuthor;
        private Label labelRelease;
        private Label labelStatus;
        private Label labelDescription;
        private Panel panelBanner;


    }
}
