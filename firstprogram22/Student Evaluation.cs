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
    public partial class Student_Evaluation : Form
    {
        public Student_Evaluation()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            double Csharp = double.Parse(txtCshap.Text);
            double sad = double.Parse(txtSad.Text);
            double java = double.Parse(txtJava.Text);
            double statistic = double.Parse(txtStatitic.Text);
            double accounting = double.Parse(txtAccounting.Text);
            double networking = double.Parse(txtNetworking.Text);
            double mis = double.Parse(txtMIS.Text);


            if (Csharp > 100)
            {
                MessageBox.Show("Cshap: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCshap.Focus();
                return;
            }
            else if (sad > 100)
            {
                MessageBox.Show("Sad: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSad.Focus();
                return;
            }
            else if (java > 100)
            {
                MessageBox.Show("Java: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtJava.Focus();
                return;
            }
            else if (statistic > 100)
            {
                MessageBox.Show("Statistic: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStatitic.Focus();   
                return;
            }

            else if (accounting > 100)
            {
                MessageBox.Show("Accounting: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAccounting.Focus();
                return;
            }

            else if (networking > 100)
            {
                MessageBox.Show("Networking: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNetworking.Focus();
                return;
            }

            else if (mis > 100) 
            {
                MessageBox.Show("MIS: Fadlan geli tiro sax ah oo u dhexeysa 0 ilaa 100", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMIS.Focus();
                return;
            }

            else
            {
                double Total = Csharp + sad + java + statistic + accounting + networking + mis;
                double average = Total / 7;

                Totallbl.Text = "Total Marks: " + Total.ToString();
                averagelbl.Text = "Average Marks: " + average.ToString("0.00");
            }


        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            txtCshap.Clear();
            txtSad.Clear();
            txtJava.Clear();
            txtStatitic.Clear();
            txtAccounting.Clear();
            txtNetworking.Clear();
            txtMIS.Clear();
            Totallbl.Text = " ";
            averagelbl.Text = " ";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtNetworking_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
