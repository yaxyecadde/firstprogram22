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
    public partial class Paint_Job_Estimator : Form
    {
        public Paint_Job_Estimator()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double wallSpace = double.Parse(txtWallSpace.Text);
            double pricePerGallon = double.Parse(txtPricePerGallon.Text);

            double gallonsRequired = wallSpace / 115;
            double hoursRequired = (wallSpace / 115) * 8;
            double paintCost = gallonsRequired * pricePerGallon;
            double laborCost = hoursRequired * 20;
            double totalCost = paintCost + laborCost;

            txtGallons.Text = gallonsRequired.ToString("F2");
            txtHours.Text = hoursRequired.ToString("F2");
            txtPaintCost.Text = paintCost.ToString("F2");
            txtLaborCost.Text = laborCost.ToString("F2");
            txtTotalCost.Text = totalCost.ToString("F2");
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtWallSpace.Clear();
            txtPricePerGallon.Clear();
            txtGallons.Clear();
            txtHours.Clear();
            txtPaintCost.Clear();
            txtLaborCost.Clear();
            txtTotalCost.Clear();
            txtWallSpace.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
