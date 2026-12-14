using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_Berk_Serdar
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        public static long tcno;
        public class Baglanti
        {
            public static SqlConnection baglanti = new SqlConnection(
                @"Data Source=localhost\SQLEXPRESS;
            Initial Catalog=KlinikVeri1;
            Integrated Security=True;
            TrustServerCertificate=True;");
        }
        SqlCommand komut = new SqlCommand("SELECT COUNT(*) FROM hasta WHERE HastaTc = @tc AND HastaPin = @pin", Baglanti.baglanti);

        private void button1_Click(object sender, EventArgs e)
        {
            tcno = Convert.ToInt64(textBox1.Text);
            komut.Parameters.AddWithValue("@tc", textBox1.Text);
            komut.Parameters.AddWithValue("@pin", textBox2.Text);

            Baglanti.baglanti.Open();

            int sonuc = Convert.ToInt32(komut.ExecuteScalar());

            Baglanti.baglanti.Close();

            long x;
            if (long.TryParse(textBox1.Text, out x))
            {
                if (textBox1.Text.Length > 11)
                {
                    label3.Text = "T.C kimlik numarası 11 haneden fazla olamaz!";
                }
                else if (textBox1.Text.Length < 11)
                {
                    label3.Text = "T.C kimlik numarası 11 haneden az olamaz!";
                }
                else if (sonuc>0)
                {
                    if (MessageBox.Show("Giriş Yaptiniz!","Başarılı!", MessageBoxButtons.OK, MessageBoxIcon.Information) == DialogResult.OK)
                    {
                        Form5 form = new Form5();
                        form.Show();
                        this.Hide();
                    }
                }
                else if (sonuc<=0)
                {
                    label3.Text = "Lütfen tc veya şifrenizi doğru giriniz!";
                }
            }
            else
            {
                label3.Text = "T.C kimlik numarasında harf olamaz!";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {

        }
    }
}
