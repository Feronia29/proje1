using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;



namespace Proje_Berk_Serdar
{
    
    public partial class Form1 : Form
    {

        public Form1()
        {


            InitializeComponent();

            Baglanti.baglanti.Open();
            SqlCommand a = new SqlCommand (" Select * from hasta", Baglanti.baglanti);
            SqlDataReader oku=a.ExecuteReader ();
            while (oku.Read()) {}
            oku.Close();
            Baglanti.baglanti.Close();
        }
        public class Baglanti
        {
            public static SqlConnection baglanti = new SqlConnection(
                @"Data Source=localhost\SQLEXPRESS;
            Initial Catalog=KlinikVeri1;
            Integrated Security=True;
            TrustServerCertificate=True;");
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form4 form = new Form4();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3();
            form.Show();
            this.Hide();
        }
        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Programdaki tüm formlarý ve arka plan iþlemlerini tamamen sonlandýrýr
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form7 form = new Form7();
            form.Show();
            this.Hide();
        }
    }
}
