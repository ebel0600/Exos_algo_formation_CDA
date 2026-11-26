using System.Security.Cryptography;

namespace zero_un_deux
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int scoreJoueur, scoreOrdi, choixJoueur, choixOrdi, difference;
            bool finPartie;
            //saisie
            Console.WriteLine("Bienvenue dans le jeu du 0-1-2 !");
            scoreJoueur = 0;
            scoreOrdi = 0;
            finPartie = false;
            //traitement
            do
            {
                Console.WriteLine("Choisissez un chiffre compris entre 0 et 2 ! Tapez un nombre négatif pour sortir du jeu !");
                choixJoueur = int.Parse(Console.ReadLine());
                choixOrdi = RandomNumberGenerator.GetInt32(0, 3);
                if (choixJoueur < 0)
                {
                    finPartie = true;
                }
                else
                {
                    Console.WriteLine("Votre adversaire a choisi " + choixOrdi);
                    difference = choixJoueur - choixOrdi;
                    switch (difference)
                    {
                        case -2:
                            scoreOrdi++;
                            Console.WriteLine("Votre adversaire gagne cette manche ! Vous : " + scoreJoueur + ", adversaire : " + scoreOrdi);
                            break;
                        case -1:
                            scoreJoueur++;
                            Console.WriteLine("Vous gagnez cette manche ! Vous : " + scoreJoueur + ", adversaire : " + scoreOrdi);
                            break;
                        case 0:
                            Console.WriteLine("Match nul ! Vous: " + scoreJoueur + ", adversaire: " + scoreOrdi);
                            break;
                        case 1:
                            scoreOrdi++;
                            Console.WriteLine("Votre adversaire gagne cette manche ! Vous : " + scoreJoueur + ", adversaire : " + scoreOrdi);
                            break;
                        case 2:
                            scoreJoueur++;
                            Console.WriteLine("Vous gagnez cette manche ! Vous : " + scoreJoueur + ", adversaire : " + scoreOrdi);
                            break;
                        default:
                            Console.WriteLine("Saisie incorrecte ! Choisissez un nombre entre 0 et 2 !");
                            break;
                    }
                    Console.WriteLine("");
                }
            } while (scoreOrdi < 10 && scoreJoueur < 10 && finPartie == false);
            //affichage resultat
            if (finPartie == true)
            {
                Console.WriteLine("Partie interrompue par le joueur !");
            }
            else if (scoreJoueur == 10)
            {
                Console.WriteLine("Vous avez gagné ! Félicitations !");
            }
            else
            {
                Console.WriteLine("Votre adversaire a gagné ! Vous aurez plus de chance la prochaine fois !");
            }
        }
        
    }
}
