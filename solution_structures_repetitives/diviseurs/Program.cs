namespace diviseurs
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int nombre, i;
            string listeDiviseurs;

            //saisie
            Console.WriteLine("Saisir un nombre entier");
            nombre = int.Parse(Console.ReadLine());
            listeDiviseurs = "liste des diviseurs :";

            //traitement
            for (i = 1; i < nombre / 2 + 1; i++)
            {
                if (nombre % i == 0)
                {
                    listeDiviseurs += ", " + i;
                }
            }

            //affichage resultat
            Console.WriteLine(nombre + " a pour " + listeDiviseurs + ".");
        }
    }
}
