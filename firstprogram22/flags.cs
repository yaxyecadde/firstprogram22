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
    public partial class flags : Form
    {
        public flags()
        {
            InitializeComponent();
        }

        private void finlandpictureBox_Click(object sender, EventArgs e)
        {
            countrylabel.Text = "Finland";
        }

        private void francepictureBox_Click(object sender, EventArgs e)
        {
            countrylabel.Text = "France";
        }

        private void germanypicturBox_Click(object sender, EventArgs e)
        {
            countrylabel.Text = "Germany";
        }
    }
}
