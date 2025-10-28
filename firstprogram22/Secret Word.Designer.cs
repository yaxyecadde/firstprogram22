namespace firstprogram22
{
    partial class Secret_Word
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
            clearbutton = new Button();
            exitbutton = new Button();
            inputTextBox = new TextBox();
            labelone = new Label();
            SuspendLayout();
            // 
            // checkButton
            // 
            checkButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            checkButton.Location = new Point(106, 289);
            checkButton.Name = "checkButton";
            checkButton.Size = new Size(171, 65);
            checkButton.TabIndex = 49;
            checkButton.Text = "Check the Word";
            checkButton.UseVisualStyleBackColor = true;
            checkButton.Click += checkButton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(314, 289);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(161, 65);
            clearbutton.TabIndex = 48;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(507, 289);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(163, 65);
            exitbutton.TabIndex = 47;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // inputTextBox
            // 
            inputTextBox.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            inputTextBox.Location = new Point(295, 150);
            inputTextBox.Name = "inputTextBox";
            inputTextBox.Size = new Size(232, 28);
            inputTextBox.TabIndex = 45;
            inputTextBox.TextAlign = HorizontalAlignment.Center;
            inputTextBox.TextChanged += inputTextBox_TextChanged;
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(255, 128, 0);
            labelone.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(275, 59);
            labelone.Name = "labelone";
            labelone.Size = new Size(277, 29);
            labelone.TabIndex = 50;
            labelone.Text = "Enter the Secret Word.";
            labelone.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Secret_Word
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(labelone);
            Controls.Add(checkButton);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(inputTextBox);
            Name = "Secret_Word";
            Text = "Secret_Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button checkButton;
        private Button clearbutton;
        private Button exitbutton;
        private TextBox inputTextBox;
        private Label labelone;
    }
}