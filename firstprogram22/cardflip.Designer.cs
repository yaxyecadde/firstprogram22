namespace firstprogram22
{
    partial class cardflip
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
            cardbackpicturebox = new PictureBox();
            cardfacepicturebox = new PictureBox();
            showbuckbutton = new Button();
            showfacebutton = new Button();
            ((System.ComponentModel.ISupportInitialize)cardbackpicturebox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cardfacepicturebox).BeginInit();
            SuspendLayout();
            // 
            // cardbackpicturebox
            // 
            cardbackpicturebox.Image = Properties.Resources.download;
            cardbackpicturebox.Location = new Point(143, 30);
            cardbackpicturebox.Name = "cardbackpicturebox";
            cardbackpicturebox.Size = new Size(148, 217);
            cardbackpicturebox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardbackpicturebox.TabIndex = 0;
            cardbackpicturebox.TabStop = false;
            cardbackpicturebox.Visible = false;
            cardbackpicturebox.Click += cardbackpicturebox_Click;
            // 
            // cardfacepicturebox
            // 
            cardfacepicturebox.Image = Properties.Resources.q;
            cardfacepicturebox.Location = new Point(387, 30);
            cardfacepicturebox.Name = "cardfacepicturebox";
            cardfacepicturebox.Size = new Size(148, 217);
            cardfacepicturebox.SizeMode = PictureBoxSizeMode.StretchImage;
            cardfacepicturebox.TabIndex = 1;
            cardfacepicturebox.TabStop = false;
            cardfacepicturebox.Visible = false;
            // 
            // showbuckbutton
            // 
            showbuckbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showbuckbutton.Location = new Point(143, 271);
            showbuckbutton.Name = "showbuckbutton";
            showbuckbutton.Size = new Size(148, 73);
            showbuckbutton.TabIndex = 2;
            showbuckbutton.Text = "Show the card back";
            showbuckbutton.UseVisualStyleBackColor = true;
            showbuckbutton.Click += showbuckbutton_Click;
            // 
            // showfacebutton
            // 
            showfacebutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showfacebutton.Location = new Point(387, 271);
            showfacebutton.Name = "showfacebutton";
            showfacebutton.Size = new Size(148, 73);
            showfacebutton.TabIndex = 3;
            showfacebutton.Text = "Show the card Face";
            showfacebutton.UseVisualStyleBackColor = true;
            showfacebutton.Click += showfacebutton_Click;
            // 
            // cardflip
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(738, 400);
            Controls.Add(showfacebutton);
            Controls.Add(showbuckbutton);
            Controls.Add(cardfacepicturebox);
            Controls.Add(cardbackpicturebox);
            Name = "cardflip";
            Text = "cardflip";
            ((System.ComponentModel.ISupportInitialize)cardbackpicturebox).EndInit();
            ((System.ComponentModel.ISupportInitialize)cardfacepicturebox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox cardbackpicturebox;
        private PictureBox cardfacepicturebox;
        private Button showbuckbutton;
        private Button showfacebutton;
    }
}