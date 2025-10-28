namespace firstprogram22
{
    partial class Calorie_Counter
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
            picBanana = new PictureBox();
            picOrange = new PictureBox();
            picApple = new PictureBox();
            picPear = new PictureBox();
            labelbanana = new Label();
            labelapple = new Label();
            labelorange = new Label();
            labelpear = new Label();
            totalClorieas = new Label();
            lblTotal = new Label();
            btnResit = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)picBanana).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picOrange).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picApple).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picPear).BeginInit();
            SuspendLayout();
            // 
            // picBanana
            // 
            picBanana.BorderStyle = BorderStyle.FixedSingle;
            picBanana.Image = Properties.Resources.banana;
            picBanana.Location = new Point(76, 32);
            picBanana.Name = "picBanana";
            picBanana.Size = new Size(150, 152);
            picBanana.SizeMode = PictureBoxSizeMode.StretchImage;
            picBanana.TabIndex = 0;
            picBanana.TabStop = false;
            picBanana.Click += picBanana_Click;
            // 
            // picOrange
            // 
            picOrange.BorderStyle = BorderStyle.FixedSingle;
            picOrange.Image = Properties.Resources.lemon;
            picOrange.Location = new Point(76, 239);
            picOrange.Name = "picOrange";
            picOrange.Size = new Size(150, 152);
            picOrange.SizeMode = PictureBoxSizeMode.StretchImage;
            picOrange.TabIndex = 1;
            picOrange.TabStop = false;
            picOrange.Click += picOrange_Click;
            // 
            // picApple
            // 
            picApple.BorderStyle = BorderStyle.FixedSingle;
            picApple.Image = Properties.Resources.apple;
            picApple.Location = new Point(246, 32);
            picApple.Name = "picApple";
            picApple.Size = new Size(150, 152);
            picApple.SizeMode = PictureBoxSizeMode.StretchImage;
            picApple.TabIndex = 2;
            picApple.TabStop = false;
            picApple.Click += picApple_Click;
            // 
            // picPear
            // 
            picPear.BorderStyle = BorderStyle.FixedSingle;
            picPear.Image = Properties.Resources.papay;
            picPear.Location = new Point(246, 239);
            picPear.Name = "picPear";
            picPear.Size = new Size(150, 152);
            picPear.SizeMode = PictureBoxSizeMode.StretchImage;
            picPear.TabIndex = 3;
            picPear.TabStop = false;
            picPear.Click += picPear_Click;
            // 
            // labelbanana
            // 
            labelbanana.AutoSize = true;
            labelbanana.BackColor = Color.Black;
            labelbanana.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelbanana.ForeColor = SystemColors.ButtonHighlight;
            labelbanana.Location = new Point(93, 196);
            labelbanana.Name = "labelbanana";
            labelbanana.Size = new Size(113, 23);
            labelbanana.TabIndex = 4;
            labelbanana.Text = "115 Clories";
            // 
            // labelapple
            // 
            labelapple.AutoSize = true;
            labelapple.BackColor = Color.Black;
            labelapple.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelapple.ForeColor = SystemColors.ButtonHighlight;
            labelapple.Location = new Point(263, 196);
            labelapple.Name = "labelapple";
            labelapple.Size = new Size(102, 23);
            labelapple.TabIndex = 5;
            labelapple.Text = "80 Clories";
            // 
            // labelorange
            // 
            labelorange.AutoSize = true;
            labelorange.BackColor = Color.Black;
            labelorange.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelorange.ForeColor = SystemColors.ButtonHighlight;
            labelorange.Location = new Point(93, 406);
            labelorange.Name = "labelorange";
            labelorange.Size = new Size(102, 23);
            labelorange.TabIndex = 6;
            labelorange.Text = "80 Clories";
            // 
            // labelpear
            // 
            labelpear.AutoSize = true;
            labelpear.BackColor = Color.Black;
            labelpear.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelpear.ForeColor = SystemColors.ButtonHighlight;
            labelpear.Location = new Point(263, 406);
            labelpear.Name = "labelpear";
            labelpear.Size = new Size(102, 23);
            labelpear.TabIndex = 7;
            labelpear.Text = "80 Clories";
            // 
            // totalClorieas
            // 
            totalClorieas.BackColor = Color.Black;
            totalClorieas.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totalClorieas.ForeColor = Color.White;
            totalClorieas.Location = new Point(453, 32);
            totalClorieas.Name = "totalClorieas";
            totalClorieas.Size = new Size(166, 49);
            totalClorieas.TabIndex = 8;
            totalClorieas.Text = "Total Calories";
            totalClorieas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTotal
            // 
            lblTotal.BackColor = Color.White;
            lblTotal.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.Black;
            lblTotal.Location = new Point(453, 111);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(166, 42);
            lblTotal.TabIndex = 9;
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnResit
            // 
            btnResit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnResit.Location = new Point(464, 305);
            btnResit.Name = "btnResit";
            btnResit.Size = new Size(122, 34);
            btnResit.TabIndex = 10;
            btnResit.Text = "Reset";
            btnResit.UseVisualStyleBackColor = true;
            btnResit.Click += btnResit_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(464, 357);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(122, 34);
            btnExit.TabIndex = 11;
            btnExit.Text = "&Exite";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Calorie_Counter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(687, 450);
            Controls.Add(btnExit);
            Controls.Add(btnResit);
            Controls.Add(lblTotal);
            Controls.Add(totalClorieas);
            Controls.Add(labelpear);
            Controls.Add(labelorange);
            Controls.Add(labelapple);
            Controls.Add(labelbanana);
            Controls.Add(picPear);
            Controls.Add(picApple);
            Controls.Add(picOrange);
            Controls.Add(picBanana);
            Name = "Calorie_Counter";
            Text = "Calorie_Counter";
            ((System.ComponentModel.ISupportInitialize)picBanana).EndInit();
            ((System.ComponentModel.ISupportInitialize)picOrange).EndInit();
            ((System.ComponentModel.ISupportInitialize)picApple).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPear).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBanana;
        private PictureBox picOrange;
        private PictureBox picApple;
        private PictureBox picPear;
        private Label labelbanana;
        private Label labelapple;
        private Label labelorange;
        private Label labelpear;
        private Label totalClorieas;
        private Label lblTotal;
        private Button btnResit;
        private Button btnExit;
    }
}