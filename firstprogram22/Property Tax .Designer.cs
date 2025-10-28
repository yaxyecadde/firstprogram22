namespace firstprogram22
{
    partial class Property_Tax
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
            exitbutton = new Button();
            clearbutton = new Button();
            btnCalculate = new Button();
            txtPropertyValue = new TextBox();
            lblValue = new Label();
            txtTax = new TextBox();
            lblTax = new Label();
            SuspendLayout();
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(569, 153);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(171, 48);
            exitbutton.TabIndex = 42;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(341, 153);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(171, 48);
            clearbutton.TabIndex = 41;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(106, 153);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(177, 48);
            btnCalculate.TabIndex = 40;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtPropertyValue
            // 
            txtPropertyValue.Location = new Point(368, 61);
            txtPropertyValue.Name = "txtPropertyValue";
            txtPropertyValue.Size = new Size(324, 31);
            txtPropertyValue.TabIndex = 39;
            // 
            // lblValue
            // 
            lblValue.AutoSize = true;
            lblValue.BackColor = Color.FromArgb(255, 255, 128);
            lblValue.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValue.Location = new Point(66, 65);
            lblValue.Name = "lblValue";
            lblValue.Size = new Size(264, 23);
            lblValue.TabIndex = 38;
            lblValue.Text = "Enter Property Value ($)";
            lblValue.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtTax
            // 
            txtTax.BackColor = Color.White;
            txtTax.Location = new Point(368, 239);
            txtTax.Name = "txtTax";
            txtTax.Size = new Size(324, 31);
            txtTax.TabIndex = 44;
            // 
            // lblTax
            // 
            lblTax.AutoSize = true;
            lblTax.BackColor = Color.Cyan;
            lblTax.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTax.Location = new Point(144, 243);
            lblTax.Name = "lblTax";
            lblTax.Size = new Size(186, 23);
            lblTax.TabIndex = 43;
            lblTax.Text = "Property Tax ($):";
            // 
            // Property_Tax
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 385);
            Controls.Add(txtTax);
            Controls.Add(lblTax);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Controls.Add(txtPropertyValue);
            Controls.Add(lblValue);
            Name = "Property_Tax";
            Text = "Property_Tax";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private TextBox txtPropertyValue;
        private Label lblValue;
        private TextBox txtTax;
        private Label lblTax;
    }
}