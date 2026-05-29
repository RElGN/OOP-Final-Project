namespace SAUSA_Final_Project
{
    public partial class LogIn : Form
    {
        public LogIn()
        {
            InitializeComponent();
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            String username = "admin";
            String password = "123456";

            String usernameValidation = usernameInput.Text;
            String passwordValidation = passwordInput.Text;

            try
            {
                if (usernameValidation == username && passwordValidation == password)
                {
                    errorMessage.Text = "";
                    Home home = new Home();
                    this.Hide(); // Hide the login form
                    home.ShowDialog(); // Show the home page
                    
                }
                else
                {
                    throw new ArgumentException("Incorrect Username or Password.");
                }

            }
            catch (ArgumentException ex)
            {
               errorMessage.Text = $"Error : {ex.Message}";
            }

        }

        private void usernameInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void passwordInput_TextChanged(object sender, EventArgs e)
        {

        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
