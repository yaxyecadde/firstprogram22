namespace firstprogram22
{
    partial class Body_Mass_Index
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
            lblResult = new Label();
            lblHeight = new Label();
            txtWeight = new TextBox();
            lblWeight = new Label();
            exitbutton = new Button();
            clearbutton = new Button();
            btnCalculate = new Button();
            txtHeight = new TextBox();
            SuspendLayout();
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.White;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(247, 207);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(304, 50);
            lblResult.TabIndex = 31;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHeight
            // 
            lblHeight.AutoSize = true;
            lblHeight.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeight.Location = new Point(180, 119);
            lblHeight.Name = "lblHeight";
            lblHeight.Size = new Size(138, 25);
            lblHeight.TabIndex = 28;
            lblHeight.Text = "Enter Height:";
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(381, 62);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(318, 31);
            txtWeight.TabIndex = 27;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWeight.Location = new Point(180, 62);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(150, 25);
            lblWeight.TabIndex = 26;
            lblWeight.Text = "Enter Weight :";
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(548, 340);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(171, 48);
            exitbutton.TabIndex = 25;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(318, 340);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(171, 48);
            clearbutton.TabIndex = 24;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(81, 340);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(177, 48);
            btnCalculate.TabIndex = 23;
            btnCalculate.Text = "Calculate BMI";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtHeight
            // 
            txtHeight.Location = new Point(381, 119);
            txtHeight.Name = "txtHeight";
            txtHeight.Size = new Size(318, 31);
            txtHeight.TabIndex = 32;
            // 
            // Body_Mass_Index
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(txtHeight);
            Controls.Add(lblResult);
            Controls.Add(lblHeight);
            Controls.Add(txtWeight);
            Controls.Add(lblWeight);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Name = "Body_Mass_Index";
            Text = "Body_Mass_Index";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblResult;
        private Label lblHeight;
        private TextBox txtWeight;
        private Label lblWeight;
        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private TextBox txtHeight;
    }
}