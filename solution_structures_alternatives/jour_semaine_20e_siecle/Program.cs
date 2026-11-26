using System.ComponentModel.DataAnnotations;

namespace jour_semaine_20e_siecle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int jour, mois, annee, resultat4, reste4, reste7, valeurMois;
            string jourSemaine;

            //saisie
            Console.WriteLine("Entrez le jour entre 1 et 31");
            jour = int.Parse(Console.ReadLine());
            Console.WriteLine("Entrez le mois entre 1 et 12");
            mois = int.Parse(Console.ReadLine());
            Console.WriteLine("Entrez les 2 derniers chiffres de l'annee recherchee au 20eme siecle");
            annee = int.Parse(Console.ReadLine());

            //traitement
            ////verification approximative de la saisie
            //if (!(jour < 32 && jour > 0 && mois < 13 && mois > 0 && annee <= 99 && annee >=0))
            //{
            //    Console.WriteLine("Format non conforme");
            //}
            //else
            //{
            //    resultat4 = annee / 4;
            //    //affectation valeurMois
            //    reste4 = 1900+annee % 4;
            //    switch (mois)
            //    {
            //        case 1:
            //            if (reste4 == 0)
            //            {
            //                valeurMois = 0;
            //            }
            //            else
            //            {
            //                valeurMois = 1;
            //            }
            //            break;
            //        case 2:
            //            if (reste4 == 0)
            //            {
            //                valeurMois = 3;
            //            }
            //            else
            //            {
            //                valeurMois = 4;
            //            }
            //            break;
            //        case 3:
            //        case 11:
            //            valeurMois = 4;
            //            break;
            //        case 4:
            //        case 7:
            //            valeurMois = 0;
            //            break;
            //        case 5:
            //            valeurMois = 2;
            //            break;
            //        case 6:
            //            valeurMois = 5;
            //            break;
            //        case 8:
            //            valeurMois = 3;
            //            break;
            //        case 9:
            //        case 12:
            //            valeurMois = 6;
            //            break;
            //        case 10:
            //            valeurMois = 1;
            //            break;
            //        default:
            //            Console.WriteLine("erreur d'affectation sur valeurMois");
            //            valeurMois = -1;
            //            break;
            //    }
            //    //affectation jourSemaine
            //    reste7 = (annee + resultat4 + valeurMois + jour) % 7;
            //    switch (reste7)
            //    {
            //        case 0:
            //            jourSemaine = "Samedi";
            //            break;
            //        case 1:
            //            jourSemaine = "Dimanche";
            //            break;
            //        case 2:
            //            jourSemaine = "Lundi";
            //            break;
            //        case 3:
            //            jourSemaine = "Mardi";
            //            break;
            //        case 4:
            //            jourSemaine = "Mercredi";
            //            break;
            //        case 5:
            //            jourSemaine = "Jeudi";
            //            break;
            //        case 6:
            //            jourSemaine = "Vendredi";
            //            break;
            //        default:
            //            jourSemaine = "indetermine";
            //            break;
            //    }
            //    //affichage resultat
            //    Console.WriteLine("Le jour de la semaine correspondant au " + jour + "/" + mois + "/19" + annee + " est le " + jourSemaine);
            //}

            //traitement
            Console.WriteLine("Le jour de la semaine à date du " + jour + "/" + mois + "/" + (1900 + annee) + " correspond à " + jourDeSemaine(jour, mois, annee));
        }
        static string jourDeSemaine(int jour, int mois, int annee)
        {
            DateOnly date = new DateOnly(1900+annee, mois, jour);
            switch ((int)date.DayOfWeek)
            {
                case 0:
                    return "Dimanche";
                case 1:
                    return "Lundi";
                case 2:
                    return "Mardi";
                case 3:
                    return "Mercredi";
                case 4:
                    return "Jeudi";
                case 5:
                    return "Vendredi";
                case 6:
                    return "Samedi";
                default:
                    return "indetermine";
            }


        }
    }
}
