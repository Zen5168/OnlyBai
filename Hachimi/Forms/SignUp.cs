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
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            RoundControl(buttonSignUp, 8);
            CenterInnerControls(16);
            this.Shown += (s, e) => this.ActiveControl = null;


            this.Resize += (s, e) =>
            {
                CenterCard();
                RoundControl(panel1, 8);
            };
        }
        //Centers the panel in the middle of the form
        private void CenterCard()
        {
            panel1.Left = (this.ClientSize.Width - panel1.Width) / 2;
            panel1.Top = (this.ClientSize.Height - panel1.Height) / 2;
            pictureBox1.Left = (panel1.Width - pictureBox1.Width) / 2;
            label1.Left = (panel1.Width - label1.Width) / 2;
            txtUsername.Left = (panel1.Width - txtUsername.Width) / 2;
            txtPassword.Left = (panel1.Width - txtPassword.Width) / 2;
            textConfirmPassword.Left = (panel1.Width - textConfirmPassword.Width) / 2;
            lineUsername.Left = (panel1.Width - lineUsername.Width) / 2;
            lineConfirm.Left = (panel1.Width - lineConfirm.Width) / 2;
            buttonSignUp.Left = (panel1.Width - buttonSignUp.Width) / 2;
            linkSwitchMode.Left = (panel1.Width - linkSwitchMode.Width) / 2;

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
        //Centers the inner controls of a panel
        private void CenterInnerControls(int offsetY = 16)
        {
            foreach (Control ctrl in panel1.Controls)
            {
                ctrl.Top += offsetY;
            }
        }



        private void panel1_Click(object sender, EventArgs e)
        {

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textConfirmPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void textConfirmPassword_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void textConfirmPassword_TextChanged_2(object sender, EventArgs e)
        {

        }

        private void linkSwitchMode_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }
    }

}