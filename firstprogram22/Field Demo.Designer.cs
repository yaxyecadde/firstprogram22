namespace firstprogram22
{
    partial class Field_Demo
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
            showNameButton = new Button();
            chrisButton = new Button();
            carmenButton1 = new Button();
            SuspendLayout();
            // 
            // showNameButton
            // 
            showNameButton.Location = new Point(358, 49);
            showNameButton.Margin = new Padding(4, 3, 4, 3);
            showNameButton.Name = "showNameButton";
            showNameButton.Size = new Size(134, 57);
            showNameButton.TabIndex = 0;
            showNameButton.Text = "Show Name";
            showNameButton.UseVisualStyleBackColor = true;
            showNameButton.Click += showNameButton_Click;
            // 
            // chrisButton
            // 
            chrisButton.Location = new Point(193, 152);
            chrisButton.Margin = new Padding(4, 3, 4, 3);
            chrisButton.Name = "chrisButton";
            chrisButton.Size = new Size(176, 59);
            chrisButton.TabIndex = 1;
            chrisButton.Text = "Change Name to Chris";
            chrisButton.UseVisualStyleBackColor = true;
            chrisButton.Click += chrisButton_Click;
            // 
            // carmenButton1
            // 
            carmenButton1.Location = new Point(495, 152);
            carmenButton1.Margin = new Padding(4, 3, 4, 3);
            carmenButton1.Name = "carmenButton1";
            carmenButton1.Size = new Size(188, 59);
            carmenButton1.TabIndex = 2;
            carmenButton1.Text = "Change Name the Carmen";
            carmenButton1.UseVisualStyleBackColor = true;
            carmenButton1.Click += carmenButton1_Click;
            // 
            // Field_Demo
            // 
            AutoScaleDimensions = new SizeF(12F, 22F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(960, 305);
            Controls.Add(carmenButton1);
            Controls.Add(chrisButton);
            Controls.Add(showNameButton);
            Font = new Font("Century", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Field_Demo";
            Text = "Field_Demo";
            ResumeLayout(false);
        }

        #endregion

        private Button showNameButton;
        private Button chrisButton;
        private Button carmenButton1;
    }
}