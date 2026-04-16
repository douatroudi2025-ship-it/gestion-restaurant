using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace projet
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void login_Click(object sender, EventArgs e)
        {
            if (name.Text == "" || id.Text == "" || email.Text == "" || pwd.Text == "" ||
                cpwd.Text == "")
            {
                MessageBox.Show("Veuillez remplir les champs obligatoires!");
                return;
            }
            if (pwd.Text != cpwd.Text)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas !",
                                "Erreur",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return;
            }
        }

        private void maskedTextBox2_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void id_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            MessageBox.Show("Try 3 number", "Invalid data type",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        }

        private void name_KeyPress(object sender, KeyPressEventArgs e)
        {
            //e.KeyChar contient le caractère exact tapé par l’utilisateur
            if (!Char.IsLetter(e.KeyChar) && !Char.IsControl(e.KeyChar))
            {
                MessageBox.Show("Try a letter",
                "Invalid data type",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                e.Handled = true; //Empêche l'écriture du caractère
            }
        }

        private void email_Leave(object sender, EventArgs e)
        {
            string mail = email.Text;
            // Expression régulière simple pour email
            //[^@\s] Tout caractère SAUF @ et espace // \. un vrai point
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(mail, pattern))
            {
                MessageBox.Show("It isn't the correct email format! \nPlease use: name@example.com",
                "Invalid Data Format",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
                email.Focus(); //Remet le curseur dans le champ
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pwd.UseSystemPasswordChar = !checkBox1.Checked;//to hide the password (le mettre sous forme de points))
            cpwd.UseSystemPasswordChar = !checkBox1.Checked;//to hide the password (le mettre sous forme de points))
        }

        private void button1_Click(object sender, EventArgs e)
        {
            login_signin f3 = new login_signin();
            f3.Show();
            this.Hide();
        }
    }
}
