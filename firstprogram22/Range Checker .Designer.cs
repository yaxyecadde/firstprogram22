namespace firstprogram22
{
    partial class Range_Checker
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
            inputTextBox = new TextBox();
            labelone = new Label();
            checkButton = new Button();
            clearbutton = new Button();
            exitbutton = new Button();
            SuspendLayout();
            // 
            // inputTextBox
            // 
            inputTextBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inputTextBox.Location = new Point(249, 149);
            inputTextBox.Name = "inputTextBox";
            inputTextBox.Size = new Size(306, 28);
            inputTextBox.TabIndex = 37;
            inputTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(255, 128, 0);
            labelone.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(199, 64);
            labelone.Name = "labelone";
            labelone.Size = new Size(456, 25);
            labelone.TabIndex = 38;
            labelone.Text = "Enter an enteger in the range of 1 through 10 :";
            labelone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // checkButton
            // 
            checkButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkButton.Location = new Point(104, 297);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(173, 65);
            checkButton.TabIndex = 44;
            checkButton.Text = "Check Value";
            checkButton.UseVisualStyleBackColor = true;
            checkButton.Click += checkButton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(314, 297);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(161, 65);
            clearbutton.TabIndex = 43;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(507, 297);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(163, 65);
            exitbutton.TabIndex = 42;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // Range_Checker
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(checkButton);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(labelone);
            Controls.Add(inputTextBox);
            Name = "Range_Checker";
            Text = "Range_Checker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox inputTextBox;
        private Label labelone;
        private Button checkButton;
        private Button clearbutton;
        private Button exitbutton;
    }
}