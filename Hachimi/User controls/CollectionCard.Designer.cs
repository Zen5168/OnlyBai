namespace Hachimi.User_controls
{
    partial class CollectionCard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CollectionCard));
            panelIcon = new Panel();
            btnCollections = new Button();
            tableDescription = new TableLayoutPanel();
            labelCount = new Label();
            labelName = new Label();
            panelIcon.SuspendLayout();
            tableDescription.SuspendLayout();
            SuspendLayout();
            // 
            // panelIcon
            // 
            panelIcon.BackColor = Color.FromArgb(18, 35, 63);
            panelIcon.Controls.Add(btnCollections);
            panelIcon.Dock = DockStyle.Top;
            panelIcon.Location = new Point(0, 0);
            panelIcon.Name = "panelIcon";
            panelIcon.Size = new Size(220, 209);
            panelIcon.TabIndex = 0;
            panelIcon.Paint += panelIcon_Paint;
            // 
            // btnCollections
            // 
            btnCollections.Anchor = AnchorStyles.Top;
            btnCollections.BackColor = Color.FromArgb(18, 35, 63);
            btnCollections.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            btnCollections.FlatAppearance.BorderSize = 0;
            btnCollections.FlatStyle = FlatStyle.Flat;
            btnCollections.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCollections.ForeColor = SystemColors.Control;
            btnCollections.Image = (Image)resources.GetObject("btnCollections.Image");
            btnCollections.Location = new Point(78, 75);
            btnCollections.Margin = new Padding(0);
            btnCollections.Name = "btnCollections";
            btnCollections.Size = new Size(64, 64);
            btnCollections.TabIndex = 12;
            btnCollections.UseVisualStyleBackColor = false;
            // 
            // tableDescription
            // 
            tableDescription.BackColor = Color.FromArgb(11, 23, 48);
            tableDescription.ColumnCount = 1;
            tableDescription.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableDescription.Controls.Add(labelCount, 0, 1);
            tableDescription.Controls.Add(labelName, 0, 0);
            tableDescription.Dock = DockStyle.Bottom;
            tableDescription.Location = new Point(0, 228);
            tableDescription.Name = "tableDescription";
            tableDescription.RowCount = 2;
            tableDescription.RowStyles.Add(new RowStyle(SizeType.Percent, 58.3333321F));
            tableDescription.RowStyles.Add(new RowStyle(SizeType.Percent, 41.6666679F));
            tableDescription.Size = new Size(220, 52);
            tableDescription.TabIndex = 0;
            // 
            // labelCount
            // 
            labelCount.AutoSize = true;
            labelCount.BackColor = Color.Transparent;
            labelCount.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelCount.ForeColor = SystemColors.Control;
            labelCount.Location = new Point(3, 30);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(66, 19);
            labelCount.TabIndex = 1;
            labelCount.Text = " 0 entries";
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.BackColor = Color.Transparent;
            labelName.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.Control;
            labelName.Location = new Point(3, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(131, 21);
            labelName.TabIndex = 0;
            labelName.Text = "Collection Name";
            // 
            // CollectionCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(tableDescription);
            Controls.Add(panelIcon);
            Name = "CollectionCard";
            Size = new Size(220, 280);
            Load += CollectionCard_Load;
            panelIcon.ResumeLayout(false);
            tableDescription.ResumeLayout(false);
            tableDescription.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelIcon;
        private TableLayoutPanel tableDescription;
        private Label label2;
        private Label labelName;
        private Label labelCount;
        private Button btnCollections;
        private PictureBox picCover;
    }
}
