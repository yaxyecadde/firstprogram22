namespace firstprogram22
{
    partial class Paint_Job_Estimator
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
            txtTotalCost = new TextBox();
            txtLaborCost = new TextBox();
            txtPaintCost = new TextBox();
            txtHours = new TextBox();
            txtGallons = new TextBox();
            txtPricePerGallon = new TextBox();
            txtWallSpace = new TextBox();
            lblTotal = new Label();
            lblLabor = new Label();
            lblPaintCost = new Label();
            lblHours = new Label();
            lblGallons = new Label();
            lblPrice = new Label();
            lblWall = new Label();
            SuspendLayout();
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(615, 135);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(171, 48);
            exitbutton.TabIndex = 37;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(387, 135);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(171, 48);
            clearbutton.TabIndex = 36;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCalculate.Location = new Point(152, 135);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(177, 48);
            btnCalculate.TabIndex = 35;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // txtTotalCost
            // 
            txtTotalCost.BackColor = Color.White;
            txtTotalCost.Location = new Point(418, 404);
            txtTotalCost.Name = "txtTotalCost";
            txtTotalCost.Size = new Size(324, 32);
            txtTotalCost.TabIndex = 33;
            // 
            // txtLaborCost
            // 
            txtLaborCost.BackColor = Color.White;
            txtLaborCost.Location = new Point(418, 345);
            txtLaborCost.Name = "txtLaborCost";
            txtLaborCost.Size = new Size(324, 32);
            txtLaborCost.TabIndex = 32;
            // 
            // txtPaintCost
            // 
            txtPaintCost.BackColor = Color.White;
            txtPaintCost.Location = new Point(418, 307);
            txtPaintCost.Name = "txtPaintCost";
            txtPaintCost.Size = new Size(324, 32);
            txtPaintCost.TabIndex = 31;
            // 
            // txtHours
            // 
            txtHours.BackColor = Color.White;
            txtHours.Location = new Point(414, 264);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(324, 32);
            txtHours.TabIndex = 30;
            // 
            // txtGallons
            // 
            txtGallons.BackColor = Color.White;
            txtGallons.Location = new Point(414, 217);
            txtGallons.Name = "txtGallons";
            txtGallons.Size = new Size(324, 32);
            txtGallons.TabIndex = 29;
            // 
            // txtPricePerGallon
            // 
            txtPricePerGallon.Location = new Point(414, 63);
            txtPricePerGallon.Name = "txtPricePerGallon";
            txtPricePerGallon.Size = new Size(324, 32);
            txtPricePerGallon.TabIndex = 28;
            // 
            // txtWallSpace
            // 
            txtWallSpace.Location = new Point(414, 16);
            txtWallSpace.Name = "txtWallSpace";
            txtWallSpace.Size = new Size(324, 32);
            txtWallSpace.TabIndex = 27;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.BackColor = Color.Cyan;
            lblTotal.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.Location = new Point(272, 413);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(122, 23);
            lblTotal.TabIndex = 25;
            lblTotal.Text = "Total Cost:";
            // 
            // lblLabor
            // 
            lblLabor.AutoSize = true;
            lblLabor.BackColor = Color.Cyan;
            lblLabor.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLabor.Location = new Point(230, 354);
            lblLabor.Name = "lblLabor";
            lblLabor.Size = new Size(166, 23);
            lblLabor.TabIndex = 24;
            lblLabor.Text = "Labor Charges:";
            // 
            // lblPaintCost
            // 
            lblPaintCost.AutoSize = true;
            lblPaintCost.BackColor = Color.Cyan;
            lblPaintCost.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPaintCost.Location = new Point(272, 316);
            lblPaintCost.Name = "lblPaintCost";
            lblPaintCost.Size = new Size(124, 23);
            lblPaintCost.TabIndex = 23;
            lblPaintCost.Text = "Paint Cost:";
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.BackColor = Color.Cyan;
            lblHours.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHours.Location = new Point(225, 273);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(171, 23);
            lblHours.TabIndex = 22;
            lblHours.Text = "Hours of Labor:";
            // 
            // lblGallons
            // 
            lblGallons.AutoSize = true;
            lblGallons.BackColor = Color.Cyan;
            lblGallons.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblGallons.Location = new Point(204, 226);
            lblGallons.Name = "lblGallons";
            lblGallons.Size = new Size(192, 23);
            lblGallons.TabIndex = 21;
            lblGallons.Text = "Gallons Required:";
            lblGallons.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.BackColor = Color.FromArgb(255, 255, 128);
            lblPrice.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrice.Location = new Point(111, 72);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(285, 23);
            lblPrice.TabIndex = 20;
            lblPrice.Text = "Enter Price Per Gallon ($):";
            lblPrice.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWall
            // 
            lblWall.AutoSize = true;
            lblWall.BackColor = Color.FromArgb(255, 255, 128);
            lblWall.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWall.Location = new Point(132, 25);
            lblWall.Name = "lblWall";
            lblWall.Size = new Size(264, 23);
            lblWall.TabIndex = 19;
            lblWall.Text = "Enter Wall Space (sq ft):";
            lblWall.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Paint_Job_Estimator
            // 
            AutoScaleDimensions = new SizeF(12F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(960, 549);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotalCost);
            Controls.Add(txtLaborCost);
            Controls.Add(txtPaintCost);
            Controls.Add(txtHours);
            Controls.Add(txtGallons);
            Controls.Add(txtPricePerGallon);
            Controls.Add(txtWallSpace);
            Controls.Add(lblTotal);
            Controls.Add(lblLabor);
            Controls.Add(lblPaintCost);
            Controls.Add(lblHours);
            Controls.Add(lblGallons);
            Controls.Add(lblPrice);
            Controls.Add(lblWall);
            Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Paint_Job_Estimator";
            Text = "Paint_Job_Estimator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbutton;
        private Button clearbutton;
        private Button btnCalculate;
        private TextBox txtTotalCost;
        private TextBox txtLaborCost;
        private TextBox txtPaintCost;
        private TextBox txtHours;
        private TextBox txtGallons;
        private TextBox txtPricePerGallon;
        private TextBox txtWallSpace;
        private Label lblTotal;
        private Label lblLabor;
        private Label lblPaintCost;
        private Label lblHours;
        private Label lblGallons;
        private Label lblPrice;
        private Label lblWall;
    }
}