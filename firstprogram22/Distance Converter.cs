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
    public partial class Distance_Converter : Form
    {
        public Distance_Converter()
        {
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(distanceTextBox.Text))
                {
                    MessageBox.Show("fadlan geli masaafo(distance).");
                    return;
                }
                if (fromListBox.SelectedItem == null || toListBox.SelectedItem == null)
                {
                    MessageBox.Show("fadlan dooro labada units (From iyo To).");
                        return;
                }

                double distance = double.Parse(distanceTextBox.Text);

                string fromUnit = fromListBox.SelectedItem.ToString();
                string toUnit = toListBox.SelectedItem.ToString();

                double inches = 0;
                double result = 0;


                if (fromUnit == "Inches")
                    inches = distance;
                else if (fromUnit == "Feet")
                    inches = distance * 12;
                else if (fromUnit == "Yards")
                    inches = distance * 36;


                if (toUnit == "Inches")
                    result = inches;
                else if (toUnit == "Feet")
                    result = inches / 12;
                else if (toUnit == "Yards")
                    result = inches / 36;


                resultLabel.Text = result.ToString("0.##");
            
            }
            catch
            {
                MessageBox.Show("Please enter a valid number and select both units.");
            }
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            distanceTextBox.Text = string.Empty;
            resultLabel.Text = string.Empty;
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
           this.Close();
        }
    }
}
