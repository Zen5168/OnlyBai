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
            InitTabs();

            //Round the corners of controls
            RoundControl(text, 16);
            RoundControl(flowSideBar, 24);
            RoundControl(btnAdd, 32);
            RoundControl(btnProfile, 32);
            RoundControl(btnHome, 32);
            RoundControl(btnFavorite, 32);
            RoundControl(btnBookmarks, 32);
            RoundControl(btnCollections, 32);
            RoundControl(panelSearch, 16);

            //Center the search text box within the panel
            panelSearch.Click += (s, e) => text.Focus();
            panelSearch.Resize += (s, e) => CenterSearchText();



            //Align the top bar elements
            Load += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
                SelectTab(labelTab1);
            };

            panelTop.Resize += (s, e) =>
            {
                CenterSearch();
                AlignTopBar();
            };
            panelTab.Resize += (s, e) => SelectTab(selectedTab);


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
            text.Left = 15;
            text.Width = panelSearch.Width - 30;
            text.Top = (panelSearch.Height - text.Height) / 2;
        }
        //Aligns the top bar elements vertically
        private void AlignTopBar()
        {
            int mid = panelTop.Height / 2;
            picLogo.Top = mid - picLogo.Height / 2;
            labelAppName.Top = mid - labelAppName.Height / 2;
            panelSearch.Top = mid - panelSearch.Height / 2;
            btnProfile.Top = mid - btnProfile.Height / 2;
        }
        //Centers the search panel within the top bar
        private void CenterSearch()
        {
            panelSearch.Left = (panelTop.Width - panelSearch.Width) / 2;
            panelSearch.Top = (panelTop.Height - panelSearch.Height) / 2;
        }
        private Label[] tabs;
        private Label selectedTab;

        private void InitTabs()
        {
            tabs = new[] { labelTab2, labelTab3, labelTab4, labelTab5 };
            foreach (var t in tabs)
                t.Click += (s, e) => SelectTab((Label)s);
        }

        private void SelectTab(Label tab)
        {
            if (tab == null) return;
            selectedTab = tab;

            var pos = panelTab.PointToClient(tab.Parent.PointToScreen(tab.Location));
            panelUnderline.Width = Math.Min(130, tab.Width - 10);
            panelUnderline.Left = pos.X + 10;
            panelUnderline.Top = panelTab.Height - panelUnderline.Height - 5;
            panelUnderline.BringToFront();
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


        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void panelTop_Paint_2(object sender, PaintEventArgs e)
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

        private void tableLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void labelTab3_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void labelTab2_Click(object sender, EventArgs e)
        {

        }

        private void labelTab5_Click(object sender, EventArgs e)
        {

        }
    }
}
