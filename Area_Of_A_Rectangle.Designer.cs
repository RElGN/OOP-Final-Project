namespace SAUSA_Final_Project
{
    partial class Area_Of_A_Rectangle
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
            exit = new Button();
            label4 = new Label();
            label2 = new Label();
            lengthInput = new TextBox();
            calculate = new Button();
            label1 = new Label();
            widthInput = new TextBox();
            result = new Label();
            SuspendLayout();
            // 
            // errorInfo
            // 
            errorInfo.AutoSize = true;
            errorInfo.BackColor = Color.Plum;
            errorInfo.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            errorInfo.ForeColor = Color.Black;
            errorInfo.Location = new Point(228, 384);
            errorInfo.Name = "errorInfo";
            errorInfo.Size = new Size(0, 30);
            errorInfo.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(180, 272);
            label3.Name = "label3";
            label3.Size = new Size(100, 30);
            label3.TabIndex = 25;
            label3.Text = "Result :";
            // 
            // exit
            // 
            exit.BackColor = Color.PaleVioletRed;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.GhostWhite;
            exit.Location = new Point(371, 318);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(126, 49);
            exit.TabIndex = 24;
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
            label4.Location = new Point(155, 95);
            label4.Name = "label4";
            label4.Size = new Size(449, 47);
            label4.TabIndex = 23;
            label4.Text = "AREA OF A RECTANGLE";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(180, 167);
            label2.Name = "label2";
            label2.Size = new Size(170, 30);
            label2.TabIndex = 22;
            label2.Text = "Enter Length :";
            // 
            // lengthInput
            // 
            lengthInput.BackColor = Color.Thistle;
            lengthInput.BorderStyle = BorderStyle.None;
            lengthInput.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lengthInput.Location = new Point(378, 174);
            lengthInput.Name = "lengthInput";
            lengthInput.Size = new Size(137, 23);
            lengthInput.TabIndex = 21;
            // 
            // calculate
            // 
            calculate.BackColor = Color.PaleVioletRed;
            calculate.FlatStyle = FlatStyle.Popup;
            calculate.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculate.ForeColor = Color.GhostWhite;
            calculate.Location = new Point(228, 318);
            calculate.Margin = new Padding(3, 4, 3, 4);
            calculate.Name = "calculate";
            calculate.Size = new Size(126, 49);
            calculate.TabIndex = 20;
            calculate.Text = "CALCULATE";
            calculate.UseVisualStyleBackColor = false;
            calculate.Click += calculate_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Franklin Gothic Heavy", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(180, 215);
            label1.Name = "label1";
            label1.Size = new Size(158, 30);
            label1.TabIndex = 27;
            label1.Text = "Enter Width :";
            // 
            // widthInput
            // 
            widthInput.BackColor = Color.Thistle;
            widthInput.BorderStyle = BorderStyle.None;
            widthInput.Font = new Font("Franklin Gothic Medium Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            widthInput.Location = new Point(378, 222);
            widthInput.Name = "widthInput";
            widthInput.Size = new Size(137, 23);
            widthInput.TabIndex = 28;
            // 
            // result
            // 
            result.AutoSize = true;
            result.BackColor = Color.Thistle;
            result.Font = new Font("Franklin Gothic Medium Cond", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            result.ForeColor = Color.Black;
            result.Location = new Point(378, 272);
            result.Name = "result";
            result.Size = new Size(0, 30);
            result.TabIndex = 29;
            // 
            // Area_Of_A_Rectangle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.download__33_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(749, 486);
            Controls.Add(result);
            Controls.Add(widthInput);
            Controls.Add(label1);
            Controls.Add(errorInfo);
            Controls.Add(label3);
            Controls.Add(exit);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(lengthInput);
            Controls.Add(calculate);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Area_Of_A_Rectangle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Area_Of_A_Rectangle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label errorInfo;
        private Label label3;
        private Button exit;
        private Label label4;
        private Label label2;
        private TextBox lengthInput;
        private Button calculate;
        private Label label1;
        private TextBox widthInput;
        private Label result;
    }
}