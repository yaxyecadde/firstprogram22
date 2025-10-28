namespace firstprogram22
{
    partial class Payroll_with_Overtime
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
            clearbutton = new Button();
            exitbutton = new Button();
            houlyPayrateTextBox = new TextBox();
            hoursWorkedTextBox = new TextBox();
            labeltwo = new Label();
            labelone = new Label();
            grossPayLabel = new Label();
            labeltree = new Label();
            calculatebutton = new Button();
            SuspendLayout();
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(355, 251);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(112, 65);
            clearbutton.TabIndex = 26;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(530, 251);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(112, 65);
            exitbutton.TabIndex = 25;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // houlyPayrateTextBox
            // 
            houlyPayrateTextBox.Location = new Point(430, 100);
            houlyPayrateTextBox.Name = "houlyPayrateTextBox";
            houlyPayrateTextBox.Size = new Size(243, 31);
            houlyPayrateTextBox.TabIndex = 23;
            // 
            // hoursWorkedTextBox
            // 
            hoursWorkedTextBox.Location = new Point(430, 52);
            hoursWorkedTextBox.Name = "hoursWorkedTextBox";
            hoursWorkedTextBox.Size = new Size(243, 31);
            hoursWorkedTextBox.TabIndex = 22;
            // 
            // labeltwo
            // 
            labeltwo.AutoSize = true;
            labeltwo.BackColor = Color.FromArgb(128, 255, 128);
            labeltwo.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltwo.Location = new Point(227, 108);
            labeltwo.Name = "labeltwo";
            labeltwo.Size = new Size(172, 23);
            labeltwo.TabIndex = 21;
            labeltwo.Text = "Houty Pay Rate";
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(128, 255, 128);
            labelone.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(127, 52);
            labelone.Name = "labelone";
            labelone.Size = new Size(272, 23);
            labelone.TabIndex = 20;
            labelone.Text = "Number of Hours Worked";
            // 
            // grossPayLabel
            // 
            grossPayLabel.BackColor = Color.White;
            grossPayLabel.Font = new Font("Century", 10F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            grossPayLabel.Location = new Point(430, 155);
            grossPayLabel.Name = "grossPayLabel";
            grossPayLabel.Size = new Size(243, 38);
            grossPayLabel.TabIndex = 27;
            grossPayLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labeltree
            // 
            labeltree.AutoSize = true;
            labeltree.BackColor = Color.FromArgb(128, 255, 128);
            labeltree.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltree.Location = new Point(286, 170);
            labeltree.Name = "labeltree";
            labeltree.Size = new Size(113, 23);
            labeltree.TabIndex = 28;
            labeltree.Text = "Gross Pay";
            // 
            // calculatebutton
            // 
            calculatebutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebutton.Location = new Point(197, 251);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(112, 65);
            calculatebutton.TabIndex = 29;
            calculatebutton.Text = "Calculate Cross Pay";
            calculatebutton.UseVisualStyleBackColor = true;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // Payroll_with_Overtime
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(calculatebutton);
            Controls.Add(labeltree);
            Controls.Add(grossPayLabel);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(houlyPayrateTextBox);
            Controls.Add(hoursWorkedTextBox);
            Controls.Add(labeltwo);
            Controls.Add(labelone);
            Name = "Payroll_with_Overtime";
            Text = "Payroll_with_Overtime";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button clearbutton;
        private Button exitbutton;
        private TextBox houlyPayrateTextBox;
        private TextBox hoursWorkedTextBox;
        private Label labeltwo;
        private Label labelone;
        private Label grossPayLabel;
        private Label labeltree;
        private Button calculatebutton;
    }
}