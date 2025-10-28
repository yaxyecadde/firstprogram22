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
    public partial class Change_for_a_Dollar_Game : Form
    {
        public Change_for_a_Dollar_Game()
        {
            InitializeComponent();
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            int pennies, nickels, dimes, quarters;
            double total;

            
            if (int.TryParse(pennyTextBox.Text, out pennies) &&
                int.TryParse(nickelTextBox.Text, out nickels) &&
                int.TryParse(dimeTextBox.Text, out dimes) &&
                int.TryParse(quarterTextBox.Text, out quarters))
            {
                
                total = (pennies * 0.01) + (nickels * 0.05) + (dimes * 0.10) + (quarters * 0.25);

                
                if (Math.Abs(total - 1.00) < 0.0001)
                {
                    labelresult.Text = "Congratulations! You made exactly $1.00!";
                }
                else if (total > 1.00)
                {
                    labelresult.Text = "Too much! You went over $1.00.";
                }
                else
                {
                    labelresult.Text = "Too little! You are under $1.00.";
                }
            }
            else
            {
                MessageBox.Show("Please enter valid integer values for all coins.");
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            pennyTextBox.Clear();
            nickelTextBox.Clear();
            dimeTextBox.Clear();
            quarterTextBox.Clear();
            labelresult.Text = string.Empty;
            pennyTextBox.Focus();
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
