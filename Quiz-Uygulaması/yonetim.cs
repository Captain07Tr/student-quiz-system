using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
using System.Diagnostics;

namespace FinalProjesi
{
    public partial class yonetim: Form
    {
        
        public int kullanci_id { get; set; }
        
       
        public yonetim()
        {
            InitializeComponent();
        }

        void DersleriGetir()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "Dersleri_Getir_g",
                DbConnection.baglanti);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBox2.DisplayMember = "ders_adi";
            comboBox2.ValueMember = "ders_id";
            comboBox2.DataSource = dt;

            comboBox2.SelectedIndex = -1; // ilk başta boş dursun
        }


        void DenemeleriGetir()
        {
            
                SqlDataAdapter da = new SqlDataAdapter(
                    "Denemeleri_Getir_g",
                    DbConnection.baglanti);

                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox3.DisplayMember = "DenemeID";  // Veritabanından aldığımız alias
                comboBox3.ValueMember = "DenemeID";
                comboBox3.DataSource = dt;

                comboBox3.SelectedIndex = -1; // İlk başta boş dursun
            
        }





        void DersToplamSoruGetir(int dersId)
        {
            SqlCommand cmd = new SqlCommand(
                "dbo.sp_Ders_Toplam_Soruu",
                DbConnection.baglanti);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ders_id", dersId);

            DbConnection.baglanti.Open();

            object sonuc = cmd.ExecuteScalar();

            DbConnection.baglanti.Close();

            int toplam = 0;
            if (sonuc != null && sonuc != DBNull.Value)
                toplam = Convert.ToInt32(sonuc);

            label6.Text = "Toplam Soru: " + toplam;
        }



        void ListeyiDoldur(int konuId)
        {
            listView1.Items.Clear();
           
            SqlCommand cmd = new SqlCommand(
                "sp_Konu_Dogru_Cevap_Listesi_Getir",
                DbConnection.baglanti);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@konuId", konuId);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                ListViewItem item = new ListViewItem(row["ders_adi"].ToString());
                item.SubItems.Add(row["konu_adi"].ToString());
                item.SubItems.Add(row["soru_no"].ToString());
                item.SubItems.Add(row["dogru_cevab"].ToString());

                listView1.Items.Add(item);
            }
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void yonetim_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void yonetim_Load(object sender, EventArgs e)
        {
            comboBox1.DataSource = null;
            comboBox2.DataSource = null;
            this.StartPosition = FormStartPosition.CenterScreen;

            DenemeleriGetir();

            SqlDataAdapter da = new SqlDataAdapter("konulari_getir", DbConnection.baglanti);
            DataTable dt = new DataTable();
            da.Fill(dt);

            comboBox1.DisplayMember = "konu_adi";
            comboBox1.ValueMember = "konu_id";
            comboBox1.DataSource = dt;

            listView1.Items.Clear();
            listView1.View = View.Details;
            listView1.Columns.Clear();

            listView1.Columns.Add("Ders", 120);
            listView1.Columns.Add("Konu", 120);
            listView1.Columns.Add("Soru No", 80);
            listView1.Columns.Add("Doğru Cevap", 100);


            label7.Visible = false;
            label8.Visible = false;
            /*Toplam soru sayısını gösterme */

            DersleriGetir();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
                return;
            int konuId = Convert.ToInt32(comboBox1.SelectedValue);

            ListeyiDoldur(konuId);
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1)
                return;

            int dersId = Convert.ToInt32(comboBox2.SelectedValue);
            DersToplamSoruGetir(dersId);

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (comboBox3.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen bir deneme seçin!");
                return;
            }

            int secilenDenemeId = Convert.ToInt32(comboBox3.SelectedValue);

            using (SqlCommand cmd = new SqlCommand("dbo.sp_Kullanici_Deneme_Sonuclari_i_g", DbConnection.baglanti))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@kullanci_id", kullanci_id); 
                cmd.Parameters.AddWithValue("@denemeid", secilenDenemeId);

                DbConnection.baglanti.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    label7.Visible = true;
                    label8.Visible = true;
                    label7.Text = "Doğru: " + dr["dogru_sayisi"].ToString();
                    label8.Text = "Yanlış: " + dr["yalnis_sayisi"].ToString();
                }
                else
                {
                    label7.Visible = true;
                    label8.Visible = true;
                    label7.Text = "Doğru: 0";
                    label8.Text = "Yanlış: 0";
                }
                DbConnection.baglanti.Close();
            }



        }
            

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}
