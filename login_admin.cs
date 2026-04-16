using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace projet
{
    public partial class login_admin : Form
    {
        public login_admin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (id_admin.Text == "" || pwd_admin.Text == "")
            {
                MessageBox.Show("Veuillez remplir les champs obligatoires!");
                return;
            }
            string id = id_admin.Text;
            string pwd = pwd_admin.Text;
            string connectionstring = @"Data Source=localhost;Initial Catalog=gestion restaurant;Integrated Security=true;TrustServerCertificate=True; Encrypt=False";
            SqlConnection connection = new SqlConnection(connectionstring);
            string sql = "SELECT role FROM utilisateur WHERE id = @id AND mot_passe = @pwd";

            SqlCommand cmd = new SqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@pwd", pwd);

            connection.Open();
            string role = cmd.ExecuteScalar()?.ToString();
            connection.Close();
            if (role == "Admin")
            {
                admin f4 = new admin();
                f4.Show();
                this.Hide();
            }

            else
            {
               
                MessageBox.Show("Accès refusé ! Identifiants incorrects.", "Erreur",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            student_employee_admin f = new student_employee_admin();
            f.Show();
            this.Hide();
        }

        private void id_admin_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            MessageBox.Show("Try 3 number", "Invalid data type",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            pwd_admin.UseSystemPasswordChar = !checkBox1.Checked;//to hide the password (le mettre sous forme de points))
        }
    }
}
