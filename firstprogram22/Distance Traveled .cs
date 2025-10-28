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
    public partial class Distance_Traveled : Form
    {
        public Distance_Traveled()
        {
            InitializeComponent();
        }
        private double CalculateDistance(double speed, double hours)
        {
            return speed * hours;
        }

        private void btn5Hours_Click(object sender, EventArgs e)
        {
            double speed = double.Parse(txtSpeed.Text);
            double distance = CalculateDistance(speed, 5);
            lblResult.Text = $"Distance in 5 hours: {distance} miles";
        }

        private void btn8Hours_Click(object sender, EventArgs e)
        {
            double speed = double.Parse(txtSpeed.Text);
            double distance = CalculateDistance(speed, 8);
            lblResult.Text = $"Distance in 8 hours: {distance} miles";
        }

        private void btn12Hours_Click(object sender, EventArgs e)
        {
            double speed = double.Parse(txtSpeed.Text);
            double distance = CalculateDistance(speed, 12);
            lblResult.Text = $"Distance in 12 hours: {distance} miles";
        }

        private void Clearbutton_Click(object sender, EventArgs e)
        {
            txtSpeed.Clear();
            lblResult.Text = "";
        }
    }
}
