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
    public partial class Software_Sales : Form
    {
        public Software_Sales()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            const double PACKAGE_PRICE = 99.0;
            int quantity;
            double discountRate = 0;
            double discountAmount, totalAmount;

          
            if (int.TryParse(qtyTextBox.Text, out quantity) && quantity > 0)
            {
               
                if (quantity >= 100)
                    discountRate = 0.50;
                else if (quantity >= 50)
                    discountRate = 0.40;
                else if (quantity >= 20)
                    discountRate = 0.30;
                else if (quantity >= 10)
                    discountRate = 0.20;
                else
                    discountRate = 0.0;

                
                discountAmount = quantity * PACKAGE_PRICE * discountRate;
                totalAmount = quantity * PACKAGE_PRICE - discountAmount;

               
                labeldiscount.Text = discountAmount.ToString("C");
                labeltotal.Text = totalAmount.ToString("C");
            }
            else
            {
                MessageBox.Show("Please enter a valid positive number for quantity.");
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            qtyTextBox.Clear();
            labeldiscount.Text = " ";
            labeltotal.Text = " ";
            qtyTextBox.Focus();
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
