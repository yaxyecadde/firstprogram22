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
    public partial class Sale_Price_Calculator : Form
    {
        public Sale_Price_Calculator()
        {
            InitializeComponent();
        }

        private void calculatebutton_Click(object sender, EventArgs e)
        {
            decimal originalPrice;
            decimal discountPercentage;
            decimal discountAmount;
            decimal salePrice;

            originalPrice = decimal.Parse(originalPricetextBox.Text);
            discountPercentage = decimal.Parse(discountPercentagetextBox.Text);
            discountPercentage = discountPercentage / 100;
            discountAmount = originalPrice * discountPercentage;
            salePrice = originalPrice - discountAmount;
            salePricelabel.Text = salePrice.ToString("c");
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            originalPricetextBox.Text = "";
            discountPercentagetextBox.Text = "";
            salePricelabel.Text = "";
        }

        private void exitbutton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
