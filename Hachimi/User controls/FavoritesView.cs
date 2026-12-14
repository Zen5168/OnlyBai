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
    public partial class FavoritesView : UserControl
    {
        public FavoritesView()
        {
            InitializeComponent();

            //Filter Labels
            RoundControl(labelFilter1, 24);
            RoundControl(labelFilter2, 24);
            RoundControl(labelFilter3, 24);
            RoundControl(labelFilter4, 24);
            RoundControl(buttonBrowse, 8);

            panelEmpty.Resize += (s, e) => CenterEmpty();
            CenterEmpty();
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
        private void CenterEmpty()
        {
            flowLayoutEmpty.Left = (panelEmpty.Width - flowLayoutEmpty.Width) / 2;
            flowLayoutEmpty.Top = Math.Max(40, (panelEmpty.Height - flowLayoutEmpty.Height) / 3);
        }

        private void FavoritesView_Load(object sender, EventArgs e)
        {

        }

        private void panelEmpty_Paint(object sender, PaintEventArgs e)
        {

        }

        private void iconFavorites_Click(object sender, EventArgs e)
        {

        }

        private void labelName_Click(object sender, EventArgs e)
        {

        }

        private void panelButton_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelBooksBar_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
