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
    public partial class Range_Checker : Form
    {
        public Range_Checker()
        {
            InitializeComponent();
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            try
            {
                int number = int.Parse(inputTextBox.Text);

                if (number >= 1 && number <= 10)
                {
                    MessageBox.Show("That number is acceptable.");
                }
                else
                {
                    MessageBox.Show("That number is NOT acceptable.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            inputTextBox.Text = " ";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
