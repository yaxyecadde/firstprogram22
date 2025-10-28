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
    public partial class numbers : Form
    {
        public numbers()
        {
            InitializeComponent();
        }

        private void onepictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("One");
        }

        private void twopictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Two");
        }

        private void threepictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Three");
        }

        private void fourpictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Four");
        }

        private void fivepictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Five");
        }
    }
}
