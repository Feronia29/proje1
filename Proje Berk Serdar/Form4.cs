
using Microsoft.Data.SqlClient;
using System;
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

        private void button1_Click(object sender, EventArgs e)
        {
            // TC kontrolü
            if (!long.TryParse(textBox1.Text, out long x))
            {
                label3.Text = "T.C kimlik numarası sadece rakamlardan oluşmalıdır!";
                return;
            }

            if (textBox1.Text.Length != 11)
            {
                label3.Text = "T.C kimlik numarası 11 haneli olmalıdır!";
                return;
            }

            // PIN kontrolü
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                label3.Text = "Lütfen şifrenizi giriniz!";
                return;
            }

            try
            {
                using (SqlCommand komut = new SqlCommand(
                    "SELECT COUNT(*) FROM hasta WHERE HastaTc = @tc AND HastaPin = @pin",
                    Baglanti.baglanti))
                {
                    komut.Parameters.AddWithValue("@tc", x);
                    komut.Parameters.AddWithValue("@pin", textBox2.Text);

                    if (Baglanti.baglanti.State != System.Data.ConnectionState.Open)
                    {
                        Baglanti.baglanti.Open();
                    }

                    int sonuc = Convert.ToInt32(komut.ExecuteScalar());

                    if (sonuc > 0)
                    {
                        tcno = x;

                        MessageBox.Show(
                            "Giriş Yaptınız!",
                            "Başarılı!",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        Form5 form = new Form5();
                        form.Show();
                        this.Hide();
                    }
                    else
                    {
                        label3.Text = "Lütfen TC veya şifrenizi doğru giriniz!";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                if (Baglanti.baglanti.State == System.Data.ConnectionState.Open)
                {
                    Baglanti.baglanti.Close();
                }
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
