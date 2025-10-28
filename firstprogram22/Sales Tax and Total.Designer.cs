namespace firstprogram22
{
    partial class Sales_Tax_and_Total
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
            lblTotalTax = new Label();
            lblCountyTax = new Label();
            lblStateTax = new Label();
            txtAmount = new TextBox();
            lblAmount = new Label();
            exitbutton = new Button();
            clearbutton = new Button();
            btnCalculate = new Button();
            lblGrandTotal = new Label();
            SuspendLayout();
            // 
            // lblTotalTax
            // 
            lblTotalTax.AutoSize = true;
            lblTotalTax.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalTax.Location = new Point(229, 239);
            lblTotalTax.Name = "lblTotalTax";
            lblTotalTax.Size = new Size(188, 29);
            lblTotalTax.TabIndex = 18;
            lblTotalTax.Text = "Total Sales Text";
            // 
            // lblCountyTax
            // 
            lblCountyTax.AutoSize = true;
            lblCountyTax.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblCountyTax.Location = new Point(210, 193);
            lblCountyTax.Name = "lblCountyTax";
            lblCountyTax.Size = new Size(207, 29);
            lblCountyTax.TabIndex = 17;
            lblCountyTax.Text = "County Sales Text";
            // 
            // lblStateTax
            // 
            lblStateTax.AutoSize = true;
            lblStateTax.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStateTax.Location = new Point(229, 150);
            lblStateTax.Name = "lblStateTax";
            lblStateTax.Size = new Size(188, 29);
            lblStateTax.TabIndex = 16;
            lblStateTax.Text = "State Sales Text";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(313, 93);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(318, 31);
            txtAmount.TabIndex = 15;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(76, 93);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(225, 25);
            lblAmount.TabIndex = 14;
            lblAmount.Text = "Enter Purchase Amount:";
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(543, 371);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(171, 48);
            exitbutton.TabIndex = 13;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(313, 371);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(171, 48);
            clearbutton.TabIndex = 12;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(76, 371);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(177, 48);
            btnCalculate.TabIndex = 11;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblGrandTotal
            // 
            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblGrandTotal.Location = new Point(195, 287);
            lblGrandTotal.Name = "lblGrandTotal";
            lblGrandTotal.Size = new Size(222, 29);
            lblGrandTotal.TabIndex = 22;
            lblGrandTotal.Text = "Total Sales Amount";
            // 
            // Sales_Tax_and_Total
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(lblGrandTotal);
            Controls.Add(lblTotalTax);
            Controls.Add(lblCountyTax);
            Controls.Add(lblStateTax);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Name = "Sales_Tax_and_Total";
            Text = "Sales_Tax_and_Total";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblTotalTax;
        private Label lblCountyTax;
        private Label lblStateTax;
        private TextBox txtAmount;
        private Label lblAmount;
        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private Label lblGrandTotal;
    }
}