namespace interet_simple_compose
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double solde, interet, valInteSimple, valInteCompo;
            int annees;

            //saisie
            Console.WriteLine("Entrez le solde de votre compte");
            solde = double.Parse(Console.ReadLine());
            Console.WriteLine("Entrez votre taux d'interets");
            interet = double.Parse(Console.ReadLine());
            Console.WriteLine("Entrez le nombre d'annees de placement");
            annees = int.Parse(Console.ReadLine());

            //traitement
            valInteSimple = solde * (1 + (double)annees * interet);
            valInteCompo = solde * Math.Pow((1 + interet), annees);

            //affichage resultat
            Console.WriteLine("Votre solde a acquis une valeur de " + Math.Round(valInteSimple, 2) + " avec un interet simple et " + Math.Round(valInteCompo,2) + " avec un interet compose." );
        }
    }
}
