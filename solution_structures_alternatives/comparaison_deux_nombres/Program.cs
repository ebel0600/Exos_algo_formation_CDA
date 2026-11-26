namespace comparaison_deux_nombres
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //declaration
            int a, b;

            //saisie
            Console.WriteLine("Entrez un premier nombre :");
            a = int.Parse(Console.ReadLine());
            Console.WriteLine("Entrez un second nombre :");
            b = int.Parse(Console.ReadLine());

            //traitement
            if (a >= b)
            {
                Console.WriteLine(a + "est superieur ou egal a " + b);
            }
            else
            {
                Console.WriteLine(b + " est superieur a " + a);
            }
        }
    }
}
