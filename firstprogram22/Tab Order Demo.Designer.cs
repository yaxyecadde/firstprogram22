namespace firstprogram22
{
    partial class Tab_Order_Demo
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
            labelName = new Label();
            labelAddres = new Label();
            labelCity = new Label();
            labelState = new Label();
            labelZip = new Label();
            buttonClear = new Button();
            nameTextBox = new TextBox();
            addressTextBox = new TextBox();
            cityTextBox = new TextBox();
            stateTxtBox = new TextBox();
            zipTextBox = new TextBox();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.BackColor = Color.FromArgb(128, 255, 128);
            labelName.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelName.Location = new Point(187, 51);
            labelName.Name = "labelName";
            labelName.Size = new Size(75, 25);
            labelName.TabIndex = 5;
            labelName.Text = "Name:";
            // 
            // labelAddres
            // 
            labelAddres.AutoSize = true;
            labelAddres.BackColor = Color.FromArgb(128, 255, 128);
            labelAddres.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelAddres.Location = new Point(163, 106);
            labelAddres.Name = "labelAddres";
            labelAddres.Size = new Size(99, 25);
            labelAddres.TabIndex = 7;
            labelAddres.Text = "Address:";
            // 
            // labelCity
            // 
            labelCity.AutoSize = true;
            labelCity.BackColor = Color.FromArgb(128, 255, 128);
            labelCity.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCity.Location = new Point(205, 161);
            labelCity.Name = "labelCity";
            labelCity.Size = new Size(57, 25);
            labelCity.TabIndex = 6;
            labelCity.Text = "City:";
            // 
            // labelState
            // 
            labelState.AutoSize = true;
            labelState.BackColor = Color.FromArgb(128, 255, 128);
            labelState.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelState.Location = new Point(192, 221);
            labelState.Name = "labelState";
            labelState.Size = new Size(70, 25);
            labelState.TabIndex = 9;
            labelState.Text = "State:";
            // 
            // labelZip
            // 
            labelZip.AutoSize = true;
            labelZip.BackColor = Color.FromArgb(128, 255, 128);
            labelZip.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelZip.Location = new Point(210, 273);
            labelZip.Name = "labelZip";
            labelZip.Size = new Size(52, 25);
            labelZip.TabIndex = 10;
            labelZip.Text = "ZIP:";
            // 
            // buttonClear
            // 
            buttonClear.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonClear.Location = new Point(315, 357);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(132, 40);
            buttonClear.TabIndex = 8;
            buttonClear.Text = "Clear";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            // 
            // nameTextBox
            // 
            nameTextBox.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            nameTextBox.Location = new Point(344, 45);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(283, 32);
            nameTextBox.TabIndex = 2;
            // 
            // addressTextBox
            // 
            addressTextBox.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addressTextBox.Location = new Point(344, 104);
            addressTextBox.Name = "addressTextBox";
            addressTextBox.Size = new Size(283, 32);
            addressTextBox.TabIndex = 3;
            // 
            // cityTextBox
            // 
            cityTextBox.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cityTextBox.Location = new Point(344, 161);
            cityTextBox.Name = "cityTextBox";
            cityTextBox.Size = new Size(283, 32);
            cityTextBox.TabIndex = 0;
            // 
            // stateTxtBox
            // 
            stateTxtBox.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            stateTxtBox.Location = new Point(344, 221);
            stateTxtBox.Name = "stateTxtBox";
            stateTxtBox.Size = new Size(283, 32);
            stateTxtBox.TabIndex = 4;
            // 
            // zipTextBox
            // 
            zipTextBox.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            zipTextBox.Location = new Point(344, 273);
            zipTextBox.Name = "zipTextBox";
            zipTextBox.Size = new Size(283, 32);
            zipTextBox.TabIndex = 1;
            // 
            // Tab_Order_Demo
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(683, 450);
            Controls.Add(zipTextBox);
            Controls.Add(stateTxtBox);
            Controls.Add(cityTextBox);
            Controls.Add(addressTextBox);
            Controls.Add(nameTextBox);
            Controls.Add(buttonClear);
            Controls.Add(labelZip);
            Controls.Add(labelState);
            Controls.Add(labelCity);
            Controls.Add(labelAddres);
            Controls.Add(labelName);
            Name = "Tab_Order_Demo";
            Text = "Tab_Order_Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private Label labelAddres;
        private Label labelCity;
        private Label labelState;
        private Label labelZip;
        private Button buttonClear;
        private TextBox nameTextBox;
        private TextBox addressTextBox;
        private TextBox cityTextBox;
        private TextBox stateTxtBox;
        private TextBox zipTextBox;
    }
}