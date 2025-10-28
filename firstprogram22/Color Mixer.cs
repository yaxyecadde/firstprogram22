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
    public partial class Color_Mixer : Form
    {
        public Color_Mixer()
        {
            InitializeComponent();
        }

        private void mixButton_Click(object sender, EventArgs e)
        {
            string color1 = "";
            string color2 = "";

            if (red1RadioButton.Checked)
                color1 = "red";
            else if (blue1RadioButton.Checked)
                color1 = "blue";
            else if (yellow1RadioButton.Checked)
                color1 = "yellow";

            if (red2RadioButton.Checked)
                color2 = "red";
            else if (blue2RadioButton.Checked)
                color2 = "blue";
            else if (yellow2RadioButton.Checked)
                color2 = "yellow";

            if (color1 == "" || color2 == "")
            {
                MessageBox.Show("Please select two colors.");
                return;
            }

            if ((color1 == "red" && color2 == "blue") || (color1 == "blue" && color2 == "red"))
                this.BackColor = Color.Purple;
            else if ((color1 == "red" && color2 == "yellow") || (color1 == "yellow" && color2 == "red"))
                this.BackColor = Color.Orange;
            else if ((color1 == "blue" && color2 == "yellow") || (color1 == "yellow" && color2 == "blue"))
                this.BackColor = Color.Green;
            else if (color1 == color2)
            {

                if (color1 == "red") this.BackColor = Color.Red;
                else if (color1 == "blue") this.BackColor = Color.Blue;
                else if (color1 == "yellow") this.BackColor = Color.Yellow;
            }
        }

        private void okbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
