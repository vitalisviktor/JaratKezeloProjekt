using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjekt
{
    [TestFixture]
    public class JaratTests
    {
        JaratKezelo jk;

        DateTime indulas;

        [SetUp]
        public void SetUp()
        {
            jk = new JaratKezelo();

            indulas = DateTime.Now;

            jk.UjJarat("1234", "a", "b", indulas);
        }


        [Test]

        public void UjJaratLetrehozas()
        {
            Assert.That(() => jk.UjJarat("5678", "Budapest", "Budapest", DateTime.Now), Throws.Nothing);
        }

        [Test]

        public void AzonosJaratSzam()
        {
            
            Assert.That(() => jk.UjJarat("1234", "b", "a", DateTime.Now), Throws.TypeOf<ArgumentException>());
        }

        [Test]

        public void UjJaratHozzaadva()
        {
            jk.UjJarat("5678", "a", "b", DateTime.Now);
            Assert.That(jk.Jaratok.Count, Is.EqualTo(2));
        }
        [Test]

        public void KesesAlapbolNulla()
        {
            Assert.That(jk.Jaratok[0].Keses, Is.EqualTo(0));

        }


        [Test]

        public void KesesHozzaadas()
        {
            jk.Keses("1234",10);
            Assert.That(jk.Jaratok[0].Keses, Is.EqualTo(10));
        }

        [Test]

        public void KesesekOsszeadodnak()
        {
            jk.Keses("1234", 10);
            jk.Keses("1234", 10);
            jk.Keses("1234", 10);
            Assert.That(jk.Jaratok[0].Keses, Is.EqualTo(30));
        }

        [Test]

        public void KesesVisszavonasa()
        {
            jk.Keses("1234", 10);
            jk.Keses("1234", -5);
            Assert.That(jk.Jaratok[0].Keses, Is.EqualTo(5));

        }

        [Test]

        public void KesesOsszegNegativ()
        {
            jk.Keses("1234", 10);
            Assert.That(() => jk.Keses("1234", -50), Throws.TypeOf<InvalidOperationException>());

        }

        [Test]

        public void RosszJaratszam()
        {
            Assert.That(() => jk.Keses("5678", 10), Throws.TypeOf<ArgumentException>());

        }


        [Test]

        public void MikorIndulKesesNelkul()
        {
            Assert.That(jk.MikorIndul("1234"), Is.EqualTo(indulas));
        }

        [Test]

        public void MikorIndulKesessel()
        {
            jk.Keses("1234", 10);
            Assert.That(jk.MikorIndul("1234"), Is.EqualTo(indulas.AddMinutes(10)));

        }

        [Test]

        public void MikorIndulRosszJaratSzammal()
        {
            Assert.That(() => jk.MikorIndul("64532"), Throws.TypeOf<ArgumentException>());
        }


        [Test]

        public void JaratokRepuloterrolEgy()
        {
            Assert.That(jk.JaratokRepuloterrol("a"), Is.EqualTo(new List<string>() { "1234" }));
        }

        [Test]
        public void JaratokRepuloterrolTobb()
        {
            jk.UjJarat("5678", "a", "b", DateTime.Now);
            Assert.That(jk.JaratokRepuloterrol("a"), Is.EqualTo(new List<string>() { "1234","5678" }));
        }

        [Test]

        public void NemLetezoRepuloterrol()
        {
            Assert.That(() => jk.JaratokRepuloterrol("awysexdrcftvgzbhuj"), Throws.TypeOf<ArgumentException>());

        }

    }
}
