using System;
using System.Linq;
using System.Windows.Forms;
using VeriYonetim;
using Kayitlar;

namespace BursBull
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Giriş Yap Butonu
        private void button1_Click_1(object sender, EventArgs e)
        {
            string girilenMail = textBox1.Text;
            string girilenSifre = textBox2.Text;

            // Listeden eşleşen kullanıcıyı buluyoruz
            Kayitlar.Kayit kullanici = VeriYonetimi.KayitListe
                .FirstOrDefault(k => k.mail == girilenMail && k.sifre == girilenSifre);

            if (kullanici != null)
            {
                
                Form2 frm2 = new Form2(kullanici);
                frm2.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Mail veya şifre hatalı!");
            }
        }

        
        private void button3_Click(object sender, EventArgs e)
        {
            Kayit frm3 = new Kayit();
            frm3.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Giriş Bilgileriniz Mail Adresine Gönderildi");
        }
    }
}