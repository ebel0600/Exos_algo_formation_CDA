namespace aire_volume_spehere
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double rayon;
            double aire;
            double volume;
            const double PI = Math.PI;

            //saisie
            Console.WriteLine("Entrez une valeur de rayon pour une sphère");
            rayon = double.Parse(Console.ReadLine());

            //traitement
            aire =  4* PI* Math.Pow(rayon,2);
            volume =  4/3*PI* Math.Pow(rayon,3);

            //affichage resultat
            Console.WriteLine("Pour un rayon donné " + rayon + ", une sphère aura une aire de " + Math.Round(aire,2) + " et un volume de " + Math.Round(volume,2));
        }
    }
}
