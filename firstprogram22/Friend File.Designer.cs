namespace firstprogram22
{
    partial class Friend_File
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
            buttonclear = new Button();
            buttonexit = new Button();
            writeNameButton = new Button();
            outputDescriptionLabel = new Label();
            nameTextBox = new TextBox();
            SuspendLayout();
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.Lime;
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(304, 235);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(174, 63);
            buttonclear.TabIndex = 92;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Lime;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(559, 235);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(174, 63);
            buttonexit.TabIndex = 91;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // writeNameButton
            // 
            writeNameButton.BackColor = Color.Lime;
            writeNameButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            writeNameButton.Location = new Point(67, 235);
            writeNameButton.Margin = new Padding(3, 4, 3, 4);
            writeNameButton.Name = "writeNameButton";
            writeNameButton.Size = new Size(161, 63);
            writeNameButton.TabIndex = 90;
            writeNameButton.Text = "write Name";
            writeNameButton.UseVisualStyleBackColor = false;
            writeNameButton.Click += writeNameButton_Click;
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionLabel.Location = new Point(77, 136);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(246, 26);
            outputDescriptionLabel.TabIndex = 88;
            outputDescriptionLabel.Text = "Enter a freind's name:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(371, 136);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(322, 31);
            nameTextBox.TabIndex = 93;
            // 
            // Friend_File
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(nameTextBox);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(writeNameButton);
            Controls.Add(outputDescriptionLabel);
            Name = "Friend_File";
            Text = "Friend_File";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonclear;
        private Button buttonexit;
        private Button writeNameButton;
        private Label outputDescriptionLabel;
        private TextBox nameTextBox;
    }
}