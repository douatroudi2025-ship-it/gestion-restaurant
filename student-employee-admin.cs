using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace projet
{
    public partial class student_employee_admin : Form
    {
        public student_employee_admin()
        {
            InitializeComponent();


        }

        private void student_employee_admin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            login_signin f3 = new login_signin();
            f3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            login_signin f3 = new login_signin();
            f3.Show();
            this.Hide();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            login_admin f4 = new login_admin();
            f4.Show();
            this.Hide();
        }
    }
}
