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

namespace Proje_Berk_Serdar
{
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }
        int i = 0;
        int j = 0;
        int k = 0;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {


            if (comboBox1.Text == Form6.isim)
            {
                dataGridView1.Visible = true;
                dataGridView2.Visible = true;
                dataGridView3.Visible = true;

            }

            if (textBox2.Text != "")
            {
                dataGridView1.Rows.Add();
                dataGridView1.Rows[i].Cells["GeçmişHastalıklar"].Value = textBox2.Text;
                i++;

                textBox2.Clear();

            }
            if (textBox3.Text != "")
            {
                dataGridView2.Rows.Add();
                dataGridView2.Rows[j].Cells["YaklaşanAşılar"].Value = textBox3.Text;
                j++;

                textBox3.Clear();

            }
            if (textBox4.Text != "")
            {
                dataGridView3.Rows.Add();
                dataGridView3.Rows[k].Cells["YapılmışAşılar"].Value = textBox4.Text;
                k++;

                textBox4.Clear();
            }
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
            if (Convert.ToInt64(textBox1.Text) == Form3.tcno)
            {
                comboBox1.Items.Add(Form6.isim);
            }
        }
    }
}
