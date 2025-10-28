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
    public partial class multiple_Button_controls : Form
    {
        public multiple_Button_controls()
        {
            InitializeComponent();
        }

        private void firstButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You clicked the first button");
        }

        private void secondButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You clicked the second button");
        }

        private void thirdbutton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You clicked the third button");
        }
    }
}
