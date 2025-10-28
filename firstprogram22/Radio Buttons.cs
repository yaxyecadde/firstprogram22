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
    public partial class Radio_Buttons : Form
    {
        public Radio_Buttons()
        {
            InitializeComponent();
        }

        private void okbutton_Click(object sender, EventArgs e)
        {
        
            string message = "";

            if (rdoCoffee.Checked)
                message = "You selected Coffee.";
            else if (rdoTea.Checked)
                message = "You selected Tea.";
            else if (rdoSoftDrink.Checked)
                message = "You selected Soft Drink.";
            else
                message = "Please select a drink.";

            MessageBox.Show(message, "Your Choice");
        }


    }
}
