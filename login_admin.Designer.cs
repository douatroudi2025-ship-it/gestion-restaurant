namespace projet
{
    partial class login_admin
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
            button2 = new Button();
            panel1 = new Panel();
            button1 = new Button();
            checkBox1 = new CheckBox();
            pwd_admin = new MaskedTextBox();
            label3 = new Label();
            id_admin = new MaskedTextBox();
            label2 = new Label();
            panel2 = new Panel();
            label1 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(0, 0, 64);
            button2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            button2.ForeColor = SystemColors.Control;
            button2.Location = new Point(12, 11);
            button2.Margin = new Padding(3, 2, 3, 2);
            button2.Name = "button2";
            button2.Size = new Size(43, 38);
            button2.TabIndex = 2;
            button2.Text = "<-\r\n";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(pwd_admin);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(id_admin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(72, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(269, 316);
            panel1.TabIndex = 3;
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ControlDarkDark;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.FromArgb(0, 0, 64);
            button1.Location = new Point(81, 240);
            button1.Name = "button1";
            button1.Size = new Size(102, 43);
            button1.TabIndex = 6;
            button1.Text = "LOG IN";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(12, 203);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(103, 19);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "view password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // pwd_admin
            // 
            pwd_admin.BackColor = Color.Wheat;
            pwd_admin.Location = new Point(12, 165);
            pwd_admin.Name = "pwd_admin";
            pwd_admin.Size = new Size(241, 23);
            pwd_admin.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 136);
            label3.Name = "label3";
            label3.Size = new Size(59, 15);
            label3.TabIndex = 3;
            label3.Text = "password";
            // 
            // id_admin
            // 
            id_admin.BackColor = Color.Wheat;
            id_admin.Location = new Point(12, 96);
            id_admin.Mask = "000";
            id_admin.Name = "id_admin";
            id_admin.Size = new Size(241, 23);
            id_admin.TabIndex = 2;
            id_admin.MaskInputRejected += id_admin_MaskInputRejected;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(12, 69);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 1;
            label2.Text = "user_id";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.AppWorkspace;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(24, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(229, 35);
            panel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 8);
            label1.Name = "label1";
            label1.Size = new Size(202, 15);
            label1.TabIndex = 0;
            label1.Text = "RESTAURANT UNIVERSITAIRE IHEC";
            // 
            // login_admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(387, 340);
            Controls.Add(panel1);
            Controls.Add(button2);
            Name = "login_admin";
            Text = "login_admin";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button button2;
        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private Label label2;
        private MaskedTextBox id_admin;
        private Label label3;
        private MaskedTextBox pwd_admin;
        private CheckBox checkBox1;
        private Button button1;
    }
}