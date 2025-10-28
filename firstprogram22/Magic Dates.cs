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
    public partial class Magic_Dates : Form
    {
        public Magic_Dates()
        {
            InitializeComponent();
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            try
            {
                int month = int.Parse(monthTextBox.Text);
                int day = int.Parse(dayTextBox.Text);
                int year = int.Parse(yearTextBox.Text);


                if (month * day == year)
                {
                    resultLabel.Text = "The date is magic!";
                }
                else
                {
                    resultLabel.Text = "The date is not magic.";
                }
            }
            catch
            {
                MessageBox.Show("Please enter valid numeric values for month, day, and year.");
            }
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            monthTextBox.Text = string.Empty;
            dayTextBox.Text = string.Empty;
            yearTextBox.Text = string.Empty;
            resultLabel.Text = string.Empty;

        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
