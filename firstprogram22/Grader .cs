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
    public partial class Grader : Form
    {
        public Grader()
        {
            InitializeComponent();
        }

        private void determineGradeButton_Click(object sender, EventArgs e)
        {
            try
            {
                double testScore;
                testScore = double.Parse(testScoreTextBox.Text);

                if (testScore < 60)
                {
                    gradeLabel.Text = "F";
                }
                else if (testScore < 70)
                {
                    gradeLabel.Text = "D";
                }
                else if (testScore < 80)
                {
                    gradeLabel.Text = "C";
                }
                else if (testScore < 90)
                {
                    gradeLabel.Text = "B";
                }
                else
                {
                    gradeLabel.Text = "A";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void clearbutton_Click(object sender, EventArgs e)
        {
            testScoreTextBox.Text = " ";
            gradeLabel.Text = " ";
        }

        private void exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
