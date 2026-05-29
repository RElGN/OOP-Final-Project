namespace SAUSA_Final_Project
{
    partial class Age_Calculator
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
            label3 = new Label();
            exit = new Button();
            label4 = new Label();
            label2 = new Label();
            userInput = new TextBox();
            calculate = new Button();
            result = new Label();
            errorInfo = new Label();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(174, 234);
            label3.Name = "label3";
            label3.Size = new Size(100, 30);
            label3.TabIndex = 16;
            label3.Text = "Result :";
            // 
            // exit
            // 
            exit.BackColor = Color.PaleVioletRed;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.GhostWhite;
            exit.Location = new Point(365, 279);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(126, 49);
            exit.TabIndex = 15;
            exit.Text = "EXIT";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Franklin Gothic Heavy", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(202, 107);
            label4.Name = "label4";
            label4.Size = new Size(388, 47);
            label4.TabIndex = 14;
            label4.Text = "CALCULATE MY AGE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(174, 190);
            label2.Name = "label2";
            label2.Size = new Size(194, 30);
            label2.TabIndex = 13;
            label2.Text = "Input Birthyear :";
            // 
            // userInput
            // 
            userInput.BackColor = Color.Thistle;
            userInput.BorderStyle = BorderStyle.None;
            userInput.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userInput.Location = new Point(372, 197);
            userInput.Name = "userInput";
            userInput.Size = new Size(137, 23);
            userInput.TabIndex = 12;
            // 
            // calculate
            // 
            calculate.BackColor = Color.PaleVioletRed;
            calculate.FlatStyle = FlatStyle.Popup;
            calculate.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculate.ForeColor = Color.GhostWhite;
            calculate.Location = new Point(222, 279);
            calculate.Margin = new Padding(3, 4, 3, 4);
            calculate.Name = "calculate";
            calculate.Size = new Size(126, 49);
            calculate.TabIndex = 11;
            calculate.Text = "CALCULATE";
            calculate.UseVisualStyleBackColor = false;
            calculate.Click += calculate_Click;
            // 
            // result
            // 
            result.AutoSize = true;
            result.BackColor = Color.Thistle;
            result.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            result.ForeColor = Color.Black;
            result.Location = new Point(286, 234);
            result.Name = "result";
            result.Size = new Size(0, 30);
            result.TabIndex = 17;
            // 
            // errorInfo
            // 
            errorInfo.AutoSize = true;
            errorInfo.BackColor = Color.Plum;
            errorInfo.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            errorInfo.ForeColor = Color.Black;
            errorInfo.Location = new Point(129, 362);
            errorInfo.Name = "errorInfo";
            errorInfo.Size = new Size(0, 30);
            errorInfo.TabIndex = 19;
            // 
            // Age_Calculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__32_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(741, 445);
            Controls.Add(errorInfo);
            Controls.Add(result);
            Controls.Add(label3);
            Controls.Add(exit);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(userInput);
            Controls.Add(calculate);
            DoubleBuffered = true;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Age_Calculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Age Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private Button exit;
        private Label label4;
        private Label label2;
        private TextBox userInput;
        private Button calculate;
        private Label result;
        private Label errorInfo;
    }
}