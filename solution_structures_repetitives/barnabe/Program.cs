namespace barnabe
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double solde;
            int nbMagasins;

            //saisie
            Console.WriteLine("Veuillez déclarer la somme dont barnabé dispose pour faire ses courses !");
            solde = double.Parse(Console.ReadLine());
            nbMagasins = 0;

            //traitement
            if (solde < 2)
            {
                Console.WriteLine("Barnabe n'a pas assez de monnaie !");
            }
            else
            {
                do
                {
                    if (solde > 2)
                    {
                        solde = solde / 2 - 1;
                        nbMagasins++;
                    }
                    else
                    {
                        solde = 0;
                        nbMagasins++;
                    }
                } while (solde > 0);
                Console.WriteLine("Barnabe est passe par " + nbMagasins + " magasins !");
            }
        }
    }
}
