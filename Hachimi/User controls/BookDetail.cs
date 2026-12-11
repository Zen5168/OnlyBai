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
    public partial class BookDetail : UserControl
    {
        public BookDetail()
        {
            InitializeComponent();
            RoundControl(picCover, 8);
            RoundControl(btnAdd, 8);
            RoundControl(btnFavorite, 16);
            RoundControl(btnBookmark, 16);
            RoundControl(labelGenre1, 16);
            RoundControl(labelGenre2, 16);
            RoundControl(labelGenre3, 16);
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


        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void panelBanner_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelDescription_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelGenre2_Click(object sender, EventArgs e)
        {

        }

        private void labelGenre1_Click(object sender, EventArgs e)
        {

        }
    }
}
