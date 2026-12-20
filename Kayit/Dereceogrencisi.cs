    using Ogrenciler;
    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace Kayit
    {
        internal class Dereceogrencisi:Ogrenci
        {
            private int _sira;
            public int derecesiralamasi
            {
                get
                { return _sira; }
                set
                {
                    if (value > 500)
                    { _sira = 0; }
                    else _sira = value;
                }
            }
            public override void puanhesapla()
            {
                puan = GANO + (Gelir / 10000)+(derecesiralamasi/100);
            }
        }
    }
