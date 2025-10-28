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
    public partial class Sentence_Builder : Form
    {
        public Sentence_Builder()
        {
            InitializeComponent();
        }

        string sentence = "";
        private void AddWord(string word)
        {
            sentence += word + " ";
            labelSentence.Text = sentence;
        }


        private void btnA_Click(object sender, EventArgs e)
        {
            AddWord("A");
        }

        private void abtn_Click(object sender, EventArgs e)
        {
            AddWord("a");
        }

        private void btnAn_Click(object sender, EventArgs e)
        {
            AddWord("An");
        }

        private void anbtn_Click(object sender, EventArgs e)
        {
            AddWord("n");
        }

        private void btnThe_Click(object sender, EventArgs e)
        {
            AddWord("The");
        }

        private void btnMan_Click(object sender, EventArgs e)
        {
            AddWord("man");
        }

        private void btnWomen_Click(object sender, EventArgs e)
        {
            AddWord("women");
        }

        private void btnDog_Click(object sender, EventArgs e)
        {
            AddWord("");
        }

        private void btnCat_Click(object sender, EventArgs e)
        {
            AddWord("cat");
        }

        private void btnCar_Click(object sender, EventArgs e)
        {
            AddWord("car");
        }

        private void btnBicycle_Click(object sender, EventArgs e)
        {
            AddWord("bicycle");
        }

        private void btnBeautiful_Click(object sender, EventArgs e)
        {
            AddWord("beautiful");
        }

        private void btnBig_Click(object sender, EventArgs e)
        {
            AddWord("big");
        }

        private void btnSmall_Click(object sender, EventArgs e)
        {
            AddWord("small");
        }

        private void btnStrange_Click(object sender, EventArgs e)
        {
            AddWord("strange");
        }

        private void btnLookedAt_Click(object sender, EventArgs e)
        {
            AddWord("looked at");
        }

        private void btnRode_Click(object sender, EventArgs e)
        {
            AddWord("rode");
        }

        private void btnSpokeTo_Click(object sender, EventArgs e)
        {
            AddWord("spoke");
        }

        private void btnLoughedAt_Click(object sender, EventArgs e)
        {
            AddWord("loughed at");
        }

        private void btnDrove_Click(object sender, EventArgs e)
        {
            AddWord("drove");
        }

        private void thebtn_Click(object sender, EventArgs e)
        {
            AddWord("the");
        }

        private void btnSpace_Click(object sender, EventArgs e)
        {
            AddWord("");
        }

        private void btndot_Click(object sender, EventArgs e)
        {
            AddWord(".");
        }

        private void btnlayab_Click(object sender, EventArgs e)
        {
            AddWord("!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            sentence = "";
            labelSentence.Text = "";
        }

        private void btnExite_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
