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
    public partial class my_first_program : Form
    {
        public my_first_program()
        {
            InitializeComponent();
        }

        private void mybutton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Thanks for clicking the button!");
        }

        private void buttonback_Click(object sender, EventArgs e)
        {
            Form1 hhh = new Form1();
            hhh.Show();
            }
        }
    }

