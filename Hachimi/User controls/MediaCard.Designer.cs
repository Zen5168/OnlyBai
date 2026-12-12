namespace Hachimi.User_controls
{
    partial class MediaCard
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
            labelTitle = new Label();
            picCover = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoEllipsis = true;
            labelTitle.Dock = DockStyle.Bottom;
            labelTitle.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(0, 264);
            labelTitle.Margin = new Padding(6, 0, 6, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(245, 24);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "labelTitle";
            labelTitle.TextAlign = ContentAlignment.BottomCenter;
            labelTitle.Click += labelTitle_Click;
            // 
            // picCover
            // 
            picCover.BackColor = Color.FromArgb(18, 35, 63);
            picCover.Dock = DockStyle.Fill;
            picCover.Location = new Point(0, 0);
            picCover.Margin = new Padding(2, 2, 2, 2);
            picCover.Name = "picCover";
            picCover.Size = new Size(245, 264);
            picCover.TabIndex = 1;
            picCover.TabStop = false;
            picCover.Click += picCover_Click;
            // 
            // MediaCard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(picCover);
            Controls.Add(labelTitle);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 14, 0);
            Name = "MediaCard";
            Size = new Size(245, 288);
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label labelTitle;
        private PictureBox picCover;
    }
}
