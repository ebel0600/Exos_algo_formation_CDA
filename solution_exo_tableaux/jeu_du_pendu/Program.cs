namespace jeu_du_pendu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            string solution, motTroue;
            char essaiJoueur;
            int compteurEchecs, i;
            bool finPartie;

            //saisie
            Console.WriteLine("Bienvenue dnas le jeu du pendu. Joueur 1, proposez un mot à deviner et appuyez sur entree !");
            #region saisieInvisible
            solution = "";
            var key = System.Console.ReadKey(true);
            while (key.Key != ConsoleKey.Enter)
            {
                if (key.Key != ConsoleKey.Backspace)
                {
                    solution += key.KeyChar;
                }
                key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Backspace & solution.Length > 0)
                {
                    solution = solution.Substring(0, solution.Length-1);
                }
            }
            #endregion

            finPartie = solution.Length < 5;
            motTroue = ""+ solution[0];
            for (i = 1; i < solution.Length - 1; i++)
            {
                motTroue += "_";
            }
            motTroue += solution[solution.Length - 1];
            compteurEchecs = 0;

            Console.WriteLine("Voici le mot à deviner : " + motTroue);

            //traitement
            if (finPartie)
            {
                Console.WriteLine("Mot invalide, la partie ne se lancera pas.");
            }
            else
            {
                while (!finPartie && !motTroue.Equals(solution))
                {
                    Console.WriteLine("Joueur 2, proposez une lettre. Vous avez le droit à " + (6 - compteurEchecs) + " erreurs.");
                    essaiJoueur = Console.ReadLine()[0];
                    if (!solution.Contains(essaiJoueur))
                    {
                        Console.WriteLine("Raté ! cette lettre n'est pas contenue dans le mot recherche");
                        compteurEchecs++;
                        if (compteurEchecs > 6)
                        {
                            finPartie = true;
                        }
                    }
                    else
                    {
                        string tampon;
                        tampon = motTroue;
                        motTroue = "" + tampon[0];
                        for (i = 1; i < solution.Length - 1; i++)
                        {
                            if (essaiJoueur==solution[i])
                            {
                                motTroue += solution[i];
                            }
                            else
                            {
                                motTroue += tampon[i];
                            }
                        }
                        motTroue +=tampon[tampon.Length - 1];
                        Console.WriteLine("Bien joué ! vous avez obtenu " + motTroue);
                    }
                }
                //affichage resultat
                if (finPartie)
                {
                    Console.WriteLine("Partie terminée, joueur 2 a dépassé les 6 erreurs !");
                }
                else
                {
                    Console.WriteLine("Partie terminée, joueur 2 a complété le mot !");
                }
            }
        }
    }
}
