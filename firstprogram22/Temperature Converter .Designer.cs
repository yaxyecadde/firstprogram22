namespace firstprogram22
{
    partial class Temperature_Converter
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
            lblEnter = new Label();
            txtTemp = new TextBox();
            btnToFahrenheit = new Button();
            btnToCelsius = new Button();
            lblResult = new Label();
            SuspendLayout();
            // 
            // lblEnter
            // 
            lblEnter.AutoSize = true;
            lblEnter.Font = new Font("Century", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnter.Location = new Point(249, 58);
            lblEnter.Name = "lblEnter";
            lblEnter.Size = new Size(236, 27);
            lblEnter.TabIndex = 0;
            lblEnter.Text = "Enter Temperature:";
            // 
            // txtTemp
            // 
            txtTemp.Location = new Point(179, 122);
            txtTemp.Name = "txtTemp";
            txtTemp.Size = new Size(376, 31);
            txtTemp.TabIndex = 1;
            // 
            // btnToFahrenheit
            // 
            btnToFahrenheit.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToFahrenheit.Location = new Point(81, 206);
            btnToFahrenheit.Name = "btnToFahrenheit";
            btnToFahrenheit.Size = new Size(234, 42);
            btnToFahrenheit.TabIndex = 2;
            btnToFahrenheit.Text = "Convert to Fahrenheit";
            btnToFahrenheit.UseVisualStyleBackColor = true;
            btnToFahrenheit.Click += btnToFahrenheit_Click;
            // 
            // btnToCelsius
            // 
            btnToCelsius.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnToCelsius.Location = new Point(401, 206);
            btnToCelsius.Name = "btnToCelsius";
            btnToCelsius.Size = new Size(255, 42);
            btnToCelsius.TabIndex = 3;
            btnToCelsius.Text = "Convert to Celsius";
            btnToCelsius.UseVisualStyleBackColor = true;
            btnToCelsius.Click += btnToCelsius_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(255, 192, 128);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(214, 306);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(294, 68);
            lblResult.TabIndex = 4;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Temperature_Converter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(btnToCelsius);
            Controls.Add(btnToFahrenheit);
            Controls.Add(txtTemp);
            Controls.Add(lblEnter);
            Name = "Temperature_Converter";
            Text = "Temperature_Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEnter;
        private TextBox txtTemp;
        private Button btnToFahrenheit;
        private Button btnToCelsius;
        private Label lblResult;
    }
}