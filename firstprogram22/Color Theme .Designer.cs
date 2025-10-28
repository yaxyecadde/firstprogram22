namespace firstprogram22
{
    partial class Color_Theme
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
            okbutton = new Button();
            colorGroupBox = new System.Windows.Forms.GroupBox();
            normalRadioButton = new RadioButton();
            yellowRadioButton = new RadioButton();
            whiteRadioButton = new RadioButton();
            redRadioButton = new RadioButton();
            colorGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(284, 356);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(205, 63);
            okbutton.TabIndex = 86;
            okbutton.Text = "&Exit";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // colorGroupBox
            // 
            colorGroupBox.BackColor = Color.FromArgb(255, 192, 128);
            colorGroupBox.Controls.Add(normalRadioButton);
            colorGroupBox.Controls.Add(yellowRadioButton);
            colorGroupBox.Controls.Add(whiteRadioButton);
            colorGroupBox.Controls.Add(redRadioButton);
            colorGroupBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colorGroupBox.Location = new Point(243, 34);
            colorGroupBox.Name = "colorGroupBox";
            colorGroupBox.Size = new Size(302, 297);
            colorGroupBox.TabIndex = 87;
            colorGroupBox.TabStop = false;
            colorGroupBox.Text = "Select a Backround Colour";
            // 
            // normalRadioButton
            // 
            normalRadioButton.AutoSize = true;
            normalRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            normalRadioButton.Location = new Point(82, 226);
            normalRadioButton.Name = "normalRadioButton";
            normalRadioButton.Size = new Size(183, 29);
            normalRadioButton.TabIndex = 6;
            normalRadioButton.TabStop = true;
            normalRadioButton.Text = "Back to Normal";
            normalRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            normalRadioButton.UseVisualStyleBackColor = true;
            normalRadioButton.CheckedChanged += normalRadioButton_CheckedChanged;
            // 
            // yellowRadioButton
            // 
            yellowRadioButton.AutoSize = true;
            yellowRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yellowRadioButton.Location = new Point(82, 66);
            yellowRadioButton.Name = "yellowRadioButton";
            yellowRadioButton.Size = new Size(100, 29);
            yellowRadioButton.TabIndex = 3;
            yellowRadioButton.TabStop = true;
            yellowRadioButton.Text = "Yellow";
            yellowRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            yellowRadioButton.UseVisualStyleBackColor = true;
            yellowRadioButton.CheckedChanged += yellowRadioButton_CheckedChanged;
            // 
            // whiteRadioButton
            // 
            whiteRadioButton.AutoSize = true;
            whiteRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            whiteRadioButton.Location = new Point(82, 171);
            whiteRadioButton.Name = "whiteRadioButton";
            whiteRadioButton.Size = new Size(93, 29);
            whiteRadioButton.TabIndex = 5;
            whiteRadioButton.TabStop = true;
            whiteRadioButton.Text = "White";
            whiteRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            whiteRadioButton.UseVisualStyleBackColor = true;
            whiteRadioButton.CheckedChanged += whiteRadioButton_CheckedChanged;
            // 
            // redRadioButton
            // 
            redRadioButton.AutoSize = true;
            redRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            redRadioButton.Location = new Point(82, 119);
            redRadioButton.Name = "redRadioButton";
            redRadioButton.Size = new Size(75, 29);
            redRadioButton.TabIndex = 4;
            redRadioButton.TabStop = true;
            redRadioButton.Text = "Red";
            redRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            redRadioButton.UseVisualStyleBackColor = true;
            redRadioButton.CheckedChanged += redRadioButton_CheckedChanged;
            // 
            // Color_Theme
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(okbutton);
            Controls.Add(colorGroupBox);
            Name = "Color_Theme";
            Text = "Color_Theme";
            colorGroupBox.ResumeLayout(false);
            colorGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button okbutton;
        private System.Windows.Forms.GroupBox colorGroupBox;
        private RadioButton yellowRadioButton;
        private RadioButton whiteRadioButton;
        private RadioButton redRadioButton;
        private RadioButton normalRadioButton;
    }
}