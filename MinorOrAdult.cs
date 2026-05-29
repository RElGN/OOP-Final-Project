using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAUSA_Final_Project
{
    public partial class MinorOrAdult : Form
    {
        public MinorOrAdult()
        {
            InitializeComponent();
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Close();
            home.ShowDialog();
        }

        private void check_Click(object sender, EventArgs e)
        {
            errorInfo.Text = "";
            result.Text = "";


            try
            {
                int age = Convert.ToInt16(userInput.Text);

                // Validate the birth year
                if (age < 0)
                {
                    errorInfo.Text = "Age can't be negative. Please enter a valid age.";
                }
                else if (age < 18)
                {
                    result.Text = "You're a Minor.";
                }
                else if (age < 60)
                {
                    result.Text = "You're an Adult.";
                }
                else
                {
                    result.Text = "You're a Senior Citizen.";
                }
            }
            catch (FormatException)
            {
                errorInfo.Text = "Invalid input. Please enter a valid numerical age.";
            }
        }
    }
}
