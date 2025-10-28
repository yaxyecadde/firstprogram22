namespace firstprogram22
{
    partial class full_name_displayed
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
            fullnamelabel = new Label();
            label2 = new Label();
            exitbutton1 = new Button();
            shownamebutton = new Button();
            lastnametextBox = new TextBox();
            firstnametextBox = new TextBox();
            label1 = new Label();
            firstnamelabel = new Label();
            clearbutton = new Button();
            SuspendLayout();
            // 
            // fullnamelabel
            // 
            fullnamelabel.BackColor = Color.White;
            fullnamelabel.BorderStyle = BorderStyle.FixedSingle;
            fullnamelabel.Location = new Point(368, 218);
            fullnamelabel.Name = "fullnamelabel";
            fullnamelabel.Size = new Size(334, 38);
            fullnamelabel.TabIndex = 52;
            fullnamelabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(99, 220);
            label2.Name = "label2";
            label2.Size = new Size(224, 25);
            label2.TabIndex = 51;
            label2.Text = "This is your full name:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(558, 287);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 50);
            exitbutton1.TabIndex = 50;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // shownamebutton
            // 
            shownamebutton.BackColor = Color.Lime;
            shownamebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            shownamebutton.ForeColor = Color.Black;
            shownamebutton.Location = new Point(99, 287);
            shownamebutton.Margin = new Padding(3, 4, 3, 4);
            shownamebutton.Name = "shownamebutton";
            shownamebutton.Size = new Size(144, 50);
            shownamebutton.TabIndex = 49;
            shownamebutton.Text = "Show Name";
            shownamebutton.UseVisualStyleBackColor = false;
            shownamebutton.Click += shownamebutton_Click;
            // 
            // lastnametextBox
            // 
            lastnametextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lastnametextBox.Location = new Point(368, 149);
            lastnametextBox.Margin = new Padding(3, 4, 3, 4);
            lastnametextBox.Name = "lastnametextBox";
            lastnametextBox.Size = new Size(334, 30);
            lastnametextBox.TabIndex = 48;
            // 
            // firstnametextBox
            // 
            firstnametextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstnametextBox.Location = new Point(368, 76);
            firstnametextBox.Margin = new Padding(3, 4, 3, 4);
            firstnametextBox.Name = "firstnametextBox";
            firstnametextBox.Size = new Size(334, 30);
            firstnametextBox.TabIndex = 47;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(98, 157);
            label1.Name = "label1";
            label1.Size = new Size(210, 25);
            label1.TabIndex = 46;
            label1.Text = "Enter your last name";
            // 
            // firstnamelabel
            // 
            firstnamelabel.AutoSize = true;
            firstnamelabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            firstnamelabel.Location = new Point(98, 81);
            firstnamelabel.Name = "firstnamelabel";
            firstnamelabel.Size = new Size(211, 25);
            firstnamelabel.TabIndex = 45;
            firstnamelabel.Text = "Enter your first name";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(192, 0, 0);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(314, 287);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 50);
            clearbutton.TabIndex = 53;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // full_name_displayed
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 412);
            Controls.Add(clearbutton);
            Controls.Add(fullnamelabel);
            Controls.Add(label2);
            Controls.Add(exitbutton1);
            Controls.Add(shownamebutton);
            Controls.Add(lastnametextBox);
            Controls.Add(firstnametextBox);
            Controls.Add(label1);
            Controls.Add(firstnamelabel);
            Name = "full_name_displayed";
            Text = "full_name_displayed";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label fullnamelabel;
        private Label label2;
        private Button exitbutton1;
        private Button shownamebutton;
        private TextBox lastnametextBox;
        private TextBox firstnametextBox;
        private Label label1;
        private Label firstnamelabel;
        private Button clearbutton;
    }
}