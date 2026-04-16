namespace projet
{
    partial class login_signin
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
            button3 = new Button();
            panel3 = new Panel();
            panel4 = new Panel();
            panel2 = new Panel();
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGoldenrod;
            panel1.Controls.Add(button3);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(-1, -3);
            panel1.Name = "panel1";
            panel1.Size = new Size(488, 128);
            panel1.TabIndex = 1;
            // 
            // button3
            // 
            button3.BackColor = Color.DarkGoldenrod;
            button3.Font = new Font("Simple Indust Shaded", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            button3.ForeColor = SystemColors.Control;
            button3.Location = new Point(3, 15);
            button3.Name = "button3";
            button3.Size = new Size(50, 40);
            button3.TabIndex = 4;
            button3.Text = "<-\r\n";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // panel3
            // 
            panel3.BackColor = Color.DarkGoldenrod;
            panel3.Controls.Add(panel4);
            panel3.Location = new Point(3, 125);
            panel3.Name = "panel3";
            panel3.Size = new Size(504, 167);
            panel3.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.BackColor = Color.DarkGoldenrod;
            panel4.Location = new Point(449, 0);
            panel4.Name = "panel4";
            panel4.Size = new Size(36, 296);
            panel4.TabIndex = 3;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkGoldenrod;
            panel2.Location = new Point(2, 424);
            panel2.Name = "panel2";
            panel2.Size = new Size(504, 167);
            panel2.TabIndex = 2;
            panel2.Paint += panel2_Paint_1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 0, 64);
            button1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(48, 189);
            button1.Name = "button1";
            button1.Size = new Size(225, 63);
            button1.TabIndex = 3;
            button1.Text = "SIGN IN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ControlDark;
            button2.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            button2.Location = new Point(172, 295);
            button2.Name = "button2";
            button2.Size = new Size(225, 63);
            button2.TabIndex = 4;
            button2.Text = "LOG IN";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(206, 258);
            label1.Name = "label1";
            label1.Size = new Size(46, 31);
            label1.TabIndex = 5;
            label1.Text = "OR";
            // 
            // login_signin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(475, 480);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "login_signin";
            Text = "login_signin";
            Load += login_signin_Load;
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel panel1;
        private Panel panel2;
        private Button button1;
        private Button button2;
        private Panel panel3;
        private Label label1;
        private Panel panel4;
        private Button button3;
    }
}