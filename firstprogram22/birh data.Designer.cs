namespace firstprogram22
{
    partial class birh_data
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
            exitbutton = new Button();
            clearbutton = new Button();
            showdatebutton = new Button();
            dateoutputlabel = new Label();
            yearTextBox = new TextBox();
            dayofmonthTextBox = new TextBox();
            monthTextBox = new TextBox();
            dayofweekTextbox = new TextBox();
            yearpromptlabel = new Label();
            monthpromptlabel = new Label();
            dayofmonthpromptlabel = new Label();
            dayofweekpromptlabel = new Label();
            SuspendLayout();
            // 
            // exitbutton
            // 
            exitbutton.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(596, 379);
            exitbutton.Margin = new Padding(3, 4, 3, 4);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(144, 50);
            exitbutton.TabIndex = 36;
            exitbutton.Text = "Exit";
            exitbutton.UseVisualStyleBackColor = false;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(255, 128, 128);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(369, 379);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 50);
            clearbutton.TabIndex = 35;
            clearbutton.Text = "Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // showdatebutton
            // 
            showdatebutton.BackColor = Color.Lime;
            showdatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            showdatebutton.ForeColor = Color.Black;
            showdatebutton.Location = new Point(169, 379);
            showdatebutton.Margin = new Padding(3, 4, 3, 4);
            showdatebutton.Name = "showdatebutton";
            showdatebutton.Size = new Size(144, 50);
            showdatebutton.TabIndex = 34;
            showdatebutton.Text = "Show Date";
            showdatebutton.UseVisualStyleBackColor = false;
            showdatebutton.Click += showdatebutton_Click;
            // 
            // dateoutputlabel
            // 
            dateoutputlabel.BorderStyle = BorderStyle.FixedSingle;
            dateoutputlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dateoutputlabel.Location = new Point(169, 291);
            dateoutputlabel.Name = "dateoutputlabel";
            dateoutputlabel.Size = new Size(571, 60);
            dateoutputlabel.TabIndex = 33;
            dateoutputlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // yearTextBox
            // 
            yearTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yearTextBox.Location = new Point(473, 230);
            yearTextBox.Margin = new Padding(3, 4, 3, 4);
            yearTextBox.Name = "yearTextBox";
            yearTextBox.Size = new Size(352, 30);
            yearTextBox.TabIndex = 32;
            // 
            // dayofmonthTextBox
            // 
            dayofmonthTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayofmonthTextBox.Location = new Point(473, 161);
            dayofmonthTextBox.Margin = new Padding(3, 4, 3, 4);
            dayofmonthTextBox.Name = "dayofmonthTextBox";
            dayofmonthTextBox.Size = new Size(352, 30);
            dayofmonthTextBox.TabIndex = 31;
            // 
            // monthTextBox
            // 
            monthTextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            monthTextBox.Location = new Point(473, 95);
            monthTextBox.Margin = new Padding(3, 4, 3, 4);
            monthTextBox.Name = "monthTextBox";
            monthTextBox.Size = new Size(352, 30);
            monthTextBox.TabIndex = 30;
            // 
            // dayofweekTextbox
            // 
            dayofweekTextbox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayofweekTextbox.Location = new Point(473, 19);
            dayofweekTextbox.Margin = new Padding(3, 4, 3, 4);
            dayofweekTextbox.Name = "dayofweekTextbox";
            dayofweekTextbox.Size = new Size(352, 30);
            dayofweekTextbox.TabIndex = 29;
            // 
            // yearpromptlabel
            // 
            yearpromptlabel.AutoSize = true;
            yearpromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            yearpromptlabel.Location = new Point(251, 218);
            yearpromptlabel.Name = "yearpromptlabel";
            yearpromptlabel.Size = new Size(147, 25);
            yearpromptlabel.TabIndex = 28;
            yearpromptlabel.Text = "Enter the year";
            // 
            // monthpromptlabel
            // 
            monthpromptlabel.AutoSize = true;
            monthpromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            monthpromptlabel.Location = new Point(100, 97);
            monthpromptlabel.Name = "monthpromptlabel";
            monthpromptlabel.Size = new Size(283, 25);
            monthpromptlabel.TabIndex = 27;
            monthpromptlabel.Text = "Enter the name of the month";
            // 
            // dayofmonthpromptlabel
            // 
            dayofmonthpromptlabel.AutoSize = true;
            dayofmonthpromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayofmonthpromptlabel.Location = new Point(29, 163);
            dayofmonthpromptlabel.Name = "dayofmonthpromptlabel";
            dayofmonthpromptlabel.Size = new Size(347, 25);
            dayofmonthpromptlabel.TabIndex = 26;
            dayofmonthpromptlabel.Text = "Enter the numeric day of the month";
            // 
            // dayofweekpromptlabel
            // 
            dayofweekpromptlabel.AutoSize = true;
            dayofweekpromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dayofweekpromptlabel.Location = new Point(130, 24);
            dayofweekpromptlabel.Name = "dayofweekpromptlabel";
            dayofweekpromptlabel.Size = new Size(256, 25);
            dayofweekpromptlabel.TabIndex = 25;
            dayofweekpromptlabel.Text = "Enter the day of the week";
            // 
            // birh_data
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(912, 488);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(showdatebutton);
            Controls.Add(dateoutputlabel);
            Controls.Add(yearTextBox);
            Controls.Add(dayofmonthTextBox);
            Controls.Add(monthTextBox);
            Controls.Add(dayofweekTextbox);
            Controls.Add(yearpromptlabel);
            Controls.Add(monthpromptlabel);
            Controls.Add(dayofmonthpromptlabel);
            Controls.Add(dayofweekpromptlabel);
            Name = "birh_data";
            Text = "birh_data";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button exitbutton;
        private Button clearbutton;
        private Button showdatebutton;
        private Label dateoutputlabel;
        private TextBox yearTextBox;
        private TextBox dayofmonthTextBox;
        private TextBox monthTextBox;
        private TextBox dayofweekTextbox;
        private Label yearpromptlabel;
        private Label monthpromptlabel;
        private Label dayofmonthpromptlabel;
        private Label dayofweekpromptlabel;
    }
}