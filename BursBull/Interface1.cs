namespace Ogrenciler
{
    
    public interface IPuanHesaplanabilir
    {
        float puan { get; set; }
        void puanhesapla();
    }

    
    public interface IKayitOlabilir
    {
        string Mail { get; set; }
        string Sifre { get; set; }
        bool BilgileriDogrula();
    }
}