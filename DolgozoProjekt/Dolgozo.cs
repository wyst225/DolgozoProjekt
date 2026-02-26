using System;

namespace DolgozoProjekt
{
    internal class Dolgozo
    { 
        public string VezetekNev { get; set; }
        public string KeresztNev { get; set; }
        public string Nem { get; set; }
        public int Eletkor { get; set; }
        public int Fizetes { get; set; }

        public Dolgozo(string sor)
        {
            string[] adatok = sor.Split(' ');

            VezetekNev = adatok[0];
            KeresztNev = adatok[1];
            Nem = adatok[2];
            Eletkor = Convert.ToInt32(adatok[3]);
            Fizetes = Convert.ToInt32(adatok[4]);
        }
    }
}