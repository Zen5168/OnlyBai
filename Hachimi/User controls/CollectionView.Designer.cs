namespace Hachimi.User_controls
{
    partial class CollectionView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CollectionView));
            panelHeader = new Panel();
            labelDescription = new Label();
            labelName = new Label();
            tableButtons = new TableLayoutPanel();
            buttonDelete = new Button();
            buttonEdit = new Button();
            panelBooksBar = new Panel();
            panelButton = new Panel();
            buttonAddBooks = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            labelFilter4 = new Button();
            labelFilter3 = new Button();
            labelFilter2 = new Button();
            labelFilter1 = new Button();
            flowBooks = new FlowLayoutPanel();
            panelEmpty = new Panel();
            flowLayoutEmpty = new FlowLayoutPanel();
            labelEmpty = new Label();
            label1 = new Label();
            buttonAdd = new Button();
            panelHeader.SuspendLayout();
            tableButtons.SuspendLayout();
            panelBooksBar.SuspendLayout();
            panelButton.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelEmpty.SuspendLayout();
            flowLayoutEmpty.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(labelDescription);
            panelHeader.Controls.Add(labelName);
            panelHeader.Controls.Add(tableButtons);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(30, 20, 0, 0);
            panelHeader.Size = new Size(1000, 160);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // labelDescription
            // 
            labelDescription.Dock = DockStyle.Left;
            labelDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.ForeColor = SystemColors.Window;
            labelDescription.Location = new Point(30, 64);
            labelDescription.Name = "labelDescription";
            labelDescription.Padding = new Padding(0, 8, 0, 0);
            labelDescription.Size = new Size(627, 96);
            labelDescription.TabIndex = 2;
            labelDescription.Text = resources.GetString("labelDescription.Text");
            labelDescription.Click += labelDescription_Click;
            // 
            // labelName
            // 
            labelName.Dock = DockStyle.Top;
            labelName.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.Window;
            labelName.Location = new Point(30, 20);
            labelName.Name = "labelName";
            labelName.Size = new Size(688, 44);
            labelName.TabIndex = 1;
            labelName.Text = "Collection Name";
            labelName.TextAlign = ContentAlignment.MiddleLeft;
            labelName.Click += label1_Click;
            // 
            // tableButtons
            // 
            tableButtons.AutoSize = true;
            tableButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableButtons.ColumnCount = 2;
            tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableButtons.Controls.Add(buttonDelete, 1, 0);
            tableButtons.Controls.Add(buttonEdit, 0, 0);
            tableButtons.Dock = DockStyle.Right;
            tableButtons.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tableButtons.Location = new Point(718, 20);
            tableButtons.Margin = new Padding(0, 0, 10, 0);
            tableButtons.Name = "tableButtons";
            tableButtons.Padding = new Padding(10, 16, 10, 16);
            tableButtons.RowCount = 1;
            tableButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableButtons.Size = new Size(282, 140);
            tableButtons.TabIndex = 9;
            tableButtons.Paint += tableButtons_Paint;
            // 
            // buttonDelete
            // 
            buttonDelete.BackColor = Color.FromArgb(18, 35, 63);
            buttonDelete.Dock = DockStyle.Top;
            buttonDelete.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonDelete.FlatAppearance.BorderSize = 0;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.ForeColor = SystemColors.ControlLightLight;
            buttonDelete.Image = (Image)resources.GetObject("buttonDelete.Image");
            buttonDelete.ImageAlign = ContentAlignment.MiddleLeft;
            buttonDelete.Location = new Point(141, 16);
            buttonDelete.Margin = new Padding(0, 0, 10, 0);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Padding = new Padding(16, 4, 0, 4);
            buttonDelete.Size = new Size(121, 40);
            buttonDelete.TabIndex = 8;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonEdit
            // 
            buttonEdit.BackColor = Color.FromArgb(66, 135, 245);
            buttonEdit.Dock = DockStyle.Top;
            buttonEdit.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonEdit.FlatAppearance.BorderSize = 0;
            buttonEdit.FlatStyle = FlatStyle.Flat;
            buttonEdit.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonEdit.ForeColor = SystemColors.ControlLightLight;
            buttonEdit.Image = (Image)resources.GetObject("buttonEdit.Image");
            buttonEdit.ImageAlign = ContentAlignment.MiddleLeft;
            buttonEdit.Location = new Point(10, 16);
            buttonEdit.Margin = new Padding(0, 0, 10, 0);
            buttonEdit.Name = "buttonEdit";
            buttonEdit.Padding = new Padding(16, 4, 0, 4);
            buttonEdit.Size = new Size(121, 40);
            buttonEdit.TabIndex = 8;
            buttonEdit.Text = "Edit";
            buttonEdit.UseVisualStyleBackColor = false;
            // 
            // panelBooksBar
            // 
            panelBooksBar.Controls.Add(panelButton);
            panelBooksBar.Controls.Add(tableLayoutPanel1);
            panelBooksBar.Dock = DockStyle.Top;
            panelBooksBar.Location = new Point(0, 160);
            panelBooksBar.Name = "panelBooksBar";
            panelBooksBar.Padding = new Padding(30, 0, 0, 0);
            panelBooksBar.Size = new Size(1000, 64);
            panelBooksBar.TabIndex = 1;
            // 
            // panelButton
            // 
            panelButton.Controls.Add(buttonAddBooks);
            panelButton.Dock = DockStyle.Right;
            panelButton.Location = new Point(800, 0);
            panelButton.Name = "panelButton";
            panelButton.Size = new Size(200, 64);
            panelButton.TabIndex = 10;
            // 
            // buttonAddBooks
            // 
            buttonAddBooks.Anchor = AnchorStyles.None;
            buttonAddBooks.BackColor = Color.FromArgb(66, 135, 245);
            buttonAddBooks.BackgroundImageLayout = ImageLayout.Center;
            buttonAddBooks.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonAddBooks.FlatAppearance.BorderSize = 0;
            buttonAddBooks.FlatStyle = FlatStyle.Flat;
            buttonAddBooks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAddBooks.ForeColor = SystemColors.ControlLightLight;
            buttonAddBooks.Image = (Image)resources.GetObject("buttonAddBooks.Image");
            buttonAddBooks.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAddBooks.Location = new Point(25, 13);
            buttonAddBooks.Margin = new Padding(0, 0, 10, 0);
            buttonAddBooks.Name = "buttonAddBooks";
            buttonAddBooks.Padding = new Padding(16, 4, 4, 8);
            buttonAddBooks.Size = new Size(165, 40);
            buttonAddBooks.TabIndex = 9;
            buttonAddBooks.Text = "Add Entry";
            buttonAddBooks.UseVisualStyleBackColor = false;
            buttonAddBooks.Click += button4_Click;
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
            labelFilter4.Click += labelFilter4_Click;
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
            labelFilter3.Click += labelFilter3_Click;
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
            labelFilter1.Click += labelFilter1_Click;
            // 
            // flowBooks
            // 
            flowBooks.AutoScroll = true;
            flowBooks.Dock = DockStyle.Fill;
            flowBooks.Location = new Point(0, 224);
            flowBooks.Name = "flowBooks";
            flowBooks.Padding = new Padding(30, 0, 10, 30);
            flowBooks.Size = new Size(1000, 476);
            flowBooks.TabIndex = 2;
            flowBooks.Paint += flowBooks_Paint;
            // 
            // panelEmpty
            // 
            panelEmpty.Controls.Add(flowLayoutEmpty);
            panelEmpty.Dock = DockStyle.Fill;
            panelEmpty.Location = new Point(0, 224);
            panelEmpty.Name = "panelEmpty";
            panelEmpty.Size = new Size(1000, 476);
            panelEmpty.TabIndex = 0;
            panelEmpty.Paint += panelEmpty_Paint;
            // 
            // flowLayoutEmpty
            // 
            flowLayoutEmpty.Controls.Add(labelEmpty);
            flowLayoutEmpty.Controls.Add(label1);
            flowLayoutEmpty.Controls.Add(buttonAdd);
            flowLayoutEmpty.FlowDirection = FlowDirection.TopDown;
            flowLayoutEmpty.Location = new Point(421, 79);
            flowLayoutEmpty.Name = "flowLayoutEmpty";
            flowLayoutEmpty.Padding = new Padding(16, 24, 16, 24);
            flowLayoutEmpty.Size = new Size(419, 187);
            flowLayoutEmpty.TabIndex = 10;
            flowLayoutEmpty.Paint += flowLayoutEmpty_Paint;
            // 
            // labelEmpty
            // 
            labelEmpty.Anchor = AnchorStyles.Top;
            labelEmpty.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmpty.ForeColor = SystemColors.ScrollBar;
            labelEmpty.Location = new Point(112, 24);
            labelEmpty.Margin = new Padding(3, 0, 3, 8);
            labelEmpty.Name = "labelEmpty";
            labelEmpty.Size = new Size(154, 30);
            labelEmpty.TabIndex = 1;
            labelEmpty.Text = "No entries yet";
            labelEmpty.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ScrollBar;
            label1.Location = new Point(19, 62);
            label1.Margin = new Padding(3, 0, 3, 20);
            label1.Name = "label1";
            label1.Size = new Size(340, 21);
            label1.TabIndex = 2;
            label1.Text = "Add your first entry to this collection";
            label1.TextAlign = ContentAlignment.TopCenter;
            label1.Click += label1_Click_1;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Top;
            buttonAdd.BackColor = Color.FromArgb(66, 135, 245);
            buttonAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonAdd.FlatAppearance.BorderSize = 0;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.ForeColor = SystemColors.ControlLightLight;
            buttonAdd.Image = (Image)resources.GetObject("buttonAdd.Image");
            buttonAdd.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAdd.Location = new Point(128, 103);
            buttonAdd.Margin = new Padding(0, 0, 10, 0);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Padding = new Padding(16, 4, 0, 4);
            buttonAdd.Size = new Size(112, 40);
            buttonAdd.TabIndex = 9;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // CollectionView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(panelEmpty);
            Controls.Add(flowBooks);
            Controls.Add(panelBooksBar);
            Controls.Add(panelHeader);
            Name = "CollectionView";
            Size = new Size(1000, 700);
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            tableButtons.ResumeLayout(false);
            panelBooksBar.ResumeLayout(false);
            panelButton.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelEmpty.ResumeLayout(false);
            flowLayoutEmpty.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelBooksBar;
        private FlowLayoutPanel flowBooks;
        private Panel panelEmpty;
        private Label labelName;
        private Label labelDescription;
        private Button buttonEdit;
        private Button buttonDelete;
        private TableLayoutPanel tableButtons;
        private TableLayoutPanel tableLayoutPanel1;
        private Button buttonAddBooks;
        private Button button3;
        private Button button2;
        private Button labelGenre2;
        private Button labelGenre1;
        private Button labelGenre3;
        private Button labelFilter1;
        private Button labelFilter2;
        private Button labelFilter3;
        private Button labelFilter4;
        private Panel panelButton;
        private Label labelEmpty;
        private Label label1;
        private Button buttonAdd;
        private FlowLayoutPanel flowLayoutEmpty;
    }
}
