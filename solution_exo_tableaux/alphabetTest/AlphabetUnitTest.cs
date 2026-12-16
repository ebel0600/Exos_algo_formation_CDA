using alphabet;

namespace alphabetTest
{
    [TestClass]
    public class AlphabetUnitTest
    {
        [TestMethod]
        [DataRow (new char[] {'a', 'b', 'c', 'd', 'e','f','g','h','i','j','k','l','m','n','o','p','q','r','s','t','u','v','w','x','y','z'}, 
                  new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
        public void TestTexteTropCourt(char[] alphabet, int[] effectif)
        {
            string unTexte = "je suis trop court !";
            Program.CompteurAlphabet(alphabet, effectif, unTexte);
            Assert.AreEqual(-1, effectif[0]);
        }

        [TestMethod]
        [DataRow(new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' },
                  new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
        public void TestCasseIrreguliere(char[] alphabet, int[] effectif)
        {
            string unTexte = "Je suis assez long MAIS MA CASSE N'EST VRAIMENT PAS la meme, je suis teste pour cela et j'ose croire qu'il y a assez de caracteres a force de typographier n'importe quoi";
            Program.CompteurAlphabet(alphabet, effectif, unTexte);            
            Assert.AreNotEqual(-1, effectif[0]);
            Assert.AreEqual(22, effectif[4]);
        }

        [TestMethod]
        [DataRow(new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' },
                  new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
        public void TestAntiEspacesInutiles(char[] alphabet, int[] effectif)
        {
            string unTexte = "je mets beaucoup d'espaces à la fin et je dois être considéré trop court                                                                          ";
            bool assezdEspaces = unTexte.Length >= 120;
            Program.CompteurAlphabet(alphabet, effectif, unTexte);
            Assert.IsTrue(assezdEspaces);
            Assert.AreEqual(-1, effectif[0]);
        }

        [TestMethod]
        [DataRow(new char[] { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' },
                  new int[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 })]
        public void TestDesAccents(char[] alphabet, int[] effectif)
        {
            //va fail car la gestion des accents n'est pas encore implémentée
            string unTexte = "Cette fois ci j'introduis des accents pour vérifier s'ils peuvent être pris en compte d'une manière ou d'une autre dans mon compteur sinon je vais apprendre à le faire";
            Assert.IsTrue(unTexte.Length >= 120);
            Program.CompteurAlphabet(alphabet, effectif, unTexte);
            Assert.AreEqual(6, effectif[0]);
        }
    }
}