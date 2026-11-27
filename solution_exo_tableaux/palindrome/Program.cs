using System.Text.RegularExpressions;
namespace palindrome
{
    public class Program
    {
        static void Main(string[] args)
        {
            //declaration
            string unTexte;

            //saisie
            Console.WriteLine("Entrez un texte à soumettre au test du palindrome, terminé par point");
            unTexte = Console.ReadLine();

            //affichage resultat
            switch (LePalindrome(unTexte)){
                case 0: Console.WriteLine("Le texte est vide");
                    break;
                case 1: Console.WriteLine("Le texte n'est pas un palindrome");
                    break;
                case 2: Console.WriteLine("Le texte est un palindrome");
                    break;
            }

        }

        static public int LePalindrome(string leTexte)
        {
            string texte = Regex.Replace(leTexte,@"\s",string.Empty);
            int i, j;
            if (texte == "." | texte.Length == 0)
            {
                return 0;
            }
            else
            {
                i = 0; j = texte.Length - 2;
                while (i <= j)
                {
                    if (texte.ToLower()[i] != texte.ToLower()[j])
                    {
                        return 1;
                    }
                    i++;
                    j--;
                }
            }
            return 2;
        }
    }


    
}
