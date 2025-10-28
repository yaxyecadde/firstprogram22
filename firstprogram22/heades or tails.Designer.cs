namespace firstprogram22
{
    partial class heades_or_tails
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
            Exitbutton = new Button();
            Tailsbutton = new Button();
            headpictureBox = new PictureBox();
            headsbutton = new Button();
            tailpictureBox = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)headpictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tailpictureBox).BeginInit();
            SuspendLayout();
            // 
            // Exitbutton
            // 
            Exitbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Exitbutton.Location = new Point(566, 286);
            Exitbutton.Name = "Exitbutton";
            Exitbutton.Size = new Size(161, 48);
            Exitbutton.TabIndex = 3;
            Exitbutton.Text = "Exit";
            Exitbutton.UseVisualStyleBackColor = true;
            Exitbutton.Click += Exitbutton_Click;
            // 
            // Tailsbutton
            // 
            Tailsbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Tailsbutton.Location = new Point(329, 286);
            Tailsbutton.Name = "Tailsbutton";
            Tailsbutton.Size = new Size(161, 48);
            Tailsbutton.TabIndex = 5;
            Tailsbutton.Text = "Show Tails";
            Tailsbutton.UseVisualStyleBackColor = true;
            Tailsbutton.Click += Tailsbutton_Click;
            // 
            // headpictureBox
            // 
            headpictureBox.Image = Properties.Resources.head;
            headpictureBox.Location = new Point(94, 57);
            headpictureBox.Name = "headpictureBox";
            headpictureBox.Size = new Size(184, 185);
            headpictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            headpictureBox.TabIndex = 6;
            headpictureBox.TabStop = false;
            headpictureBox.Visible = false;
            // 
            // headsbutton
            // 
            headsbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headsbutton.Location = new Point(94, 286);
            headsbutton.Name = "headsbutton";
            headsbutton.Size = new Size(161, 48);
            headsbutton.TabIndex = 7;
            headsbutton.Text = "Show Heads";
            headsbutton.UseVisualStyleBackColor = true;
            headsbutton.Click += headsbutton_Click;
            // 
            // tailpictureBox
            // 
            tailpictureBox.Image = Properties.Resources.tail;
            tailpictureBox.Location = new Point(329, 57);
            tailpictureBox.Name = "tailpictureBox";
            tailpictureBox.Size = new Size(184, 185);
            tailpictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            tailpictureBox.TabIndex = 8;
            tailpictureBox.TabStop = false;
            tailpictureBox.Visible = false;
            // 
            // heades_or_tails
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(831, 409);
            Controls.Add(tailpictureBox);
            Controls.Add(headsbutton);
            Controls.Add(headpictureBox);
            Controls.Add(Tailsbutton);
            Controls.Add(Exitbutton);
            Name = "heades_or_tails";
            Text = "heades_or_tails";
            ((System.ComponentModel.ISupportInitialize)headpictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)tailpictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button Exitbutton;
        private Button Tailsbutton;
        private PictureBox headpictureBox;
        private Button headsbutton;
        private PictureBox tailpictureBox;
    }
}