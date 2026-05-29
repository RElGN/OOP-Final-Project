namespace SAUSA_Final_Project
{
    partial class DaysOfTheWeek
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            errorInfo = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            result = new Label();
            exit = new Button();
            userInput = new TextBox();
            check = new Button();
            SuspendLayout();
            // 
            // errorInfo
            // 
            errorInfo.AutoSize = true;
            errorInfo.BackColor = Color.Plum;
            errorInfo.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            errorInfo.ForeColor = Color.Black;
            errorInfo.Location = new Point(137, 328);
            errorInfo.Name = "errorInfo";
            errorInfo.Size = new Size(0, 30);
            errorInfo.TabIndex = 44;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(159, 200);
            label3.Name = "label3";
            label3.Size = new Size(100, 30);
            label3.TabIndex = 42;
            label3.Text = "Result :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(153, 159);
            label2.Name = "label2";
            label2.Size = new Size(177, 30);
            label2.TabIndex = 39;
            label2.Text = "Enter the Day: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Franklin Gothic Heavy", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(159, 81);
            label4.Name = "label4";
            label4.Size = new Size(378, 47);
            label4.TabIndex = 40;
            label4.Text = "DAYS OF THE WEEK";
            // 
            // result
            // 
            result.AutoSize = true;
            result.BackColor = Color.Thistle;
            result.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            result.ForeColor = SystemColors.ControlText;
            result.Location = new Point(357, 200);
            result.Name = "result";
            result.Size = new Size(0, 30);
            result.TabIndex = 43;
            // 
            // exit
            // 
            exit.BackColor = Color.PaleVioletRed;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.GhostWhite;
            exit.Location = new Point(350, 245);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(126, 49);
            exit.TabIndex = 41;
            exit.Text = "EXIT";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // userInput
            // 
            userInput.BackColor = Color.Thistle;
            userInput.BorderStyle = BorderStyle.None;
            userInput.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userInput.Location = new Point(357, 163);
            userInput.Name = "userInput";
            userInput.Size = new Size(137, 23);
            userInput.TabIndex = 38;
            // 
            // check
            // 
            check.BackColor = Color.PaleVioletRed;
            check.FlatStyle = FlatStyle.Popup;
            check.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            check.ForeColor = Color.GhostWhite;
            check.Location = new Point(207, 245);
            check.Margin = new Padding(3, 4, 3, 4);
            check.Name = "check";
            check.Size = new Size(126, 49);
            check.TabIndex = 37;
            check.Text = "CHECK";
            check.UseVisualStyleBackColor = false;
            check.Click += check_Click;
            // 
            // DaysOfTheWeek
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__20_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(681, 429);
            Controls.Add(errorInfo);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label4);
            Controls.Add(result);
            Controls.Add(exit);
            Controls.Add(userInput);
            Controls.Add(check);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DaysOfTheWeek";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DaysOfTheWeek";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label errorInfo;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label result;
        private Button exit;
        private TextBox userInput;
        private Button check;
    }
}