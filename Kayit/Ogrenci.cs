namespace Ogrenciler
{
    public abstract class Ogrenci
    {
        public string Mail { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Sifre { get; set; }
        public string Okul { get; set; }
        public string Bolum { get; set; }
        public string IkametIl { get; set; }
        public string IkametIlce { get; set; }
        public int Gelir { get; set; }
        public int Yas { get; set; }
        public int Sinif { get; set; }
        public float GANO { get; set; }
        public float puan { get; set; }

        
        public abstract void puanhesapla();
    }

    public class LisansOgrencisi : Ogrenci
    {
        public override void puanhesapla()
        {
            puan = GANO + (Gelir / 10000f);
        }
    }

    public class YuksekLisansOgrencisi : Ogrenci
    {
        public override void puanhesapla()
        {
            puan = (GANO * 1.2f) + (Gelir / 10000f);
        }
    }
}