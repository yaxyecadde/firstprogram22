namespace firstprogram22
{
    partial class How_Much_Insurance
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
            lblReplacementCost = new Label();
            txtReplacementCost = new TextBox();
            lbllnsurance = new Label();
            exitbutton = new Button();
            clearbutton = new Button();
            btnCalculate = new Button();
            SuspendLayout();
            // 
            // lblReplacementCost
            // 
            lblReplacementCost.AutoSize = true;
            lblReplacementCost.BackColor = Color.FromArgb(255, 224, 192);
            lblReplacementCost.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReplacementCost.Location = new Point(149, 66);
            lblReplacementCost.Name = "lblReplacementCost";
            lblReplacementCost.Size = new Size(198, 26);
            lblReplacementCost.TabIndex = 0;
            lblReplacementCost.Text = "Replacement Cost:";
            // 
            // txtReplacementCost
            // 
            txtReplacementCost.Location = new Point(380, 64);
            txtReplacementCost.Name = "txtReplacementCost";
            txtReplacementCost.Size = new Size(289, 31);
            txtReplacementCost.TabIndex = 1;
            // 
            // lbllnsurance
            // 
            lbllnsurance.BackColor = Color.FromArgb(255, 224, 192);
            lbllnsurance.BorderStyle = BorderStyle.FixedSingle;
            lbllnsurance.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbllnsurance.Location = new Point(148, 221);
            lbllnsurance.Name = "lbllnsurance";
            lbllnsurance.Size = new Size(520, 53);
            lbllnsurance.TabIndex = 2;
            lbllnsurance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(509, 329);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(159, 48);
            exitbutton.TabIndex = 28;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(149, 329);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(147, 48);
            clearbutton.TabIndex = 27;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(265, 145);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(266, 48);
            btnCalculate.TabIndex = 26;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // How_Much_Insurance
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Controls.Add(lbllnsurance);
            Controls.Add(txtReplacementCost);
            Controls.Add(lblReplacementCost);
            Name = "How_Much_Insurance";
            Text = "How_Much_Insurance";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReplacementCost;
        private TextBox txtReplacementCost;
        private Label lbllnsurance;
        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
    }
}