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
    public partial class Cookie_cloreas : Form
    {
        public Cookie_cloreas()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int cookies = int.Parse(txtCookies.Text);
                int calories = cookies * 75;
                lblResult.Text = "Total calories consumed: " + calories.ToString("N0") + " calories";
            }
            catch
            {
                MessageBox.Show("Please enter a valid number of cookies.");
            }

        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtCookies.Text = "";
            lblResult.Text = "";
            txtCookies.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
