namespace firstprogram22
{
    partial class Book_Club_Points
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
            booksTextBox = new TextBox();
            barchasedlabel = new Label();
            resultLabel = new Label();
            buttonclear = new Button();
            buttonexit = new Button();
            calculateButton = new Button();
            SuspendLayout();
            // 
            // booksTextBox
            // 
            booksTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            booksTextBox.Location = new Point(457, 41);
            booksTextBox.Name = "booksTextBox";
            booksTextBox.Size = new Size(275, 35);
            booksTextBox.TabIndex = 106;
            booksTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // barchasedlabel
            // 
            barchasedlabel.AutoSize = true;
            barchasedlabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            barchasedlabel.Location = new Point(50, 50);
            barchasedlabel.Name = "barchasedlabel";
            barchasedlabel.Size = new Size(377, 26);
            barchasedlabel.TabIndex = 107;
            barchasedlabel.Text = "Enter number of books purchased:";
            // 
            // resultLabel
            // 
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(249, 175);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(304, 50);
            resultLabel.TabIndex = 108;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.FromArgb(255, 128, 128);
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(318, 313);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(164, 67);
            buttonclear.TabIndex = 118;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Red;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(573, 313);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(164, 67);
            buttonexit.TabIndex = 119;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // calculateButton
            // 
            calculateButton.BackColor = Color.Lime;
            calculateButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculateButton.Location = new Point(50, 313);
            calculateButton.Margin = new Padding(3, 4, 3, 4);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(196, 67);
            calculateButton.TabIndex = 120;
            calculateButton.Text = "Calculate Points";
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;
            // 
            // Book_Club_Points
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(calculateButton);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(resultLabel);
            Controls.Add(booksTextBox);
            Controls.Add(barchasedlabel);
            Name = "Book_Club_Points";
            Text = "Book_Club_Points";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox booksTextBox;
        private Label barchasedlabel;
        private Label resultLabel;
        private Button buttonclear;
        private Button buttonexit;
        private Button calculateButton;
    }
}