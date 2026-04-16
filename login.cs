using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace projet
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pwd.UseSystemPasswordChar = !checkBox1.Checked;//to hide the password (le mettre sous forme de points))
        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            MessageBox.Show("Try 3 number", "Invalid data type",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (id.Text == "" || pwd.Text == "")
            {
                MessageBox.Show("Veuillez remplir les champs obligatoires!");
                return;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            login_signin f3 = new login_signin();
            f3.Show();
            this.Hide();
        }
    }
}
