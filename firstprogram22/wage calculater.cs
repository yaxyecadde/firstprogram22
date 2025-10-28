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
    public partial class wage_calculater : Form
    {
        public wage_calculater()
        {
            InitializeComponent();
        }

        private void disblymessagebutton_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Hello Would!");
        }

        private void calculotebutton_Click(object sender, EventArgs e)
        {
            double hoursWorked, hourlyPayRate, grossPay;

            hoursWorked = double.Parse(numberhourstextBox.Text);
            hourlyPayRate = double.Parse(hourtytextBox.Text);

            grossPay = hoursWorked * hourlyPayRate;

            MessageBox.Show("Your Gross Pay is: " + grossPay.ToString("C"));
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            numberhourstextBox.Clear();
            hourtytextBox.Clear();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
