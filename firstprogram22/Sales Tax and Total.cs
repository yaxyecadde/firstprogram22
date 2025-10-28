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
    public partial class Sales_Tax_and_Total : Form
    {
        public Sales_Tax_and_Total()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double amount = double.Parse(txtAmount.Text);

            double stateTax = amount * 0.04;
            double countyTax = amount * 0.02;
            double totalTax = stateTax + countyTax;
            double grandTotal = amount + totalTax;

            lblStateTax.Text = $"State Sales Tax (4%): {stateTax:C}";
            lblCountyTax.Text = $"County Sales Tax (2%): {countyTax:C}";
            lblTotalTax.Text = $"Total Sales Tax: {totalTax:C}";
            lblGrandTotal.Text = $"Total Sale Amount: {grandTotal:C}";
        }
    }
}
