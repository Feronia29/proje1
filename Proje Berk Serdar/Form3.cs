using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Microsoft.Data.SqlClient;

namespace Proje_Berk_Serdar
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        public static long tcno;
        public static string pin="";
        private void button1_Click(object sender, EventArgs e)
        {
            long x;
            if (long.TryParse(textBox1.Text, out x))
            {
                if (textBox1.Text.Length > 11)
                {
                    label5.Text = "T.C kimlik numarası 11 haneden fazla olamaz!";
                    return;
                }

                else if (textBox1.Text.Length < 11)
                {
                    label5.Text = "T.C kimlik numarası 11 haneden az olamaz!";
                    return;
                }
            }
            else
            {
                label5.Text = "T.C kimlik numarasında harf olamaz!";
                return;
            }


            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                label5.Text = "Lütfen boş alan bırakmayınız!";
            }

            else
            {
                if (textBox3.Text.Length == 11)
                {
                    tcno = Convert.ToInt64(textBox1.Text);
                    pin = textBox2.Text;
                    if (MessageBox.Show("Kaydınız Başarıyla tamamlandı!") == DialogResult.OK)
                    {
                        Form4 form = new Form4();
                        form.Show();
                        this.Hide();
                    }
                }
                else
                {
                    label5.Text = "Lütfen telefon numaranızı doğru giriniz!";
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
