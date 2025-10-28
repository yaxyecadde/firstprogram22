namespace firstprogram22
{
    partial class GroupBox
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
            telephonetextBox = new TextBox();
            firstnametextBox = new TextBox();
            lastnametextBox = new TextBox();
            label1 = new Label();
            firstnamelabel = new Label();
            lastnamelabel = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 128);
            groupBox1.Controls.Add(telephonetextBox);
            groupBox1.Controls.Add(firstnametextBox);
            groupBox1.Controls.Add(lastnametextBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(firstnamelabel);
            groupBox1.Controls.Add(lastnamelabel);
            groupBox1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(39, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(714, 392);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Personal Data";
            // 
            // telephonetextBox
            // 
            telephonetextBox.Location = new Point(293, 228);
            telephonetextBox.Name = "telephonetextBox";
            telephonetextBox.Size = new Size(247, 30);
            telephonetextBox.TabIndex = 5;
            telephonetextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // firstnametextBox
            // 
            firstnametextBox.Location = new Point(293, 97);
            firstnametextBox.Name = "firstnametextBox";
            firstnametextBox.Size = new Size(247, 30);
            firstnametextBox.TabIndex = 3;
            firstnametextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // lastnametextBox
            // 
            lastnametextBox.Location = new Point(293, 162);
            lastnametextBox.Name = "lastnametextBox";
            lastnametextBox.Size = new Size(247, 30);
            lastnametextBox.TabIndex = 4;
            lastnametextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Gray;
            label1.Location = new Point(104, 233);
            label1.Name = "label1";
            label1.Size = new Size(112, 25);
            label1.TabIndex = 2;
            label1.Text = "Telephone:";
            // 
            // firstnamelabel
            // 
            firstnamelabel.AutoSize = true;
            firstnamelabel.BackColor = Color.Gray;
            firstnamelabel.Location = new Point(104, 100);
            firstnamelabel.Name = "firstnamelabel";
            firstnamelabel.Size = new Size(112, 25);
            firstnamelabel.TabIndex = 1;
            firstnamelabel.Text = "First Name:";
            // 
            // lastnamelabel
            // 
            lastnamelabel.AutoSize = true;
            lastnamelabel.BackColor = Color.Gray;
            lastnamelabel.Location = new Point(104, 167);
            lastnamelabel.Name = "lastnamelabel";
            lastnamelabel.Size = new Size(112, 25);
            lastnamelabel.TabIndex = 0;
            lastnamelabel.Text = "Last Name:";
            // 
            // GroupBox
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "GroupBox";
            Text = "GroupBox";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private Label firstnamelabel;
        private Label lastnamelabel;
        private TextBox telephonetextBox;
        private TextBox firstnametextBox;
        private TextBox lastnametextBox;
        private Label label1;
    }
}