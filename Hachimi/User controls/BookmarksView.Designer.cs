namespace Hachimi.User_controls
{
    partial class BookmarksView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookmarksView));
            panelHeader = new Panel();
            labelDescription = new Label();
            labelName = new Label();
            iconBookmarks = new Button();
            panelBooksBar = new Panel();
            panelButton = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            labelFilter4 = new Button();
            labelFilter3 = new Button();
            labelFilter2 = new Button();
            labelFilter1 = new Button();
            panelEmpty = new Panel();
            flowLayoutEmpty = new FlowLayoutPanel();
            labelEmpty = new Label();
            label1 = new Label();
            buttonBrowse = new Button();
            panelHeader.SuspendLayout();
            panelBooksBar.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelEmpty.SuspendLayout();
            flowLayoutEmpty.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(labelDescription);
            panelHeader.Controls.Add(labelName);
            panelHeader.Controls.Add(iconBookmarks);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(20, 20, 30, 0);
            panelHeader.Size = new Size(1000, 97);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // labelDescription
            // 
            labelDescription.Dock = DockStyle.Left;
            labelDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.ForeColor = SystemColors.Window;
            labelDescription.Location = new Point(78, 71);
            labelDescription.Name = "labelDescription";
            labelDescription.Padding = new Padding(4, 0, 0, 0);
            labelDescription.Size = new Size(627, 26);
            labelDescription.TabIndex = 13;
            labelDescription.Text = "0 saved entries";
            // 
            // labelName
            // 
            labelName.BackColor = Color.Transparent;
            labelName.Dock = DockStyle.Top;
            labelName.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.Window;
            labelName.Location = new Point(78, 20);
            labelName.Name = "labelName";
            labelName.Padding = new Padding(0, 0, 0, 16);
            labelName.Size = new Size(892, 51);
            labelName.TabIndex = 12;
            labelName.Text = "Bookmarks";
            labelName.TextAlign = ContentAlignment.MiddleLeft;
            labelName.UseWaitCursor = true;
            labelName.Click += labelName_Click_1;
            // 
            // iconBookmarks
            // 
            iconBookmarks.BackColor = Color.Transparent;
            iconBookmarks.Dock = DockStyle.Left;
            iconBookmarks.Enabled = false;
            iconBookmarks.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            iconBookmarks.FlatAppearance.BorderSize = 0;
            iconBookmarks.FlatStyle = FlatStyle.Flat;
            iconBookmarks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            iconBookmarks.ForeColor = SystemColors.Control;
            iconBookmarks.Image = (Image)resources.GetObject("iconBookmarks.Image");
            iconBookmarks.Location = new Point(20, 20);
            iconBookmarks.Margin = new Padding(0);
            iconBookmarks.Name = "iconBookmarks";
            iconBookmarks.Padding = new Padding(0, 0, 0, 40);
            iconBookmarks.Size = new Size(58, 77);
            iconBookmarks.TabIndex = 11;
            iconBookmarks.TextAlign = ContentAlignment.MiddleRight;
            iconBookmarks.UseVisualStyleBackColor = false;
            iconBookmarks.Click += btnBookmarks_Click;
            // 
            // panelBooksBar
            // 
            panelBooksBar.Controls.Add(panelButton);
            panelBooksBar.Controls.Add(tableLayoutPanel1);
            panelBooksBar.Dock = DockStyle.Top;
            panelBooksBar.Location = new Point(0, 97);
            panelBooksBar.Name = "panelBooksBar";
            panelBooksBar.Padding = new Padding(30, 0, 0, 0);
            panelBooksBar.Size = new Size(1000, 64);
            panelBooksBar.TabIndex = 2;
            panelBooksBar.Paint += panelBooksBar_Paint;
            // 
            // panelButton
            // 
            panelButton.Dock = DockStyle.Right;
            panelButton.Location = new Point(800, 0);
            panelButton.Name = "panelButton";
            panelButton.Size = new Size(200, 64);
            panelButton.TabIndex = 10;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857141F));
            tableLayoutPanel1.Controls.Add(labelFilter4, 3, 0);
            tableLayoutPanel1.Controls.Add(labelFilter3, 2, 0);
            tableLayoutPanel1.Controls.Add(labelFilter2, 1, 0);
            tableLayoutPanel1.Controls.Add(labelFilter1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Left;
            tableLayoutPanel1.Location = new Point(30, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Size = new Size(480, 64);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // labelFilter4
            // 
            labelFilter4.Anchor = AnchorStyles.Left;
            labelFilter4.BackColor = Color.FromArgb(18, 35, 63);
            labelFilter4.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelFilter4.FlatAppearance.BorderSize = 0;
            labelFilter4.FlatStyle = FlatStyle.Flat;
            labelFilter4.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilter4.ForeColor = SystemColors.ControlLightLight;
            labelFilter4.Location = new Point(366, 16);
            labelFilter4.Margin = new Padding(6, 5, 0, 5);
            labelFilter4.Name = "labelFilter4";
            labelFilter4.Size = new Size(103, 32);
            labelFilter4.TabIndex = 12;
            labelFilter4.Text = "Placeholder";
            labelFilter4.UseVisualStyleBackColor = false;
            // 
            // labelFilter3
            // 
            labelFilter3.Anchor = AnchorStyles.Left;
            labelFilter3.BackColor = Color.FromArgb(18, 35, 63);
            labelFilter3.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelFilter3.FlatAppearance.BorderSize = 0;
            labelFilter3.FlatStyle = FlatStyle.Flat;
            labelFilter3.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilter3.ForeColor = SystemColors.ControlLightLight;
            labelFilter3.Location = new Point(246, 16);
            labelFilter3.Margin = new Padding(6, 5, 0, 5);
            labelFilter3.Name = "labelFilter3";
            labelFilter3.Size = new Size(103, 32);
            labelFilter3.TabIndex = 11;
            labelFilter3.Text = "Placeholder";
            labelFilter3.UseVisualStyleBackColor = false;
            // 
            // labelFilter2
            // 
            labelFilter2.Anchor = AnchorStyles.Left;
            labelFilter2.BackColor = Color.FromArgb(18, 35, 63);
            labelFilter2.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelFilter2.FlatAppearance.BorderSize = 0;
            labelFilter2.FlatStyle = FlatStyle.Flat;
            labelFilter2.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilter2.ForeColor = SystemColors.ControlLightLight;
            labelFilter2.Location = new Point(126, 16);
            labelFilter2.Margin = new Padding(6, 5, 0, 5);
            labelFilter2.Name = "labelFilter2";
            labelFilter2.Size = new Size(103, 32);
            labelFilter2.TabIndex = 10;
            labelFilter2.Text = "Placeholder";
            labelFilter2.UseVisualStyleBackColor = false;
            // 
            // labelFilter1
            // 
            labelFilter1.Anchor = AnchorStyles.Left;
            labelFilter1.BackColor = Color.FromArgb(18, 35, 63);
            labelFilter1.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelFilter1.FlatAppearance.BorderSize = 0;
            labelFilter1.FlatStyle = FlatStyle.Flat;
            labelFilter1.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelFilter1.ForeColor = SystemColors.ControlLightLight;
            labelFilter1.Location = new Point(6, 16);
            labelFilter1.Margin = new Padding(6, 5, 0, 5);
            labelFilter1.Name = "labelFilter1";
            labelFilter1.Size = new Size(103, 32);
            labelFilter1.TabIndex = 9;
            labelFilter1.Text = "Placeholder";
            labelFilter1.UseVisualStyleBackColor = false;
            // 
            // panelEmpty
            // 
            panelEmpty.Controls.Add(flowLayoutEmpty);
            panelEmpty.Dock = DockStyle.Fill;
            panelEmpty.Location = new Point(0, 161);
            panelEmpty.Name = "panelEmpty";
            panelEmpty.Size = new Size(1000, 539);
            panelEmpty.TabIndex = 3;
            panelEmpty.Paint += panelEmpty_Paint;
            // 
            // flowLayoutEmpty
            // 
            flowLayoutEmpty.Anchor = AnchorStyles.Top;
            flowLayoutEmpty.Controls.Add(labelEmpty);
            flowLayoutEmpty.Controls.Add(label1);
            flowLayoutEmpty.Controls.Add(buttonBrowse);
            flowLayoutEmpty.FlowDirection = FlowDirection.TopDown;
            flowLayoutEmpty.Location = new Point(415, 90);
            flowLayoutEmpty.Name = "flowLayoutEmpty";
            flowLayoutEmpty.Padding = new Padding(16, 24, 16, 24);
            flowLayoutEmpty.Size = new Size(389, 204);
            flowLayoutEmpty.TabIndex = 10;
            // 
            // labelEmpty
            // 
            labelEmpty.Anchor = AnchorStyles.Top;
            labelEmpty.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmpty.ForeColor = Color.DarkGray;
            labelEmpty.Location = new Point(81, 24);
            labelEmpty.Margin = new Padding(3, 0, 3, 8);
            labelEmpty.Name = "labelEmpty";
            labelEmpty.Size = new Size(216, 30);
            labelEmpty.TabIndex = 1;
            labelEmpty.Text = "No bookmarks yet";
            labelEmpty.TextAlign = ContentAlignment.TopCenter;
            labelEmpty.Click += labelEmpty_Click;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGray;
            label1.Location = new Point(19, 62);
            label1.Margin = new Padding(3, 0, 3, 20);
            label1.Name = "label1";
            label1.Size = new Size(340, 46);
            label1.TabIndex = 2;
            label1.Text = "Tap the bookmark icon on any book to save it here";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click;
            // 
            // buttonBrowse
            // 
            buttonBrowse.Anchor = AnchorStyles.Top;
            buttonBrowse.BackColor = Color.FromArgb(66, 135, 245);
            buttonBrowse.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonBrowse.FlatAppearance.BorderSize = 0;
            buttonBrowse.FlatStyle = FlatStyle.Flat;
            buttonBrowse.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBrowse.ForeColor = SystemColors.ControlLightLight;
            buttonBrowse.ImageAlign = ContentAlignment.MiddleLeft;
            buttonBrowse.Location = new Point(109, 128);
            buttonBrowse.Margin = new Padding(0, 0, 10, 0);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Padding = new Padding(0, 4, 0, 4);
            buttonBrowse.Size = new Size(150, 40);
            buttonBrowse.TabIndex = 9;
            buttonBrowse.Text = "Browse Now";
            buttonBrowse.UseVisualStyleBackColor = false;
            buttonBrowse.Click += buttonAdd_Click;
            // 
            // BookmarksView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(panelEmpty);
            Controls.Add(panelBooksBar);
            Controls.Add(panelHeader);
            Name = "BookmarksView";
            Size = new Size(1000, 700);
            Load += BookmarksView_Load;
            panelHeader.ResumeLayout(false);
            panelBooksBar.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelEmpty.ResumeLayout(false);
            flowLayoutEmpty.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelBooksBar;
        private Panel panelButton;
        private TableLayoutPanel tableLayoutPanel1;
        private Button labelGenre4;
        private Button labelGenre3;
        private Button labelGenre2;
        private Button labelFilter1;
        private Button labelFilter2;
        private Button labelFilter3;
        private Button labelFilter4;
        private Label labelName;
        private Label labelDescription;
        private Button iconBookmarks;
        private Panel panelEmpty;
        private FlowLayoutPanel flowLayoutEmpty;
        private Label labelEmpty;
        private Label label1;
        private Button buttonBrowse;
    }
}
