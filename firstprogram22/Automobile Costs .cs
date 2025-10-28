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
    public partial class Automobile_Costs : Form
    {
        public Automobile_Costs()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double loan = Convert.ToDouble(txtLoan.Text);
                double insurance = Convert.ToDouble(txtInsurance.Text);
                double gas = Convert.ToDouble(txtGas.Text);
                double oil = Convert.ToDouble(txtOil.Text);
                double tires = Convert.ToDouble(txtTires.Text);
                double maintenance = Convert.ToDouble(txtMaintainance.Text);

                double monthlyTotal = loan + insurance + gas + oil + tires + maintenance;
                double annualTotal = monthlyTotal * 12;

                txtMonthlyTotal.Text = monthlyTotal.ToString("C");  // C = currency format (e.g. $1,200.00)
                txtAnnualTotal.Text = annualTotal.ToString("C");
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values for all expenses.",
                                "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtLoan.Clear();
            txtInsurance.Clear();
            txtGas.Clear();
            txtOil.Clear();
            txtTires.Clear();
            txtMaintainance.Clear();
            txtMonthlyTotal.Clear();
            txtAnnualTotal.Clear();

            txtLoan.Focus();

        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
