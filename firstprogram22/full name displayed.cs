using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace firstprogram22
{
    public partial class full_name_displayed : Form
    {
        public full_name_displayed()
        {
            InitializeComponent();
        }

        private void shownamebutton_Click(object sender, EventArgs e)
        {
            string fullname;

            fullname = firstnametextBox.Text + " " + lastnametextBox.Text;

            fullnamelabel.Text = fullname;
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            firstnametextBox.Text = " ";
            lastnametextBox.Text = " ";
            fullnamelabel.Text = " ";
        }
    }
}
