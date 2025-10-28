namespace firstprogram22
{
    partial class president_form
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
            clbutton = new Button();
            answerlabel = new Label();
            showanswerbutton = new Button();
            quetionlabel = new Label();
            SuspendLayout();
            // 
            // clbutton
            // 
            clbutton.Font = new Font("Century", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            clbutton.Location = new Point(475, 249);
            clbutton.Name = "clbutton";
            clbutton.Size = new Size(126, 34);
            clbutton.TabIndex = 17;
            clbutton.Text = "C&lear";
            clbutton.UseVisualStyleBackColor = true;
            clbutton.Click += clbutton_Click;
            // 
            // answerlabel
            // 
            answerlabel.BackColor = Color.FromArgb(128, 255, 128);
            answerlabel.BorderStyle = BorderStyle.FixedSingle;
            answerlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            answerlabel.Location = new Point(170, 185);
            answerlabel.Name = "answerlabel";
            answerlabel.Size = new Size(461, 44);
            answerlabel.TabIndex = 16;
            answerlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // showanswerbutton
            // 
            showanswerbutton.Font = new Font("Century", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            showanswerbutton.Location = new Point(202, 249);
            showanswerbutton.Name = "showanswerbutton";
            showanswerbutton.Size = new Size(209, 34);
            showanswerbutton.TabIndex = 15;
            showanswerbutton.Text = "Show the answer";
            showanswerbutton.UseVisualStyleBackColor = true;
            showanswerbutton.Click += showanswerbutton_Click;
            // 
            // quetionlabel
            // 
            quetionlabel.BackColor = Color.FromArgb(128, 255, 128);
            quetionlabel.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            quetionlabel.Location = new Point(170, 104);
            quetionlabel.Name = "quetionlabel";
            quetionlabel.Size = new Size(461, 52);
            quetionlabel.TabIndex = 14;
            quetionlabel.Text = "Who was the first  president of somalia?";
            quetionlabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // president_form
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 128, 0);
            ClientSize = new Size(800, 387);
            Controls.Add(clbutton);
            Controls.Add(answerlabel);
            Controls.Add(showanswerbutton);
            Controls.Add(quetionlabel);
            Name = "president_form";
            Text = "president_form";
            ResumeLayout(false);
        }

        #endregion

        private Button clbutton;
        private Label answerlabel;
        private Button showanswerbutton;
        private Label quetionlabel;
    }
}