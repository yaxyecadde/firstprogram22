namespace firstprogram22
{
    partial class Screen_displayed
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
            disblymessagebutton = new Button();
            SuspendLayout();
            // 
            // disblymessagebutton
            // 
            disblymessagebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            disblymessagebutton.Location = new Point(298, 148);
            disblymessagebutton.Name = "disblymessagebutton";
            disblymessagebutton.Size = new Size(128, 68);
            disblymessagebutton.TabIndex = 5;
            disblymessagebutton.Text = "Display Message";
            disblymessagebutton.UseVisualStyleBackColor = true;
            disblymessagebutton.Click += disblymessagebutton_Click;
            // 
            // Screen_displayed
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 377);
            Controls.Add(disblymessagebutton);
            Name = "Screen_displayed";
            Text = "Screen_displayed";
            ResumeLayout(false);
        }

        #endregion
        private Button disblymessagebutton;
    }
}