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
    public partial class NameFormatter : Form
    {
        public NameFormatter()
        {
            InitializeComponent();
        }

        private void buttonformat1_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"{TitletextBox.Text} {FirstNametextBox.Text} {MiddleNametextBox.Text} {LastNametextBox.Text}";
        }

        private void buttonFormat2_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"{FirstNametextBox.Text} {MiddleNametextBox.Text} {LastNametextBox.Text}";

        }

        private void buttonFormat3_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"{FirstNametextBox.Text} {LastNametextBox.Text}";
        }

        private void buttonFormat4_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"{FirstNametextBox.Text} {MiddleNametextBox.Text} {LastNametextBox.Text} {TitletextBox.Text}";
        }

        private void buttonFormat5_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"  {LastNametextBox.Text} {FirstNametextBox.Text} {MiddleNametextBox.Text}";
        }

        private void buttonFormat6_Click(object sender, EventArgs e)
        {
            labelresult.Text = $"  {LastNametextBox.Text} {FirstNametextBox.Text}";
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            FirstNametextBox.Clear();
            MiddleNametextBox.Clear();
            LastNametextBox.Clear();
            TitletextBox.Clear();
            labelresult.Text = "";
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
