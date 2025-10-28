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
    public partial class Tip__Tax__and_Total : Form
    {
        public Tip__Tax__and_Total()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            try
            {
                double foodcharge = double.Parse(foodchargetextBox.Text);
                double tip = foodcharge * 0.15;
                double tax = foodcharge * 0.05;
                double total = foodcharge + tip + tax;

                TiptextBox.Text = tip.ToString("c");
                TaxtextBox.Text = tax.ToString("c");
                TotaltextBox.Text = total.ToString("c");
            }
            catch
            {
                MessageBox.Show("pleas enter a valid number for the food charge.");
            }
            if (double.TryParse(foodchargetextBox.Text, out double foodCharge))
            {
                double tip = foodCharge * 0.15;
                double tax = foodCharge * 0.05;
                double total = foodCharge + tip + tax;


                TiptextBox.Text = tip.ToString("c");     
                TaxtextBox.Text = tax.ToString("c");     
                TotaltextBox.Text = total.ToString("c");

            }
            else
            {
                MessageBox.Show("Please enter a valid number!");
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            foodchargetextBox.Text = "";
            TiptextBox.Text = "";
            TaxtextBox.Text = " ";
            TotaltextBox.Text = " ";

        }
    }
}

