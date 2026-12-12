namespace Hachimi.User_controls
{
    partial class CollectionsView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CollectionsView));
            panelHeader = new Panel();
            labelDescription = new Label();
            panelInnerHeader = new FlowLayoutPanel();
            labelName = new Label();
            buttonAdd = new Button();
            labelBookmarks = new Button();
            panelEmpty = new Panel();
            flowLayoutEmpty = new FlowLayoutPanel();
            labelEmpty = new Label();
            label1 = new Label();
            buttonCreate = new Button();
            panelHeader.SuspendLayout();
            panelInnerHeader.SuspendLayout();
            panelEmpty.SuspendLayout();
            flowLayoutEmpty.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.Controls.Add(labelDescription);
            panelHeader.Controls.Add(panelInnerHeader);
            panelHeader.Controls.Add(labelBookmarks);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(20, 20, 30, 0);
            panelHeader.Size = new Size(1000, 116);
            panelHeader.TabIndex = 2;
            panelHeader.Paint += panelHeader_Paint_2;
            // 
            // labelDescription
            // 
            labelDescription.BackColor = Color.Transparent;
            labelDescription.Dock = DockStyle.Left;
            labelDescription.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDescription.ForeColor = SystemColors.Window;
            labelDescription.Location = new Point(78, 74);
            labelDescription.Name = "labelDescription";
            labelDescription.Padding = new Padding(4, 0, 0, 0);
            labelDescription.Size = new Size(627, 42);
            labelDescription.TabIndex = 13;
            labelDescription.Text = "0 collections";
            // 
            // panelInnerHeader
            // 
            panelInnerHeader.Controls.Add(labelName);
            panelInnerHeader.Controls.Add(buttonAdd);
            panelInnerHeader.Dock = DockStyle.Top;
            panelInnerHeader.Location = new Point(78, 20);
            panelInnerHeader.Name = "panelInnerHeader";
            panelInnerHeader.Size = new Size(892, 54);
            panelInnerHeader.TabIndex = 3;
            panelInnerHeader.Paint += flowLayoutPanel1_Paint;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Dock = DockStyle.Top;
            labelName.Font = new Font("Segoe UI Semibold", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.Window;
            labelName.Location = new Point(0, 8);
            labelName.Margin = new Padding(0, 8, 521, 0);
            labelName.Name = "labelName";
            labelName.Size = new Size(152, 37);
            labelName.TabIndex = 13;
            labelName.Text = "Collections";
            labelName.TextAlign = ContentAlignment.MiddleLeft;
            labelName.UseWaitCursor = true;
            labelName.Click += label1_Click_1;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = Color.FromArgb(66, 135, 245);
            buttonAdd.BackgroundImageLayout = ImageLayout.Center;
            buttonAdd.Dock = DockStyle.Top;
            buttonAdd.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonAdd.FlatAppearance.BorderSize = 0;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonAdd.ForeColor = SystemColors.ControlLightLight;
            buttonAdd.Image = (Image)resources.GetObject("buttonAdd.Image");
            buttonAdd.ImageAlign = ContentAlignment.MiddleLeft;
            buttonAdd.Location = new Point(673, 10);
            buttonAdd.Margin = new Padding(0, 10, 10, 0);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Padding = new Padding(16, 4, 4, 8);
            buttonAdd.Size = new Size(204, 37);
            buttonAdd.TabIndex = 15;
            buttonAdd.Text = "Add Collection";
            buttonAdd.UseVisualStyleBackColor = false;
            buttonAdd.Click += button1_Click;
            // 
            // labelBookmarks
            // 
            labelBookmarks.BackColor = Color.Transparent;
            labelBookmarks.Dock = DockStyle.Left;
            labelBookmarks.Enabled = false;
            labelBookmarks.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            labelBookmarks.FlatAppearance.BorderSize = 0;
            labelBookmarks.FlatStyle = FlatStyle.Flat;
            labelBookmarks.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelBookmarks.ForeColor = SystemColors.Control;
            labelBookmarks.Image = (Image)resources.GetObject("labelBookmarks.Image");
            labelBookmarks.Location = new Point(20, 20);
            labelBookmarks.Margin = new Padding(0);
            labelBookmarks.Name = "labelBookmarks";
            labelBookmarks.Padding = new Padding(0, 0, 0, 40);
            labelBookmarks.Size = new Size(58, 96);
            labelBookmarks.TabIndex = 11;
            labelBookmarks.TextAlign = ContentAlignment.MiddleRight;
            labelBookmarks.UseVisualStyleBackColor = false;
            labelBookmarks.Click += labelBookmarks_Click;
            // 
            // panelEmpty
            // 
            panelEmpty.Controls.Add(flowLayoutEmpty);
            panelEmpty.Dock = DockStyle.Fill;
            panelEmpty.Location = new Point(0, 116);
            panelEmpty.Name = "panelEmpty";
            panelEmpty.Size = new Size(1000, 584);
            panelEmpty.TabIndex = 3;
            // 
            // flowLayoutEmpty
            // 
            flowLayoutEmpty.Controls.Add(labelEmpty);
            flowLayoutEmpty.Controls.Add(label1);
            flowLayoutEmpty.Controls.Add(buttonCreate);
            flowLayoutEmpty.FlowDirection = FlowDirection.TopDown;
            flowLayoutEmpty.Location = new Point(324, 118);
            flowLayoutEmpty.Name = "flowLayoutEmpty";
            flowLayoutEmpty.Padding = new Padding(16, 24, 16, 24);
            flowLayoutEmpty.Size = new Size(419, 187);
            flowLayoutEmpty.TabIndex = 10;
            // 
            // labelEmpty
            // 
            labelEmpty.Anchor = AnchorStyles.Top;
            labelEmpty.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelEmpty.ForeColor = SystemColors.ScrollBar;
            labelEmpty.Location = new Point(89, 24);
            labelEmpty.Margin = new Padding(3, 0, 3, 8);
            labelEmpty.Name = "labelEmpty";
            labelEmpty.Size = new Size(199, 30);
            labelEmpty.TabIndex = 1;
            labelEmpty.Text = "No collections yet";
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
            label1.Text = "Create your first collection";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // buttonCreate
            // 
            buttonCreate.Anchor = AnchorStyles.Top;
            buttonCreate.BackColor = Color.FromArgb(66, 135, 245);
            buttonCreate.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonCreate.FlatAppearance.BorderSize = 0;
            buttonCreate.FlatStyle = FlatStyle.Flat;
            buttonCreate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCreate.ForeColor = SystemColors.ControlLightLight;
            buttonCreate.Image = (Image)resources.GetObject("buttonCreate.Image");
            buttonCreate.ImageAlign = ContentAlignment.MiddleLeft;
            buttonCreate.Location = new Point(112, 103);
            buttonCreate.Margin = new Padding(0, 0, 10, 0);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Padding = new Padding(16, 4, 0, 4);
            buttonCreate.Size = new Size(144, 40);
            buttonCreate.TabIndex = 9;
            buttonCreate.Text = "Create";
            buttonCreate.UseVisualStyleBackColor = false;
            // 
            // CollectionsView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(panelEmpty);
            Controls.Add(panelHeader);
            Name = "CollectionsView";
            Size = new Size(1000, 700);
            Load += CollectionsView_Load_1;
            panelHeader.ResumeLayout(false);
            panelInnerHeader.ResumeLayout(false);
            panelInnerHeader.PerformLayout();
            panelEmpty.ResumeLayout(false);
            flowLayoutEmpty.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private FlowLayoutPanel panelInnerHeader;
        private Label labelName;
        private Label labelDescription;
        private Button labelBookmarks;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button buttonAdd;
        private Panel panelEmpty;
        private Panel panel1;
        private FlowLayoutPanel flowLayoutEmpty;
        private Label labelEmpty;
        private Label label1;
        private Button buttonCreate;
    }
}
