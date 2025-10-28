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
    public partial class Book_Club_Points : Form
    {
        public Book_Club_Points()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            try
            {

                int books = int.Parse(booksTextBox.Text);
                int points = 0;


                if (books == 0)
                    points = 0;
                else if (books == 1)
                    points = 5;
                else if (books == 2)
                    points = 15;
                else if (books == 3)
                    points = 30;
                else if (books >= 4)
                    points = 60;

                
                resultLabel.Text = $"Points Awarded: {points}";
            }
            catch
            {
                MessageBox.Show("Please enter a valid whole number for books purchased.");
            }
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            booksTextBox.Text = string.Empty;
            resultLabel.Text = string.Empty;
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
