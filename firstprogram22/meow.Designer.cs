namespace firstprogram22
{
    partial class meow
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
            meowlabel = new Label();
            CatPictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)CatPictureBox).BeginInit();
            SuspendLayout();
            // 
            // meowlabel
            // 
            meowlabel.AutoSize = true;
            meowlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            meowlabel.Location = new Point(294, 56);
            meowlabel.Name = "meowlabel";
            meowlabel.Size = new Size(143, 25);
            meowlabel.TabIndex = 0;
            meowlabel.Text = "Click the Cat!";
            // 
            // CatPictureBox
            // 
            CatPictureBox.Image = Properties.Resources.meow;
            CatPictureBox.Location = new Point(243, 110);
            CatPictureBox.Name = "CatPictureBox";
            CatPictureBox.Size = new Size(250, 206);
            CatPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            CatPictureBox.TabIndex = 1;
            CatPictureBox.TabStop = false;
            CatPictureBox.Click += CatPictureBox_Click;
            // 
            // meow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(825, 380);
            Controls.Add(CatPictureBox);
            Controls.Add(meowlabel);
            Name = "meow";
            Text = "meow";
            ((System.ComponentModel.ISupportInitialize)CatPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label meowlabel;
        private PictureBox CatPictureBox;
    }
}