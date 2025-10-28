using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace firstprogram22
{
    public partial class Test_Everage : Form
    {
        public Test_Everage()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            try {
            double test1;
            double test2;
            double test3;
            double averaage;

            test1 = double.Parse(test1TextBox.Text);
            test2 = double.Parse(test2TextBox.Text);
            test3 = double.Parse(test3TextBox.Text);
                if(test1 < 0 || test1 > 100 || test2 < 0 || test2 > 100 || test3 < 0 || test3 > 100)
                    {
                    MessageBox.Show("lama ogolo tir kabadan 100");
                }

            averaage = (test1 + test2 + test3) / 3.0;

            averaageLabel.Text = averaage.ToString("n1");
            }
            catch (Exception ex )
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void clearbutton_Click(object sender, EventArgs e)
        {
            test1TextBox.Text = "";
            test2TextBox.Text = "";
            test3TextBox.Text = "";
            averaageLabel.Text = "";
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
