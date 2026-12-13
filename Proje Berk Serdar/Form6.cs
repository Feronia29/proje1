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
        public static string isim = "";
        public static string yas = "";

        public static string tur = "";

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

                pictureBox2.Image = Image.FromFile(dosyayolu);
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
            if (!imageUploaded)
            {
                label4.Text = "Lütfen Resim Yükleyiniz!";
                return;
            }
            if (radioButton1.Checked)
            {
                tur = "Köpek";

            }
            else if (radioButton2.Checked)
            {
                tur = "Kedi";

            }
            else if (radioButton3.Checked)
            {
                tur = "Kuş";
            }
            else
            {
                label4.Text = "Tür kısmı boş bırakılamaz!";
                return;
            }
            MessageBox.Show("Kaydınız Yapıldı!");
            label4.Text = "";
            isim = textBox1.Text;
            yas = textBox2.Text;
            textBox1.Clear();
            textBox2.Clear();
            label4.Text = "";
            pictureBox2.Image = null;
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
