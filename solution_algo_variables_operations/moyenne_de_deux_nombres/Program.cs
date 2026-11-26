using System.Net.Http.Headers;

namespace moyenne_de_deux_nombres
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int a, b;
            double resultat;
            
            //saisie
            Console.WriteLine("Entrez un nombre a");
            a = int.Parse(s: Console.ReadLine());
            Console.WriteLine("Entrez un nombre b");
            b = int.Parse(s: Console.ReadLine());

            //traitement
            resultat = moyenne(a, b);

            //affichage resultat
            Console.WriteLine("La moyenne de " + a + " et " + b + " est " + resultat);
        }

        static double moyenne(int nbA, int nbB)
        {
            return (double)(nbA + nbB) / 2;
        }
    }
}
        //// déclaration variables
        //Entier a;
        //Entier b;
        //Réel resultat;

        //// entrée des variables et calcul de résultat
        //Ecrire  « entrez un premier nombre entier » ;
        //Lire a;
        //Ecrire « entrez un second nombre entier » ;
        //Lire b;
        //resultat  (a+b)/2 ;

        //// affichage résultat
        //Ecrire  « La moyenne de » + a + « et » + b + « est égale à » + resultat ;
