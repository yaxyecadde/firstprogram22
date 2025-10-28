namespace firstprogram22
{
    partial class Loan_Qualifier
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
            labeltree = new Label();
            decisionLabel = new Label();
            clearbutton = new Button();
            exitbutton = new Button();
            yearsTextBox = new TextBox();
            salaryTextBox = new TextBox();
            labeltwo = new Label();
            labelone = new Label();
            SuspendLayout();
            // 
            // checkButton
            // 
            checkButton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkButton.Location = new Point(49, 334);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(199, 65);
            checkButton.TabIndex = 38;
            checkButton.Text = "Check Qualification";
            checkButton.UseVisualStyleBackColor = true;
            checkButton.Click += checkButton_Click;
            // 
            // labeltree
            // 
            labeltree.AutoSize = true;
            labeltree.BackColor = Color.FromArgb(128, 255, 128);
            labeltree.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltree.Location = new Point(126, 210);
            labeltree.Name = "labeltree";
            labeltree.Size = new Size(155, 23);
            labeltree.TabIndex = 37;
            labeltree.Text = "Loan decision:";
            // 
            // decisionLabel
            // 
            decisionLabel.BackColor = Color.White;
            decisionLabel.Font = new Font("Century", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            decisionLabel.Location = new Point(58, 260);
            decisionLabel.Name = "decisionLabel";
            decisionLabel.Size = new Size(615, 56);
            decisionLabel.TabIndex = 36;
            decisionLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(286, 334);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(161, 65);
            clearbutton.TabIndex = 35;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(510, 334);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(163, 65);
            exitbutton.TabIndex = 34;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // yearsTextBox
            // 
            yearsTextBox.Location = new Point(347, 141);
            yearsTextBox.Name = "yearsTextBox";
            yearsTextBox.Size = new Size(326, 31);
            yearsTextBox.TabIndex = 33;
            // 
            // salaryTextBox
            // 
            salaryTextBox.Location = new Point(347, 97);
            salaryTextBox.Name = "salaryTextBox";
            salaryTextBox.Size = new Size(326, 31);
            salaryTextBox.TabIndex = 32;
            // 
            // labeltwo
            // 
            labeltwo.AutoSize = true;
            labeltwo.BackColor = Color.FromArgb(128, 255, 128);
            labeltwo.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltwo.Location = new Point(58, 158);
            labeltwo.Name = "labeltwo";
            labeltwo.Size = new Size(223, 23);
            labeltwo.TabIndex = 31;
            labeltwo.Text = "Years at current job:";
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(128, 255, 128);
            labelone.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(121, 101);
            labelone.Name = "labelone";
            labelone.Size = new Size(160, 23);
            labelone.TabIndex = 30;
            labelone.Text = "Annual salary:";
            // 
            // Loan_Qualifier
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(checkButton);
            Controls.Add(labeltree);
            Controls.Add(decisionLabel);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(yearsTextBox);
            Controls.Add(salaryTextBox);
            Controls.Add(labeltwo);
            Controls.Add(labelone);
            Name = "Loan_Qualifier";
            Text = "Loan_Qualifier";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button checkButton;
        private Label labeltree;
        private Label decisionLabel;
        private Button clearbutton;
        private Button exitbutton;
        private TextBox yearsTextBox;
        private TextBox salaryTextBox;
        private Label labeltwo;
        private Label labelone;
    }
}