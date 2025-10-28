namespace firstprogram22
{
    partial class Panel_Example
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
            panel1 = new Panel();
            lblResult = new Label();
            exitbutton = new Button();
            clearbutton = new Button();
            btnSave = new Button();
            txttelephone = new TextBox();
            txtfirstname = new TextBox();
            txtlastname = new TextBox();
            lbltelephone = new Label();
            lblfirstname = new Label();
            lbllastname = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 192, 128);
            panel1.Controls.Add(lblResult);
            panel1.Controls.Add(exitbutton);
            panel1.Controls.Add(clearbutton);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(txttelephone);
            panel1.Controls.Add(txtfirstname);
            panel1.Controls.Add(txtlastname);
            panel1.Controls.Add(lbltelephone);
            panel1.Controls.Add(lblfirstname);
            panel1.Controls.Add(lbllastname);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(776, 426);
            panel1.TabIndex = 0;
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.FromArgb(255, 224, 192);
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(194, 231);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(371, 84);
            lblResult.TabIndex = 22;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // exitbutton
            // 
            exitbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            exitbutton.Location = new Point(592, 340);
            exitbutton.Name = "exitbutton";
            exitbutton.Size = new Size(145, 48);
            exitbutton.TabIndex = 21;
            exitbutton.Text = "&Exit";
            exitbutton.UseVisualStyleBackColor = true;
            exitbutton.Click += exitbutton_Click;
            // 
            // clearbutton
            // 
            clearbutton.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clearbutton.Location = new Point(321, 340);
            clearbutton.Name = "clearbutton";
            clearbutton.Size = new Size(149, 48);
            clearbutton.TabIndex = 20;
            clearbutton.Text = "&Clear";
            clearbutton.UseVisualStyleBackColor = true;
            clearbutton.Click += clearbutton_Click;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSave.Location = new Point(64, 340);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(134, 48);
            btnSave.TabIndex = 19;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txttelephone
            // 
            txttelephone.Location = new Point(362, 164);
            txttelephone.Name = "txttelephone";
            txttelephone.Size = new Size(247, 31);
            txttelephone.TabIndex = 11;
            txttelephone.TextAlign = HorizontalAlignment.Center;
            // 
            // txtfirstname
            // 
            txtfirstname.Location = new Point(362, 42);
            txtfirstname.Name = "txtfirstname";
            txtfirstname.Size = new Size(247, 31);
            txtfirstname.TabIndex = 9;
            txtfirstname.TextAlign = HorizontalAlignment.Center;
            // 
            // txtlastname
            // 
            txtlastname.Location = new Point(362, 108);
            txtlastname.Name = "txtlastname";
            txtlastname.Size = new Size(247, 31);
            txtlastname.TabIndex = 10;
            txtlastname.TextAlign = HorizontalAlignment.Center;
            // 
            // lbltelephone
            // 
            lbltelephone.AutoSize = true;
            lbltelephone.BackColor = Color.Gray;
            lbltelephone.Location = new Point(173, 169);
            lbltelephone.Name = "lbltelephone";
            lbltelephone.Size = new Size(96, 25);
            lbltelephone.TabIndex = 8;
            lbltelephone.Text = "Telephone:";
            // 
            // lblfirstname
            // 
            lblfirstname.AutoSize = true;
            lblfirstname.BackColor = Color.Gray;
            lblfirstname.Location = new Point(175, 48);
            lblfirstname.Name = "lblfirstname";
            lblfirstname.Size = new Size(101, 25);
            lblfirstname.TabIndex = 7;
            lblfirstname.Text = "First Name:";
            // 
            // lbllastname
            // 
            lbllastname.AutoSize = true;
            lbllastname.BackColor = Color.Gray;
            lbllastname.Location = new Point(175, 114);
            lbllastname.Name = "lbllastname";
            lbllastname.Size = new Size(99, 25);
            lbllastname.TabIndex = 6;
            lbllastname.Text = "Last Name:";
            // 
            // Panel_Example
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Name = "Panel_Example";
            Text = "Panel_Example";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txttelephone;
        private TextBox txtfirstname;
        private TextBox txtlastname;
        private Label lbltelephone;
        private Label lblfirstname;
        private Label lbllastname;
        private Button exitbutton;
        private Button clearbutton;
        private Button btnSave;
        private Label lblResult;
    }
}