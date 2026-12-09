using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using System.Windows.Forms;

namespace Hachimi.Forms
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();

            //Round the corners of controls
            RoundControl(txtSearch, 16);
            RoundControl(flowSideBar, 24);
            RoundControl(btnAdd, 32);
            RoundControl(btnProfile, 32);
            RoundControl(btnHome, 32);
            RoundControl(btnFavorite, 32);
            RoundControl(btnBookmarks, 32);
            RoundControl(btnCollections, 32);
            RoundControl(panelSearch, 16);

            //Center the search text box within the panel
            panelSearch.Click += (s, e) => txtSearch.Focus();
            panelSearch.Resize += (s, e) => CenterSearchText();

            //Align the top bar elements
            Load += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };

            pnlTop.Resize += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };


        }
        //Rounds the corners of a control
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
        //Centers the search text box within the panel
        private void CenterSearchText()
        {
            txtSearch.Left = 15;
            txtSearch.Width = panelSearch.Width - 30;
            txtSearch.Top = (panelSearch.Height - txtSearch.Height) / 2;
        }
        //Aligns the top bar elements vertically
        private void AlignTopBar()
        {
            int mid = panelTop.Height / 2;
            picLogo.Top = mid - picLogo.Height / 2;
            labelAppName.Top = mid - labelAppName.Height / 2;
            panelSearch.Top = mid - panelSearch.Height / 2;
        }

        private void Home_Load(object sender, EventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnProfile_Click(object sender, EventArgs e)
        {

        }

        private void flowSideBar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnProfile_Click_1(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnHome_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }



        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint_2(object sender, PaintEventArgs e)
        {

        }

        private void aloneTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnFavorite_Click(object sender, EventArgs e)
        {

        }

        private void btnBookmarks_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
