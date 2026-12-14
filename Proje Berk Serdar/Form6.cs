using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_Berk_Serdar

{
    public partial class Form6 : Form
    {
        public Form6()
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
        public static string isim = "";
        public static long yas ;
        public static string cins = "";
        public static string tur = "";
        public static string cinsiyet = "";


        public static string dosyayolu = "";
        int x;
        public bool imageUploaded = false;
        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Title = "Bir fotoğraf seçiniz!";
            openFileDialog1.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                dosyayolu = openFileDialog1.FileName;

                pictureBox3.Image = Image.FromFile(dosyayolu);
                imageUploaded = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                label4.Text = "İsim ve yaş kısmı boş bırakılamaz!";
                return;
            }
            if (int.TryParse(textBox1.Text, out x))
            {
                label4.Text = "İsimde sayı bulunamaz!";
                return;
            }
            else if (!int.TryParse(textBox2.Text, out x))
            {
                label4.Text = "Yaşta harf bulunamaz!";
                return;
            }
            else if(radioButton1.Checked == radioButton2.Checked)
            {
                label4.Text = "Lütfen cinsiyet seçiniz!";
                return;
            }
            else if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                label4.Text = "Lütfen cins ve tür seçeneğini boş bırakmayınız!";
                return;
            }
            if (!imageUploaded)
            {
                label4.Text = "Lütfen Resim Yükleyiniz!";
                return;
            }


            MessageBox.Show("Giriş Yaptiniz!", "Başarılı!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            label4.Text = "";
            isim = textBox1.Text;
            yas = Convert.ToInt64(textBox2.Text);
            cins = comboBox1.SelectedItem.ToString();
            tur = comboBox2.SelectedItem.ToString();
            byte[] fotograf = File.ReadAllBytes(dosyayolu);



            if (radioButton1.Checked == true) { cinsiyet = "Erkek"; } else { cinsiyet = "Dişi"; }
            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "INSERT INTO HayvanKayit (Hayvanİsim,HastaTc,HayvanYaş,HayvanCins,HayvanTür,HayvanCinsiyet,HayvanFoto) " +
                "VALUES (@isim,@tc,@yaş,@cins,@tür,@cinsiyet,@foto)", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", Form4.tcno);
            komut.Parameters.AddWithValue("@isim", isim);
            komut.Parameters.AddWithValue("@yaş", yas);
            komut.Parameters.AddWithValue("@cins", cins);
            komut.Parameters.AddWithValue("@tür", tur);
            komut.Parameters.AddWithValue("@cinsiyet", cinsiyet);
            komut.Parameters.AddWithValue("@foto", fotograf);

            komut.ExecuteNonQuery();

            Baglanti.baglanti.Close();
            textBox1.Clear();
            textBox2.Clear();
            comboBox1.Text = "";
            comboBox2.Text = "";
            label4.Text = "";
            pictureBox3.Image = null;

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Kedi")
            {
                comboBox2.Items.Clear();

                Baglanti.baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT KediCins FROM HayvanCins", Baglanti.baglanti);

                SqlDataReader reader = komut.ExecuteReader();

                while (reader.Read())
                {
                    comboBox2.Items.Add(reader["KediCins"].ToString());
                }
                reader.Close();
                Baglanti.baglanti.Close();
            }
            if (comboBox1.Text == "Köpek")
            {
                comboBox2.Items.Clear();

                Baglanti.baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT KöpekCins FROM HayvanCins", Baglanti.baglanti);

                SqlDataReader reader = komut.ExecuteReader();

                while (reader.Read())
                {
                    comboBox2.Items.Add(reader["KöpekCins"].ToString());
                }
                reader.Close();
                Baglanti.baglanti.Close();
            }
            if (comboBox1.Text == "Kuş")
            {
                comboBox2.Items.Clear();

                Baglanti.baglanti.Open();

                SqlCommand komut = new SqlCommand("SELECT KuşCins FROM HayvanCins", Baglanti.baglanti);

                SqlDataReader reader = komut.ExecuteReader();

                while (reader.Read())
                {
                    comboBox2.Items.Add(reader["KuşCins"].ToString());
                }
                reader.Close();
                Baglanti.baglanti.Close();
            }
        }
    }
}
