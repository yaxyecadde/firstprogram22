namespace firstprogram22
{
    partial class Distance_Traveled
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
            lblSpeed = new Label();
            txtSpeed = new TextBox();
            btn5Hours = new Button();
            btn8Hours = new Button();
            btn12Hours = new Button();
            lblResult = new Label();
            distancetraveledlabel = new Label();
            Clearbutton = new Button();
            Exitbutton = new Button();
            SuspendLayout();
            // 
            // lblSpeed
            // 
            lblSpeed.AutoSize = true;
            lblSpeed.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSpeed.Location = new Point(90, 91);
            lblSpeed.Name = "lblSpeed";
            lblSpeed.Size = new Size(191, 23);
            lblSpeed.TabIndex = 0;
            lblSpeed.Text = "Enter Speed (mph):";
            // 
            // txtSpeed
            // 
            txtSpeed.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSpeed.Location = new Point(341, 82);
            txtSpeed.Name = "txtSpeed";
            txtSpeed.Size = new Size(326, 32);
            txtSpeed.TabIndex = 1;
            // 
            // btn5Hours
            // 
            btn5Hours.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn5Hours.Location = new Point(217, 135);
            btn5Hours.Name = "btn5Hours";
            btn5Hours.Size = new Size(278, 34);
            btn5Hours.TabIndex = 2;
            btn5Hours.Text = "Distance in 5 Hours";
            btn5Hours.UseVisualStyleBackColor = true;
            btn5Hours.Click += btn5Hours_Click;
            // 
            // btn8Hours
            // 
            btn8Hours.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn8Hours.Location = new Point(217, 189);
            btn8Hours.Name = "btn8Hours";
            btn8Hours.Size = new Size(278, 34);
            btn8Hours.TabIndex = 3;
            btn8Hours.Text = "Distance in 8 Hours";
            btn8Hours.UseVisualStyleBackColor = true;
            btn8Hours.Click += btn8Hours_Click;
            // 
            // btn12Hours
            // 
            btn12Hours.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn12Hours.Location = new Point(217, 249);
            btn12Hours.Name = "btn12Hours";
            btn12Hours.Size = new Size(278, 34);
            btn12Hours.TabIndex = 4;
            btn12Hours.Text = "Distance in 12 Hours";
            btn12Hours.UseVisualStyleBackColor = true;
            btn12Hours.Click += btn12Hours_Click;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(255, 192, 128);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Century", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(217, 307);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(278, 54);
            lblResult.TabIndex = 5;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // distancetraveledlabel
            // 
            distancetraveledlabel.AutoSize = true;
            distancetraveledlabel.BackColor = Color.FromArgb(255, 192, 128);
            distancetraveledlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            distancetraveledlabel.Location = new Point(259, 19);
            distancetraveledlabel.Name = "distancetraveledlabel";
            distancetraveledlabel.Size = new Size(187, 25);
            distancetraveledlabel.TabIndex = 6;
            distancetraveledlabel.Text = "Distance Traveled";
            distancetraveledlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Clearbutton
            // 
            Clearbutton.Location = new Point(169, 378);
            Clearbutton.Name = "Clearbutton";
            Clearbutton.Size = new Size(112, 34);
            Clearbutton.TabIndex = 7;
            Clearbutton.Text = "&Clear";
            Clearbutton.UseVisualStyleBackColor = true;
            Clearbutton.Click += Clearbutton_Click;
            // 
            // Exitbutton
            // 
            Exitbutton.Location = new Point(404, 378);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(112, 34);
            Exitbutton.TabIndex = 8;
            Exitbutton.Text = "&Exit";
            Exitbutton.UseVisualStyleBackColor = true;
            // 
            // Distance_Traveled
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 434);
            Controls.Add(Exitbutton);
            Controls.Add(Clearbutton);
            Controls.Add(distancetraveledlabel);
            Controls.Add(lblResult);
            Controls.Add(btn12Hours);
            Controls.Add(btn8Hours);
            Controls.Add(btn5Hours);
            Controls.Add(txtSpeed);
            Controls.Add(lblSpeed);
            Name = "Distance_Traveled";
            Text = "Distance_Traveled";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSpeed;
        private TextBox txtSpeed;
        private Button btn5Hours;
        private Button btn8Hours;
        private Button btn12Hours;
        private Label lblResult;
        private Label distancetraveledlabel;
        private Button Clearbutton;
        private Button Exitbutton;
    }
}