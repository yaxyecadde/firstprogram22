namespace firstprogram22
{
    partial class Software_Sales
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
            calculatebutton = new Button();
            totalLabel = new Label();
            exitbutton1 = new Button();
            qtyTextBox = new TextBox();
            discountLabel = new Label();
            qtyLabel = new Label();
            clearbutton = new Button();
            labeldiscount = new Label();
            labeltotal = new Label();
            SuspendLayout();
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(162, 304);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 84;
            calculatebutton.Text = "Calculate";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // totalLabel
            // 
            totalLabel.AutoSize = true;
            totalLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totalLabel.ForeColor = Color.Black;
            totalLabel.Location = new Point(183, 194);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(210, 25);
            totalLabel.TabIndex = 86;
            totalLabel.Text = "Total After Discount:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.Red;
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(594, 304);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 87;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // qtyTextBox
            // 
            qtyTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            qtyTextBox.Location = new Point(454, 63);
            qtyTextBox.Margin = new Padding(3, 4, 3, 4);
            qtyTextBox.Name = "qtyTextBox";
            qtyTextBox.Size = new Size(334, 30);
            qtyTextBox.TabIndex = 81;
            // 
            // discountLabel
            // 
            discountLabel.AutoSize = true;
            discountLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            discountLabel.ForeColor = Color.Black;
            discountLabel.Location = new Point(210, 129);
            discountLabel.Name = "discountLabel";
            discountLabel.Size = new Size(183, 25);
            discountLabel.TabIndex = 80;
            discountLabel.Text = "Discount Amount:";
            // 
            // qtyLabel
            // 
            qtyLabel.AutoSize = true;
            qtyLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            qtyLabel.ForeColor = Color.Black;
            qtyLabel.Location = new Point(174, 66);
            qtyLabel.Name = "qtyLabel";
            qtyLabel.Size = new Size(219, 25);
            qtyLabel.TabIndex = 79;
            qtyLabel.Text = "Number of Packages:";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(255, 128, 128);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(372, 304);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 85;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // labeldiscount
            // 
            labeldiscount.BackColor = Color.White;
            labeldiscount.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeldiscount.Location = new Point(454, 124);
            labeldiscount.Name = "labeldiscount";
            labeldiscount.Size = new Size(334, 38);
            labeldiscount.TabIndex = 89;
            labeldiscount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labeltotal
            // 
            labeltotal.BackColor = Color.White;
            labeltotal.Font = new Font("Times New Roman", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labeltotal.Location = new Point(454, 181);
            labeltotal.Name = "labeltotal";
            labeltotal.Size = new Size(334, 38);
            labeltotal.TabIndex = 90;
            labeltotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Software_Sales
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(816, 431);
            Controls.Add(labeltotal);
            Controls.Add(labeldiscount);
            Controls.Add(calculatebutton);
            Controls.Add(totalLabel);
            Controls.Add(exitbutton1);
            Controls.Add(qtyTextBox);
            Controls.Add(discountLabel);
            Controls.Add(qtyLabel);
            Controls.Add(clearbutton);
            Name = "Software_Sales";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculatebutton;
        private Label totalLabel;
        private Button exitbutton1;
        private TextBox qtyTextBox;
        private Label discountLabel;
        private Label qtyLabel;
        private Button clearbutton;
        private Label labeldiscount;
        private Label labeltotal;
    }
}