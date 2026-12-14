
using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Proje_Berk_Serdar
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public class Baglanti
        {
            public static SqlConnection baglanti = new SqlConnection(
                @"Data Source=localhost\SQLEXPRESS;
                Initial Catalog=KlinikVeri1;
                Integrated Security=True;
                TrustServerCertificate=True;");
        }

        public static long tcno, telno;
        public static string pin = "";

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                label5.Text = "Lütfen boş alan bırakmayınız!";
                return;
            }

            if (!long.TryParse(textBox1.Text, out tcno) ||
                textBox1.Text.Length != 11)
            {
                label5.Text = "T.C. kimlik numarası 11 rakamdan oluşmalıdır!";
                return;
            }

            if (!long.TryParse(textBox3.Text, out telno) ||
                textBox3.Text.Length != 11)
            {
                label5.Text = "Lütfen telefon numaranızı doğru giriniz!";
                return;
            }

            pin = textBox2.Text;

            SqlCommand komut = new SqlCommand(
                "INSERT INTO hasta (HastaTc,HastaPin,TelNo) VALUES (@tc,@pin,@no)", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", tcno);
            komut.Parameters.AddWithValue("@pin", pin);
            komut.Parameters.AddWithValue("@no", telno);

            Baglanti.baglanti.Open();

            komut.ExecuteNonQuery();

            Baglanti.baglanti.Close();

            komut.Dispose();

            MessageBox.Show("Kaydınız başarıyla tamamlandı!","Başarılı!",MessageBoxButtons.OK,MessageBoxIcon.Information);

            Form4 form = new Form4();
            form.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
