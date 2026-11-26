namespace dichotomie
{
    public class Program
    {
        static void Main(string[] args)
        {
            //declaration
            string[] prenoms;
            string prenomCible;
            int i, j, nbPrenoms;

            //saisie
            Console.WriteLine("Combien de prenoms souhaitez vous entrer ?");
            nbPrenoms = int.Parse(Console.ReadLine());
            prenoms = new string[nbPrenoms];
            Console.WriteLine("Saisissez les prenoms (respecter la casse, pas de caracteres speciaux ou d'accents)");
            //pas de controle de saisie
            for (i = 0; i < prenoms.Length; i++)
            {
                Console.WriteLine("Prenom numero " + (i + 1) + " :");
                prenoms[i] = Console.ReadLine();
            }
           
            Console.WriteLine("-------------------\nTri des prénoms");
            //Imaginons que je veuille verifier l'ordre des prenoms
            trierTableau(prenoms);

            Console.WriteLine("------------------");

            //traitement
            Console.WriteLine("Ecrivez le prenom que vous recherchez (attention a la casse)");
            prenomCible = Console.ReadLine();

            if (CalcDichotomie(prenoms, prenomCible) == 0)
            {
                Console.WriteLine("Le prénom n'est pas dans la liste ou celle-ci est vide");
            }
            else
            {
                Console.WriteLine("Le prénom est en position " + CalcDichotomie(prenoms, prenomCible));
            }
        }
        static public int CalcDichotomie(string[] listePrenoms, string cible) 
        {
            bool jackpot, finRecherche;
            int i, borneMax, borneMin, median, compteurIdentite;
            borneMax = listePrenoms.Length - 1;
            borneMin = 0;
            median = (borneMax + borneMin) / 2;
            compteurIdentite = 0;
            jackpot = false;
            finRecherche = listePrenoms.Length < 1;


            if (finRecherche)
            {
                return 0;
            }
            else
            {
                while (jackpot == false && finRecherche == false)
                {
                    if (median == borneMax || median == borneMin)
                    {
                        finRecherche = true;
                    }

                    #region analogueCompareTo
                    int difference = 0;
                    i = 0;
                    int longueurMin = int.MinMagnitude(cible.Length, listePrenoms[median].Length);
                    while (i < longueurMin && difference == 0)
                    {

                        difference = (int)cible[i] - (int)listePrenoms[median][i];
                        if (difference > 0)
                        {
                            borneMin = median;
                        }
                        else if (difference < 0)
                        {
                            borneMax = median;
                        }
                        else
                        {
                            compteurIdentite++;
                        }
                        i++;

                    }

                    //au cas ou le prenom cible est une version raccourcie d'un prenom de la liste
                    if (i == longueurMin)
                    {
                        finRecherche = true;
                    }
                    #endregion


                    if (compteurIdentite == listePrenoms[median].Length)
                    {
                        jackpot = true;
                    }
                    else
                    {
                        compteurIdentite = 0;
                    }

                    median = (borneMax + borneMin) / 2;
                    //solution pansement si prenomCible est au dernier indice
                    if (median == borneMin && median > listePrenoms.Length / 2)
                    {
                        median++;
                    }

                }
                if (jackpot)
                {
                    return median+1;
                }
                else
                {
                    return 0;
                }
            }
        }

        static public void trierTableau(string[] aTrier)
        {
            int i, j;
            for (i = 0; i < aTrier.Length - 1; i++)
            {
                int lePlusPetit;
                lePlusPetit = i;
                for (j = i + 1; j < aTrier.Length; j++)
                {
                    if (aTrier[lePlusPetit].CompareTo(aTrier[j]) > 0)
                    {
                        lePlusPetit = j;
                    }
                }
                string temporaire;
                temporaire = aTrier[i];
                aTrier[i] = aTrier[lePlusPetit];
                aTrier[lePlusPetit] = temporaire;
            }
            for (i = 0; i < aTrier.Length; i++)
            {
                Console.WriteLine(aTrier[i]);
            }

        }
    }
} 

