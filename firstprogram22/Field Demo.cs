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
    public partial class Field_Demo : Form
    {
        private string name = "Charles";
        public Field_Demo()
        {
            InitializeComponent();
        }

        private void showNameButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(name);
        }

        private void chrisButton_Click(object sender, EventArgs e)
        {
            name = "Chris";
        }

        private void carmenButton1_Click(object sender, EventArgs e)
        {
            name = "Carmen";
        }
    }
}
