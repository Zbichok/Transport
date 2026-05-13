using System;
using System.Collections.Generic;
using System.Text;

namespace Transport
{
    class Elektritõukeratas : ISõiduk
    {
        public double Vahemaa { get; set; }
        public double AkuKuluKm { get; set; }

        public Elektritõukeratas(double vahemaa, double akuKuluKm)
        {
            Vahemaa = vahemaa;
            AkuKuluKm = akuKuluKm;
        }

        public double ArvutaKulu()
        {
            return Vahemaa * AkuKuluKm;
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Elektritõukeratas | Vahemaa: {Vahemaa} km | Kulu: {ArvutaKulu():0.00}";
        }
    }
}
