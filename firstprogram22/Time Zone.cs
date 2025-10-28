using System;
using System.Windows.Forms;

namespace firstprogram22
{
    public partial class Time_Zone : Form
    {
        public Time_Zone()
        {
            InitializeComponent();
        }

        private void okbutton_Click(object sender, EventArgs e)
        {
            
            string? city = cityListBox.SelectedItem?.ToString()?.Trim().ToLower();

            if (!string.IsNullOrEmpty(city))
            {
                switch (city)
                {
                    case "honolulu":
                        timeZoneLabel.Text = "Hawaii-Aleutian";
                        break;

                    case "san francisco":
                        timeZoneLabel.Text = "Pacific";
                        break;

                    case "denver":
                        timeZoneLabel.Text = "Mountain";
                        break;

                    case "minneapolis":
                        timeZoneLabel.Text = "Central";
                        break;

                    case "new york":
                        timeZoneLabel.Text = "Eastern";
                        break;

                    default:
                        timeZoneLabel.Text = "Unknown Time Zone";
                        break;
                }
               
            }
            else
            {
                MessageBox.Show("Select a city.");
            }
        }

        private void buttonexit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonclear_Click(object sender, EventArgs e)
        {
            timeZoneLabel.Text = string.Empty;
        }
    }
}
