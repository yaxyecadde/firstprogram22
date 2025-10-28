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
    public partial class How_Much_Insurance : Form
    {
        public How_Much_Insurance()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double replacementCost = double.Parse(txtReplacementCost.Text);

                double insuranceAmount = replacementCost * 0.8;

                lbllnsurance.Text = "Minimum insurance amount: $" + insuranceAmount.ToString("N2");
            }
            catch
            {
                MessageBox.Show("Please enter a valid numeric value for replacement cost.");
            }
        }




        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtReplacementCost.Text = "";
            lbllnsurance.Text = "";
            txtReplacementCost.Focus();

        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
