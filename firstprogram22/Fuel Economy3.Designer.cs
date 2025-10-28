namespace firstprogram22
{
    partial class Fuel_Economy3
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
            calculatebutton = new Button();
            mpglabel = new Label();
            outputDescriptionlabel = new Label();
            exitbutton1 = new Button();
            gallonstextBox = new TextBox();
            milesTextBox = new TextBox();
            gallonsPromptlabel = new Label();
            milesPromptlabel = new Label();
            clearbutton = new Button();
            SuspendLayout();
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(203, 321);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 76;
            calculatebutton.Text = "Calculate MPG";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // mpglabel
            // 
            mpglabel.BackColor = Color.White;
            mpglabel.BorderStyle = BorderStyle.FixedSingle;
            mpglabel.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mpglabel.ForeColor = Color.Black;
            mpglabel.Location = new Point(495, 204);
            mpglabel.Name = "mpglabel";
            mpglabel.Size = new Size(334, 38);
            mpglabel.TabIndex = 75;
            mpglabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outputDescriptionlabel
            // 
            outputDescriptionlabel.AutoSize = true;
            outputDescriptionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionlabel.ForeColor = Color.Black;
            outputDescriptionlabel.Location = new Point(264, 210);
            outputDescriptionlabel.Name = "outputDescriptionlabel";
            outputDescriptionlabel.Size = new Size(170, 25);
            outputDescriptionlabel.TabIndex = 78;
            outputDescriptionlabel.Text = "Your car's MPG:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(635, 321);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 78;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // gallonstextBox
            // 
            gallonstextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gallonstextBox.Location = new Point(495, 146);
            gallonstextBox.Margin = new Padding(3, 4, 3, 4);
            gallonstextBox.Name = "gallonstextBox";
            gallonstextBox.Size = new Size(334, 30);
            gallonstextBox.TabIndex = 75;
            // 
            // milesTextBox
            // 
            milesTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            milesTextBox.Location = new Point(495, 80);
            milesTextBox.Margin = new Padding(3, 4, 3, 4);
            milesTextBox.Name = "milesTextBox";
            milesTextBox.Size = new Size(334, 30);
            milesTextBox.TabIndex = 74;
            // 
            // gallonsPromptlabel
            // 
            gallonsPromptlabel.AutoSize = true;
            gallonsPromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gallonsPromptlabel.ForeColor = Color.Black;
            gallonsPromptlabel.Location = new Point(135, 149);
            gallonsPromptlabel.Name = "gallonsPromptlabel";
            gallonsPromptlabel.Size = new Size(299, 25);
            gallonsPromptlabel.TabIndex = 73;
            gallonsPromptlabel.Text = "Enter the gallons of gas used:";
            // 
            // milesPromptlabel
            // 
            milesPromptlabel.AutoSize = true;
            milesPromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            milesPromptlabel.ForeColor = Color.Black;
            milesPromptlabel.Location = new Point(69, 85);
            milesPromptlabel.Name = "milesPromptlabel";
            milesPromptlabel.Size = new Size(365, 25);
            milesPromptlabel.TabIndex = 72;
            milesPromptlabel.Text = "Enter the number of the miles driven:";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(192, 0, 0);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(413, 321);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 77;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // Fuel_Economy3
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(984, 450);
            Controls.Add(calculatebutton);
            Controls.Add(mpglabel);
            Controls.Add(outputDescriptionlabel);
            Controls.Add(exitbutton1);
            Controls.Add(gallonstextBox);
            Controls.Add(milesTextBox);
            Controls.Add(gallonsPromptlabel);
            Controls.Add(milesPromptlabel);
            Controls.Add(clearbutton);
            ForeColor = Color.Gainsboro;
            Name = "Fuel_Economy3";
            Text = "Fuel_Economy3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculatebutton;
        private Label mpglabel;
        private Label outputDescriptionlabel;
        private Button exitbutton1;
        private TextBox gallonstextBox;
        private TextBox milesTextBox;
        private Label gallonsPromptlabel;
        private Label milesPromptlabel;
        private Button clearbutton;
    }
}