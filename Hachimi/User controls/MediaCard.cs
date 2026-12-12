using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Hachimi.User_controls
{
    public partial class MediaCard : UserControl
    {
        private static readonly Color Normal = Color.FromArgb(11, 23, 48);
        private static readonly Color Hover = Color.FromArgb(30, 50, 85);

        public event EventHandler CardClicked;

        public MediaCard()
        {
            InitializeComponent();
            WireEvents(this);
            RoundControl(this, 16);
        }

        public void SetData(Image cover, string title)
        {
            picCover.Image = cover;
            labelTitle.Text = title;
        }

        // Child controls swallow mouse events, so hook every one of them
        private void WireEvents(Control c)
        {
            c.MouseEnter += (s, e) => SetHover(true);
            c.MouseLeave += (s, e) => SetHover(false);
            c.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);
            c.Cursor = Cursors.Hand;

            foreach (Control child in c.Controls)
                WireEvents(child);
        }

        private void SetHover(bool on)
        {
            // Only un-hover when the mouse really left the whole card
            if (!on && ClientRectangle.Contains(PointToClient(Cursor.Position))) return;
            BackColor = on ? Hover : Normal;
            labelTitle.BackColor = BackColor;
        }
        private void RoundControl(Control control, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;

            path.AddArc(0, 0, diameter, diameter, 180, 90);
            path.AddArc(control.Width - diameter, 0, diameter, diameter, 270, 90);
            path.AddArc(control.Width - diameter, control.Height - diameter, diameter, diameter, 0, 90);
            path.AddArc(0, control.Height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();

            control.Region = new Region(path);
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {

        }

        private void picCover_Click(object sender, EventArgs e)
        {

        }
    }
}
