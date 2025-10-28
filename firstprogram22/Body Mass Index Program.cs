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
    public partial class Body_Mass_Index_Program : Form
    {
        public Body_Mass_Index_Program()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            double weight, height, bmi;

            
            if (double.TryParse(weightTextBox.Text, out weight) &&
                double.TryParse(heightTextBox.Text, out height) &&
                weight > 0 && height > 0)
            {
                
                bmi = (weight * 703) / (height * height);

                
                labelbmi.Text = bmi.ToString("0.0");

             
                if (bmi < 18.5)
                    labelstatus.Text = "Underweight";
                else if (bmi >= 18.5 && bmi <= 25)
                    labelstatus.Text = "Optimal weight";
                else
                    labelstatus.Text = "Overweight";
            }
            else
            {
                MessageBox.Show("Please enter valid numbers for weight and height.");
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            weightTextBox.Clear();
            heightTextBox.Clear();
            labelbmi.Text = string.Empty;
            labelstatus.Text = string.Empty;
            weightTextBox.Focus();
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
