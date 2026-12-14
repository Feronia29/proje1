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
using static System.Windows.Forms.DataFormats;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void button2_Click(object sender, EventArgs e)
        {
            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand(
                "INSERT INTO HayvanHastalik (GecmisHastalik,YaklasanAsilar,GecmisAsilar,HayvanID) " +
                "VALUES (@gecmishastalik,@yaklasanasilar,@gecmisasilar,@hayvanid)", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@gecmishastalik", textBox2.Text);
            komut.Parameters.AddWithValue("@yaklasanasilar", textBox3.Text);
            komut.Parameters.AddWithValue("@gecmisasilar", textBox4.Text);
            komut.Parameters.AddWithValue("@hayvanid", HayvanID);

            komut.ExecuteNonQuery();

            Baglanti.baglanti.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {



        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            HayvanID = 0;

            long tcno = Convert.ToInt64(textBox1.Text);


            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand("SELECT HayvanID FROM HayvanKayit " +
                "WHERE HastaTc = @tc AND Hayvanİsim = @isim", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", tcno);
            komut.Parameters.AddWithValue("@isim", comboBox1.SelectedItem.ToString());

            object sonuc = komut.ExecuteScalar();
            if (sonuc != null)
            {
                HayvanID = Convert.ToInt32(sonuc);
            }

            //idyi aldık şimdi hastalıklar gözüksün

            SqlCommand cmd = new SqlCommand("SELECT GecmisHastalik,YaklasanAsilar,GecmisAsilar FROM HayvanHastalik WHERE HayvanID=@hayvanid", Baglanti.baglanti);

            cmd.Parameters.AddWithValue("@hayvanid", HayvanID);

            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable tablo = new DataTable();

            adapter.Fill(tablo);

            dataGridView1.DataSource = tablo;


            Baglanti.baglanti.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            if (textBox1.Text == "")
            {
                comboBox1.Items.Clear();
                return;
            }

            comboBox1.Items.Clear();
            long tcno = Convert.ToInt64(textBox1.Text);


            Baglanti.baglanti.Open();

            SqlCommand komut = new SqlCommand("SELECT Hayvanİsim FROM HayvanKayit WHERE HastaTc=@tc", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", tcno);

            SqlDataReader reader = komut.ExecuteReader();

            while (reader.Read())
            {
                comboBox1.Items.Add(reader["Hayvanİsim"].ToString());
            }
            reader.Close();
            Baglanti.baglanti.Close();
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
