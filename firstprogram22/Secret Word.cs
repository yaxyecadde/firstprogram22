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
    public partial class Secret_Word : Form
    {
        public Secret_Word()
        {
            InitializeComponent();
        }

        private void checkButton_Click(object sender, EventArgs e)
        {
            string secretWord = inputTextBox.Text;

            if (secretWord == "Ariel")
            {
                MessageBox.Show("That is the correct secret word.");
            }
            else if (secretWord == "yaxye")
            {
                MessageBox.Show("That is the correct secret word.");
            }
            else
            {
                MessageBox.Show("Sorry, that is NOT the secret word.");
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

        private void inputTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
