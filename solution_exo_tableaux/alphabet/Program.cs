namespace alphabet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int i, j;
            string unTexte;
            char[] alphabet = new char[26];
            int[] effectifs = new int[26];

            //saisie
            for (i = 0; i < alphabet.Length; i++)
            {
                alphabet[i] = (char)(97 + i);
            }
            for (i = 0;i < effectifs.Length; i++)
            {
                effectifs[i] = 0;
            }
            Console.WriteLine("Bonjour ! veuillez entrer un texte de 120 caractères au minimum.");
            unTexte = Console.ReadLine();

            //traitement
            if (unTexte.Length < 120)
            {
                Console.WriteLine("Texte trop court !");
            }
            else
            {
                for (i = 0; i < alphabet.Length; i++)
                {
                    for(j = 0; j < unTexte.Length; j++)
                    {
                        if (alphabet[i] == unTexte.ToLower()[j])
                        {
                            effectifs[i]++;
                        }
                    }
                }
                //affichage de resultat
                for(i=0; i < alphabet.Length; i++)
                {
                    Console.WriteLine("Nombre de "+alphabet[i]+" dans le texte : " + effectifs[i]);
                }
            }

        }
    }
}
