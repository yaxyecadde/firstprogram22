namespace firstprogram22
{
    partial class Hello_world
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
            disblymessagebutton.Location = new Point(336, 191);
            disblymessagebutton.Name = "disblymessagebutton";
            disblymessagebutton.Size = new Size(128, 68);
            disblymessagebutton.TabIndex = 6;
            disblymessagebutton.Text = "Display Message";
            disblymessagebutton.UseVisualStyleBackColor = true;
            disblymessagebutton.Click += disblymessagebutton_Click;
            // 
            // Hello_world
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(disblymessagebutton);
            Name = "Hello_world";
            Text = "Hello_world";
            ResumeLayout(false);
        }

        #endregion

        private Button disblymessagebutton;
    }
}