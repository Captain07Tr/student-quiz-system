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
    public partial class Form2: Form
    {
        public Form2()
        {
            InitializeComponent();
        }


       /* private void dersleriGetir()
       /* {
/*
            using (SqlConnection conn = new SqlConnection(baglanti))
            {
                conn.Open();
                string sorgu = "select konu_adi from Konular where ders_id=1;";
                using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                {
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        listBox1.Items.Clear();
                        while (dr.Read())
                        {
                            listBox1.Items.Add(dr["konu_adi"].ToString());
                        }

                    }
                }
            }
        }*/

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            /* dersleriGetir();*/
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form1 frm = new Form1();
            frm.Show();
            this.Hide();
        }
    }
}
