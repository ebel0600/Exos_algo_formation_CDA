namespace palindrome
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            string unTexte;
            int i, j;
            bool estPalindrome;

            //saisie
            Console.WriteLine("Entrez un texte à soumettre au test du palindrome, terminé par point");
            unTexte = Console.ReadLine();
            estPalindrome = true;

            //traitement
            if (unTexte ==".")
            {
                Console.WriteLine("La chaine est vide !");
            }
            else
            {
                i = 0; j = unTexte.Length - 2;
                while (i <= j && estPalindrome)
                {
                    if (unTexte[i] != unTexte[j])
                    {
                        estPalindrome = false;
                    }
                    i++;
                    j--;
                }
                if (estPalindrome)
                {
                    Console.WriteLine("La phrase est un palindrome");
                }
                else
                {
                    Console.WriteLine("La phrase n'est pas un palindrome");
                }
            }
        }
    }
}
