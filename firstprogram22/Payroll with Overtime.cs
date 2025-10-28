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
    public partial class Payroll_with_Overtime : Form
    {
        public Payroll_with_Overtime()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            try
            {
                const decimal BASE_HOURS = 40m;
                const decimal OT_MULTIPLIER = 1.5m;
                decimal hoursWorked;
                decimal hourlyPayRate;
                decimal basePay;
                decimal overtimeHours;
                decimal overtimePay;
                decimal grossPay;
                hoursWorked = decimal.Parse(hoursWorkedTextBox.Text);
                hourlyPayRate = decimal.Parse(houlyPayrateTextBox.Text);
                if (hoursWorked > BASE_HOURS)
                {
                    basePay = hourlyPayRate * BASE_HOURS;
                    overtimeHours = hoursWorked - BASE_HOURS;
                    overtimePay = overtimeHours * hourlyPayRate *
                        OT_MULTIPLIER;
                    grossPay = basePay + overtimePay;
                }
                else
                {
                    grossPay = hoursWorked * hourlyPayRate;
                }
                grossPayLabel.Text = grossPay.ToString("c");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            hoursWorkedTextBox.Text = "";
            houlyPayrateTextBox.Text = "";
            grossPayLabel.Text = "";
            hoursWorkedTextBox.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

    


