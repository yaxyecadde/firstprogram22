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
    public partial class Add_Two_Numbers : Form
    {
        public Add_Two_Numbers()
        {
            InitializeComponent();
        }
        private void addButton_Click(object sender, EventArgs e)
        {
            int first, second, sum;

            if (int.TryParse(firstTextBox.Text, out first))
            {
                if (int.TryParse(secondTextBox.Text, out second))
                {
                    sum = first + second;
                    MessageBox.Show(sum.ToString());
                }
                else
                {
                    MessageBox.Show("The second TextBox contains invalid data.");
                }
            }
            else
            {
                MessageBox.Show("The first TextBox contains invalid data.");
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            firstTextBox.Text = " ";
            secondTextBox.Text = " ";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
