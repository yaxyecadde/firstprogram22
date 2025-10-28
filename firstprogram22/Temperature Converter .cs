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
    public partial class Temperature_Converter : Form
    {
        public Temperature_Converter()
        {
            InitializeComponent();
        }

        private void btnToFahrenheit_Click(object sender, EventArgs e)
        {
            double celsius = double.Parse(txtTemp.Text);
            double fahrenheit = (9.0 / 5.0) * celsius + 32;
            lblResult.Text = $"{celsius} °C = {fahrenheit:F2} °F";
        }

        private void btnToCelsius_Click(object sender, EventArgs e)
        {
            double fahrenheit = double.Parse(txtTemp.Text);
            double celsius = (5.0 / 9.0) * (fahrenheit - 32);
            lblResult.Text = $"{fahrenheit} °F = {celsius:F2} °C";
        }
    }
}
