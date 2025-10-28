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
    public partial class Mass_and_Weight_Calculator : Form
    {
        public Mass_and_Weight_Calculator()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {
                double mass = double.Parse(massTextBox.Text);
                double weight = mass * 9.8;


                resultLabel.Text = "Weight = " + weight.ToString("F2") + " Newtons";


                if (weight > 1000)
                {
                    MessageBox.Show("The object is too heavy.");
                }
                else if (weight < 10)
                {
                    MessageBox.Show("The object is too light.");
                }
            }
            catch
            {
                MessageBox.Show("Please enter a valid number for mass.");
            }
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            massTextBox.Text = string.Empty;
            resultLabel.Text = string.Empty;
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
