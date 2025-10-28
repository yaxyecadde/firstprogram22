namespace firstprogram22
{
    partial class RadioButton_Example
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
            okbutton = new Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            footballRadioButton = new RadioButton();
            baseballRadioButton = new RadioButton();
            basketballRadioButton = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(261, 353);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(205, 63);
            okbutton.TabIndex = 82;
            okbutton.Text = "OK";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 128);
            groupBox1.Controls.Add(footballRadioButton);
            groupBox1.Controls.Add(baseballRadioButton);
            groupBox1.Controls.Add(basketballRadioButton);
            groupBox1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(117, 28);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(470, 297);
            groupBox1.TabIndex = 83;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select your favorite sport";
            // 
            // footballRadioButton
            // 
            footballRadioButton.AutoSize = true;
            footballRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            footballRadioButton.Location = new Point(155, 79);
            footballRadioButton.Name = "footballRadioButton";
            footballRadioButton.Size = new Size(114, 29);
            footballRadioButton.TabIndex = 3;
            footballRadioButton.TabStop = true;
            footballRadioButton.Text = "Football";
            footballRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            footballRadioButton.UseVisualStyleBackColor = true;
            // 
            // baseballRadioButton
            // 
            baseballRadioButton.AutoSize = true;
            baseballRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            baseballRadioButton.Location = new Point(155, 191);
            baseballRadioButton.Name = "baseballRadioButton";
            baseballRadioButton.Size = new Size(120, 29);
            baseballRadioButton.TabIndex = 5;
            baseballRadioButton.TabStop = true;
            baseballRadioButton.Text = "Baseball";
            baseballRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            baseballRadioButton.UseVisualStyleBackColor = true;
            // 
            // basketballRadioButton
            // 
            basketballRadioButton.AutoSize = true;
            basketballRadioButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            basketballRadioButton.Location = new Point(155, 132);
            basketballRadioButton.Name = "basketballRadioButton";
            basketballRadioButton.Size = new Size(137, 29);
            basketballRadioButton.TabIndex = 4;
            basketballRadioButton.TabStop = true;
            basketballRadioButton.Text = "Basketball";
            basketballRadioButton.TextAlign = ContentAlignment.MiddleCenter;
            basketballRadioButton.UseVisualStyleBackColor = true;
            // 
            // RadioButton_Example
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(okbutton);
            Controls.Add(groupBox1);
            Name = "RadioButton_Example";
            Text = "RadioButton_Example";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button okbutton;
        private System.Windows.Forms.GroupBox groupBox1;
        private RadioButton footballRadioButton;
        private RadioButton baseballRadioButton;
        private RadioButton basketballRadioButton;
    }
}