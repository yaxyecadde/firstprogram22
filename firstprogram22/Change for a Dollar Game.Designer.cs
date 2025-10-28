namespace firstprogram22
{
    partial class Change_for_a_Dollar_Game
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
            quarterLabel = new Label();
            nickelTextBox = new TextBox();
            labelresult = new Label();
            checkButton = new Button();
            dimeLabel = new Label();
            exitbutton1 = new Button();
            pennyTextBox = new TextBox();
            nickelLabel = new Label();
            pennyLabel = new Label();
            clearbutton = new Button();
            dimeTextBox = new TextBox();
            quarterTextBox = new TextBox();
            resultLabel = new Label();
            SuspendLayout();
            // 
            // quarterLabel
            // 
            quarterLabel.AutoSize = true;
            quarterLabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            quarterLabel.ForeColor = Color.Black;
            quarterLabel.Location = new Point(217, 226);
            quarterLabel.Name = "quarterLabel";
            quarterLabel.Size = new Size(141, 32);
            quarterLabel.TabIndex = 112;
            quarterLabel.Text = "Quarters:";
            // 
            // nickelTextBox
            // 
            nickelTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            nickelTextBox.Location = new Point(364, 113);
            nickelTextBox.Margin = new Padding(3, 4, 3, 4);
            nickelTextBox.Name = "nickelTextBox";
            nickelTextBox.Size = new Size(334, 30);
            nickelTextBox.TabIndex = 105;
            // 
            // labelresult
            // 
            labelresult.BackColor = Color.White;
            labelresult.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelresult.Location = new Point(364, 413);
            labelresult.Name = "labelresult";
            labelresult.Size = new Size(334, 38);
            labelresult.TabIndex = 109;
            labelresult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // checkButton
            // 
            checkButton.BackColor = Color.Lime;
            checkButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkButton.ForeColor = Color.Black;
            checkButton.Location = new Point(130, 293);
            checkButton.Margin = new Padding(3, 4, 3, 4);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(144, 63);
            checkButton.TabIndex = 108;
            checkButton.Text = "Check Amount";
            checkButton.UseVisualStyleBackColor = false;
            checkButton.Click += checkButton_Click;
            // 
            // dimeLabel
            // 
            dimeLabel.AutoSize = true;
            dimeLabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            dimeLabel.ForeColor = Color.Black;
            dimeLabel.Location = new Point(244, 171);
            dimeLabel.Name = "dimeLabel";
            dimeLabel.Size = new Size(108, 32);
            dimeLabel.TabIndex = 107;
            dimeLabel.Text = "Dimes:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.Red;
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(562, 293);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 108;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // pennyTextBox
            // 
            pennyTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pennyTextBox.Location = new Point(364, 50);
            pennyTextBox.Margin = new Padding(3, 4, 3, 4);
            pennyTextBox.Name = "pennyTextBox";
            pennyTextBox.Size = new Size(334, 30);
            pennyTextBox.TabIndex = 104;
            // 
            // nickelLabel
            // 
            nickelLabel.AutoSize = true;
            nickelLabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            nickelLabel.ForeColor = Color.Black;
            nickelLabel.Location = new Point(230, 113);
            nickelLabel.Name = "nickelLabel";
            nickelLabel.Size = new Size(122, 32);
            nickelLabel.TabIndex = 103;
            nickelLabel.Text = "Nickels:";
            // 
            // pennyLabel
            // 
            pennyLabel.AutoSize = true;
            pennyLabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            pennyLabel.ForeColor = Color.Black;
            pennyLabel.Location = new Point(224, 50);
            pennyLabel.Name = "pennyLabel";
            pennyLabel.Size = new Size(134, 32);
            pennyLabel.TabIndex = 102;
            pennyLabel.Text = "Pennies:";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(255, 128, 128);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(340, 293);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 106;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // dimeTextBox
            // 
            dimeTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dimeTextBox.Location = new Point(364, 171);
            dimeTextBox.Margin = new Padding(3, 4, 3, 4);
            dimeTextBox.Name = "dimeTextBox";
            dimeTextBox.Size = new Size(334, 30);
            dimeTextBox.TabIndex = 106;
            // 
            // quarterTextBox
            // 
            quarterTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            quarterTextBox.Location = new Point(364, 229);
            quarterTextBox.Margin = new Padding(3, 4, 3, 4);
            quarterTextBox.Name = "quarterTextBox";
            quarterTextBox.Size = new Size(334, 30);
            quarterTextBox.TabIndex = 107;
            // 
            // resultLabel
            // 
            resultLabel.AutoSize = true;
            resultLabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            resultLabel.ForeColor = Color.Black;
            resultLabel.Location = new Point(206, 419);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(110, 32);
            resultLabel.TabIndex = 115;
            resultLabel.Text = "Result:";
            // 
            // Change_for_a_Dollar_Game
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(850, 505);
            Controls.Add(resultLabel);
            Controls.Add(quarterTextBox);
            Controls.Add(dimeTextBox);
            Controls.Add(quarterLabel);
            Controls.Add(nickelTextBox);
            Controls.Add(labelresult);
            Controls.Add(checkButton);
            Controls.Add(dimeLabel);
            Controls.Add(exitbutton1);
            Controls.Add(pennyTextBox);
            Controls.Add(nickelLabel);
            Controls.Add(pennyLabel);
            Controls.Add(clearbutton);
            Name = "Change_for_a_Dollar_Game";
            Text = "Change_for_a_Dollar_Game";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label quarterLabel;
        private TextBox nickelTextBox;
        private Label labelresult;
        private Button checkButton;
        private Label dimeLabel;
        private Button exitbutton1;
        private TextBox pennyTextBox;
        private Label nickelLabel;
        private Label pennyLabel;
        private Button clearbutton;
        private TextBox dimeTextBox;
        private TextBox quarterTextBox;
        private Label resultLabel;
    }
}