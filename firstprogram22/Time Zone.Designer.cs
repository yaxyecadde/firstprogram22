namespace firstprogram22
{
    partial class Time_Zone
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
            cityListBox = new ListBox();
            outputDescriptionLabel = new Label();
            timeZoneLabel = new Label();
            okbutton = new Button();
            buttonexit = new Button();
            buttonclear = new Button();
            SuspendLayout();
            // 
            // promptLabel
            // 
            promptLabel.AutoSize = true;
            promptLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            promptLabel.Location = new Point(181, 42);
            promptLabel.Name = "promptLabel";
            promptLabel.Size = new Size(460, 26);
            promptLabel.TabIndex = 2;
            promptLabel.Text = "Select  a city and i will give the time zone ";
            // 
            // cityListBox
            // 
            cityListBox.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cityListBox.FormattingEnabled = true;
            cityListBox.ItemHeight = 29;
            cityListBox.Items.AddRange(new object[] { "Denver ", "Honolulu ", "Minneapolis ", "New York ", "San Francisco" });
            cityListBox.Location = new Point(264, 86);
            cityListBox.Name = "cityListBox";
            cityListBox.Size = new Size(293, 149);
            cityListBox.TabIndex = 3;
            // 
            // outputDescriptionLabel
            // 
            outputDescriptionLabel.AutoSize = true;
            outputDescriptionLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionLabel.Location = new Point(101, 261);
            outputDescriptionLabel.Name = "outputDescriptionLabel";
            outputDescriptionLabel.Size = new Size(131, 26);
            outputDescriptionLabel.TabIndex = 4;
            outputDescriptionLabel.Text = "Time Zone:";
            // 
            // timeZoneLabel
            // 
            timeZoneLabel.BackColor = Color.White;
            timeZoneLabel.BorderStyle = BorderStyle.FixedSingle;
            timeZoneLabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            timeZoneLabel.Location = new Point(251, 251);
            timeZoneLabel.Name = "timeZoneLabel";
            timeZoneLabel.Size = new Size(346, 47);
            timeZoneLabel.TabIndex = 5;
            timeZoneLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // okbutton
            // 
            okbutton.BackColor = Color.Lime;
            okbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            okbutton.Location = new Point(71, 334);
            okbutton.Margin = new Padding(3, 4, 3, 4);
            okbutton.Name = "okbutton";
            okbutton.Size = new Size(161, 63);
            okbutton.TabIndex = 85;
            okbutton.Text = "OK";
            okbutton.UseVisualStyleBackColor = false;
            okbutton.Click += okbutton_Click;
            // 
            // buttonexit
            // 
            buttonexit.BackColor = Color.Lime;
            buttonexit.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonexit.Location = new Point(563, 334);
            buttonexit.Margin = new Padding(3, 4, 3, 4);
            buttonexit.Name = "buttonexit";
            buttonexit.Size = new Size(174, 63);
            buttonexit.TabIndex = 86;
            buttonexit.Text = "&Exit";
            buttonexit.UseVisualStyleBackColor = false;
            buttonexit.Click += buttonexit_Click;
            // 
            // buttonclear
            // 
            buttonclear.BackColor = Color.Lime;
            buttonclear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonclear.Location = new Point(308, 334);
            buttonclear.Margin = new Padding(3, 4, 3, 4);
            buttonclear.Name = "buttonclear";
            buttonclear.Size = new Size(174, 63);
            buttonclear.TabIndex = 87;
            buttonclear.Text = "&Clear";
            buttonclear.UseVisualStyleBackColor = false;
            buttonclear.Click += buttonclear_Click;
            // 
            // Time_Zone
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonclear);
            Controls.Add(buttonexit);
            Controls.Add(okbutton);
            Controls.Add(timeZoneLabel);
            Controls.Add(outputDescriptionLabel);
            Controls.Add(cityListBox);
            Controls.Add(promptLabel);
            Name = "Time_Zone";
            Text = "Time_Zone";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label promptLabel;
        private ListBox cityListBox;
        private Label outputDescriptionLabel;
        private Label timeZoneLabel;
        private Button okbutton;
        private Button buttonexit;
        private Button buttonclear;
    }
}