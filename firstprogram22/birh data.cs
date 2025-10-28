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
    public partial class birh_data : Form
    {
        public birh_data()
        {
            InitializeComponent();
        }

        private void showdatebutton_Click(object sender, EventArgs e)
        {
            string output;
            output = dayofweekTextbox.Text + " " +
                monthTextBox.Text + " " +
                dayofmonthTextBox.Text + " " +
                yearTextBox.Text;
            dateoutputlabel.Text = output;
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            dayofweekTextbox.Text = "";
            monthTextBox.Text = "";
            dayofmonthTextBox.Text = "";
            yearTextBox.Text = "";
            dateoutputlabel.Text = "";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        
    }
}
