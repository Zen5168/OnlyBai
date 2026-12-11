namespace Hachimi.Forms
{
    partial class DeleteCollectionDialog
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
            buttonCancel = new Button();
            buttonDelete = new Button();
            tableButtons = new TableLayoutPanel();
            panelLabel = new Panel();
            label1 = new Label();
            tableButtons.SuspendLayout();
            panelLabel.SuspendLayout();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.Anchor = AnchorStyles.Top;
            buttonCancel.BackColor = Color.FromArgb(20, 38, 64);
            buttonCancel.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonCancel.FlatAppearance.BorderSize = 0;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancel.ForeColor = SystemColors.ControlLightLight;
            buttonCancel.Location = new Point(11, 7);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 36);
            buttonCancel.TabIndex = 14;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // buttonDelete
            // 
            buttonDelete.Anchor = AnchorStyles.Top;
            buttonDelete.BackColor = Color.FromArgb(66, 135, 245);
            buttonDelete.FlatAppearance.BorderColor = Color.FromArgb(66, 135, 245);
            buttonDelete.FlatAppearance.BorderSize = 0;
            buttonDelete.FlatStyle = FlatStyle.Flat;
            buttonDelete.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonDelete.ForeColor = SystemColors.ControlLightLight;
            buttonDelete.Location = new Point(155, 7);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(120, 36);
            buttonDelete.TabIndex = 13;
            buttonDelete.Text = "Delete";
            buttonDelete.UseVisualStyleBackColor = false;
            // 
            // tableButtons
            // 
            tableButtons.ColumnCount = 2;
            tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableButtons.Controls.Add(buttonDelete, 1, 0);
            tableButtons.Controls.Add(buttonCancel, 0, 0);
            tableButtons.Location = new Point(45, 101);
            tableButtons.Name = "tableButtons";
            tableButtons.Padding = new Padding(0, 4, 0, 4);
            tableButtons.RowCount = 1;
            tableButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableButtons.Size = new Size(287, 50);
            tableButtons.TabIndex = 15;
            // 
            // panelLabel
            // 
            panelLabel.Controls.Add(label1);
            panelLabel.Location = new Point(56, 4);
            panelLabel.Name = "panelLabel";
            panelLabel.Size = new Size(272, 90);
            panelLabel.TabIndex = 16;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(272, 90);
            label1.TabIndex = 0;
            label1.Text = "Are you sure you want to delete this collection?";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DeleteCollectionDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 38, 64);
            ClientSize = new Size(387, 177);
            Controls.Add(panelLabel);
            Controls.Add(tableButtons);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DeleteCollectionDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DeleteCollectionDialog";
            Load += DeleteCollectionDialog_Load;
            tableButtons.ResumeLayout(false);
            panelLabel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button buttonCancel;
        private Button buttonDelete;
        private TableLayoutPanel tableButtons;
        private Panel panelLabel;
        private Label label1;
    }
}