namespace firstprogram22
{
    partial class Grader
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
            testScoreTextBox = new TextBox();
            labeltwo = new Label();
            labelone = new Label();
            determineGradeButton = new Button();
            clearbutton = new Button();
            exitbutton = new Button();
            gradeLabel = new Label();
            SuspendLayout();
            // 
            // testScoreTextBox
            // 
            testScoreTextBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            testScoreTextBox.Location = new Point(376, 58);
            testScoreTextBox.Name = "testScoreTextBox";
            testScoreTextBox.Size = new Size(326, 28);
            testScoreTextBox.TabIndex = 36;
            // 
            // labeltwo
            // 
            labeltwo.BackColor = Color.FromArgb(128, 255, 128);
            labeltwo.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltwo.Location = new Point(147, 135);
            labeltwo.Name = "labeltwo";
            labeltwo.Size = new Size(204, 47);
            labeltwo.TabIndex = 35;
            labeltwo.Text = "Your grade:";
            labeltwo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(128, 255, 128);
            labelone.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(133, 61);
            labelone.Name = "labelone";
            labelone.Size = new Size(218, 25);
            labelone.TabIndex = 34;
            labelone.Text = "Enter your test score:";
            labelone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // determineGradeButton
            // 
            determineGradeButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            determineGradeButton.Location = new Point(133, 291);
            determineGradeButton.Name = "determineGradeButton";
            determineGradeButton.Size = new Size(173, 65);
            determineGradeButton.TabIndex = 41;
            determineGradeButton.Text = "Determine Grade";
            determineGradeButton.UseVisualStyleBackColor = true;
            determineGradeButton.Click += determineGradeButton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(343, 291);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(161, 65);
            clearbutton.TabIndex = 40;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(536, 291);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(163, 65);
            exitbutton.TabIndex = 39;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // gradeLabel
            // 
            gradeLabel.BackColor = Color.White;
            gradeLabel.BorderStyle = BorderStyle.FixedSingle;
            gradeLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gradeLabel.Location = new Point(376, 135);
            gradeLabel.Name = "gradeLabel";
            gradeLabel.Size = new Size(326, 47);
            gradeLabel.TabIndex = 42;
            gradeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Grader
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(gradeLabel);
            Controls.Add(determineGradeButton);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(testScoreTextBox);
            Controls.Add(labeltwo);
            Controls.Add(labelone);
            Name = "Grader";
            Text = "Grader";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox testScoreTextBox;
        private Label labeltwo;
        private Label labelone;
        private Button determineGradeButton;
        private Button clearbutton;
        private Button exitbutton;
        private Label gradeLabel;
    }
}