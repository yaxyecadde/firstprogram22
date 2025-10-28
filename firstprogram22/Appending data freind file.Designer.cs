namespace firstprogram22
{
    partial class Appending_data_freind_file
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
            listBox1 = new ListBox();
            btnReadFile = new Button();
            btnWriteFile = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 25;
            listBox1.Location = new Point(187, 74);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(418, 154);
            listBox1.TabIndex = 0;
            // 
            // btnReadFile
            // 
            btnReadFile.Location = new Point(344, 305);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(112, 41);
            btnReadFile.TabIndex = 1;
            btnReadFile.Text = "Read File";
            btnReadFile.UseVisualStyleBackColor = true;
            // 
            // btnWriteFile
            // 
            btnWriteFile.Location = new Point(187, 305);
            btnWriteFile.Name = "btnWriteFile";
            btnWriteFile.Size = new Size(112, 41);
            btnWriteFile.TabIndex = 2;
            btnWriteFile.Text = "Write File";
            btnWriteFile.UseVisualStyleBackColor = true;
            // 
            // Appending_data_freind_file
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 450);
            Controls.Add(btnWriteFile);
            Controls.Add(btnReadFile);
            Controls.Add(listBox1);
            Name = "Appending_data_freind_file";
            Text = "Appending_data_freind_file";
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBox1;
        private Button btnReadFile;
        private Button btnWriteFile;
    }
}