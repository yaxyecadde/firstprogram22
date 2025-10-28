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
    public partial class Panel_Example : Form
    {
        public Panel_Example()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            
            string firstName = txtfirstname.Text;
            string lastName = txtlastname.Text;
            string phone = txttelephone.Text;


            if (firstName == "" || lastName == "" || phone == "")
            {
                lblResult.Text = "Fadlan dhammaan xogta buuxi!";
                lblResult.ForeColor = Color.Red;
                return;
            }

            lblResult.Text = $"Name: {firstName} {lastName}\nPhone: {phone}";
            lblResult.ForeColor = Color.Blue;
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtfirstname.Clear();
            txtlastname.Clear();
            txttelephone.Clear();
            txtfirstname.Focus();
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
    }
}
