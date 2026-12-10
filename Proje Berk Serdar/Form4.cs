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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            long x;
            if (long.TryParse(textBox1.Text, out x))
            {
                if (textBox1.Text.Length > 11)
                {
                    label1.Text = "T.C kimlik numarası 11 haneden fazla olamaz!";
                }
                else if (textBox1.Text.Length < 11)
                {
                    label1.Text = "T.C kimlik numarası 11 haneden az olamaz!";
                }
                else if (Convert.ToInt64(textBox1.Text) == Form3.tcno && textBox2.Text == Form3.pin)
                {
                    if (MessageBox.Show("Giriş Yaptiniz!") == DialogResult.OK)
                    {
                        Form5 form = new Form5();
                        form.Show();
                        this.Hide();
                    }
                }
                else if (textBox2.Text != Form3.pin)
                {
                    label1.Text = "Lütfen şifrenizi doğru giriniz!";
                }
            }
            else
            {
                label1.Text = "T.C kimlik numarasında harf olamaz!";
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
