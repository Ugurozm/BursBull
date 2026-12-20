using Ogrenciler;
using System;
using System.Windows.Forms;
using Kayitlar;
using VeriYonetim;

namespace BursBull
{
    public partial class Profil : Form
    {
        private Kayitlar.Kayit _aktifKullanici;

        
        public Profil(Kayitlar.Kayit gelenKullanici)
        {
            InitializeComponent();
            _aktifKullanici = gelenKullanici;

            
            if (_aktifKullanici != null)
            {
                label12.Text = _aktifKullanici.isim;
                label13.Text = _aktifKullanici.soyisim;
                label14.Text = _aktifKullanici.mail;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Ogrenci bilgiler = new Ogrenci();

            bilgiler.Ad = _aktifKullanici.isim;
            bilgiler.Soyad = _aktifKullanici.soyisim;
            bilgiler.Mail = _aktifKullanici.mail;

            bilgiler.Yas = (int)numericUpDown1.Value;
            bilgiler.Okul = textBox5.Text;
            bilgiler.Bolum = textBox6.Text;
            bilgiler.Sinif = (int)numericUpDown2.Value;
            bilgiler.GANO = (float)numericUpDown3.Value;
            bilgiler.IkametIl = textBox9.Text;
            bilgiler.IkametIlce = textBox10.Text;

            VeriYonetimi.Liste.Add(bilgiler);

            MessageBox.Show("Bilgileriniz Başarıyla Kaydedildi!");
        }
    }
}