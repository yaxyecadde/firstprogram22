namespace firstprogram22
{
    partial class Fuel_Economy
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
            clearbutton = new Button();
            mpglabel = new Label();
            outputDescriptionlabel = new Label();
            exitbutton1 = new Button();
            calculatebutton = new Button();
            gallonstextBox = new TextBox();
            milesPrompttextBox = new TextBox();
            gallonsPromptlabel = new Label();
            milesPromptlabel = new Label();
            SuspendLayout();
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(192, 0, 0);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(336, 270);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 62;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // mpglabel
            // 
            mpglabel.BackColor = Color.White;
            mpglabel.BorderStyle = BorderStyle.FixedSingle;
            mpglabel.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mpglabel.Location = new Point(473, 194);
            mpglabel.Name = "mpglabel";
            mpglabel.Size = new Size(334, 38);
            mpglabel.TabIndex = 61;
            mpglabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outputDescriptionlabel
            // 
            outputDescriptionlabel.AutoSize = true;
            outputDescriptionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionlabel.Location = new Point(228, 201);
            outputDescriptionlabel.Name = "outputDescriptionlabel";
            outputDescriptionlabel.Size = new Size(170, 25);
            outputDescriptionlabel.TabIndex = 60;
            outputDescriptionlabel.Text = "Your car's MPG:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(558, 270);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 59;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(126, 270);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 58;
            calculatebutton.Text = "Calculate MPG";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // gallonstextBox
            // 
            gallonstextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gallonstextBox.Location = new Point(473, 134);
            gallonstextBox.Margin = new Padding(3, 4, 3, 4);
            gallonstextBox.Name = "gallonstextBox";
            gallonstextBox.Size = new Size(334, 30);
            gallonstextBox.TabIndex = 57;
            // 
            // milesPrompttextBox
            // 
            milesPrompttextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            milesPrompttextBox.Location = new Point(473, 70);
            milesPrompttextBox.Margin = new Padding(3, 4, 3, 4);
            milesPrompttextBox.Name = "milesPrompttextBox";
            milesPrompttextBox.Size = new Size(334, 30);
            milesPrompttextBox.TabIndex = 56;
            // 
            // gallonsPromptlabel
            // 
            gallonsPromptlabel.AutoSize = true;
            gallonsPromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            gallonsPromptlabel.Location = new Point(99, 139);
            gallonsPromptlabel.Name = "gallonsPromptlabel";
            gallonsPromptlabel.Size = new Size(299, 25);
            gallonsPromptlabel.TabIndex = 55;
            gallonsPromptlabel.Text = "Enter the gallons of gas used:";
            // 
            // milesPromptlabel
            // 
            milesPromptlabel.AutoSize = true;
            milesPromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            milesPromptlabel.Location = new Point(47, 75);
            milesPromptlabel.Name = "milesPromptlabel";
            milesPromptlabel.Size = new Size(365, 25);
            milesPromptlabel.TabIndex = 54;
            milesPromptlabel.Text = "Enter the number of the miles driven:";
            // 
            // Fuel_Economy
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(936, 405);
            Controls.Add(calculatebutton);
            Controls.Add(mpglabel);
            Controls.Add(outputDescriptionlabel);
            Controls.Add(exitbutton1);
            Controls.Add(gallonstextBox);
            Controls.Add(milesPrompttextBox);
            Controls.Add(gallonsPromptlabel);
            Controls.Add(milesPromptlabel);
            Controls.Add(clearbutton);
            Name = "Fuel_Economy";
            Text = "Fuel_Economy";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button clearbutton;
        private Label fullnamelabel;
        private Label label2;
        private Button exitbutton1;
        private Button shownamebutton;
        private TextBox lastnametextBox;
        private TextBox firstnametextBox;
        private Label label1;
        private Label MilesPromptlabel;
        private TextBox MilesPrompttextBox;
        private Label GallonsPromptlabel;
        private Label mpglabel;
        private Label outputDescriptionlabel;
        private Button calculatebutton;
        private TextBox gallonstextBox;
        private TextBox milesPrompttextBox;
        private Label gallonsPromptlabel;
        private Label milesPromptlabel;
    }
}