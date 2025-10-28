namespace firstprogram22
{
    partial class ListBox_examples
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
            listBox1 = new ListBox();
            labeldogs = new Label();
            label1 = new Label();
            listBox2 = new ListBox();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 29;
            listBox1.Items.AddRange(new object[] { "Poodle", "Great Dane", "Gemen Shepherd", "Terier" });
            listBox1.Location = new Point(29, 64);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(411, 120);
            listBox1.TabIndex = 0;
            // 
            // labeldogs
            // 
            labeldogs.AutoSize = true;
            labeldogs.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeldogs.Location = new Point(29, 25);
            labeldogs.Name = "labeldogs";
            labeldogs.Size = new Size(67, 26);
            labeldogs.TabIndex = 1;
            labeldogs.Text = "Dogs";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(29, 264);
            label1.Name = "label1";
            label1.Size = new Size(67, 26);
            label1.TabIndex = 2;
            label1.Text = "Dogs";
            // 
            // listBox2
            // 
            listBox2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 29;
            listBox2.Items.AddRange(new object[] { "Siamese", "Persian", "Bobtail", "Bumese", "Persian" });
            listBox2.Location = new Point(29, 316);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(411, 120);
            listBox2.TabIndex = 3;
            // 
            // ListBox_examples
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(484, 510);
            Controls.Add(listBox2);
            Controls.Add(label1);
            Controls.Add(labeldogs);
            Controls.Add(listBox1);
            Name = "ListBox_examples";
            Text = "ListBox_examples";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Label labeldogs;
        private Label label1;
        private ListBox listBox2;
    }
}