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
            panelBanner = new Panel();
            labelDescription = new Label();
            panelInfo = new TableLayoutPanel();
            status = new Label();
            releaseDate = new Label();
            authorName = new Label();
            labelAuthor = new Label();
            labelRelease = new Label();
            labelStatus = new Label();
            btnBookmark = new Button();
            btnFavorite = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            labelGenre3 = new Button();
            labelGenre2 = new Button();
            labelGenre1 = new Button();
            btnAdd = new Button();
            picCover = new PictureBox();
            panel1 = new Panel();
            LabelTtile = new Label();
            panelBanner.SuspendLayout();
            panelInfo.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panelBanner
            // 
            panelBanner.Anchor = AnchorStyles.None;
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
            panelBanner.Location = new Point(3, 3);
            panelBanner.Name = "panelBanner";
            panelBanner.Padding = new Padding(0, 0, 0, 24);
            panelBanner.Size = new Size(1367, 818);
            panelBanner.TabIndex = 0;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.ForeColor = SystemColors.ControlLightLight;
            labelDescription.Location = new Point(409, 608);
            labelDescription.MaximumSize = new Size(620, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(618, 125);
            labelDescription.TabIndex = 13;
            labelDescription.Text = resources.GetString("labelDescription.Text");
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
            panelInfo.Location = new Point(23, 593);
            panelInfo.Name = "panelInfo";
            panelInfo.RowCount = 3;
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            panelInfo.Size = new Size(365, 181);
            panelInfo.TabIndex = 12;
            // 
            // status
            // 
            status.AutoSize = true;
            status.Font = new Font("Segoe UI", 10F);
            status.ForeColor = SystemColors.ControlLightLight;
            status.Location = new Point(164, 120);
            status.Name = "status";
            status.Padding = new Padding(0, 0, 0, 24);
            status.Size = new Size(114, 52);
            status.TabIndex = 18;
            status.Text = "Placeholder";
            // 
            // releaseDate
            // 
            releaseDate.AutoSize = true;
            releaseDate.Font = new Font("Segoe UI", 10F);
            releaseDate.ForeColor = SystemColors.ControlLightLight;
            releaseDate.Location = new Point(164, 60);
            releaseDate.Name = "releaseDate";
            releaseDate.Padding = new Padding(0, 0, 0, 24);
            releaseDate.Size = new Size(114, 52);
            releaseDate.TabIndex = 17;
            releaseDate.Text = "Placeholder";
            // 
            // authorName
            // 
            authorName.AutoSize = true;
            authorName.Font = new Font("Segoe UI", 10F);
            authorName.ForeColor = SystemColors.ControlLightLight;
            authorName.Location = new Point(164, 0);
            authorName.Name = "authorName";
            authorName.Padding = new Padding(0, 0, 0, 24);
            authorName.Size = new Size(114, 52);
            authorName.TabIndex = 16;
            authorName.Text = "Placeholder";
            // 
            // labelAuthor
            // 
            labelAuthor.AutoSize = true;
            labelAuthor.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelAuthor.ForeColor = SystemColors.ControlLightLight;
            labelAuthor.Location = new Point(3, 0);
            labelAuthor.Name = "labelAuthor";
            labelAuthor.Padding = new Padding(0, 0, 0, 24);
            labelAuthor.Size = new Size(89, 54);
            labelAuthor.TabIndex = 13;
            labelAuthor.Text = "Author:";
            // 
            // labelRelease
            // 
            labelRelease.AutoSize = true;
            labelRelease.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelRelease.ForeColor = SystemColors.ControlLightLight;
            labelRelease.Location = new Point(3, 60);
            labelRelease.Name = "labelRelease";
            labelRelease.Padding = new Padding(0, 0, 0, 24);
            labelRelease.Size = new Size(152, 54);
            labelRelease.TabIndex = 14;
            labelRelease.Text = "Release Date :";
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            labelStatus.ForeColor = SystemColors.ControlLightLight;
            labelStatus.Location = new Point(3, 120);
            labelStatus.Name = "labelStatus";
            labelStatus.Padding = new Padding(0, 0, 0, 24);
            labelStatus.Size = new Size(78, 54);
            labelStatus.TabIndex = 15;
            labelStatus.Text = "Status:";
            // 
            // btnBookmark
            // 
            btnBookmark.BackColor = Color.FromArgb(18, 35, 63);
            btnBookmark.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnBookmark.FlatAppearance.BorderSize = 0;
            btnBookmark.FlatStyle = FlatStyle.Flat;
            btnBookmark.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBookmark.ForeColor = SystemColors.ControlLightLight;
            btnBookmark.Image = (Image)resources.GetObject("btnBookmark.Image");
            btnBookmark.Location = new Point(809, 498);
            btnBookmark.Name = "btnBookmark";
            btnBookmark.Size = new Size(70, 65);
            btnBookmark.TabIndex = 11;
            btnBookmark.UseVisualStyleBackColor = false;
            // 
            // btnFavorite
            // 
            btnFavorite.BackColor = Color.FromArgb(18, 35, 63);
            btnFavorite.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnFavorite.FlatAppearance.BorderSize = 0;
            btnFavorite.FlatStyle = FlatStyle.Flat;
            btnFavorite.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnFavorite.ForeColor = SystemColors.ControlLightLight;
            btnFavorite.Image = (Image)resources.GetObject("btnFavorite.Image");
            btnFavorite.Location = new Point(726, 498);
            btnFavorite.Name = "btnFavorite";
            btnFavorite.Size = new Size(70, 65);
            btnFavorite.TabIndex = 10;
            btnFavorite.UseVisualStyleBackColor = false;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(labelGenre3, 2, 0);
            tableLayoutPanel1.Controls.Add(labelGenre2, 1, 0);
            tableLayoutPanel1.Controls.Add(labelGenre1, 0, 0);
            tableLayoutPanel1.Location = new Point(409, 414);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(406, 62);
            tableLayoutPanel1.TabIndex = 9;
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
            labelGenre3.Location = new Point(278, 14);
            labelGenre3.Margin = new Padding(8, 8, 0, 8);
            labelGenre3.Name = "labelGenre3";
            labelGenre3.Size = new Size(113, 33);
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
            labelGenre2.Location = new Point(143, 14);
            labelGenre2.Margin = new Padding(8, 8, 0, 8);
            labelGenre2.Name = "labelGenre2";
            labelGenre2.Size = new Size(112, 33);
            labelGenre2.TabIndex = 9;
            labelGenre2.Text = "Placeholder";
            labelGenre2.UseVisualStyleBackColor = false;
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
            labelGenre1.Location = new Point(8, 14);
            labelGenre1.Margin = new Padding(8, 8, 0, 8);
            labelGenre1.Name = "labelGenre1";
            labelGenre1.Size = new Size(112, 33);
            labelGenre1.TabIndex = 8;
            labelGenre1.Text = "Placeholder";
            labelGenre1.UseVisualStyleBackColor = false;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ControlLightLight;
            btnAdd.Location = new Point(417, 498);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(293, 65);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add to Collection";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // picCover
            // 
            picCover.BackColor = Color.FromArgb(18, 35, 63);
            picCover.Location = new Point(23, 121);
            picCover.Name = "picCover";
            picCover.Size = new Size(350, 440);
            picCover.TabIndex = 1;
            picCover.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(18, 35, 63);
            panel1.Controls.Add(LabelTtile);
            panel1.Location = new Point(12, 14);
            panel1.Name = "panel1";
            panel1.Size = new Size(1121, 373);
            panel1.TabIndex = 1;
            // 
            // LabelTtile
            // 
            LabelTtile.AutoSize = true;
            LabelTtile.BackColor = Color.Transparent;
            LabelTtile.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LabelTtile.ForeColor = SystemColors.ControlLightLight;
            LabelTtile.Location = new Point(397, 297);
            LabelTtile.Name = "LabelTtile";
            LabelTtile.Size = new Size(123, 65);
            LabelTtile.TabIndex = 0;
            LabelTtile.Text = "Title";
            // 
            // BookDetail
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(11, 23, 48);
            BackgroundImageLayout = ImageLayout.Zoom;
            Controls.Add(panelBanner);
            Name = "BookDetail";
            Size = new Size(1400, 814);
            panelBanner.ResumeLayout(false);
            panelBanner.PerformLayout();
            panelInfo.ResumeLayout(false);
            panelInfo.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelBanner;
        private PictureBox picCover;
        private Label LabelTtile;
        private Panel panel1;
        private Button btnAdd;
        private Button labelGenre1;
        private TableLayoutPanel tableLayoutPanel1;
        private Button labelGenre3;
        private Button labelGenre2;
        private Button button4;
        private Button btnFavorite;
        private Button btnBookmark;
        private TableLayoutPanel tableLayoutPanel2;
        private Label labelRelease;
        private Label labelStatus;
        private Label labelAuthor;
        private Label labelDescription;
        private Label status;
        private Label releaseDate;
        private Label authorName;
        private TableLayoutPanel panelInfo;
    }
}
