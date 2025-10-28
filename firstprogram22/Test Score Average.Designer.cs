namespace firstprogram22
{
    partial class Test_Score_Average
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
            groupBox1 = new System.Windows.Forms.GroupBox();
            lblAverage3 = new Label();
            lblAverage2 = new Label();
            exitbutton = new Button();
            clearbutton = new Button();
            btnCalculate = new Button();
            test3TextBox = new TextBox();
            test1TextBox = new TextBox();
            test2TextBox = new TextBox();
            lbltest3 = new Label();
            lbltest1 = new Label();
            lbltest2 = new Label();
            buttonback = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonback);
            groupBox1.Controls.Add(lblAverage3);
            groupBox1.Controls.Add(lblAverage2);
            groupBox1.Controls.Add(exitbutton);
            groupBox1.Controls.Add(clearbutton);
            groupBox1.Controls.Add(btnCalculate);
            groupBox1.Controls.Add(test3TextBox);
            groupBox1.Controls.Add(test1TextBox);
            groupBox1.Controls.Add(test2TextBox);
            groupBox1.Controls.Add(lbltest3);
            groupBox1.Controls.Add(lbltest1);
            groupBox1.Controls.Add(lbltest2);
            groupBox1.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(25, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(790, 444);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Enter Three Test Scores";
            // 
            // lblAverage3
            // 
            lblAverage3.BackColor = Color.FromArgb(255, 255, 192);
            lblAverage3.BorderStyle = BorderStyle.FixedSingle;
            lblAverage3.Location = new Point(357, 227);
            lblAverage3.Name = "lblAverage3";
            lblAverage3.Size = new Size(247, 38);
            lblAverage3.TabIndex = 35;
            lblAverage3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblAverage2
            // 
            lblAverage2.AutoSize = true;
            lblAverage2.BackColor = Color.Gray;
            lblAverage2.Location = new Point(223, 235);
            lblAverage2.Name = "lblAverage2";
            lblAverage2.Size = new Size(100, 23);
            lblAverage2.TabIndex = 34;
            lblAverage2.Text = "Average:";
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(459, 362);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(145, 48);
            exitbutton.TabIndex = 32;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(455, 296);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(149, 48);
            clearbutton.TabIndex = 31;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(170, 296);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(162, 114);
            btnCalculate.TabIndex = 30;
            btnCalculate.Text = "Calculate Average";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // test3TextBox
            // 
            test3TextBox.Location = new Point(357, 162);
            test3TextBox.Name = "test3TextBox";
            test3TextBox.Size = new Size(247, 32);
            test3TextBox.TabIndex = 29;
            // 
            // test1TextBox
            // 
            test1TextBox.Location = new Point(357, 40);
            test1TextBox.Name = "test1TextBox";
            test1TextBox.Size = new Size(247, 32);
            test1TextBox.TabIndex = 27;
            // 
            // test2TextBox
            // 
            test2TextBox.Location = new Point(357, 106);
            test2TextBox.Name = "test2TextBox";
            test2TextBox.Size = new Size(247, 32);
            test2TextBox.TabIndex = 28;
            // 
            // lbltest3
            // 
            lbltest3.AutoSize = true;
            lbltest3.BackColor = Color.Gray;
            lbltest3.Location = new Point(168, 167);
            lbltest3.Name = "lbltest3";
            lbltest3.Size = new Size(155, 23);
            lbltest3.TabIndex = 26;
            lbltest3.Text = "Test Score #3:";
            // 
            // lbltest1
            // 
            lbltest1.AutoSize = true;
            lbltest1.BackColor = Color.Gray;
            lbltest1.Location = new Point(170, 46);
            lbltest1.Name = "lbltest1";
            lbltest1.Size = new Size(155, 23);
            lbltest1.TabIndex = 25;
            lbltest1.Text = "Test Score #1:";
            // 
            // lbltest2
            // 
            lbltest2.AutoSize = true;
            lbltest2.BackColor = Color.Gray;
            lbltest2.Location = new Point(170, 112);
            lbltest2.Name = "lbltest2";
            lbltest2.Size = new Size(155, 23);
            lbltest2.TabIndex = 24;
            lbltest2.Text = "Test Score #2:";
            // 
            // buttonback
            // 
            buttonback.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonback.Location = new Point(622, 329);
            buttonback.Name = "buttonback";
            buttonback.Size = new Size(149, 48);
            buttonback.TabIndex = 37;
            buttonback.Text = "&Back";
            buttonback.UseVisualStyleBackColor = true;
            // 
            // Test_Score_Average
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(827, 480);
            Controls.Add(groupBox1);
            Name = "Test_Score_Average";
            Text = "Test_Score_Average";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private Label lblAverage2;
        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private TextBox test3TextBox;
        private TextBox test1TextBox;
        private TextBox test2TextBox;
        private Label lbltest3;
        private Label lbltest1;
        private Label lbltest2;
        private Label lblAverage3;
        private Button buttonback;
    }
}