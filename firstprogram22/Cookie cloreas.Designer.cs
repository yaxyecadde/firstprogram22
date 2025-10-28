namespace firstprogram22
{
    partial class Cookie_cloreas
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
            lblResult = new Label();
            txtCookies = new TextBox();
            lblPrompt = new Label();
            SuspendLayout();
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(501, 334);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(159, 48);
            exitbutton.TabIndex = 34;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(141, 334);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(147, 48);
            clearbutton.TabIndex = 33;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(257, 150);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(266, 48);
            btnCalculate.TabIndex = 32;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(255, 224, 192);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(140, 226);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(520, 53);
            lblResult.TabIndex = 31;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // txtCookies
            // 
            txtCookies.Location = new Point(423, 66);
            txtCookies.Name = "txtCookies";
            txtCookies.Size = new Size(289, 31);
            txtCookies.TabIndex = 30;
            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.BackColor = Color.FromArgb(255, 224, 192);
            lblPrompt.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPrompt.Location = new Point(93, 66);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(314, 26);
            lblPrompt.TabIndex = 29;
            lblPrompt.Text = "Enter number of cookies eaten:";
            // 
            // Cookie_cloreas
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Controls.Add(lblResult);
            Controls.Add(txtCookies);
            Controls.Add(lblPrompt);
            Name = "Cookie_cloreas";
            Text = "Cookie_cloreas";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private Label lblResult;
        private TextBox txtCookies;
        private Label lblPrompt;
    }
}