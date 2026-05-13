using System;
using System.Collections.Generic;
using System.Text;

namespace Transport
{
    class Jalgratas : ISõiduk
    {
        public double Vahemaa { get; set; }

        public Jalgratas(double vahemaa)
        {
            Vahemaa = vahemaa;
        }

        public double ArvutaKulu()
        {
            return 0; // ei kasuta kütust
        }

        public double ArvutaVahemaa()
        {
            return Vahemaa;
        }

        public override string ToString()
        {
            return $"Jalgratas | Vahemaa: {Vahemaa} km | Kulu: 0";
        }
    }
}
