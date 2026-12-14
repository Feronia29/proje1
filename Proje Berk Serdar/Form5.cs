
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
using System.IO;

namespace Proje_Berk_Serdar
{
    public partial class Form5 : Form
    {
        public Form5()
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

        private List<string> KayitlariGetir(string sorgu, string kolonAdi)
        {
            List<string> liste = new List<string>();

            SqlCommand komut = new SqlCommand(sorgu, Baglanti.baglanti);
            komut.Parameters.AddWithValue("@hayvanid", HayvanID);

            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                liste.Add(oku[kolonAdi].ToString());
            }

            oku.Close();
            komut.Dispose();

            return liste;
        }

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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form6 form = new Form6();
            form.Show();
            this.Hide();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Clear();

            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT Hayvanİsim FROM HayvanKayit WHERE HastaTc=@tc",
                Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", Form4.tcno);

            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                comboBox1.Items.Add(oku["Hayvanİsim"].ToString());
            }

            oku.Close();
            komut.Dispose();

            Baglanti.baglanti.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
                return;

            HayvanID = 0;

            byte[] fotograf = null;

            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "SELECT HayvanID, HayvanFoto FROM HayvanKayit " +
                "WHERE HastaTc=@tc AND Hayvanİsim=@isim",
                Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", Form4.tcno);
            komut.Parameters.AddWithValue("@isim", comboBox1.SelectedItem.ToString());

            SqlDataReader oku = komut.ExecuteReader();

            if (oku.Read())
            {
                HayvanID = Convert.ToInt32(oku["HayvanID"]);

                if (!oku.IsDBNull(oku.GetOrdinal("HayvanFoto")))
                {
                    fotograf = (byte[])oku["HayvanFoto"];
                }
            }

            oku.Close();
            komut.Dispose();

            Baglanti.baglanti.Close();

            if (pictureBox3.Image != null)
            {
                pictureBox3.Image.Dispose();
                pictureBox3.Image = null;
            }

            if (fotograf != null)
            {
                MemoryStream ms = new MemoryStream(fotograf);

                Image yuklenen = Image.FromStream(ms);

                pictureBox3.Image = new Bitmap(yuklenen);

                yuklenen.Dispose();
                ms.Close();
            }


            if (HayvanID != 0)
            {
                TabloyuYukle();
            }
            else
            {
                dataGridView1.DataSource = null;
            }

            dataGridView1.Visible = true;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
