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
            labelTitle.Location = new Point(0, 440);
            labelTitle.Margin = new Padding(8, 0, 8, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(350, 40);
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
            picCover.Name = "picCover";
            picCover.Size = new Size(350, 440);
            picCover.TabIndex = 1;
            picCover.TabStop = false;
            // 
            // MediaCard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(11, 23, 48);
            Controls.Add(picCover);
            Controls.Add(labelTitle);
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 20, 0);
            Name = "MediaCard";
            Size = new Size(350, 480);
            ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label labelTitle;
        private PictureBox picCover;
    }
}
