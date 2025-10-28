namespace firstprogram22
{
    partial class Add_Two_Numbers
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
            addButton = new Button();
            clearbutton = new Button();
            exitbutton = new Button();
            labelone = new Label();
            firstTextBox = new TextBox();
            label1 = new Label();
            secondTextBox = new TextBox();
            SuspendLayout();
            // 
            // addButton
            // 
            addButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addButton.Location = new Point(118, 305);
            addButton.Name = "addButton";
            addButton.Size = new Size(171, 65);
            addButton.TabIndex = 52;
            addButton.Text = "Add";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(326, 305);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(161, 65);
            clearbutton.TabIndex = 53;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(519, 305);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(163, 65);
            exitbutton.TabIndex = 54;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(255, 128, 0);
            labelone.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(263, 55);
            labelone.Name = "labelone";
            labelone.Size = new Size(277, 29);
            labelone.TabIndex = 51;
            labelone.Text = "Enter the Secret Word.";
            labelone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // firstTextBox
            // 
            firstTextBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstTextBox.Location = new Point(286, 169);
            firstTextBox.Name = "firstTextBox";
            firstTextBox.Size = new Size(232, 28);
            firstTextBox.TabIndex = 50;
            firstTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(255, 128, 0);
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(263, 111);
            label1.Name = "label1";
            label1.Size = new Size(267, 29);
            label1.TabIndex = 55;
            label1.Text = "(Integers only please)";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // secondTextBox
            // 
            secondTextBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            secondTextBox.Location = new Point(284, 211);
            secondTextBox.Name = "secondTextBox";
            secondTextBox.Size = new Size(232, 28);
            secondTextBox.TabIndex = 51;
            secondTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // Add_Two_Numbers
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(secondTextBox);
            Controls.Add(label1);
            Controls.Add(addButton);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(labelone);
            Controls.Add(firstTextBox);
            Name = "Add_Two_Numbers";
            Text = "Add_Two_Numbers";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button addButton;
        private Button clearbutton;
        private Button exitbutton;
        private Label labelone;
        private TextBox firstTextBox;
        private Label label1;
        private TextBox secondTextBox;
    }
}