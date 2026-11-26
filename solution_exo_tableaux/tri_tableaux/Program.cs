namespace tri_tableaux
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int[] aTrier = new int[10];
            int i, j, lePlusPetit;

            //saisie
            Console.WriteLine("Veuillez remplir un tableau de 10 entiers");
            for (i = 0; i < aTrier.Length; i++)
            {
                Console.WriteLine("En position " + (i+1) + ":");
                aTrier[i] = int.Parse(Console.ReadLine());
            }

            //traitement
            for (i = 0;i < aTrier.Length-1; i++)
            {
                lePlusPetit = i;
                for (j = i+1; j < aTrier.Length; j++)
                {
                    if (aTrier[lePlusPetit] > aTrier[j])
                    {
                        lePlusPetit = j;
                    }
                }
                int temp;
                temp = aTrier[i];
                aTrier[i]= aTrier[lePlusPetit];
                aTrier[lePlusPetit]= temp;
            }

            //affichage resultat
            Console.WriteLine("Voici le tableau trié : ");
            for(i = 0; i<aTrier.Length;i++)
            {
                Console.Write(aTrier[i] + " ");
            }
        }
    }
}
