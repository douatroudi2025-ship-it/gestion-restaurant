namespace projet
{
    partial class admin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(admin));
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            panel2 = new Panel();
            btnlogout = new Button();
            label1 = new Label();
            button1 = new Button();
            label3 = new Label();
            panel1 = new Panel();
            tabPage2 = new TabPage();
            dataGridView1 = new DataGridView();
            label5 = new Label();
            label2 = new Label();
            btnenregistrer = new Button();
            button3 = new Button();
            tabPage3 = new TabPage();
            dataGridView2 = new DataGridView();
            label6 = new Label();
            button5 = new Button();
            label4 = new Label();
            btnsave = new Button();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            panel2.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(395, 350);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.FromArgb(0, 0, 64);
            tabPage1.Controls.Add(panel2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(panel1);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(387, 322);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "page principale";
            tabPage1.Click += tabPage1_Click;
            tabPage1.Enter += tabPage1_Enter_1;
            // 
            // panel2
            // 
            panel2.BackColor = Color.DarkGoldenrod;
            panel2.Controls.Add(btnlogout);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(button1);
            panel2.Location = new Point(75, 195);
            panel2.Name = "panel2";
            panel2.Size = new Size(239, 57);
            panel2.TabIndex = 4;
            panel2.Paint += panel2_Paint_1;
            // 
            // btnlogout
            // 
            btnlogout.BackgroundImage = (Image)resources.GetObject("btnlogout.BackgroundImage");
            btnlogout.Location = new Point(184, 8);
            btnlogout.Name = "btnlogout";
            btnlogout.Size = new Size(37, 32);
            btnlogout.TabIndex = 4;
            btnlogout.UseVisualStyleBackColor = true;
            btnlogout.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 20.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 0, 64);
            label1.Location = new Point(31, 8);
            label1.Name = "label1";
            label1.Size = new Size(105, 32);
            label1.TabIndex = 1;
            label1.Text = "Logout";
            label1.Click += label1_Click_1;
            // 
            // button1
            // 
            button1.BackgroundImage = (Image)resources.GetObject("button1.BackgroundImage");
            button1.Location = new Point(157, 56);
            button1.Name = "button1";
            button1.Size = new Size(37, 10);
            button1.TabIndex = 3;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(89, 45);
            label3.Name = "label3";
            label3.Size = new Size(207, 72);
            label3.TabIndex = 2;
            label3.Text = "          Only \n  delicious food \n";
            label3.Click += label3_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.DarkGoldenrod;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(669, 33);
            panel1.TabIndex = 1;
            panel1.Enter += panel1_Enter;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.FromArgb(0, 0, 64);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(btnenregistrer);
            tabPage2.Controls.Add(button3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(387, 322);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Employee";
            tabPage2.Click += tabPage2_Click;
            tabPage2.Enter += tabPage2_Enter;
            // 
            // dataGridView1
            // 
            dataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(6, 83);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(365, 179);
            dataGridView1.TabIndex = 20;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlLightLight;
            label5.Location = new Point(340, 57);
            label5.Name = "label5";
            label5.Size = new Size(44, 21);
            label5.TabIndex = 19;
            label5.Text = "save";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.White;
            label2.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 0, 64);
            label2.Location = new Point(67, 277);
            label2.Name = "label2";
            label2.Size = new Size(244, 30);
            label2.TabIndex = 4;
            label2.Text = "Employee Management";
            // 
            // btnenregistrer
            // 
            btnenregistrer.BackgroundImage = (Image)resources.GetObject("btnenregistrer.BackgroundImage");
            btnenregistrer.Location = new Point(343, 17);
            btnenregistrer.Name = "btnenregistrer";
            btnenregistrer.Size = new Size(38, 37);
            btnenregistrer.TabIndex = 3;
            btnenregistrer.UseVisualStyleBackColor = true;
            btnenregistrer.Click += btnenregistrer_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(0, 0, 64);
            button3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            button3.ForeColor = SystemColors.Control;
            button3.Location = new Point(5, 17);
            button3.Margin = new Padding(3, 2, 3, 2);
            button3.Name = "button3";
            button3.Size = new Size(43, 38);
            button3.TabIndex = 2;
            button3.Text = "<-\r\n";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(0, 0, 64);
            tabPage3.Controls.Add(dataGridView2);
            tabPage3.Controls.Add(label6);
            tabPage3.Controls.Add(button5);
            tabPage3.Controls.Add(label4);
            tabPage3.Controls.Add(btnsave);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.RightToLeft = RightToLeft.Yes;
            tabPage3.Size = new Size(387, 322);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Menu";
            tabPage3.Enter += tabPage3_Enter;
            // 
            // dataGridView2
            // 
            dataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(11, 105);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.Size = new Size(360, 150);
            dataGridView2.TabIndex = 19;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick_2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ControlLightLight;
            label6.Location = new Point(327, 58);
            label6.Name = "label6";
            label6.Size = new Size(44, 21);
            label6.TabIndex = 18;
            label6.Text = "save";
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(0, 0, 64);
            button5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 178);
            button5.ForeColor = SystemColors.Control;
            button5.Location = new Point(8, 17);
            button5.Margin = new Padding(3, 2, 3, 2);
            button5.Name = "button5";
            button5.Size = new Size(56, 37);
            button5.TabIndex = 16;
            button5.Text = "->";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.White;
            label4.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(0, 0, 64);
            label4.Location = new Point(92, 268);
            label4.Name = "label4";
            label4.Size = new Size(209, 30);
            label4.TabIndex = 6;
            label4.Text = "Menu de la semaine";
            label4.Click += label4_Click;
            // 
            // btnsave
            // 
            btnsave.BackgroundImage = (Image)resources.GetObject("btnsave.BackgroundImage");
            btnsave.Location = new Point(330, 18);
            btnsave.Name = "btnsave";
            btnsave.Size = new Size(41, 37);
            btnsave.TabIndex = 4;
            btnsave.UseVisualStyleBackColor = true;
            btnsave.Click += btnsave_Click;
            // 
            // admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(387, 340);
            Controls.Add(tabControl1);
            Name = "admin";
            Text = "interface admin";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Panel panel1;
        private TabPage tabPage3;
        private Label label1;
        private Label label3;
        private Panel panel2;
        private Button button1;
        private Button btnlogout;
        private Button button3;
        private Label label2;
        private Button btnenregistrer;
        private Button btnsave;
        private Label label4;
        private Button button5;
        private Label label6;
        private Label label5;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
    }
}