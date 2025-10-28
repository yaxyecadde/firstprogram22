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
    public partial class heades_or_tails : Form
    {
        public heades_or_tails()
        {
            InitializeComponent();
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void headsbutton_Click(object sender, EventArgs e)
        {
            headpictureBox.Visible = true;
            tailpictureBox.Visible = false;
        }

        private void Tailsbutton_Click(object sender, EventArgs e)
        {
            headpictureBox.Visible = false;
            tailpictureBox.Visible = true;
        }
    }
}
