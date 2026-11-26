namespace nombre_premier
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int nombre, i;
            bool estPremier;

            //saisie
            Console.WriteLine("Entrez un nombre entier naturel");
            nombre = int.Parse(Console.ReadLine());

            //traitement
            if(nombre > 1)
            {
                i = 2;
                estPremier = true;
                while(estPremier && i < nombre)
                {
                    if(nombre % i == 0)
                    {
                        estPremier = false;
                    }
                    i++;
                }
            }
            else
            {
                estPremier=false;
            }

            //affichage resultat
            if (estPremier)
            {
                Console.WriteLine(nombre + " est premier");
            }
            else
            {
                Console.WriteLine(nombre + " n'est pas premier");
            }
        }
    }
}
