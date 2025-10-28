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
    public partial class meow : Form
    {
        public meow()
        {
            InitializeComponent();
        }

        private void CatPictureBox_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Meow");
        }
    }
}
