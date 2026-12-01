namespace JaratKezeloProjekt
{
    public class JaratKezelo
    {
        public JaratKezelo()
        {
            Jaratok = new List<Jarat>();
        }

        internal List<Jarat> Jaratok { get; set; }

        public void UjJarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
        {
            foreach (var i in Jaratok)
            {
                if (i.Jaratszam == jaratSzam)
                {
                    throw new ArgumentException();
                }
            }
            Jaratok.Add(new Jarat(jaratSzam, repterHonnan, repterHova, indulas));

        }

        public void Keses(string jaratSzam, int keses)
        {
            bool containsId = false;

            foreach (var i in Jaratok)
            {
                if (i.Jaratszam == jaratSzam)
                {
                    containsId = true;
                }
            }
            if (containsId)
            {


                foreach (var i in Jaratok)
                {
                    if (i.Jaratszam == jaratSzam)
                    {
                        i.Keses += keses;
                        if (i.Keses < 0)
                        {
                            throw new InvalidOperationException();
                        }
                    }
                }
            }
            else
            {
                throw new ArgumentException();
            }

        }

        public DateTime MikorIndul(string jaratSzam)
        {




            foreach (var i in Jaratok)
            {
                if (i.Jaratszam == jaratSzam)
                {
                    return i.Indulas.AddMinutes(i.Keses);
                }
            }



            throw new ArgumentException();

            
        }

        public List<string> JaratokRepuloterrol(string repter)
        {
            List<string> jaratSzamok = new List<string>();
            foreach (var i in Jaratok)
            {
                if (i.HonnanRepter == repter)
                {
                    jaratSzamok.Add(i.Jaratszam);
                }
            }
            if (jaratSzamok.Count == 0)
            {
                throw new ArgumentException();
            }
            return jaratSzamok;
        }
    }
}
