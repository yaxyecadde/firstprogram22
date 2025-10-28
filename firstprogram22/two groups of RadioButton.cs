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
    public partial class two_groups_of_RadioButton : Form
    {
        public two_groups_of_RadioButton()
        {
            InitializeComponent();
        }

        private void okbutton_Click(object sender, EventArgs e)
        {
            string drinkChoice = "";
            string mealChoice = "";

            
            if (rdoCoffee.Checked)
                drinkChoice = "Coffee";
            else if (rdoTea.Checked)
                drinkChoice = "Tea";
            else if (rdoSoftdrink.Checked)
                drinkChoice = "Soft Drink";

            if (rdoBreakfast.Checked)
                mealChoice = "Breakfast";
            else if (rdoLunch.Checked)
                mealChoice = "Lunch";
            else if (rdoDinner.Checked)
                mealChoice = "Dinner";

            
            MessageBox.Show("You selected: " + drinkChoice + " and " + mealChoice);
        }
    }
   
}
