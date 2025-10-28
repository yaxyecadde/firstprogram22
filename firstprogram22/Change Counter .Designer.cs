namespace firstprogram22
{
    partial class Change_Counter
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
            fiveCentsPictureBox = new PictureBox();
            tenCentsPictureBox = new PictureBox();
            twentyFiveCentsPictureBox = new PictureBox();
            fiftyCentsPictureBox = new PictureBox();
            instructionLabel = new Label();
            exitbutton = new Button();
            outputDescriptionLabel = new Label();
            totallabel = new Label();
            ((System.ComponentModel.ISupportInitialize)fiveCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tenCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)twentyFiveCentsPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fiftyCentsPictureBox).BeginInit();
            SuspendLayout();
            // 
            // fiveCentsPictureBox
            // 
            fiveCentsPictureBox.Image = Properties.Resources._5cents;
            fiveCentsPictureBox.Location = new Point(99, 75);
            fiveCentsPictureBox.Name = "fiveCentsPictureBox";
            fiveCentsPictureBox.Size = new Size(150, 144);
            fiveCentsPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            fiveCentsPictureBox.TabIndex = 0;
            fiveCentsPictureBox.TabStop = false;
            fiveCentsPictureBox.Click += fiveCentsPictureBox_Click;
            // 
            // tenCentsPictureBox
            // 
            tenCentsPictureBox.Image = Properties.Resources._10cents;
            tenCentsPictureBox.Location = new Point(292, 75);
            tenCentsPictureBox.Name = "tenCentsPictureBox";
            tenCentsPictureBox.Size = new Size(150, 144);
            tenCentsPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            tenCentsPictureBox.TabIndex = 1;
            tenCentsPictureBox.TabStop = false;
            tenCentsPictureBox.Click += tenCentsPictureBox_Click;
            // 
            // twentyFiveCentsPictureBox
            // 
            twentyFiveCentsPictureBox.Image = Properties.Resources._25cents;
            twentyFiveCentsPictureBox.Location = new Point(99, 254);
            twentyFiveCentsPictureBox.Name = "twentyFiveCentsPictureBox";
            twentyFiveCentsPictureBox.Size = new Size(150, 144);
            twentyFiveCentsPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            twentyFiveCentsPictureBox.TabIndex = 2;
            twentyFiveCentsPictureBox.TabStop = false;
            twentyFiveCentsPictureBox.Click += twentyFiveCentsPictureBox_Click;
            // 
            // fiftyCentsPictureBox
            // 
            fiftyCentsPictureBox.Image = Properties.Resources._50cents;
            fiftyCentsPictureBox.Location = new Point(292, 254);
            fiftyCentsPictureBox.Name = "fiftyCentsPictureBox";
            fiftyCentsPictureBox.Size = new Size(150, 144);
            fiftyCentsPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            fiftyCentsPictureBox.TabIndex = 3;
            fiftyCentsPictureBox.TabStop = false;
            fiftyCentsPictureBox.Click += fiftyCentsPictureBox_Click;
            // 
            // instructionLabel
            // 
            instructionLabel.AutoSize = true;
            instructionLabel.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            instructionLabel.Location = new Point(360, 22);
            instructionLabel.Name = "instructionLabel";
            instructionLabel.Size = new Size(165, 23);
            instructionLabel.TabIndex = 4;
            instructionLabel.Text = "Click the Coins";
            // 
            // exitbutton
            // 
            exitbutton.Location = new Point(311, 413);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(112, 34);
            exitbutton.TabIndex = 5;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionLabel.Location = new Point(502, 162);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(61, 25);
            outputDescriptionLabel.TabIndex = 6;
            outputDescriptionLabel.Text = "Total";
            // 
            // totallabel
            // 
            totallabel.BorderStyle = BorderStyle.FixedSingle;
            totallabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            totallabel.Location = new Point(484, 224);
            totallabel.Name = "totallabel";
            totallabel.Size = new Size(111, 37);
            totallabel.TabIndex = 7;
            totallabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Change_Counter
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(658, 459);
            Controls.Add(totallabel);
            Controls.Add(outputDescriptionLabel);
            Controls.Add(exitbutton);
            Controls.Add(instructionLabel);
            Controls.Add(fiftyCentsPictureBox);
            Controls.Add(twentyFiveCentsPictureBox);
            Controls.Add(tenCentsPictureBox);
            Controls.Add(fiveCentsPictureBox);
            Name = "Change_Counter";
            Text = "Change_Counter";
            ((System.ComponentModel.ISupportInitialize)fiveCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)tenCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)twentyFiveCentsPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)fiftyCentsPictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox fiveCentsPictureBox;
        private PictureBox tenCentsPictureBox;
        private PictureBox twentyFiveCentsPictureBox;
        private PictureBox fiftyCentsPictureBox;
        private Label instructionLabel;
        private Button exitbutton;
        private Label outputDescriptionLabel;
        private Label totallabel;
    }
}