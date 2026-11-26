using System.Transactions;

namespace perimetre_aire_triangle
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            double a, b, c, peri, air;

            //saisie
            Console.WriteLine("Entrez les longueurs des cotes d'un triangle");
            a = double.Parse(Console.ReadLine());
            b = double.Parse(Console.ReadLine());
            c = double.Parse(Console.ReadLine());
            peri = 0;
            air = 0;

            //traitement
            AirePerimetre(a, b, c, ref peri, ref air);
            Console.WriteLine("Perimetre et aire d'un triangle donne de cote " + a + ", " + b + " et " + c + " : " + peri + " et " + air + ".");
        }

        static void AirePerimetre(double a, double b, double c, ref double perimetre, ref double aire)
        {
            perimetre = a + b + c;
            aire = Math.Pow((perimetre/2-a)*(perimetre/2-b)*(perimetre/2-c), 0.5);
        }
    }
}
