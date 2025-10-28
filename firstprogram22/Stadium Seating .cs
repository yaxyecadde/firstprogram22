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
    public partial class Stadium_Seating : Form
    {
        public Stadium_Seating()
        {
            InitializeComponent();
        }
        const decimal CLASS_A_PRICE = 15m;
        const decimal CLASS_B_PRICE = 12m;
        const decimal CLASS_C_PRICE = 9m;


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Read number of tickets sold
                int classA_tickets = int.Parse(txtClassA.Text);
                int classB_tickets = int.Parse(txtClassB.Text);
                int classC_tickets = int.Parse(txtClassC.Text);

                // Calculate revenue for each class
                decimal revenueA = classA_tickets * CLASS_A_PRICE;
                decimal revenueB = classB_tickets * CLASS_B_PRICE;
                decimal revenueC = classC_tickets * CLASS_C_PRICE;

                // Calculate total revenue
                decimal totalRevenue = revenueA + revenueB + revenueC;

                // Display results
                txtRevA.Text = revenueA.ToString("C");
                txtRevB.Text = revenueB.ToString("C");
                txtRevC.Text = revenueC.ToString("C");
                txtTotal.Text = totalRevenue.ToString("C");
            }
            catch
            {
                MessageBox.Show("Please enter valid numbers for all ticket fields.");
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtClassA.Clear();
            txtClassB.Clear();
            txtClassC.Clear();
            txtRevA.Clear();
            txtRevB.Clear();
            txtRevC.Clear();
            txtTotal.Clear();

        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
