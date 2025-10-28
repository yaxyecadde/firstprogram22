namespace firstprogram22
{
    partial class wage_calculater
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
            calculotebutton = new Button();
            hourtytextBox = new TextBox();
            numberhourstextBox = new TextBox();
            label1 = new Label();
            labelone = new Label();
            SuspendLayout();
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(380, 291);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(112, 65);
            clearbutton.TabIndex = 19;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(555, 291);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(112, 65);
            exitbutton.TabIndex = 18;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // calculotebutton
            // 
            calculotebutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculotebutton.Location = new Point(207, 291);
            calculotebutton.Name = "calculotebutton";
            calculotebutton.Size = new Size(112, 65);
            calculotebutton.TabIndex = 17;
            calculotebutton.Text = "Calculate Cross Pay";
            calculotebutton.UseVisualStyleBackColor = true;
            calculotebutton.Click += calculotebutton_Click;
            // 
            // hourtytextBox
            // 
            hourtytextBox.Location = new Point(424, 205);
            hourtytextBox.Name = "hourtytextBox";
            hourtytextBox.Size = new Size(243, 31);
            hourtytextBox.TabIndex = 16;
            // 
            // numberhourstextBox
            // 
            numberhourstextBox.Location = new Point(424, 125);
            numberhourstextBox.Name = "numberhourstextBox";
            numberhourstextBox.Size = new Size(243, 31);
            numberhourstextBox.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.FromArgb(128, 255, 128);
            label1.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(194, 209);
            label1.Name = "label1";
            label1.Size = new Size(172, 23);
            label1.TabIndex = 14;
            label1.Text = "Houty Pay Rate";
            // 
            // labelone
            // 
            labelone.AutoSize = true;
            labelone.BackColor = Color.FromArgb(128, 255, 128);
            labelone.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelone.Location = new Point(122, 129);
            labelone.Name = "labelone";
            labelone.Size = new Size(272, 23);
            labelone.TabIndex = 13;
            labelone.Text = "Number of Hours Worked";
            // 
            // wage_calculater
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 456);
            Controls.Add(clearbutton);
            Controls.Add(exitbutton);
            Controls.Add(calculotebutton);
            Controls.Add(hourtytextBox);
            Controls.Add(numberhourstextBox);
            Controls.Add(label1);
            Controls.Add(labelone);
            Name = "wage_calculater";
            Text = "wage_calculater";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button clearbutton;
        private Button exitbutton;
        private Button calculotebutton;
        private TextBox hourtytextBox;
        private TextBox numberhourstextBox;
        private Label label1;
        private Label labelone;
    }
}