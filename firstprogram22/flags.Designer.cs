namespace firstprogram22
{
    partial class flags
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
            instructionlabel = new Label();
            finlandpictureBox = new PictureBox();
            francepictureBox = new PictureBox();
            germanypicturBox = new PictureBox();
            countrylabel = new Label();
            ((System.ComponentModel.ISupportInitialize)finlandpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)francepictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)germanypicturBox).BeginInit();
            SuspendLayout();
            // 
            // instructionlabel
            // 
            instructionlabel.AutoSize = true;
            instructionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            instructionlabel.Location = new Point(180, 40);
            instructionlabel.Name = "instructionlabel";
            instructionlabel.Size = new Size(416, 25);
            instructionlabel.TabIndex = 0;
            instructionlabel.Text = "Click a flag to see the name of the country";
            instructionlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // finlandpictureBox
            // 
            finlandpictureBox.BorderStyle = BorderStyle.FixedSingle;
            finlandpictureBox.Image = Properties.Resources.finland;
            finlandpictureBox.Location = new Point(25, 123);
            finlandpictureBox.Name = "finlandpictureBox";
            finlandpictureBox.Size = new Size(220, 129);
            finlandpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            finlandpictureBox.TabIndex = 1;
            finlandpictureBox.TabStop = false;
            finlandpictureBox.Click += finlandpictureBox_Click;
            // 
            // francepictureBox
            // 
            francepictureBox.BorderStyle = BorderStyle.FixedSingle;
            francepictureBox.Image = Properties.Resources.france;
            francepictureBox.Location = new Point(273, 123);
            francepictureBox.Name = "francepictureBox";
            francepictureBox.Size = new Size(232, 129);
            francepictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            francepictureBox.TabIndex = 2;
            francepictureBox.TabStop = false;
            francepictureBox.Click += francepictureBox_Click;
            // 
            // germanypicturBox
            // 
            germanypicturBox.BorderStyle = BorderStyle.FixedSingle;
            germanypicturBox.Image = Properties.Resources.germany;
            germanypicturBox.Location = new Point(529, 123);
            germanypicturBox.Name = "germanypicturBox";
            germanypicturBox.Size = new Size(217, 129);
            germanypicturBox.SizeMode = PictureBoxSizeMode.StretchImage;
            germanypicturBox.TabIndex = 3;
            germanypicturBox.TabStop = false;
            germanypicturBox.Click += germanypicturBox_Click;
            // 
            // countrylabel
            // 
            countrylabel.BorderStyle = BorderStyle.FixedSingle;
            countrylabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            countrylabel.Location = new Point(128, 289);
            countrylabel.Name = "countrylabel";
            countrylabel.Size = new Size(524, 38);
            countrylabel.TabIndex = 4;
            countrylabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flags
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(789, 369);
            Controls.Add(countrylabel);
            Controls.Add(germanypicturBox);
            Controls.Add(francepictureBox);
            Controls.Add(finlandpictureBox);
            Controls.Add(instructionlabel);
            Name = "flags";
            Text = "flags";
            ((System.ComponentModel.ISupportInitialize)finlandpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)francepictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)germanypicturBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label instructionlabel;
        private PictureBox finlandpictureBox;
        private PictureBox francepictureBox;
        private PictureBox germanypicturBox;
        private Label countrylabel;
    }
}