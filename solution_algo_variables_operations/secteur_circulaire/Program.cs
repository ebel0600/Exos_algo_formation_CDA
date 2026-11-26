namespace secteur_circulaire
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double rayon;
            int angle;
            double aire;
            const double PI = Math.PI;

            //saisie
            Console.WriteLine("Entrez une valeur de rayon");
            rayon = double.Parse(Console.ReadLine());
            Console.WriteLine("Entrez une valeur d'angle en degrés (max 360)");
            angle = int.Parse(Console.ReadLine());

            //traitement
            aire = PI * Math.Pow(rayon, 2) * (double)angle / 360;

            //affichage resultat
            Console.WriteLine("Pour un rayon " + rayon + " et un angle de " + angle + " degrés donnés, l'aire du secteur circulaire est de " + Math.Round(aire,2));
        }
    }
}
