namespace firstprogram22
{
    partial class Distance_Converter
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
            promptLabel = new Label();
            distanceTextBox = new TextBox();
            fromListBox = new ListBox();
            fromGRoupBox = new System.Windows.Forms.GroupBox();
            toGroupBox = new System.Windows.Forms.GroupBox();
            toListBox = new ListBox();
            resultLabel = new Label();
            Distancelabel = new Label();
            convertButton = new Button();
            buttonclear = new Button();
            buttonexit = new Button();
            SuspendLayout();
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            promptLabel.Location = new Point(60, 43);
            promptLabel.Margin = new Padding(4, 0, 4, 0);
            promptLabel.Name = "promptLabel";
            promptLabel.Size = new Size(304, 26);
            promptLabel.TabIndex = 108;
            promptLabel.Text = "Enter a distance to convert:";
            // 
            // distanceTextBox
            // 
            distanceTextBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            distanceTextBox.Location = new Point(398, 38);
            distanceTextBox.Margin = new Padding(4, 3, 4, 3);
            distanceTextBox.Name = "distanceTextBox";
            distanceTextBox.Size = new Size(349, 35);
            distanceTextBox.TabIndex = 107;
            distanceTextBox.TextAlign = HorizontalAlignment.Center;
            // 
            // fromListBox
            // 
            fromListBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            fromListBox.FormattingEnabled = true;
            fromListBox.ItemHeight = 25;
            fromListBox.Items.AddRange(new object[] { "Inches", "Feet", "Yards" });
            fromListBox.Location = new Point(70, 133);
            fromListBox.Margin = new Padding(4, 3, 4, 3);
            fromListBox.Name = "fromListBox";
            fromListBox.Size = new Size(279, 79);
            fromListBox.TabIndex = 109;
            // 
            // fromGRoupBox
            // 
            fromGRoupBox.Location = new Point(60, 106);
            fromGRoupBox.Margin = new Padding(4, 3, 4, 3);
            fromGRoupBox.Name = "fromGRoupBox";
            fromGRoupBox.Padding = new Padding(4, 3, 4, 3);
            fromGRoupBox.Size = new Size(304, 128);
            fromGRoupBox.TabIndex = 110;
            fromGRoupBox.TabStop = false;
            fromGRoupBox.Text = "From";
            // 
            // toGroupBox
            // 
            toGroupBox.Location = new Point(461, 106);
            toGroupBox.Margin = new Padding(4, 3, 4, 3);
            toGroupBox.Name = "toGroupBox";
            toGroupBox.Padding = new Padding(4, 3, 4, 3);
            toGroupBox.Size = new Size(309, 128);
            toGroupBox.TabIndex = 111;
            toGroupBox.TabStop = false;
            toGroupBox.Text = "To";
            // 
            // toListBox
            // 
            toListBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toListBox.FormattingEnabled = true;
            toListBox.ItemHeight = 25;
            toListBox.Items.AddRange(new object[] { "Inches", "Feet", "Yards" });
            toListBox.Location = new Point(474, 133);
            toListBox.Margin = new Padding(4, 3, 4, 3);
            toListBox.Name = "toListBox";
            toListBox.Size = new Size(279, 79);
            toListBox.TabIndex = 109;
            // 
            // resultLabel
            // 
            resultLabel.BackColor = Color.White;
            resultLabel.BorderStyle = BorderStyle.FixedSingle;
            resultLabel.Font = new Font("Century", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            resultLabel.Location = new Point(416, 296);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new Size(331, 43);
            resultLabel.TabIndex = 112;
            resultLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Distancelabel
            // 
            Distancelabel.AutoSize = true;
            Distancelabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Distancelabel.Location = new Point(106, 305);
            Distancelabel.Margin = new Padding(4, 0, 4, 0);
            Distancelabel.Name = "Distancelabel";
            Distancelabel.Size = new Size(228, 26);
            Distancelabel.TabIndex = 113;
            Distancelabel.Text = "Converted Distance:";
            // 
            // convertButton
            // 
            convertButton.BackColor = Color.Lime;
            convertButton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            convertButton.Location = new Point(102, 360);
            convertButton.Margin = new Padding(3, 4, 3, 4);
            convertButton.Name = "convertButton";
            convertButton.Size = new Size(164, 67);
            convertButton.TabIndex = 114;
            convertButton.Text = "Convert";
            convertButton.UseVisualStyleBackColor = false;
            convertButton.Click += convertButton_Click;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.FromArgb(255, 128, 128);
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(334, 360);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(164, 67);
            buttonclear.TabIndex = 115;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Red;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(589, 360);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(164, 67);
            buttonexit.TabIndex = 116;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // Distance_Converter
            // 
            AutoScaleDimensions = new SizeF(13F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(1040, 450);
            Controls.Add(toListBox);
            Controls.Add(fromListBox);
            Controls.Add(convertButton);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(Distancelabel);
            Controls.Add(resultLabel);
            Controls.Add(toGroupBox);
            Controls.Add(fromGRoupBox);
            Controls.Add(promptLabel);
            Controls.Add(distanceTextBox);
            Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Distance_Converter";
            Text = "Distance_Converter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label promptLabel;
        private TextBox distanceTextBox;
        private ListBox fromListBox;
        private System.Windows.Forms.GroupBox fromGRoupBox;
        private System.Windows.Forms.GroupBox toGroupBox;
        private ListBox toListBox;
        private Label resultLabel;
        private Label Distancelabel;
        private Button convertButton;
        private Button buttonclear;
        private Button buttonexit;
    }
}