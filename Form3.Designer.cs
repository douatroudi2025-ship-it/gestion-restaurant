namespace projet
{
    partial class Form3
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
            label7 = new Label();
            label6 = new Label();
            name = new MaskedTextBox();
            email = new MaskedTextBox();
            label5 = new Label();
            label4 = new Label();
            cpwd = new MaskedTextBox();
            checkBox1 = new CheckBox();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            login = new Button();
            pwd = new MaskedTextBox();
            id = new MaskedTextBox();
            button1 = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(name);
            panel1.Controls.Add(email);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cpwd);
            panel1.Controls.Add(checkBox1);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(login);
            panel1.Controls.Add(pwd);
            panel1.Controls.Add(id);
            panel1.Location = new Point(63, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(342, 434);
            panel1.TabIndex = 1;
            panel1.Paint += panel1_Paint;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(40, 69);
            label7.Name = "label7";
            label7.Size = new Size(84, 20);
            label7.TabIndex = 14;
            label7.Text = "user_name";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(40, 125);
            label6.Name = "label6";
            label6.Size = new Size(58, 20);
            label6.TabIndex = 13;
            label6.Text = "user_id";
            // 
            // name
            // 
            name.BackColor = Color.Wheat;
            name.Location = new Point(34, 95);
            name.Name = "name";
            name.Size = new Size(265, 27);
            name.TabIndex = 12;
            name.KeyPress += name_KeyPress;
            // 
            // email
            // 
            email.BackColor = Color.Wheat;
            email.Location = new Point(34, 201);
            email.Name = "email";
            email.Size = new Size(265, 27);
            email.TabIndex = 11;
            email.Leave += email_Leave;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(40, 284);
            label5.Name = "label5";
            label5.Size = new Size(137, 20);
            label5.TabIndex = 10;
            label5.Text = "confirm_password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(40, 231);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 9;
            label4.Text = "password";
            // 
            // cpwd
            // 
            cpwd.BackColor = Color.Wheat;
            cpwd.Location = new Point(34, 307);
            cpwd.Name = "cpwd";
            cpwd.Size = new Size(265, 27);
            cpwd.TabIndex = 8;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Segoe UI", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox1.Location = new Point(40, 340);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(116, 21);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "view password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.AppWorkspace;
            panel2.Controls.Add(label3);
            panel2.Location = new Point(40, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(252, 26);
            panel2.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(15, 9);
            label3.Name = "label3";
            label3.Size = new Size(220, 17);
            label3.TabIndex = 5;
            label3.Text = "RESTAURANT UNIVERSITAIRE IHEC";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(40, 178);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 4;
            label2.Text = "email";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(34, 69);
            label1.Name = "label1";
            label1.Size = new Size(0, 23);
            label1.TabIndex = 3;
            label1.Click += label1_Click;
            // 
            // login
            // 
            login.BackColor = SystemColors.ControlDarkDark;
            login.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            login.ForeColor = Color.FromArgb(0, 0, 64);
            login.Location = new Point(99, 381);
            login.Name = "login";
            login.Size = new Size(131, 41);
            login.TabIndex = 2;
            login.Text = "LOG IN";
            login.UseVisualStyleBackColor = false;
            login.Click += login_Click;
            // 
            // pwd
            // 
            pwd.BackColor = Color.Wheat;
            pwd.Location = new Point(34, 254);
            pwd.Name = "pwd";
            pwd.Size = new Size(265, 27);
            pwd.TabIndex = 1;
            pwd.MaskInputRejected += maskedTextBox2_MaskInputRejected;
            // 
            // id
            // 
            id.BackColor = Color.Wheat;
            id.Location = new Point(34, 148);
            id.Mask = "000";
            id.Name = "id";
            id.Size = new Size(265, 27);
            id.TabIndex = 0;
            id.MaskInputRejected += id_MaskInputRejected;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(0, 0, 64);
            button1.Font = new Font("Simple Indust Shaded", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            button1.ForeColor = SystemColors.Control;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(50, 40);
            button1.TabIndex = 15;
            button1.Text = "<-\r\n";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(0, 0, 64);
            ClientSize = new Size(468, 469);
            Controls.Add(button1);
            Controls.Add(panel1);
            Name = "Form3";
            Text = "Form3";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private CheckBox checkBox1;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button login;
        private MaskedTextBox pwd;
        private MaskedTextBox id;
        private Label label7;
        private Label label6;
        private MaskedTextBox name;
        private MaskedTextBox email;
        private Label label5;
        private Label label4;
        private MaskedTextBox cpwd;
        private Button button1;
    }
}