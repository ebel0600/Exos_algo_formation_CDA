using dichotomie;
using System.Runtime.CompilerServices;
using Xunit;


namespace DichotomieTest2

{
    [TestClass]
    public class DichotomieUnitTest
    {
        [TestMethod]
        public void TestListeVide()
        {
            string[] listePrenoms = new string[0];
            string test1 = "un test";

            int resultat = Program.CalcDichotomie(listePrenoms, test1);
            Assert.AreEqual(0, resultat);
        }

        //[Theory]
        //[InlineData(new string[] { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" }, new string[] { "Angele", "Bertrand", "Bruno", "Carole", "Neo", "Steven", "Theo" })]
        //public void TesTriTableau(string[] listePrenoms, string[] listeRangee)
        //{
        //    Program.trierTableau(listePrenoms);
        //    Assert.AreEqual(listePrenoms, listeRangee);
        //}

        [TestMethod]
        [DataRow(new string[] { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" }, new string[] { "Angele", "Bertrand", "Bruno", "Carole", "Neo", "Steven", "Theo" })]
        //[Theory]
        //[InlineData(new string[]{"Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo"}, new string[] { "Angele", "Bertrand", "Bruno", "Carole", "Neo", "Steven", "Theo" } )]
        public void TestTriTableau(string[] listePrenoms, string[] resultatAttendu)
        {
            //string[] listePrenoms = { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" };
            Program.trierTableau(listePrenoms);
            //string[] resultatAttendu = { "Angele", "Bertrand", "Bruno", "Carole", "Neo", "Steven", "Theo" };
            //int i;

            CollectionAssert.AreEqual(listePrenoms, resultatAttendu);
        }

        [TestMethod]
        public void TestCiblePasDansTableau() {
            
            string[] listePrenoms = { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" };
            Program.trierTableau(listePrenoms);

            string cible = "Dagobert";
            int resultat = Program.CalcDichotomie(listePrenoms, cible);

            Assert.AreEqual(0, resultat);
        }

        [TestMethod]
        public void TestCibleDansTableau()
        {
            string[] listePrenoms = { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" };
            Program.trierTableau(listePrenoms);

            string cible = "Bertrand";
            int resultat = Program.CalcDichotomie(listePrenoms, cible);

            Assert.AreEqual(2, resultat);
        }
        
        [TestMethod]
        public void TestCiblePremierElement()
        {
            string[] listePrenoms = { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" };
            Program.trierTableau(listePrenoms);

            string cible = "Angele";
            int resultat = Program.CalcDichotomie(listePrenoms, cible);

            Assert.AreEqual(1, resultat);
        }

        [TestMethod]
        public void TestCibleDernierElement()
        {
            string[] listePrenoms = { "Angele", "Theo", "Bruno", "Carole", "Bertrand", "Steven", "Neo" };
            Program.trierTableau(listePrenoms);

            string cible = "Theo";
            int resultat = Program.CalcDichotomie(listePrenoms, cible);

            Assert.AreEqual(7, resultat);
        }
    }
}