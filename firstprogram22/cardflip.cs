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
    public partial class cardflip : Form
    {
        public cardflip ()
        {
            InitializeComponent();
        }

        private void showbuckbutton_Click(object sender, EventArgs e)
        {
            cardbackpicturebox.Visible = true;
            cardfacepicturebox.Visible = false;
        }

        private void showfacebutton_Click(object sender, EventArgs e)
        {
            cardbackpicturebox.Visible = false;
            cardfacepicturebox.Visible = true;
        }

        private void cardbackpicturebox_Click(object sender, EventArgs e)
        {

        }
    }
}
