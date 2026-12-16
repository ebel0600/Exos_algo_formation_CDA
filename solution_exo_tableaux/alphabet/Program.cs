namespace alphabet
{
    public class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int i;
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
            CompteurAlphabet(alphabet, effectifs, unTexte);

            //affichage de resultat
            if (effectifs[0] == -1)
            {
                Console.WriteLine("Texte trop court !");
            }
            else
            {
                for (i = 0; i < alphabet.Length; i++)
                {
                    Console.WriteLine("Nombre de " + alphabet[i] + " dans le texte : " + effectifs[i]);
                }
            }
            
        }

        public static void CompteurAlphabet(char[] alphab, int[] effectif, string leTexte)
        {
            if (leTexte.Trim().Length < 120)
            {
                effectif[0] -= 1; 
            }
            else
            {
                int i, j;
                for (i = 0; i < alphab.Length; i++)
                {
                    for (j = 0; j < leTexte.Length; j++)
                    {
                        if (alphab[i] == leTexte.ToLower()[j])
                        {
                            effectif[i]++;
                        }
                    }
                }
            }
        }
    }
}
