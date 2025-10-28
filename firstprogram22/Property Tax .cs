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
    public partial class Property_Tax : Form
    {
        public Property_Tax()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double propertyValue = double.Parse(txtPropertyValue.Text);
            double tax = (propertyValue / 100) * 0.64;
            txtTax.Text = tax.ToString("F2");
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtPropertyValue.Clear();
            txtTax.Clear();
            txtPropertyValue.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
