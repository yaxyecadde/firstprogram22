namespace firstprogram22
{
    partial class language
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
            translationlabel = new Label();
            italianbutton = new Button();
            spanishbutton = new Button();
            germanybutton = new Button();
            SuspendLayout();
            // 
            // instructionlabel
            // 
            instructionlabel.AutoSize = true;
            instructionlabel.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            instructionlabel.Location = new Point(151, 74);
            instructionlabel.Name = "instructionlabel";
            instructionlabel.Size = new Size(475, 23);
            instructionlabel.TabIndex = 0;
            instructionlabel.Text = "select a language and i will say good morning";
            // 
            // translationlabel
            // 
            translationlabel.BorderStyle = BorderStyle.FixedSingle;
            translationlabel.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            translationlabel.Location = new Point(151, 143);
            translationlabel.Name = "translationlabel";
            translationlabel.Size = new Size(506, 38);
            translationlabel.TabIndex = 1;
            translationlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // italianbutton
            // 
            italianbutton.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            italianbutton.Location = new Point(151, 227);
            italianbutton.Name = "italianbutton";
            italianbutton.Size = new Size(112, 34);
            italianbutton.TabIndex = 2;
            italianbutton.Text = "italian";
            italianbutton.UseVisualStyleBackColor = true;
            italianbutton.Click += italianbutton_Click;
            // 
            // spanishbutton
            // 
            spanishbutton.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spanishbutton.Location = new Point(348, 227);
            spanishbutton.Name = "spanishbutton";
            spanishbutton.Size = new Size(112, 34);
            spanishbutton.TabIndex = 3;
            spanishbutton.Text = "spanish";
            spanishbutton.UseVisualStyleBackColor = true;
            spanishbutton.Click += spanishbutton_Click;
            // 
            // germanybutton
            // 
            germanybutton.Font = new Font("Microsoft Sans Serif", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            germanybutton.Location = new Point(545, 227);
            germanybutton.Name = "germanybutton";
            germanybutton.Size = new Size(112, 34);
            germanybutton.TabIndex = 4;
            germanybutton.Text = "germany";
            germanybutton.UseVisualStyleBackColor = true;
            germanybutton.Click += germanybutton_Click;
            // 
            // language
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 192, 128);
            ClientSize = new Size(791, 416);
            Controls.Add(germanybutton);
            Controls.Add(spanishbutton);
            Controls.Add(italianbutton);
            Controls.Add(translationlabel);
            Controls.Add(instructionlabel);
            Name = "language";
            Text = "language";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label instructionlabel;
        private Label translationlabel;
        private Button italianbutton;
        private Button spanishbutton;
        private Button germanybutton;
    }
}