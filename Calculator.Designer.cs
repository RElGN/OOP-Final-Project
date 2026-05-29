namespace SAUSA_Final_Project
{
    partial class Calculator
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
            exit = new Button();
            calculate = new Button();
            num2Input = new TextBox();
            label1 = new Label();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            num1Input = new TextBox();
            errorInfo = new Label();
            panel1 = new Panel();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            sum = new Label();
            difference = new Label();
            product = new Label();
            quotient = new Label();
            panel2 = new Panel();
            panel3 = new Panel();
            panel4 = new Panel();
            panel5 = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            panel5.SuspendLayout();
            SuspendLayout();
            // 
            // exit
            // 
            exit.BackColor = Color.PaleVioletRed;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.GhostWhite;
            exit.Location = new Point(295, 508);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(128, 39);
            exit.TabIndex = 26;
            exit.Text = "EXIT";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // calculate
            // 
            calculate.BackColor = Color.PaleVioletRed;
            calculate.FlatStyle = FlatStyle.Popup;
            calculate.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculate.ForeColor = Color.GhostWhite;
            calculate.Location = new Point(163, 508);
            calculate.Margin = new Padding(3, 4, 3, 4);
            calculate.Name = "calculate";
            calculate.Size = new Size(126, 39);
            calculate.TabIndex = 25;
            calculate.Text = "CALCULATE";
            calculate.UseVisualStyleBackColor = false;
            calculate.Click += calculate_Click;
            // 
            // num2Input
            // 
            num2Input.BackColor = Color.Thistle;
            num2Input.BorderStyle = BorderStyle.None;
            num2Input.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            num2Input.Location = new Point(281, 218);
            num2Input.Name = "num2Input";
            num2Input.Size = new Size(170, 23);
            num2Input.TabIndex = 34;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Black;
            label1.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(116, 211);
            label1.Name = "label1";
            label1.Size = new Size(128, 30);
            label1.TabIndex = 33;
            label1.Text = "Number 2:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Black;
            label3.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(116, 268);
            label3.Name = "label3";
            label3.Size = new Size(100, 30);
            label3.TabIndex = 32;
            label3.Text = "Result :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Black;
            label4.Font = new Font("Franklin Gothic Heavy", 24F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(163, 81);
            label4.Name = "label4";
            label4.Size = new Size(267, 47);
            label4.TabIndex = 31;
            label4.Text = "CALCULATOR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Black;
            label2.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(116, 163);
            label2.Name = "label2";
            label2.Size = new Size(134, 30);
            label2.TabIndex = 30;
            label2.Text = "Number 1 :";
            // 
            // num1Input
            // 
            num1Input.BackColor = Color.Thistle;
            num1Input.BorderStyle = BorderStyle.None;
            num1Input.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            num1Input.Location = new Point(281, 170);
            num1Input.Name = "num1Input";
            num1Input.Size = new Size(170, 23);
            num1Input.TabIndex = 29;
            // 
            // errorInfo
            // 
            errorInfo.AutoSize = true;
            errorInfo.BackColor = Color.PaleVioletRed;
            errorInfo.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            errorInfo.ForeColor = Color.Black;
            errorInfo.Location = new Point(185, 225);
            errorInfo.Name = "errorInfo";
            errorInfo.Size = new Size(0, 25);
            errorInfo.TabIndex = 35;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Black;
            panel1.Controls.Add(errorInfo);
            panel1.Location = new Point(63, 54);
            panel1.Name = "panel1";
            panel1.Size = new Size(497, 539);
            panel1.TabIndex = 36;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Black;
            label5.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(116, 317);
            label5.Name = "label5";
            label5.Size = new Size(76, 30);
            label5.TabIndex = 37;
            label5.Text = "Sum :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Black;
            label6.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(116, 358);
            label6.Name = "label6";
            label6.Size = new Size(145, 30);
            label6.TabIndex = 38;
            label6.Text = "Difference :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Black;
            label7.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(116, 405);
            label7.Name = "label7";
            label7.Size = new Size(114, 30);
            label7.TabIndex = 39;
            label7.Text = "Product :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Black;
            label8.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(116, 447);
            label8.Name = "label8";
            label8.Size = new Size(124, 30);
            label8.TabIndex = 40;
            label8.Text = "Quotient :";
            // 
            // sum
            // 
            sum.AutoSize = true;
            sum.BackColor = Color.Plum;
            sum.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            sum.ForeColor = Color.Black;
            sum.Location = new Point(11, 0);
            sum.Name = "sum";
            sum.Size = new Size(0, 30);
            sum.TabIndex = 41;
            // 
            // difference
            // 
            difference.AutoSize = true;
            difference.BackColor = Color.Plum;
            difference.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            difference.ForeColor = Color.Black;
            difference.Location = new Point(11, 0);
            difference.Name = "difference";
            difference.Size = new Size(0, 30);
            difference.TabIndex = 42;
            // 
            // product
            // 
            product.AutoSize = true;
            product.BackColor = Color.Plum;
            product.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            product.ForeColor = Color.Black;
            product.Location = new Point(11, 0);
            product.Name = "product";
            product.Size = new Size(0, 30);
            product.TabIndex = 43;
            // 
            // quotient
            // 
            quotient.AutoSize = true;
            quotient.BackColor = Color.Plum;
            quotient.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            quotient.ForeColor = Color.Black;
            quotient.Location = new Point(11, 0);
            quotient.Name = "quotient";
            quotient.Size = new Size(0, 30);
            quotient.TabIndex = 44;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Plum;
            panel2.Controls.Add(sum);
            panel2.Location = new Point(278, 317);
            panel2.Name = "panel2";
            panel2.Size = new Size(173, 30);
            panel2.TabIndex = 45;
            // 
            // panel3
            // 
            panel3.BackColor = Color.Plum;
            panel3.Controls.Add(difference);
            panel3.Location = new Point(278, 358);
            panel3.Name = "panel3";
            panel3.Size = new Size(173, 30);
            panel3.TabIndex = 46;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Plum;
            panel4.Controls.Add(product);
            panel4.Location = new Point(278, 405);
            panel4.Name = "panel4";
            panel4.Size = new Size(173, 30);
            panel4.TabIndex = 47;
            // 
            // panel5
            // 
            panel5.BackColor = Color.Plum;
            panel5.Controls.Add(quotient);
            panel5.Location = new Point(278, 447);
            panel5.Name = "panel5";
            panel5.Size = new Size(173, 30);
            panel5.TabIndex = 48;
            // 
            // Calculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__14___1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(619, 665);
            Controls.Add(label4);
            Controls.Add(panel5);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(num2Input);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(num1Input);
            Controls.Add(exit);
            Controls.Add(calculate);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Calculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exit;
        private Button calculate;
        private TextBox num2Input;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label2;
        private TextBox num1Input;
        private Label errorInfo;
        private Panel panel1;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label sum;
        private Label difference;
        private Label product;
        private Label quotient;
        private Panel panel2;
        private Panel panel3;
        private Panel panel4;
        private Panel panel5;
    }
}