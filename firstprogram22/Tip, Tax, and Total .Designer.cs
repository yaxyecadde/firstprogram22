namespace firstprogram22
{
    partial class Tip__Tax__and_Total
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
            clearbutton = new Button();
            exitbutton = new Button();
            enterfoodlabel = new Label();
            foodchargetextBox = new TextBox();
            tiplabel = new Label();
            taxlabel = new Label();
            totallabel = new Label();
            TiptextBox = new TextBox();
            TaxtextBox = new TextBox();
            TotaltextBox = new TextBox();
            SuspendLayout();
            // 
            // calculatebutton
            // 
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebutton.Location = new Point(62, 289);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(177, 48);
            calculatebutton.TabIndex = 0;
            calculatebutton.Text = "Calculate Total:";
            calculatebutton.UseVisualStyleBackColor = true;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(308, 289);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(171, 48);
            clearbutton.TabIndex = 1;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(539, 289);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(171, 48);
            exitbutton.TabIndex = 2;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            // 
            // enterfoodlabel
            // 
            enterfoodlabel.AutoSize = true;
            enterfoodlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            enterfoodlabel.Location = new Point(62, 73);
            enterfoodlabel.Name = "enterfoodlabel";
            enterfoodlabel.Size = new Size(203, 25);
            enterfoodlabel.TabIndex = 3;
            enterfoodlabel.Text = "Enter the food charge ";
            // 
            // foodchargetextBox
            // 
            foodchargetextBox.Location = new Point(299, 73);
            foodchargetextBox.Name = "foodchargetextBox";
            foodchargetextBox.Size = new Size(318, 31);
            foodchargetextBox.TabIndex = 4;
            // 
            // tiplabel
            // 
            tiplabel.AutoSize = true;
            tiplabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tiplabel.Location = new Point(196, 127);
            tiplabel.Name = "tiplabel";
            tiplabel.Size = new Size(62, 32);
            tiplabel.TabIndex = 5;
            tiplabel.Text = "Tip:";
            // 
            // taxlabel
            // 
            taxlabel.AutoSize = true;
            taxlabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            taxlabel.Location = new Point(196, 179);
            taxlabel.Name = "taxlabel";
            taxlabel.Size = new Size(69, 32);
            taxlabel.TabIndex = 6;
            taxlabel.Text = "Tax:";
            // 
            // totallabel
            // 
            totallabel.AutoSize = true;
            totallabel.Font = new Font("Microsoft Sans Serif", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            totallabel.Location = new Point(185, 226);
            totallabel.Name = "totallabel";
            totallabel.Size = new Size(86, 32);
            totallabel.TabIndex = 7;
            totallabel.Text = "Total:";
            // 
            // TiptextBox
            // 
            TiptextBox.Location = new Point(299, 127);
            TiptextBox.Name = "TiptextBox";
            TiptextBox.Size = new Size(318, 31);
            TiptextBox.TabIndex = 8;
            // 
            // TaxtextBox
            // 
            TaxtextBox.Location = new Point(299, 182);
            TaxtextBox.Name = "TaxtextBox";
            TaxtextBox.Size = new Size(318, 31);
            TaxtextBox.TabIndex = 9;
            // 
            // TotaltextBox
            // 
            TotaltextBox.Location = new Point(299, 229);
            TotaltextBox.Name = "TotaltextBox";
            TotaltextBox.Size = new Size(318, 31);
            TotaltextBox.TabIndex = 10;
            // 
            // Tip__Tax__and_Total
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 425);
            Controls.Add(TotaltextBox);
            Controls.Add(TaxtextBox);
            Controls.Add(TiptextBox);
            Controls.Add(totallabel);
            Controls.Add(taxlabel);
            Controls.Add(tiplabel);
            Controls.Add(foodchargetextBox);
            Controls.Add(enterfoodlabel);
            Controls.Add(exitbutton);
            Controls.Add(clearbutton);
            Controls.Add(calculatebutton);
            Name = "Tip__Tax__and_Total";
            Text = "Tip__Tax__and_Total";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculatebutton;
        private Button clearbutton;
        private Button exitbutton;
        private Label enterfoodlabel;
        private TextBox foodchargetextBox;
        private Label tiplabel;
        private Label taxlabel;
        private Label totallabel;
        private TextBox TiptextBox;
        private TextBox TaxtextBox;
        private TextBox TotaltextBox;
    }
}