namespace firstprogram22
{
    partial class Body_Mass_Index_Program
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
            labelstatus = new Label();
            labelbmi = new Label();
            calculatebutton = new Button();
            bmiLabel = new Label();
            exitbutton1 = new Button();
            weightTextBox = new TextBox();
            heightLabel = new Label();
            weightLabel = new Label();
            clearbutton = new Button();
            heightTextBox = new TextBox();
            statusLabel = new Label();
            SuspendLayout();
            // 
            // labelstatus
            // 
            labelstatus.BackColor = Color.White;
            labelstatus.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelstatus.Location = new Point(381, 239);
            labelstatus.Name = "labelstatus";
            labelstatus.Size = new Size(334, 38);
            labelstatus.TabIndex = 99;
            labelstatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelbmi
            // 
            labelbmi.BackColor = Color.White;
            labelbmi.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelbmi.Location = new Point(381, 182);
            labelbmi.Name = "labelbmi";
            labelbmi.Size = new Size(334, 38);
            labelbmi.TabIndex = 98;
            labelbmi.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(119, 330);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 94;
            calculatebutton.Text = "Calculate BMI";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // bmiLabel
            // 
            bmiLabel.AutoSize = true;
            bmiLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bmiLabel.ForeColor = Color.Black;
            bmiLabel.Location = new Point(224, 188);
            bmiLabel.Name = "bmiLabel";
            bmiLabel.Size = new Size(123, 25);
            bmiLabel.TabIndex = 96;
            bmiLabel.Text = "BMI Result:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.Red;
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(551, 330);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 97;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // weightTextBox
            // 
            weightTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            weightTextBox.Location = new Point(381, 42);
            weightTextBox.Margin = new Padding(3, 4, 3, 4);
            weightTextBox.Name = "weightTextBox";
            weightTextBox.Size = new Size(334, 30);
            weightTextBox.TabIndex = 93;
            // 
            // heightLabel
            // 
            heightLabel.AutoSize = true;
            heightLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            heightLabel.ForeColor = Color.Black;
            heightLabel.Location = new Point(137, 108);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new Size(223, 25);
            heightLabel.TabIndex = 92;
            heightLabel.Text = "Enter Height (inches):";
            // 
            // weightLabel
            // 
            weightLabel.AutoSize = true;
            weightLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            weightLabel.ForeColor = Color.Black;
            weightLabel.Location = new Point(123, 45);
            weightLabel.Name = "weightLabel";
            weightLabel.Size = new Size(237, 25);
            weightLabel.TabIndex = 91;
            weightLabel.Text = "Enter Weight (pounds):";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(255, 128, 128);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(329, 330);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 95;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // heightTextBox
            // 
            heightTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            heightTextBox.Location = new Point(381, 105);
            heightTextBox.Margin = new Padding(3, 4, 3, 4);
            heightTextBox.Name = "heightTextBox";
            heightTextBox.Size = new Size(334, 30);
            heightTextBox.TabIndex = 100;
            // 
            // statusLabel
            // 
            statusLabel.AutoSize = true;
            statusLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            statusLabel.ForeColor = Color.Black;
            statusLabel.Location = new Point(266, 239);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(81, 25);
            statusLabel.TabIndex = 101;
            statusLabel.Text = "Status:";
            // 
            // Body_Mass_Index_Program
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(statusLabel);
            Controls.Add(heightTextBox);
            Controls.Add(labelstatus);
            Controls.Add(labelbmi);
            Controls.Add(calculatebutton);
            Controls.Add(bmiLabel);
            Controls.Add(exitbutton1);
            Controls.Add(weightTextBox);
            Controls.Add(heightLabel);
            Controls.Add(weightLabel);
            Controls.Add(clearbutton);
            Name = "Body_Mass_Index_Program";
            Text = "Body_Mass_Index_Program";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelstatus;
        private Label labelbmi;
        private Button calculatebutton;
        private Label bmiLabel;
        private Button exitbutton1;
        private TextBox weightTextBox;
        private Label heightLabel;
        private Label weightLabel;
        private Button clearbutton;
        private TextBox heightTextBox;
        private Label statusLabel;
    }
}