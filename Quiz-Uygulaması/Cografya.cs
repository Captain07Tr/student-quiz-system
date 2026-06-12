using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProjesi
{
    public partial class Cografya: Form
    {
        int secilenDersId;
        public Cografya(int _secilenDersId)
        {
            InitializeComponent();
            secilenDersId = _secilenDersId;

        }

        private void Cografya_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;

            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "dbo.sp_Konular_Derse_Gore",
                    DbConnection.baglanti);

                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                da.SelectCommand.Parameters.Add("@d_id", System.Data.SqlDbType.Int).Value = secilenDersId;

                DataTable dt = new DataTable();
                da.Fill(dt);

                listBox1.DataSource = dt;
                listBox1.DisplayMember = "konu_adi";
                listBox1.ValueMember = "konu_id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int secilenKonuId = Convert.ToInt32(listBox1.SelectedValue);
            sorular sf = new sorular(secilenKonuId);
            sf.Show();
            sf.Owner = this;
        }

        private void Cografya_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string url = "https://youtu.be/G1bNjmmNTk0?si=UIwXqUuq7ZHJoZb2";
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sayfa açılamadı: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Cografya";
            frm.Show();
        }
    }
}
