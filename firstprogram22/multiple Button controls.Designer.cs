namespace firstprogram22
{
    partial class multiple_Button_controls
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
            thirdbutton = new Button();
            secondButton = new Button();
            firstButton = new Button();
            SuspendLayout();
            // 
            // thirdbutton
            // 
            thirdbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            thirdbutton.Location = new Point(585, 137);
            thirdbutton.Name = "thirdbutton";
            thirdbutton.Size = new Size(162, 50);
            thirdbutton.TabIndex = 12;
            thirdbutton.Text = "Third Button";
            thirdbutton.UseVisualStyleBackColor = true;
            thirdbutton.Click += thirdbutton_Click;
            // 
            // secondButton
            // 
            secondButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            secondButton.Location = new Point(309, 137);
            secondButton.Name = "secondButton";
            secondButton.Size = new Size(183, 50);
            secondButton.TabIndex = 11;
            secondButton.Text = "Second Button";
            secondButton.UseVisualStyleBackColor = true;
            secondButton.Click += secondButton_Click;
            // 
            // firstButton
            // 
            firstButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstButton.Location = new Point(50, 137);
            firstButton.Name = "firstButton";
            firstButton.Size = new Size(155, 50);
            firstButton.TabIndex = 10;
            firstButton.Text = "First Button";
            firstButton.UseVisualStyleBackColor = true;
            firstButton.Click += firstButton_Click;
            // 
            // multiple_Button_controls
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 356);
            Controls.Add(thirdbutton);
            Controls.Add(secondButton);
            Controls.Add(firstButton);
            Name = "multiple_Button_controls";
            Text = "multiple_Button_controls";
            ResumeLayout(false);
        }

        #endregion

        private Button thirdbutton;
        private Button secondButton;
        private Button firstButton;
    }
}