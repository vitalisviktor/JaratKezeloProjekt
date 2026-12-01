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
        void SetUp()
        {
            jk = new JaratKezelo();
        }


        [Test]

        void UjJaratLetrehozas()
        {
            Assert.DoesNotThrow(() => jk.UjJarat("1234","Budapest","Budapest",DateTime.Now));
            
        }


    }
}
