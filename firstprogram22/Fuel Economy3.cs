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
    public partial class Fuel_Economy3 : Form
    {
        public Fuel_Economy3()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            double miles;
            double gallons;
            double mpg;

            if (double.TryParse(milesTextBox.Text, out miles))
            {
                if (double.TryParse(gallonstextBox.Text, out gallons))
                {
                    mpg = miles / gallons;
                    mpglabel.Text = mpg.ToString("n1");
                }
                else
                {
                    MessageBox.Show("Invalid input for gallons.");
                }
            }
            else
            {
                MessageBox.Show("Invalid input for miles.");
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            milesTextBox.Text = " ";
            gallonstextBox.Text = " ";
            mpglabel.Text = " ";
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
