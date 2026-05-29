namespace SAUSA_Final_Project
{
    partial class LogIn
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            usernameInput = new TextBox();
            passwordInput = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            loginButton = new Button();
            exitButton = new Button();
            errorMessage = new Label();
            SuspendLayout();
            // 
            // usernameInput
            // 
            usernameInput.BackColor = Color.Thistle;
            usernameInput.BorderStyle = BorderStyle.None;
            usernameInput.Font = new Font("Lucida Sans Typewriter", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernameInput.Location = new Point(407, 195);
            usernameInput.Name = "usernameInput";
            usernameInput.Size = new Size(125, 20);
            usernameInput.TabIndex = 0;
            usernameInput.TextChanged += usernameInput_TextChanged;
            // 
            // passwordInput
            // 
            passwordInput.BackColor = Color.Thistle;
            passwordInput.BorderStyle = BorderStyle.None;
            passwordInput.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passwordInput.Location = new Point(407, 243);
            passwordInput.Name = "passwordInput";
            passwordInput.PasswordChar = '•';
            passwordInput.Size = new Size(125, 23);
            passwordInput.TabIndex = 1;
            passwordInput.TextChanged += passwordInput_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Lucida Console", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(224, 187);
            label1.Name = "label1";
            label1.Size = new Size(165, 30);
            label1.TabIndex = 2;
            label1.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 217);
            label2.Name = "label2";
            label2.Size = new Size(0, 20);
            label2.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Lucida Console", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(224, 243);
            label3.Name = "label3";
            label3.Size = new Size(157, 30);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Lucida Sans Typewriter", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(101, 118);
            label4.Name = "label4";
            label4.Size = new Size(612, 42);
            label4.TabIndex = 5;
            label4.Text = "OBJECT-ORIENTED PROGRAMMING";
            // 
            // loginButton
            // 
            loginButton.BackColor = Color.BlueViolet;
            loginButton.FlatStyle = FlatStyle.Popup;
            loginButton.Font = new Font("Lucida Sans Typewriter", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginButton.ForeColor = Color.White;
            loginButton.Location = new Point(267, 328);
            loginButton.Name = "loginButton";
            loginButton.Size = new Size(102, 38);
            loginButton.TabIndex = 6;
            loginButton.Text = "LOGIN";
            loginButton.UseVisualStyleBackColor = false;
            loginButton.Click += loginButton_Click;
            // 
            // exitButton
            // 
            exitButton.BackColor = Color.BlueViolet;
            exitButton.FlatStyle = FlatStyle.Popup;
            exitButton.Font = new Font("Lucida Sans Typewriter", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exitButton.ForeColor = Color.White;
            exitButton.Location = new Point(393, 328);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(102, 38);
            exitButton.TabIndex = 7;
            exitButton.Text = "EXIT";
            exitButton.UseVisualStyleBackColor = false;
            exitButton.Click += exitButton_Click;
            // 
            // errorMessage
            // 
            errorMessage.AutoSize = true;
            errorMessage.BackColor = Color.Transparent;
            errorMessage.Font = new Font("Lucida Console", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            errorMessage.ForeColor = Color.LavenderBlush;
            errorMessage.Location = new Point(209, 295);
            errorMessage.Name = "errorMessage";
            errorMessage.Size = new Size(0, 15);
            errorMessage.TabIndex = 8;
            // 
            // LogIn
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Download_free_image_of_City_architecture_astronomy_cityscape___by_tata_at_work_about_anime_background__night_city_background_vector__lofi__anime__and_neon_japan_12831443;
            ClientSize = new Size(800, 449);
            Controls.Add(errorMessage);
            Controls.Add(exitButton);
            Controls.Add(loginButton);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(passwordInput);
            Controls.Add(usernameInput);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LogIn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Log In";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox usernameInput;
        private TextBox passwordInput;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button loginButton;
        private Button exitButton;
        private Label errorMessage;
    }
}
