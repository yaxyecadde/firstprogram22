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
    public partial class Friend_File : Form
    {
        public Friend_File()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            //try
            //{
            //    StreamWriter outputFile;
            //    outputFile = File.CreateText("Friend.txt");
            //    outputFile.WriteLine(nameTextBox.Text);
            //    outputFile.Close();
            //    MessageBox.Show("The name was written.");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}


            //try
            //{
            //    StreamWriter outputFile;
            //    outputFile = File.CreateText("Numbers.txt");
            //    for (int count = 1; count <= 10; count++)
            //    {
            //        outputFile.WriteLine(count);
            //    }
            //    outputFile.Close();
            //    MessageBox.Show("The name was written.");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

            //try
            //{
            //    StreamWriter outputFile;
            //    outputFile = File.AppendText("Names.txt");
            //    outputFile.WriteLine("Lynn");
            //    outputFile.WriteLine("Steve");
            //    outputFile.WriteLine("Bill");
            //    outputFile.Close();
            //    MessageBox.Show("The name was written.");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

            //try
            //{
            //    StreamWriter outputFile;
            //    outputFile = File.AppendText("Batch of computer science.txt");
            //    outputFile.WriteLine("Batch 10");
            //    outputFile.WriteLine("Batch 11");
            //    outputFile.WriteLine("Batch 12");
            //    outputFile.WriteLine("Batch 13");
            //    outputFile.WriteLine("Batch 14");
            //    outputFile.Close();
            //    MessageBox.Show("The name was written.");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

            try
            {
                StreamWriter outputFile;
                outputFile = File.CreateText(@"C:\Users\yaxye\source\repos\firstprogram22\firstprogram22\bin\Debug\net8.0-windows\tijaabo.txt");
                outputFile.WriteLine("Batch 10");
                outputFile.Close();
                MessageBox.Show("The name was written.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            nameTextBox.Text = " ";
        }
    }
}
