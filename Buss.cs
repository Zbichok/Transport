using System;
using System.Collections.Generic;
using System.Text;

namespace Transport
{
    class Buss : ISõiduk
    {
        public double Kütusekulu100km { get; set; }
        public double Vahemaa { get; set; }
        public int Reisijad { get; set; }

        public Buss(double kütusekulu100km, double vahemaa, int reisijad)
        {
            Kütusekulu100km = kütusekulu100km;
            Vahemaa = vahemaa;
            Reisijad = reisijad;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public double ArvutaKulu()
        {
            if (Reisijad <= 0) return (Vahemaa / 100) * Kütusekulu100km;
            return ((Vahemaa / 100) * Kütusekulu100km) / Reisijad;
        }

        public override string ToString()
        {
            return $"Buss | Vahemaa: {Vahemaa} km | Reisijaid: {Reisijad} | Kulu: {ArvutaKulu():0.00}";
        }
    }
}
