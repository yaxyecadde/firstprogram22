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
    public partial class Roman_Numeral_Converter : Form
    {
        public Roman_Numeral_Converter()
        {
            InitializeComponent();
        }

        private void convertButton_Click(object sender, EventArgs e)
        {
            try
            {
                int number = int.Parse(numberTextBox.Text);
                string roman = "";

                switch (number)
                {
                    case 1: roman = "I"; break;
                    case 2: roman = "II"; break;
                    case 3: roman = "III"; break;
                    case 4: roman = "IV"; break;
                    case 5: roman = "V"; break;
                    case 6: roman = "VI"; break;
                    case 7: roman = "VII"; break;
                    case 8: roman = "VIII"; break;
                    case 9: roman = "IX"; break;
                    case 10: roman = "X"; break;
                    default:
                        MessageBox.Show("Please enter a number between 1 and 10.");
                        return;
                }

                resultLabel.Text = "Roman Numeral: " + roman;
            }
            catch
            {
                MessageBox.Show("Enter a valid integer number!");
            }
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            numberTextBox.Text = string.Empty;
            resultLabel.Text= string.Empty;
        }
    }
}
