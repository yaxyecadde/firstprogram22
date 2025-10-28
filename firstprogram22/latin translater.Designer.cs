namespace firstprogram22
{
    partial class latin_translater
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
            translationlabel = new Label();
            sinisterbutton = new Button();
            dexterbutton = new Button();
            mediumbutton = new Button();
            SuspendLayout();
            // 
            // translationlabel
            // 
            translationlabel.BorderStyle = BorderStyle.FixedSingle;
            translationlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            translationlabel.Location = new Point(175, 101);
            translationlabel.Name = "translationlabel";
            translationlabel.Size = new Size(415, 38);
            translationlabel.TabIndex = 0;
            translationlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sinisterbutton
            // 
            sinisterbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            sinisterbutton.ForeColor = SystemColors.ActiveCaptionText;
            sinisterbutton.Location = new Point(175, 195);
            sinisterbutton.Name = "sinisterbutton";
            sinisterbutton.Size = new Size(112, 34);
            sinisterbutton.TabIndex = 1;
            sinisterbutton.Text = "Sinister";
            sinisterbutton.UseVisualStyleBackColor = true;
            sinisterbutton.Click += sinisterbutton_Click;
            // 
            // dexterbutton
            // 
            dexterbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dexterbutton.ForeColor = SystemColors.ActiveCaptionText;
            dexterbutton.Location = new Point(327, 195);
            dexterbutton.Name = "dexterbutton";
            dexterbutton.Size = new Size(112, 34);
            dexterbutton.TabIndex = 2;
            dexterbutton.Text = "Dexter";
            dexterbutton.UseVisualStyleBackColor = true;
            dexterbutton.Click += dexterbutton_Click;
            // 
            // mediumbutton
            // 
            mediumbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mediumbutton.ForeColor = SystemColors.ActiveCaptionText;
            mediumbutton.Location = new Point(478, 195);
            mediumbutton.Name = "mediumbutton";
            mediumbutton.Size = new Size(112, 34);
            mediumbutton.TabIndex = 3;
            mediumbutton.Text = "Medium";
            mediumbutton.UseVisualStyleBackColor = true;
            mediumbutton.Click += mediumbutton_Click;
            // 
            // latin_translater
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(813, 433);
            Controls.Add(mediumbutton);
            Controls.Add(dexterbutton);
            Controls.Add(sinisterbutton);
            Controls.Add(translationlabel);
            Name = "latin_translater";
            Text = "latin_translater";
            ResumeLayout(false);
        }

        #endregion

        private Label translationlabel;
        private Button sinisterbutton;
        private Button dexterbutton;
        private Button mediumbutton;
    }
}