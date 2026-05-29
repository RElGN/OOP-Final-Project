namespace SAUSA_Final_Project
{
    partial class My_Resume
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
            SuspendLayout();
            // 
            // exit
            // 
            exit.BackColor = Color.Indigo;
            exit.FlatStyle = FlatStyle.Popup;
            exit.Font = new Font("Lucida Sans Typewriter", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exit.ForeColor = Color.GhostWhite;
            exit.Location = new Point(484, 752);
            exit.Margin = new Padding(3, 4, 3, 4);
            exit.Name = "exit";
            exit.Size = new Size(106, 33);
            exit.TabIndex = 184;
            exit.Text = "EXIT";
            exit.UseVisualStyleBackColor = false;
            exit.Click += exit_Click;
            // 
            // My_Resume
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Screenshot__185_;
            ClientSize = new Size(693, 942);
            Controls.Add(exit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "My_Resume";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Resume";
            ResumeLayout(false);
        }

        #endregion

        private Button exit;
    }
}