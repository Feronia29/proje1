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




            SqlCommand komut = new SqlCommand("SELECT Hayvanİsim FROM HayvanKayit WHERE HastaTc=@tc", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", Form4.tcno);

            SqlDataReader oku = komut.ExecuteReader();

            while (oku.Read())
            {
                comboBox1.Items.Add(oku["Hayvanİsim"].ToString());
            }
            oku.Close();

            Baglanti.baglanti.Close();



        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Baglanti.baglanti.Open();
            byte[] fotograf = null;

            SqlCommand komut = new SqlCommand("SELECT HayvanFoto from HayvanKayit WHERE HastaTc = @tc AND Hayvanİsim = @isim", Baglanti.baglanti);

            komut.Parameters.AddWithValue("@tc", Form4.tcno);
            komut.Parameters.AddWithValue("@isim", comboBox1.SelectedItem.ToString());

            SqlDataReader oku = komut.ExecuteReader();

            if ((oku.Read() && !oku.IsDBNull(0)))
            {
                fotograf = (byte[])oku["HayvanFoto"];

                using (MemoryStream ms = new MemoryStream(fotograf))
                {
                    pictureBox3.Image = Image.FromStream(ms);
                }
            }



            Baglanti.baglanti.Close();

            dataGridView1.Visible = true;
            dataGridView2.Visible = true;
            dataGridView3.Visible = true;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
