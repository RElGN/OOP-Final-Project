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
    public partial class DaysOfTheWeek : Form
    {
        public DaysOfTheWeek()
        {
            InitializeComponent();
        }

        private void check_Click(object sender, EventArgs e)
        {
            errorInfo.Text = "";
            result.Text = "";

            try
            {
                int day = Convert.ToInt16(userInput.Text);

                if (day <= 0)
                {
                    errorInfo.Text = "Invalid input. Please enter a number between 1-7.";
                }
                else if (day == 1)
                {
                    result.Text = "It's Sunday.";
                }
                else if (day == 2)
                {
                    result.Text = "It's Monday.";
                }
                else if (day == 3)
                {
                    result.Text = "It's Tuesday.";
                }
                else if (day == 4)
                {
                    result.Text = "It's Wednesday.";
                }
                else if (day == 5)
                {
                    result.Text = "It's Thursday.";
                }
                else if (day == 6)
                {
                    result.Text = "It's Friday.";
                }
                else if (day == 7)
                {
                    result.Text = "It's Saturday.";
                }
                else
                {
                    errorInfo.Text = "Invalid input. Please enter a number between 1-7.";
                }

            }
            catch (FormatException)
            {
                errorInfo.Text = "Invalid input. Please enter a valid number.";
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
