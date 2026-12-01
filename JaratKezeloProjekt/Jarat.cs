using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjekt
{
    internal class Jarat
    {
        private string jaratszam;

        private string honnanRepter;

        private string hovaRepter;

        private DateTime indulas;

        private int keses;

        public Jarat(string jaratszam, string honnanRepter, string hovaRepter, DateTime indulas)
        {
            this.jaratszam = jaratszam;
            this.honnanRepter = honnanRepter;
            this.hovaRepter = hovaRepter;
            this.indulas = indulas;
            this.keses = 0;
        }

        public string Jaratszam { get => jaratszam; set => jaratszam = value; }
        public string HonnanRepter { get => honnanRepter; set => honnanRepter = value; }
        public string HovaRepter { get => hovaRepter; set => hovaRepter = value; }
        public DateTime Indulas { get => indulas; set => indulas = value; }
        public int Keses { get => keses; set => keses = value; }
    }
}
