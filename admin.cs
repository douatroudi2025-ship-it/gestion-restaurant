using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
//using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace projet
{
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            student_employee_admin f4 = new student_employee_admin();
            f4.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnenregistrer_Click(object sender, EventArgs e)
        {
            bindingSource.EndEdit();
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
            adapter.Update(ds.Tables["Personnel"]);
            MessageBox.Show("la mise a jour a ete effectuée avec succes!!");

        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView2.AutoGenerateColumns = false;

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        { }
        SqlDataAdapter adapter = new SqlDataAdapter();
        DataSet ds = new DataSet();

        BindingSource bindingSource = new BindingSource();
        private void tabPage1_Enter(object sender, EventArgs e)//tabemployee
        { }

        private void tabPage2_Enter(object sender, EventArgs e)
        {
            string connectionstring = @"Data Source=localhost;Initial Catalog=gestion restaurant;Integrated Security=true;TrustServerCertificate=True; Encrypt=False";
            SqlConnection connection = new SqlConnection(connectionstring);
            connection.Open();
            connection.Close();
            try
            {
                string sql = "Select * From Personnel";
                adapter = new SqlDataAdapter(sql, connection);
                ds.Tables.Clear();
                adapter.Fill(ds, "Personnel");

                bindingSource.DataSource = ds.Tables["Personnel"];
                dataGridView1.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }

        private void panel1_Enter(object sender, EventArgs e)
        {

        }

        private void tabPage1_Enter_1(object sender, EventArgs e)
        {

        }



        private void tabPage3_Enter(object sender, EventArgs e)
        {
            string connectionstring = @"Data Source=localhost;Initial Catalog=gestion restaurant;Integrated Security=true;TrustServerCertificate=True; Encrypt=False";
            SqlConnection connection = new SqlConnection(connectionstring);
            connection.Open();
            connection.Close();
            try
            {
                string sql = "Select * From menu";
                adapter = new SqlDataAdapter(sql, connection);
                ds.Tables.Clear();
                adapter.Fill(ds, "menu");

                bindingSource.DataSource = ds.Tables["menu"];
                dataGridView2.DataSource = bindingSource;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }

        }

        private void dataGridView2_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage1;
        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            bindingSource.EndEdit();
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
            adapter.Update(ds.Tables["menu"]);
            MessageBox.Show("la mise a jour a ete effectuée avec succes!!");
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
