namespace firstprogram22
{
    partial class Radio_Buttons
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
            rdoCoffee = new RadioButton();
            rdoTea = new RadioButton();
            rdoSoftDrink = new RadioButton();
            okbutton = new Button();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // rdoCoffee
            // 
            rdoCoffee.AutoSize = true;
            rdoCoffee.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoCoffee.Location = new Point(285, 58);
            rdoCoffee.Name = "rdoCoffee";
            rdoCoffee.Size = new Size(101, 29);
            rdoCoffee.TabIndex = 0;
            rdoCoffee.TabStop = true;
            rdoCoffee.Text = "Coffee";
            rdoCoffee.TextAlign = ContentAlignment.MiddleCenter;
            rdoCoffee.UseVisualStyleBackColor = true;
            // 
            // rdoTea
            // 
            rdoTea.AutoSize = true;
            rdoTea.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoTea.Location = new Point(285, 111);
            rdoTea.Name = "rdoTea";
            rdoTea.Size = new Size(75, 29);
            rdoTea.TabIndex = 1;
            rdoTea.TabStop = true;
            rdoTea.Text = "Tea";
            rdoTea.TextAlign = ContentAlignment.MiddleCenter;
            rdoTea.UseVisualStyleBackColor = true;
            // 
            // rdoSoftDrink
            // 
            rdoSoftDrink.AutoSize = true;
            rdoSoftDrink.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rdoSoftDrink.Location = new Point(285, 170);
            rdoSoftDrink.Name = "rdoSoftDrink";
            rdoSoftDrink.Size = new Size(132, 29);
            rdoSoftDrink.TabIndex = 2;
            rdoSoftDrink.TabStop = true;
            rdoSoftDrink.Text = "Soft Drink";
            rdoSoftDrink.TextAlign = ContentAlignment.MiddleCenter;
            rdoSoftDrink.UseVisualStyleBackColor = true;
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(230, 266);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(205, 63);
            okbutton.TabIndex = 78;
            okbutton.Text = "OK";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 192, 128);
            panel1.Controls.Add(okbutton);
            panel1.Controls.Add(rdoCoffee);
            panel1.Controls.Add(rdoSoftDrink);
            panel1.Controls.Add(rdoTea);
            panel1.Location = new Point(31, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(744, 426);
            panel1.TabIndex = 79;
            // 
            // Radio_Buttons
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Radio_Buttons";
            Text = "Radio_Buttons";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private RadioButton rdoCoffee;
        private RadioButton rdoTea;
        private RadioButton rdoSoftDrink;
        private Button okbutton;
        private Panel panel1;
    }
}