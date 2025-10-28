namespace firstprogram22
{
    partial class cardidentifier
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
            cardidentifierlabel = new Label();
            cardonepictureBox = new PictureBox();
            cardtwopictureBox = new PictureBox();
            cardthreepictureBox = new PictureBox();
            cardfourpictureBox = new PictureBox();
            cardfivepictureBox = new PictureBox();
            identifiercardlabel = new Label();
            Exitbutton = new Button();
            ((System.ComponentModel.ISupportInitialize)cardonepictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardtwopictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardthreepictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardfourpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardfivepictureBox).BeginInit();
            SuspendLayout();
            // 
            // cardidentifierlabel
            // 
            cardidentifierlabel.AutoSize = true;
            cardidentifierlabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cardidentifierlabel.Location = new Point(302, 9);
            cardidentifierlabel.Name = "cardidentifierlabel";
            cardidentifierlabel.Size = new Size(487, 40);
            cardidentifierlabel.TabIndex = 0;
            cardidentifierlabel.Text = "Click a card to see lts name";
            // 
            // cardonepictureBox
            // 
            cardonepictureBox.Image = Properties.Resources.face;
            cardonepictureBox.Location = new Point(53, 76);
            cardonepictureBox.Name = "cardonepictureBox";
            cardonepictureBox.Size = new Size(135, 258);
            cardonepictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardonepictureBox.TabIndex = 1;
            cardonepictureBox.TabStop = false;
            cardonepictureBox.Click += cardonepictureBox_Click;
            // 
            // cardtwopictureBox
            // 
            cardtwopictureBox.Image = Properties.Resources._2;
            cardtwopictureBox.Location = new Point(255, 76);
            cardtwopictureBox.Name = "cardtwopictureBox";
            cardtwopictureBox.Size = new Size(135, 258);
            cardtwopictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardtwopictureBox.TabIndex = 2;
            cardtwopictureBox.TabStop = false;
            cardtwopictureBox.Click += cardtwopictureBox_Click;
            // 
            // cardthreepictureBox
            // 
            cardthreepictureBox.Image = Properties.Resources.card;
            cardthreepictureBox.Location = new Point(461, 76);
            cardthreepictureBox.Name = "cardthreepictureBox";
            cardthreepictureBox.Size = new Size(135, 258);
            cardthreepictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardthreepictureBox.TabIndex = 3;
            cardthreepictureBox.TabStop = false;
            cardthreepictureBox.Click += cardthreepictureBox_Click;
            // 
            // cardfourpictureBox
            // 
            cardfourpictureBox.Image = Properties.Resources.WhatsApp_Image_2025_10_04_at_07_22_40_13217e86;
            cardfourpictureBox.Location = new Point(654, 76);
            cardfourpictureBox.Name = "cardfourpictureBox";
            cardfourpictureBox.Size = new Size(135, 258);
            cardfourpictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardfourpictureBox.TabIndex = 4;
            cardfourpictureBox.TabStop = false;
            cardfourpictureBox.Click += cardfourpictureBox_Click;
            // 
            // cardfivepictureBox
            // 
            cardfivepictureBox.Image = Properties.Resources.q1;
            cardfivepictureBox.Location = new Point(851, 76);
            cardfivepictureBox.Name = "cardfivepictureBox";
            cardfivepictureBox.Size = new Size(135, 258);
            cardfivepictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardfivepictureBox.TabIndex = 5;
            cardfivepictureBox.TabStop = false;
            cardfivepictureBox.Click += cardfivepictureBox_Click;
            // 
            // identifiercardlabel
            // 
            identifiercardlabel.BorderStyle = BorderStyle.FixedSingle;
            identifiercardlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            identifiercardlabel.Location = new Point(242, 362);
            identifiercardlabel.Name = "identifiercardlabel";
            identifiercardlabel.Size = new Size(561, 49);
            identifiercardlabel.TabIndex = 6;
            identifiercardlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Exitbutton
            // 
            Exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exitbutton.Location = new Point(450, 429);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(136, 38);
            Exitbutton.TabIndex = 7;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = true;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // cardidentifier
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(1085, 488);
            Controls.Add(Exitbutton);
            Controls.Add(identifiercardlabel);
            Controls.Add(cardfivepictureBox);
            Controls.Add(cardfourpictureBox);
            Controls.Add(cardthreepictureBox);
            Controls.Add(cardtwopictureBox);
            Controls.Add(cardonepictureBox);
            Controls.Add(cardidentifierlabel);
            Name = "cardidentifier";
            Text = "cardidentifier";
            ((System.ComponentModel.ISupportInitialize)cardonepictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardtwopictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardthreepictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardfourpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardfivepictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label cardidentifierlabel;
        private PictureBox cardonepictureBox;
        private PictureBox cardtwopictureBox;
        private PictureBox cardthreepictureBox;
        private PictureBox cardfourpictureBox;
        private PictureBox cardfivepictureBox;
        private Label identifiercardlabel;
        private Button Exitbutton;
    }
}