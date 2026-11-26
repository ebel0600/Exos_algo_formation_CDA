using System.Security.Cryptography;

namespace jeu_fourchette
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int solution, essaiJoueur, borneMax, borneMin;
            bool finPartie;

            //saisie
            Console.WriteLine("Bienvenue dans le jeu de la fourchette ! Laissez-moi choisir un nombre entre 0 et 100 au hasard et à vous de le deviner !");
            solution = RandomNumberGenerator.GetInt32(0, 101);
            borneMax = 100;
            borneMin = 0;
            finPartie = false;

            //traitement
            do
            {
                Console.WriteLine("Choisissez un nombre entier");
                essaiJoueur = int.Parse(Console.ReadLine());
                if (essaiJoueur > borneMax || essaiJoueur < borneMin)
                {
                    Console.WriteLine("Vous n'etes pas dans la fourchette !");
                }
                else
                {
                    if (essaiJoueur == solution)
                    {
                        finPartie = true;
                    }
                    else if (essaiJoueur < solution)
                    {
                        borneMin = essaiJoueur;
                        Console.WriteLine("Raté ! La solution se trouve entre " + borneMin + " et " + borneMax + " !");
                    }
                    else
                    {
                        borneMax = essaiJoueur;
                        Console.WriteLine("Raté ! La solution se trouve entre " + borneMin + " et " + borneMax + " !");
                    }
                }
            } while (!finPartie);

            Console.WriteLine("Féliciations! La solution est bien " + solution + ". Partie terminée !");
        }
    }
}
