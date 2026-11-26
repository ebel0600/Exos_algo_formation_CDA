namespace factorielle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int unNombre;

            //saisie
            Console.WriteLine("Calculateur de factorielle : entrez un nombre");
            unNombre = int.Parse(Console.ReadLine());

            //affichage resultat
            Console.WriteLine("La factorielle de "+ unNombre +" est egale a "+factorielle(unNombre));
        }

        public static int factorielle (int indice)
        {
            if (indice == 1)
            {
                return 1;
            }
            else
            {
                return indice * factorielle(indice - 1);
            }
        }
    }
}
