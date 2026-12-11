namespace Hachimi.Forms
{
    partial class CreateCollection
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateCollection));
            labelHeading = new Label();
            buttonClose = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            labelName = new Label();
            panelUnderline1 = new Panel();
            txtPassword = new TextBox();
            panelName = new Panel();
            labelDesc = new Label();
            panelDesc = new Panel();
            textBox1 = new TextBox();
            panelUnderline2 = new Panel();
            buttonCreate = new Button();
            buttonCancel = new Button();
            flowLayoutPanel1.SuspendLayout();
            panelName.SuspendLayout();
            panelDesc.SuspendLayout();
            SuspendLayout();
            // 
            // labelHeading
            // 
            labelHeading.AutoSize = true;
            labelHeading.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelHeading.ForeColor = SystemColors.Window;
            labelHeading.Location = new Point(15, 12);
            labelHeading.Name = "labelHeading";
            labelHeading.Padding = new Padding(0, 0, 180, 0);
            labelHeading.Size = new Size(377, 32);
            labelHeading.TabIndex = 0;
            labelHeading.Text = "Create Collection";
            labelHeading.TextAlign = ContentAlignment.TopRight;
            // 
            // buttonClose
            // 
            buttonClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonClose.BackgroundImageLayout = ImageLayout.Zoom;
            buttonClose.FlatAppearance.BorderSize = 0;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.ForeColor = Color.White;
            buttonClose.Image = (Image)resources.GetObject("buttonClose.Image");
            buttonClose.Location = new Point(398, 15);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(32, 29);
            buttonClose.TabIndex = 1;
            buttonClose.TextAlign = ContentAlignment.TopRight;
            buttonClose.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(labelHeading);
            flowLayoutPanel1.Controls.Add(buttonClose);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Padding = new Padding(12);
            flowLayoutPanel1.Size = new Size(460, 61);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelName.ForeColor = SystemColors.Window;
            labelName.Location = new Point(30, 77);
            labelName.Name = "labelName";
            labelName.Padding = new Padding(0, 0, 180, 0);
            labelName.Size = new Size(242, 25);
            labelName.TabIndex = 3;
            labelName.Text = "Name";
            labelName.TextAlign = ContentAlignment.TopRight;
            // 
            // panelUnderline1
            // 
            panelUnderline1.BackColor = Color.FromArgb(37, 99, 235);
            panelUnderline1.BackgroundImageLayout = ImageLayout.None;
            panelUnderline1.Location = new Point(3, 55);
            panelUnderline1.Name = "panelUnderline1";
            panelUnderline1.Size = new Size(390, 2);
            panelUnderline1.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(20, 38, 64);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.ForeColor = SystemColors.Window;
            txtPassword.Location = new Point(3, 23);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Type here...";
            txtPassword.Size = new Size(374, 22);
            txtPassword.TabIndex = 6;
            // 
            // panelName
            // 
            panelName.Controls.Add(txtPassword);
            panelName.Controls.Add(panelUnderline1);
            panelName.Location = new Point(37, 116);
            panelName.Name = "panelName";
            panelName.Padding = new Padding(8, 0, 0, 0);
            panelName.Size = new Size(387, 69);
            panelName.TabIndex = 8;
            // 
            // labelDesc
            // 
            labelDesc.AutoSize = true;
            labelDesc.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelDesc.ForeColor = SystemColors.Window;
            labelDesc.Location = new Point(30, 208);
            labelDesc.Name = "labelDesc";
            labelDesc.Padding = new Padding(0, 0, 180, 0);
            labelDesc.Size = new Size(288, 25);
            labelDesc.TabIndex = 9;
            labelDesc.Text = "Description";
            labelDesc.TextAlign = ContentAlignment.TopRight;
            // 
            // panelDesc
            // 
            panelDesc.Controls.Add(textBox1);
            panelDesc.Controls.Add(panelUnderline2);
            panelDesc.Location = new Point(37, 251);
            panelDesc.Name = "panelDesc";
            panelDesc.Padding = new Padding(8, 0, 0, 0);
            panelDesc.Size = new Size(387, 69);
            panelDesc.TabIndex = 10;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(20, 38, 64);
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = SystemColors.Window;
            textBox1.Location = new Point(3, 23);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Type here...";
            textBox1.Size = new Size(374, 22);
            textBox1.TabIndex = 6;
            // 
            // panelUnderline2
            // 
            panelUnderline2.BackColor = Color.FromArgb(37, 99, 235);
            panelUnderline2.BackgroundImageLayout = ImageLayout.None;
            panelUnderline2.Location = new Point(3, 55);
            panelUnderline2.Name = "panelUnderline2";
            panelUnderline2.Size = new Size(390, 2);
            panelUnderline2.TabIndex = 7;
            // 
            // buttonCreate
            // 
            buttonCreate.BackColor = Color.FromArgb(66, 135, 245);
            buttonCreate.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonCreate.FlatAppearance.BorderSize = 0;
            buttonCreate.FlatStyle = FlatStyle.Flat;
            buttonCreate.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCreate.ForeColor = SystemColors.ControlLightLight;
            buttonCreate.Location = new Point(330, 345);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(100, 40);
            buttonCreate.TabIndex = 11;
            buttonCreate.Text = "Create";
            buttonCreate.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.FromArgb(20, 38, 64);
            buttonCancel.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonCancel.FlatAppearance.BorderSize = 0;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = SystemColors.ControlLightLight;
            buttonCancel.Location = new Point(226, 345);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(90, 40);
            buttonCancel.TabIndex = 12;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // CreateCollection
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 38, 64);
            ClientSize = new Size(460, 400);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(panelDesc);
            Controls.Add(labelDesc);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(labelName);
            Controls.Add(panelName);
            FormBorderStyle = FormBorderStyle.None;
            KeyPreview = true;
            Location = new Point(30, 24);
            Name = "CreateCollection";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panelName.ResumeLayout(false);
            panelName.PerformLayout();
            panelDesc.ResumeLayout(false);
            panelDesc.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelHeading;
        private Button buttonClose;
        private FlowLayoutPanel flowLayoutPanel1;
        private Label labelName;
        private Panel panel3;
        private TextBox txtPassword;
        private Panel panelName;
        private Label labelDesc;
        private Panel panel1;
        private TextBox textBox1;
        private Panel panelUnderline2;
        private Panel panelUnderline1;
        private Panel panelDesc;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}