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
    public partial class Area_Of_A_Rectangle : Form
    {
        public Area_Of_A_Rectangle()
        {
            InitializeComponent();
        }

        private void calculate_Click(object sender, EventArgs e)
        {
            try
            {
                double length = Convert.ToDouble(lengthInput.Text);
                double width = Convert.ToDouble(widthInput.Text);

                errorInfo.Text = "";
                result.Text = "";

                // Calculate area
                double area = length * width;

                // Display result in label
                result.Text = $"{area}";
            }
            catch (Exception ex)
            {
                result.Text = "";
                // Handle invalid inputs
                errorInfo.Text = "Please enter valid numbers.";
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
