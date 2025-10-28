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
    public partial class Calorie_Counter : Form
    {
        int totalCalories = 0;
        public Calorie_Counter()
        {
            InitializeComponent();
        }

        private void picBanana_Click(object sender, EventArgs e)
        {
            totalCalories += 115;
            lblTotal.Text = totalCalories.ToString();
        }

        private void picApple_Click(object sender, EventArgs e)
        {
            totalCalories += 80;
            lblTotal.Text = totalCalories.ToString();
        }

        private void picOrange_Click(object sender, EventArgs e)
        {
            totalCalories += 90;
            lblTotal.Text = totalCalories.ToString();
        }

        private void picPear_Click(object sender, EventArgs e)
        {
            totalCalories += 120;
            lblTotal.Text = totalCalories.ToString();

        }

        private void btnResit_Click(object sender, EventArgs e)
        {
            totalCalories = 0;
            lblTotal.Text = "0";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
