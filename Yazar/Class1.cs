namespace Yazar
{
    public class Class1
    {
        public string YazarAd { get; set; }
        public string YazarSoyad { get; set; }
        public string YazarMail { get; set; }
        private int _yazi;
        public int YaziSayisi {
            get { return _yazi; }
            set
            {
                if (value < 0)
                {
                    _yazi = 0;
                }
                else _yazi=value;
            }
            }
         }
}
