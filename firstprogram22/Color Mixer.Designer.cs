namespace firstprogram22
{
    partial class Color_Mixer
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
            yellow1RadioButton = new RadioButton();
            blue1RadioButton = new RadioButton();
            red1RadioButton = new RadioButton();
            groupBox1 = new System.Windows.Forms.GroupBox();
            yellow2RadioButton = new RadioButton();
            blue2RadioButton = new RadioButton();
            red2RadioButton = new RadioButton();
            mixButton = new Button();
            colorGroupBox.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Red;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(530, 355);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(172, 63);
            okbutton.TabIndex = 88;
            okbutton.Text = "&Exit";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // colorGroupBox
            // 
            colorGroupBox.BackColor = Color.FromArgb(255, 192, 128);
            colorGroupBox.Controls.Add(yellow1RadioButton);
            colorGroupBox.Controls.Add(blue1RadioButton);
            colorGroupBox.Controls.Add(red1RadioButton);
            colorGroupBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            colorGroupBox.Location = new Point(94, 12);
            colorGroupBox.Name = "colorGroupBox";
            colorGroupBox.Size = new Size(302, 297);
            colorGroupBox.TabIndex = 89;
            colorGroupBox.TabStop = false;
            colorGroupBox.Text = "Select the first color";
            // 
            // yellow1RadioButton
            // 
            yellow1RadioButton.AutoSize = true;
            yellow1RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yellow1RadioButton.Location = new Point(82, 175);
            yellow1RadioButton.Name = "yellow1RadioButton";
            yellow1RadioButton.Size = new Size(100, 29);
            yellow1RadioButton.TabIndex = 3;
            yellow1RadioButton.TabStop = true;
            yellow1RadioButton.Text = "Yellow";
            yellow1RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            yellow1RadioButton.UseVisualStyleBackColor = true;
            // 
            // blue1RadioButton
            // 
            blue1RadioButton.AutoSize = true;
            blue1RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            blue1RadioButton.Location = new Point(82, 125);
            blue1RadioButton.Name = "blue1RadioButton";
            blue1RadioButton.Size = new Size(80, 29);
            blue1RadioButton.TabIndex = 5;
            blue1RadioButton.TabStop = true;
            blue1RadioButton.Text = "Blue";
            blue1RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            blue1RadioButton.UseVisualStyleBackColor = true;
            // 
            // red1RadioButton
            // 
            red1RadioButton.AutoSize = true;
            red1RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            red1RadioButton.Location = new Point(82, 74);
            red1RadioButton.Name = "red1RadioButton";
            red1RadioButton.Size = new Size(75, 29);
            red1RadioButton.TabIndex = 4;
            red1RadioButton.TabStop = true;
            red1RadioButton.Text = "Red";
            red1RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            red1RadioButton.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 128);
            groupBox1.Controls.Add(yellow2RadioButton);
            groupBox1.Controls.Add(blue2RadioButton);
            groupBox1.Controls.Add(red2RadioButton);
            groupBox1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(448, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(302, 297);
            groupBox1.TabIndex = 90;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select the first color";
            // 
            // yellow2RadioButton
            // 
            yellow2RadioButton.AutoSize = true;
            yellow2RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yellow2RadioButton.Location = new Point(82, 175);
            yellow2RadioButton.Name = "yellow2RadioButton";
            yellow2RadioButton.Size = new Size(100, 29);
            yellow2RadioButton.TabIndex = 3;
            yellow2RadioButton.TabStop = true;
            yellow2RadioButton.Text = "Yellow";
            yellow2RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            yellow2RadioButton.UseVisualStyleBackColor = true;
            // 
            // blue2RadioButton
            // 
            blue2RadioButton.AutoSize = true;
            blue2RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            blue2RadioButton.Location = new Point(82, 125);
            blue2RadioButton.Name = "blue2RadioButton";
            blue2RadioButton.Size = new Size(80, 29);
            blue2RadioButton.TabIndex = 5;
            blue2RadioButton.TabStop = true;
            blue2RadioButton.Text = "Blue";
            blue2RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            blue2RadioButton.UseVisualStyleBackColor = true;
            // 
            // red2RadioButton
            // 
            red2RadioButton.AutoSize = true;
            red2RadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            red2RadioButton.Location = new Point(82, 74);
            red2RadioButton.Name = "red2RadioButton";
            red2RadioButton.Size = new Size(75, 29);
            red2RadioButton.TabIndex = 4;
            red2RadioButton.TabStop = true;
            red2RadioButton.Text = "Red";
            red2RadioButton.TextAlign = ContentAlignment.MiddleCenter;
            red2RadioButton.UseVisualStyleBackColor = true;
            // 
            // mixButton
            // 
            mixButton.BackColor = Color.Lime;
            mixButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mixButton.Location = new Point(176, 355);
            mixButton.Margin = new Padding(3, 4, 3, 4);
            mixButton.Name = "mixButton";
            mixButton.Size = new Size(175, 63);
            mixButton.TabIndex = 91;
            mixButton.Text = "Mix";
            mixButton.UseVisualStyleBackColor = false;
            mixButton.Click += mixButton_Click;
            // 
            // Color_Mixer
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(mixButton);
            Controls.Add(groupBox1);
            Controls.Add(okbutton);
            Controls.Add(colorGroupBox);
            Name = "Color_Mixer";
            Text = "Color_Mixer";
            colorGroupBox.ResumeLayout(false);
            colorGroupBox.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button okbutton;
        private System.Windows.Forms.GroupBox colorGroupBox;
        private RadioButton yellow1RadioButton;
        private RadioButton blue1RadioButton;
        private RadioButton red1RadioButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private RadioButton yellow2RadioButton;
        private RadioButton blue2RadioButton;
        private RadioButton red2RadioButton;
        private Button mixButton;
    }
}