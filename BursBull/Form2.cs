using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Kayitlar;

namespace BursBull
{
    public partial class Form2 : Form
    {
        private Kayitlar.Kayit _aktifKullanici;

        public Form2(Kayitlar.Kayit gelenKullanici)
        {
            InitializeComponent();
            _aktifKullanici = gelenKullanici;
            button2.Click += button2_Click;
        }

        private void başvurularımToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 frm5 = new Form5();
            frm5.Show();
        }

        private void profilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Profil frm4 = new Profil(_aktifKullanici);
            frm4.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string basvuru1 = label4.Text;

            if (!Form5.Basvurular.Contains(basvuru1))
            {
                Form5.Basvurular.Add(basvuru1);
                MessageBox.Show(basvuru1 + " başvurularınıza eklendi.");
            }
            else
            {
                MessageBox.Show("Bu bursa zaten başvurdunuz.");
            }
        }
    }
}