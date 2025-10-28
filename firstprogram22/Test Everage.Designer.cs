namespace firstprogram22
{
    partial class Test_Everage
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
            test1TextBox = new TextBox();
            test1Promptlabel = new Label();
            calculatebutton = new Button();
            exitbutton1 = new Button();
            clearbutton = new Button();
            test2Promptlabel = new Label();
            test3Promptlabel = new Label();
            test2TextBox = new TextBox();
            test3TextBox = new TextBox();
            averaageLabel = new Label();
            outputDescriptionlabel = new Label();
            SuspendLayout();
            // 
            // test1TextBox
            // 
            test1TextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test1TextBox.Location = new Point(375, 52);
            test1TextBox.Margin = new Padding(3, 4, 3, 4);
            test1TextBox.Name = "test1TextBox";
            test1TextBox.Size = new Size(334, 30);
            test1TextBox.TabIndex = 67;
            // 
            // test1Promptlabel
            // 
            test1Promptlabel.AutoSize = true;
            test1Promptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test1Promptlabel.Location = new Point(180, 57);
            test1Promptlabel.Name = "test1Promptlabel";
            test1Promptlabel.Size = new Size(80, 25);
            test1Promptlabel.TabIndex = 66;
            test1Promptlabel.Text = "Test 1:";
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(116, 314);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 72;
            calculatebutton.Text = "Calculate Sale Price";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(548, 314);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 73;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(192, 0, 0);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(326, 314);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 74;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // test2Promptlabel
            // 
            test2Promptlabel.AutoSize = true;
            test2Promptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test2Promptlabel.Location = new Point(180, 111);
            test2Promptlabel.Name = "test2Promptlabel";
            test2Promptlabel.Size = new Size(80, 25);
            test2Promptlabel.TabIndex = 75;
            test2Promptlabel.Text = "Test 2:";
            // 
            // test3Promptlabel
            // 
            test3Promptlabel.AutoSize = true;
            test3Promptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test3Promptlabel.Location = new Point(180, 168);
            test3Promptlabel.Name = "test3Promptlabel";
            test3Promptlabel.Size = new Size(80, 25);
            test3Promptlabel.TabIndex = 76;
            test3Promptlabel.Text = "Test 3:";
            // 
            // test2TextBox
            // 
            test2TextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test2TextBox.Location = new Point(375, 106);
            test2TextBox.Margin = new Padding(3, 4, 3, 4);
            test2TextBox.Name = "test2TextBox";
            test2TextBox.Size = new Size(334, 30);
            test2TextBox.TabIndex = 77;
            // 
            // test3TextBox
            // 
            test3TextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            test3TextBox.Location = new Point(375, 163);
            test3TextBox.Margin = new Padding(3, 4, 3, 4);
            test3TextBox.Name = "test3TextBox";
            test3TextBox.Size = new Size(334, 30);
            test3TextBox.TabIndex = 78;
            // 
            // averaageLabel
            // 
            averaageLabel.BackColor = Color.White;
            averaageLabel.BorderStyle = BorderStyle.FixedSingle;
            averaageLabel.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            averaageLabel.Location = new Point(375, 221);
            averaageLabel.Name = "averaageLabel";
            averaageLabel.Size = new Size(334, 38);
            averaageLabel.TabIndex = 80;
            averaageLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outputDescriptionlabel
            // 
            outputDescriptionlabel.AutoSize = true;
            outputDescriptionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionlabel.Location = new Point(130, 227);
            outputDescriptionlabel.Name = "outputDescriptionlabel";
            outputDescriptionlabel.Size = new Size(212, 25);
            outputDescriptionlabel.TabIndex = 79;
            outputDescriptionlabel.Text = "Average Test Score:";
            // 
            // Test_Everage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 447);
            Controls.Add(averaageLabel);
            Controls.Add(outputDescriptionlabel);
            Controls.Add(test3TextBox);
            Controls.Add(test2TextBox);
            Controls.Add(test3Promptlabel);
            Controls.Add(test2Promptlabel);
            Controls.Add(calculatebutton);
            Controls.Add(exitbutton1);
            Controls.Add(clearbutton);
            Controls.Add(test1TextBox);
            Controls.Add(test1Promptlabel);
            Name = "Test_Everage";
            Text = "Test_Everage";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox test1TextBox;
        private Label test1Promptlabel;
        private Button calculatebutton;
        private Button exitbutton1;
        private Button clearbutton;
        private Label test2Promptlabel;
        private Label test3Promptlabel;
        private TextBox test2TextBox;
        private TextBox test3TextBox;
        private Label averaageLabel;
        private Label outputDescriptionlabel;
    }
}