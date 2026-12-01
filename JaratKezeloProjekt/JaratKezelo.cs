namespace JaratKezeloProjekt
{
    public class JaratKezelo
    {

        private List<Jarat> jaratok = new List<Jarat>();

        internal List<Jarat> Jaratok { get => jaratok; set => jaratok = value; }

        public void UjJarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
        {
            foreach(var i in jaratok)
            {
                if (i.Jaratszam == jaratSzam)
                {
                    throw new ArgumentException();
                }
            }
            jaratok.Add(new Jarat(jaratSzam,repterHonnan,repterHova,indulas));

        }

        public void Keses(string jaratSzam, int keses)
        {
            throw new NotImplementedException();

        }

        public DateTime MikorIndul(string jaratSzam)
        {
            throw new NotImplementedException();

        }

        public List<string> JaratokRepuloterrol(string repter)
        {
            throw new NotImplementedException();
        }
    }
}
