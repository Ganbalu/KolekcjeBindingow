using System;
using System.Collections.Generic;
using System.Text;

namespace KolekcjaBindingow
{
    public class Produkt
    {

        public string Symbol { get; set; }
        public string Nazwa { get; set; }
        public int LiczbaSztuk { get; set; }
        public string Magazyn { get; set; }

        public Produkt(string sym, string naz, int lszt, string mag)
        {
            Symbol = sym;
            Nazwa = naz;
            LiczbaSztuk = lszt;
            Magazyn = mag;
        }
        public Produkt()
        {
            Symbol = String.Empty;
            Nazwa = String.Empty;
            LiczbaSztuk = 0;
            Magazyn = String.Empty;
        }

        public override string ToString()
        {
            return String.Format("Symbol: {0}\n Nazwa: {1}\n Sztuk:{2}\n MG: {3}", Symbol, Nazwa, LiczbaSztuk, Magazyn);
        }
    }
    }
