using Microsoft.Win32.SafeHandles;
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
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void verifyACharacterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Verify_A_Charcter verifyForm = new Verify_A_Charcter();
            verifyForm.Show();

        }

        private void calculateMyAgeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Age_Calculator ageCalcuatorForm = new Age_Calculator();
            ageCalcuatorForm.Show();
        }

        private void areaOfRectangleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Area_Of_A_Rectangle areaOfARectangle = new Area_Of_A_Rectangle();
            areaOfARectangle.Show();
        }

        private void registrationFormToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registration_Form registration = new Registration_Form();
            registration.Show();
        }

        private void myResumeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            My_Resume resume = new My_Resume();
            resume.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            LogIn logIn = new LogIn();
            logIn.Show();
        }

        private void mySimpleCalculatorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Calculator calcu = new Calculator();
            calcu.Show();
        }

        private void minorOrAdultToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            MinorOrAdult minorOrAdult = new MinorOrAdult();
            minorOrAdult.Show();
        }

        private void daysOfTheWeekToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            DaysOfTheWeek daysOfTheWeek = new DaysOfTheWeek();
            daysOfTheWeek.Show();
        }

        private void temperatureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Temperature temp = new Temperature();
            temp.Show();
        }

        private void studentGWAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentGWA studentGWA = new StudentGWA();
            studentGWA.Show();
        }
    }
}
