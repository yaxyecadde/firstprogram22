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
    public partial class latin_translater : Form
    {
        public latin_translater()
        {
            InitializeComponent();
        }

        private void sinisterbutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Left";
        }

        private void dexterbutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Right";
        }

        private void mediumbutton_Click(object sender, EventArgs e)
        {
            translationlabel.Text = "Center";
        }
    }
}
