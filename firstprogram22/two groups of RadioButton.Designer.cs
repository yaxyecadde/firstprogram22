namespace firstprogram22
{
    partial class two_groups_of_RadioButton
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
            panel1 = new Panel();
            rdoBreakfast = new RadioButton();
            rdoDinner = new RadioButton();
            rdoLunch = new RadioButton();
            okbutton = new Button();
            groupBox1 = new System.Windows.Forms.GroupBox();
            rdoCoffee = new RadioButton();
            rdoSoftdrink = new RadioButton();
            rdoTea = new RadioButton();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.AllowDrop = true;
            panel1.BackColor = Color.FromArgb(255, 192, 128);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(rdoBreakfast);
            panel1.Controls.Add(rdoDinner);
            panel1.Controls.Add(rdoLunch);
            panel1.Location = new Point(388, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(379, 297);
            panel1.TabIndex = 80;
            // 
            // rdoBreakfast
            // 
            rdoBreakfast.AutoSize = true;
            rdoBreakfast.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoBreakfast.Location = new Point(129, 62);
            rdoBreakfast.Name = "rdoBreakfast";
            rdoBreakfast.Size = new Size(128, 29);
            rdoBreakfast.TabIndex = 0;
            rdoBreakfast.TabStop = true;
            rdoBreakfast.Text = "Breakfast";
            rdoBreakfast.TextAlign = ContentAlignment.MiddleCenter;
            rdoBreakfast.UseVisualStyleBackColor = true;
            // 
            // rdoDinner
            // 
            rdoDinner.AutoSize = true;
            rdoDinner.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoDinner.Location = new Point(129, 174);
            rdoDinner.Name = "rdoDinner";
            rdoDinner.Size = new Size(100, 29);
            rdoDinner.TabIndex = 2;
            rdoDinner.TabStop = true;
            rdoDinner.Text = "Dinner";
            rdoDinner.TextAlign = ContentAlignment.MiddleCenter;
            rdoDinner.UseVisualStyleBackColor = true;
            // 
            // rdoLunch
            // 
            rdoLunch.AutoSize = true;
            rdoLunch.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoLunch.Location = new Point(129, 115);
            rdoLunch.Name = "rdoLunch";
            rdoLunch.Size = new Size(96, 29);
            rdoLunch.TabIndex = 1;
            rdoLunch.TabStop = true;
            rdoLunch.Text = "Lunch";
            rdoLunch.TextAlign = ContentAlignment.MiddleCenter;
            rdoLunch.UseVisualStyleBackColor = true;
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(268, 344);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(205, 63);
            okbutton.TabIndex = 78;
            okbutton.Text = "OK";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.FromArgb(255, 192, 128);
            groupBox1.Controls.Add(rdoCoffee);
            groupBox1.Controls.Add(rdoSoftdrink);
            groupBox1.Controls.Add(rdoTea);
            groupBox1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(362, 297);
            groupBox1.TabIndex = 81;
            groupBox1.TabStop = false;
            groupBox1.Text = "Drinks";
            // 
            // rdoCoffee
            // 
            rdoCoffee.AutoSize = true;
            rdoCoffee.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoCoffee.Location = new Point(115, 78);
            rdoCoffee.Name = "rdoCoffee";
            rdoCoffee.Size = new Size(101, 29);
            rdoCoffee.TabIndex = 3;
            rdoCoffee.TabStop = true;
            rdoCoffee.Text = "Coffee";
            rdoCoffee.TextAlign = ContentAlignment.MiddleCenter;
            rdoCoffee.UseVisualStyleBackColor = true;
            // 
            // rdoSoftdrink
            // 
            rdoSoftdrink.AutoSize = true;
            rdoSoftdrink.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoSoftdrink.Location = new Point(115, 190);
            rdoSoftdrink.Name = "rdoSoftdrink";
            rdoSoftdrink.Size = new Size(132, 29);
            rdoSoftdrink.TabIndex = 5;
            rdoSoftdrink.TabStop = true;
            rdoSoftdrink.Text = "Soft Drink";
            rdoSoftdrink.TextAlign = ContentAlignment.MiddleCenter;
            rdoSoftdrink.UseVisualStyleBackColor = true;
            // 
            // rdoTea
            // 
            rdoTea.AutoSize = true;
            rdoTea.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoTea.Location = new Point(115, 131);
            rdoTea.Name = "rdoTea";
            rdoTea.Size = new Size(75, 29);
            rdoTea.TabIndex = 4;
            rdoTea.TabStop = true;
            rdoTea.Text = "Tea";
            rdoTea.TextAlign = ContentAlignment.MiddleCenter;
            rdoTea.UseVisualStyleBackColor = true;
            // 
            // two_groups_of_RadioButton
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(793, 450);
            Controls.Add(okbutton);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "two_groups_of_RadioButton";
            Text = "two_groups_of_RadioButton";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button okbutton;
        private RadioButton rdoBreakfast;
        private RadioButton rdoDinner;
        private RadioButton rdoLunch;
        private System.Windows.Forms.GroupBox groupBox1;
        private RadioButton rdoCoffee;
        private RadioButton rdoSoftdrink;
        private RadioButton rdoTea;
    }
}