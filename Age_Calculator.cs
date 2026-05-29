using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SAUSA_Final_Project
{
    public partial class Age_Calculator : Form
    {
        public Age_Calculator()
        {
            InitializeComponent();
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            errorInfo.Text = "";
            result.Text = "";

            try
            {
                int birthYear = Convert.ToInt16(userInput.Text);

                // Validate the birth year
                if (birthYear <= 0 || birthYear > DateTime.Now.Year)
                {
                    throw new ArgumentOutOfRangeException();
                }

                // Calculate the age
                int currentYear = DateTime.Now.Year;
                int age = currentYear - birthYear;

                // Display the result
                result.Text = $"You are {age} years old.";
            }
            catch (FormatException)
            {
                errorInfo.Text = "Error info: Input string was not in a correct format.";
            }
            catch (ArgumentOutOfRangeException ex)
            {
                errorInfo.Text = "Error info: The year must be a positive number and \n        cannot exceed the current year.";
            }
        }

        private void exit_Click(object sender, EventArgs e)
        {
            Home home = new Home();
            this.Close();
            home.ShowDialog();
        }
    }
}
