using palindrome;

namespace TestPalindrome
{
    [TestClass]
    public class UnitTestPalindrome
    {
        [TestMethod]
        public void TestChaineVide()
        {
            string texteTest = "";
            Assert.AreEqual(0, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void TestChaineVide2()
        {
            string texteTest = ".";
            Assert.AreEqual(0, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void TestEstNonPalindromePair()
        {
            string texteTest = "solide.";
            Assert.AreEqual(1, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void TestEstNonPalindromeImpair()
        {
            string texteTest = "juron.";
            Assert.AreEqual(1, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void TestEstPalindromePair()
        {
            string texteTest = "AA.";
            Assert.AreEqual(2, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void TestEstPalindromeImpair()
        {
            string texteTest = "LAVAL A ETE A LAVAL.";
            Assert.AreEqual(2, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void EstPalindromeMaisEspacesAsymetriques()
        {
            string texteTest = "ET LA MARINE VA VENIR A MALTE.";
            Assert.AreEqual(2, Program.LePalindrome(texteTest));
        }

        [TestMethod]
        public void EstPalindromeMaisCasseIrreguliere()
        {
            string texteTest = "aHAHAHAHAhahaha.";
            Assert.AreEqual(2, Program.LePalindrome(texteTest));
        }
    }
}