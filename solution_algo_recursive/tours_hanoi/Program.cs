namespace tours_hanoi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int[,] toursHanoi;
            int nbDisques, i;

            //saisie
            Console.WriteLine("Combien de disques considérer pour les tours de hanoi ?");
            nbDisques = int.Parse(Console.ReadLine());

            toursHanoi = new int[nbDisques,3];

            for (i = 0; i < nbDisques; i++)
            {
                toursHanoi[i,0] = nbDisques - i;
            }

            for (i = 0; i < nbDisques; i++)
            {
                toursHanoi[i,1] = 0;
                toursHanoi[i,2] = 0;
            }

            Console.WriteLine("Voici les tours de hanoi a l'etat initial :");
            for (i = nbDisques-1; i >= 0; i--)
            {
                Console.WriteLine(toursHanoi[i, 0] + "\t" + toursHanoi[i, 1] + "\t" + toursHanoi[i, 2]);
            }


            //traitement
            int nbTours = 0;
            hanoi(toursHanoi, nbDisques, 0, 2, 1, ref nbTours);

            Console.WriteLine("Voici le resultat après traitement");
            for (i = nbDisques-1; i >= 0; i--)
            {
                Console.WriteLine(toursHanoi[i,0] + "\t" + toursHanoi[i,1] + "\t" + toursHanoi[i,2]);
            }
        }


        #region ancienneVersionHanoi
        /*   static void hanoi
               (ref int[,] lesTours,
               int disques,
               //ce qui nous fait avancer dans les colonnes du tableau
               ref int curseur,
               //compteur de mouvements, simple indicateur
               ref int nbTourss,
               ref bool goal)
           {
               int longueur = lesTours.GetLength(0);
               int hauteurCible = longueur - disques;
               int avancement = curseur % 3;
               int i;


               while (goal == false)
               {
                   if (lesTours[hauteurCible, avancement] > 0)
                   {
                       if (lesTours[hauteurCible, avancement] % 2 != 0) //determination pair/impair
                       {
                           if (hauteurCible + 1 < longueur) //premier jeton ?
                           {
                               if (lesTours[hauteurCible + 1, avancement] != 0) //on verifie la presence d'un jeton par dessus
                               {
                                   hanoi(ref lesTours, disques - 1, ref curseur, ref nbTourss, ref goal);
                               }
                               else
                               {
                                   #region incrementationJetonImpair
                                   //on regarde les jetons dans la colonne testee
                                   int valeurColonne = 0;
                                   i = longueur - 1;
                                   //bool pour reconnaitre quand le jeton impair est au fond de la pile
                                   bool trigger = false;
                                   while (valeurColonne == 0 & i >= 0)
                                   {
                                       valeurColonne += lesTours[i, (avancement + 1) % 3];
                                       if (lesTours[i, (avancement + 1) % 3] != 0 & lesTours[i, (avancement + 1) % 3] > lesTours[hauteurCible, avancement])
                                       {
                                           nbTourss++;
                                           int temp = lesTours[i + 1, (avancement + 1) % 3];
                                           lesTours[i + 1, (avancement + 1) % 3] = lesTours[hauteurCible, avancement];
                                           lesTours[hauteurCible, avancement] = temp;
                                           trigger = true;
                                       }
                                       i--;
                                   }
                                   if (valeurColonne == 0)
                                   {
                                       nbTourss++; 
                                       int temp = lesTours[0, (avancement + 1) % 3];
                                       lesTours[0, (avancement + 1) % 3] = lesTours[hauteurCible, avancement];
                                       lesTours[hauteurCible, avancement] = temp;
                                   }
                                   else
                                   {
                                       if (trigger == false)
                                       {
                                           //on ralentit l'avancee dans le tableau pour traiter directement la colonne +1 et non +2 
                                           curseur--;
                                       }
                                   }
                                   curseur += 2;
                                   avancement = curseur % 3;
                                   #endregion
                               }
                           }
                           else
                           {
                               #region incrementationPremierJeton

                               int valeurColonne = 0;
                               i = longueur - 1;
                               while (valeurColonne == 0 & i >= 0)
                               {
                                   valeurColonne += lesTours[i, (avancement + 1) % 3];
                                   if (lesTours[i, (avancement + 1) % 3] != 0 & lesTours[i, (avancement + 1) % 3] > lesTours[hauteurCible, avancement])
                                   {
                                       int temp = lesTours[i + 1, (avancement + 1) % 3];
                                       lesTours[i + 1, (avancement + 1) % 3] = lesTours[hauteurCible, avancement];
                                       lesTours[hauteurCible, avancement] = temp;
                                   }
                                   i--;
                               }
                               if (valeurColonne == 0)
                               {
                                   int temp = lesTours[0, (avancement + 1) % 3];
                                   lesTours[0, (avancement + 1) % 3] = lesTours[hauteurCible, avancement];
                                   lesTours[hauteurCible, avancement] = temp;
                               }
                               curseur += 2;
                               avancement = curseur % 3;
                               #endregion
                           }
                       }
                       else //si jeton pair
                       {
                           if (lesTours[hauteurCible + 1, avancement] != 0) //on verifie la presence d'un jeton par dessus
                           {
                               hanoi(ref lesTours, disques - 1, ref curseur, ref nbTourss, ref goal);
                           }
                           else
                           {
                               #region incrementationcJetonPair
                               int valeurColonne = 0;
                               i = longueur - 1;
                               while (valeurColonne == 0 & i >= 0)
                               {
                                   valeurColonne += lesTours[i, (avancement + 2) % 3];
                                   if (lesTours[i, (avancement + 2) % 3] != 0 & lesTours[i, (avancement + 2) % 3] > lesTours[hauteurCible, avancement])
                                   {
                                       nbTourss++;
                                       int temp = lesTours[i + 1, (avancement + 2) % 3];
                                       lesTours[i + 1, (avancement + 2) % 3] = lesTours[hauteurCible, avancement];
                                       lesTours[hauteurCible, avancement] = temp;
                                   }
                                   i--;
                               }
                               if (valeurColonne == 0)
                               {
                                   nbTourss++;
                                   int temp = lesTours[0, (avancement + 2) % 3];
                                   lesTours[0, (avancement + 2) % 3] = lesTours[hauteurCible, avancement];
                                   lesTours[hauteurCible, avancement] = temp;

                               }
                               curseur++;
                               avancement = curseur % 3;
                               #endregion
                           }
                       }

                       #region sortie de la procedure
                       int j = longueur - 1;
                       goal = true;
                       while (j >= 0 && goal == true)
                       {
                           if (lesTours[j, 2] != longueur - j)
                           {
                               goal = false;
                           }
                           j--;
                       }
                       #endregion

                       #region affichage des etapes de la procedure
                       if (!goal)
                       {
                           String affichageTableau = "";
                           Console.WriteLine("Iteration courante de l'algorithme etape "+ (nbTourss+1) + " :");
                           for (i = longueur - 1; i >= 0; i--)
                           {
                               affichageTableau += lesTours[i, 0] + "\t" + lesTours[i, 1] + "\t" + lesTours[i, 2] + "\n";
                           }
                           Console.WriteLine(affichageTableau);
                       }
                       #endregion
                   }

                   #region gestion case vide
                   else
                   {
                       if (hauteurCible - 1 >= 0)
                       {
                           hanoi(ref lesTours, disques + 1, ref curseur, ref nbTourss, ref goal);
                       }
                       else
                       {
                           curseur++;
                           avancement = curseur % 3;
                       }
                   }
                   #endregion
               }
           }*/
        #endregion

        static void hanoi(int[,] lesTours, int disques, int debut, int fin, int intermediaire, ref int nbTourss)
        {
            if (disques > 0)
            {
                hanoi(lesTours, disques - 1, debut, intermediaire, fin, ref nbTourss);
                deplacerDisques(lesTours, debut, fin);
                afficherDisques(lesTours, ref nbTourss);
                hanoi(lesTours, disques - 1, intermediaire, fin, debut, ref nbTourss);   
            }

        }

        static void deplacerDisques(int[,] lesTours, int depart, int arrivee)
        {
            int i = lesTours.GetLength(0);
            int marqueur;

            do
            {
                i--;
                marqueur = lesTours[i,depart];
            }while (marqueur == 0);

            lesTours[i, depart] = 0;

            i = 0;
            while (lesTours[i,arrivee] != 0)
            {
                i++;
            }
            lesTours[i, arrivee] = marqueur;
        }

        static void afficherDisques(int[,] lesTours, ref int nbTours)
        {
            int i;
            String affichageTours = "";
            nbTours++;
            Console.WriteLine("Iteration courante de l'algorithme etape " + nbTours + ":");
            for (i = lesTours.GetLength(0) - 1; i >= 0; i--)
            {
                affichageTours += lesTours[i, 0] + "\t" + lesTours[i, 1] + "\t" + lesTours[i, 2] + "\n";
            }
            Console.WriteLine(affichageTours);
        }
    }
}
