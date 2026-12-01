using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjekt
{
    [TestFixture]
    internal class JaratTests
    {
        JaratKezelo jk;
        [SetUp]
        public void SetUp()
        {
            jk = new JaratKezelo();
            jk.UjJarat("1234", "a", "b", DateTime.Now);
        }


        [Test]

        public void UjJaratLetrehozas()
        {
            Assert.DoesNotThrow(() => jk.UjJarat("5678", "Budapest", "Budapest", DateTime.Now));
        }

        [Test]

        public void AzonosJaratSzam()
        {
            
            Assert.That(() => jk.UjJarat("1234", "b", "a", DateTime.Today), Throws.TypeOf<ArgumentException>());
        }

        [Test]

        public void UjJaratHozzaadva()
        {
            jk.UjJarat("5678", "a", "b", DateTime.Now);
            Assert.That(jk.Jaratok.Count, Is.EqualTo(2));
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

    }
}
