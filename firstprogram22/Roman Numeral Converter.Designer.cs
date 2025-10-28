namespace firstprogram22
{
    partial class Roman_Numeral_Converter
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
            promptLabel = new Label();
            numberTextBox = new TextBox();
            resultLabel = new Label();
            buttonclear = new Button();
            buttonexit = new Button();
            convertButton = new Button();
            SuspendLayout();
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            promptLabel.Location = new Point(62, 61);
            promptLabel.Name = "promptLabel";
            promptLabel.Size = new Size(252, 26);
            promptLabel.TabIndex = 0;
            promptLabel.Text = "Enter a number (1–10):";
            // 
            // numberTextBox
            // 
            numberTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            numberTextBox.Location = new Point(384, 61);
            numberTextBox.Name = "numberTextBox";
            numberTextBox.Size = new Size(286, 35);
            numberTextBox.TabIndex = 1;
            numberTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // resultLabel
            // 
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(223, 175);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(315, 47);
            resultLabel.TabIndex = 2;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.Lime;
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(269, 298);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(174, 63);
            buttonclear.TabIndex = 89;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Lime;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(524, 298);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(174, 63);
            buttonexit.TabIndex = 88;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // convertButton
            // 
            convertButton.BackColor = Color.Lime;
            convertButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            convertButton.Location = new Point(37, 298);
            convertButton.Margin = new Padding(3, 4, 3, 4);
            convertButton.Name = "convertButton";
            convertButton.Size = new Size(174, 63);
            convertButton.TabIndex = 90;
            convertButton.Text = "Convert";
            convertButton.UseVisualStyleBackColor = false;
            convertButton.Click += convertButton_Click;
            // 
            // Roman_Numeral_Converter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(convertButton);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(resultLabel);
            Controls.Add(numberTextBox);
            Controls.Add(promptLabel);
            Name = "Roman_Numeral_Converter";
            Text = "Roman_Numeral_Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label promptLabel;
        private TextBox numberTextBox;
        private Label resultLabel;
        private Button buttonclear;
        private Button buttonexit;
        private Button convertButton;
    }
}