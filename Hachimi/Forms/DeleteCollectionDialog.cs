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
    public partial class DeleteCollectionDialog : Form
    {
        public DeleteCollectionDialog()
        {
            InitializeComponent();
            RoundControl(buttonDelete, 8);
            RoundControl(buttonCancel, 8);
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

        private void DeleteCollectionDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
