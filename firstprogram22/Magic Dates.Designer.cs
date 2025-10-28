namespace firstprogram22
{
    partial class Magic_Dates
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
            checkButton = new Button();
            buttonclear = new Button();
            buttonexit = new Button();
            resultLabel = new Label();
            monthTextBox = new TextBox();
            monthLabel = new Label();
            dayTextBox = new TextBox();
            yearTextBox = new TextBox();
            dayLabel = new Label();
            yearLabel = new Label();
            SuspendLayout();
            // 
            // checkButton
            // 
            checkButton.BackColor = Color.Lime;
            checkButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkButton.Location = new Point(87, 256);
            checkButton.Margin = new Padding(3, 4, 3, 4);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(164, 67);
            checkButton.TabIndex = 101;
            checkButton.Text = "Check Date";
            checkButton.UseVisualStyleBackColor = false;
            checkButton.Click += checkButton_Click;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.Lime;
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(319, 256);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(164, 67);
            buttonclear.TabIndex = 103;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Red;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(574, 256);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(164, 67);
            buttonexit.TabIndex = 104;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // resultLabel
            // 
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(238, 354);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(304, 57);
            resultLabel.TabIndex = 102;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // monthTextBox
            // 
            monthTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            monthTextBox.Location = new Point(382, 48);
            monthTextBox.Name = "monthTextBox";
            monthTextBox.Size = new Size(275, 35);
            monthTextBox.TabIndex = 98;
            monthTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // monthLabel
            // 
            monthLabel.AutoSize = true;
            monthLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            monthLabel.Location = new Point(100, 57);
            monthLabel.Name = "monthLabel";
            monthLabel.Size = new Size(218, 26);
            monthLabel.TabIndex = 105;
            monthLabel.Text = "Enter month (1–12):";
            // 
            // dayTextBox
            // 
            dayTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dayTextBox.Location = new Point(382, 112);
            dayTextBox.Name = "dayTextBox";
            dayTextBox.Size = new Size(275, 35);
            dayTextBox.TabIndex = 99;
            dayTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // yearTextBox
            // 
            yearTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            yearTextBox.Location = new Point(382, 184);
            yearTextBox.Name = "yearTextBox";
            yearTextBox.Size = new Size(275, 35);
            yearTextBox.TabIndex = 100;
            yearTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // dayLabel
            // 
            dayLabel.AutoSize = true;
            dayLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayLabel.Location = new Point(189, 121);
            dayLabel.Name = "dayLabel";
            dayLabel.Size = new Size(121, 26);
            dayLabel.TabIndex = 106;
            dayLabel.Text = "Enter day:";
            // 
            // yearLabel
            // 
            yearLabel.AutoSize = true;
            yearLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yearLabel.Location = new Point(92, 193);
            yearLabel.Name = "yearLabel";
            yearLabel.Size = new Size(226, 26);
            yearLabel.TabIndex = 107;
            yearLabel.Text = "Enter two-digit year:";
            // 
            // Magic_Dates
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(yearLabel);
            Controls.Add(dayLabel);
            Controls.Add(yearTextBox);
            Controls.Add(dayTextBox);
            Controls.Add(checkButton);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(resultLabel);
            Controls.Add(monthTextBox);
            Controls.Add(monthLabel);
            Name = "Magic_Dates";
            Text = "Magic_Dates";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button checkButton;
        private Button buttonclear;
        private Button buttonexit;
        private Label resultLabel;
        private TextBox monthTextBox;
        private Label monthLabel;
        private TextBox dayTextBox;
        private TextBox yearTextBox;
        private Label dayLabel;
        private Label yearLabel;
    }
}