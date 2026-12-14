
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Proje_Berk_Serdar
{
    public partial class Form8 : Form
    {
        public Form8()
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

        int HayvanID = 0;

        // Seçilen hayvanın kayıtlarını getirir.
        private List<string> KayitlariGetir(string sorgu, string kolonAdi)
        {
            List<string> liste = new List<string>();

            SqlCommand komut = new SqlCommand(sorgu, Baglanti.baglanti);
            komut.Parameters.AddWithValue("@hayvanid", HayvanID);

            SqlDataReader reader = komut.ExecuteReader();

            while (reader.Read())
            {
                liste.Add(reader[kolonAdi].ToString());
            }

            reader.Close();
            komut.Dispose();

            return liste;
        }

        // Üç tabloyu üç ayrı sütunda gösterir.
        private void TabloyuYukle()
        {
            if (HayvanID == 0)
                return;

            Baglanti.baglanti.Open();

            List<string> hastaliklar = KayitlariGetir(
                "SELECT HastalikAdi FROM GecmisHastaliklar WHERE HayvanID=@hayvanid",
                "HastalikAdi");

            List<string> yaklasanAsilar = KayitlariGetir(
                "SELECT AsiAdi FROM YaklasanAsilar WHERE HayvanID=@hayvanid",
                "AsiAdi");

            List<string> gecmisAsilar = KayitlariGetir(
                "SELECT AsiAdi FROM GecmisAsilar WHERE HayvanID=@hayvanid",
                "AsiAdi");

            Baglanti.baglanti.Close();

            DataTable tablo = new DataTable();

            tablo.Columns.Add("Geçmiş Hastalıklar");
            tablo.Columns.Add("Yaklaşan Aşılar");
            tablo.Columns.Add("Geçmiş Aşılar");

            int satirSayisi = Math.Max(
                Math.Max(hastaliklar.Count, yaklasanAsilar.Count),
                gecmisAsilar.Count);

            for (int i = 0; i < satirSayisi; i++)
            {
                tablo.Rows.Add(
                    i < hastaliklar.Count ? hastaliklar[i] : "",
                    i < yaklasanAsilar.Count ? yaklasanAsilar[i] : "",
                    i < gecmisAsilar.Count ? gecmisAsilar[i] : ""
                );
            }

            dataGridView1.AutoGenerateColumns = true;
            dataGridView1.DataSource = tablo;
        }

        // Veritabanına kayıt ekler.
        private void KayitEkle(string sorgu, string kayit)
        {
            SqlCommand komut = new SqlCommand(sorgu, Baglanti.baglanti);

            komut.Parameters.AddWithValue("@ad", kayit.Trim());
            komut.Parameters.AddWithValue("@hayvanid", HayvanID);

            komut.ExecuteNonQuery();
            komut.Dispose();
        }

        // Kaydet butonu
        private void button2_Click(object sender, EventArgs e)
        {
            if (HayvanID == 0)
            {
                MessageBox.Show("Önce bir hayvan seçmelisiniz!");
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text) &&
                string.IsNullOrWhiteSpace(textBox3.Text) &&
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Lütfen en az bir alanı doldurun!");
                return;
            }

            Baglanti.baglanti.Open();

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                KayitEkle(
                    "INSERT INTO GecmisHastaliklar (HastalikAdi, HayvanID) VALUES (@ad, @hayvanid)",
                    textBox2.Text);
            }

            if (!string.IsNullOrWhiteSpace(textBox3.Text))
            {
                KayitEkle(
                    "INSERT INTO YaklasanAsilar (AsiAdi, HayvanID) VALUES (@ad, @hayvanid)",
                    textBox3.Text);
            }

            if (!string.IsNullOrWhiteSpace(textBox4.Text))
            {
                KayitEkle(
                    "INSERT INTO GecmisAsilar (AsiAdi, HayvanID) VALUES (@ad, @hayvanid)",
                    textBox4.Text);
            }

            Baglanti.baglanti.Close();

            TabloyuYukle();

            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();

            MessageBox.Show("Kayıtlar başarıyla eklendi!");
        }

        // Hayvan seçildiğinde HayvanID bulur.
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            if (!long.TryParse(textBox1.Text, out long tcno))
                return;

            HayvanID = 0;
            dataGridView1.DataSource = null;

            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT HayvanID FROM HayvanKayit WHERE HastaTc=@tc AND Hayvanİsim=@isim",
                Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", tcno);
            komut.Parameters.AddWithValue("@isim", comboBox1.SelectedItem.ToString());

            object sonuc = komut.ExecuteScalar();

            komut.Dispose();
            Baglanti.baglanti.Close();

            if (sonuc != null && sonuc != DBNull.Value)
            {
                HayvanID = Convert.ToInt32(sonuc);
                TabloyuYukle();
            }
        }

        // TC girildiğinde o kişiye ait hayvanları getirir.
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            HayvanID = 0;
            dataGridView1.DataSource = null;

            if (textBox1.Text.Length != 11 ||
                !long.TryParse(textBox1.Text, out long tcno))
            {
                return;
            }

            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT Hayvanİsim FROM HayvanKayit WHERE HastaTc=@tc",
                Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", tcno);

            SqlDataReader reader = komut.ExecuteReader();

            while (reader.Read())
            {
                comboBox1.Items.Add(reader["Hayvanİsim"].ToString());
            }

            reader.Close();
            komut.Dispose();

            Baglanti.baglanti.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }
    }
}
