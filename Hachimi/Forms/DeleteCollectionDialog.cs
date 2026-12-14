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
            UiHelper.Round(control, radius);
        }

        private void DeleteCollectionDialog_Load(object sender, EventArgs e)
        {

        }
    }
}
