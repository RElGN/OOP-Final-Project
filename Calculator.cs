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
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
            panel1.BackColor = Color.FromArgb(75, Color.Black);
            label1.BackColor = Color.FromArgb(75, Color.Black);
            label2.BackColor = Color.FromArgb(75, Color.Black);
            label3.BackColor = Color.FromArgb(75, Color.Black);
            label4.BackColor = Color.FromArgb(75, Color.Black);
            label5.BackColor = Color.FromArgb(75, Color.Black);
            label6.BackColor = Color.FromArgb(75, Color.Black);
            label7.BackColor = Color.FromArgb(75, Color.Black);
            label8.BackColor = Color.FromArgb(75, Color.Black);

        }

        private void calculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(num1Input.Text) || string.IsNullOrWhiteSpace(num2Input.Text))
                {
                    errorInfo.Text = "Please fill in both input fields.";
                    return;
                }


                double num1 = Convert.ToDouble(num1Input.Text);
                double num2 = Convert.ToDouble(num2Input.Text);

                // Clear ErrorInfo
                errorInfo.Text = "";

                // Calculations
                double sumResult = num1 + num2;
                double differenceResult = num1 - num2;
                double productResult = num1 * num2;

                // Handle division by zero
                string quotientResult;
                if (num2 != 0)
                {
                    quotientResult = (num1 / num2).ToString();
                }
                else
                {
                    quotientResult = "Undefined";
                }

                // Display results
                sum.Text = $"{sumResult}";
                difference.Text = $"{differenceResult}";
                product.Text = $"{productResult}";
                quotient.Text = $"{quotientResult}";
            }
            catch (FormatException)
            {
                // Handle invalid input
                errorInfo.Text = "Please enter valid numbers.";
                sum.Text = "";
                difference.Text = "";
                product.Text = "";
                quotient.Text = "";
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
