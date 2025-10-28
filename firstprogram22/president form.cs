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
    public partial class president_form : Form
    {
        public president_form()
        {
            InitializeComponent();
        }

        private void showanswerbutton_Click(object sender, EventArgs e)
        {
            answerlabel.Text = "Aden Abdulle Osman";
        }

        private void clbutton_Click(object sender, EventArgs e)
        {
            answerlabel.Text = " ";
        }
    }
}
