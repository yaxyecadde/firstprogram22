namespace firstprogram22
{
    partial class my_first_program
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
            mybutton = new Button();
            buttonback = new Button();
            SuspendLayout();
            // 
            // mybutton
            // 
            mybutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mybutton.Location = new Point(261, 132);
            mybutton.Name = "mybutton";
            mybutton.Size = new Size(182, 97);
            mybutton.TabIndex = 7;
            mybutton.Text = "My Button";
            mybutton.UseVisualStyleBackColor = true;
            mybutton.Click += mybutton_Click;
            // 
            // buttonback
            // 
            buttonback.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonback.Location = new Point(261, 313);
            buttonback.Name = "buttonback";
            buttonback.Size = new Size(182, 97);
            buttonback.TabIndex = 9;
            buttonback.Text = "Back";
            buttonback.UseVisualStyleBackColor = true;
            buttonback.Click += buttonback_Click;
            // 
            // my_first_program
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(740, 536);
            Controls.Add(buttonback);
            Controls.Add(mybutton);
            Name = "my_first_program";
            Text = "my_first_program";
            ResumeLayout(false);
        }

        #endregion

        private Button mybutton;
        private Button buttonback;
    }
}