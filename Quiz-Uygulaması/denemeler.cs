using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProjesi
{
    public partial class denemeler: Form
    {
        public int denemeId;
        public DataTable dtSorular;
        public int index = 0;
        public string dogru_cevap;
        public bool cevapVerildi = false;
        int dogru = 0;
        int yanlis = 0;
        public denemeler(int denemeId)
        {
            InitializeComponent();
            this.denemeId = denemeId;
        }
        

        private void SoruyuGoster()
        {
            if (index >= dtSorular.Rows.Count)
{
              MessageBox.Show("Test bitti");
              Form1 frm = (Form1)this.Owner;
              frm.DogruSayisi += dogru;
              frm.YanlisSayisi += yanlis;
              this.Hide();
              return;
}


             string v = dtSorular.Rows[index]["deneme_soru_metni"].ToString();

              index++;
            
           


            richTextBox1.Text = v;
            button1.Text = dtSorular.Rows[index]["secenekA"].ToString();
            button2.Text = dtSorular.Rows[index]["secenekB"].ToString();
            button3.Text = dtSorular.Rows[index]["secenekC"].ToString();
            button4.Text = dtSorular.Rows[index]["secenekD"].ToString();

            dogru_cevap = dtSorular.Rows[index]["deneme_dogru_cevab"].ToString().Trim().ToUpper();

            button1.BackColor = SystemColors.Control;
            button2.BackColor = SystemColors.Control;
            button3.BackColor = SystemColors.Control;
            button4.BackColor = SystemColors.Control;

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = true;
            button4.Enabled = true;

            cevapVerildi = false;

        }

        private void Secenek_Click(object sender, EventArgs e)
        {

            if (cevapVerildi) return;
            cevapVerildi = true;

            Button tiklanan = sender as Button;
            string secilen = "";

            if (tiklanan == button1) secilen = "A";
            else if (tiklanan == button2) secilen = "B";
            else if (tiklanan == button3) secilen = "C";
            else if (tiklanan == button4) secilen = "D";

            // Renk değişimi
            if (secilen == dogru_cevap)
                tiklanan.BackColor = Color.Green;
            else
                tiklanan.BackColor = Color.Red;

            // Diğer butonları pasif yap
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;

            // index++;
            //SoruyuGoster();
        }


        private void denemeler_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            
            SqlDataAdapter da = new SqlDataAdapter(

                "sp_Deneme_Sorularini_Getir_c", DbConnection.baglanti);

            da.SelectCommand.CommandType = CommandType.StoredProcedure;

            da.SelectCommand.Parameters.AddWithValue("@d_id", denemeId);

            dtSorular = new DataTable();
            da.Fill(dtSorular);
            SoruyuGoster();

            
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           /* if (cevapVerildi) return;
            cevapVerildi = true;

            if ("A" == dogru_cevap)
                button1.BackColor = Color.Green;
            else
                button1.BackColor = Color.Red;

            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;*/


           // SoruyuGoster();
            //index++;
        }

        private void button2_Click(object sender, EventArgs e)
        {

        /*    if (cevapVerildi) return;
            cevapVerildi = true;

            if ("B" == dogru_cevap)
                button1.BackColor = Color.Green;
            else
                button1.BackColor = Color.Red;

            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;*/
           // SoruyuGoster();
            //index++;
        }

        private void button3_Click(object sender, EventArgs e)
        {
           /* if (cevapVerildi) return;
            cevapVerildi = true;

            if ("C" == dogru_cevap)
                button1.BackColor = Color.Green;
            else
                button1.BackColor = Color.Red;

            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;*/

            //SoruyuGoster();
            //index++;
        }

        private void button4_Click(object sender, EventArgs e)
        {

           /* if (cevapVerildi) return;
            cevapVerildi = true;

            if ("D" == dogru_cevap)
                button1.BackColor = Color.Green;
            else
                button1.BackColor = Color.Red;

            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
           // SoruyuGoster();*/
            //index++;
        }

        private void denemeler_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            
            SoruyuGoster();
            index++;
        }
    }
}
