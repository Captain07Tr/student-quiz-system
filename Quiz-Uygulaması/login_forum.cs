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

namespace FinalProjesi
{
    public partial class login_forum: Form
    {

        public int kullanci_id;

        public login_forum()
        {
            InitializeComponent();
        }

       


        private void login_forum_Load(object sender, EventArgs e)
        {
            
            this.StartPosition = FormStartPosition.CenterScreen;
            label8.ForeColor = Color.White;
          

            label8.Text = "Bu uygulama, KPSS' ye çalışan öğrencilerin soruları daha kolay, düzenli ve hızlı \n" +
                "çözmesi için geliştirildi.\n" +
                "Uygulamamız sürekli geliştirilmektedir ve yakında yeni özelikler de eklenecektir.";

           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        /*Kayıt ol*/
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Boşsa kaydetme işlemini durdur
            }

            try
            {
                if (DbConnection.baglanti.State == System.Data.ConnectionState.Open)
                    DbConnection.baglanti.Close();

                SqlCommand cmd = new SqlCommand(
                    "dbo.sp_Kullanici_Ekle",
                    DbConnection.baglanti);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@adi", textBox1.Text);
                cmd.Parameters.AddWithValue("@sifre", textBox2.Text);

                DbConnection.baglanti.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Kayıt başarılı, hoş geldin", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (DbConnection.baglanti.State == System.Data.ConnectionState.Open)
                    DbConnection.baglanti.Close();
            }
        }




        /*Giriş yap     dbo.sp_Kullanici_Giris_Id */
        private void button2_Click(object sender, EventArgs e)
        {
            string adi = textBox1.Text.Trim();
            string sifre = textBox2.Text.Trim();

            // Boş bırakılmışsa uyar
            if (string.IsNullOrEmpty(adi) || string.IsNullOrEmpty(sifre))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifreyi girin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (DbConnection.baglanti.State == ConnectionState.Open)
                    DbConnection.baglanti.Close();

                SqlCommand cmd = new SqlCommand(
                    "dbo.sp_Kullanici_Giris_Id",
                    DbConnection.baglanti);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@adi", adi);
                cmd.Parameters.AddWithValue("@sifre", sifre);

                DbConnection.baglanti.Open();
                var result = cmd.ExecuteScalar(); // Tek değer alıyoruz
                DbConnection.baglanti.Close();

                if (result != null)
                {
                    int kullaniciId = Convert.ToInt32(result);

                    // Ana forma geç
                    Form1 frm = new Form1();
                    frm.kullanci_id = kullaniciId; // Ana formda kullanıcı ID
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
            finally
            {
                if (DbConnection.baglanti.State == ConnectionState.Open)
                    DbConnection.baglanti.Close();
            }

        }

        
        //misafir girişi 

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void login_forum_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
