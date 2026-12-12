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
    public partial class CollectionsView : UserControl
    {
        public CollectionsView()
        {
            InitializeComponent();
            RoundControl(buttonAdd, 8);
            RoundControl(buttonCreate, 8);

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

        private void labelDescription_Click(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void buttonAddBooks_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void labelName_Click(object sender, EventArgs e)
        {

        }

        private void labelDescription_Click_1(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void CollectionsView_Load(object sender, EventArgs e)
        {

        }

        private void CollectionsView_Load_1(object sender, EventArgs e)
        {

        }

        private void panelHeader_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void labelBookmarks_Click(object sender, EventArgs e)
        {

        }
    }
}
