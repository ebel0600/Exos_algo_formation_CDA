namespace inversion_de_chaine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            string uneChaine;

            //saisie
            Console.WriteLine("Entrez un mot à inverser");
            uneChaine = Console.ReadLine();

            //traitement
            Console.WriteLine("La chaine inverse de "+ uneChaine +" est "+ inversion(uneChaine));
        }

        static string inversion (string aInverser)
        {
            char[]tampon;
            tampon = aInverser.ToCharArray();
            Array.Reverse(tampon);
            int i;
            string inverse = "";
            for (i = 0; i < tampon.Length; i++)
            {
                inverse += tampon[i];
            }

            return inverse;
        }
    }
}
