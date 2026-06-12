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
    public partial class tumderslertekrar: Form
    {
        public tumderslertekrar()
        {
            InitializeComponent();
        }

        

        private void button1_Click(object sender, EventArgs e)
        {

            this.Close();

            if (Application.OpenForms["Form1"] != null)
            {
                Application.OpenForms["Form1"].Show();
            }
            else
            {
                Form1 frm = new Form1();
                frm.Name = "Form1";
                frm.Show();

            }


        }

        private void tumderslertekrar_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;



            try
            {
                SqlDataAdapter da = new SqlDataAdapter(

                    "konulari_getir_a", DbConnection.baglanti);

                da.SelectCommand.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                da.Fill(dt);

                listBox1.DataSource = dt;
                listBox1.DisplayMember = "konu_adi";
                listBox1.ValueMember = "konu_id";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void tumderslertekrar_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            Application.Exit();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Matematik";
            frm.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Turkce";
            frm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Tarih";
            frm.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Cografya";
            frm.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dersigosterilecekyer frm = new dersigosterilecekyer();
            frm.DersAdi = "Vatandaslik";
            frm.Show();
        }
    }
}
