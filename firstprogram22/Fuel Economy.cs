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
    public partial class Fuel_Economy : Form
    {
        public Fuel_Economy()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            double miles;
            double gallons;
            double mpg;

            miles = double.Parse(milesPrompttextBox.Text);
            gallons = double.Parse(gallonstextBox.Text);

            mpg = miles / gallons;

            mpglabel.Text = mpg.ToString();
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            milesPrompttextBox.Text = " ";
            gallonstextBox.Text = " ";
            mpglabel.Text = " ";
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
