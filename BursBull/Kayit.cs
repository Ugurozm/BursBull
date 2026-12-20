using System;
using System.Windows.Forms;
using VeriYonetim;

namespace BursBull
{
    public partial class Kayit : Form
    {
        public Kayit()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                Kayitlar.Kayit yeniKullanici = new Kayitlar.Kayit();

                yeniKullanici.mail = textBox3.Text;
                yeniKullanici.sifre = textBox4.Text;
                yeniKullanici.isim = textBox1.Text;
                yeniKullanici.soyisim = textBox2.Text;

                

                MessageBox.Show("Kayıt Başarılı! Şimdi giriş yapabilirsiniz.");
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Hata");
                textBox3.Focus();
            }
        }
    }
}