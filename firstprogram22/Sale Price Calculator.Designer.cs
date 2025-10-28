namespace firstprogram22
{
    partial class Sale_Price_Calculator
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
            salePricelabel = new Label();
            outputDescriptionlabel = new Label();
            exitbutton1 = new Button();
            discountPercentagetextBox = new TextBox();
            originalPricetextBox = new TextBox();
            discpercentagePromptlabel = new Label();
            originalPricePromptlabel = new Label();
            clearbutton = new Button();
            SuspendLayout();
            // 
            // calculatebutton
            // 
            calculatebutton.BackColor = Color.Lime;
            calculatebutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            calculatebutton.ForeColor = Color.Black;
            calculatebutton.Location = new Point(99, 281);
            calculatebutton.Margin = new Padding(3, 4, 3, 4);
            calculatebutton.Name = "calculatebutton";
            calculatebutton.Size = new Size(144, 63);
            calculatebutton.TabIndex = 67;
            calculatebutton.Text = "Calculate Sale Price";
            calculatebutton.UseVisualStyleBackColor = false;
            calculatebutton.Click += calculatebutton_Click;
            // 
            // salePricelabel
            // 
            salePricelabel.BackColor = Color.White;
            salePricelabel.BorderStyle = BorderStyle.FixedSingle;
            salePricelabel.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            salePricelabel.Location = new Point(446, 205);
            salePricelabel.Name = "salePricelabel";
            salePricelabel.Size = new Size(334, 38);
            salePricelabel.TabIndex = 70;
            salePricelabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // outputDescriptionlabel
            // 
            outputDescriptionlabel.AutoSize = true;
            outputDescriptionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            outputDescriptionlabel.Location = new Point(299, 218);
            outputDescriptionlabel.Name = "outputDescriptionlabel";
            outputDescriptionlabel.Size = new Size(116, 25);
            outputDescriptionlabel.TabIndex = 69;
            outputDescriptionlabel.Text = "Sale price:";
            // 
            // exitbutton1
            // 
            exitbutton1.BackColor = Color.FromArgb(192, 0, 0);
            exitbutton1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton1.Location = new Point(531, 281);
            exitbutton1.Margin = new Padding(3, 4, 3, 4);
            exitbutton1.Name = "exitbutton1";
            exitbutton1.Size = new Size(144, 63);
            exitbutton1.TabIndex = 68;
            exitbutton1.Text = "&Exit";
            exitbutton1.UseVisualStyleBackColor = false;
            exitbutton1.Click += exitbutton1_Click;
            // 
            // discountPercentagetextBox
            // 
            discountPercentagetextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            discountPercentagetextBox.Location = new Point(446, 145);
            discountPercentagetextBox.Margin = new Padding(3, 4, 3, 4);
            discountPercentagetextBox.Name = "discountPercentagetextBox";
            discountPercentagetextBox.Size = new Size(334, 30);
            discountPercentagetextBox.TabIndex = 66;
            // 
            // originalPricetextBox
            // 
            originalPricetextBox.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            originalPricetextBox.Location = new Point(446, 81);
            originalPricetextBox.Margin = new Padding(3, 4, 3, 4);
            originalPricetextBox.Name = "originalPricetextBox";
            originalPricetextBox.Size = new Size(334, 30);
            originalPricetextBox.TabIndex = 65;
            // 
            // discpercentagePromptlabel
            // 
            discpercentagePromptlabel.AutoSize = true;
            discpercentagePromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            discpercentagePromptlabel.Location = new Point(72, 150);
            discpercentagePromptlabel.Name = "discpercentagePromptlabel";
            discpercentagePromptlabel.Size = new Size(343, 25);
            discpercentagePromptlabel.TabIndex = 64;
            discpercentagePromptlabel.Text = "Enter the the discount parcentage:";
            // 
            // originalPricePromptlabel
            // 
            originalPricePromptlabel.AutoSize = true;
            originalPricePromptlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            originalPricePromptlabel.Location = new Point(118, 86);
            originalPricePromptlabel.Name = "originalPricePromptlabel";
            originalPricePromptlabel.Size = new Size(297, 25);
            originalPricePromptlabel.TabIndex = 63;
            originalPricePromptlabel.Text = "Enter the item's original price:";
            // 
            // clearbutton
            // 
            clearbutton.BackColor = Color.FromArgb(192, 0, 0);
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(309, 281);
            clearbutton.Margin = new Padding(3, 4, 3, 4);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(144, 63);
            clearbutton.TabIndex = 71;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = false;
            clearbutton.Click += clearbutton_Click;
            // 
            // Sale_Price_Calculator
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 425);
            Controls.Add(calculatebutton);
            Controls.Add(salePricelabel);
            Controls.Add(outputDescriptionlabel);
            Controls.Add(exitbutton1);
            Controls.Add(discountPercentagetextBox);
            Controls.Add(originalPricetextBox);
            Controls.Add(discpercentagePromptlabel);
            Controls.Add(originalPricePromptlabel);
            Controls.Add(clearbutton);
            Name = "Sale_Price_Calculator";
            Text = "Sale_Price_Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button calculatebutton;
        private Label salePricelabel;
        private Label outputDescriptionlabel;
        private Button exitbutton1;
        private TextBox discountPercentagetextBox;
        private TextBox originalPricetextBox;
        private Label discpercentagePromptlabel;
        private Label originalPricePromptlabel;
        private Button clearbutton;
    }
}