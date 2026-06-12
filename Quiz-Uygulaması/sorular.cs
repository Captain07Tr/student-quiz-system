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
using System.Data.Common;
using System.Linq.Expressions;


namespace FinalProjesi
{
    public partial class sorular: Form
    {

        int konu_id;
        int kullanici_id;
        DataTable dtSorular;
        int index = 0;
        string dogru_cevab;
        Boolean Cevab_verildi = false;
        int dogru = 0;
        int yanlis = 0;

        public sorular(int _konuid)
        {
            InitializeComponent();
            konu_id = _konuid;
            
        }

        
        void TimerDurdur()
        {
            timer1.Stop();
            timer1.Enabled = false;
        }


        void SoruyuGoster()
        {
            timer1.Stop();
            kalansaniye = 25;
            progressBar1.Value = 0;
            timer1.Start();


            SqlCommand cmd = new SqlCommand(
                "dbo.sp_Sinav_Sonuclari_Guncelle",
                DbConnection.baglanti);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@d", dogru);
            cmd.Parameters.AddWithValue("@y", yanlis);
            cmd.Parameters.AddWithValue("@kid", kullanici_id);


            

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;

            Cevab_verildi = false;

            button1.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;

            if (index >= dtSorular.Rows.Count)
            {
                MessageBox.Show("Test Bitti");

                Form1 frm = (Form1)this.Owner;
                frm.DogruSayisi += dogru;
                frm.YanlisSayisi += yanlis;

                this.Close();
                return;
            }

            richTextBox1.Text = dtSorular.Rows[index]["soru_metni"].ToString();
            button1.Text = dtSorular.Rows[index]["secenekA"].ToString();
            button2.Text = dtSorular.Rows[index]["senecekB"].ToString();
            button3.Text = dtSorular.Rows[index]["secenekC"].ToString();
            button4.Text = dtSorular.Rows[index]["secenekD"].ToString();

            label4.Text = dtSorular.Rows[index]["ipucu"].ToString();
            label4.Visible = false;
            dogru_cevab = dtSorular.Rows[index]["dogru_cevab"].ToString().Trim().ToUpper();
        }


       





        void ButonlariSifirla()
        {
            Cevab_verildi = false;

            button1.BackColor = DefaultBackColor;
            button2.BackColor = DefaultBackColor;
            button3.BackColor = DefaultBackColor;
            button4.BackColor = DefaultBackColor;
        }


        void SonrakiSoru()
        {
            index++;     // 🔴 BU YOKSA HİÇ GEÇMEZ
            Cevab_verildi = false;  // 🔴 BU YOKSA TIKLANMAZ

            // Buton renklerini sıfırla
            button1.BackColor = DefaultBackColor;
            button2.BackColor = DefaultBackColor;
            button3.BackColor = DefaultBackColor;
            button4.BackColor = DefaultBackColor;

            SoruyuGoster();        // yeni soruyu getir
        }

        private void sorular_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;


            SqlDataAdapter da = new SqlDataAdapter(
         "dbo.sp_Sorular_Konuya_Gore_i",
         DbConnection.baglanti);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            da.SelectCommand.Parameters.Add("@k_id", System.Data.SqlDbType.Int).Value = konu_id;/*deiştim*/

            dtSorular = new DataTable();
            da.Fill(dtSorular);

            if (dtSorular.Rows.Count > 0)
                SoruyuGoster();
            else
                MessageBox.Show("Bu konuda soru yok!");


            progressBar1.Value = 25;
        }


 
        private void button1_Click(object sender, EventArgs e)
        {
            index++;  
            timer1.Stop();

            ButonlariSifirla();

            if (Cevab_verildi) return;
            Cevab_verildi = true;

            Button tiklanan = sender as Button;

            string secilen = "";

            if (tiklanan == button1) secilen = "A";
            else if (tiklanan == button2) secilen = "B";
            else if (tiklanan == button3) secilen = "C";
            else if (tiklanan == button4) secilen = "D";

            if (secilen == dogru_cevab)
            {
                tiklanan.BackColor = Color.Green;
                dogru++;
            }
            else
            {
                tiklanan.BackColor = Color.Red;
                yanlis++;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            index++;
            
            timer1.Stop();
            ButonlariSifirla();


            if (Cevab_verildi) return;
            Cevab_verildi = true;

            Button tiklanan = sender as Button;

            string secilen = "";

            if (tiklanan == button1) secilen = "A";
            else if (tiklanan == button2) secilen = "B";
            else if (tiklanan == button3) secilen = "C";
            else if (tiklanan == button4) secilen = "D";

            if (secilen == dogru_cevab)
            {
                tiklanan.BackColor = Color.Green;
                dogru++;
            }
            else
            {
                tiklanan.BackColor = Color.Red;
                yanlis++;


            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            index++;
          

            timer1.Stop();

            ButonlariSifirla();


            if (Cevab_verildi) return;
            Cevab_verildi = true;

            Button tiklanan = sender as Button;

            string secilen = "";

            if (tiklanan == button1) secilen = "A";
            else if (tiklanan == button2) secilen = "B";
            else if (tiklanan == button3) secilen = "C";
            else if (tiklanan == button4) secilen = "D";

            if (secilen == dogru_cevab)
            {
                tiklanan.BackColor = Color.Green;
                dogru++;
            }
            else
            {
                tiklanan.BackColor = Color.Red;
                yanlis++;


            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            index++;
           

            timer1.Stop();
            ButonlariSifirla();


            if (Cevab_verildi) return;
            Cevab_verildi = true;

            Button tiklanan = sender as Button;

            string secilen = "";

            if (tiklanan == button1) secilen = "A";
            else if (tiklanan == button2) secilen = "B";
            else if (tiklanan == button3) secilen = "C";
            else if (tiklanan == button4) secilen = "D";

            if (secilen == dogru_cevab)
            {
                tiklanan.BackColor = Color.Green;
                dogru++;
            }
            else
            {
                tiklanan.BackColor = Color.Red;
                yanlis++;


            }
        }

        private void sorular_FormClosing(object sender, FormClosingEventArgs e)
        {
           // Application.Exit();
           if(this.Owner != null)
            {
                this.Owner.Show();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
            TimerDurdur();
            
            

        }

        private void button6_Click(object sender, EventArgs e)
        {
            label4.Visible = true;
        }
        int kalansaniye = 25;
        private void timer1_Tick(object sender, EventArgs e)
        {


            kalansaniye--;
            progressBar1.Value = kalansaniye;

            if (kalansaniye <= 0)
            {
                timer1.Stop();
                MessageBox.Show("Süre doldu, soru geçiliyor.","Bilgi",MessageBoxButtons.OK,MessageBoxIcon.Information);
                index++;
                SoruyuGoster();
            }


        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            ButonlariSifirla();
            index++;

            

            



            if(index >= dtSorular.Rows.Count)
            {
                testbittiforum frm = new testbittiforum();
                
                frm.Owner = this.Owner;
                frm.ShowDialog();
                
                this.Hide();
                
                return;
            }

            SoruyuGoster();

            kalansaniye = 25;
            progressBar1.Value = 25;
            timer1.Stop();
            timer1.Start();


        }
    }
}
