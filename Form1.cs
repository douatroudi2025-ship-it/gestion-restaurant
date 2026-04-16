using static System.Windows.Forms.DataFormats;

namespace projet
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            pictureBox1.Image = Properties.Resources.a;
        }


        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            student_employee_admin f2 = new student_employee_admin();
            f2.Show();
            this.Hide();
        }
    }
}
