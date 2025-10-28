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
    public partial class cardidentifier : Form
    {
        public cardidentifier()
        {
            InitializeComponent();
        }

        private void cardonepictureBox_Click(object sender, EventArgs e)
        {
            identifiercardlabel.Text = "Ace of spades";
        }

        private void cardtwopictureBox_Click(object sender, EventArgs e)
        {
            identifiercardlabel.Text = "Two of spades";
        }

        private void cardthreepictureBox_Click(object sender, EventArgs e)
        {
            identifiercardlabel.Text = "Three of clubs";
        }

        private void cardfourpictureBox_Click(object sender, EventArgs e)
        {
            identifiercardlabel.Text = "JOKER";
        }

        private void cardfivepictureBox_Click(object sender, EventArgs e)
        {
            identifiercardlabel.Text = "QUEEN";
        }

        private void Exitbutton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
