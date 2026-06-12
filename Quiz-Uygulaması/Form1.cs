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
    public partial class Form1: Form
    {

        public int DogruSayisi = 0;
        public int YanlisSayisi = 0;

        public int kullanci_id;
       

        public Form1()
        {
            InitializeComponent();
            
      
        }

    
        private void button2_Click(object sender, EventArgs e)
        {
            int dersId = 2;
            turkce frm = new turkce(dersId);
            frm.Show();
            this.Hide();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            linkLabel1.LinkColor = Color.Blue;
            linkLabel1.VisitedLinkColor = Color.Purple;
            linkLabel1.LinkBehavior = LinkBehavior.HoverUnderline;


            /*Button üzerine fare ile gelince */
            Button[] buttons = { btnmat, btntur,btntar,btncog,btnguncel,btnvtn };

            foreach (Button btn in buttons)
            {

                btn.MouseEnter += (s, ev) =>
                btn.BackColor = Color.DarkBlue;
                btn.MouseLeave += (s, ev) =>
                btn.BackColor = Color.Gray;
            }

            Button[] buttonS = { btndenilk,btndeniki,btndenuc};

            foreach (Button btn in buttonS)
            {

                btn.MouseEnter += (s, ev) =>
                btn.BackColor = Color.DarkBlue;
                btn.MouseLeave += (s, ev) =>
                btn.BackColor =Color.DimGray;
            }

            Button[] buttonSz = {btndogruyalnis,
            btnkonutekrari,button1,btncikmissoru};

            foreach (Button btn in buttonSz)
            {

                btn.MouseEnter += (s, ev) =>
                btn.BackColor = Color.DarkBlue;
                btn.MouseLeave += (s, ev) =>
                btn.BackColor = Color.Gray;
            }




            /*button üzerine gelince fare bitiş*/
        }

        private void btnmat_Click(object sender, EventArgs e)
        {
            int dersId = 1;
            Konularcs frm = new Konularcs(dersId);
            frm.Show();
            this.Hide();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            login_forum giris = new login_forum();
            giris.Show();
            this.Hide();
        }

        private void btntar_Click(object sender, EventArgs e)
        {
            int dersId = 3;
            Tarih frm = new Tarih(dersId);
            frm.Show();
            this.Hide();
        }

        private void btncog_Click(object sender, EventArgs e)
        {
            int dersId = 4;
            Cografya frm = new Cografya(dersId);
            frm.Show();
            this.Hide();
        }

        private void btnvtn_Click(object sender, EventArgs e)
        {
            int dersId = 5;
            Vatandaslik frm = new Vatandaslik(dersId);
            frm.Show();
            this.Hide();
        }

        private void btnguncel_Click(object sender, EventArgs e)
        {
            int dersId = 6;
            guncelbilgi frm = new guncelbilgi(dersId);
            frm.Show();
            this.Hide();
        }

        private void btnkonutekrari_Click(object sender, EventArgs e)
        {
            tumderslertekrar frm = new tumderslertekrar();
            frm.Owner = this;
            this.Hide();
            frm.Show();


        }

        private void btndogruyalnis_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
    $"✅ Doğru: {DogruSayisi}\n❌ Yalnış: {YanlisSayisi}",
    "Test Sonucu",
    MessageBoxButtons.OK,
    MessageBoxIcon.Information
);
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://www.youtube.com/results?search_query=kpssdersler");

        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("https://youtu.be/X4R2o5MeNXc?si=sYOqD_-X21w0Y_Ps");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Process.Start("https://whatsapp.com/dl/");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.instagram.com/halilkrc7/?hl=cs");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Process.Start("https://youtu.be/l51qG1kx9cY?si=nwUD_Vnxkxjy8oQz");
        }

        private void button16_Click(object sender, EventArgs e)
        {
            // Açık formları ayrı bir listeye al
            var openForms = Application.OpenForms.Cast<Form>().ToList();

            foreach (Form f in openForms)
            {
                if (f != this && !(f is Form1)) // Form1 ana form diyelim
                {
                    f.Close(); // Diğer tüm formları kapat
                }
            }

            // Ana formu göster
            Form1 frmAna = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (frmAna != null)
                frmAna.Show();

            // Mevcut formu gizle
            this.Hide();
        }

        private void btndenilk_Click(object sender, EventArgs e)
        {
            denemeler df = new denemeler(1);
            df.Show();
            this.Hide();
        }

        private void btndeniki_Click(object sender, EventArgs e)
        {
            denemeler df = new denemeler(2);
            df.Show();
            this.Hide();
        }

        private void btndenuc_Click(object sender, EventArgs e)
        {
            denemeler df = new denemeler(3);
            df.Show();
            this.Hide();

        }

        private void btncikmissoru_Click(object sender, EventArgs e)
        {
            yonetim frm = new yonetim();
            frm.kullanci_id= this.kullanci_id;
            frm.Show();

        }
    }
}
