namespace firstprogram22
{
    partial class Mass_and_Weight_Calculator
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
            calculateButton = new Button();
            buttonclear = new Button();
            buttonexit = new Button();
            resultLabel = new Label();
            massTextBox = new TextBox();
            massLabel = new Label();
            SuspendLayout();
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.Lime;
            calculateButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculateButton.Location = new Point(70, 312);
            calculateButton.Margin = new Padding(3, 4, 3, 4);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(174, 63);
            calculateButton.TabIndex = 96;
            calculateButton.Text = "Calculate Weight";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.Lime;
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(302, 312);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(174, 63);
            buttonclear.TabIndex = 95;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Lime;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(557, 312);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(174, 63);
            buttonexit.TabIndex = 94;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // resultLabel
            // 
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(256, 189);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(315, 47);
            resultLabel.TabIndex = 93;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // massTextBox
            // 
            massTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            massTextBox.Location = new Point(417, 75);
            massTextBox.Name = "massTextBox";
            massTextBox.Size = new Size(286, 35);
            massTextBox.TabIndex = 92;
            massTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // massLabel
            // 
            massLabel.AutoSize = true;
            massLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            massLabel.Location = new Point(70, 80);
            massLabel.Name = "massLabel";
            massLabel.Size = new Size(316, 26);
            massLabel.TabIndex = 91;
            massLabel.Text = "Enter the object's mass (kg):";
            // 
            // Mass_and_Weight_Calculator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(calculateButton);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(resultLabel);
            Controls.Add(massTextBox);
            Controls.Add(massLabel);
            Name = "Mass_and_Weight_Calculator";
            Text = "Mass_and_Weight_Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculateButton;
        private Button buttonclear;
        private Button buttonexit;
        private Label resultLabel;
        private TextBox massTextBox;
        private Label massLabel;
    }
}