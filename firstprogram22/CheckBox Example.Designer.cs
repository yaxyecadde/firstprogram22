namespace firstprogram22
{
    partial class CheckBox_Example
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
            pepperoniCheckBox = new RadioButton();
            anchoviesCheckBox = new RadioButton();
            cheeseCheckBox = new RadioButton();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(309, 356);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(205, 63);
            okbutton.TabIndex = 84;
            okbutton.Text = "OK";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 128);
            groupBox1.Controls.Add(pepperoniCheckBox);
            groupBox1.Controls.Add(anchoviesCheckBox);
            groupBox1.Controls.Add(cheeseCheckBox);
            groupBox1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(165, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(470, 297);
            groupBox1.TabIndex = 85;
            groupBox1.TabStop = false;
            groupBox1.Text = "Select your favorite sport";
            // 
            // pepperoniCheckBox
            // 
            pepperoniCheckBox.AutoSize = true;
            pepperoniCheckBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            pepperoniCheckBox.Location = new Point(155, 79);
            pepperoniCheckBox.Name = "pepperoniCheckBox";
            pepperoniCheckBox.Size = new Size(135, 29);
            pepperoniCheckBox.TabIndex = 3;
            pepperoniCheckBox.TabStop = true;
            pepperoniCheckBox.Text = "Pepperoni";
            pepperoniCheckBox.TextAlign = ContentAlignment.MiddleCenter;
            pepperoniCheckBox.UseVisualStyleBackColor = true;
            // 
            // anchoviesCheckBox
            // 
            anchoviesCheckBox.AutoSize = true;
            anchoviesCheckBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            anchoviesCheckBox.Location = new Point(155, 191);
            anchoviesCheckBox.Name = "anchoviesCheckBox";
            anchoviesCheckBox.Size = new Size(138, 29);
            anchoviesCheckBox.TabIndex = 5;
            anchoviesCheckBox.TabStop = true;
            anchoviesCheckBox.Text = "Anchovies";
            anchoviesCheckBox.TextAlign = ContentAlignment.MiddleCenter;
            anchoviesCheckBox.UseVisualStyleBackColor = true;
            // 
            // cheeseCheckBox
            // 
            cheeseCheckBox.AutoSize = true;
            cheeseCheckBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cheeseCheckBox.Location = new Point(155, 132);
            cheeseCheckBox.Name = "cheeseCheckBox";
            cheeseCheckBox.Size = new Size(112, 29);
            cheeseCheckBox.TabIndex = 4;
            cheeseCheckBox.TabStop = true;
            cheeseCheckBox.Text = "Cheese";
            cheeseCheckBox.TextAlign = ContentAlignment.MiddleCenter;
            cheeseCheckBox.UseVisualStyleBackColor = true;
            // 
            // CheckBox_Example
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(okbutton);
            Controls.Add(groupBox1);
            Name = "CheckBox_Example";
            Text = "CheckBox_Example";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button okbutton;
        private System.Windows.Forms.GroupBox groupBox1;
        private RadioButton pepperoniCheckBox;
        private RadioButton anchoviesCheckBox;
        private RadioButton cheeseCheckBox;
    }
}