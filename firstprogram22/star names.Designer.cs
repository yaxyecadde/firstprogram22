namespace firstprogram22
{
    partial class star_names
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
            showbutton = new Button();
            hidebutton = new Button();
            exitbutton = new Button();
            pictureBox = new PictureBox();
            betelgeuselabel = new Label();
            alnilamlabel = new Label();
            meissalabel = new Label();
            alnitaklabel = new Label();
            mintakalabel = new Label();
            rigellabel = new Label();
            saiphlabel = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // showbutton
            // 
            showbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showbutton.Location = new Point(47, 388);
            showbutton.Name = "showbutton";
            showbutton.Size = new Size(165, 62);
            showbutton.TabIndex = 8;
            showbutton.Text = "Show Star Names";
            showbutton.UseVisualStyleBackColor = true;
            showbutton.Click += showbutton_Click;
            // 
            // hidebutton
            // 
            hidebutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            hidebutton.Location = new Point(238, 388);
            hidebutton.Name = "hidebutton";
            hidebutton.Size = new Size(161, 62);
            hidebutton.TabIndex = 9;
            hidebutton.Text = "Hide Star Names ";
            hidebutton.UseVisualStyleBackColor = true;
            hidebutton.Click += hidebutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(430, 388);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(153, 62);
            exitbutton.TabIndex = 10;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // pictureBox
            // 
            pictureBox.Image = Properties.Resources.st;
            pictureBox.Location = new Point(59, 31);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(509, 332);
            pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox.TabIndex = 11;
            pictureBox.TabStop = false;
            // 
            // betelgeuselabel
            // 
            betelgeuselabel.AutoSize = true;
            betelgeuselabel.BackColor = Color.FromArgb(224, 224, 224);
            betelgeuselabel.Location = new Point(177, 48);
            betelgeuselabel.Name = "betelgeuselabel";
            betelgeuselabel.Size = new Size(97, 25);
            betelgeuselabel.TabIndex = 12;
            betelgeuselabel.Text = "Betelgeuse";
            betelgeuselabel.Visible = false;
            // 
            // alnilamlabel
            // 
            alnilamlabel.AutoSize = true;
            alnilamlabel.BackColor = Color.FromArgb(224, 224, 224);
            alnilamlabel.Location = new Point(238, 213);
            alnilamlabel.Name = "alnilamlabel";
            alnilamlabel.Size = new Size(71, 25);
            alnilamlabel.TabIndex = 13;
            alnilamlabel.Text = "Alnilam";
            alnilamlabel.Visible = false;
            // 
            // meissalabel
            // 
            meissalabel.AutoSize = true;
            meissalabel.BackColor = Color.FromArgb(224, 224, 224);
            meissalabel.Location = new Point(371, 48);
            meissalabel.Name = "meissalabel";
            meissalabel.Size = new Size(66, 25);
            meissalabel.TabIndex = 14;
            meissalabel.Text = "Meissa";
            meissalabel.Visible = false;
            // 
            // alnitaklabel
            // 
            alnitaklabel.AutoSize = true;
            alnitaklabel.BackColor = Color.FromArgb(224, 224, 224);
            alnitaklabel.Location = new Point(127, 182);
            alnitaklabel.Name = "alnitaklabel";
            alnitaklabel.Size = new Size(66, 25);
            alnitaklabel.TabIndex = 15;
            alnitaklabel.Text = "Alnitak";
            alnitaklabel.Visible = false;
            // 
            // mintakalabel
            // 
            mintakalabel.AutoSize = true;
            mintakalabel.BackColor = Color.FromArgb(224, 224, 224);
            mintakalabel.Location = new Point(359, 163);
            mintakalabel.Name = "mintakalabel";
            mintakalabel.Size = new Size(75, 25);
            mintakalabel.TabIndex = 16;
            mintakalabel.Text = "Mintaka";
            mintakalabel.Visible = false;
            // 
            // rigellabel
            // 
            rigellabel.AutoSize = true;
            rigellabel.BackColor = Color.FromArgb(224, 224, 224);
            rigellabel.Location = new Point(371, 294);
            rigellabel.Name = "rigellabel";
            rigellabel.Size = new Size(51, 25);
            rigellabel.TabIndex = 17;
            rigellabel.Text = "Rigel";
            rigellabel.Visible = false;
            // 
            // saiphlabel
            // 
            saiphlabel.AutoSize = true;
            saiphlabel.BackColor = Color.FromArgb(224, 224, 224);
            saiphlabel.Location = new Point(137, 308);
            saiphlabel.Name = "saiphlabel";
            saiphlabel.Size = new Size(56, 25);
            saiphlabel.TabIndex = 18;
            saiphlabel.Text = "Saiph";
            saiphlabel.Visible = false;
            // 
            // star_names
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(634, 502);
            Controls.Add(saiphlabel);
            Controls.Add(rigellabel);
            Controls.Add(mintakalabel);
            Controls.Add(alnitaklabel);
            Controls.Add(meissalabel);
            Controls.Add(alnilamlabel);
            Controls.Add(betelgeuselabel);
            Controls.Add(pictureBox);
            Controls.Add(exitbutton);
            Controls.Add(hidebutton);
            Controls.Add(showbutton);
            Name = "star_names";
            Text = "star_names";
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button showbutton;
        private Button hidebutton;
        private Button exitbutton;
        private PictureBox pictureBox;
        private Label betelgeuselabel;
        private Label alnilamlabel;
        private Label meissalabel;
        private Label alnitaklabel;
        private Label mintakalabel;
        private Label rigellabel;
        private Label saiphlabel;
    }
}