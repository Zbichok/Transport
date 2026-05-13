using System;
using System.Collections.Generic;
using System.Text;

namespace Transport
{
    using System;

    namespace Sõidukid
    {
        class Auto : ISõiduk
        {
            public double Kütusekulu100km { get; set; }
            public double Vahemaa { get; set; }

            public Auto(double kütusekulu100km, double vahemaa)
            {
                Kütusekulu100km = kütusekulu100km;
                Vahemaa = vahemaa;
            }

            public double ArvutaVahemaa()
            {
                return Vahemaa;
            }

            public double ArvutaKulu()
            {
                return (Vahemaa / 100) * Kütusekulu100km;
            }

            public override string ToString()
            {
                return $"Auto | Vahemaa: {Vahemaa} km | Kulu: {ArvutaKulu():0.00} L";
            }
        }
    }
}