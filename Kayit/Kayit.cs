
using Ogrenciler;

namespace Kayitlar
{
    
    public class Kayit : Ogrenci

    {
        private string _mail;
        public string mail
        {
            get { return _mail; }
            set
            {
                if (!value.Contains("@"))
                    throw new ArgumentException("Geçerli Bir Mail Adresi Değil");
                _mail = value;
            }
        }
        public string sifre { get; set; }
        public string isim { get; set; }
        public string soyisim { get; set; }

    }
}
