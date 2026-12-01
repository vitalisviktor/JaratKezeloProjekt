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
        }


        [Test]

        public void UjJaratLetrehozas()
        {
            Assert.DoesNotThrow(() => jk.UjJarat("1234", "Budapest", "Budapest", DateTime.Now));
        }

        [Test]

        public void AzonosJaratSzam()
        {
            jk.UjJarat("1234", "a", "b", DateTime.Now);
            Assert.That(() => jk.UjJarat("1234", "b", "a", DateTime.Today), Throws.TypeOf<ArgumentException>());
        }

        [Test]

        public void UjJaratHozzaadva()
        {
            jk.UjJarat("1234", "a", "b", DateTime.Now);
            Assert.That(jk.Jaratok.Count, Is.EqualTo(1));
        }



    }
}
