using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjekt
{
    internal class Jarat
    {


        public Jarat(string jaratszam, string honnanRepter, string hovaRepter, DateTime indulas)
        {
            Jaratszam = jaratszam;
            HonnanRepter = honnanRepter;
            HovaRepter = hovaRepter;
            Indulas = indulas;
            Keses = 0;
        }

        public string Jaratszam {get; set;}
        public string HonnanRepter {get; set;}
        public string HovaRepter {get; set;}
        public DateTime Indulas {get; set;}
        public int Keses {get; set;}
    }
}
