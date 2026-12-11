namespace Kalkulator.Tests
{
    [TestClass]
    public class RacunanjeTests
    {
        [TestMethod]
        public void Sabiranje_DvaPozitivnaBroja_VracaZbir()
        {
            Racunanje racunanje = new Racunanje();
            int rezultat = racunanje.Saberi(5, 3);
            Assert.AreEqual(8, rezultat);
        }

        [TestMethod]
        public void Oduzimanje_DvaBroja_VracaRazliku()
        {
            Racunanje racunanje = new Racunanje();
            int rezultat = racunanje.Oduzmi(5, 3);
            Assert.AreEqual(2, rezultat);
        }
    }
}
