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
    public partial class Test_Score_Average : Form
    {
        public Test_Score_Average()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                const double HIGH_SCORE = 95.0;
                double test1, test2, test3, average;
                test1 = double.Parse(test1TextBox.Text);
                test2 = double.Parse(test2TextBox.Text);
                test3 = double.Parse(test3TextBox.Text);
                average = (test1 + test2 + test3) / 3.0;
                lblAverage3.Text = average.ToString("n1");


                if (average > HIGH_SCORE)
                {
                    MessageBox.Show("Congratulations! Great job!");
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            test1TextBox.Text = "";
            test2TextBox.Text = "";
            test3TextBox.Text = "";
            lblAverage3.Text = "";
            test1TextBox.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
