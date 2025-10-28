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
    public partial class language : Form
    {
        public language()
        {
            InitializeComponent();
        }

        private void italianbutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Buongiorno";
        }

        private void spanishbutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Buenos dias";
        }

        private void germanybutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Guten morgen";
        }
    }
}
